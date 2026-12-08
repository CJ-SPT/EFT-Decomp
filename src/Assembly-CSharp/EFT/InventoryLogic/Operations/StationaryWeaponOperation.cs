// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Comfort.Common;
using EFT.Interactive;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003194")]
public sealed class StationaryWeaponOperation : AbstractOperation, IObservedOperation, IOperationInfo
{
    [Token(Token = "0x401015D")]
    [FieldOffset(Offset = "0x40")]
    private readonly StationaryWeapon _stationaryWeapon;

    [Token(Token = "0x6012D58")]
    [Address(RVA = "0x11A5C10", Offset = "0x11A4610", VA = "0x1811A5C10")]
    public StationaryWeaponOperation(ushort id, ItemController controller, StationaryWeapon stationaryWeapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D58 token=0x6012D58 RVA=0x11A5C10");
    }

    [Token(Token = "0x6012D59")]
    [Address(RVA = "0x11A5C80", Offset = "0x11A4680", VA = "0x1811A5C80", Slot = "8")]
    protected override void ExecuteInternal(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D59 token=0x6012D59 RVA=0x11A5C80");
    }

    [Token(Token = "0x6012D5A")]
    [Address(RVA = "0x11A5FC0", Offset = "0x11A49C0", VA = "0x1811A5FC0", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D5A token=0x6012D5A RVA=0x11A5FC0");
    }

    [Token(Token = "0x6012D5B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D5B token=0x6012D5B RVA=0x6C2000");
    }

    [Token(Token = "0x6012D5C")]
    [Address(RVA = "0x11A6090", Offset = "0x11A4A90", VA = "0x1811A6090", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D5C token=0x6012D5C RVA=0x11A6090");
    }
}
