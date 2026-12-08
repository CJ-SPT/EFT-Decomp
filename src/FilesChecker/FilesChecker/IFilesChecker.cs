// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace FilesChecker;

[Token(Token = "0x2000016")]
public interface IFilesChecker
{
    [Token(Token = "0x6000043")]
    Task<ICheckResult> EnsureConsistencySingle(
        string path,
        [Optional] [DefaultParameterValue(3)] ConsistencyEnsuranceMode ordinaryFileEnsuranceMode,
        [Optional] [DefaultParameterValue(7)] ConsistencyEnsuranceMode criticalFileEnsuranceMode,
        [Optional] CancellationToken cancellationToken
    );

    [Token(Token = "0x6000044")]
    Task<ICheckResult> EnsureConsistency(
        [Optional] [DefaultParameterValue(3)] ConsistencyEnsuranceMode ordinaryFileEnsuranceMode,
        [Optional] [DefaultParameterValue(7)] ConsistencyEnsuranceMode criticalFileEnsuranceMode,
        [Optional] Action<int, int> onProgress,
        [Optional] CancellationToken cancellationToken
    );
}
