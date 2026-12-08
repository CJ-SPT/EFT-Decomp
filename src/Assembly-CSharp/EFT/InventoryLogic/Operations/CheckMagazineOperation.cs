// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Comfort.Common;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200314A")]
public sealed class CheckMagazineOperation : AbstractOperation
{
    [Token(Token = "0x401007E")]
    [FieldOffset(Offset = "0x40")]
    private readonly Item _item;

    [Token(Token = "0x401007F")]
    [FieldOffset(Offset = "0x48")]
    private readonly bool _checkStatus;

    [Token(Token = "0x4010080")]
    [FieldOffset(Offset = "0x49")]
    private readonly byte _skillLevel;

    [Token(Token = "0x4010081")]
    [FieldOffset(Offset = "0x50")]
    private readonly IInventoryProfileInfo _profile;

    [Token(Token = "0x6012C2C")]
    [Address(RVA = "0x1190BA0", Offset = "0x118F5A0", VA = "0x181190BA0")]
    public CheckMagazineOperation(
        ushort id,
        ItemController controller,
        bool checkStatus,
        int skill,
        Item item,
        IInventoryProfileInfo profile
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C2C token=0x6012C2C RVA=0x1190BA0");
    }

    [Token(Token = "0x6012C2D")]
    [Address(RVA = "0x1190C90", Offset = "0x118F690", VA = "0x181190C90", Slot = "8")]
    protected override void ExecuteInternal(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C2D token=0x6012C2D RVA=0x1190C90");
    }

    [Token(Token = "0x6012C2E")]
    [Address(RVA = "0x1190E70", Offset = "0x118F870", VA = "0x181190E70")]
    public static void CheckMagazine(
        ItemController controller,
        Magazine magazine,
        IInventoryProfileInfo profile,
        bool status,
        int skill,
        bool notify = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C2E token=0x6012C2E RVA=0x1190E70");
    }

    [Token(Token = "0x6012C2F")]
    [Address(RVA = "0x1191280", Offset = "0x118FC80", VA = "0x181191280", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C2F token=0x6012C2F RVA=0x1191280");
    }

    [Token(Token = "0x6012C30")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C30 token=0x6012C30 RVA=0x6C2000");
    }

    [Token(Token = "0x6012C31")]
    [Address(RVA = "0x11913C0", Offset = "0x118FDC0", VA = "0x1811913C0", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C31 token=0x6012C31 RVA=0x11913C0");
    }
}
