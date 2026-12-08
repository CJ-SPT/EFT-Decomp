// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer.Operations;

[Token(Token = "0x2002B24")]
public sealed class DiscardSwingHandsOperation : BaseHandsOperation<HandsOperationEmptyInput, IHandsOperationResult>
{
    [Token(Token = "0x1700292E")]
    public override bool CanFastForward
    {
        [Token(Token = "0x6010EA6")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "11")]
        get
        {
            // Reimplemented token=0x06010EA6 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6010EA5")]
    [Address(RVA = "0xFE2BE0", Offset = "0xFE15E0", VA = "0x180FE2BE0")]
    public static DiscardSwingHandsOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EA5 token=0x6010EA5 RVA=0xFE2BE0");
    }

    [Token(Token = "0x6010EA7")]
    [Address(RVA = "0xFE2C50", Offset = "0xFE1650", VA = "0x180FE2C50", Slot = "12")]
    public override IHandsOperationResult Start(HandsOperationEmptyInput input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EA7 token=0x6010EA7 RVA=0xFE2C50");
    }

    [Token(Token = "0x6010EA8")]
    [Address(RVA = "0xFE2CE0", Offset = "0xFE16E0", VA = "0x180FE2CE0")]
    private void SetGrenadeFireIdle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EA8 token=0x6010EA8 RVA=0xFE2CE0");
    }

    [Token(Token = "0x6010EA9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EA9 token=0x6010EA9 RVA=0x6C2000");
    }

    [Token(Token = "0x6010EAA")]
    [Address(RVA = "0xFE2D30", Offset = "0xFE1730", VA = "0x180FE2D30")]
    public DiscardSwingHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EAA token=0x6010EAA RVA=0xFE2D30");
    }
}
