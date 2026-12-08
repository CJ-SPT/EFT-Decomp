// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Communications;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x2002564")]
public abstract class ItemsProducerBase : IUpdate
{
    [Serializable]
    [Token(Token = "0x2002565")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D296")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D297")]
        [FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<string, ProducingItemController>, bool> _003C_003E9__50_0;

        [Token(Token = "0x400D298")]
        [FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<string, ProducingItemController>, bool> _003C_003E9__93_0;

        [Token(Token = "0x400D299")]
        [FieldOffset(Offset = "0x18")]
        public static Func<BaseHideoutScheme, bool> _003C_003E9__105_0;

        [Token(Token = "0x400D29A")]
        [FieldOffset(Offset = "0x20")]
        public static Func<BaseHideoutScheme, bool> _003C_003E9__105_1;

        [Token(Token = "0x400D29B")]
        [FieldOffset(Offset = "0x28")]
        public static Func<BaseHideoutScheme, bool> _003C_003E9__117_0;

        [Token(Token = "0x400D29C")]
        [FieldOffset(Offset = "0x30")]
        public static Func<BaseHideoutScheme, string> _003C_003E9__117_1;

        [Token(Token = "0x400D29D")]
        [FieldOffset(Offset = "0x38")]
        public static Func<BaseHideoutScheme, BaseHideoutScheme> _003C_003E9__117_2;

        [Token(Token = "0x400D29E")]
        [FieldOffset(Offset = "0x40")]
        public static Func<BaseHideoutScheme, bool> _003C_003E9__117_3;

        [Token(Token = "0x400D29F")]
        [FieldOffset(Offset = "0x48")]
        public static Func<BaseHideoutScheme, string> _003C_003E9__117_4;

        [Token(Token = "0x400D2A0")]
        [FieldOffset(Offset = "0x50")]
        public static Func<BaseHideoutScheme, BaseHideoutScheme> _003C_003E9__117_5;

        [Token(Token = "0x400D2A1")]
        [FieldOffset(Offset = "0x58")]
        public static Func<BaseHideoutScheme, string> _003C_003E9__117_6;

        [Token(Token = "0x400D2A2")]
        [FieldOffset(Offset = "0x60")]
        public static Func<BaseHideoutScheme, BaseHideoutScheme> _003C_003E9__117_7;

        [Token(Token = "0x400D2A3")]
        [FieldOffset(Offset = "0x68")]
        public static Func<KeyValuePair<string, BaseHideoutScheme>, string> _003C_003E9__117_8;

        [Token(Token = "0x400D2A4")]
        [FieldOffset(Offset = "0x70")]
        public static Func<KeyValuePair<string, BaseHideoutScheme>, BaseHideoutScheme> _003C_003E9__117_9;

        [Token(Token = "0x600EB16")]
        [Address(RVA = "0xD32280", Offset = "0xD30C80", VA = "0x180D32280")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB16 token=0x600EB16 RVA=0xD32280");
        }

        [Token(Token = "0x600EB17")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB17 token=0x600EB17 RVA=0x6C2000");
        }

        [Token(Token = "0x600EB18")]
        [Address(RVA = "0xD32320", Offset = "0xD30D20", VA = "0x180D32320")]
        internal bool _003CGetErrorsCount_003Eb__50_0(KeyValuePair<string, ProducingItemController> item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB18 token=0x600EB18 RVA=0xD32320");
        }

        [Token(Token = "0x600EB19")]
        [Address(RVA = "0xD32370", Offset = "0xD30D70", VA = "0x180D32370")]
        internal bool _003CCanStartByProductionCount_003Eb__93_0(KeyValuePair<string, ProducingItemController> i)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB19 token=0x600EB19 RVA=0xD32370");
        }

        [Token(Token = "0x600EB1A")]
        [Address(RVA = "0xD323D0", Offset = "0xD30DD0", VA = "0x180D323D0")]
        internal bool _003CGetProducer_003Eb__105_0(BaseHideoutScheme scheme)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB1A token=0x600EB1A RVA=0xD323D0");
        }

        [Token(Token = "0x600EB1B")]
        [Address(RVA = "0xD323F0", Offset = "0xD30DF0", VA = "0x180D323F0")]
        internal bool _003CGetProducer_003Eb__105_1(BaseHideoutScheme scheme)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB1B token=0x600EB1B RVA=0xD323F0");
        }

        [Token(Token = "0x600EB1C")]
        [Address(RVA = "0xD323D0", Offset = "0xD30DD0", VA = "0x180D323D0")]
        internal bool _003CInitAreaDataEarly_003Eb__117_0(BaseHideoutScheme s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB1C token=0x600EB1C RVA=0xD323D0");
        }

        [Token(Token = "0x600EB1D")]
        [Address(RVA = "0xD16030", Offset = "0xD14A30", VA = "0x180D16030")]
        internal string _003CInitAreaDataEarly_003Eb__117_1(BaseHideoutScheme scheme)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB1D token=0x600EB1D RVA=0xD16030");
        }

        [Token(Token = "0x600EB1E")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal BaseHideoutScheme _003CInitAreaDataEarly_003Eb__117_2(BaseHideoutScheme scheme)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB1E token=0x600EB1E RVA=0x7BF0C0");
        }

        [Token(Token = "0x600EB1F")]
        [Address(RVA = "0xD323F0", Offset = "0xD30DF0", VA = "0x180D323F0")]
        internal bool _003CInitAreaDataEarly_003Eb__117_3(BaseHideoutScheme s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB1F token=0x600EB1F RVA=0xD323F0");
        }

        [Token(Token = "0x600EB20")]
        [Address(RVA = "0xD16030", Offset = "0xD14A30", VA = "0x180D16030")]
        internal string _003CInitAreaDataEarly_003Eb__117_4(BaseHideoutScheme scheme)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB20 token=0x600EB20 RVA=0xD16030");
        }

        [Token(Token = "0x600EB21")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal BaseHideoutScheme _003CInitAreaDataEarly_003Eb__117_5(BaseHideoutScheme scheme)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB21 token=0x600EB21 RVA=0x7BF0C0");
        }

        [Token(Token = "0x600EB22")]
        [Address(RVA = "0xD16030", Offset = "0xD14A30", VA = "0x180D16030")]
        internal string _003CInitAreaDataEarly_003Eb__117_6(BaseHideoutScheme scheme)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB22 token=0x600EB22 RVA=0xD16030");
        }

        [Token(Token = "0x600EB23")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal BaseHideoutScheme _003CInitAreaDataEarly_003Eb__117_7(BaseHideoutScheme scheme)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB23 token=0x600EB23 RVA=0x7BF0C0");
        }

        [Token(Token = "0x600EB24")]
        [Address(RVA = "0xD32410", Offset = "0xD30E10", VA = "0x180D32410")]
        internal string _003CInitAreaDataEarly_003Eb__117_8(KeyValuePair<string, BaseHideoutScheme> keyValuePair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB24 token=0x600EB24 RVA=0xD32410");
        }

        [Token(Token = "0x600EB25")]
        [Address(RVA = "0xD32450", Offset = "0xD30E50", VA = "0x180D32450")]
        internal BaseHideoutScheme _003CInitAreaDataEarly_003Eb__117_9(KeyValuePair<string, BaseHideoutScheme> keyValuePair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB25 token=0x600EB25 RVA=0xD32450");
        }
    }

    [Token(Token = "0x400D278")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private EAreaType AreaType__BackingField;

    [Token(Token = "0x400D279")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string LastRecipe__BackingField;

    [Token(Token = "0x400D27A")]
    [FieldOffset(Offset = "0x20")]
    protected AreaDetailsData ItemsReadyDetails;

    [Token(Token = "0x400D27B")]
    [FieldOffset(Offset = "0x28")]
    protected AreaDetailsData ProgressDetails;

    [Token(Token = "0x400D27C")]
    [FieldOffset(Offset = "0x30")]
    protected AreaDetailsGroup DetailsGroup;

    [Token(Token = "0x400D27D")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action m_OnProductionSpeedChanged;

    [Token(Token = "0x400D27E")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action m_OnWorkingStatusChanged;

    [Token(Token = "0x400D27F")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action m_OnProduceStatusChanged;

    [Token(Token = "0x400D280")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action<ItemsProducerBase, ProducingItemController> m_OnProductionStarted;

    [Token(Token = "0x400D281")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action<ItemsProducerBase, Item[], ProducingItemController> m_OnProductionComplete;

    [Token(Token = "0x400D282")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Action<IEnumerable<Item>> m_OnGetProducedItems;

    [Token(Token = "0x400D283")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Action m_OnDataChanged;

    [Token(Token = "0x400D284")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action<Item> m_OnItemChanged;

    [Token(Token = "0x400D285")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Dictionary<string, BaseHideoutScheme> Schemes__BackingField;

    [Token(Token = "0x400D286")]
    [FieldOffset(Offset = "0x80")]
    protected readonly Dictionary<string, ProducingItemController> _doneItems;

    [Token(Token = "0x400D287")]
    [FieldOffset(Offset = "0x88")]
    protected readonly Dictionary<string, ProducingItemController> _errorItems;

    [Token(Token = "0x400D288")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private readonly Dictionary<string, ProducingItemController> ProducingItems__BackingField;

    [Token(Token = "0x400D289")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private Dictionary<string, string> DecryptedCodeProductionStorage__BackingField;

    [Token(Token = "0x400D28A")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private bool IsFulfilled__BackingField;

    [Token(Token = "0x400D28B")]
    [FieldOffset(Offset = "0xA4")]
    [CompilerGenerated]
    private int MaxProducingItems__BackingField;

    [Token(Token = "0x400D28C")]
    [FieldOffset(Offset = "0xA8")]
    protected IProductionStorage _completeItemsStorage;

    [Token(Token = "0x400D28D")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private AreaData AreaData__BackingField;

    [Token(Token = "0x400D28E")]
    [FieldOffset(Offset = "0xB8")]
    protected float _productionSpeedCoefficient;

    [Token(Token = "0x400D28F")]
    [FieldOffset(Offset = "0xC0")]
    private EnergyController _energyController;

    [Token(Token = "0x400D290")]
    [FieldOffset(Offset = "0xC8")]
    private BonusController _bonusController;

    [Token(Token = "0x400D291")]
    [FieldOffset(Offset = "0xD0")]
    private float _skillTimeReduction;

    [Token(Token = "0x400D292")]
    [FieldOffset(Offset = "0xD4")]
    [CompilerGenerated]
    private float TimeReduction__BackingField;

    [Token(Token = "0x400D293")]
    [FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private readonly HideoutRepresentation Hideout__BackingField;

    [Token(Token = "0x400D294")]
    [FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private bool CanStart__BackingField;

    [Token(Token = "0x400D295")]
    [FieldOffset(Offset = "0xE1")]
    [CompilerGenerated]
    private bool IsConstantConsumption__BackingField;

    [Token(Token = "0x170021D5")]
    public EAreaType AreaType
    {
        [Token(Token = "0x600EABB")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EABB nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AreaType__BackingField;
        }
        [Token(Token = "0x600EABC")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600EABC nativeRVA=0x6C2010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AreaType__BackingField = value;
        }
    }

    [Token(Token = "0x170021D6")]
    public string LastRecipe
    {
        [Token(Token = "0x600EABD")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EABD nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastRecipe__BackingField;
        }
        [Token(Token = "0x600EABE")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EABE token=0x600EABE RVA=0x759C30"); }
    }

    [Token(Token = "0x170021D7")]
    protected EnergyController EnergyController
    {
        [Token(Token = "0x600EABF")]
        [Address(RVA = "0xD2BB00", Offset = "0xD2A500", VA = "0x180D2BB00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EABF token=0x600EABF RVA=0xD2BB00"); }
    }

    [Token(Token = "0x170021D8")]
    public Dictionary<string, BaseHideoutScheme> Schemes
    {
        [Token(Token = "0x600EAD0")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EAD0 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Schemes__BackingField;
        }
        [Token(Token = "0x600EAD1")]
        [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAD1 token=0x600EAD1 RVA=0x722910"); }
    }

    [Token(Token = "0x170021D9")]
    public Dictionary<string, ProducingItemController> ProducingItems
    {
        [Token(Token = "0x600EAD2")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EAD2 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProducingItems__BackingField;
        }
    }

    [Token(Token = "0x170021DA")]
    public Dictionary<string, string> DecryptedCodeProductionStorage
    {
        [Token(Token = "0x600EAD3")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EAD3 nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DecryptedCodeProductionStorage__BackingField;
        }
        [Token(Token = "0x600EAD4")]
        [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAD4 token=0x600EAD4 RVA=0x722AA0"); }
    }

    [Token(Token = "0x170021DB")]
    public ProducingItemController ClosestToEndProducingItem
    {
        [Token(Token = "0x600EAD9")]
        [Address(RVA = "0xD2CFD0", Offset = "0xD2B9D0", VA = "0x180D2CFD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAD9 token=0x600EAD9 RVA=0xD2CFD0"); }
    }

    [Token(Token = "0x170021DC")]
    public virtual bool IsWorking
    {
        [Token(Token = "0x600EADA")]
        [Address(RVA = "0xD2D2A0", Offset = "0xD2BCA0", VA = "0x180D2D2A0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EADA token=0x600EADA RVA=0xD2D2A0"); }
    }

    [Token(Token = "0x170021DD")]
    public bool IsFulfilled
    {
        [Token(Token = "0x600EADB")]
        [Address(RVA = "0xD2D350", Offset = "0xD2BD50", VA = "0x180D2D350")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EADB nativeRVA=0xD2D350.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsFulfilled__BackingField;
        }
        [Token(Token = "0x600EADC")]
        [Address(RVA = "0x7A1C00", Offset = "0x7A0600", VA = "0x1807A1C00")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x0600EADC nativeRVA=0x7A1C00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsFulfilled__BackingField = value;
        }
    }

    [Token(Token = "0x170021DE")]
    protected int MaxProducingItems
    {
        [Token(Token = "0x600EADD")]
        [Address(RVA = "0x7298D0", Offset = "0x7282D0", VA = "0x1807298D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EADD nativeRVA=0x7298D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxProducingItems__BackingField;
        }
        [Token(Token = "0x600EADE")]
        [Address(RVA = "0x7298E0", Offset = "0x7282E0", VA = "0x1807298E0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600EADE nativeRVA=0x7298E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxProducingItems__BackingField = value;
        }
    }

    [Token(Token = "0x170021DF")]
    public virtual IProductionStorage CompleteItemsStorage
    {
        [Token(Token = "0x600EADF")]
        [Address(RVA = "0xD2D360", Offset = "0xD2BD60", VA = "0x180D2D360", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EADF token=0x600EADF RVA=0xD2D360"); }
    }

    [Token(Token = "0x170021E0")]
    protected AreaData AreaData
    {
        [Token(Token = "0x600EAE0")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EAE0 nativeRVA=0x722BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AreaData__BackingField;
        }
        [Token(Token = "0x600EAE1")]
        [Address(RVA = "0x722BD0", Offset = "0x7215D0", VA = "0x180722BD0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAE1 token=0x600EAE1 RVA=0x722BD0"); }
    }

    [Token(Token = "0x170021E1")]
    public virtual bool HasCompletedItems
    {
        [Token(Token = "0x600EAE2")]
        [Address(RVA = "0xD2D410", Offset = "0xD2BE10", VA = "0x180D2D410", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAE2 token=0x600EAE2 RVA=0xD2D410"); }
    }

    [Token(Token = "0x170021E2")]
    public virtual int CompleteItemsCount
    {
        [Token(Token = "0x600EAE3")]
        [Address(RVA = "0xD2D480", Offset = "0xD2BE80", VA = "0x180D2D480", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAE3 token=0x600EAE3 RVA=0xD2D480"); }
    }

    [Token(Token = "0x170021E3")]
    public virtual float ProductionSpeedCoefficient
    {
        [Token(Token = "0x600EAE4")]
        [Address(RVA = "0x8614F0", Offset = "0x85FEF0", VA = "0x1808614F0", Slot = "9")]
        get
        {
            // Reimplemented token=0x0600EAE4 nativeRVA=0x8614F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._productionSpeedCoefficient;
        }
        [Token(Token = "0x600EAE5")]
        [Address(RVA = "0xD2D4F0", Offset = "0xD2BEF0", VA = "0x180D2D4F0", Slot = "10")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAE5 token=0x600EAE5 RVA=0xD2D4F0"); }
    }

    [Token(Token = "0x170021E4")]
    public virtual float ReductionCoefficient
    {
        [Token(Token = "0x600EAE6")]
        [Address(RVA = "0xD2D690", Offset = "0xD2C090", VA = "0x180D2D690", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAE6 token=0x600EAE6 RVA=0xD2D690"); }
    }

    [Token(Token = "0x170021E5")]
    public float TimeReduction
    {
        [Token(Token = "0x600EAE7")]
        [Address(RVA = "0xD2D6B0", Offset = "0xD2C0B0", VA = "0x180D2D6B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EAE7 nativeRVA=0xD2D6B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TimeReduction__BackingField;
        }
        [Token(Token = "0x600EAE8")]
        [Address(RVA = "0xD2D6C0", Offset = "0xD2C0C0", VA = "0x180D2D6C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600EAE8 nativeRVA=0xD2D6C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TimeReduction__BackingField = value;
        }
    }

    [Token(Token = "0x170021E6")]
    protected HideoutRepresentation Hideout
    {
        [Token(Token = "0x600EAE9")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EAE9 nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Hideout__BackingField;
        }
    }

    [Token(Token = "0x170021E7")]
    public virtual bool CanStart
    {
        [Token(Token = "0x600EAEB")]
        [Address(RVA = "0xA991A0", Offset = "0xA97BA0", VA = "0x180A991A0", Slot = "13")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EAEB nativeRVA=0xA991A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanStart__BackingField;
        }
        [Token(Token = "0x600EAEC")]
        [Address(RVA = "0xA991B0", Offset = "0xA97BB0", VA = "0x180A991B0", Slot = "14")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600EAEC nativeRVA=0xA991B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CanStart__BackingField = value;
        }
    }

    [Token(Token = "0x170021E8")]
    public virtual EHideoutNotificationType NotificationType
    {
        [Token(Token = "0x600EAED")]
        [Address(RVA = "0xB5BCB0", Offset = "0xB5A6B0", VA = "0x180B5BCB0", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAED token=0x600EAED RVA=0xB5BCB0"); }
    }

    [Token(Token = "0x170021E9")]
    protected bool IsConstantConsumption
    {
        [Token(Token = "0x600EAEE")]
        [Address(RVA = "0xD2D8A0", Offset = "0xD2C2A0", VA = "0x180D2D8A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EAEE nativeRVA=0xD2D8A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsConstantConsumption__BackingField;
        }
        [Token(Token = "0x600EAEF")]
        [Address(RVA = "0x7DE7B0", Offset = "0x7DD1B0", VA = "0x1807DE7B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600EAEF nativeRVA=0x7DE7B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsConstantConsumption__BackingField = value;
        }
    }

    [Token(Token = "0x140002B9")]
    public event Action OnProductionSpeedChanged
    {
        [Token(Token = "0x600EAC0")]
        [Address(RVA = "0xD2BBE0", Offset = "0xD2A5E0", VA = "0x180D2BBE0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAC0 token=0x600EAC0 RVA=0xD2BBE0"); }
        [Token(Token = "0x600EAC1")]
        [Address(RVA = "0xD2BCD0", Offset = "0xD2A6D0", VA = "0x180D2BCD0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAC1 token=0x600EAC1 RVA=0xD2BCD0"); }
    }

    [Token(Token = "0x140002BA")]
    public event Action OnWorkingStatusChanged
    {
        [Token(Token = "0x600EAC2")]
        [Address(RVA = "0xD2BDC0", Offset = "0xD2A7C0", VA = "0x180D2BDC0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAC2 token=0x600EAC2 RVA=0xD2BDC0"); }
        [Token(Token = "0x600EAC3")]
        [Address(RVA = "0xD2BEB0", Offset = "0xD2A8B0", VA = "0x180D2BEB0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAC3 token=0x600EAC3 RVA=0xD2BEB0"); }
    }

    [Token(Token = "0x140002BB")]
    public event Action OnProduceStatusChanged
    {
        [Token(Token = "0x600EAC4")]
        [Address(RVA = "0xD2BFA0", Offset = "0xD2A9A0", VA = "0x180D2BFA0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAC4 token=0x600EAC4 RVA=0xD2BFA0"); }
        [Token(Token = "0x600EAC5")]
        [Address(RVA = "0xD2C090", Offset = "0xD2AA90", VA = "0x180D2C090")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAC5 token=0x600EAC5 RVA=0xD2C090"); }
    }

    [Token(Token = "0x140002BC")]
    public event Action<ItemsProducerBase, ProducingItemController> OnProductionStarted
    {
        [Token(Token = "0x600EAC6")]
        [Address(RVA = "0xD2C180", Offset = "0xD2AB80", VA = "0x180D2C180")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAC6 token=0x600EAC6 RVA=0xD2C180"); }
        [Token(Token = "0x600EAC7")]
        [Address(RVA = "0xD2C290", Offset = "0xD2AC90", VA = "0x180D2C290")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAC7 token=0x600EAC7 RVA=0xD2C290"); }
    }

    [Token(Token = "0x140002BD")]
    public event Action<ItemsProducerBase, Item[], ProducingItemController> OnProductionComplete
    {
        [Token(Token = "0x600EAC8")]
        [Address(RVA = "0xD2C3A0", Offset = "0xD2ADA0", VA = "0x180D2C3A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAC8 token=0x600EAC8 RVA=0xD2C3A0"); }
        [Token(Token = "0x600EAC9")]
        [Address(RVA = "0xD2C4B0", Offset = "0xD2AEB0", VA = "0x180D2C4B0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAC9 token=0x600EAC9 RVA=0xD2C4B0"); }
    }

    [Token(Token = "0x140002BE")]
    public event Action<IEnumerable<Item>> OnGetProducedItems
    {
        [Token(Token = "0x600EACA")]
        [Address(RVA = "0xD2C5C0", Offset = "0xD2AFC0", VA = "0x180D2C5C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EACA token=0x600EACA RVA=0xD2C5C0"); }
        [Token(Token = "0x600EACB")]
        [Address(RVA = "0xD2C6D0", Offset = "0xD2B0D0", VA = "0x180D2C6D0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EACB token=0x600EACB RVA=0xD2C6D0"); }
    }

    [Token(Token = "0x140002BF")]
    public event Action OnDataChanged
    {
        [Token(Token = "0x600EACC")]
        [Address(RVA = "0xD2C7E0", Offset = "0xD2B1E0", VA = "0x180D2C7E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EACC token=0x600EACC RVA=0xD2C7E0"); }
        [Token(Token = "0x600EACD")]
        [Address(RVA = "0xD2C8D0", Offset = "0xD2B2D0", VA = "0x180D2C8D0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EACD token=0x600EACD RVA=0xD2C8D0"); }
    }

    [Token(Token = "0x140002C0")]
    public event Action<Item> OnItemChanged
    {
        [Token(Token = "0x600EACE")]
        [Address(RVA = "0xD2C9C0", Offset = "0xD2B3C0", VA = "0x180D2C9C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EACE token=0x600EACE RVA=0xD2C9C0"); }
        [Token(Token = "0x600EACF")]
        [Address(RVA = "0xD2CAD0", Offset = "0xD2B4D0", VA = "0x180D2CAD0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EACF token=0x600EACF RVA=0xD2CAD0"); }
    }

    [Token(Token = "0x600EAD5")]
    [Address(RVA = "0xD2CBE0", Offset = "0xD2B5E0", VA = "0x180D2CBE0")]
    public int GetErrorsCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAD5 token=0x600EAD5 RVA=0xD2CBE0");
    }

    [Token(Token = "0x600EAD6")]
    [Address(RVA = "0xD2CD50", Offset = "0xD2B750", VA = "0x180D2CD50")]
    public int GetErrorsCountRaw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAD6 token=0x600EAD6 RVA=0xD2CD50");
    }

    [Token(Token = "0x600EAD7")]
    [Address(RVA = "0xD2CDA0", Offset = "0xD2B7A0", VA = "0x180D2CDA0")]
    public void SetErrorsChecked()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAD7 token=0x600EAD7 RVA=0xD2CDA0");
    }

    [Token(Token = "0x600EAD8")]
    [Address(RVA = "0xD2CF50", Offset = "0xD2B950", VA = "0x180D2CF50")]
    public EProductionState GetProductionState(string schemeId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAD8 token=0x600EAD8 RVA=0xD2CF50");
    }

    [Token(Token = "0x600EAEA")]
    [Address(RVA = "0xD2D6D0", Offset = "0xD2C0D0", VA = "0x180D2D6D0", Slot = "12")]
    public virtual bool CanStartByProductionCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAEA token=0x600EAEA RVA=0xD2D6D0");
    }

    [Token(Token = "0x600EAF0")]
    [Address(RVA = "0xD2D8B0", Offset = "0xD2C2B0", VA = "0x180D2D8B0")]
    protected ItemsProducerBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAF0 token=0x600EAF0 RVA=0xD2D8B0");
    }

    [Token(Token = "0x600EAF1")]
    [Address(RVA = "0xD2DBA0", Offset = "0xD2C5A0", VA = "0x180D2DBA0")]
    public static List<ItemsProducerBase> GetProducer(
        AreaData data,
        AreaInfo areaInfo,
        List<ProductionData> productionData,
        IEnumerable<BaseHideoutScheme> schemes,
        SkillManager skillManager,
        Profile.FenceTraderInfo fenceInfo
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAF1 token=0x600EAF1 RVA=0xD2DBA0");
    }

    [Token(Token = "0x600EAF2")]
    [Address(RVA = "0xD2E3B0", Offset = "0xD2CDB0", VA = "0x180D2E3B0")]
    public bool CanStartScheme(ProductionScheme scheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAF2 token=0x600EAF2 RVA=0xD2E3B0");
    }

    [Token(Token = "0x600EAF3")]
    [Address(RVA = "0xD2E3F0", Offset = "0xD2CDF0", VA = "0x180D2E3F0", Slot = "16")]
    protected virtual void InitInfo(AreaInfo areaInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAF3 token=0x600EAF3 RVA=0xD2E3F0");
    }

    [Token(Token = "0x600EAF4")]
    [Address(RVA = "0xD2E460", Offset = "0xD2CE60", VA = "0x180D2E460", Slot = "17")]
    protected virtual void InitProduction(List<ProductionData> productions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAF4 token=0x600EAF4 RVA=0xD2E460");
    }

    [Token(Token = "0x600EAF5")]
    [Address(RVA = "0xD2E710", Offset = "0xD2D110", VA = "0x180D2E710", Slot = "18")]
    protected virtual bool ShouldCreateProductionItemOnInit(ProductionData productionData, BaseHideoutScheme activeScheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAF5 token=0x600EAF5 RVA=0xD2E710");
    }

    [Token(Token = "0x600EAF6")]
    [Address(RVA = "0xD2E740", Offset = "0xD2D140", VA = "0x180D2E740")]
    private void UpdateErrorState(ProductionData productionData, BaseHideoutScheme activeScheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAF6 token=0x600EAF6 RVA=0xD2E740");
    }

    [Token(Token = "0x600EAF7")]
    [Address(RVA = "0xD2E900", Offset = "0xD2D300", VA = "0x180D2E900")]
    private void InitProducingItem(ProductionData productionData, BaseHideoutScheme activeScheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAF7 token=0x600EAF7 RVA=0xD2E900");
    }

    [Token(Token = "0x600EAF8")]
    [Address(RVA = "0xD2E9D0", Offset = "0xD2D3D0", VA = "0x180D2E9D0")]
    private void InitStorage(ProductionData productionData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAF8 token=0x600EAF8 RVA=0xD2E9D0");
    }

    [Token(Token = "0x600EAF9")]
    [Address(RVA = "0xD2EEF0", Offset = "0xD2D8F0", VA = "0x180D2EEF0", Slot = "19")]
    public virtual void StartProducing(BaseHideoutScheme scheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAF9 token=0x600EAF9 RVA=0xD2EEF0");
    }

    [Token(Token = "0x600EAFA")]
    [Address(RVA = "0xD2F030", Offset = "0xD2DA30", VA = "0x180D2F030", Slot = "20")]
    public virtual bool TryUpdateProduction(string schemeId, ProductionData productionData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAFA token=0x600EAFA RVA=0xD2F030");
    }

    [Token(Token = "0x600EAFB")]
    [Address(RVA = "0xD2F270", Offset = "0xD2DC70", VA = "0x180D2F270", Slot = "21")]
    public virtual void GetItems(string schemeId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAFB token=0x600EAFB RVA=0xD2F270");
    }

    [Token(Token = "0x600EAFC")]
    [Address(RVA = "0xD2F490", Offset = "0xD2DE90", VA = "0x180D2F490", Slot = "22")]
    protected virtual void InitDetails(AreaData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAFC token=0x600EAFC RVA=0xD2F490");
    }

    [Token(Token = "0x600EAFD")]
    [Address(RVA = "0xD2F6E0", Offset = "0xD2E0E0", VA = "0x180D2F6E0", Slot = "23")]
    public virtual void InitAreaDataEarly(AreaData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAFD token=0x600EAFD RVA=0xD2F6E0");
    }

    [Token(Token = "0x600EAFE")]
    [Address(RVA = "0xD30540", Offset = "0xD2EF40", VA = "0x180D30540", Slot = "24")]
    public virtual void InitAreaDataLate(AreaData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAFE token=0x600EAFE RVA=0xD30540");
    }

    [Token(Token = "0x600EAFF")]
    [Address(RVA = "0xD306C0", Offset = "0xD2F0C0", VA = "0x180D306C0", Slot = "25")]
    protected virtual void ApplySkillsAndBuffsOnInit(SkillManager skillManager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAFF token=0x600EAFF RVA=0xD306C0");
    }

    [Token(Token = "0x600EB00")]
    [Address(RVA = "0xD30740", Offset = "0xD2F140", VA = "0x180D30740", Slot = "26")]
    protected virtual bool PreUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB00 token=0x600EB00 RVA=0xD30740");
    }

    [Token(Token = "0x600EB01")]
    [Address(RVA = "0xD30760", Offset = "0xD2F160", VA = "0x180D30760", Slot = "27")]
    public virtual void UpdateProductionTimeReduction(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB01 token=0x600EB01 RVA=0xD30760");
    }

    [Token(Token = "0x600EB02")]
    [Address(RVA = "0xD30770", Offset = "0xD2F170", VA = "0x180D30770")]
    private void UpdateProductionTimeReduction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB02 token=0x600EB02 RVA=0xD30770");
    }

    [Token(Token = "0x600EB03")]
    [Address(RVA = "0xD30850", Offset = "0xD2F250", VA = "0x180D30850")]
    public double CalculateProductionTime(BaseHideoutScheme scheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB03 token=0x600EB03 RVA=0xD30850");
    }

    [Token(Token = "0x600EB04")]
    [Address(RVA = "0xD308A0", Offset = "0xD2F2A0", VA = "0x180D308A0")]
    protected void ProcessErrors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB04 token=0x600EB04 RVA=0xD308A0");
    }

    [Token(Token = "0x600EB05")]
    [Address(RVA = "0xD30BE0", Offset = "0xD2F5E0", VA = "0x180D30BE0", Slot = "4")]
    public void Update(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB05 token=0x600EB05 RVA=0xD30BE0");
    }

    [Token(Token = "0x600EB06")]
    [Address(RVA = "0xD30EF0", Offset = "0xD2F8F0", VA = "0x180D30EF0", Slot = "28")]
    protected virtual void OnError()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB06 token=0x600EB06 RVA=0xD30EF0");
    }

    [Token(Token = "0x600EB07")]
    [Address(RVA = "0xD31190", Offset = "0xD2FB90", VA = "0x180D31190")]
    private void ProcessDoneItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB07 token=0x600EB07 RVA=0xD31190");
    }

    [Token(Token = "0x600EB08")]
    [Address(RVA = "0xD31570", Offset = "0xD2FF70", VA = "0x180D31570", Slot = "29")]
    protected virtual Item CreateCompleteItem(BaseHideoutScheme scheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB08 token=0x600EB08 RVA=0xD31570");
    }

    [Token(Token = "0x600EB09")]
    [Address(RVA = "0xD317B0", Offset = "0xD301B0", VA = "0x180D317B0", Slot = "30")]
    protected virtual void BeforeProductionComplete(string doneItemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB09 token=0x600EB09 RVA=0xD317B0");
    }

    [Token(Token = "0x600EB0A")]
    [Address(RVA = "0xD31830", Offset = "0xD30230", VA = "0x180D31830")]
    protected void UpdateFulfilledStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB0A token=0x600EB0A RVA=0xD31830");
    }

    [Token(Token = "0x600EB0B")]
    [Address(RVA = "0xD31900", Offset = "0xD30300", VA = "0x180D31900")]
    protected void CallGetProducedItems(Item[] items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB0B token=0x600EB0B RVA=0xD31900");
    }

    [Token(Token = "0x600EB0C")]
    [Address(RVA = "0xD31920", Offset = "0xD30320", VA = "0x180D31920")]
    protected void CallProducingStarted(ProducingItemController producingItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB0C token=0x600EB0C RVA=0xD31920");
    }

    [Token(Token = "0x600EB0D")]
    [Address(RVA = "0xD31940", Offset = "0xD30340", VA = "0x180D31940")]
    protected void CallDataChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB0D token=0x600EB0D RVA=0xD31940");
    }

    [Token(Token = "0x600EB0E")]
    [Address(RVA = "0xD31960", Offset = "0xD30360", VA = "0x180D31960")]
    protected void ItemChangedHandler(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB0E token=0x600EB0E RVA=0xD31960");
    }

    [Token(Token = "0x600EB0F")]
    [Address(RVA = "0xD31980", Offset = "0xD30380", VA = "0x180D31980")]
    protected void CallWorkingStatusChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB0F token=0x600EB0F RVA=0xD31980");
    }

    [Token(Token = "0x600EB10")]
    [Address(RVA = "0xD319C0", Offset = "0xD303C0", VA = "0x180D319C0")]
    protected void CallProductionSpeedChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB10 token=0x600EB10 RVA=0xD319C0");
    }

    [Token(Token = "0x600EB11")]
    [Address(RVA = "0xD31BA0", Offset = "0xD305A0", VA = "0x180D31BA0", Slot = "31")]
    protected virtual void SetDetailsData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB11 token=0x600EB11 RVA=0xD31BA0");
    }

    [Token(Token = "0x600EB12")]
    [Address(RVA = "0xD31D20", Offset = "0xD30720", VA = "0x180D31D20")]
    protected int GetMinEstimatedTimeInt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB12 token=0x600EB12 RVA=0xD31D20");
    }

    [Token(Token = "0x600EB13")]
    [Address(RVA = "0xD31F10", Offset = "0xD30910", VA = "0x180D31F10")]
    protected float GetMaxEstimatedTimeLeft()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB13 token=0x600EB13 RVA=0xD31F10");
    }

    [Token(Token = "0x600EB14")]
    [Address(RVA = "0xD32110", Offset = "0xD30B10", VA = "0x180D32110", Slot = "32")]
    protected virtual void AddProducingItem(ProducingItemController item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB14 token=0x600EB14 RVA=0xD32110");
    }

    [Token(Token = "0x600EB15")]
    [Address(RVA = "0xD32210", Offset = "0xD30C10", VA = "0x180D32210", Slot = "33")]
    public virtual void SetAdditionalProductionLimit(int extraSlotsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB15 token=0x600EB15 RVA=0xD32210");
    }
}
