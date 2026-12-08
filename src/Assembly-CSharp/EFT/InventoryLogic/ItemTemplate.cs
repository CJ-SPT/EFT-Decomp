// MIXED SOURCE: marked bodies are reimplemented; remaining concrete bodies explicitly throw.
// Original Token/Address/FieldOffset metadata and unrecovered declarations are retained.
// Per-member evidence: .source-status.json and .unrecovered-methods.json.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;
using Newtonsoft.Json;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002EB2")]
public class ItemTemplate : IUnlootableComponentTemplate, IAnimationVariantsComponentTemplate, IItemTemplate
{
    [Token(Token = "0x2002EB3")]
    public class TemplateSerializer : PolymorphicSerializer<ItemTemplate, string>
    {
        [Token(Token = "0x400F7F7")]
        private const bool IGNORE_ERRORS = false;

        [Token(Token = "0x400F7F8")]
        [FieldOffset(Offset = "0x20")]
        public string _id;

        [Token(Token = "0x400F7F9")]
        [FieldOffset(Offset = "0x28")]
        public string _name;

        [Token(Token = "0x400F7FA")]
        [FieldOffset(Offset = "0x30")]
        public NodeType _type;

        [Token(Token = "0x400F7FB")]
        [FieldOffset(Offset = "0x38")]
        public FlatItem[] _items;

        [Token(Token = "0x6011E27")]
        [Address(RVA = "0x10C3FD0", Offset = "0x10C29D0", VA = "0x1810C3FD0", Slot = "4")]
        protected override string TypeToKey(Type serializedType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E27 token=0x6011E27 RVA=0x10C3FD0");
        }

        [Token(Token = "0x6011E28")]
        [Address(RVA = "0x10C4050", Offset = "0x10C2A50", VA = "0x1810C4050", Slot = "5")]
        protected override Type KeyToType(string serializedType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E28 token=0x6011E28 RVA=0x10C4050");
        }

        [Token(Token = "0x6011E29")]
        [Address(RVA = "0x10C4190", Offset = "0x10C2B90", VA = "0x1810C4190")]
        private static Type TryGetTemplateType(string typeId, string serializedType, string itemName, string description)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E29 token=0x6011E29 RVA=0x10C4190");
        }

        [Token(Token = "0x6011E2A")]
        [Address(RVA = "0x10C43A0", Offset = "0x10C2DA0", VA = "0x1810C43A0", Slot = "6")]
        public override ItemTemplate Deserialize(JsonReader reader, Type objectType, JsonSerializer serializer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E2A token=0x6011E2A RVA=0x10C43A0");
        }

        [Token(Token = "0x6011E2B")]
        [Address(RVA = "0x10C4630", Offset = "0x10C3030", VA = "0x1810C4630")]
        public TemplateSerializer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E2B token=0x6011E2B RVA=0x10C4630");
        }
    }

    [Token(Token = "0x2002EB4")]
    [CompilerGenerated]
    private sealed class _003Cget_AllResources_003Ed__54
        : IEnumerable<ResourceKey>,
            IEnumerable,
            IEnumerator<ResourceKey>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400F7FC")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400F7FD")]
        [FieldOffset(Offset = "0x18")]
        private ResourceKey _003C_003E2__current;

        [Token(Token = "0x400F7FE")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400F7FF")]
        [FieldOffset(Offset = "0x28")]
        public ItemTemplate _003C_003E4__this;

        [Token(Token = "0x17002CF4")]
        private ResourceKey System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EResourceKey_003E_002ECurrent
        {
            [Token(Token = "0x6011E2F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E2F token=0x6011E2F RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002CF5")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6011E31")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E31 token=0x6011E31 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6011E2C")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_AllResources_003Ed__54(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E2C token=0x6011E2C RVA=0x76B320");
        }

        [Token(Token = "0x6011E2D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E2D token=0x6011E2D RVA=0x6C2000");
        }

        [Token(Token = "0x6011E2E")]
        [Address(RVA = "0x10C4660", Offset = "0x10C3060", VA = "0x1810C4660", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E2E token=0x6011E2E RVA=0x10C4660");
        }

        [Token(Token = "0x6011E30")]
        [Address(RVA = "0x10C47D0", Offset = "0x10C31D0", VA = "0x1810C47D0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E30 token=0x6011E30 RVA=0x10C47D0");
        }

        [Token(Token = "0x6011E32")]
        [Address(RVA = "0x10C4810", Offset = "0x10C3210", VA = "0x1810C4810", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<ResourceKey> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EResourceKey_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E32 token=0x6011E32 RVA=0x10C4810");
        }

        [Token(Token = "0x6011E33")]
        [Address(RVA = "0x10C4810", Offset = "0x10C3210", VA = "0x1810C4810", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E33 token=0x6011E33 RVA=0x10C4810");
        }
    }

    [Token(Token = "0x400F7C1")]
    [FieldOffset(Offset = "0x10")]
    public string Name;

    [Token(Token = "0x400F7C2")]
    [FieldOffset(Offset = "0x18")]
    public string ShortName;

    [Token(Token = "0x400F7C3")]
    [FieldOffset(Offset = "0x20")]
    public string Description;

    [Token(Token = "0x400F7C4")]
    [FieldOffset(Offset = "0x28")]
    public float Weight;

    [Token(Token = "0x400F7C5")]
    [FieldOffset(Offset = "0x2C")]
    public bool ExaminedByDefault;

    [Token(Token = "0x400F7C6")]
    [FieldOffset(Offset = "0x30")]
    public float ExamineTime;

    [Token(Token = "0x400F7C7")]
    [FieldOffset(Offset = "0x34")]
    public bool QuestItem;

    [Token(Token = "0x400F7C8")]
    [FieldOffset(Offset = "0x38")]
    public TaxonomyColor BackgroundColor;

    [Token(Token = "0x400F7C9")]
    [FieldOffset(Offset = "0x3C")]
    public int Width;

    [Token(Token = "0x400F7CA")]
    [FieldOffset(Offset = "0x40")]
    public int Height;

    [Token(Token = "0x400F7CB")]
    [FieldOffset(Offset = "0x44")]
    public int ExtraSizeLeft;

    [Token(Token = "0x400F7CC")]
    [FieldOffset(Offset = "0x48")]
    public int ExtraSizeRight;

    [Token(Token = "0x400F7CD")]
    [FieldOffset(Offset = "0x4C")]
    public int ExtraSizeUp;

    [Token(Token = "0x400F7CE")]
    [FieldOffset(Offset = "0x50")]
    public int ExtraSizeDown;

    [Token(Token = "0x400F7CF")]
    [FieldOffset(Offset = "0x54")]
    public bool ExtraSizeForceAdd;

    [Token(Token = "0x400F7D0")]
    [FieldOffset(Offset = "0x58")]
    public int StackMaxSize;

    [Token(Token = "0x400F7D1")]
    [FieldOffset(Offset = "0x5C")]
    public int StackObjectsCount;

    [Token(Token = "0x400F7D2")]
    [FieldOffset(Offset = "0x60")]
    public int CreditsPrice;

    [Token(Token = "0x400F7D3")]
    [FieldOffset(Offset = "0x68")]
    public string ItemSound;

    [Token(Token = "0x400F7D4")]
    [FieldOffset(Offset = "0x70")]
    public ResourceKey Prefab;

    [Token(Token = "0x400F7D5")]
    [FieldOffset(Offset = "0x78")]
    public ResourceKey UsePrefab;

    [Token(Token = "0x400F7D6")]
    [FieldOffset(Offset = "0x80")]
    public ELootRarity Rarity;

    [Token(Token = "0x400F7D7")]
    [FieldOffset(Offset = "0x84")]
    public float SpawnChance;

    [Token(Token = "0x400F7D8")]
    [FieldOffset(Offset = "0x88")]
    public bool NotShownInSlot;

    [Token(Token = "0x400F7D9")]
    [FieldOffset(Offset = "0x8C")]
    public int LootExperience;

    [Token(Token = "0x400F7DA")]
    [FieldOffset(Offset = "0x90")]
    public bool HideEntrails;

    [Token(Token = "0x400F7DB")]
    [FieldOffset(Offset = "0x94")]
    public int ExamineExperience;

    [Token(Token = "0x400F7DC")]
    [FieldOffset(Offset = "0x98")]
    public int RepairCost;

    [Token(Token = "0x400F7DD")]
    [FieldOffset(Offset = "0x9C")]
    public int RepairSpeed;

    [Token(Token = "0x400F7DE")]
    [FieldOffset(Offset = "0xA0")]
    public bool MergesWithChildren;

    [Token(Token = "0x400F7DF")]
    [FieldOffset(Offset = "0xA1")]
    public bool CanSellOnRagfair;

    [Token(Token = "0x400F7E0")]
    [FieldOffset(Offset = "0xA4")]
    public int RagfairLevelToTrade;

    [Token(Token = "0x400F7E1")]
    [FieldOffset(Offset = "0xA8")]
    public bool CanRequireOnRagfair;

    [Token(Token = "0x400F7E2")]
    [FieldOffset(Offset = "0xB0")]
    public MongoID[] ConflictingItems;

    [Token(Token = "0x400F7E3")]
    [FieldOffset(Offset = "0xB8")]
    public int AnimationVariantsNumber;

    [Token(Token = "0x400F7E4")]
    [FieldOffset(Offset = "0xBC")]
    public float RagFairCommissionModifier;

    [Token(Token = "0x400F7E5")]
    [FieldOffset(Offset = "0xC0")]
    public bool IsAlwaysAvailableForInsurance;

    [Token(Token = "0x400F7E6")]
    [FieldOffset(Offset = "0xC1")]
    public bool InsuranceDisabled;

    [Token(Token = "0x400F7E7")]
    [FieldOffset(Offset = "0xC4")]
    [CompilerGenerated]
    private int DiscardLimit__BackingField;

    [Token(Token = "0x400F7E8")]
    [FieldOffset(Offset = "0xC8")]
    public bool Unlootable;

    [Token(Token = "0x400F7E9")]
    [FieldOffset(Offset = "0xC9")]
    public bool IsUnremovable;

    [Token(Token = "0x400F7EA")]
    [FieldOffset(Offset = "0xCA")]
    public bool IsSpecialSlotOnly;

    [Token(Token = "0x400F7EB")]
    [FieldOffset(Offset = "0xCB")]
    public bool IsSecretExitRequirement;

    [Token(Token = "0x400F7EC")]
    [FieldOffset(Offset = "0xCC")]
    public bool LeftHandItem;

    [Token(Token = "0x400F7ED")]
    [FieldOffset(Offset = "0xD0")]
    public string UnlootableFromSlot;

    [Token(Token = "0x400F7EE")]
    [FieldOffset(Offset = "0xD8")]
    public EPlayerSideMask UnlootableFromSide;

    [Token(Token = "0x400F7EF")]
    [FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private MongoID _id__BackingField;

    [Token(Token = "0x400F7F0")]
    [FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private string _name__BackingField;

    [Token(Token = "0x400F7F1")]
    [FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private MongoID? ParentId__BackingField;

    [Token(Token = "0x400F7F2")]
    [FieldOffset(Offset = "0x120")]
    [CompilerGenerated]
    private NodeType _type__BackingField;

    [Token(Token = "0x400F7F3")]
    [FieldOffset(Offset = "0x128")]
    protected List<IItemComponent> ReadonlyComponents;

    [Token(Token = "0x400F7F4")]
    [FieldOffset(Offset = "0x130")]
    private List<ItemTemplate> _children;

    [Token(Token = "0x400F7F5")]
    [FieldOffset(Offset = "0x138")]
    [JsonIgnore]
    private IReadOnlyList<ItemTemplate> _compatibleItems;

    [Token(Token = "0x400F7F6")]
    [FieldOffset(Offset = "0x140")]
    [CompilerGenerated]
    private ItemTemplate Parent__BackingField;

    [Token(Token = "0x17002CE3")]
    public virtual int DiscardLimit
    {
        [Token(Token = "0x6011E09")]
        [Address(RVA = "0x7299D0", Offset = "0x7283D0", VA = "0x1807299D0", Slot = "7")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E09 token=0x6011E09 RVA=0x7299D0"); }
        [Token(Token = "0x6011E0A")]
        [Address(RVA = "0x7299E0", Offset = "0x7283E0", VA = "0x1807299E0", Slot = "8")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E0A token=0x6011E0A RVA=0x7299E0"); }
    }

    [Token(Token = "0x17002CE4")]
    public string ShortNameLocalizationKey
    {
        [Token(Token = "0x6011E0B")]
        [Address(RVA = "0x10C3360", Offset = "0x10C1D60", VA = "0x1810C3360")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E0B token=0x6011E0B RVA=0x10C3360"); }
    }

    [Token(Token = "0x17002CE5")]
    public string NameLocalizationKey
    {
        [Token(Token = "0x6011E0C")]
        [Address(RVA = "0x10C3430", Offset = "0x10C1E30", VA = "0x1810C3430")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E0C token=0x6011E0C RVA=0x10C3430"); }
    }

    [Token(Token = "0x17002CE6")]
    public string DescriptionLocalizationKey
    {
        [Token(Token = "0x6011E0D")]
        [Address(RVA = "0x10C3500", Offset = "0x10C1F00", VA = "0x1810C3500")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E0D token=0x6011E0D RVA=0x10C3500"); }
    }

    [Token(Token = "0x17002CE7")]
    public virtual IEnumerable<ResourceKey> AllResources
    {
        [Token(Token = "0x6011E0E")]
        [Address(RVA = "0x109A3C0", Offset = "0x1098DC0", VA = "0x18109A3C0", Slot = "9")]
        [IteratorStateMachine(typeof(_003Cget_AllResources_003Ed__54))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E0E token=0x6011E0E RVA=0x109A3C0"); }
    }

    [Token(Token = "0x17002CE8")]
    public ExtraSize ExtraSize
    {
        [Token(Token = "0x6011E0F")]
        [Address(RVA = "0x10C35D0", Offset = "0x10C1FD0", VA = "0x1810C35D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E0F token=0x6011E0F RVA=0x10C35D0"); }
    }

    [Token(Token = "0x17002CE9")]
    private string EFT_002EInventoryLogic_002EIUnlootableComponentTemplate_002ESlotName
    {
        [Token(Token = "0x6011E10")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70", Slot = "4")]
        get
        {
            // Reimplemented token=0x06011E10 nativeRVA=0x702D70.
            // Evidence: evidence/simple-method-candidates.json.
            return UnlootableFromSlot;
        }
    }

    [Token(Token = "0x17002CEA")]
    private EPlayerSideMask EFT_002EInventoryLogic_002EIUnlootableComponentTemplate_002ESide
    {
        [Token(Token = "0x6011E11")]
        [Address(RVA = "0x729A70", Offset = "0x728470", VA = "0x180729A70", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E11 token=0x6011E11 RVA=0x729A70"); }
    }

    [Token(Token = "0x17002CEB")]
    private int EFT_002EInventoryLogic_002EIAnimationVariantsComponentTemplate_002EAnimationVariantsNumber
    {
        [Token(Token = "0x6011E12")]
        [Address(RVA = "0x729970", Offset = "0x728370", VA = "0x180729970", Slot = "6")]
        get
        {
            // Reimplemented token=0x06011E12 nativeRVA=0x729970.
            // Evidence: evidence/simple-method-candidates.json.
            return AnimationVariantsNumber;
        }
    }

    [Token(Token = "0x17002CEC")]
    public MongoID _id
    {
        [Token(Token = "0x6011E13")]
        [Address(RVA = "0x10C3670", Offset = "0x10C2070", VA = "0x1810C3670")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E13 token=0x6011E13 RVA=0x10C3670"); }
        [Token(Token = "0x6011E14")]
        [Address(RVA = "0x10C3690", Offset = "0x10C2090", VA = "0x1810C3690")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E14 token=0x6011E14 RVA=0x10C3690"); }
    }

    [Token(Token = "0x17002CED")]
    public string _name
    {
        [Token(Token = "0x6011E15")]
        [Address(RVA = "0x722FA0", Offset = "0x7219A0", VA = "0x180722FA0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E15 token=0x6011E15 RVA=0x722FA0"); }
        [Token(Token = "0x6011E16")]
        [Address(RVA = "0x722FB0", Offset = "0x7219B0", VA = "0x180722FB0")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E16 token=0x6011E16 RVA=0x722FB0"); }
    }

    [Token(Token = "0x17002CEE")]
    [JsonProperty("_parent")]
    public MongoID? ParentId
    {
        [Token(Token = "0x6011E17")]
        [Address(RVA = "0x10C3700", Offset = "0x10C2100", VA = "0x1810C3700")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E17 token=0x6011E17 RVA=0x10C3700"); }
        [Token(Token = "0x6011E18")]
        [Address(RVA = "0x10C3720", Offset = "0x10C2120", VA = "0x1810C3720")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E18 token=0x6011E18 RVA=0x10C3720"); }
    }

    [Token(Token = "0x17002CEF")]
    public NodeType _type
    {
        [Token(Token = "0x6011E19")]
        [Address(RVA = "0x729CB0", Offset = "0x7286B0", VA = "0x180729CB0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E19 token=0x6011E19 RVA=0x729CB0"); }
        [Token(Token = "0x6011E1A")]
        [Address(RVA = "0x729CC0", Offset = "0x7286C0", VA = "0x180729CC0")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E1A token=0x6011E1A RVA=0x729CC0"); }
    }

    [Token(Token = "0x17002CF0")]
    public string StringId
    {
        [Token(Token = "0x6011E1B")]
        [Address(RVA = "0x10C3790", Offset = "0x10C2190", VA = "0x1810C3790")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E1B token=0x6011E1B RVA=0x10C3790"); }
    }

    [Token(Token = "0x17002CF1")]
    [JsonIgnore]
    public IReadOnlyList<ItemTemplate> CompatibleItems
    {
        [Token(Token = "0x6011E1C")]
        [Address(RVA = "0x10C3800", Offset = "0x10C2200", VA = "0x1810C3800")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E1C token=0x6011E1C RVA=0x10C3800"); }
    }

    [Token(Token = "0x17002CF2")]
    [JsonIgnore]
    public IReadOnlyList<ItemTemplate> Children
    {
        [Token(Token = "0x6011E1D")]
        [Address(RVA = "0x723290", Offset = "0x721C90", VA = "0x180723290")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E1D token=0x6011E1D RVA=0x723290"); }
    }

    [Token(Token = "0x17002CF3")]
    [JsonIgnore]
    public ItemTemplate Parent
    {
        [Token(Token = "0x6011E1E")]
        [Address(RVA = "0x809540", Offset = "0x807F40", VA = "0x180809540")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E1E token=0x6011E1E RVA=0x809540"); }
        [Token(Token = "0x6011E1F")]
        [Address(RVA = "0x809550", Offset = "0x807F50", VA = "0x180809550")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E1F token=0x6011E1F RVA=0x809550"); }
    }

    [Token(Token = "0x6011E20")]
    [Address(RVA = "0x10B9FC0", Offset = "0x10B89C0", VA = "0x1810B9FC0")]
    [JsonConstructor]
    public ItemTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E20 token=0x6011E20 RVA=0x10B9FC0");
    }

    [Token(Token = "0x6011E21")]
    [Address(RVA = "0x10C3BA0", Offset = "0x10C25A0", VA = "0x1810C3BA0")]
    public ItemTemplate(MongoID id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E21 token=0x6011E21 RVA=0x10C3BA0");
    }

    [Token(Token = "0x6011E22")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    public virtual void OnInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E22 token=0x6011E22 RVA=0x6C2000");
    }

    [Token(Token = "0x6011E23")]
    [Address(RVA = "0x10C3C20", Offset = "0x10C2620", VA = "0x1810C3C20")]
    public void AddChild(ItemTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E23 token=0x6011E23 RVA=0x10C3C20");
    }

    [Token(Token = "0x6011E24")]
    [Address(RVA = "0x10C3E00", Offset = "0x10C2800", VA = "0x1810C3E00")]
    public bool IsChildOf(MongoID parentTemplateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E24 token=0x6011E24 RVA=0x10C3E00");
    }

    [Token(Token = "0x6011E25")]
    [Address(RVA = "0x10C3EE0", Offset = "0x10C28E0", VA = "0x1810C3EE0", Slot = "11")]
    protected virtual List<IItemComponent> CreateReadonlyComponentsCollection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E25 token=0x6011E25 RVA=0x10C3EE0");
    }

    [Token(Token = "0x6011E26")]
    [Address(RVA = "0x10C3F40", Offset = "0x10C2940", VA = "0x1810C3F40")]
    [NotNull]
    public List<IItemComponent> GetReadonlyComponents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E26 token=0x6011E26 RVA=0x10C3F40");
    }
}
