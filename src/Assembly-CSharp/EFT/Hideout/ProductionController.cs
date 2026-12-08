// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x2002571")]
public sealed class ProductionController : IUpdate
{
    [Token(Token = "0x2002572")]
    private sealed class ProductionCompletedEventData
    {
        [Token(Token = "0x400D2F9")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private readonly ItemsProducerBase Producer__BackingField;

        [Token(Token = "0x400D2FA")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private readonly List<Item> Items__BackingField;

        [Token(Token = "0x400D2FB")]
        [FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private readonly ProducingItemController ProducingItemController__BackingField;

        [Token(Token = "0x17002206")]
        public ItemsProducerBase Producer
        {
            [Token(Token = "0x600EBB3")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600EBB3 nativeRVA=0x747140.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Producer__BackingField;
            }
        }

        [Token(Token = "0x17002207")]
        public List<Item> Items
        {
            [Token(Token = "0x600EBB4")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600EBB4 nativeRVA=0x765DD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Items__BackingField;
            }
        }

        [Token(Token = "0x17002208")]
        public ProducingItemController ProducingItemController
        {
            [Token(Token = "0x600EBB5")]
            [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600EBB5 nativeRVA=0x710A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ProducingItemController__BackingField;
            }
        }

        [Token(Token = "0x600EBB6")]
        [Address(RVA = "0xD3DF40", Offset = "0xD3C940", VA = "0x180D3DF40")]
        public ProductionCompletedEventData(
            ItemsProducerBase producer,
            IEnumerable<Item> items,
            ProducingItemController producingItemController
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBB6 token=0x600EBB6 RVA=0xD3DF40");
        }
    }

    [Serializable]
    [Token(Token = "0x2002573")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D2FC")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D2FD")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ItemsProducerBase, int> _003C_003E9__15_0;

        [Token(Token = "0x400D2FE")]
        [FieldOffset(Offset = "0x10")]
        public static Func<ItemsProducerBase, int> _003C_003E9__17_0;

        [Token(Token = "0x400D2FF")]
        [FieldOffset(Offset = "0x18")]
        public static Func<ItemsProducerBase, bool> _003C_003E9__18_0;

        [Token(Token = "0x400D300")]
        [FieldOffset(Offset = "0x20")]
        public static Func<List<ItemsProducerBase>, IEnumerable<ItemsProducerBase>> _003C_003E9__23_4;

        [Token(Token = "0x400D301")]
        [FieldOffset(Offset = "0x28")]
        public static Func<ItemsProducerBase, bool> _003C_003E9__30_0;

        [Token(Token = "0x400D302")]
        [FieldOffset(Offset = "0x30")]
        public static Func<ItemsProducerBase, bool> _003C_003E9__31_0;

        [Token(Token = "0x400D303")]
        [FieldOffset(Offset = "0x38")]
        public static Func<ItemsProducerBase, bool> _003C_003E9__32_0;

        [Token(Token = "0x400D304")]
        [FieldOffset(Offset = "0x40")]
        public static Func<ItemsProducerBase, bool> _003C_003E9__33_0;

        [Token(Token = "0x400D305")]
        [FieldOffset(Offset = "0x48")]
        public static Func<ItemsProducerBase, ProducingItemController> _003C_003E9__33_1;

        [Token(Token = "0x600EBB7")]
        [Address(RVA = "0xD3E0D0", Offset = "0xD3CAD0", VA = "0x180D3E0D0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBB7 token=0x600EBB7 RVA=0xD3E0D0");
        }

        [Token(Token = "0x600EBB8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBB8 token=0x600EBB8 RVA=0x6C2000");
        }

        [Token(Token = "0x600EBB9")]
        [Address(RVA = "0xC61960", Offset = "0xC60360", VA = "0x180C61960")]
        internal int _003Cget_TotalProducedItemsCount_003Eb__15_0(ItemsProducerBase producer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBB9 token=0x600EBB9 RVA=0xC61960");
        }

        [Token(Token = "0x600EBBA")]
        [Address(RVA = "0xD3E170", Offset = "0xD3CB70", VA = "0x180D3E170")]
        internal int _003Cget_TotalFailedItemsCount_003Eb__17_0(ItemsProducerBase producer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBBA token=0x600EBBA RVA=0xD3E170");
        }

        [Token(Token = "0x600EBBB")]
        [Address(RVA = "0xD3E2F0", Offset = "0xD3CCF0", VA = "0x180D3E2F0")]
        internal bool _003CGetProducersWithProducedItem_003Eb__18_0(ItemsProducerBase producer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBBB token=0x600EBBB RVA=0xD3E2F0");
        }

        [Token(Token = "0x600EBBC")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal IEnumerable<ItemsProducerBase> _003CSetProducer_003Eb__23_4(List<ItemsProducerBase> areaProducers)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBBC token=0x600EBBC RVA=0x7BF0C0");
        }

        [Token(Token = "0x600EBBD")]
        [Address(RVA = "0xD240F0", Offset = "0xD22AF0", VA = "0x180D240F0")]
        internal bool _003CHasWorkingProducerOnArea_003Eb__30_0(ItemsProducerBase p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBBD token=0x600EBBD RVA=0xD240F0");
        }

        [Token(Token = "0x600EBBE")]
        [Address(RVA = "0xD3E330", Offset = "0xD3CD30", VA = "0x180D3E330")]
        internal bool _003CHasFulfilledProducerOnArea_003Eb__31_0(ItemsProducerBase p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBBE token=0x600EBBE RVA=0xD3E330");
        }

        [Token(Token = "0x600EBBF")]
        [Address(RVA = "0xD3E350", Offset = "0xD3CD50", VA = "0x180D3E350")]
        internal bool _003CHasCompletedItemOnArea_003Eb__32_0(ItemsProducerBase p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBBF token=0x600EBBF RVA=0xD3E350");
        }

        [Token(Token = "0x600EBC0")]
        [Address(RVA = "0xD3E380", Offset = "0xD3CD80", VA = "0x180D3E380")]
        internal bool _003CGetClosestToEndProducingItemOnArea_003Eb__33_0(ItemsProducerBase producer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBC0 token=0x600EBC0 RVA=0xD3E380");
        }

        [Token(Token = "0x600EBC1")]
        [Address(RVA = "0xD3E3B0", Offset = "0xD3CDB0", VA = "0x180D3E3B0")]
        internal ProducingItemController _003CGetClosestToEndProducingItemOnArea_003Eb__33_1(ItemsProducerBase producer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBC1 token=0x600EBC1 RVA=0xD3E3B0");
        }
    }

    [Token(Token = "0x2002574")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass23_0
    {
        [Token(Token = "0x400D306")]
        [FieldOffset(Offset = "0x10")]
        public AreaData data;

        [Token(Token = "0x400D307")]
        [FieldOffset(Offset = "0x18")]
        public ProductionController _003C_003E4__this;

        [Token(Token = "0x600EBC2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass23_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBC2 token=0x600EBC2 RVA=0x6C2000");
        }

        [Token(Token = "0x600EBC3")]
        [Address(RVA = "0xD3E3D0", Offset = "0xD3CDD0", VA = "0x180D3E3D0")]
        internal void _003CSetProducer_003Eg__ProducingCompleteHandler_007C0(
            ItemsProducerBase producer,
            Item[] items,
            ProducingItemController producingItem
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBC3 token=0x600EBC3 RVA=0xD3E3D0");
        }

        [Token(Token = "0x600EBC4")]
        [Address(RVA = "0xD3E6C0", Offset = "0xD3D0C0", VA = "0x180D3E6C0")]
        internal void _003CSetProducer_003Eg__OnProducingStarted_007C1(ItemsProducerBase producer, ProducingItemController item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBC4 token=0x600EBC4 RVA=0xD3E6C0");
        }

        [Token(Token = "0x600EBC5")]
        [Address(RVA = "0xD3E7B0", Offset = "0xD3D1B0", VA = "0x180D3E7B0")]
        internal void _003CSetProducer_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBC5 token=0x600EBC5 RVA=0xD3E7B0");
        }

        [Token(Token = "0x600EBC6")]
        [Address(RVA = "0xD3E7E0", Offset = "0xD3D1E0", VA = "0x180D3E7E0")]
        internal void _003CSetProducer_003Eb__3(bool silent)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBC6 token=0x600EBC6 RVA=0xD3E7E0");
        }
    }

    [Token(Token = "0x2002575")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass23_1
    {
        [Token(Token = "0x400D308")]
        [FieldOffset(Offset = "0x10")]
        public ItemsProducerBase producer;

        [Token(Token = "0x400D309")]
        [FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass23_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x600EBC7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass23_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBC7 token=0x600EBC7 RVA=0x6C2000");
        }

        [Token(Token = "0x600EBC8")]
        [Address(RVA = "0xD3E810", Offset = "0xD3D210", VA = "0x180D3E810")]
        internal void _003CSetProducer_003Eb__5()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBC8 token=0x600EBC8 RVA=0xD3E810");
        }

        [Token(Token = "0x600EBC9")]
        [Address(RVA = "0xD3E8B0", Offset = "0xD3D2B0", VA = "0x180D3E8B0")]
        internal void _003CSetProducer_003Eb__6()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBC9 token=0x600EBC9 RVA=0xD3E8B0");
        }

        [Token(Token = "0x600EBCA")]
        [Address(RVA = "0xD3E950", Offset = "0xD3D350", VA = "0x180D3E950")]
        internal void _003CSetProducer_003Eb__7()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBCA token=0x600EBCA RVA=0xD3E950");
        }

        [Token(Token = "0x600EBCB")]
        [Address(RVA = "0xD3EA20", Offset = "0xD3D420", VA = "0x180D3EA20")]
        internal void _003CSetProducer_003Eb__8()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBCB token=0x600EBCB RVA=0xD3EA20");
        }
    }

    [Token(Token = "0x400D2F2")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<ItemsProducerBase> m_OnProductionComplete;

    [Token(Token = "0x400D2F3")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<ProductionController> m_OnProducedItemCountChanged;

    [Token(Token = "0x400D2F4")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<ProductionController> m_OnProductionStatusChanged;

    [Token(Token = "0x400D2F5")]
    [FieldOffset(Offset = "0x28")]
    private readonly float _defaultNoEnergyCoefficient;

    [Token(Token = "0x400D2F6")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<AreaData, List<ItemsProducerBase>> _areaProducers;

    [Token(Token = "0x400D2F7")]
    [FieldOffset(Offset = "0x38")]
    private readonly List<Action> _disposeActions;

    [Token(Token = "0x400D2F8")]
    [FieldOffset(Offset = "0x40")]
    private readonly Dictionary<AreaBehaviour, ProductionCompletedEventData> _productionCompletedEventData;

    [Token(Token = "0x17002204")]
    public int TotalProducedItemsCount
    {
        [Token(Token = "0x600EBA1")]
        [Address(RVA = "0xD39DD0", Offset = "0xD387D0", VA = "0x180D39DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBA1 token=0x600EBA1 RVA=0xD39DD0"); }
    }

    [Token(Token = "0x17002205")]
    public int TotalFailedItemsCount
    {
        [Token(Token = "0x600EBA2")]
        [Address(RVA = "0xD3A180", Offset = "0xD38B80", VA = "0x180D3A180")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBA2 token=0x600EBA2 RVA=0xD3A180"); }
    }

    [Token(Token = "0x140002C3")]
    public event Action<ItemsProducerBase> OnProductionComplete
    {
        [Token(Token = "0x600EB9B")]
        [Address(RVA = "0xD39770", Offset = "0xD38170", VA = "0x180D39770")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB9B token=0x600EB9B RVA=0xD39770"); }
        [Token(Token = "0x600EB9C")]
        [Address(RVA = "0xD39880", Offset = "0xD38280", VA = "0x180D39880")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB9C token=0x600EB9C RVA=0xD39880"); }
    }

    [Token(Token = "0x140002C4")]
    public event Action<ProductionController> OnProducedItemCountChanged
    {
        [Token(Token = "0x600EB9D")]
        [Address(RVA = "0xD39990", Offset = "0xD38390", VA = "0x180D39990")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB9D token=0x600EB9D RVA=0xD39990"); }
        [Token(Token = "0x600EB9E")]
        [Address(RVA = "0xD39AA0", Offset = "0xD384A0", VA = "0x180D39AA0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB9E token=0x600EB9E RVA=0xD39AA0"); }
    }

    [Token(Token = "0x140002C5")]
    public event Action<ProductionController> OnProductionStatusChanged
    {
        [Token(Token = "0x600EB9F")]
        [Address(RVA = "0xD39BB0", Offset = "0xD385B0", VA = "0x180D39BB0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB9F token=0x600EB9F RVA=0xD39BB0"); }
        [Token(Token = "0x600EBA0")]
        [Address(RVA = "0xD39CC0", Offset = "0xD386C0", VA = "0x180D39CC0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBA0 token=0x600EBA0 RVA=0xD39CC0"); }
    }

    [Token(Token = "0x600EBA3")]
    [Address(RVA = "0xD3A530", Offset = "0xD38F30", VA = "0x180D3A530")]
    public IEnumerable<ItemsProducerBase> GetProducersWithProducedItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBA3 token=0x600EBA3 RVA=0xD3A530");
    }

    [Token(Token = "0x600EBA4")]
    [Address(RVA = "0xD3A960", Offset = "0xD39360", VA = "0x180D3A960")]
    public ProductionController(float defaultNoEnergyCoefficient)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBA4 token=0x600EBA4 RVA=0xD3A960");
    }

    [Token(Token = "0x600EBA5")]
    [Address(RVA = "0xD3AB70", Offset = "0xD39570", VA = "0x180D3AB70", Slot = "4")]
    public void Update(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBA5 token=0x600EBA5 RVA=0xD3AB70");
    }

    [Token(Token = "0x600EBA6")]
    [Address(RVA = "0xD3AFB0", Offset = "0xD399B0", VA = "0x180D3AFB0")]
    private void RaiseProductionCompleteNotifications()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBA6 token=0x600EBA6 RVA=0xD3AFB0");
    }

    [Token(Token = "0x600EBA7")]
    [Address(RVA = "0xD3B520", Offset = "0xD39F20", VA = "0x180D3B520")]
    public void EnergySupplyChanged(bool isEnergyOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBA7 token=0x600EBA7 RVA=0xD3B520");
    }

    [Token(Token = "0x600EBA8")]
    [Address(RVA = "0xD3BA80", Offset = "0xD3A480", VA = "0x180D3BA80")]
    public void SetProducer(AreaData data, List<ItemsProducerBase> producers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBA8 token=0x600EBA8 RVA=0xD3BA80");
    }

    [Token(Token = "0x600EBA9")]
    [Address(RVA = "0xD3CA10", Offset = "0xD3B410", VA = "0x180D3CA10")]
    private void ProduceStatusChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBA9 token=0x600EBA9 RVA=0xD3CA10");
    }

    [Token(Token = "0x600EBAA")]
    [Address(RVA = "0xD3CA30", Offset = "0xD3B430", VA = "0x180D3CA30")]
    public List<ItemsProducerBase> GetAreaProducers(AreaData behaviour)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBAA token=0x600EBAA RVA=0xD3CA30");
    }

    [Token(Token = "0x600EBAB")]
    [Address(RVA = "0xD3CAA0", Offset = "0xD3B4A0", VA = "0x180D3CAA0")]
    public void UpdateProductions(Dictionary<string, ProductionData> productionDataChanges)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBAB token=0x600EBAB RVA=0xD3CAA0");
    }

    [Token(Token = "0x600EBAC")]
    [Address(RVA = "0xD3D0C0", Offset = "0xD3BAC0", VA = "0x180D3D0C0")]
    private void CompleteItemsCountChangedHandler(IProductionStorage sender)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBAC token=0x600EBAC RVA=0xD3D0C0");
    }

    [Token(Token = "0x600EBAD")]
    [Address(RVA = "0xD3D0E0", Offset = "0xD3BAE0", VA = "0x180D3D0E0")]
    public void UpdateProducingSchemesEarly(AreaData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBAD token=0x600EBAD RVA=0xD3D0E0");
    }

    [Token(Token = "0x600EBAE")]
    [Address(RVA = "0xD3D2B0", Offset = "0xD3BCB0", VA = "0x180D3D2B0")]
    private void UpdateProducingSchemesLate(AreaData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBAE token=0x600EBAE RVA=0xD3D2B0");
    }

    [Token(Token = "0x600EBAF")]
    [Address(RVA = "0xD3D480", Offset = "0xD3BE80", VA = "0x180D3D480")]
    public bool HasWorkingProducerOnArea(AreaData areaData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBAF token=0x600EBAF RVA=0xD3D480");
    }

    [Token(Token = "0x600EBB0")]
    [Address(RVA = "0xD3D680", Offset = "0xD3C080", VA = "0x180D3D680")]
    public bool HasFulfilledProducerOnArea(AreaData areaData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBB0 token=0x600EBB0 RVA=0xD3D680");
    }

    [Token(Token = "0x600EBB1")]
    [Address(RVA = "0xD3D880", Offset = "0xD3C280", VA = "0x180D3D880")]
    public bool HasCompletedItemOnArea(AreaData areaData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBB1 token=0x600EBB1 RVA=0xD3D880");
    }

    [Token(Token = "0x600EBB2")]
    [Address(RVA = "0xD3DA80", Offset = "0xD3C480", VA = "0x180D3DA80")]
    public ProducingItemController GetClosestToEndProducingItemOnArea(AreaData areaData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EBB2 token=0x600EBB2 RVA=0xD3DA80");
    }
}
