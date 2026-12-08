"""Strict independent declarations for the eight original color-grading types.

Only exact compiler enum/cctor representations and explicitly token-bound legal
identifier repairs are normalized. Retained inputs are never mutated.
"""
import copy,hashlib,json,re,struct
from pathlib import Path
from inspect_buffers_recovery import identity
from inspect_renderstack_camera_resources_recovery import run,shape
from inspect_renderstack_camera_renderer_recovery import type_name as base_type_name
from recover_renderstack_color_grading import SOURCES,INITIALIZERS as RAW_INITIALIZERS,FIELD_INITIALIZERS
ENUMS=[SOURCES['ECorrectionMode']]
INITIALIZERS={low:(name,{field:'Shader.PropertyToID("'+literal+'")'for field,literal in fields.items()},None)for low,(name,fields)in RAW_INITIALIZERS.items()}
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
TOKENS=set(range(0x020000B1,0x020000B9))
CACHE_ORIGINAL='RenderStackStructure.ImageEffects.ColorCorrectionStructure.ColorCorrection/<>O'
CACHE_SOURCE='RenderStackStructure.ImageEffects.ColorCorrectionStructure.ColorCorrection/_003C_003EO'
ENUM_TOKENS={0x020000B5:0x0400059B}
FIELD_ALIASES={0x04000597:('<0>__Normalize','_003C0_003E__Normalize')}
SOURCE_BY_TOKEN={0x020000B1:SOURCES['ColorCorrection'],0x020000B2:SOURCES['ColorCorrection'],0x020000B3:SOURCES['ColorCorrectionHelper'],0x020000B4:SOURCES['ColorCorrectionMath'],0x020000B5:SOURCES['ECorrectionMode'],0x020000B6:SOURCES['ColorCorrectionProfile'],0x020000B7:SOURCES['ColorCorrectionSettings'],0x020000B8:SOURCES['ColorCorrectionWheelAttribute']}


def type_name(c):
    if c is None:return None
    primitives={'VOID':'Void','BOOLEAN':'Boolean','CHAR':'Char','I1':'SByte','U1':'Byte','I2':'Int16','U2':'UInt16','I4':'Int32','U4':'UInt32','I8':'Int64','U8':'UInt64','R4':'Single','R8':'Double','I':'IntPtr','U':'UIntPtr','STRING':'String','OBJECT':'Object'}
    if c['kind']in primitives and(c.get('namespace'),c.get('name'))!=('System',primitives[c['kind']]):raise ValueError('Native grading primitive kind/name identity differs')
    if c['kind']=='PTR':return type_name(c['element'])+'*'+('&'if c.get('byref')else '')
    if c['kind']=='GENERICINST':return type_name(c['definition'])+'<'+','.join(type_name(q)for q in c['arguments'])+'>'+('&'if c.get('byref')else '')
    return base_type_name(c)


def owner(t):
    return type_name(t['declaringTypeContract'])+'/'+t['name']if t['declaringTypeContract']else t['namespace']+'.'+t['name']


def recheck(rows):
    for r in rows:
        if identity(Path(r['path']))['sha256']!=r['sha256']:raise ValueError('Consumed grading contract input changed: '+r['path'])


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
    consumed = [identity(Path(__file__)),identity(ROOT/'tools/read_global_events_contracts.ps1'),identity(ROOT/'tools/recover_renderstack_color_grading.py'),identity(ROOT/'src/RenderStack/.type-reference-map.json'),identity(GAME/'SPT_Runtime/Mono.Cecil.dll'),identity(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),identity(script),identity(assemblyPath)]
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
    if {t['token']for t in native['declarations']}!=TOKENS or len(types)!=8 or len(original['types'])!=8:raise ValueError('Exact eight grading type inventory differs')
    reference={int(t['originalToken'],16):t for t in json.loads((ROOT/'src/RenderStack/.type-reference-map.json').read_text())['types']}
    for t in native['declarations']:
        token=f"0x{t['token']:08X}";p=types.get(token);name=owner(t);mapped=reference.get(t['token'])
        if not p or not mapped or p['name']!=name or mapped['name']!=name or mapped['primarySourcePath']!=SOURCE_BY_TOKEN[t['token']]or p['flags']!=t['flags']:raise ValueError('Native/original/map grading type token/name/flags differs')
        parent=type_name(t['parentTypeContract'])
        if t['token']in ENUM_TOKENS:
            first=t['fields'][0]
            if not t['bitfield']&2 or parent!='System.Int32'or first['token']!=ENUM_TOKENS[t['token']]or first['name']!='value__'or type_name(first['typeContract'])!=parent:raise ValueError('Exact enum underlying/runtime-parent identity differs')
            parent='System.Enum'
        if p['parent']!=parent or p['interfaces']!=[type_name(c)for c in t['interfaceTypeContracts']]:raise ValueError('Native/original grading hierarchy differs')
        if p['genericParameters']or t['genericContainerIndex']!=-1:raise ValueError('Selected grading type unexpectedly generic')
        methods={m['originalToken']:m for m in p['methods']};fields={f['originalToken']:f for f in p['fields']};props={r['originalToken']:r for r in p['properties']};signatures={}
        if len(methods)!=t['method_count']or len(fields)!=t['field_count']or len(props)!=t['property_count']or p['events']or t['event_count']:raise ValueError('Exact selected member/event inventory differs')
        for m in t['methods']:
            key=f"0x{m['token']:08X}";before=methods.get(key)
            signature=type_name(m['returnTypeContract'])+' '+name+'::'+m['name']+'('+','.join(type_name(q['typeContract'])for q in m['parameters'])+')'
            if not before or(before['signature'],before['flags'],before['implementationFlags'],before['returnFlags'])!=(signature,m['flags'],m['iflags'],int(m['returnTypeContract']['attrs'],16)):raise ValueError('Native/original grading method token/owner/full signature/flags differs: '+key)
            if before['genericParameters']or m['genericContainerIndex']!=-1 or m['genericParameters']or m['genericContainer']is not None:raise ValueError('Selected grading method unexpectedly generic')
            if len(before['parameters'])!=len(m['parameters']):raise ValueError('Native/original grading method parameter arity differs')
            for a,b in zip(before['parameters'],m['parameters']):
                if a['hasConstant']or a['constant']is not None:raise ValueError('Unexpected original grading parameter Constant without metadata default')
                if(a['name'],a['type'],a['flags'])!=(b['name'],type_name(b['typeContract']),int(b['typeContract']['attrs'],16)):raise ValueError('Native/original grading parameter name/type/flags differs')
            signatures[m['token']]=signature;bindings.append({'originalToken':key,'dummyToken':before['token'],'declaringType':name,'originalSignature':signature,'methodIndex':m['methodIndex'],'typeDefinitionIndex':t['typeDefinitionIndex']})
        for f in t['fields']:
            before=fields.get(f"0x{f['token']:08X}")
            if not before or(before['name'],before['type'],before['flags'])!=(f['name'],type_name(f['typeContract']),int(f['typeContract']['attrs'],16)):raise ValueError('Native/original grading field token/name/type/flags differs')
            if 'default'in f:
                if not before['hasConstant']or(struct.pack('<f',before['constant'])!=struct.pack('<f',f['default']['value'])if f['typeContract']['kind']=='R4'else before['constant']!=f['default']['value']):raise ValueError('Native/original grading literal differs')
            elif before['hasConstant']:raise ValueError('Unexpected original grading field Constant')
            field_bindings.append({'originalToken':f"0x{f['token']:08X}",'declaringType':name,'field':f['name'],'type':type_name(f['typeContract']),'flags':before['flags'],'nativeOffset':f['nativeOffset']})
        for prop in t['properties']:
            before=props.get(f"0x{prop['token']:08X}")
            if not before or(before['name'],before['type'],before['flags'],before['get'],before['set'])!=(prop['name'],type_name(prop['typeContract']),prop['attrs'],signatures.get(prop['getterToken']),signatures.get(prop['setterToken'])):raise ValueError('Native/original grading property token/name/type/accessor differs')
    defaults={(r['originalMethodToken'],r['parameter']):r for r in native['parameterDefaults']}
    if defaults:raise ValueError('New grading parameter defaults require explicit metadata-bound Constant handling')
    if len(bindings)!=51 or len(field_bindings)!=82:raise ValueError('Exact51 method/82 field inventory differs')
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


def instance_initializers(record):
    types={t['originalToken']:t for t in record['types']}
    profile=types['0x020000B6'];owner=profile['name']
    method=next(m for m in profile['methods']if m['originalToken']=='0x06000508')
    expected=[]
    for field,expression in FIELD_INITIALIZERS['ColorCorrectionProfile'].items():
        expected.append('ldarg.0')
        if expression=='AnimationCurve.Linear(0f, 0f, 1f, 1f)':
            expected+=['ldc.r4 0','ldc.r4 0','ldc.r4 1','ldc.r4 1','call UnityEngine.AnimationCurve UnityEngine.AnimationCurve::Linear(System.Single,System.Single,System.Single,System.Single)','stfld UnityEngine.AnimationCurve '+owner+'::'+field]
        elif expression=='true':expected+=['ldc.i4.1','stfld System.Boolean '+owner+'::'+field]
        elif expression=='1f':expected+=['ldc.r4 1','stfld System.Single '+owner+'::'+field]
        elif expression=='Color.white':expected+=['call UnityEngine.Color UnityEngine.Color::get_white()','stfld UnityEngine.Color '+owner+'::'+field]
        else:raise ValueError('Unexpected grading profile initializer source expression')
    expected+=['ldarg.0','call System.Void RenderStackStructure.Data.ImageEffectProfile`1<RenderStackStructure.ImageEffects.ColorCorrectionStructure.ColorCorrection>::.ctor()','ret']
    actual=[re.sub(r'^IL_[0-9A-Fa-f]+:\s*','',op)for op in method['body']]
    if actual!=expected:raise ValueError('Full ordered grading profile allocations/publications/scalars/base initializer IL differs')
    effect=types['0x020000B1'];ctor=next(m for m in effect['methods']if m['originalToken']=='0x060004E0')
    prefix=['ldarg.0','ldc.i4.1','stfld System.Boolean '+effect['name']+'::_curvesDirty','ldarg.0','call System.Void System.Object::.ctor()']
    actual=[re.sub(r'^IL_[0-9A-Fa-f]+:\s*','',op)for op in ctor['body']]
    if FIELD_INITIALIZERS['ColorCorrection']!={'_curvesDirty':'true'}or actual[:len(prefix)]!=prefix:raise ValueError('Exact curvesDirty field initializer before base/profile reads differs')
    return [{'originalMethodToken':'0x06000508','requiredFullOrderedIL':expected,'scope':'All three Linear allocations publish in field order; enable/contrast/gamma/saturation/white default stores and generic base call are exact. Native/compiler scalar store reordering without intervening external calls is documented in the primary native/source proof.'},{'originalMethodToken':'0x060004E0','requiredOrderedPrefixIL':prefix,'scope':'Original dirty flag initializes before object base call and every profile read.'}]


def compare_contracts(original,recovered,native):
    bindings,fields=bind_native(original,native);a=copy.deepcopy(original);b=copy.deepcopy(recovered);representations=[];aliases=[];initializers=instance_initializers(b)
    old={t['originalToken']:t for t in a['types']};new={t['originalToken']:t for t in b['types']}
    if set(old)!=set(new)or len(b['types'])!=8:raise ValueError('Exact source grading type/token inventory differs')
    cache=new['0x020000B2']
    if old['0x020000B2']['name']!=CACHE_ORIGINAL or cache['name']!=CACHE_SOURCE:raise ValueError('Exact cache type token/name alias differs')
    aliases.append({'originalTypeToken':'0x020000B2','originalName':CACHE_ORIGINAL,'sourceName':CACHE_SOURCE})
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
                if original_fields[f['originalToken']]['name']!=original_name or f['name']!=source_name:raise ValueError('Exact token-bound grading field alias differs')
                f['name']=original_name;seen_aliases.add(token);aliases.append({'originalFieldToken':f['originalToken'],'declaringType':t['name'],'originalName':original_name,'sourceName':source_name})
    if seen_aliases!=set(FIELD_ALIASES):raise ValueError('Exact one cache field alias inventory differs')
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
            if len(owners)!=len(p[category])or len(q[category])!=len(p[category])or any(owners.get(r['originalToken'])!=r[key]for r in q[category]):raise ValueError('Strict per-declaration grading Token-to-owner/signature differs')
            for r in[p,q]:r[category].sort(key=lambda z:z[key])
        property_count+=len(p['properties'])
        if shape(p)!=shape(q):raise ValueError('Strict full original/source grading declaration differs: '+p['name'])
    return {'types':8,'methods':51,'fields':82,'properties':property_count,'nativeOriginalMethodBindings':bindings,'nativeOriginalFieldBindings':fields,'exactIdentifierAliases':aliases,'compilerOwnedRepresentations':representations,'sourceInstanceInitializers':initializers,'scope':'Strict native-to-original-Cecil-to-source per-declaration tokens/owners/full signatures/flags/iflags/attributes/defaults/constraints/hierarchy/properties. Only listed exact source identifiers and one enum/one initializer compiler representations are normalized; no blanket flag/attribute masking.'}


def negative_guards(original,recovered,native):
    """Replay strict declaration mutations without altering the retained inputs."""
    checks=[];raw=json.dumps([original,recovered,native],sort_keys=True)
    def reject(label,work):
        try:work()
        except(ValueError,KeyError,IndexError,TypeError,StopIteration):checks.append({'name':label,'status':'passed'});return
        raise ValueError('Grading strict declaration mutant accepted: '+label)
    def typ(r,token):return next(t for t in r['types']if t['originalToken']==token)
    def method(r,token):return next(m for t in r['types']for m in t['methods']if m['originalToken']==token)
    def mutate(label,side,change):
        a,b,n=copy.deepcopy(original),copy.deepcopy(recovered),copy.deepcopy(native);change({'original':a,'source':b,'native':n}[side]);reject(label,lambda:compare_contracts(a,b,n))
    compare_contracts(original,recovered,native)
    mutate('source type flags','source',lambda r:typ(r,'0x020000B1').__setitem__('flags',1))
    mutate('source type Token owner','source',lambda r:typ(r,'0x020000B1').__setitem__('originalToken','0x020000B6'))
    mutate('source method Token owner','source',lambda r:method(r,'0x060004E0').__setitem__('originalToken','0x060004E1'))
    mutate('source method flags','source',lambda r:method(r,'0x060004E0').__setitem__('flags',0))
    mutate('source method iflags','source',lambda r:method(r,'0x060004E0').__setitem__('implementationFlags',1))
    mutate('source method return attrs','source',lambda r:method(r,'0x060004E0').__setitem__('returnAttributes',['invented']))
    mutate('source parameter flags','source',lambda r:method(r,'0x060004E0')['parameters'][0].__setitem__('flags',1))
    mutate('source parameter Constant','source',lambda r:method(r,'0x060004E0')['parameters'][0].__setitem__('hasConstant',True))
    mutate('source field Token owner','source',lambda r:typ(r,'0x020000B1')['fields'][0].__setitem__('originalToken','0x04000581'))
    mutate('source cache field alias','source',lambda r:typ(r,'0x020000B2')['fields'][0].__setitem__('name','OtherNormalize'))
    mutate('source cache type alias','source',lambda r:typ(r,'0x020000B2').__setitem__('name',CACHE_SOURCE+'Other'))
    mutate('source property Token owner','source',lambda r:typ(r,'0x020000B1')['properties'][0].__setitem__('originalToken','0x1700009C'))
    mutate('original method annotation','original',lambda r:method(r,'0x060004E0').__setitem__('originalToken','0x060004E1'))
    mutate('original field annotation','original',lambda r:typ(r,'0x020000B1')['fields'][0].__setitem__('originalToken','0x04000581'))
    mutate('native primitive kind/name','native',lambda r:next(m for t in r['declarations']for m in t['methods']if m['token']==0x060004DB)['returnTypeContract'].__setitem__('kind','I4'))
    mutate('readonly IsNeutral parameter flags','source',lambda r:method(r,'0x060004F3')['parameters'][0].__setitem__('flags',0))
    mutate('readonly IsNeutral parameter attribute','source',lambda r:method(r,'0x060004F3')['parameters'][0].__setitem__('attributes',[]))
    mutate('profile curve allocation order','source',lambda r:method(r,'0x06000508')['body'].__setitem__(6,'IL_001a: stfld UnityEngine.AnimationCurve RenderStackStructure.ImageEffects.ColorCorrectionStructure.ColorCorrectionProfile::_greenChannel'))
    mutate('profile curve allocation argument','source',lambda r:method(r,'0x06000508')['body'].__setitem__(1,'IL_0001: ldc.r4 1'))
    mutate('profile base before defaults','source',lambda r:method(r,'0x06000508')['body'].reverse())
    mutate('effect dirty initializer flag','source',lambda r:method(r,'0x060004E0')['body'].__setitem__(1,'IL_0001: ldc.i4.0'))
    for token in ENUM_TOKENS:
        mutate('enum backing flags '+hex(token),'source',lambda r,t=token:next(f for f in typ(r,f'0x{t:08X}')['fields']if f['name']=='value__').__setitem__('flags',0))
    for low in INITIALIZERS:
        token=f'0x{0x06000000|low:08X}';type_token=next(t['originalToken']for t in original['types']if any(m['originalToken']==token for m in t['methods']))
        for logical in [False,True]:
            b=copy.deepcopy(recovered);owner_record=typ(b,type_token);m=next(m for m in owner_record['methods']if '::.cctor()'in m['signature'])
            if logical:m['originalToken']=token
            m['body'][0]='IL_0000: ldstr "_WrongProperty"'
            reject('ID initializer operand '+token+' logical='+str(logical),lambda:compare_contracts(original,b,native))
            b=copy.deepcopy(recovered);owner_record=typ(b,type_token);m=next(m for m in owner_record['methods']if '::.cctor()'in m['signature'])
            if logical:m['originalToken']=token
            m['body'][0],m['body'][3]=m['body'][3],m['body'][0]
            reject('ID initializer order '+token+' logical='+str(logical),lambda:compare_contracts(original,b,native))
    compare_contracts(original,recovered,native)
    if json.dumps([original,recovered,native],sort_keys=True)!=raw:raise ValueError('Grading comparisons mutated retained raw input records')
    return {'status':'passed','guards':checks,'rawInputsUnchanged':True}
