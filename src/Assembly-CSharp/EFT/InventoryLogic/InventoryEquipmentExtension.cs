// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002FF8")]
public static class InventoryEquipmentExtension
{
    [Serializable]
    [Token(Token = "0x2002FF9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400FBB4")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400FBB5")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Slot, Item> _003C_003E9__7_0;

        [Token(Token = "0x60124FF")]
        [Address(RVA = "0x11179E0", Offset = "0x11163E0", VA = "0x1811179E0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124FF token=0x60124FF RVA=0x11179E0");
        }

        [Token(Token = "0x6012500")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012500 token=0x6012500 RVA=0x6C2000");
        }

        [Token(Token = "0x6012501")]
        [Address(RVA = "0x7BF060", Offset = "0x7BDA60", VA = "0x1807BF060")]
        internal Item _003CGetCollections_003Eb__7_0(Slot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012501 token=0x6012501 RVA=0x7BF060");
        }
    }

    [Token(Token = "0x2002FFA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x400FBB6")]
        [FieldOffset(Offset = "0x10")]
        public Item item;

        [Token(Token = "0x6012502")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012502 token=0x6012502 RVA=0x6C2000");
        }

        [Token(Token = "0x6012503")]
        [Address(RVA = "0x1117A80", Offset = "0x1116480", VA = "0x181117A80")]
        internal bool _003CIsItemEquipped_003Eb__0(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012503 token=0x6012503 RVA=0x1117A80");
        }
    }

    [Token(Token = "0x60124F5")]
    [Address(RVA = "0x11166D0", Offset = "0x11150D0", VA = "0x1811166D0")]
    public static IEnumerable<IContainer> GetPrioritizedContainersForLoot(this InventoryEquipment equipment, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124F5 token=0x60124F5 RVA=0x11166D0");
    }

    [Token(Token = "0x60124F6")]
    [Address(RVA = "0x1116CA0", Offset = "0x11156A0", VA = "0x181116CA0")]
    public static IEnumerable<Grid> GetPrioritizedGridsForLoot(this InventoryEquipment equipment, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124F6 token=0x60124F6 RVA=0x1116CA0");
    }

    [Token(Token = "0x60124F7")]
    [Address(RVA = "0x1116D00", Offset = "0x1115700", VA = "0x181116D00")]
    public static IEnumerable<Grid> GetPrioritizedGridsForUnloadedObject(this InventoryEquipment equipment, bool backpackIncluded = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124F7 token=0x60124F7 RVA=0x1116D00");
    }

    [Token(Token = "0x60124F8")]
    [Address(RVA = "0x1116FB0", Offset = "0x11159B0", VA = "0x181116FB0")]
    private static Grid[] GetSearchedItemGrids(SearchableItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124F8 token=0x60124F8 RVA=0x1116FB0");
    }

    [Token(Token = "0x60124F9")]
    [Address(RVA = "0x11170A0", Offset = "0x1115AA0", VA = "0x1811170A0")]
    public static IEnumerable<Slot> GetAllSlots(this InventoryEquipment equipment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124F9 token=0x60124F9 RVA=0x11170A0");
    }

    [Token(Token = "0x60124FA")]
    [Address(RVA = "0x1117180", Offset = "0x1115B80", VA = "0x181117180")]
    public static void GetSlotsByNameNonAlloc(
        this InventoryEquipment equipment,
        IEnumerable<EquipmentSlot> slotNames,
        [NotNull] IList<Slot> preallocatedList
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124FA token=0x60124FA RVA=0x1117180");
    }

    [Token(Token = "0x60124FB")]
    [Address(RVA = "0x1117430", Offset = "0x1115E30", VA = "0x181117430")]
    public static IEnumerable<Slot> GetSlotsByName(this InventoryEquipment equipment, IEnumerable<EquipmentSlot> slotNames)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124FB token=0x60124FB RVA=0x1117430");
    }

    [Token(Token = "0x60124FC")]
    [Address(RVA = "0x11174C0", Offset = "0x1115EC0", VA = "0x1811174C0")]
    public static IEnumerable<CompoundItem> GetCollections(this InventoryEquipment equipment, IEnumerable<EquipmentSlot> slotNames)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124FC token=0x60124FC RVA=0x11174C0");
    }

    [Token(Token = "0x60124FD")]
    [Address(RVA = "0x11176B0", Offset = "0x11160B0", VA = "0x1811176B0")]
    public static bool IsItemEquipped(this InventoryEquipment equipment, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124FD token=0x60124FD RVA=0x11176B0");
    }

    [Token(Token = "0x60124FE")]
    [Address(RVA = "0x11177D0", Offset = "0x11161D0", VA = "0x1811177D0")]
    public static bool TryGetHeadphones(this InventoryEquipment equipment, out Headphones headphones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124FE token=0x60124FE RVA=0x11177D0");
    }
}
