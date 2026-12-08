// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer.Operations;

[Token(Token = "0x2002B34")]
public class HighSwingHandsOperation : BaseHandsOperation<HandsOperationEmptyInput, IHandsOperationResult>
{
    [Token(Token = "0x17002937")]
    public override bool CanFastForward
    {
        [Token(Token = "0x6010EDC")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "11")]
        get
        {
            // Reimplemented token=0x06010EDC nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6010EDB")]
    [Address(RVA = "0xFE5570", Offset = "0xFE3F70", VA = "0x180FE5570")]
    public static HighSwingHandsOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EDB token=0x6010EDB RVA=0xFE5570");
    }

    [Token(Token = "0x6010EDD")]
    [Address(RVA = "0xFE55E0", Offset = "0xFE3FE0", VA = "0x180FE55E0", Slot = "12")]
    public override IHandsOperationResult Start(HandsOperationEmptyInput input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EDD token=0x6010EDD RVA=0xFE55E0");
    }

    [Token(Token = "0x6010EDE")]
    [Address(RVA = "0xFE5650", Offset = "0xFE4050", VA = "0x180FE5650", Slot = "18")]
    public virtual void SetGrenadeFireHold()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EDE token=0x6010EDE RVA=0xFE5650");
    }

    [Token(Token = "0x6010EDF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EDF token=0x6010EDF RVA=0x6C2000");
    }

    [Token(Token = "0x6010EE0")]
    [Address(RVA = "0xFE5680", Offset = "0xFE4080", VA = "0x180FE5680")]
    public HighSwingHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EE0 token=0x6010EE0 RVA=0xFE5680");
    }
}
