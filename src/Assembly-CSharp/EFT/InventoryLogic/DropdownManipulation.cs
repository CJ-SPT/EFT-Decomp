// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030FE")]
public abstract class DropdownManipulation
{
    [Token(Token = "0x400FFCD")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly InventoryController InventoryController__BackingField;

    [Token(Token = "0x400FFCE")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly CompoundItem[] Collections__BackingField;

    [Token(Token = "0x17003019")]
    protected InventoryController InventoryController
    {
        [Token(Token = "0x6012B36")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012B36 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InventoryController__BackingField;
        }
    }

    [Token(Token = "0x1700301A")]
    protected CompoundItem[] Collections
    {
        [Token(Token = "0x6012B37")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012B37 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Collections__BackingField;
        }
    }

    [Token(Token = "0x6012B38")]
    [Address(RVA = "0x1181240", Offset = "0x117FC40", VA = "0x181181240")]
    protected DropdownManipulation(CompoundItem[] collections, InventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B38 token=0x6012B38 RVA=0x1181240");
    }

    [Token(Token = "0x6012B39")]
    public abstract IEnumerable<Item> GetItemCollections(Slot slot);

    [Token(Token = "0x6012B3A")]
    protected abstract bool Select(Item item, Slot slot, bool simulate, out Error error);

    [Token(Token = "0x6012B3B")]
    public abstract EEditBuildItemAvailability GetItemAvailability(Item item);

    [Token(Token = "0x6012B3C")]
    [Address(RVA = "0x11812F0", Offset = "0x117FCF0", VA = "0x1811812F0")]
    private static void PlayUseSound(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B3C token=0x6012B3C RVA=0x11812F0");
    }

    [Token(Token = "0x6012B3D")]
    [Address(RVA = "0x11813B0", Offset = "0x117FDB0", VA = "0x1811813B0")]
    private static void PlayInstallationSound(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B3D token=0x6012B3D RVA=0x11813B0");
    }

    [Token(Token = "0x6012B3E")]
    [Address(RVA = "0x1181590", Offset = "0x117FF90", VA = "0x181181590")]
    public bool Select(Item item, Slot slot, out Error error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B3E token=0x6012B3E RVA=0x1181590");
    }

    [Token(Token = "0x6012B3F")]
    [Address(RVA = "0x1181740", Offset = "0x1180140", VA = "0x181181740")]
    public bool SelectCheck(Item item, Slot slot, out Error error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B3F token=0x6012B3F RVA=0x1181740");
    }
}
