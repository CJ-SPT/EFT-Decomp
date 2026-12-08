"""Strict independent declarations for the eight original Digital Glitch types.

Only exact compiler enum/cctor representations and explicitly token-bound legal
identifier repairs are normalized. Retained inputs are never mutated.
"""
import copy,hashlib,json,re,struct
from pathlib import Path
from inspect_buffers_recovery import identity
from inspect_renderstack_camera_resources_recovery import run
from inspect_renderstack_camera_renderer_recovery import type_name as base_type_name
from recover_renderstack_digital_glitch import SOURCES,INITIALIZERS as RAW_INITIALIZERS,FIELD_INITIALIZERS
ENUMS=[]
INITIALIZERS={low:(name,{field:'Shader.PropertyToID("'+literal+'")'for field,literal in fields.items()},rva)for low,(name,fields,rva)in RAW_INITIALIZERS.items()}
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
TOKENS=set(range(0x02000099,0x0200009D))
CACHE_SOURCE='__NoDigitalGlitchCacheType__'
ENUM_TOKENS={}
FIELD_ALIASES={0x04000492:('Started','m_Started'),0x04000493:('Completed','m_Completed'),0x04000494:('Stopped','m_Stopped'),0x04000495:('<IsEnabled>k__BackingField','IsEnabled__BackingField')}
SOURCE_BY_TOKEN={0x02000099:SOURCES['DigitalGlitch'],0x0200009A:SOURCES['DigitalGlitchIds'],0x0200009B:SOURCES['DigitalGlitchProfile'],0x0200009C:SOURCES['DigitalGlitchUtils']}


def shape(value):
    if isinstance(value,list):return[shape(v)for v in value]
    if isinstance(value,dict):return{k:shape(v)for k,v in value.items()if k not in{'token','body','bodyExceptionHandlers'}}
    return value


def type_name(c):
    if c is None:return None
    primitives={'VOID':'Void','BOOLEAN':'Boolean','CHAR':'Char','I1':'SByte','U1':'Byte','I2':'Int16','U2':'UInt16','I4':'Int32','U4':'UInt32','I8':'Int64','U8':'UInt64','R4':'Single','R8':'Double','I':'IntPtr','U':'UIntPtr','STRING':'String','OBJECT':'Object'}
    if c['kind']in primitives and(c.get('namespace'),c.get('name'))!=('System',primitives[c['kind']]):raise ValueError('Native glitch primitive kind/name identity differs')
    if c['kind']=='PTR':return type_name(c['element'])+'*'+('&'if c.get('byref')else '')
    if c['kind']=='GENERICINST':return type_name(c['definition'])+'<'+','.join(type_name(q)for q in c['arguments'])+'>'+('&'if c.get('byref')else '')
    return base_type_name(c)


def owner(t):
    return type_name(t['declaringTypeContract'])+'/'+t['name']if t['declaringTypeContract']else t['namespace']+'.'+t['name']


def recheck(rows):
    for r in rows:
        if identity(Path(r['path']))['sha256']!=r['sha256']:raise ValueError('Consumed glitch contract input changed: '+r['path'])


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
    changes.append(('body=@($_.Body.Instructions', "bodyExceptionHandlers=@($_.Body.ExceptionHandlers | ForEach-Object {[ordered]@{kind=[string]$_.HandlerType;catchType=if($_.CatchType){$_.CatchType.FullName}else{$null};tryStart=[int]$_.TryStart.Offset;tryEnd=if($_.TryEnd){[int]$_.TryEnd.Offset}else{-1};handlerStart=[int]$_.HandlerStart.Offset;handlerEnd=if($_.HandlerEnd){[int]$_.HandlerEnd.Offset}else{-1};filterStart=if($_.FilterStart){[int]$_.FilterStart.Offset}else{-1}}});body=@($_.Body.Instructions"))
    for before, after in changes:
        if text.count(before) != 1: raise ValueError('Contract reader template changed: ' + before)
        text = text.replace(before, after)
    script = out / 'read-selected-contracts.ps1'
    script.write_text(text, encoding='utf-8', newline='\n')
    path = out / 'selected-contracts.json'
    consumed = [identity(Path(__file__)),identity(ROOT/'tools/read_global_events_contracts.ps1'),identity(ROOT/'tools/recover_renderstack_digital_glitch.py'),identity(ROOT/'src/RenderStack/.type-reference-map.json'),identity(GAME/'SPT_Runtime/Mono.Cecil.dll'),identity(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),identity(script),identity(assemblyPath)]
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
    if {t['token']for t in native['declarations']}!=TOKENS or len(types)!=4 or len(original['types'])!=4:raise ValueError('Exact eight glitch type inventory differs')
    reference={int(t['originalToken'],16):t for t in json.loads((ROOT/'src/RenderStack/.type-reference-map.json').read_text())['types']}
    for t in native['declarations']:
        token=f"0x{t['token']:08X}";p=types.get(token);name=owner(t);mapped=reference.get(t['token'])
        if not p or not mapped or p['name']!=name or mapped['name']!=name or mapped['primarySourcePath']!=SOURCE_BY_TOKEN[t['token']]or p['flags']!=t['flags']:raise ValueError('Native/original/map glitch type token/name/flags differs')
        parent=type_name(t['parentTypeContract'])
        if t['token']in ENUM_TOKENS:
            first=t['fields'][0]
            if not t['bitfield']&2 or parent!='System.Int32'or first['token']!=ENUM_TOKENS[t['token']]or first['name']!='value__'or type_name(first['typeContract'])!=parent:raise ValueError('Exact enum underlying/runtime-parent identity differs')
            parent='System.Enum'
        if p['parent']!=parent or p['interfaces']!=[type_name(c)for c in t['interfaceTypeContracts']]:raise ValueError('Native/original glitch hierarchy differs')
        if p['genericParameters']or t['genericContainerIndex']!=-1:raise ValueError('Selected glitch type unexpectedly generic')
        methods={m['originalToken']:m for m in p['methods']};fields={f['originalToken']:f for f in p['fields']};props={r['originalToken']:r for r in p['properties']};signatures={}
        if len(methods)!=t['method_count']or len(fields)!=t['field_count']or len(props)!=t['property_count']or len(p['events'])!=t['event_count']:raise ValueError('Exact selected member/event inventory differs')
        for m in t['methods']:
            key=f"0x{m['token']:08X}";before=methods.get(key)
            signature=type_name(m['returnTypeContract'])+' '+name+'::'+m['name']+'('+','.join(type_name(q['typeContract'])for q in m['parameters'])+')'
            if not before or(before['signature'],before['flags'],before['implementationFlags'],before['returnFlags'])!=(signature,m['flags'],m['iflags'],int(m['returnTypeContract']['attrs'],16)):raise ValueError('Native/original glitch method token/owner/full signature/flags differs: '+key)
            if before['genericParameters']or m['genericContainerIndex']!=-1 or m['genericParameters']or m['genericContainer']is not None:raise ValueError('Selected glitch method unexpectedly generic')
            if len(before['parameters'])!=len(m['parameters']):raise ValueError('Native/original glitch method parameter arity differs')
            for pi,(a,b) in enumerate(zip(before['parameters'],m['parameters'])):
                default=next((r for r in native['parameterDefaults']if r['originalMethodToken']==key and r['parameterIndex']==m['parameterStart']+pi),None)
                if a['hasConstant']!=(default is not None) or a['constant']!=(bool(default['value'])if default and b['typeContract']['kind']=='BOOLEAN'else default['value']if default else None):raise ValueError('Original glitch exact parameter Constant/default differs')
                if(a['name'],a['type'],a['flags'])!=(b['name'],type_name(b['typeContract']),int(b['typeContract']['attrs'],16)):raise ValueError('Native/original glitch parameter name/type/flags differs')
            signatures[m['token']]=signature;bindings.append({'originalToken':key,'dummyToken':before['token'],'declaringType':name,'originalSignature':signature,'methodIndex':m['methodIndex'],'typeDefinitionIndex':t['typeDefinitionIndex']})
        for f in t['fields']:
            before=fields.get(f"0x{f['token']:08X}")
            if not before or(before['name'],before['type'],before['flags'])!=(f['name'],type_name(f['typeContract']),int(f['typeContract']['attrs'],16)):raise ValueError('Native/original glitch field token/name/type/flags differs')
            if 'default'in f:
                if not before['hasConstant']or(struct.pack('<f',before['constant'])!=struct.pack('<f',f['default']['value'])if f['typeContract']['kind']=='R4'else before['constant']!=f['default']['value']):raise ValueError('Native/original glitch literal differs')
            elif before['hasConstant']:raise ValueError('Unexpected original glitch field Constant')
            field_bindings.append({'originalToken':f"0x{f['token']:08X}",'declaringType':name,'field':f['name'],'type':type_name(f['typeContract']),'flags':before['flags'],'nativeOffset':f['nativeOffset']})
        for prop in t['properties']:
            before=props.get(f"0x{prop['token']:08X}")
            if not before or(before['name'],before['type'],before['flags'],before['get'],before['set'])!=(prop['name'],type_name(prop['typeContract']),prop['attrs'],signatures.get(prop['getterToken']),signatures.get(prop['setterToken'])):raise ValueError('Native/original glitch property token/name/type/accessor differs')
        events={r['originalToken']:r for r in p['events']}
        for e in t['events']:
            before=events.get(f"0x{e['token']:08X}")
            if not before or(before['name'],before['type'],before['add'],before['remove'],before['raise'])!=(e['name'],type_name(e['typeContract']),signatures.get(e['adderToken']),signatures.get(e['removerToken']),signatures.get(e['raiserToken'])):raise ValueError('Exact original native event token/owner/type/accessor differs')
    defaults={(r['originalMethodToken'],r['parameter']):r['value']for r in native['parameterDefaults']}
    if defaults!={('0x06000415','invokeStoppedEvent'):1}:raise ValueError('Exact Stop(true) native default inventory differs')
    if len(bindings)!=61 or len(field_bindings)!=68:raise ValueError('Exact51 method/82 field inventory differs')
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
    types={t['originalToken']:t for t in record['types']};profile=types['0x0200009B'];owner_name=profile['name'];method=next(m for m in profile['methods']if m['originalToken']=='0x0600043E')
    code=[re.sub(r'^IL_[0-9A-Fa-f]+:\s*','',op)for op in method['body']];position=0;stores=[]
    for field,value in FIELD_INITIALIZERS['DigitalGlitchProfile'].items():
        if code[position]!='ldarg.0':raise ValueError('Profile initializer receiver/order differs')
        position+=1
        if value.startswith('new Color('):
            expected=['ldc.r4 0','ldc.r4 0','ldc.r4 0','ldc.r4 0.95','newobj System.Void UnityEngine.Color::.ctor(System.Single,System.Single,System.Single,System.Single)']
            for op in expected:
                actual=code[position];position+=1
                if op.startswith('ldc.r4 '):
                    if not actual.startswith('ldc.r4 ')or struct.pack('<f',float(actual[7:]))!=struct.pack('<f',float(op[7:])):raise ValueError('Profile color initializer scalar differs')
                elif actual!=op:raise ValueError('Profile exact Color constructor API differs')
            field_type='UnityEngine.Color'
        elif value.endswith('f'):
            actual=code[position];position+=1
            if not actual.startswith('ldc.r4 ')or struct.pack('<f',float(actual[7:]))!=struct.pack('<f',float(value[:-1])):raise ValueError('Profile initializer scalar bits/order differ')
            field_type='System.Single'
        else:
            actual=code[position];position+=1;expected=1 if value=='true'else int(value)
            opcode=actual.split(' ',1)
            number=int(opcode[1])if opcode[0]in{'ldc.i4','ldc.i4.s'}else -1 if actual=='ldc.i4.m1'else int(actual.removeprefix('ldc.i4.'))
            if number!=expected:raise ValueError('Profile initializer integer/bool bits differ')
            field_type='System.Boolean'if value=='true'else'System.Int32'
        if code[position]!='stfld '+field_type+' '+owner_name+'::'+field:raise ValueError('Profile initializer field publication differs')
        position+=1;stores.append(field)
    expected=['ldarg.0','call System.Void RenderStackStructure.Data.ImageEffectProfile`1<RenderStackStructure.ImageEffects.DigitalGlitchStructure.DigitalGlitch>::.ctor()','ret']
    if code[position:]!=expected:raise ValueError('Profile base call must follow all exact initializers')
    effect=types['0x02000099'];ctor=next(m for m in effect['methods']if m['originalToken']=='0x06000411');prefix=['ldarg.0','ldc.i4.m1','stfld System.Int32 '+effect['name']+'::_appliedBlurQuality','ldarg.0','call System.Void System.Object::.ctor()']
    if [re.sub(r'^IL_[0-9A-Fa-f]+:\s*','',op)for op in ctor['body']][:len(prefix)]!=prefix:raise ValueError('Applied blur quality initializes to -1 before base/profile reads')
    return {'status':'passed','profileStoreOrder':stores,'profileFullOrderedIL':code,'effectRequiredPrefixIL':prefix}


def compare_contracts(original,recovered,native):
    bindings,fields=bind_native(original,native);a=copy.deepcopy(original);b=copy.deepcopy(recovered);representations=[];aliases=[];initializers=instance_initializers(b)
    render=next(m for t in b['types']for m in t['methods']if m['originalToken']=='0x06000413')
    handlers=render['bodyExceptionHandlers']
    if len(handlers)!=1 or handlers[0]['kind']!='Finally'or handlers[0]['catchType']is not None or handlers[0]['filterStart']!=-1:raise ValueError('Original wrapper/abort EH must map to exactly one managed finally without user catches')
    handler=handlers[0];ops={int(re.match(r'IL_([0-9A-Fa-f]+):',op)[1],16):re.sub(r'^IL_[0-9A-Fa-f]+:\s*','',op)for op in render['body']}
    if not 0<=handler['tryStart']<handler['tryEnd']==handler['handlerStart']<handler['handlerEnd']or any(offset not in ops for offset in[handler['tryStart'],handler['tryEnd'],handler['handlerEnd']]):raise ValueError('Actual managed Render try/finally instruction boundaries differ')
    cleanup=[op for offset,op in ops.items()if handler['handlerStart']<=offset<handler['handlerEnd']]
    calls=[op for op in cleanup if op.startswith('call ')]
    expected=['call System.Boolean UnityEngine.Object::op_Implicit(UnityEngine.Object)','call System.Void UnityEngine.RenderTexture::ReleaseTemporary(UnityEngine.RenderTexture)']*2
    if calls!=expected or cleanup[-1]!='endfinally':raise ValueError('Actual Render finally must test Unity liveness and release first then second without an inner catch')
    allocations=[offset for offset,op in ops.items()if 'UnityEngine.RenderTexture::GetTemporary('in op]
    if len(allocations)!=2 or not all(handler['tryStart']<=offset<handler['tryEnd']for offset in allocations):raise ValueError('Both temporary allocations must be in the actual finally-protected scope')
    old={t['originalToken']:t for t in a['types']};new={t['originalToken']:t for t in b['types']}
    if set(old)!=set(new)or len(b['types'])!=4:raise ValueError('Exact source glitch type/token inventory differs')
    seen_aliases=set()
    for t in new.values():
        prior=old[t['originalToken']];original_fields={f['originalToken']:f for f in prior['fields']}
        for f in t['fields']:
            if f['originalToken']is None:continue
            token=int(f['originalToken'],16)
            if token in FIELD_ALIASES:
                original_name,source_name=FIELD_ALIASES[token]
                if original_fields[f['originalToken']]['name']!=original_name or f['name']!=source_name:raise ValueError('Exact token-bound glitch field alias differs')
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
            if len(owners)!=len(p[category])or len(q[category])!=len(p[category])or any(owners.get(r['originalToken'])!=r[key]for r in q[category]):raise ValueError('Strict per-declaration glitch Token-to-owner/signature differs')
            for r in[p,q]:r[category].sort(key=lambda z:z[key])
        property_count+=len(p['properties'])
        if shape(p)!=shape(q):raise ValueError('Strict full original/source glitch declaration differs: '+p['name'])
    return {'types':4,'methods':61,'fields':68,'properties':property_count,'events':3,'nativeOriginalMethodBindings':bindings,'nativeOriginalFieldBindings':fields,'exactIdentifierAliases':aliases,'compilerOwnedRepresentations':representations,'sourceInstanceInitializers':initializers,'sourceRenderExceptionHandlers':handlers,'requiredFinallyCalls':calls,'scope':'Strict native-to-original-Cecil-to-source per-declaration tokens/owners/full signatures/flags/iflags/attributes/defaults/constraints/hierarchy/properties/events. Only four exact legal field identifiers and the implicit18-ID initializer representation are normalized; no flag/attribute/default weakening. Render has one actual finally and no managed catches, matching original wrapper/abort cleanup scope.'}


def negative_guards(original,recovered,native):
    raw=copy.deepcopy([original,recovered,native]);guards=[]
    def reject(label,work):
        try:work()
        except(ValueError,KeyError,IndexError,TypeError,StopIteration):guards.append({'name':label,'status':'passed'});return
        raise ValueError('Digital Glitch strict mutant accepted: '+label)
    def typ(r,token):return next(t for t in r['types']if t['originalToken']==token)
    def method(r,token):return next(m for t in r['types']for m in t['methods']if m['originalToken']==token)
    def mutate(label,side,change):
        a,b,n=copy.deepcopy(raw);change({'original':a,'source':b,'native':n}[side]);reject(label,lambda:compare_contracts(a,b,n))
    compare_contracts(*raw)
    mutate('source type flag','source',lambda r:typ(r,'0x02000099').__setitem__('flags',1))
    mutate('source type owner Token','source',lambda r:typ(r,'0x02000099').__setitem__('originalToken','0x0200009B'))
    mutate('method owner Token','source',lambda r:method(r,'0x06000411').__setitem__('originalToken','0x06000412'))
    mutate('method flags','source',lambda r:method(r,'0x06000413').__setitem__('flags',0))
    mutate('method implementation flags','source',lambda r:method(r,'0x06000413').__setitem__('implementationFlags',1))
    mutate('return attributes','source',lambda r:method(r,'0x06000413').__setitem__('returnAttributes',['wrong']))
    mutate('exact Stop default value','source',lambda r:method(r,'0x06000415')['parameters'][0].__setitem__('constant',False))
    mutate('exact Stop default flags','source',lambda r:method(r,'0x06000415')['parameters'][0].__setitem__('flags',0))
    mutate('out parameter flag','source',lambda r:method(r,'0x0600041A')['parameters'][0].__setitem__('flags',0))
    mutate('field owner Token','source',lambda r:typ(r,'0x02000099')['fields'][0].__setitem__('originalToken','0x0400048D'))
    mutate('event backing alias','source',lambda r:next(f for f in typ(r,'0x02000099')['fields']if f['name']=='m_Started').__setitem__('name','StartedOther'))
    mutate('event accessor identity','source',lambda r:typ(r,'0x02000099')['events'][0].__setitem__('add','wrong'))
    mutate('event flags','source',lambda r:typ(r,'0x02000099')['events'][0].__setitem__('flags',1))
    mutate('event owner Token','source',lambda r:typ(r,'0x02000099')['events'][0].__setitem__('originalToken','0x14000005'))
    mutate('property accessor identity','source',lambda r:typ(r,'0x02000099')['properties'][0].__setitem__('get','wrong'))
    mutate('source field attr','source',lambda r:next(f for f in typ(r,'0x02000099')['fields']if f['name']=='m_Started').__setitem__('attributes',[]))
    mutate('original method annotation','original',lambda r:method(r,'0x06000411').__setitem__('originalToken','0x06000412'))
    mutate('native event accessor','native',lambda n:n['declarations'][0]['events'][0].__setitem__('adderToken',0x0600040A))
    mutate('native default Constant','native',lambda n:n['parameterDefaults'][0].__setitem__('value',False))
    mutate('profile store order','source',lambda r:method(r,'0x0600043E')['body'].reverse())
    mutate('quality initializer','source',lambda r:method(r,'0x06000411')['body'].__setitem__(1,'IL_0001: ldc.i4.0'))
    mutate('managed finally kind','source',lambda r:method(r,'0x06000413')['bodyExceptionHandlers'][0].__setitem__('kind','Catch'))
    mutate('managed finally scope','source',lambda r:method(r,'0x06000413')['bodyExceptionHandlers'][0].__setitem__('tryStart',99999))
    mutate('managed invented catch','source',lambda r:method(r,'0x06000413')['bodyExceptionHandlers'][0].__setitem__('catchType','System.Exception'))
    for logical in [False,True]:
        for label,index,value in [('ID operand',0,'IL_0000: ldstr "_wrong"'),('ID publication',2,'IL_000a: stsfld System.Int32 Wrong::Wrong')]:
            b=copy.deepcopy(recovered);m=next(m for m in typ(b,'0x0200009A')['methods']if'::.cctor()'in m['signature'])
            if logical:m['originalToken']='0x06000420'
            m['body'][index]=value;reject(label+' logical='+str(logical),lambda:compare_contracts(original,b,native))
    if [original,recovered,native]!=raw:raise ValueError('Raw original/source contract inputs mutated')
    return{'status':'passed','guards':guards,'rawInputsUnchanged':True}
