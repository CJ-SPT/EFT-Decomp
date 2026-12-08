"""Install exactly four original-bound bounding Burst cache resolver bodies."""
import argparse
from pathlib import Path
from recover_renderstack_volumes import member_body
ROOT=Path(__file__).resolve().parents[1]
SOURCE='RenderStackStructure/Core/Collections/FastBoundingSearch.cs'
NATIVE='evidence/renderstack-bounding-burst-native.json'
PROOF='evidence/renderstack-bounding-burst-recovery.json'
BODIES={
0x1A2A: """if (Pointer == IntPtr.Zero)
{
    Pointer = BurstCompiler.CompileFunctionPointer(new WriteAll_00001A0C_0024PostfixBurstDelegate(WriteAll)).Value;
}
P_0 = Pointer;""",
0x1A2B: """IntPtr pointer = IntPtr.Zero;
GetFunctionPointerDiscard(ref pointer);
return pointer;""",
0x1A31: """if (Pointer == IntPtr.Zero)
{
    Pointer = BurstCompiler.CompileFunctionPointer(new Query_00001A0D_0024PostfixBurstDelegate(Query)).Value;
}
P_0 = Pointer;""",
0x1A32: """IntPtr pointer = IntPtr.Zero;
GetFunctionPointerDiscard(ref pointer);
return pointer;""",
}

def install(text):
    for low,body in BODIES.items():
        token=0x06000000|low;_,start,end=member_body(text,token)
        content=f'// Reimplemented token=0x{token:08X}; native variants in {NATIVE}.\n// Evidence: {PROOF}.\n'+body
        text=text[:start]+'{\n'+'\n'.join('            '+line for line in content.splitlines())+'\n        }'+text[end:]
    for name in ['WriteAll_00001A0C','Query_00001A0D']:
        text=text.replace('typeof(RenderStackStructure_002ECore_002ECollections_002E'+name+'_0024PostfixBurstDelegate)', 'typeof('+name+'_0024PostfixBurstDelegate)')
    text=text.replace('private static void GetFunctionPointerDiscard(', 'private static unsafe void GetFunctionPointerDiscard(')
    text=text.replace('explicit unresolved intrinsic/Burst helpers.','explicit unresolved intrinsic helpers.')
    comment='// Runtime declarations: C# readonly inputs gain modreqs and repeat in APM EndInvoke.\n    // Original/runtime signatures remain separately retained in '+PROOF+'; no APM recovery claim.\n    '
    for token in ['0x20003DE','0x20003E0']:
        marker='[Token(Token = "'+token+'")]'
        if comment+marker not in text:text=text.replace(marker,comment+marker)
    return text

def main():
    parser=argparse.ArgumentParser();parser.add_argument('--apply',action='store_true');args=parser.parse_args()
    path=ROOT/'src/RenderStack'/SOURCE;text=install(path.read_text())
    if args.apply:path.write_text(text.rstrip()+'\n',encoding='utf-8',newline='\n')
    print('BOUNDING_BURST_SOURCE_OK methods=4 applied='+str(args.apply))
if __name__=='__main__':main()
