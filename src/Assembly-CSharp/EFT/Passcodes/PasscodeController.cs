// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.Passcodes;

[Token(Token = "0x200326F")]
public abstract class PasscodeController : IDisposable
{
    [Token(Token = "0x4010536")]
    [FieldOffset(Offset = "0x10")]
    protected Dictionary<string, List<PasscodeTerminal>> _passcodeTerminals;

    [Token(Token = "0x4010537")]
    [FieldOffset(Offset = "0x18")]
    protected Dictionary<string, HintGroup> _hintGroups;

    [Token(Token = "0x4010538")]
    [FieldOffset(Offset = "0x20")]
    protected readonly PasscodeLocationSettings _passcodeLocationSettings;

    [Token(Token = "0x601322D")]
    [Address(RVA = "0x1216FF0", Offset = "0x12159F0", VA = "0x181216FF0")]
    protected PasscodeController(PasscodeLocationSettings passcodeLocationSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601322D token=0x601322D RVA=0x1216FF0");
    }

    [Token(Token = "0x601322E")]
    [Address(RVA = "0x1218580", Offset = "0x1216F80", VA = "0x181218580")]
    private void GetAllTerminals()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601322E token=0x601322E RVA=0x1218580");
    }

    [Token(Token = "0x601322F")]
    [Address(RVA = "0x12189A0", Offset = "0x12173A0", VA = "0x1812189A0")]
    private void GetAllHintGroups()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601322F token=0x601322F RVA=0x12189A0");
    }

    [Token(Token = "0x6013230")]
    [Address(RVA = "0x1218CB0", Offset = "0x12176B0", VA = "0x181218CB0")]
    protected Dictionary<string, List<string>> GenerateHints(Dictionary<string, string> generatedPasscodes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013230 token=0x6013230 RVA=0x1218CB0");
    }

    [Token(Token = "0x6013231")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013231 token=0x6013231 RVA=0x6C2000");
    }
}
