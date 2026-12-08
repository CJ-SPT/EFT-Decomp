// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer.Operations;

[Token(Token = "0x2002B4D")]
public sealed class PlantTripwireOperation : BaseHandsOperation<HandsOperationEmptyInput, IHandsOperationResult>
{
    [Token(Token = "0x1700294D")]
    public override bool CanFastForward
    {
        [Token(Token = "0x6010F50")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "11")]
        get
        {
            // Reimplemented token=0x06010F50 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6010F4F")]
    [Address(RVA = "0xFEA9F0", Offset = "0xFE93F0", VA = "0x180FEA9F0")]
    public static PlantTripwireOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F4F token=0x6010F4F RVA=0xFEA9F0");
    }

    [Token(Token = "0x6010F51")]
    [Address(RVA = "0xFEAA60", Offset = "0xFE9460", VA = "0x180FEAA60", Slot = "12")]
    public override IHandsOperationResult Start(HandsOperationEmptyInput input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F51 token=0x6010F51 RVA=0xFEAA60");
    }

    [Token(Token = "0x6010F52")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F52 token=0x6010F52 RVA=0x6C2000");
    }

    [Token(Token = "0x6010F53")]
    [Address(RVA = "0xFEAAE0", Offset = "0xFE94E0", VA = "0x180FEAAE0")]
    public PlantTripwireOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F53 token=0x6010F53 RVA=0xFEAAE0");
    }
}
