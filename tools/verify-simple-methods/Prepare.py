"""Extract the actual promoted leaf statements for isolated behavior checks."""
import hashlib
import json
from pathlib import Path
import re
import sys

ROOT=Path(__file__).resolve().parents[2]
sys.path.insert(0,str(ROOT/'tools'))
from recovery_source_checks import code_tokens,extract_body,token_attribute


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
        if int(e['originalToken'],16)!=int(c['originalToken'],16):raise ValueError('Promotion/native token identity differs')
        body,_=extract_body(text,e['dummyToken'],c['native']['rva'],'evidence/simple-method-candidates.json',c['originalToken'])
        expected=c['csharpBodyProposal'].strip()[1:-1].strip()
        if code_tokens(body)!=code_tokens(expected):raise ValueError('Promoted source differs from reviewed native proposal for '+c['originalToken'])
        field=c['field'];lines.append('public sealed class Case'+str(i)+' {')
        if field:
            # Only the field declaration is needed to check this isolated leaf.
            field_attribute=token_attribute(text,field['token'])
            declaration=text[field_attribute.end():].split(';',1)[0]
            if not re.search(r'\b'+re.escape(field['name'])+r'\s*$',declaration):raise ValueError('Original field declaration name differs')
            lines.append('public '+typename(field['type'])+' '+field['name']+';')
        lines.append('public '+typename(c['returnType'])+' Invoke() { '+body+' }')
        lines.append('}');checks+=1
    lines.append('}')
    directory=ROOT/'out/simple-method-promotion/verification';directory.mkdir(parents=True,exist_ok=True)
    (directory/'RecoveredBodies.g.cs').write_text('\n'.join(lines)+'\n')
    print('SIMPLE_METHOD_BODIES_EXTRACTED count='+str(checks))


if __name__=='__main__':main()
