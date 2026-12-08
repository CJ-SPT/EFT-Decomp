// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Passcodes;

[Token(Token = "0x200326A")]
public abstract class ClientPasscodeController : PasscodeController
{
    [Token(Token = "0x401052F")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<string, bool> m_OnPasscodeInteracted;

    [Token(Token = "0x140003D9")]
    public event Action<string, bool> OnPasscodeInteracted
    {
        [Token(Token = "0x601321A")]
        [Address(RVA = "0x1217060", Offset = "0x1215A60", VA = "0x181217060")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601321A token=0x601321A RVA=0x1217060"); }
        [Token(Token = "0x601321B")]
        [Address(RVA = "0x1217170", Offset = "0x1215B70", VA = "0x181217170")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601321B token=0x601321B RVA=0x1217170"); }
    }

    [Token(Token = "0x6013219")]
    [Address(RVA = "0x1216FF0", Offset = "0x12159F0", VA = "0x181216FF0")]
    protected ClientPasscodeController(PasscodeLocationSettings passcodeLocationSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013219 token=0x6013219 RVA=0x1216FF0");
    }

    [Token(Token = "0x601321C")]
    [Address(RVA = "0x1217280", Offset = "0x1215C80", VA = "0x181217280")]
    protected void RaiseInteractionResult(string passcodeId, bool successful)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601321C token=0x601321C RVA=0x1217280");
    }

    [Token(Token = "0x601321D")]
    [Address(RVA = "0x12172A0", Offset = "0x1215CA0", VA = "0x1812172A0")]
    public static bool Exist(out ClientPasscodeController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601321D token=0x601321D RVA=0x12172A0");
    }

    [Token(Token = "0x601321E")]
    [Address(RVA = "0x12174B0", Offset = "0x1215EB0", VA = "0x1812174B0")]
    public bool SubmitPasscode(Player player, PasscodeTerminal terminal, string passcode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601321E token=0x601321E RVA=0x12174B0");
    }

    [Token(Token = "0x601321F")]
    [Address(RVA = "0x1217660", Offset = "0x1216060", VA = "0x181217660")]
    protected void SetupHints(Dictionary<string, List<string>> generatedHints)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601321F token=0x601321F RVA=0x1217660");
    }

    [Token(Token = "0x6013220")]
    protected abstract bool HandleSubmitPasscode(Player player, PasscodeTerminal terminal, string passcode);
}
