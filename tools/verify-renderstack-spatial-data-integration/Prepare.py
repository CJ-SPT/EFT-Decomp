"""Compose declared verification fixtures without altering either recovered source.

The spatial fixtures keep engine/geometry orchestration boundaries. The search
fixtures keep AabbStreams/SearchHits/native jobs boundaries. FastBoundingSearch
itself is replaced only by its actual current recovered source in this project.
"""
from pathlib import Path
import hashlib
import json

ROOT=Path(__file__).resolve().parents[2]
SPATIAL=ROOT/'tools/verify-renderstack-spatial-data/Fixtures.cs'
SEARCH=ROOT/'tools/verify-renderstack-bounding-search/Fixtures.cs'


def block(text,marker):
    start=text.index(marker);opening=text.index('{',start);cursor=opening+1;depth=1
    while depth:
        depth+=(text[cursor]=='{')-(text[cursor]=='}');cursor+=1
    return start,cursor,text[start:cursor]


def main():
    own=SPATIAL.read_text(encoding='utf-8-sig');search=SEARCH.read_text(encoding='utf-8-sig')
    start,end,_=block(own,'namespace RenderStackStructure.Core.Collections')
    own=own[:start]+own[end:]
    needle='    public static class math\n    {'
    addition='''    public static class math
    {
        public static int max(int left,int right) => left>right?left:right;
        public static int min(int left,int right) => left<right?left:right;'''
    if own.count(needle)!=1:raise ValueError('spatial numeric fixture declaration changed')
    own=own.replace(needle,addition)
    needle='        internal object StorageIdentity => _storage;'
    # This pinning adapter is a fixture method, not recovered NativeArray code.
    addition='''        public unsafe void* GetUnsafePtr()
        {
            var pin=System.Runtime.InteropServices.GCHandle.Alloc(_storage.Values,System.Runtime.InteropServices.GCHandleType.Pinned);
            FixtureLog.Pins.Add(pin);
            return (void*)pin.AddrOfPinnedObject();
        }
'''+needle
    if own.count(needle)!=1:raise ValueError('spatial buffer fixture changed')
    own=own.replace(needle,addition)
    segments=[]
    for marker in ['internal static class FixtureLog','namespace Unity.Burst.Intrinsics','namespace AOT','namespace Unity.Collections.LowLevel.Unsafe','namespace RenderStackStructure.Core.Collections']:
        segments.append(block(search,marker)[2])
    extras='''
namespace Unity.Burst
{
    public sealed class BurstDiscardAttribute:System.Attribute { }
    public readonly struct FunctionPointer<T>
    {
        public System.IntPtr Value { get; }
        public FunctionPointer(System.IntPtr value) { Value=value; }
    }
    public static class BurstCompiler
    {
        public static bool IsEnabled { get;set; }
        public static FunctionPointer<T> CompileFunctionPointer<T>(T method) where T:class
            =>new FunctionPointer<T>(System.IntPtr.Zero);
    }
}
namespace Unity.Jobs
{
    public interface IJobParallelFor { void Execute(int index); }
    public static class IntegrationScheduleExtensions
    {
        public static JobHandle Schedule<T>(this T job,JobHandle dependency) where T:struct,IJob
            => new JobHandle {Work=()=>{dependency.Complete();job.Execute();}};
        public static JobHandle Schedule<T>(this T job,int length,int batch,JobHandle dependency) where T:struct,IJobParallelFor
            => new JobHandle {Work=()=>{dependency.Complete();for(int i=0;i<length;i++)job.Execute(i);}};
    }
}
'''
    # Copied search fixture declarations use these namespaces globally.
    composed='// GENERATED INTEGRATION FIXTURES ONLY; see Prepare.py.\nusing System.Runtime.InteropServices;\n'+own+'\n'+'\n'.join(segments)+extras
    out=ROOT/'out/renderstack-spatial-data-integration';out.mkdir(exist_ok=True,parents=True)
    (out/'Fixtures.g.cs').write_text(composed,encoding='utf-8',newline='\n')
    (out/'fixture-inputs.json').write_text(json.dumps([{'path':str(p),'sha256':hashlib.sha256(p.read_bytes()).hexdigest()}for p in [Path(__file__),SPATIAL,SEARCH]],indent=2)+'\n',encoding='utf-8',newline='\n')


if __name__=='__main__':main()
