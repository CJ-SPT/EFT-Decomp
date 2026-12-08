"""Strict independent declarations for the ten original bloom-pair types.

Only exact compiler enum/cctor representations and explicitly token-bound legal
identifier repairs are normalized. Retained inputs are never mutated.
"""
import copy,hashlib,json,re,struct
from pathlib import Path
from inspect_buffers_recovery import identity
from inspect_renderstack_camera_resources_recovery import run,shape
from inspect_renderstack_camera_renderer_recovery import type_name as base_type_name
from recover_renderstack_bloom_pair import SOURCES,ENUMS,INITIALIZERS
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
TOKENS={33554626, 33554627, 33554628, 33554629, 33554630, 33554631, 33554577, 33554578, 33554579, 33554580}
CACHE_ORIGINAL='RenderStackStructure.ImageEffects.BloomStructure.Bloom/<>O'
CACHE_SOURCE='RenderStackStructure.ImageEffects.BloomStructure.Bloom/_003C_003EO'
ENUM_TOKENS={33554579: 67109993, 33554580: 67109996, 33554629: 67110405, 33554631: 67110413}
FIELD_ALIASES={67110394: ('<0>__Normalize', '_003C0_003E__Normalize'), 67109981: ('<IsEnabled>k__BackingField', 'IsEnabled__BackingField'), 67109982: ('<Intensity>k__BackingField', 'Intensity__BackingField'), 67109983: ('<Threshold>k__BackingField', 'Threshold__BackingField'), 67109984: ('<BlurSize>k__BackingField', 'BlurSize__BackingField'), 67109985: ('<BlurIterations>k__BackingField', 'BlurIterations__BackingField')}
SOURCE_BY_TOKEN={33554577: 'RenderStackStructure/ImageEffects/FastBloomStructure/FastBloom.cs', 33554579: 'RenderStackStructure/ImageEffects/FastBloomStructure/FastBloomProfile.cs', 33554580: 'RenderStackStructure/ImageEffects/FastBloomStructure/FastBloomProfile.cs', 33554578: 'RenderStackStructure/ImageEffects/FastBloomStructure/FastBloomProfile.cs', 33554627: 'RenderStackStructure/ImageEffects/BloomStructure/Bloom.cs', 33554626: 'RenderStackStructure/ImageEffects/BloomStructure/Bloom.cs', 33554628: 'RenderStackStructure/ImageEffects/BloomStructure/BloomProfile.cs', 33554629: 'RenderStackStructure/ImageEffects/BloomStructure/BloomScreenBlendMode.cs', 33554630: 'RenderStackStructure/ImageEffects/BloomStructure/BloomSettings.cs', 33554631: 'RenderStackStructure/ImageEffects/BloomStructure/HDRBloomMode.cs'}


def type_name(c):
    if c is None:return None
    primitives={'VOID':'Void','BOOLEAN':'Boolean','CHAR':'Char','I1':'SByte','U1':'Byte','I2':'Int16','U2':'UInt16','I4':'Int32','U4':'UInt32','I8':'Int64','U8':'UInt64','R4':'Single','R8':'Double','I':'IntPtr','U':'UIntPtr','STRING':'String','OBJECT':'Object'}
    if c['kind']in primitives and(c.get('namespace'),c.get('name'))!=('System',primitives[c['kind']]):raise ValueError('Native Bloom pair primitive kind/name identity differs')
    if c['kind']=='PTR':return type_name(c['element'])+'*'+('&'if c.get('byref')else '')
    if c['kind']=='GENERICINST':return type_name(c['definition'])+'<'+','.join(type_name(q)for q in c['arguments'])+'>'+('&'if c.get('byref')else '')
    return base_type_name(c)


def owner(t):
    return type_name(t['declaringTypeContract'])+'/'+t['name']if t['declaringTypeContract']else t['namespace']+'.'+t['name']


def recheck(rows):
    for r in rows:
        if identity(Path(r['path']))['sha256']!=r['sha256']:raise ValueError('Consumed Bloom pair contract input changed: '+r['path'])


def read_contracts(out,native,assemblyPath):
    out=Path(out);out.mkdir(parents=True,exist_ok=True);assemblyPath=Path(assemblyPath)
    text = (ROOT / 'tools/read_global_events_contracts.ps1').read_text(encoding='utf-8-sig')
    prefix = """function OriginalToken($value) {
    $tokens=@($value.CustomAttributes | Where-Object {$_.AttributeType.FullName -eq 'Il2CppDummyDll.TokenAttribute'} | ForEach-Object { $_.Fields | Where-Object Name -eq 'Token' | ForEach-Object {$_.Argument.Value} })
    if($tokens.Count -eq 0) {return $null}
    if($tokens.Count -ne 1) {throw 'Original logical token ambiguous'}
    return ('0x{0:X8}' -f [Convert]::ToUInt32($tokens[0],16))
}
"""
    text = text.replace('function Attrs($value) {', prefix + 'function Attrs($value) {')
    changes = [
        ('types=@($assembly.MainModule.GetTypes() | ForEach-Object {', "types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -in @(" + ','.join("'" + n + "'" for n in sorted({owner(t)for t in native['declarations']}|{CACHE_SOURCE})) + ') } | ForEach-Object {'),
        ('genericParameters=(Generics $t);attributes=(Attrs $t)', 'packingSize=[int]$t.PackingSize;classSize=[int]$t.ClassSize;genericParameters=(Generics $t);attributes=(Attrs $t)'),
        ('implementationFlags=[int]$_.ImplAttributes;parameters=', 'implementationFlags=[int]$_.ImplAttributes;returnAttributes=(Attrs $_.MethodReturnType);returnFlags=[int]$_.MethodReturnType.Attributes;parameters='),
        ('name=$t.FullName;token=', 'name=$t.FullName;originalToken=(OriginalToken $t);token='),
        ('signature=$_.FullName;token=', 'signature=$_.FullName;originalToken=(OriginalToken $_);token='),
        ('parameters=(Params $_);genericParameters=(Generics $_);attributes=(Attrs $_);body=', 'overrides=@($_.Overrides | ForEach-Object FullName);parameters=(Params $_);genericParameters=(Generics $_);attributes=(Attrs $_);body='),
    ]
    for kind in ['Field', 'Property', 'Event']:
        changes.append(('[ordered]@{name=$_.Name;type=$_.' + kind + 'Type.FullName;flags=', '[ordered]@{originalToken=(OriginalToken $_);name=$_.Name;type=$_.' + kind + 'Type.FullName;flags='))
    for before, after in changes:
        if text.count(before) != 1: raise ValueError('Contract reader template changed: ' + before)
        text = text.replace(before, after)
    script = out / 'read-selected-contracts.ps1'
    script.write_text(text, encoding='utf-8', newline='\n')
    path = out / 'selected-contracts.json'
    consumed = [identity(Path(__file__)),identity(ROOT/'tools/read_global_events_contracts.ps1'),identity(ROOT/'tools/recover_renderstack_bloom_pair.py'),identity(ROOT/'src/RenderStack/.type-reference-map.json'),identity(GAME/'SPT_Runtime/Mono.Cecil.dll'),identity(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),identity(script),identity(assemblyPath)]
    run(['pwsh', '-NoProfile', '-File', str(script), '-CecilPath', str(GAME / 'SPT_Runtime/Mono.Cecil.dll'), '-OriginalPath', str(GAME / 'IL2CPP Dump/DummyDll/RenderStack.dll'), '-RecoveredPath', str(assemblyPath), '-OutputPath', str(path)], out / 'contracts.log')
    raw = path.read_bytes(); record = identity(path)
    if hashlib.sha256(raw).hexdigest() != record['sha256']: raise ValueError('Contract JSON changed on consumption')
    consumed.append(record); recheck(consumed)
    a,b=json.loads(raw.decode('utf-8-sig'))
    for token in ENUM_TOKENS:
        t=next(t for t in b['types']if t['originalToken']==f'0x{token:08X}')
        if next(f for f in t['fields']if f['name']=='value__')['originalToken']is not None:raise ValueError('Compiler enum backing field gained applied logical token')
    for low in INITIALIZERS:
        t=next(t for t in native['declarations']if any(m['token']==(0x06000000|low)for m in t['methods']))
        source=next(t2 for t2 in b['types']if t2['originalToken']==f"0x{t['token']:08X}")
        m=next(m for m in source['methods']if m['signature']=='System.Void '+source['name']+'::.cctor()')
        if m['originalToken']is not None:raise ValueError('Compiler field initializer gained applied logical token')
    return a,b,consumed


def bind_native(original,native):
    types={t['originalToken']:t for t in original['types']};bindings=[];field_bindings=[]
    if {t['token']for t in native['declarations']}!=TOKENS or len(types)!=10 or len(original['types'])!=10:raise ValueError('Exact ten Bloom pair type inventory differs')
    reference={int(t['originalToken'],16):t for t in json.loads((ROOT/'src/RenderStack/.type-reference-map.json').read_text())['types']}
    for t in native['declarations']:
        token=f"0x{t['token']:08X}";p=types.get(token);name=owner(t);mapped=reference.get(t['token'])
        if not p or not mapped or p['name']!=name or mapped['name']!=name or mapped['primarySourcePath']!=SOURCE_BY_TOKEN[t['token']]or p['flags']!=t['flags']:raise ValueError('Native/original/map Bloom pair type token/name/flags differs')
        parent=type_name(t['parentTypeContract'])
        if(t['parentTypeContract']['index']if t['parentTypeContract']else-1)!=t['parentIndex']or(t['declaringTypeContract']['index']if t['declaringTypeContract']else-1)!=t['declaringTypeIndex']:raise ValueError('Original hierarchy typeIndex/descriptor backlink differs')
        if t['token']in ENUM_TOKENS:
            first=t['fields'][0]
            if not t['bitfield']&2 or parent!='System.Int32'or first['token']!=ENUM_TOKENS[t['token']]or first['name']!='value__'or type_name(first['typeContract'])!=parent:raise ValueError('Exact enum underlying/runtime-parent identity differs')
            parent='System.Enum'
        if p['parent']!=parent or p['interfaces']!=[type_name(c)for c in t['interfaceTypeContracts']]:raise ValueError('Native/original Bloom pair hierarchy differs')
        if p['genericParameters']or t['genericContainerIndex']!=-1:raise ValueError('Selected Bloom pair type unexpectedly generic')
        methods={m['originalToken']:m for m in p['methods']};fields={f['originalToken']:f for f in p['fields']};props={r['originalToken']:r for r in p['properties']};signatures={}
        if len(methods)!=t['method_count']or len(fields)!=t['field_count']or len(props)!=t['property_count']or p['events']or t['event_count']:raise ValueError('Exact selected member/event inventory differs')
        for ordinal,m in enumerate(t['methods']):
            if m['declaringType']!=t['typeDefinitionIndex']or m['methodIndex']!=t['methodStart']+ordinal:raise ValueError('Original native method owner/index backlink differs')
            if m['returnType']!=m['returnTypeContract']['index']or any(p['typeIndex']!=p['typeContract']['index']for p in m['parameters']):raise ValueError('Original method typeIndex/descriptor backlink differs')
            key=f"0x{m['token']:08X}";before=methods.get(key)
            signature=type_name(m['returnTypeContract'])+' '+name+'::'+m['name']+'('+','.join(type_name(q['typeContract'])for q in m['parameters'])+')'
            if not before or(before['signature'],before['flags'],before['implementationFlags'],before['returnFlags'])!=(signature,m['flags'],m['iflags'],int(m['returnTypeContract']['attrs'],16)):raise ValueError('Native/original Bloom pair method token/owner/full signature/flags differs: '+key)
            generics=m['genericParameters'];container=m['genericContainer']
            if len(before['genericParameters'])!=len(generics)or bool(generics)!=(m['genericContainerIndex']>=0):raise ValueError('Original generic arity/container differs')
            if generics and(container['ownerIndex']!=m['methodIndex']or not container['is_method']or container['type_argc']!=len(generics)):raise ValueError('Original generic method owner/kind/arity differs')
            for index,(a,g)in enumerate(zip(before['genericParameters'],generics)):
                if a['name']!=g['name']or a['flags']!=g['flags']or a['constraints']!=[type_name(c)for c in g['constraints']]or g['num']!=index or g['genericParameterIndex']!=container['genericParameterStart']+index or g['ownerIndex']!=m['genericContainerIndex']:raise ValueError('Original generic name/flags/constraint/index differs')
            variables={g['genericParameterIndex']:g for g in generics}
            def variable(c):
                if c['kind']in {'VAR','MVAR'}:
                    g=variables.get(c['genericParameterIndex'])
                    if not g or c['kind']!='MVAR'or c['name']!=g['name']or c['genericParameterNumber']!=g['num']:raise ValueError('Original generic variable owner/position differs')
                for key in ['element','definition','declaringType']:
                    if key in c:variable(c[key])
                for value in c.get('arguments',[]):variable(value)
            variable(m['returnTypeContract'])
            for p in m['parameters']:variable(p['typeContract'])
            if len(before['parameters'])!=len(m['parameters']):raise ValueError('Native/original Bloom pair method parameter arity differs')
            for a,b in zip(before['parameters'],m['parameters']):
                if a['hasConstant']or a['constant']is not None:raise ValueError('Unexpected original Bloom pair parameter Constant without metadata default')
                if(a['name'],a['type'],a['flags'])!=(b['name'],type_name(b['typeContract']),int(b['typeContract']['attrs'],16)):raise ValueError('Native/original Bloom pair parameter name/type/flags differs')
            signatures[m['token']]=signature;bindings.append({'originalToken':key,'dummyToken':before['token'],'declaringType':name,'originalSignature':signature,'methodIndex':m['methodIndex'],'typeDefinitionIndex':t['typeDefinitionIndex']})
        for ordinal,f in enumerate(t['fields']):
            if f['fieldIndex']!=t['fieldStart']+ordinal:raise ValueError('Original native field owner/index range differs')
            if f['typeIndex']!=f['typeContract']['index']:raise ValueError('Original field typeIndex/descriptor backlink differs')
            before=fields.get(f"0x{f['token']:08X}")
            if not before or(before['name'],before['type'],before['flags'])!=(f['name'],type_name(f['typeContract']),int(f['typeContract']['attrs'],16)):raise ValueError('Native/original Bloom pair field token/name/type/flags differs')
            if 'default'in f:
                if not before['hasConstant']or(struct.pack('<f',before['constant'])!=struct.pack('<f',f['default']['value'])if f['typeContract']['kind']=='R4'else before['constant']!=f['default']['value']):raise ValueError('Native/original Bloom pair literal differs')
            elif before['hasConstant']:raise ValueError('Unexpected original Bloom pair field Constant')
            field_bindings.append({'originalToken':f"0x{f['token']:08X}",'declaringType':name,'field':f['name'],'type':type_name(f['typeContract']),'flags':before['flags'],'nativeOffset':f['nativeOffset']})
        for prop in t['properties']:
            before=props.get(f"0x{prop['token']:08X}")
            if not before or(before['name'],before['type'],before['flags'],before['get'],before['set'])!=(prop['name'],type_name(prop['typeContract']),prop['attrs'],signatures.get(prop['getterToken']),signatures.get(prop['setterToken'])):raise ValueError('Native/original Bloom pair property token/name/type/accessor differs')
    defaults={(r['originalMethodToken'],r['parameter']):r for r in native['parameterDefaults']}
    if defaults:raise ValueError('New Bloom pair parameter defaults require explicit metadata-bound Constant handling')
    if len(bindings)!=45 or len(field_bindings)!=54:raise ValueError('Exact45 method/54 field inventory differs')
    return bindings,field_bindings


def exact_initializer(method,type_record,low):
    name,assignments,_=INITIALIZERS[low];expected=[]
    if type_record['name'].rsplit('.',1)[-1]!=name or not type_record['flags']&0x100000:raise ValueError('Exact implicit ID initializer owner/BeforeFieldInit differs')
    for field,expression in assignments.items():
        match=re.fullmatch(r'Shader\.PropertyToID\("([^"\n]+)"\)',expression)
        if not match:raise ValueError('Expected shader ID initializer expression changed')
        expected+=['ldstr "'+match[1]+'"','call System.Int32 UnityEngine.Shader::PropertyToID(System.String)','stsfld System.Int32 '+type_record['name']+'::'+field]
    expected.append('ret')
    actual=[re.sub(r'^IL_[0-9A-Fa-f]+:\s*','',s)for s in method['body']]
    if actual!=expected or method['signature']!='System.Void '+type_record['name']+'::.cctor()'or(method['flags'],method['implementationFlags'])!=(6289,0)or method['parameters']or method['genericParameters']:raise ValueError('Exact ordered full implicit ID initializer IL differs')
    return expected


def compare_contracts(original,recovered,native):
    bindings,fields=bind_native(original,native);a=copy.deepcopy(original);b=copy.deepcopy(recovered);representations=[];aliases=[]
    old={t['originalToken']:t for t in a['types']};new={t['originalToken']:t for t in b['types']}
    if set(old)!=set(new)or len(b['types'])!=10:raise ValueError('Exact source Bloom pair type/token inventory differs')
    cache=new['0x020000C3']
    if old['0x020000C3']['name']!=CACHE_ORIGINAL or cache['name']!=CACHE_SOURCE:raise ValueError('Exact cache type token/name alias differs')
    aliases.append({'originalTypeToken':'0x020000C3','originalName':CACHE_ORIGINAL,'sourceName':CACHE_SOURCE})
    # This exact full-name legal identifier alias can occur in declarations.
    def normalize(value):
        if isinstance(value,str):return value.replace(CACHE_SOURCE,CACHE_ORIGINAL)
        if isinstance(value,list):return [normalize(v)for v in value]
        if isinstance(value,dict):return {k:normalize(v)for k,v in value.items()}
        return value
    b=normalize(b);new={t['originalToken']:t for t in b['types']}
    seen_aliases=set()
    for t in new.values():
        prior=old[t['originalToken']];original_fields={f['originalToken']:f for f in prior['fields']}
        for f in t['fields']:
            if f['originalToken']is None:continue
            token=int(f['originalToken'],16)
            if token in FIELD_ALIASES:
                original_name,source_name=FIELD_ALIASES[token]
                if original_fields[f['originalToken']]['name']!=original_name or f['name']!=source_name:raise ValueError('Exact token-bound Bloom pair field alias differs')
                f['name']=original_name;seen_aliases.add(token);aliases.append({'originalFieldToken':f['originalToken'],'declaringType':t['name'],'originalName':original_name,'sourceName':source_name})
    if seen_aliases!=set(FIELD_ALIASES):raise ValueError('Exact backing fields/cache field alias inventory differs')
    for type_token,field_token in ENUM_TOKENS.items():
        enum=new[f'0x{type_token:08X}'];underlying=next((f for f in enum['fields']if f['name']=='value__'),None)
        if not underlying or underlying['originalToken']not in(None,f'0x{field_token:08X}')or(underlying['type'],underlying['flags'],underlying['hasConstant'],underlying['constant'],underlying['attributes'])!=('System.Int32',1542,False,None,[]):raise ValueError('Exact compiler enum value__ representation differs')
        representations.append({'originalFieldToken':f'0x{field_token:08X}','originalTypeToken':f'0x{type_token:08X}','sourceOriginalToken':underlying['originalToken'],'reason':'C# compiler supplies exact unannotatable enum value__ field; native parentIndex is underlying Int32, runtime/Cecil parent is System.Enum.'})
        underlying['originalToken']=f'0x{field_token:08X}'
    for low in INITIALIZERS:
        token=f'0x{0x06000000|low:08X}';prior_type=next(t for t in old.values()if any(m['originalToken']==token for m in t['methods']));current=new[prior_type['originalToken']]
        expected_signature='System.Void '+current['name']+'::.cctor()';matches=[m for m in current['methods']if m['signature']==expected_signature]
        if len(matches)!=1:raise ValueError('Exact implicit ID initializer signature inventory differs')
        method=matches[0];ops=exact_initializer(method,current,low)
        if method['originalToken']not in(None,token):raise ValueError('Implicit initializer has another original token')
        representations.append({'originalMethodToken':token,'signature':expected_signature,'sourceOriginalToken':method['originalToken'],'requiredFullOrderedIL':ops,'reason':'Compiler-owned field initializer preserves original BeforeFieldInit; logical token bound only by exact original signature and full ordered IL.'})
        method['originalToken']=token
    property_count=0
    for token,p in old.items():
        q=new[token]
        for category,key in [('methods','signature'),('fields','name'),('properties','name'),('events','name')]:
            owners={r['originalToken']:r[key]for r in p[category]}
            if len(owners)!=len(p[category])or len(q[category])!=len(p[category])or any(owners.get(r['originalToken'])!=r[key]for r in q[category]):raise ValueError('Strict per-declaration Bloom pair Token-to-owner/signature differs')
            for r in[p,q]:r[category].sort(key=lambda z:z[key])
        property_count+=len(p['properties'])
        if shape(p)!=shape(q):raise ValueError('Strict full original/source Bloom pair declaration differs: '+p['name'])
    return {'types':10,'methods':45,'fields':54,'properties':property_count,'nativeOriginalMethodBindings':bindings,'nativeOriginalFieldBindings':fields,'exactIdentifierAliases':aliases,'compilerOwnedRepresentations':representations,'scope':'Strict native-to-original-Cecil-to-source per-declaration tokens/owners/full signatures/flags/iflags/attributes/defaults/constraints/hierarchy/properties. Only listed exact source identifiers and four enum/two initializer compiler representations are normalized; no blanket flag/attribute masking.'}


def negative_guards(original,recovered,native):
    saved=copy.deepcopy([original,recovered,native]);guards=[]
    def reject(label,work):
        try:work()
        except(ValueError,KeyError,IndexError,TypeError,StopIteration):guards.append({'name':label,'status':'passed'});return
        raise ValueError('Bloom pair declaration negative accepted: '+label)
    def method(r,token):return next(m for t in r['types']for m in t['methods']if m['originalToken']==token)
    def typ(r,token):return next(t for t in r['types']if t['originalToken']==token)
    def mutate(label,side,change):
        a,b,n=copy.deepcopy(original),copy.deepcopy(recovered),copy.deepcopy(native);change({'original':a,'source':b,'native':n}[side]);reject(label,lambda:compare_contracts(a,b,n))
    for label,key,value in [('type flags','flags',1),('type token','originalToken','0x020000C6'),('type hierarchy','parent','System.ValueType')]:mutate(label,'source',lambda r,k=key,v=value:typ(r,'0x020000C2').__setitem__(k,v))
    for label,key,value in [('method token','originalToken','0x06000545'),('method flags','flags',0),('method iflags','implementationFlags',1),('return attrs','returnAttributes',['invented'])]:mutate(label,'source',lambda r,k=key,v=value:method(r,'0x06000544').__setitem__(k,v))
    mutate('parameter flags','source',lambda r:method(r,'0x06000544')['parameters'][0].__setitem__('flags',1))
    mutate('parameter default','source',lambda r:method(r,'0x06000544')['parameters'][0].__setitem__('hasConstant',True))
    mutate('source field token','source',lambda r:typ(r,'0x020000C2')['fields'][0].__setitem__('originalToken','0x040005F1'))
    mutate('source property token','source',lambda r:typ(r,'0x020000C2')['properties'][0].__setitem__('originalToken','0x17000247'))
    mutate('original method token','original',lambda r:method(r,'0x06000544').__setitem__('originalToken','0x06000545'))
    mutate('original field token','original',lambda r:typ(r,'0x020000C2')['fields'][0].__setitem__('originalToken','0x040005F1'))
    mutate('native method backlink','native',lambda n:n['declarations'][0]['methods'][0].__setitem__('declaringType',-1))
    mutate('native field range','native',lambda n:n['declarations'][0]['fields'][0].__setitem__('fieldIndex',-1))
    for token in ENUM_TOKENS:mutate('enum backing flags '+hex(token),'source',lambda r,k=token:next(f for f in typ(r,f'0x{k:08X}')['fields']if f['name']=='value__').__setitem__('flags',0))
    for logical in [False,True]:
        for label,edit in [('ID operand',lambda m:m['body'].__setitem__(0,'IL_0000: ldstr "_WrongProperty"')),('ID order',lambda m:m['body'].__setitem__(slice(0,6),m['body'][3:6]+m['body'][:3]))]:
            b=copy.deepcopy(recovered);m=next(m for m in typ(b,'0x020000C2')['methods']if'::.cctor()'in m['signature'])
            if logical:m['originalToken']='0x06000546'
            edit(m);reject(label+' logical='+str(logical),lambda:compare_contracts(original,b,native))
    compare_contracts(original,recovered,native)
    if [original,recovered,native]!=saved:raise ValueError('Strict declaration comparison changed retained raw inputs')
    return {'status':'passed','guards':guards,'rawInputsUnchanged':True}
