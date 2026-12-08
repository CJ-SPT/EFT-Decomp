// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Diz.LanguageExtensions;

[Token(Token = "0x20013CD")]
public sealed class StringError : Error
{
    [Token(Token = "0x40078E2")]
    [FieldOffset(Offset = "0x10")]
    public readonly string Error;

    [Token(Token = "0x6008067")]
    [Address(RVA = "0x232CF80", Offset = "0x232B980", VA = "0x18232CF80")]
    public StringError(string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008067 token=0x6008067 RVA=0x232CF80");
    }

    [Token(Token = "0x6008068")]
    [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "3")]
    public override string ToString()
    {
        // Reimplemented token=0x06008068 nativeRVA=0x747140.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this.Error;
    }
}
