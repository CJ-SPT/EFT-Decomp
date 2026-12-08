"""Extract the actual promoted leaf statements for isolated behavior checks."""
import hashlib
import json
from pathlib import Path
import re

ROOT=Path(__file__).resolve().parents[2]


def digest(path):return hashlib.sha256(path.read_bytes()).hexdigest()


def typename(t):
    kinds={'BOOLEAN':'bool','I4':'int','U4':'uint','R4':'float','R8':'double','STRING':'string'}
    if t['kind']in kinds:return kinds[t['kind']]
    if t['kind']=='SZARRAY':return typename(t['element'])+'[]'
    return 'global::'+(t['namespace']+'.'if t.get('namespace')else'')+t['name']


def main():
    evidence=ROOT/'evidence/main-simple-methods-promotion.json'
    promotion=json.loads(evidence.read_text())
    candidates_path=ROOT/promotion['candidateEvidence']['path']
    if digest(candidates_path)!=promotion['candidateEvidence']['sha256']:raise ValueError('Candidate evidence changed')
    candidates=json.loads(candidates_path.read_text())['selected']
    entries={e['originalToken']:e for e in promotion['methods']}
    for item in promotion['sourceFiles']:
        if digest(ROOT/item['path'])!=item['sha256']:raise ValueError('Promoted source changed: '+item['path'])
    lines=['// Extracted promoted source bodies; dependencies below are test scaffolding only.',
        'namespace EFT.InventoryLogic { public sealed class Magazine { } }',
        'namespace UnityEngine { public struct Vector3 { public float x,y,z; } }',
        'namespace GameAssembly.MethodVerification {']
    checks=0
    for i,c in enumerate(candidates):
        e=entries[c['originalToken']];source=ROOT/'src/Assembly-CSharp'/e['sourceFile'];text=source.read_text()
        marker=r'(?m)^[ \t]*// Reimplemented token='+re.escape(c['originalToken'])+r' nativeRVA='+re.escape(c['native']['rva'])+r'\.\n[ \t]*// Evidence: evidence/simple-method-candidates\.json\.\n[ \t]*(?P<body>[^\n]+;)\s*$'
        matches=list(re.finditer(marker,text))
        if len(matches)!=1:raise ValueError('Expected exactly one promoted body for '+c['originalToken'])
        prefix=text[:matches[0].start()]
        tokens=re.findall(r'\[Token\(Token\s*=\s*"(0x[0-9A-Fa-f]+)"\)\]',prefix)
        addresses=re.findall(r'\[Address\(RVA\s*=\s*"(0x[0-9A-Fa-f]+)"',prefix)
        if not tokens or int(tokens[-1],16)!=int(e['dummyToken'],16):raise ValueError('Token attribute association differs: '+c['originalToken'])
        if not addresses or int(addresses[-1],16)!=int(c['native']['rva'],16):raise ValueError('Address attribute association differs: '+c['originalToken'])
        body=matches[0]['body'].strip();expected=c['csharpBodyProposal'].strip()[1:-1].strip()
        if body!=expected:raise ValueError('Promoted source differs from reviewed native proposal for '+c['originalToken'])
        field=c['field'];lines.append('public sealed class Case'+str(i)+' {')
        if field:
            # Only the field declaration is needed to check this isolated leaf.
            field_attributes=[m for m in re.finditer(r'\[Token\(Token\s*=\s*"(0x[0-9A-Fa-f]+)"\)\]',text)if int(m[1],16)==int(field['token'],16)]
            if len(field_attributes)!=1:raise ValueError('Original field token is absent/ambiguous')
            declaration=text[field_attributes[0].end():].split(';',1)[0]
            if not re.search(r'\b'+re.escape(field['name'])+r'\s*$',declaration):raise ValueError('Original field declaration name differs')
            lines.append('public '+typename(field['type'])+' '+field['name']+';')
        lines.append('public '+typename(c['returnType'])+' Invoke() { '+body+' }')
        lines.append('}');checks+=1
    lines.append('}')
    directory=ROOT/'out/simple-method-promotion/verification';directory.mkdir(parents=True,exist_ok=True)
    (directory/'RecoveredBodies.g.cs').write_text('\n'.join(lines)+'\n')
    print('SIMPLE_METHOD_BODIES_EXTRACTED count='+str(checks))


if __name__=='__main__':main()
