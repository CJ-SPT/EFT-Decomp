"""Static recovery data and helpers for RenderStack digital glitch."""
import ast, hashlib, json, re, subprocess
from pathlib import Path
from inspect_buffers_recovery import identity
from recover_renderstack_digital_glitch import BODIES, SOURCES, INITIALIZERS, FIELD_INITIALIZERS, NATIVE, PROOF
from recover_renderstack_volumes import member_body, normalized
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
FIELD_ALIASES={'0x04000492':('Started','m_Started'),'0x04000493':('Completed','m_Completed'),'0x04000494':('Stopped','m_Stopped'),'0x04000495':('<IsEnabled>k__BackingField','IsEnabled__BackingField')}
TYPE_ALIASES={}


def shape(value):
    if isinstance(value,list):return[shape(v)for v in value]
    if isinstance(value,dict):return{k:shape(v)for k,v in value.items()if k not in {'token','body'}}
    return value


def run(command,log):
    result=subprocess.run(command,cwd=ROOT,capture_output=True,text=True,timeout=180)
    log.write_text(result.stdout+result.stderr,encoding='utf-8',newline='\n')
    if result.returncode:raise ValueError('Verification failed: '+str(log)+'\n'+result.stdout+result.stderr)
    return result.stdout


def readers(paths):
    pending=list(paths);found=set()
    while pending:
        p=pending.pop().resolve()
        if p in found:continue
        found.add(p)
        for node in ast.walk(ast.parse(p.read_text(encoding='utf-8-sig'))):
            names=[node.module]if isinstance(node,ast.ImportFrom)else[n.name for n in node.names]if isinstance(node,ast.Import)else[]
            for name in names:
                candidate=ROOT/'tools'/((name or '').split('.')[0]+'.py')
                if candidate.is_file()and candidate.resolve()not in found:pending.append(candidate)
    return sorted(found)


def type_name(contract):
    if contract['kind']=='GENERICINST':name=type_name(contract['definition'])+'<'+','.join(type_name(t)for t in contract['arguments'])+'>'
    elif contract['kind']=='SZARRAY':name=type_name(contract['element'])+'[]'
    elif 'declaringType'in contract:name=type_name(contract['declaringType'])+'/'+contract['name']
    elif 'name'in contract:name=(contract.get('namespace','')+'.'if contract.get('namespace')else '')+contract['name']
    else:raise ValueError('Unbound selected native type '+str(contract))
    return name+('&'if contract.get('byref')else '')


def body_normalized(value):
    return re.sub(r',(?=})','',normalized(value))


def number(value):return int(value,0)if isinstance(value,str)else value


def consumed_json(record):
    raw=Path(record['path']).read_bytes()
    if hashlib.sha256(raw).hexdigest()!=record['sha256']:raise ValueError('Retained artifact changed at consumption')
    return json.loads(raw.decode('utf-8-sig'))


def source_field_identifiers(text):
    # Bound each logical declaration first. Tooltip text contains semicolons;
    # remove complete attributes before finding the declaration terminator.
    tokens=list(re.finditer(r'\[Token\(Token = "(0x[0-9A-Fa-f]+)"\)\]',text));result={}
    for index,match in enumerate(tokens):
        token=int(match[1],16)
        if token>>24!=4:continue
        tail=text[match.end():tokens[index+1].start()if index+1<len(tokens)else len(text)]
        plain=re.sub(r'\[[^\]]*\]','',tail);end=plain.find(';')
        if end<0:continue
        declaration=plain[:end+1].split('=',1)[0].rstrip().rstrip(';').rstrip()
        if '('in declaration or '{'in declaration or not re.search(r'\b(public|private|internal|protected)\b',declaration):continue
        name=re.search(r'([A-Za-z_][A-Za-z_0-9]*)$',declaration)
        if name:result[f'0x{token:08X}']=name[1]
    return result


def validate_source(native,texts):
    method_owners={m['token']:(t,m)for t in native['declarations']for m in t['methods']}
    bodies=consumed_json(native['retainedNativeAnalysis'])
    def entries(method):
        return{int(b['ownerEntryVA'],16)-0x180000000 for b in bodies if any(x['methodDefinitionIndex']==method['methodIndex']for x in b['mappings'])}
    addresses=[]
    for low,(name,expected)in BODIES.items():
        token=0x06000000|low;text=texts[name];begin,start,end=member_body(text,token);lines=text[start+1:end-1].strip().splitlines()
        if[l.strip()for l in lines[:2]]!=[f'// Reimplemented token=0x{token:08X}; native variants in {NATIVE}.',f'// Evidence: {PROOF}.']or body_normalized('\n'.join(lines[2:]))!=body_normalized(expected):raise ValueError('Reviewed digital-glitch body/provenance differs: '+hex(token))
        annotation=re.search(r'RVA = "(0x[0-9A-Fa-f]+)"',text[begin:start]);registered=entries(method_owners[token][1])
        if not annotation or int(annotation[1],16)not in registered:raise ValueError('Source Address/original native entry association differs')
        addresses.append({'originalToken':f'0x{token:08X}','sourceRva':annotation[1]})
    leaf=consumed_json(identity(ROOT/'evidence/renderstack-leaf-accessors-recovery.json'))
    old_tokens=set(method_owners)-{0x06000000|low for low in BODIES}- {0x06000000|low for low in INITIALIZERS}
    if len(old_tokens)!=29:raise ValueError('Exact retained leaf inventory differs')
    for token in old_tokens:
        rows=[m for m in leaf['methods']if int(m['originalToken'],16)==token]
        if len(rows)!=1:raise ValueError('Prior reviewed leaf token binding absent or ambiguous')
        row=rows[0];t,m=method_owners[token];name=t['name'];text=texts[name];begin,start,end=member_body(text,token)
        lines=text[start+1:end-1].strip().splitlines();annotation=re.search(r'RVA = "(0x[0-9A-Fa-f]+)"',text[begin:start])
        if row['declaringType']!=t['logicalTypeName']or row['methodIndex']!=m['methodIndex']or row['sourceFile']!=SOURCES[name]or not annotation or int(annotation[1],16)!=int(row['nativeRva'],16)or int(annotation[1],16)not in entries(m):raise ValueError('Prior leaf logical/source/native association differs')
        if[l.strip()for l in lines[:2]]!=[f'// Reimplemented token=0x{token:08X} nativeRVA={annotation[1]}.','// Evidence: evidence/renderstack-leaf-accessors-recovery.json.']or body_normalized('\n'.join(lines[2:]))!=body_normalized(row['statement']):raise ValueError('Prior reviewed leaf body/marker changed')
        matched=[b for b in bodies if int(b['va'],16)-0x180000000==int(row['nativeRva'],16)]
        raw=bytes.fromhex(row['bytesHex'])
        if not matched or not any(bytes.fromhex(b['bytesHex']).startswith(raw)for b in matched):raise ValueError('Prior reviewed leaf original raw body differs')
        field=next(f for f in t['fields']if f['token']==int(row['field']['token'],16))
        if(field['name'],field['nativeOffset'])!=(row['field']['name'],row['field']['nativeOffset']):raise ValueError('Prior reviewed leaf original field differs')
        addresses.append({'originalToken':f'0x{token:08X}','sourceRva':annotation[1],'priorLeaf':True})
    field_rows=[]
    for name,text in texts.items():
        owners=[t for t in native['declarations']if t['name']==name or t['name']=='<>O'and t['logicalTypeName'].rsplit('/',1)[0].rsplit('.',1)[-1]==name]
        expected={f"0x{f['token']:08X}":FIELD_ALIASES.get(f"0x{f['token']:08X}",(f['name'],f['name']))[1]for t in owners for f in t['fields']}
        if name=='ECorrectionMode':
            expected={k:v for k,v in expected.items()if v!='value__'}
            actual={}
            for field_token,field_name in expected.items():
                if re.search(r'\[Token\(Token = "0x0*'+format(int(field_token,16),'X')+r'"\)\]\s*'+field_name+r'\s*,',text):actual[field_token]=field_name
        else:actual=source_field_identifiers(text)
        if actual!=expected:raise ValueError('Exact original source field Token/identifier association differs: '+name)
        for t in owners:
            for f in t['fields']:
                if f['name']=='value__':continue
                part=re.search(r'\[Token\(Token = "0x0*'+format(f['token'],'X')+r'"\)\]([^\[]*(?:\[(?!Token\()[^\]]*\][^\[]*)*)',text)
                offsets=re.findall(r'FieldOffset\(Offset = "(0x[0-9A-Fa-f]+)"\)',part[1])if part else[]
                literal=bool(int(f['typeContract']['attrs'],16)&0x40)
                expected_offset=f['nativeOffset']-(16 if t['bitfield']&1 and not int(f['typeContract']['attrs'],16)&0x10 else 0)
                if literal:
                    if offsets:raise ValueError('Literal constant acquired a source field offset')
                elif len(offsets)!=1 or int(offsets[0],16)!=expected_offset:raise ValueError('Original native boxed/source field offset differs')
                field_rows.append({'originalToken':f"0x{f['token']:08X}",'name':expected[f"0x{f['token']:08X}"],'nativeOffset':f['nativeOffset'],'sourceOffset':None if literal else expected_offset})
        if 'UNRECOVERED IL2CPP BODY'in text:raise ValueError('Selected original source body remains unresolved')
    for low,(name,fields,rva)in INITIALIZERS.items():
        text=texts[name];token=0x06000000|low;registered=entries(method_owners[token][1])
        marker=re.findall(r'// Original initializer token=0x'+format(token,'08X')+r' nativeRVA=(0x[0-9A-Fa-f]+); field initializers preserve BeforeFieldInit\.',text)
        if len(marker)!=1 or int(marker[0],16)not in registered or 'static '+name+'()'in text:raise ValueError('Implicit initializer original Token/RVA/representation differs')
        for field,literal in fields.items():
            if text.count('public static readonly int '+field+' = Shader.PropertyToID("'+literal+'");')!=1:raise ValueError('Exact Shader property initializer differs')
        addresses.append({'originalToken':f'0x{token:08X}','sourceRva':marker[0],'implicitInitializer':True})
    for name,fields in FIELD_INITIALIZERS.items():
        for field,value in fields.items():
            if not re.search(r'\b'+re.escape(field)+r'\s*=\s*'+re.escape(value)+r';',texts[name]):raise ValueError('Exact profile/effect field initializer differs')
    return{'status':'passed','sourceMethodAddresses':addresses,'sourceFields':field_rows,'retainedPriorLeaves':29,'implicitInitializers':1}


def native_contracts(native,bodies):
    expected={'types':4,'methods':61,'fields':68,'genericMappings':0,'nativeEntryBodies':60,'nativeFragmentRanges':62}
    if native['summary']!=expected or len(native['exceptionContracts'])!=1:raise ValueError('Exact Digital Glitch native inventory/EH differs')
    if [(d['originalMethodToken'],d['parameter'],d['value'],d['rawBytes'])for d in native['parameterDefaults']]!=[('0x06000415','invokeStoppedEvent',1,'01')]:raise ValueError('Original Stop(true) default identity differs')
    usages={int(u['va'],16):u for u in native['metadataUsageSlots']};seen=[]
    method=next(m for t in native['declarations']for m in t['methods']if m['token']==0x06000420)
    code=sorted([i for b in bodies if any(m['methodDefinitionIndex']==method['methodIndex']for m in b['mappings'])for i in b['instructions']],key=lambda i:i['address'])
    for index,i in enumerate(code):
        if i.get('nearTarget')!=0x1854BF930:continue
        literal=next((usages[j['memoryAddress']]['literal']for j in reversed(code[:index])if j.get('memoryAddress')in usages and'literal'in usages[j['memoryAddress']]),None)
        store=next((j for j in code[index+1:index+6]if re.fullmatch(r'mov \[rdx(?:\+[0-9A-F]+h?)?\],eax',j['text'])),None)
        if not store:raise ValueError('Original shader ID publication missing')
        offset=re.search(r'\+([0-9A-F]+)h?',store['text']);seen.append((literal,int(offset[1],16)if offset else 0))
    if seen!=[(literal,index*4)for index,literal in enumerate(INITIALIZERS[0x420][1].values())]:raise ValueError('Original18 shader literals/order/static offsets differ')
    for t in native['declarations']:
        for ordinal,m in enumerate(t['methods']):
            if m['methodIndex']!=t['methodStart']+ordinal or m['declaringType']!=t['typeDefinitionIndex']:raise ValueError('Native method owner/ordinal backlink differs')
        for e in t['events']:
            for key,token in [('add','adderToken'),('remove','removerToken'),('raise','raiserToken')]:
                actual=t['methods'][e[key]]['token']if e[key]>=0 else None
                if e[token]!=actual:raise ValueError('Exact native event accessor relative owner index differs')
    regions=native['mathDependencies']['initialRegions']
    direct=next(b for b in regions if b['va']=='0x1806E3C60')
    sdk=next(a for a in native['mathDependencies']['apis']if a['owner']=='UnityEngine.Mathf'and a['name']=='FloorToInt')
    wrapper=next(b for b in regions if b['va']==sdk['nativeVA'])
    for body in [direct,wrapper]:
        calls=[i['nearTarget']for i in body['instructions']if i['flow']=='Call']
        if 0x1806B5498 not in calls or sum(i['mnemonic']=='Cvttsd2si'for i in body['instructions'])!=1 or not any(i['mnemonic']=='Cvtss2sd'for i in body['instructions']):raise ValueError('Original float-widen/floor/CVTTSD2SI route differs')
    if not any(b['va']=='0x1806B5498'for b in regions):raise ValueError('Original floor helper initial body absent')
    return{'status':'passed','shaderInitializers':seen,'canonicalIcalls':3,'languageHandlerContexts':1,'floorToIntOriginalApiToken':sdk['originalToken'],'numericApis':len(native['mathDependencies']['apis']),'scope':'Four complete original types, exact initializer literals/stores and relative method/event owners; Render full FH4 wrapper/abort/finally closure. Direct and registered FloorToInt both widen float to double, call the retained original floor helper, then CVTTSD2SI; NaN/overflow fixture returns INT_MIN, no general original CPU/FP environment claim.'}


def recheck(rows):
    for row in rows:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Digital Glitch input changed: '+row['path'])
