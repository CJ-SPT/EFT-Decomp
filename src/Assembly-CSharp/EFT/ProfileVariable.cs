// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C13")]
public sealed class ProfileVariable : BaseProfileVariable
{
    [Token(Token = "0x400A419")]
    [FieldOffset(Offset = "0x18")]
    public readonly MongoID Id;

    [Token(Token = "0x400A41A")]
    [FieldOffset(Offset = "0x30")]
    private int _value;

    [Token(Token = "0x600BADB")]
    [Address(RVA = "0x8E3750", Offset = "0x8E2150", VA = "0x1808E3750")]
    public ProfileVariable(MongoID id, int variableValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BADB token=0x600BADB RVA=0x8E3750");
    }

    [Token(Token = "0x600BADC")]
    [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0", Slot = "4")]
    public override int GetValue()
    {
        // Reimplemented token=0x0600BADC nativeRVA=0x7C63F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._value;
    }

    [Token(Token = "0x600BADD")]
    [Address(RVA = "0x8E37C0", Offset = "0x8E21C0", VA = "0x1808E37C0", Slot = "5")]
    public override void SetValue(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BADD token=0x600BADD RVA=0x8E37C0");
    }
}
