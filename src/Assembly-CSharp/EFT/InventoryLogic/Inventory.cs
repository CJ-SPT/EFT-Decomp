// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Diz.Binding;
using Diz.LanguageExtensions;
using EFT.Quests;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Mirror;
using Newtonsoft.Json;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002FC3")]
public sealed class Inventory
{
    [Token(Token = "0x2002FC4")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400FB24")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Comparison<ArmorComponent> _003C0_003E__OrderLockedLast;
    }

    [Serializable]
    [Token(Token = "0x2002FC5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400FB25")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400FB26")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Item, bool> _003C_003E9__28_0;

        [Token(Token = "0x400FB27")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Slot, bool> _003C_003E9__30_0;

        [Token(Token = "0x400FB28")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<Slot, string> _003C_003E9__30_1;

        [Token(Token = "0x400FB29")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<Weapon, bool> _003C_003E9__40_0;

        [Token(Token = "0x400FB2A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<string, Type> _003C_003E9__43_0;

        [Token(Token = "0x400FB2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<Slot, bool> _003C_003E9__43_1;

        [Token(Token = "0x400FB2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<Slot, bool> _003C_003E9__44_0;

        [Token(Token = "0x400FB2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public static Func<Slot, MongoID> _003C_003E9__44_1;

        [Token(Token = "0x6012411")]
        [Address(RVA = "0x110A2B0", Offset = "0x1108CB0", VA = "0x18110A2B0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012411 token=0x6012411 RVA=0x110A2B0");
        }

        [Token(Token = "0x6012412")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012412 token=0x6012412 RVA=0x6C2000");
        }

        [Token(Token = "0x6012413")]
        [Address(RVA = "0x110A350", Offset = "0x1108D50", VA = "0x18110A350")]
        internal bool _003Cget_AllRealPlayerItems_003Eb__28_0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012413 token=0x6012413 RVA=0x110A350");
        }

        [Token(Token = "0x6012414")]
        [Address(RVA = "0x7E4910", Offset = "0x7E3310", VA = "0x1807E4910")]
        internal bool _003Cget_EquippedInSlotsTemplateIds_003Eb__30_0(Slot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012414 token=0x6012414 RVA=0x7E4910");
        }

        [Token(Token = "0x6012415")]
        [Address(RVA = "0x110A410", Offset = "0x1108E10", VA = "0x18110A410")]
        internal string _003Cget_EquippedInSlotsTemplateIds_003Eb__30_1(Slot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012415 token=0x6012415 RVA=0x110A410");
        }

        [Token(Token = "0x6012416")]
        [Address(RVA = "0x110A450", Offset = "0x1108E50", VA = "0x18110A450")]
        internal bool _003CGetWeaponAssembly_003Eb__40_0(Weapon x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012416 token=0x6012416 RVA=0x110A450");
        }

        [Token(Token = "0x6012417")]
        [Address(RVA = "0x110A4B0", Offset = "0x1108EB0", VA = "0x18110A4B0")]
        internal Type _003CAllSlotsOfCategory_003Eb__43_0(string cat)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012417 token=0x6012417 RVA=0x110A4B0");
        }

        [Token(Token = "0x6012418")]
        [Address(RVA = "0x7E4910", Offset = "0x7E3310", VA = "0x1807E4910")]
        internal bool _003CAllSlotsOfCategory_003Eb__43_1(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012418 token=0x6012418 RVA=0x7E4910");
        }

        [Token(Token = "0x6012419")]
        [Address(RVA = "0x7E4910", Offset = "0x7E3310", VA = "0x1807E4910")]
        internal bool _003CAllSlotsContainItem_003Eb__44_0(Slot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012419 token=0x6012419 RVA=0x7E4910");
        }

        [Token(Token = "0x601241A")]
        [Address(RVA = "0x110A540", Offset = "0x1108F40", VA = "0x18110A540")]
        internal MongoID _003CAllSlotsContainItem_003Eb__44_1(Slot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601241A token=0x601241A RVA=0x110A540");
        }
    }

    [Token(Token = "0x2002FC6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass26_0
    {
        [Token(Token = "0x400FB2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string templateId;

        [Token(Token = "0x601241B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass26_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601241B token=0x601241B RVA=0x6C2000");
        }

        [Token(Token = "0x601241C")]
        [Address(RVA = "0x110A5B0", Offset = "0x1108FB0", VA = "0x18110A5B0")]
        internal bool _003CGetAllItemByTemplate_003Eb__0(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601241C token=0x601241C RVA=0x110A5B0");
        }
    }

    [Token(Token = "0x2002FC7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass40_0
    {
        [Token(Token = "0x400FB2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ConditionWeaponAssembly condition;

        [Token(Token = "0x400FB30")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool displayLog;

        [Token(Token = "0x601241D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass40_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601241D token=0x601241D RVA=0x6C2000");
        }

        [Token(Token = "0x601241E")]
        [Address(RVA = "0x110A620", Offset = "0x1109020", VA = "0x18110A620")]
        internal bool _003CGetWeaponAssembly_003Eb__1(Weapon x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601241E token=0x601241E RVA=0x110A620");
        }

        [Token(Token = "0x601241F")]
        [Address(RVA = "0x110A770", Offset = "0x1109170", VA = "0x18110A770")]
        internal bool _003CGetWeaponAssembly_003Eb__2(Weapon weapon)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601241F token=0x601241F RVA=0x110A770");
        }
    }

    [Token(Token = "0x2002FC8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass43_0
    {
        [Token(Token = "0x400FB31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Type type;

        [Token(Token = "0x6012420")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass43_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012420 token=0x6012420 RVA=0x6C2000");
        }

        [Token(Token = "0x6012421")]
        [Address(RVA = "0x110A7F0", Offset = "0x11091F0", VA = "0x18110A7F0")]
        internal bool _003CAllSlotsOfCategory_003Eb__2(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012421 token=0x6012421 RVA=0x110A7F0");
        }
    }

    [Token(Token = "0x2002FC9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass44_0
    {
        [Token(Token = "0x400FB32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MongoID[] slots;

        [Token(Token = "0x6012422")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass44_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012422 token=0x6012422 RVA=0x6C2000");
        }

        [Token(Token = "0x6012423")]
        [Address(RVA = "0x110A860", Offset = "0x1109260", VA = "0x18110A860")]
        internal bool _003CAllSlotsContainItem_003Eb__2(string itemId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012423 token=0x6012423 RVA=0x110A860");
        }
    }

    [Token(Token = "0x400FB10")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly bool CheckHash__BackingField;

    [Token(Token = "0x400FB11")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public InventoryEquipment Equipment;

    [Token(Token = "0x400FB12")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public Stash Stash;

    [Token(Token = "0x400FB13")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public readonly Stash QuestRaidItems;

    [Token(Token = "0x400FB14")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public Stash QuestStashItems;

    [Token(Token = "0x400FB15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public Dictionary<EAreaType, CompoundItem> HideoutAreaStashes;

    [Token(Token = "0x400FB16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public CompoundItem HideoutCustomizationStash;

    [Token(Token = "0x400FB17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public readonly SortingTable SortingTable;

    [Token(Token = "0x400FB18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public readonly FastAccess FastAccess;

    [Token(Token = "0x400FB19")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public readonly Deferred<float> TotalWeight;

    [Token(Token = "0x400FB1A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public readonly Deferred<float> TotalWeightEliteSkill;

    [Token(Token = "0x400FB1B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public readonly List<Error> DeserializationErrors;

    [Token(Token = "0x400FB1C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public Dictionary<MongoID, int> DiscardLimits;

    [Token(Token = "0x400FB1D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public readonly FavoriteItemsStorage FavoriteItemsStorage;

    [Token(Token = "0x400FB1E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly List<Slot> _preallocatedSlotsList;

    [Token(Token = "0x400FB1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public Action<EAreaType, CompoundItem> OnAreaStashUpdate;

    [Token(Token = "0x400FB20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private readonly BindableEvent _onWeightUpdated;

    [Token(Token = "0x400FB21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static readonly EquipmentSlot[] BindAvailableSlotsExtended;

    [Token(Token = "0x400FB22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    public static readonly EquipmentSlot[] ArmorSlots;

    [Token(Token = "0x400FB23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public static readonly EquipmentSlot[] FastAccessSlots;

    [Token(Token = "0x17002EFD")]
    [JsonIgnore]
    public bool CheckHash
    {
        [Token(Token = "0x60123F6")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060123F6 nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CheckHash__BackingField;
        }
    }

    [Token(Token = "0x17002EFE")]
    public IBindableEvent OnWeightUpdated
    {
        [Token(Token = "0x60123F7")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060123F7 token=0x60123F7 RVA=0x702D30"); }
    }

    [Token(Token = "0x17002EFF")]
    public IEnumerable<Item> AllRealPlayerItems
    {
        [Token(Token = "0x60123FB")]
        [Address(RVA = "0x11073B0", Offset = "0x1105DB0", VA = "0x1811073B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060123FB token=0x60123FB RVA=0x11073B0"); }
    }

    [Token(Token = "0x17002F00")]
    public List<string> EquippedInSlotsTemplateIds
    {
        [Token(Token = "0x60123FC")]
        [Address(RVA = "0x1107540", Offset = "0x1105F40", VA = "0x181107540")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060123FC token=0x60123FC RVA=0x1107540"); }
    }

    [Token(Token = "0x60123F8")]
    [Address(RVA = "0x11068D0", Offset = "0x11052D0", VA = "0x1811068D0")]
    public Inventory(
        InventoryEquipment equipment,
        [CanBeNull] Stash stash,
        [CanBeNull] Stash questRaidItems,
        [CanBeNull] Stash questStashItems,
        [CanBeNull] SortingTable sortingTable,
        [CanBeNull] CompoundItem hideoutCustomizationStash,
        Dictionary<EAreaType, CompoundItem> hideoutAreaStashes,
        Dictionary<EBoundItem, MongoID> fastAccess,
        Dictionary<MongoID, int> discardLimits,
        List<MongoID> favoriteItems,
        List<Error> deserializationErrors,
        bool checkHash
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060123F8 token=0x60123F8 RVA=0x11068D0");
    }

    [Token(Token = "0x60123F9")]
    [Address(RVA = "0x11070D0", Offset = "0x1105AD0", VA = "0x1811070D0")]
    public void UpdateTotalWeight([Optional] EventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060123F9 token=0x60123F9 RVA=0x11070D0");
    }

    [Token(Token = "0x60123FA")]
    [Address(RVA = "0x1107280", Offset = "0x1105C80", VA = "0x181107280")]
    public IEnumerable<Item> GetAllItemByTemplate(string templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060123FA token=0x60123FA RVA=0x1107280");
    }

    [Token(Token = "0x60123FD")]
    [Address(RVA = "0x1107AF0", Offset = "0x11064F0", VA = "0x181107AF0")]
    public int CreateInventoryHashSum([Optional] EquipmentSlot[] excludedSLots)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060123FD token=0x60123FD RVA=0x1107AF0");
    }

    [Token(Token = "0x60123FE")]
    [Address(RVA = "0x1107C40", Offset = "0x1106640", VA = "0x181107C40")]
    public IEnumerable<Item> GetPlayerItems(EPlayerItems itemsMask = EPlayerItems.All)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060123FE token=0x60123FE RVA=0x1107C40");
    }

    [Token(Token = "0x60123FF")]
    [Address(RVA = "0x11080A0", Offset = "0x1106AA0", VA = "0x1811080A0")]
    public void GetPlayerItemsNonAlloc(List<Item> items, EPlayerItems itemsMask = EPlayerItems.All)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060123FF token=0x60123FF RVA=0x11080A0");
    }

    [Token(Token = "0x6012400")]
    [Address(RVA = "0x1108400", Offset = "0x1106E00", VA = "0x181108400")]
    public IEnumerable<Item> GetItemsInSlots(IEnumerable<EquipmentSlot> slots)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012400 token=0x6012400 RVA=0x1108400");
    }

    [Token(Token = "0x6012401")]
    [Address(RVA = "0x1108580", Offset = "0x1106F80", VA = "0x181108580")]
    public void GetPutOnArmorsNonAlloc([NotNull] List<ArmorComponent> armorComponents)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012401 token=0x6012401 RVA=0x1108580");
    }

    [Token(Token = "0x6012402")]
    [Address(RVA = "0x11089B0", Offset = "0x11073B0", VA = "0x1811089B0")]
    private static int OrderLockedLast(ArmorComponent first, ArmorComponent second)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012402 token=0x6012402 RVA=0x11089B0");
    }

    [Token(Token = "0x6012403")]
    [Address(RVA = "0x1108A20", Offset = "0x1107420", VA = "0x181108A20")]
    private static int OrderArmorComponent(ArmorComponent armorComponent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012403 token=0x6012403 RVA=0x1108A20");
    }

    [Token(Token = "0x6012404")]
    [Address(RVA = "0x1108B10", Offset = "0x1107510", VA = "0x181108B10")]
    public EquipmentPenaltyComponent GetPutOnBackpack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012404 token=0x6012404 RVA=0x1108B10");
    }

    [Token(Token = "0x6012405")]
    [Address(RVA = "0x1108BA0", Offset = "0x11075A0", VA = "0x181108BA0")]
    public IEnumerable<ArmorComponent> GetPutOnArmors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012405 token=0x6012405 RVA=0x1108BA0");
    }

    [Token(Token = "0x6012406")]
    [Address(RVA = "0x1108C20", Offset = "0x1107620", VA = "0x181108C20")]
    public static List<Item> GetWeaponAssembly(IEnumerable<Item> collection, ConditionWeaponAssembly condition, bool displayLog = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012406 token=0x6012406 RVA=0x1108C20");
    }

    [Token(Token = "0x6012407")]
    [Address(RVA = "0x1108F90", Offset = "0x1107990", VA = "0x181108F90")]
    public static bool HasMissingVitalParts(CompoundItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012407 token=0x6012407 RVA=0x1108F90");
    }

    [Token(Token = "0x6012408")]
    [Address(RVA = "0x11090E0", Offset = "0x1107AE0", VA = "0x1811090E0")]
    public static bool IsWeaponFitsCondition(Weapon weapon, ConditionWeaponAssembly condition, bool displayLog = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012408 token=0x6012408 RVA=0x11090E0");
    }

    [Token(Token = "0x6012409")]
    [Address(RVA = "0x1109670", Offset = "0x1108070", VA = "0x181109670")]
    private static bool AllSlotsOfCategory(CompoundItem weapon, [CanBeNull] string[] types)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012409 token=0x6012409 RVA=0x1109670");
    }

    [Token(Token = "0x601240A")]
    [Address(RVA = "0x1109AF0", Offset = "0x11084F0", VA = "0x181109AF0")]
    private static bool AllSlotsContainItem(CompoundItem weapon, [CanBeNull] string[] itemIds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601240A token=0x601240A RVA=0x1109AF0");
    }

    [Token(Token = "0x601240B")]
    [Address(RVA = "0x1109EE0", Offset = "0x11088E0", VA = "0x181109EE0")]
    private static bool Test(float current, WeaponAssemblyParameter parameter, Weapon weapon, string name, bool displayLog)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601240B token=0x601240B RVA=0x1109EE0");
    }

    [Token(Token = "0x601240C")]
    [Address(RVA = "0x1109F10", Offset = "0x1108910", VA = "0x181109F10")]
    public static Inventory Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601240C token=0x601240C RVA=0x1109F10");
    }

    [Token(Token = "0x601240D")]
    [Address(RVA = "0x1109F80", Offset = "0x1108980", VA = "0x181109F80")]
    static Inventory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601240D token=0x601240D RVA=0x1109F80");
    }

    [Token(Token = "0x601240E")]
    [Address(RVA = "0x110A1D0", Offset = "0x1108BD0", VA = "0x18110A1D0")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__24_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601240E token=0x601240E RVA=0x110A1D0");
    }

    [Token(Token = "0x601240F")]
    [Address(RVA = "0x110A240", Offset = "0x1108C40", VA = "0x18110A240")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__24_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601240F token=0x601240F RVA=0x110A240");
    }

    [Token(Token = "0x6012410")]
    [Address(RVA = "0x110A260", Offset = "0x1108C60", VA = "0x18110A260")]
    [CompilerGenerated]
    private Item _003CGetItemsInSlots_003Eb__34_0(EquipmentSlot x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012410 token=0x6012410 RVA=0x110A260");
    }
}
