"""Static recovery data and helpers for RenderStack object observer."""
import copy
import json
from pathlib import Path
import re
from inspect_renderstack_object_observer_source import BODIES, NATIVE, PROOF
from inspect_renderstack_camera_resources_recovery import shape
from inspect_renderstack_camera_renderer_recovery import type_name as inherited_type_name
from recover_renderstack_volumes import member_body, normalized
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
ALIASES={'RenderStackStructure.Core.VolumeValueObserver`1/_003C_003Ec__DisplayClass11_0':'RenderStackStructure.Core.VolumeValueObserver`1/<>c__DisplayClass11_0',
    '_003C_003E4__this':'<>4__this','_003CRefresh_003Eb__0':'<Refresh>b__0','m_CurrentChanged':'CurrentChanged',
    **{name+'__BackingField':'<'+name+'>k__BackingField'for name in ['Width','Heights','Mode','RefreshRate']}}


def type_name(contract):
    primitives={'VOID':'Void','BOOLEAN':'Boolean','CHAR':'Char','I1':'SByte','U1':'Byte','I2':'Int16','U2':'UInt16',
        'I4':'Int32','U4':'UInt32','I8':'Int64','U8':'UInt64','R4':'Single','R8':'Double','STRING':'String','OBJECT':'Object','I':'IntPtr','U':'UIntPtr'}
    if contract['kind']in primitives and(contract.get('namespace'),contract.get('name'))!=('System',primitives[contract['kind']]):
        raise ValueError('Native primitive kind/name identity differs')
    for key in ['element','definition','declaringType']:
        if key in contract:type_name(contract[key])
    for argument in contract.get('arguments',[]):type_name(argument)
    return inherited_type_name(contract)


def owner_name(t):
    if t['token']==0x020003D4:
        if t['name']!='<>c__DisplayClass11_0'or t['namespace']or t['declaringTypeIndex']<0:raise ValueError('Original observer closure owner differs')
        return 'RenderStackStructure.Core.VolumeValueObserver`1/<>c__DisplayClass11_0'
    return t['namespace']+'.'+t['name']


def aliases(value):
    if isinstance(value,str):
        if value in ALIASES:return ALIASES[value]
        for before,after in ALIASES.items():
            if before.startswith('RenderStackStructure.'):
                value=re.sub(r'(?<![\w.])'+re.escape(before)+r'(?![\w`])',lambda _:after,value)
        value=value.replace('::_003CRefresh_003Eb__0(', '::<Refresh>b__0(')
        return value
    if isinstance(value,list):return [aliases(x)for x in value]
    if isinstance(value,dict):return {k:aliases(v)for k,v in value.items()}
    return value


def bind_native(original,native):
    types={t['originalToken']:t for t in original['types']};bindings=[];fields=properties=events=abstracts=0
    if len(types)!=7 or len(original['types'])!=7:raise ValueError('Original selected type inventory differs')
    def generics(before,after):
        if len(before)!=len(after):raise ValueError('Original generic parameter inventory differs')
        for i,(a,b)in enumerate(zip(before,after)):
            if b['num']!=i or a['name']!=b['name']or a['flags']!=b['flags']or a['constraints']!=[type_name(c)for c in b['constraints']]:
                raise ValueError('Native/original generic parameter identity/flags/constraints differ')
    for t in native['declarations']:
        before=types.get(f"0x{t['token']:08X}");owner=owner_name(t)
        if not before or before['name']!=owner or before['flags']!=t['flags']:raise ValueError('Native/original type owner/token/flags differ')
        if before['parent']!=(type_name(t['parentContract'])if t['parentContract']else None)or before['interfaces']!=[type_name(c)for c in t['interfaceContracts']]:
            raise ValueError('Native/original parent/interface contract differs')
        generics(before['genericParameters'],t['genericParameters'])
        if t['genericContainerIndex']>=0:
            container=t['genericContainer'];params=t['genericParameters']
            if container['ownerIndex']!=t['typeDefinitionIndex']or container['is_method']or container['type_argc']!=len(params):
                raise ValueError('Native type generic container owner/kind/arity differs')
            for i,p in enumerate(params):
                if p['ownerIndex']!=t['genericContainerIndex']or p['genericParameterIndex']!=container['genericParameterStart']+i:
                    raise ValueError('Native type generic parameter container backlink differs')
        variables={p['genericParameterIndex']:p for p in t['genericParameters']}
        def check_variables(contract):
            if contract['kind']=='VAR':
                p=variables.get(contract['genericParameterIndex'])
                if not p or p['name']!=contract.get('name')or p['num']!=contract.get('genericParameterNumber'):
                    raise ValueError('Native type-variable owner/name/number differs')
            for key in ['element','definition','declaringType']:
                if key in contract:check_variables(contract[key])
            for arg in contract.get('arguments',[]):check_variables(arg)
        for contract in [f['typeContract']for f in t['fields']]+[p['typeContract']for p in t['properties']]+[e['typeContract']for e in t['events']]:
            check_variables(contract)
        method_map={m['originalToken']:m for m in before['methods']};field_map={m['originalToken']:m for m in before['fields']}
        signatures={}
        if len(method_map)!=len(t['methods'])or len(field_map)!=len(t['fields']):raise ValueError('Native/original member inventory differs')
        for m in t['methods']:
            check_variables(m['returnTypeContract'])
            for p in m['parameters']:check_variables(p['typeContract'])
            token=f"0x{m['token']:08X}";a=method_map.get(token)
            signature=type_name(m['returnTypeContract'])+' '+owner+'::'+m['name']+'('+','.join(type_name(p['typeContract'])for p in m['parameters'])+')'
            if not a or a['signature']!=signature or a['flags']!=m['flags']or a['implementationFlags']!=m['iflags']or a['returnFlags']!=int(m['returnTypeContract']['attrs'],16):
                raise ValueError('Native/original method owner/token/signature/flags differ: '+token)
            generics(a['genericParameters'],m['genericParameters'])
            for aa,bb in zip(a['parameters'],m['parameters']):
                if aa['name']!=bb['name']or aa['flags']!=int(bb['typeContract']['attrs'],16)or aa['hasConstant']:
                    raise ValueError('Native/original parameter name/flags/default differs')
            signatures[m['token']]=signature;abstracts+=bool(m['flags']&0x400)
            bindings.append({'originalToken':token,'dummyToken':a['token'],'declaringType':owner,'typeDefinitionIndex':t['typeDefinitionIndex'],
                'methodIndex':m['methodIndex'],'signature':signature})
        for f in t['fields']:
            a=field_map.get(f"0x{f['token']:08X}")
            if not a or a['name']!=f['name']or a['type']!=type_name(f['typeContract'])or a['flags']!=int(f['typeContract']['attrs'],16):raise ValueError('Native/original field owner/token/type/flags differ')
            fields+=1
        for p in t['properties']:
            a=next((a for a in before['properties']if a['originalToken']==f"0x{p['token']:08X}"),None)
            if not a or a['name']!=p['name']or a['type']!=type_name(p['typeContract'])or a['flags']!=p['attrs']or a['get']!=signatures.get(p['getterToken'])or a['set']!=signatures.get(p['setterToken']):
                raise ValueError('Native/original property owner/token/type/accessors differ')
            properties+=1
        for e in t['events']:
            a=next((a for a in before['events']if a['originalToken']==f"0x{e['token']:08X}"),None)
            if not a or a['name']!=e['name']or a['type']!=type_name(e['typeContract'])or a['add']!=signatures.get(e['addToken'])or a['remove']!=signatures.get(e['removeToken']):
                raise ValueError('Native/original event owner/token/type/accessors differ')
            events+=1
    if (len(bindings),fields,properties,events,abstracts)!=(29,11,7,1,6):raise ValueError('Complete original declaration totals differ')
    return bindings


def compare_contracts(original,recovered,native):
    original=copy.deepcopy(original);recovered=copy.deepcopy(recovered);bind_native(original,native)
    repairs=[];raw_recovered=copy.deepcopy(recovered)
    old_host=next(t for t in original['types']if t['originalToken']=='0x020003AD')
    new_host=next(t for t in recovered['types']if t['originalToken']=='0x020003AD')
    old=next(m for m in old_host['methods']if m['originalToken']=='0x060018B5');new=next(m for m in new_host['methods']if m['originalToken']=='0x060018B5')
    target='System.Void RenderStackStructure.Core.IRenderStackObjectHost::Collect()'
    witnesses=native['explicitDefaultCollectDispatch']
    if len(witnesses)!=8 or any(w['interfaceMethodToken']!='0x060018B0'or w['defaultMethodToken']!='0x060018B5'for w in witnesses):
        raise ValueError('Original explicit default Collect dispatch witness inventory differs')
    if old['overrides']!=[]or new['overrides']!=[target]or old['flags']!=225 or new['flags']!=225:
        raise ValueError('Exact original DummyDll missing MethodImpl/source syntax repair differs')
    old['overrides']=[target]
    repairs.append({'originalToken':'0x060018B5','originalDummyOverrides':[],'restoredOverride':target,'preservedFlags':225,
        'reason':'Original metadata method name/flags and eight concrete interface-offset/vtable dispatch rows bind the generic default to nongeneric Collect. DummyDll omits that MethodImpl row and generated C# uses an invalid private-virtual escaped name; explicit interface implementation restores only this known relationship.'})
    recovered=aliases(recovered);a={t['name']:t for t in original['types']};b={t['name']:t for t in recovered['types']}
    expected_field_aliases={0x04001909:'Width__BackingField',0x0400190A:'Heights__BackingField',0x0400190B:'Mode__BackingField',
        0x0400190C:'RefreshRate__BackingField',0x0400191B:'_003C_003E4__this',0x0400191A:'m_CurrentChanged'}
    actual_field_aliases={int(f['originalToken'],16):f['name']for t in raw_recovered['types']for f in t['fields']if int(f['originalToken'],16)in expected_field_aliases}
    if actual_field_aliases!=expected_field_aliases:raise ValueError('Exact legal field alias token/identifier mapping differs')
    closure=next(t for t in raw_recovered['types']if t['originalToken']=='0x020003D4')
    if closure['name']!='RenderStackStructure.Core.VolumeValueObserver`1/_003C_003Ec__DisplayClass11_0':raise ValueError('Exact legal closure type alias differs')
    if len(a)!=7 or len(b)!=7 or set(a)!=set(b):raise ValueError('Complete selected logical type set differs')
    for owner in sorted(a):
        old=a[owner];new=b[owner]
        for category,key in [('methods','signature'),('fields','name'),('properties','name'),('events','name')]:
            tokens={m['originalToken']:m[key]for m in old[category]}
            if len(tokens)!=len(old[category])or len(new[category])!=len(old[category])or len({m['originalToken']for m in new[category]})!=len(new[category]):
                raise ValueError('Original/source member token inventory differs')
            if any(tokens.get(m['originalToken'])!=m[key]for m in new[category]):raise ValueError('Original/source member token-owner-signature association differs')
            for record in [old,new]:record[category].sort(key=lambda m:m[key])
        if shape(old)!=shape(new):
            (ROOT/'out/renderstack-object-observer/final/contract-difference.json').write_text(json.dumps([old,new],indent=2)+'\n',encoding='utf-8',newline='\n')
            raise ValueError('Strict original/source declaration differs: '+owner)
    return {'types':7,'methods':29,'fields':11,'properties':7,'events':1,'preservedAbstracts':6,'exactAliases':ALIASES,'methodImplRepair':repairs}


def validate_source(texts,native):
    for low,(name,expected)in BODIES.items():
        text=texts[name];token=0x06000000|low;_,start,end=member_body(text,token)
        lines=text[start+1:end-1].strip().splitlines()
        if [x.strip()for x in lines[:2]]!=[f'// Reimplemented token=0x{token:08X}; native variants in {NATIVE}.','// Evidence: '+PROOF+'.']:
            raise ValueError('Exact original method provenance differs')
        if normalized('\n'.join(lines[2:]))!=normalized(expected):raise ValueError('Reviewed source body differs')
    if any('UNRECOVERED IL2CPP BODY'in text for text in texts.values()):raise ValueError('Selected complete declaration has unknown body')
    offsets=[]
    for t in native['declarations']:
        name='VolumeValueObserver'if t['name']in ('VolumeValueObserver`1','<>c__DisplayClass11_0')else t['name'].split('`')[0]
        text=texts[name]
        for field in t['fields']:
            token=field['token'];match=re.search(r'\[Token\(Token = "0x0*'+f'{token:X}'+r'"\)\]',text,re.I)
            if not match:raise ValueError('Original field token absent')
            tail=text[match.end():];tail=tail[:tail.find('[Token(')]if '[Token('in tail else tail
            m=re.search(r'FieldOffset\(Offset = "(0x[0-9A-Fa-f]+)"\)',tail)
            expected=field['nativeOffset']-(16 if t['name']=='ResolutionSettings'else 0)
            if not m or int(m[1],16)!=expected:raise ValueError('Original/source field offset association differs')
            offsets.append({'originalToken':f'0x{token:08X}','declaringType':owner_name(t),'name':field['name'],'nativeRegisteredOffset':field['nativeOffset'],'sourceOffset':int(m[1],16),
                'interpretation':'value-type boxed header subtract16'if t['name']=='ResolutionSettings'else 'original open-generic zero-offset placeholder; no instantiated layout claim'})
    if len(offsets)!=11:raise ValueError('Field offset inventory differs')
    return offsets
