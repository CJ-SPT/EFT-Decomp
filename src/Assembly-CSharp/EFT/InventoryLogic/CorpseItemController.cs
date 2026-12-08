// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Common;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002FCF")]
public sealed class CorpseItemController : PersonItemController
{
    [Serializable]
    [Token(Token = "0x2002FD0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400FB3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400FB3B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<ContainerCollection, IEnumerable<IContainer>> _003C_003E9__4_0;

        [Token(Token = "0x6012439")]
        [Address(RVA = "0x110BC60", Offset = "0x110A660", VA = "0x18110BC60")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012439 token=0x6012439 RVA=0x110BC60");
        }

        [Token(Token = "0x601243A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601243A token=0x601243A RVA=0x6C2000");
        }

        [Token(Token = "0x601243B")]
        [Address(RVA = "0x852580", Offset = "0x850F80", VA = "0x180852580")]
        internal IEnumerable<IContainer> _003COutProcess_003Eb__4_0(ContainerCollection x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601243B token=0x601243B RVA=0x852580");
        }
    }

    [Token(Token = "0x2002FD1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x400FB3C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IContainer container;

        [Token(Token = "0x601243C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601243C token=0x601243C RVA=0x6C2000");
        }

        [Token(Token = "0x601243D")]
        [Address(RVA = "0xB01860", Offset = "0xB00260", VA = "0x180B01860")]
        internal bool _003CCanSetMod_003Eb__0(Slot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601243D token=0x601243D RVA=0xB01860");
        }
    }

    [Token(Token = "0x400FB37")]
    private const string ITEM_CONTROLLER_NAME = "Corpse";

    [Token(Token = "0x400FB38")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private readonly ContainerCollectionView _containerCollectionView;

    [Token(Token = "0x400FB39")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    public readonly string KilledProfileID;

    [Token(Token = "0x6012434")]
    [Address(RVA = "0x110AFB0", Offset = "0x11099B0", VA = "0x18110AFB0")]
    public CorpseItemController(
        Item rootItem,
        EPlayerSide side,
        string profileId,
        string killedProfileID,
        [Optional] [DefaultParameterValue(true)] bool canBeLocalized,
        [Optional] [MetadataOffset(Offset = "0x10FA70")] EOwnerType type,
        [Optional] MongoID firstId,
        [Optional] ContainerCollectionView containerCollectionView
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012434 token=0x6012434 RVA=0x110AFB0");
    }

    [Token(Token = "0x6012435")]
    [Address(RVA = "0x110B1D0", Offset = "0x1109BD0", VA = "0x18110B1D0", Slot = "89")]
    protected override void OutProcess(
        ItemController executor,
        Item item,
        ItemAddress from,
        ItemAddress to,
        IInventoryOperation operation,
        Callback callback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012435 token=0x6012435 RVA=0x110B1D0");
    }

    [Token(Token = "0x6012436")]
    [Address(RVA = "0x110B6B0", Offset = "0x110A0B0", VA = "0x18110B6B0", Slot = "90")]
    protected override void InProcess(
        ItemController executor,
        Item item,
        ItemAddress to,
        bool succeed,
        IInventoryOperation operation,
        Callback callback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012436 token=0x6012436 RVA=0x110B6B0");
    }

    [Token(Token = "0x6012437")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void FoldStock(Weapon item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012437 token=0x6012437 RVA=0x6C2000");
    }

    [Token(Token = "0x6012438")]
    [Address(RVA = "0x110BB10", Offset = "0x110A510", VA = "0x18110BB10")]
    public bool CanSetMod(Weapon item, IContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012438 token=0x6012438 RVA=0x110BB10");
    }
}
