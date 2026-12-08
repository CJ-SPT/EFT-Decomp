// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace FilesChecker;

[Token(Token = "0x2000006")]
[Flags]
public enum ConsistencyEnsuranceMode
{
    [Token(Token = "0x4000005")]
    Skip = 0,

    [Token(Token = "0x4000006")]
    Availability = 1,

    [Token(Token = "0x4000007")]
    Size = 2,

    [Token(Token = "0x4000008")]
    Checksum = 4,

    [Token(Token = "0x4000009")]
    Fast = Availability | Size,

    [Token(Token = "0x400000A")]
    Full = Fast | Checksum,
}
