// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT.BinarySerialization;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001928")]
[GenerateBinarySerialization]
public sealed class ItemDescriptor
{
    [Token(Token = "0x4009482")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public MongoID Id;

    [Token(Token = "0x4009483")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public MongoID TemplateId;

    [Token(Token = "0x4009484")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public int StackCount;

    [Token(Token = "0x4009485")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    public bool SpawnedInSession;

    [Token(Token = "0x4009486")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x45")]
    public byte ActiveCamora;

    [Token(Token = "0x4009487")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x46")]
    public bool IsUnderBarrelDeviceActive;

    [Token(Token = "0x4009488")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [Nullable]
    public MalfunctionDescriptor Malfunction;

    [Token(Token = "0x4009489")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [Nullable]
    public ItemInfoDescriptor UnsearchedInfo;

    [Token(Token = "0x400948A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [Nullable]
    public List<ItemComponentDescriptor> Components;

    [Token(Token = "0x400948B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [Nullable]
    public List<SlotDescriptor> Slots;

    [Token(Token = "0x400948C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [Nullable]
    public List<ShellTemplateDescriptor> ShellsInWeapon;

    [Token(Token = "0x400948D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [Nullable]
    public List<GridDescriptor> Grids;

    [Token(Token = "0x400948E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [Nullable]
    public List<StackSlotDescriptor> StackSlots;

    [Token(Token = "0x6009F8F")]
    [Address(RVA = "0x25A7480", Offset = "0x25A5E80", VA = "0x1825A7480")]
    public Item Deserialize([Optional] Dictionary<MongoID, Item> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F8F token=0x6009F8F RVA=0x25A7480");
    }

    [Token(Token = "0x6009F90")]
    public TItem Deserialize<TItem>([Optional] Dictionary<MongoID, Item> items)
        where TItem : Item
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F90 token=0x6009F90 RVA=unavailable");
    }

    [Token(Token = "0x6009F91")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ItemDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F91 token=0x6009F91 RVA=0x6C2000");
    }
}
