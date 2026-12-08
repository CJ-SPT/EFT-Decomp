"""Rebind every retained native type-description tree to original registration bytes.

Shared static proof guard only. No original native/client code executes.
"""
import copy
import hashlib
import json
from pathlib import Path
import re
import struct
from inspect_runtime_startup import StartupPE
from inspect_type_contracts import Contracts


def guard_registered_types(native,pe=None,metadata=None,registration=None):
    if pe is None:pe=StartupPE(Path(native['binary']['path']))
    if metadata is None:metadata=Path(native['metadata']['path']).read_bytes()
    if hashlib.sha256(pe.data).hexdigest()!=native['binary']['sha256']or hashlib.sha256(metadata).hexdigest()!=native['metadata']['sha256']:raise ValueError('Original registered-type inputs differ')
    if registration is None:
        record=native['registration'];raw=Path(record['path']).read_bytes()
        if hashlib.sha256(raw).hexdigest()!=record['sha256']:raise ValueError('Original type registration record changed at consumption')
        registration=json.loads(raw.decode('utf-8-sig'))
    if registration['binary']['sha256']!=native['binary']['sha256']or registration['metadata']['sha256']!=native['metadata']['sha256']:raise ValueError('Original registered type binary/metadata binding differs')
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    kinds={int(value,16):name for name,value in re.findall(r'IL2CPP_TYPE_(\w+)\s*=\s*(0x[0-9A-Fa-f]+)',header.read_text())}
    typed=Contracts(pe,metadata,registration,kinds);expected_types={};type_uses=0;checked=0
    fields=registration['metadataRegistrationCandidates'][0]['fields']
    def enrich(contract):
        if 'genericParameterIndex'in contract:
            g=typed.tables['genericParameters'][contract['genericParameterIndex']];contract['name']=g['name'];contract['genericParameterNumber']=g['num']
        for key in ['element','definition','declaringType']:
            if key in contract:enrich(contract[key])
        for item in contract.get('arguments',[]):enrich(item)
        return contract
    def validate_types(value):
        nonlocal type_uses
        if isinstance(value,dict):
            if {'index','kind','attrs','byref'}<=set(value)and isinstance(value['kind'],str):
                index=value['index']
                if type(index)is not int or not 0<=index<len(typed.types):raise ValueError('Original registered type index outside table')
                if index not in expected_types:expected_types[index]=enrich(typed.describe_type(index))
                candidate=copy.deepcopy(value)
                def fill_generic_labels(item):
                    if isinstance(item,dict):
                        if 'genericParameterIndex'in item:
                            g=typed.tables['genericParameters'][item['genericParameterIndex']]
                            item.setdefault('name',g['name']);item.setdefault('genericParameterNumber',g['num'])
                        for child in item.values():fill_generic_labels(child)
                    elif isinstance(item,list):
                        for child in item:fill_generic_labels(child)
                fill_generic_labels(candidate)
                if candidate!=expected_types[index]:raise ValueError('Native type descriptor index/kind/name/attrs/byref/generic tree differs from original registered type')
                type_uses+=1
            for child in value.values():validate_types(child)
        elif isinstance(value,list):
            for child in value:validate_types(child)
    validate_types(native)
    metadata_rows=0;backlinks=0
    def record(row,table,index):
        nonlocal metadata_rows
        if type(index)is not int or not 0<=index<len(typed.tables[table]):raise ValueError('Original type declaration metadata index outside table')
        original=typed.tables[table][index]
        if any(row.get(key)!=value for key,value in original.items()):raise ValueError('Retained declaration differs from fresh original '+table+' record')
        metadata_rows+=1
        return original
    def link(descriptor,index):
        nonlocal backlinks
        if (descriptor is not None if index<0 else descriptor is None or descriptor.get('index')!=index):raise ValueError('Original metadata type index/descriptor backlink differs')
        backlinks+=1
    for owner in native['declarations']:
        original=record(owner,'typeDefinitions',owner['typeDefinitionIndex'])
        link(owner['parentTypeContract'],original['parentIndex']);link(owner['declaringTypeContract'],original['declaringTypeIndex'])
        for category,table,index_key,start_key,count_key in [('fields','fields','fieldIndex','fieldStart','field_count'),('methods','methods','methodIndex','methodStart','method_count'),('properties','properties','propertyIndex','propertyStart','property_count'),('events','events','eventIndex','eventStart','event_count')]:
            expected=list(range(max(0,original[start_key]),original[start_key]+original[count_key]))
            if [item[index_key]for item in owner[category]]!=expected:raise ValueError('Original selected declaration member-table ownership differs')
            for item in owner[category]:
                current=record(item,table,item[index_key])
                if category in {'fields','events'}:link(item['typeContract'],current['typeIndex'])
                elif category=='methods':
                    link(item['returnTypeContract'],current['returnType'])
                    if len(item['parameters'])!=current['parameterCount']:raise ValueError('Original method parameter inventory differs')
                    for offset,parameter in enumerate(item['parameters']):
                        p=record(parameter,'parameters',current['parameterStart']+offset);link(parameter['typeContract'],p['typeIndex'])
                else:
                    getter=typed.tables['methods'][original['methodStart']+current['get']]if current['get']>=0 else None
                    setter=typed.tables['methods'][original['methodStart']+current['set']]if current['set']>=0 else None
                    if item['getterToken']!=(getter['token']if getter else None)or item['setterToken']!=(setter['token']if setter else None):raise ValueError('Original property accessor metadata owner differs')
                    result=getter['returnType']if getter else typed.tables['parameters'][setter['parameterStart']+setter['parameterCount']-1]['typeIndex']
                    link(item['typeContract'],result)
        section=typed.meta['sections']['interfaces'];width=typed.meta['serializedIndexWidths']['typeIndex']
        indices=[int.from_bytes(metadata[section['offset']+index*width:section['offset']+(index+1)*width],'little')for index in range(max(0,original['interfacesStart']),original['interfacesStart']+original['interfaces_count'])]
        if len(owner['interfaceTypeContracts'])!=len(indices):raise ValueError('Original interface descriptor inventory differs')
        for descriptor,index in zip(owner['interfaceTypeContracts'],indices):link(descriptor,index)
    for api in native.get('externalApiContracts',[]):
        current=record(api,'methods',api['methodIndex']);link(api['returnTypeContract'],current['returnType'])
        if len(api['parameters'])!=current['parameterCount']:raise ValueError('Original external API parameter inventory differs')
        for offset,parameter in enumerate(api['parameters']):
            p=record(parameter,'parameters',current['parameterStart']+offset);link(parameter['typeContract'],p['typeIndex'])
    type_bindings=[]
    for index,contract in sorted(expected_types.items()):
        native_type=typed.types[index];position=fields['types']['fileOffset']+index*8
        expected_pointer=int(native_type['va'],16)
        if struct.unpack_from('<Q',pe.data,position)[0]!=expected_pointer or pe.offset(expected_pointer,16)!=native_type['fileOffset'] or pe.data[native_type['fileOffset']:native_type['fileOffset']+16].hex()!=native_type['raw16Bytes']:raise ValueError('Original registered type pointer/raw structure differs')
        checked+=2
        type_bindings.append({'typeIndex':index,'registrationPointerFileOffset':position,'nativeTypeVA':native_type['va'],'nativeTypeFileOffset':native_type['fileOffset'],'nativeTypeRaw16Bytes':native_type['raw16Bytes'],'contract':contract})
    return {'status':'passed','checkedRawRanges':checked,'nativeTypeDescriptorUses':type_uses,'originalRegisteredTypeBindings':type_bindings,'metadataRowsRebound':metadata_rows,'typeIndexBacklinks':backlinks,'scope':'Every retained kind/name/attrs/byref/value-type/generic/array/declaring-type descriptor is recursively compared to a freshly parsed original type-pointer/index and raw16-byte native Il2CppType. Selected type/member/parameter/property/interface and external API descriptors bind to their fresh original metadata indices and owners. Generic parameter names/numbers are independently rebound to original metadata. No runtime type initialization or original code executes.'}
