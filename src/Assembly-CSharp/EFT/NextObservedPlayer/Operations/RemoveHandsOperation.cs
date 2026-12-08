// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer.Operations;

[Token(Token = "0x2002B62")]
public sealed class RemoveHandsOperation : BaseHandsOperation<RemoveHandsOperation.Input, IHandsOperationResult>
{
    [Token(Token = "0x2002B63")]
    public struct Input
    {
        [Token(Token = "0x400EFCC")]
        [FieldOffset(Offset = "0x0")]
        public float animationSpeed;

        [Token(Token = "0x400EFCD")]
        [FieldOffset(Offset = "0x4")]
        public bool fastHide;
    }

    [Token(Token = "0x400EFCB")]
    [FieldOffset(Offset = "0x20")]
    private bool _skipEvent;

    [Token(Token = "0x17002961")]
    public override bool CanFastForward
    {
        [Token(Token = "0x6010FBA")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "11")]
        get
        {
            // Reimplemented token=0x06010FBA nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6010FB9")]
    [Address(RVA = "0xFF14A0", Offset = "0xFEFEA0", VA = "0x180FF14A0")]
    public static RemoveHandsOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FB9 token=0x6010FB9 RVA=0xFF14A0");
    }

    [Token(Token = "0x6010FBB")]
    [Address(RVA = "0xFF1580", Offset = "0xFEFF80", VA = "0x180FF1580", Slot = "12")]
    public override IHandsOperationResult Start(Input input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FBB token=0x6010FBB RVA=0xFF1580");
    }

    [Token(Token = "0x6010FBC")]
    [Address(RVA = "0xFF19E0", Offset = "0xFF03E0", VA = "0x180FF19E0", Slot = "13")]
    public override void Entry(IHandOperation from)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FBC token=0x6010FBC RVA=0xFF19E0");
    }

    [Token(Token = "0x6010FBD")]
    [Address(RVA = "0xFF1AD0", Offset = "0xFF04D0", VA = "0x180FF1AD0", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FBD token=0x6010FBD RVA=0xFF1AD0");
    }

    [Token(Token = "0x6010FBE")]
    [Address(RVA = "0xFF1B30", Offset = "0xFF0530", VA = "0x180FF1B30")]
    public RemoveHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FBE token=0x6010FBE RVA=0xFF1B30");
    }
}
