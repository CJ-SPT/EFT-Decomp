// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.Passcodes;

[Token(Token = "0x2003267")]
public class ClientLocalPasscodeController : ClientPasscodeController
{
    [Token(Token = "0x4010526")]
    [FieldOffset(Offset = "0x30")]
    private Dictionary<string, string> _generatedPasscodes;

    [Token(Token = "0x4010527")]
    [FieldOffset(Offset = "0x38")]
    private Dictionary<string, List<string>> _generatedHints;

    [Token(Token = "0x601320E")]
    [Address(RVA = "0x12160F0", Offset = "0x1214AF0", VA = "0x1812160F0")]
    public ClientLocalPasscodeController(PasscodeLocationSettings passcodeLocationSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601320E token=0x601320E RVA=0x12160F0");
    }

    [Token(Token = "0x601320F")]
    [Address(RVA = "0x1216200", Offset = "0x1214C00", VA = "0x181216200", Slot = "6")]
    protected override bool HandleSubmitPasscode(Player player, PasscodeTerminal terminal, string passcode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601320F token=0x601320F RVA=0x1216200");
    }
}
