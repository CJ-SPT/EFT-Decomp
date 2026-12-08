// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Runtime.InteropServices;
using System.Threading;
using Il2CppDummyDll;

namespace FilesChecker;

[Token(Token = "0x2000015")]
public interface IConsistencyController : IFilesChecker
{
    [Token(Token = "0x6000042")]
    void EnsureConsistency(
        FileConsistencyMetadata fileConsistencyMetadata,
        ConsistencyEnsuranceMode ensuranceMode,
        [Optional] CancellationToken cancellationToken
    );
}
