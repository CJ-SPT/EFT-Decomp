// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x2002566")]
public class PermanentProducer : ItemsProducerBase, IConsumer
{
    [Serializable]
    [Token(Token = "0x2002567")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D2AE")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D2AF")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Requirement, bool> _003C_003E9__51_0;

        [Token(Token = "0x400D2B0")]
        [FieldOffset(Offset = "0x10")]
        public static Func<BarterItem, bool> _003C_003E9__56_0;

        [Token(Token = "0x400D2B1")]
        [FieldOffset(Offset = "0x18")]
        public static Func<BarterItem, bool> _003C_003E9__59_0;

        [Token(Token = "0x600EB54")]
        [Address(RVA = "0xD35060", Offset = "0xD33A60", VA = "0x180D35060")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB54 token=0x600EB54 RVA=0xD35060");
        }

        [Token(Token = "0x600EB55")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB55 token=0x600EB55 RVA=0x6C2000");
        }

        [Token(Token = "0x600EB56")]
        [Address(RVA = "0xD35100", Offset = "0xD33B00", VA = "0x180D35100")]
        internal bool _003CInitAreaDataLate_003Eb__51_0(Requirement req)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB56 token=0x600EB56 RVA=0xD35100");
        }

        [Token(Token = "0x600EB57")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CItemResourceEndedHandler_003Eb__56_0(BarterItem installed)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB57 token=0x600EB57 RVA=0x76A2A0");
        }

        [Token(Token = "0x600EB58")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CInstallSupplySlot_003Eb__59_0(BarterItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB58 token=0x600EB58 RVA=0x76A2A0");
        }
    }

    [Token(Token = "0x400D2A5")]
    [FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private Action<Item, int> m_OnConsumableItemChanged;

    [Token(Token = "0x400D2A6")]
    [FieldOffset(Offset = "0xF0")]
    private float _baseConsumption;

    [Token(Token = "0x400D2A7")]
    [FieldOffset(Offset = "0xF8")]
    protected ProductionScheme _actualScheme;

    [Token(Token = "0x400D2A8")]
    [FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private ResourceConsumer ResourceConsumer__BackingField;

    [Token(Token = "0x400D2A9")]
    [FieldOffset(Offset = "0x108")]
    public MongoID? SlotItemTemplate;

    [Token(Token = "0x400D2AA")]
    [FieldOffset(Offset = "0x128")]
    protected int _installedSuppliesCount;

    [Token(Token = "0x400D2AB")]
    [FieldOffset(Offset = "0x12C")]
    private float _resourceRelatedSpeedCoefficient;

    [Token(Token = "0x400D2AC")]
    [FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private AdditionalSlotsBonus Slots__BackingField;

    [Token(Token = "0x400D2AD")]
    [FieldOffset(Offset = "0x138")]
    [CompilerGenerated]
    private bool Changeable__BackingField;

    [Token(Token = "0x170021EA")]
    public ResourceConsumer ResourceConsumer
    {
        [Token(Token = "0x600EB28")]
        [Address(RVA = "0x723010", Offset = "0x721A10", VA = "0x180723010")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EB28 nativeRVA=0x723010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ResourceConsumer__BackingField;
        }
        [Token(Token = "0x600EB29")]
        [Address(RVA = "0x723020", Offset = "0x721A20", VA = "0x180723020")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB29 token=0x600EB29 RVA=0x723020"); }
    }

    [Token(Token = "0x170021EB")]
    protected Item[] AvailableItems
    {
        [Token(Token = "0x600EB2A")]
        [Address(RVA = "0xD326D0", Offset = "0xD310D0", VA = "0x180D326D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB2A token=0x600EB2A RVA=0xD326D0"); }
    }

    [Token(Token = "0x170021EC")]
    public override IProductionStorage CompleteItemsStorage
    {
        [Token(Token = "0x600EB2B")]
        [Address(RVA = "0xD328C0", Offset = "0xD312C0", VA = "0x180D328C0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB2B token=0x600EB2B RVA=0xD328C0"); }
    }

    [Token(Token = "0x170021ED")]
    public virtual int InstalledSuppliesCount
    {
        [Token(Token = "0x600EB2C")]
        [Address(RVA = "0x729CF0", Offset = "0x7286F0", VA = "0x180729CF0", Slot = "42")]
        get
        {
            // Reimplemented token=0x0600EB2C nativeRVA=0x729CF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._installedSuppliesCount;
        }
        [Token(Token = "0x600EB2D")]
        [Address(RVA = "0xD32A30", Offset = "0xD31430", VA = "0x180D32A30", Slot = "43")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB2D token=0x600EB2D RVA=0xD32A30"); }
    }

    [Token(Token = "0x170021EE")]
    protected float ResourceRelatedSpeedCoefficient
    {
        [Token(Token = "0x600EB2E")]
        [Address(RVA = "0xD32A60", Offset = "0xD31460", VA = "0x180D32A60")]
        get
        {
            // Reimplemented token=0x0600EB2E nativeRVA=0xD32A60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._resourceRelatedSpeedCoefficient;
        }
        [Token(Token = "0x600EB2F")]
        [Address(RVA = "0xD32A70", Offset = "0xD31470", VA = "0x180D32A70")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB2F token=0x600EB2F RVA=0xD32A70"); }
    }

    [Token(Token = "0x170021EF")]
    public int MaxSuppliesCount
    {
        [Token(Token = "0x600EB30")]
        [Address(RVA = "0xD32B00", Offset = "0xD31500", VA = "0x180D32B00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB30 token=0x600EB30 RVA=0xD32B00"); }
    }

    [Token(Token = "0x170021F0")]
    public int AvailableItemsCount
    {
        [Token(Token = "0x600EB31")]
        [Address(RVA = "0xD32B30", Offset = "0xD31530", VA = "0x180D32B30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB31 token=0x600EB31 RVA=0xD32B30"); }
    }

    [Token(Token = "0x170021F1")]
    public override bool IsWorking
    {
        [Token(Token = "0x600EB32")]
        [Address(RVA = "0xD32B50", Offset = "0xD31550", VA = "0x180D32B50", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB32 token=0x600EB32 RVA=0xD32B50"); }
    }

    [Token(Token = "0x170021F2")]
    public override float ProductionSpeedCoefficient
    {
        [Token(Token = "0x600EB34")]
        [Address(RVA = "0xD32E60", Offset = "0xD31860", VA = "0x180D32E60", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB34 token=0x600EB34 RVA=0xD32E60"); }
        [Token(Token = "0x600EB35")]
        [Address(RVA = "0xD32E80", Offset = "0xD31880", VA = "0x180D32E80", Slot = "10")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB35 token=0x600EB35 RVA=0xD32E80"); }
    }

    [Token(Token = "0x170021F3")]
    public override bool CanStart
    {
        [Token(Token = "0x600EB37")]
        [Address(RVA = "0xD330A0", Offset = "0xD31AA0", VA = "0x180D330A0", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB37 token=0x600EB37 RVA=0xD330A0"); }
        [Token(Token = "0x600EB38")]
        [Address(RVA = "0xD330C0", Offset = "0xD31AC0", VA = "0x180D330C0", Slot = "14")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB38 token=0x600EB38 RVA=0xD330C0"); }
    }

    [Token(Token = "0x170021F4")]
    public AdditionalSlotsBonus Slots
    {
        [Token(Token = "0x600EB39")]
        [Address(RVA = "0x723290", Offset = "0x721C90", VA = "0x180723290", Slot = "37")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EB39 nativeRVA=0x723290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Slots__BackingField;
        }
        [Token(Token = "0x600EB3A")]
        [Address(RVA = "0x7232A0", Offset = "0x721CA0", VA = "0x1807232A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB3A token=0x600EB3A RVA=0x7232A0"); }
    }

    [Token(Token = "0x170021F5")]
    public bool Changeable
    {
        [Token(Token = "0x600EB3B")]
        [Address(RVA = "0xD330F0", Offset = "0xD31AF0", VA = "0x180D330F0", Slot = "38")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EB3B nativeRVA=0xD330F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Changeable__BackingField;
        }
        [Token(Token = "0x600EB3C")]
        [Address(RVA = "0xD33100", Offset = "0xD31B00", VA = "0x180D33100")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600EB3C nativeRVA=0xD33100.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Changeable__BackingField = value;
        }
    }

    [Token(Token = "0x170021F6")]
    public BarterItem[] UsingItems
    {
        [Token(Token = "0x600EB3D")]
        [Address(RVA = "0xD33110", Offset = "0xD31B10", VA = "0x180D33110", Slot = "36")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB3D token=0x600EB3D RVA=0xD33110"); }
    }

    [Token(Token = "0x170021F7")]
    public float Consumption
    {
        [Token(Token = "0x600EB3E")]
        [Address(RVA = "0xD33130", Offset = "0xD31B30", VA = "0x180D33130", Slot = "39")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB3E token=0x600EB3E RVA=0xD33130"); }
    }

    [Token(Token = "0x170021F8")]
    public float ConsumptionReduction
    {
        [Token(Token = "0x600EB3F")]
        [Address(RVA = "0xD33160", Offset = "0xD31B60", VA = "0x180D33160", Slot = "40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB3F token=0x600EB3F RVA=0xD33160"); }
    }

    [Token(Token = "0x140002C1")]
    public event Action<Item, int> OnConsumableItemChanged
    {
        [Token(Token = "0x600EB26")]
        [Address(RVA = "0xD32490", Offset = "0xD30E90", VA = "0x180D32490", Slot = "34")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB26 token=0x600EB26 RVA=0xD32490"); }
        [Token(Token = "0x600EB27")]
        [Address(RVA = "0xD325B0", Offset = "0xD30FB0", VA = "0x180D325B0", Slot = "35")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB27 token=0x600EB27 RVA=0xD325B0"); }
    }

    [Token(Token = "0x600EB33")]
    [Address(RVA = "0xD32C60", Offset = "0xD31660", VA = "0x180D32C60", Slot = "31")]
    protected override void SetDetailsData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB33 token=0x600EB33 RVA=0xD32C60");
    }

    [Token(Token = "0x600EB36")]
    [Address(RVA = "0xD33030", Offset = "0xD31A30", VA = "0x180D33030", Slot = "12")]
    public override bool CanStartByProductionCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB36 token=0x600EB36 RVA=0xD33030");
    }

    [Token(Token = "0x600EB40")]
    [Address(RVA = "0xD28580", Offset = "0xD26F80", VA = "0x180D28580", Slot = "18")]
    protected override bool ShouldCreateProductionItemOnInit(ProductionData productionData, BaseHideoutScheme activeScheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB40 token=0x600EB40 RVA=0xD28580");
    }

    [Token(Token = "0x600EB41")]
    [Address(RVA = "0xD33180", Offset = "0xD31B80", VA = "0x180D33180", Slot = "24")]
    public override void InitAreaDataLate(AreaData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB41 token=0x600EB41 RVA=0xD33180");
    }

    [Token(Token = "0x600EB42")]
    [Address(RVA = "0xD33940", Offset = "0xD32340", VA = "0x180D33940", Slot = "27")]
    public override void UpdateProductionTimeReduction(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB42 token=0x600EB42 RVA=0xD33940");
    }

    [Token(Token = "0x600EB43")]
    [Address(RVA = "0xD33970", Offset = "0xD32370", VA = "0x180D33970", Slot = "25")]
    protected override void ApplySkillsAndBuffsOnInit(SkillManager skillManager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB43 token=0x600EB43 RVA=0xD33970");
    }

    [Token(Token = "0x600EB44")]
    [Address(RVA = "0xD33A60", Offset = "0xD32460", VA = "0x180D33A60")]
    private void OnStatusChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB44 token=0x600EB44 RVA=0xD33A60");
    }

    [Token(Token = "0x600EB45")]
    [Address(RVA = "0xD33AE0", Offset = "0xD324E0", VA = "0x180D33AE0")]
    private void UpdateConsumption()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB45 token=0x600EB45 RVA=0xD33AE0");
    }

    [Token(Token = "0x600EB46")]
    [Address(RVA = "0xD33B50", Offset = "0xD32550", VA = "0x180D33B50")]
    private void ItemResourceEndedHandler(Item item, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB46 token=0x600EB46 RVA=0xD33B50");
    }

    [Token(Token = "0x600EB47")]
    [Address(RVA = "0xD33EF0", Offset = "0xD328F0", VA = "0x180D33EF0", Slot = "16")]
    protected override void InitInfo(AreaInfo areaInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB47 token=0x600EB47 RVA=0xD33EF0");
    }

    [Token(Token = "0x600EB48")]
    [Address(RVA = "0xD34140", Offset = "0xD32B40", VA = "0x180D34140", Slot = "41")]
    public void InstallConsumableItems(BarterItem[] installedSupplies)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB48 token=0x600EB48 RVA=0xD34140");
    }

    [Token(Token = "0x600EB49")]
    [Address(RVA = "0xD34190", Offset = "0xD32B90", VA = "0x180D34190")]
    public bool InstallSupplySlot(Item item, int slotIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB49 token=0x600EB49 RVA=0xD34190");
    }

    [Token(Token = "0x600EB4A")]
    [Address(RVA = "0xD34690", Offset = "0xD33090", VA = "0x180D34690", Slot = "19")]
    public override void StartProducing(BaseHideoutScheme scheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB4A token=0x600EB4A RVA=0xD34690");
    }

    [Token(Token = "0x600EB4B")]
    [Address(RVA = "0xD34970", Offset = "0xD33370", VA = "0x180D34970", Slot = "26")]
    protected override bool PreUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB4B token=0x600EB4B RVA=0xD34970");
    }

    [Token(Token = "0x600EB4C")]
    [Address(RVA = "0xD349E0", Offset = "0xD333E0", VA = "0x180D349E0")]
    protected void TryToStartProduction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB4C token=0x600EB4C RVA=0xD349E0");
    }

    [Token(Token = "0x600EB4D")]
    [Address(RVA = "0xD34A00", Offset = "0xD33400", VA = "0x180D34A00")]
    private bool CheckCanStartProduction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB4D token=0x600EB4D RVA=0xD34A00");
    }

    [Token(Token = "0x600EB4E")]
    [Address(RVA = "0xD34B40", Offset = "0xD33540", VA = "0x180D34B40", Slot = "30")]
    protected override void BeforeProductionComplete(string doneItemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB4E token=0x600EB4E RVA=0xD34B40");
    }

    [Token(Token = "0x600EB4F")]
    [Address(RVA = "0xD34CB0", Offset = "0xD336B0", VA = "0x180D34CB0", Slot = "28")]
    protected override void OnError()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB4F token=0x600EB4F RVA=0xD34CB0");
    }

    [Token(Token = "0x600EB50")]
    [Address(RVA = "0xD34CF0", Offset = "0xD336F0", VA = "0x180D34CF0", Slot = "21")]
    public override void GetItems(string schemeId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB50 token=0x600EB50 RVA=0xD34CF0");
    }

    [Token(Token = "0x600EB51")]
    [Address(RVA = "0xD34E30", Offset = "0xD33830", VA = "0x180D34E30", Slot = "32")]
    protected override void AddProducingItem(ProducingItemController item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB51 token=0x600EB51 RVA=0xD34E30");
    }

    [Token(Token = "0x600EB52")]
    [Address(RVA = "0xD34F80", Offset = "0xD33980", VA = "0x180D34F80", Slot = "33")]
    public override void SetAdditionalProductionLimit(int extraSlotsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB52 token=0x600EB52 RVA=0xD34F80");
    }

    [Token(Token = "0x600EB53")]
    [Address(RVA = "0xD28930", Offset = "0xD27330", VA = "0x180D28930")]
    public PermanentProducer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB53 token=0x600EB53 RVA=0xD28930");
    }
}
