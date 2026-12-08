// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer.Operations;

[Token(Token = "0x2002B6C")]
public sealed class SpawnHandsOperation : BaseHandsOperation<float, IHandsOperationResult>
{
    [Token(Token = "0x17002967")]
    public override bool CanFastForward
    {
        [Token(Token = "0x6010FE5")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "11")]
        get
        {
            // Reimplemented token=0x06010FE5 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6010FE4")]
    [Address(RVA = "0xFF3C70", Offset = "0xFF2670", VA = "0x180FF3C70")]
    public static SpawnHandsOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FE4 token=0x6010FE4 RVA=0xFF3C70");
    }

    [Token(Token = "0x6010FE6")]
    [Address(RVA = "0xFF3D50", Offset = "0xFF2750", VA = "0x180FF3D50", Slot = "12")]
    public override IHandsOperationResult Start(float animationSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FE6 token=0x6010FE6 RVA=0xFF3D50");
    }

    [Token(Token = "0x6010FE7")]
    [Address(RVA = "0xFF4130", Offset = "0xFF2B30", VA = "0x180FF4130", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FE7 token=0x6010FE7 RVA=0xFF4130");
    }

    [Token(Token = "0x6010FE8")]
    [Address(RVA = "0xFF4210", Offset = "0xFF2C10", VA = "0x180FF4210")]
    public SpawnHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FE8 token=0x6010FE8 RVA=0xFF4210");
    }
}
