"""Extract actual current IntVec2 bodies after source/native provenance checks."""
import hashlib,json,re,sys
from pathlib import Path

ROOT=Path(__file__).resolve().parents[2]
sys.path.insert(0,str(ROOT/'tools'))
from recovery_source_checks import code_tokens,extract_body
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def normalize(s):return code_tokens(s)

def body(text,token,rva,evidence):return extract_body(text,token,rva,evidence)

def main():
 promotion=json.loads((ROOT/'evidence/intvec2-promotion.json').read_text());native_path=ROOT/promotion['nativeEvidence']['path']
 if digest(native_path)!=promotion['nativeEvidence']['sha256']:raise ValueError('Native review evidence changed')
 for f in promotion['sourceFiles']:
  if digest(ROOT/f['path'])!=f['sha256']:raise ValueError('Current source hash differs '+f['path'])
 native=json.loads(native_path.read_text());entries={m['originalToken']:m for m in promotion['methods']};text=(ROOT/'src/Assembly-CSharp/IntVec2.cs').read_text();source=[];extracted={}
 for m in native['methods']:
  token=m['originalToken'];b,h=body(text,token,m['native']['rva'],'evidence/intvec2-native.json')
  if normalize(b)!=normalize(m['body'])or normalize(b)!=normalize(entries[token]['body']):raise ValueError('Actual source differs from reviewed native proposal '+token)
  signature='public float Length'if m['method']=='get_Length'else re.sub(r'\[\s*CanBeNull\s*\]\s*','',re.search(r'\bpublic\b[\s\S]*',h)[0].strip())
  source.append(signature+' { '+('get { '+b+' }'if m['method']=='get_Length'else b)+' }');extracted[token]=dict(body=b,sha256=hashlib.sha256(b.encode()).hexdigest())
 for f in native['type']['fields']:
  pattern=r'\[\s*Token\s*\(\s*Token\s*=\s*"0x0*'+f['originalToken'][2:].lstrip('0')+r'"\s*\)\s*\]\s*\[\s*FieldOffset\s*\(\s*Offset\s*=\s*"(0x[0-9A-Fa-f]+)"\s*\)\s*\]\s*public\s+int\s+'+f['name']+r'\s*;'
  match=re.search(pattern,text)
  if not match or int(match[1],16)!=f['unboxedOffset']:raise ValueError('Original field type/offset differs '+f['name'])
 cp=promotion['constructorDependency']['nativeEvidence'];path=ROOT/cp['path']
 if digest(path)!=cp['sha256']:raise ValueError('Original constructor native evidence changed')
 ctor=next(m for m in json.loads(path.read_text())['methods']if m['originalToken']=='0x06003C83');cb,ch=body(text,'0x06003C83',ctor['native']['rva'],'evidence/inventory-methods-native.json')
 if normalize(cb)!=normalize(ctor['body']):raise ValueError('Previously reviewed constructor changed')
 lines=['// Current actual promoted source bodies; only surrounding type shape is scaffolding.','using System;','public struct IntVec2 { public int X; public int Y;','public IntVec2(int x, int y) { '+cb+' }']+source+['}']
 out=ROOT/'out/intvec2-methods/verification';out.mkdir(exist_ok=True,parents=True);(out/'RecoveredBodies.g.cs').write_text('\n'.join(lines)+'\n');(out/'extracted-bodies.json').write_text(json.dumps(extracted,indent=2)+'\n');print('INTVEC2_BODIES_EXTRACTED newMethods=13 priorConstructor=1')

if __name__=='__main__':main()
