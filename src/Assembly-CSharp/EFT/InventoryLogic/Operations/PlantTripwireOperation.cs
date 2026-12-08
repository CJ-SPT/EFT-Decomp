// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003167")]
public sealed class PlantTripwireOperation
    : AbstractAsyncOperation<PlantTripwireResult>,
        ITwoItemOperation,
        IOneItemOperation,
        IInventoryOperation
{
    [Token(Token = "0x40100D0")]
    [FieldOffset(Offset = "0x68")]
    public readonly ThrowWeap Tripwire;

    [Token(Token = "0x40100D1")]
    [FieldOffset(Offset = "0x70")]
    [CanBeNull]
    private readonly PlantingKit _plantingKit;

    [Token(Token = "0x40100D2")]
    [FieldOffset(Offset = "0x78")]
    private readonly ItemAddress _from1;

    [Token(Token = "0x40100D3")]
    [FieldOffset(Offset = "0x80")]
    [CanBeNull]
    private readonly ItemAddress _from2;

    [Token(Token = "0x40100D4")]
    [FieldOffset(Offset = "0x88")]
    private readonly IPlayer _player;

    [Token(Token = "0x40100D5")]
    [FieldOffset(Offset = "0x90")]
    private readonly Vector3 _fromPosition;

    [Token(Token = "0x40100D6")]
    [FieldOffset(Offset = "0x9C")]
    private readonly Vector3 _toPosition;

    [Token(Token = "0x17003055")]
    private Item EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EItem1
    {
        [Token(Token = "0x6012C9D")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "18")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C9D token=0x6012C9D RVA=0x722830"); }
    }

    [Token(Token = "0x17003056")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EFrom1
    {
        [Token(Token = "0x6012C9E")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "19")]
        get
        {
            // Reimplemented token=0x06012C9E nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._from1;
        }
    }

    [Token(Token = "0x17003057")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002ETo1
    {
        [Token(Token = "0x6012C9F")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "20")]
        get
        {
            // Reimplemented token=0x06012C9F nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x17003058")]
    private Item EFT_002EInventoryLogic_002EOperations_002EITwoItemOperation_002EItem2
    {
        [Token(Token = "0x6012CA0")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CA0 token=0x6012CA0 RVA=0x6F3AD0"); }
    }

    [Token(Token = "0x17003059")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EITwoItemOperation_002EFrom2
    {
        [Token(Token = "0x6012CA1")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "16")]
        get
        {
            // Reimplemented token=0x06012CA1 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._from2;
        }
    }

    [Token(Token = "0x1700305A")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EITwoItemOperation_002ETo2
    {
        [Token(Token = "0x6012CA2")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "17")]
        get
        {
            // Reimplemented token=0x06012CA2 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x6012C9C")]
    [Address(RVA = "0x1198190", Offset = "0x1196B90", VA = "0x181198190")]
    public PlantTripwireOperation(
        ushort id,
        ItemController controller,
        PlantTripwireResult plantTripwireResult,
        Vector3 fromPosition,
        Vector3 toPosition,
        IPlayer player
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C9C token=0x6012C9C RVA=0x1198190");
    }

    [Token(Token = "0x6012CA3")]
    [Address(RVA = "0x1198430", Offset = "0x1196E30", VA = "0x181198430", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CA3 token=0x6012CA3 RVA=0x1198430");
    }

    [Token(Token = "0x6012CA4")]
    [Address(RVA = "0x1198760", Offset = "0x1197160", VA = "0x181198760", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CA4 token=0x6012CA4 RVA=0x1198760");
    }

    [Token(Token = "0x6012CA5")]
    [Address(RVA = "0x1198950", Offset = "0x1197350", VA = "0x181198950", Slot = "13")]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CA5 token=0x6012CA5 RVA=0x1198950");
    }

    [Token(Token = "0x6012CA6")]
    [Address(RVA = "0x1198B40", Offset = "0x1197540", VA = "0x181198B40", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CA6 token=0x6012CA6 RVA=0x1198B40");
    }

    [Token(Token = "0x6012CA7")]
    [Address(RVA = "0x1198D90", Offset = "0x1197790", VA = "0x181198D90", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CA7 token=0x6012CA7 RVA=0x1198D90");
    }
}
