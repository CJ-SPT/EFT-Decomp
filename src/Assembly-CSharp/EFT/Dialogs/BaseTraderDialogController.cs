// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x20033E5")]
public abstract class BaseTraderDialogController : IDialogContext, ISaveStateStorage, IDisposable
{
    [Token(Token = "0x20033E6")]
    private readonly struct VariableGroupKey : IEquatable<VariableGroupKey>
    {
        [Token(Token = "0x4010A2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly MongoID _variable;

        [Token(Token = "0x4010A2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly int _groupId;

        [Token(Token = "0x6013AF6")]
        [Address(RVA = "0x128AC30", Offset = "0x1289630", VA = "0x18128AC30")]
        public VariableGroupKey(MongoID variable, int groupId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AF6 token=0x6013AF6 RVA=0x128AC30");
        }

        [Token(Token = "0x6013AF7")]
        [Address(RVA = "0x128ACA0", Offset = "0x12896A0", VA = "0x18128ACA0", Slot = "4")]
        public bool Equals(VariableGroupKey other)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AF7 token=0x6013AF7 RVA=0x128ACA0");
        }

        [Token(Token = "0x6013AF8")]
        [Address(RVA = "0x128AD30", Offset = "0x1289730", VA = "0x18128AD30", Slot = "0")]
        public override bool Equals(object otherObject)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AF8 token=0x6013AF8 RVA=0x128AD30");
        }

        [Token(Token = "0x6013AF9")]
        [Address(RVA = "0x128AE30", Offset = "0x1289830", VA = "0x18128AE30", Slot = "2")]
        public override int GetHashCode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AF9 token=0x6013AF9 RVA=0x128AE30");
        }
    }

    [Serializable]
    [Token(Token = "0x20033E7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4010A2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4010A2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<BaseTraderDialogLine, MongoID> _003C_003E9__57_3;

        [Token(Token = "0x4010A2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<DialogAction, int> _003C_003E9__57_2;

        [Token(Token = "0x6013AFA")]
        [Address(RVA = "0x128AE90", Offset = "0x1289890", VA = "0x18128AE90")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AFA token=0x6013AFA RVA=0x128AE90");
        }

        [Token(Token = "0x6013AFB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AFB token=0x6013AFB RVA=0x6C2000");
        }

        [Token(Token = "0x6013AFC")]
        [Address(RVA = "0x128AF30", Offset = "0x1289930", VA = "0x18128AF30")]
        internal MongoID _003CProgressDialog_003Eb__57_3(BaseTraderDialogLine dialogLine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AFC token=0x6013AFC RVA=0x128AF30");
        }

        [Token(Token = "0x6013AFD")]
        [Address(RVA = "0xC5DE20", Offset = "0xC5C820", VA = "0x180C5DE20")]
        internal int _003CProgressDialog_003Eb__57_2(DialogAction action)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AFD token=0x6013AFD RVA=0xC5DE20");
        }
    }

    [Token(Token = "0x20033E8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass45_0
    {
        [Token(Token = "0x4010A30")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BaseTraderDialog dialog;

        [Token(Token = "0x4010A31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public BaseTraderDialogController _003C_003E4__this;

        [Token(Token = "0x6013AFE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass45_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AFE token=0x6013AFE RVA=0x6C2000");
        }

        [Token(Token = "0x6013AFF")]
        [Address(RVA = "0x128AF70", Offset = "0x1289970", VA = "0x18128AF70")]
        internal void _003CSetCurrentDialog_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AFF token=0x6013AFF RVA=0x128AF70");
        }
    }

    [Token(Token = "0x20033E9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass57_0
    {
        [Token(Token = "0x4010A32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MongoID lineId;

        [Token(Token = "0x6013B00")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass57_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B00 token=0x6013B00 RVA=0x6C2000");
        }

        [Token(Token = "0x6013B01")]
        [Address(RVA = "0x128B0F0", Offset = "0x1289AF0", VA = "0x18128B0F0")]
        internal bool _003CProgressDialog_003Eb__0(BaseTraderDialogLine line)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B01 token=0x6013B01 RVA=0x128B0F0");
        }

        [Token(Token = "0x6013B02")]
        [Address(RVA = "0x128B1F0", Offset = "0x1289BF0", VA = "0x18128B1F0")]
        internal bool _003CProgressDialog_003Eb__1(BaseTraderDialogLine line)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B02 token=0x6013B02 RVA=0x128B1F0");
        }
    }

    [Token(Token = "0x4010A18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<BaseTraderDialog> m_OnDialogChanged;

    [Token(Token = "0x4010A19")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<DialogAction> m_OnActionFinished;

    [Token(Token = "0x4010A1A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<bool> m_OnBlockDialog;

    [Token(Token = "0x4010A1B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly Profile _profile;

    [Token(Token = "0x4010A1C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    protected readonly QuestController questController;

    [Token(Token = "0x4010A1D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    protected readonly InventoryController InventoryController;

    [Token(Token = "0x4010A1E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    protected readonly Dictionary<MongoID, int> _globalSaveStates;

    [Token(Token = "0x4010A1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly Dictionary<MongoID, int> _localSaveStates;

    [Token(Token = "0x4010A20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly CompositeDisposable _dialogDisposable;

    [Token(Token = "0x4010A21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    protected readonly CompositeDisposable controllerDisposable;

    [Token(Token = "0x4010A22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private MongoID? _lastDialogId;

    [Token(Token = "0x4010A23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private Profile.TraderInfo _trader;

    [Token(Token = "0x4010A24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public readonly TraderDialogHistory History;

    [Token(Token = "0x4010A25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private BaseTraderDialog CurrentDialog__BackingField;

    [Token(Token = "0x4010A26")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private readonly Dictionary<VariableGroupKey, int> _randomByVariableGroup;

    [Token(Token = "0x4010A27")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private ETraderServiceType _selectedServiceType;

    [Token(Token = "0x4010A28")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private string _selectedSubServiceId;

    [Token(Token = "0x4010A29")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private BaseTraderDialogLine LastNpcLine__BackingField;

    [Token(Token = "0x4010A2A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private int SelectedRandomGroup__BackingField;

    [Token(Token = "0x1700333A")]
    public BaseTraderDialog CurrentDialog
    {
        [Token(Token = "0x6013AC9")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30", Slot = "17")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013AC9 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentDialog__BackingField;
        }
        [Token(Token = "0x6013ACA")]
        [Address(RVA = "0x722A40", Offset = "0x721440", VA = "0x180722A40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ACA token=0x6013ACA RVA=0x722A40"); }
    }

    [Token(Token = "0x1700333B")]
    public IReadOnlyDictionary<MongoID, int> GlobalSaveStates
    {
        [Token(Token = "0x6013ACB")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ACB token=0x6013ACB RVA=0x7397A0"); }
    }

    [Token(Token = "0x1700333C")]
    private Dictionary<ETraderServiceType, GlobalConfiguration.ServiceData> ServicesData
    {
        [Token(Token = "0x6013ACC")]
        [Address(RVA = "0x1286260", Offset = "0x1284C60", VA = "0x181286260")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ACC token=0x6013ACC RVA=0x1286260"); }
    }

    [Token(Token = "0x1700333D")]
    public BaseTraderDialogLine LastNpcLine
    {
        [Token(Token = "0x6013ACD")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013ACD nativeRVA=0x722BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastNpcLine__BackingField;
        }
        [Token(Token = "0x6013ACE")]
        [Address(RVA = "0x722BD0", Offset = "0x7215D0", VA = "0x180722BD0")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ACE token=0x6013ACE RVA=0x722BD0"); }
    }

    [Token(Token = "0x1700333E")]
    public Profile.TraderInfo Trader
    {
        [Token(Token = "0x6013ACF")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        get
        {
            // Reimplemented token=0x06013ACF nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._trader;
        }
        [Token(Token = "0x6013AD0")]
        [Address(RVA = "0x12862D0", Offset = "0x1284CD0", VA = "0x1812862D0")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AD0 token=0x6013AD0 RVA=0x12862D0"); }
    }

    [Token(Token = "0x1700333F")]
    public int SelectedRandomGroup
    {
        [Token(Token = "0x6013AD1")]
        [Address(RVA = "0x729970", Offset = "0x728370", VA = "0x180729970", Slot = "19")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013AD1 nativeRVA=0x729970.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SelectedRandomGroup__BackingField;
        }
        [Token(Token = "0x6013AD2")]
        [Address(RVA = "0x729980", Offset = "0x728380", VA = "0x180729980", Slot = "20")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06013AD2 nativeRVA=0x729980.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SelectedRandomGroup__BackingField = value;
        }
    }

    [Token(Token = "0x17003340")]
    private Profile EFT_002EDialogs_002EIDialogContext_002EProfile
    {
        [Token(Token = "0x6013AE8")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "6")]
        get
        {
            // Reimplemented token=0x06013AE8 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._profile;
        }
    }

    [Token(Token = "0x17003341")]
    private Dictionary<MongoID, Profile.TraderInfo> EFT_002EDialogs_002EIDialogContext_002ETradersInfo
    {
        [Token(Token = "0x6013AE9")]
        [Address(RVA = "0x128A700", Offset = "0x1289100", VA = "0x18128A700", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AE9 token=0x6013AE9 RVA=0x128A700"); }
    }

    [Token(Token = "0x17003342")]
    private IReadOnlyDictionary<MongoID, TaskConditionCounter> EFT_002EDialogs_002EIDialogContext_002ETaskConditionCounters
    {
        [Token(Token = "0x6013AEA")]
        [Address(RVA = "0x128A720", Offset = "0x1289120", VA = "0x18128A720", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AEA token=0x6013AEA RVA=0x128A720"); }
    }

    [Token(Token = "0x17003343")]
    private IEnumerable<QuestStatusData> EFT_002EDialogs_002EIDialogContext_002EQuestsData
    {
        [Token(Token = "0x6013AEB")]
        [Address(RVA = "0x128A740", Offset = "0x1289140", VA = "0x18128A740", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AEB token=0x6013AEB RVA=0x128A740"); }
    }

    [Token(Token = "0x17003344")]
    private IReadOnlyDictionary<ETraderServiceType, GlobalConfiguration.ServiceData> EFT_002EDialogs_002EIDialogContext_002EServicesData
    {
        [Token(Token = "0x6013AEC")]
        [Address(RVA = "0x1286260", Offset = "0x1284C60", VA = "0x181286260", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AEC token=0x6013AEC RVA=0x1286260"); }
    }

    [Token(Token = "0x17003345")]
    private QuestController EFT_002EDialogs_002EIDialogContext_002EQuestController
    {
        [Token(Token = "0x6013AED")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "12")]
        get
        {
            // Reimplemented token=0x06013AED nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.questController;
        }
    }

    [Token(Token = "0x17003346")]
    private InventoryController EFT_002EDialogs_002EIDialogContext_002EInventoryController
    {
        [Token(Token = "0x6013AEE")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "13")]
        get
        {
            // Reimplemented token=0x06013AEE nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InventoryController;
        }
    }

    [Token(Token = "0x17003347")]
    private Profile.TraderInfo EFT_002EDialogs_002EIDialogContext_002ETrader
    {
        [Token(Token = "0x6013AEF")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "14")]
        get
        {
            // Reimplemented token=0x06013AEF nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._trader;
        }
    }

    [Token(Token = "0x17003348")]
    private ETraderServiceType EFT_002EDialogs_002EIDialogContext_002ESelectedServiceType
    {
        [Token(Token = "0x6013AF0")]
        [Address(RVA = "0x7298B0", Offset = "0x7282B0", VA = "0x1807298B0", Slot = "15")]
        get
        {
            // Reimplemented token=0x06013AF0 nativeRVA=0x7298B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._selectedServiceType;
        }
    }

    [Token(Token = "0x17003349")]
    private string EFT_002EDialogs_002EIDialogContext_002ESelectedSubServiceId
    {
        [Token(Token = "0x6013AF1")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20", Slot = "16")]
        get
        {
            // Reimplemented token=0x06013AF1 nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._selectedSubServiceId;
        }
    }

    [Token(Token = "0x140003DF")]
    public event Action<BaseTraderDialog> OnDialogChanged
    {
        [Token(Token = "0x6013AC3")]
        [Address(RVA = "0x1285C00", Offset = "0x1284600", VA = "0x181285C00")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AC3 token=0x6013AC3 RVA=0x1285C00"); }
        [Token(Token = "0x6013AC4")]
        [Address(RVA = "0x1285D10", Offset = "0x1284710", VA = "0x181285D10")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AC4 token=0x6013AC4 RVA=0x1285D10"); }
    }

    [Token(Token = "0x140003E0")]
    public event Action<DialogAction> OnActionFinished
    {
        [Token(Token = "0x6013AC5")]
        [Address(RVA = "0x1285E20", Offset = "0x1284820", VA = "0x181285E20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AC5 token=0x6013AC5 RVA=0x1285E20"); }
        [Token(Token = "0x6013AC6")]
        [Address(RVA = "0x1285F30", Offset = "0x1284930", VA = "0x181285F30")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AC6 token=0x6013AC6 RVA=0x1285F30"); }
    }

    [Token(Token = "0x140003E1")]
    public event Action<bool> OnBlockDialog
    {
        [Token(Token = "0x6013AC7")]
        [Address(RVA = "0x1286040", Offset = "0x1284A40", VA = "0x181286040", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AC7 token=0x6013AC7 RVA=0x1286040"); }
        [Token(Token = "0x6013AC8")]
        [Address(RVA = "0x1286150", Offset = "0x1284B50", VA = "0x181286150", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AC8 token=0x6013AC8 RVA=0x1286150"); }
    }

    [Token(Token = "0x6013AC2")]
    [Address(RVA = "0x12854E0", Offset = "0x1283EE0", VA = "0x1812854E0")]
    protected BaseTraderDialogController(Profile profile, QuestController questController, InventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AC2 token=0x6013AC2 RVA=0x12854E0");
    }

    [Token(Token = "0x6013AD3")]
    [Address(RVA = "0x12865B0", Offset = "0x1284FB0", VA = "0x1812865B0")]
    private void OnProfileVariableChanged(MongoID variableId, int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AD3 token=0x6013AD3 RVA=0x12865B0");
    }

    [Token(Token = "0x6013AD4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "25")]
    protected virtual void ServiceUpdateHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AD4 token=0x6013AD4 RVA=0x6C2000");
    }

    [Token(Token = "0x6013AD5")]
    [Address(RVA = "0x1286690", Offset = "0x1285090", VA = "0x181286690", Slot = "26")]
    protected virtual void SetCurrentDialog(BaseTraderDialog dialog)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AD5 token=0x6013AD5 RVA=0x1286690");
    }

    [Token(Token = "0x6013AD6")]
    [Address(RVA = "0x1286CD0", Offset = "0x12856D0", VA = "0x181286CD0", Slot = "27")]
    protected virtual void ClearTempData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AD6 token=0x6013AD6 RVA=0x1286CD0");
    }

    [Token(Token = "0x6013AD7")]
    [Address(RVA = "0x1286D70", Offset = "0x1285770", VA = "0x181286D70")]
    private void ClearPerDialogState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AD7 token=0x6013AD7 RVA=0x1286D70");
    }

    [Token(Token = "0x6013AD8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "28")]
    protected virtual void OnExecuteLineHandler(BaseTraderDialogLine line)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AD8 token=0x6013AD8 RVA=0x6C2000");
    }

    [Token(Token = "0x6013AD9")]
    [Address(RVA = "0x1286DC0", Offset = "0x12857C0", VA = "0x181286DC0", Slot = "29")]
    public virtual void SetVariableValue(DialogSetVariableAction.SaveStateData saveData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AD9 token=0x6013AD9 RVA=0x1286DC0");
    }

    [Token(Token = "0x6013ADA")]
    [Address(RVA = "0x1286FB0", Offset = "0x12859B0", VA = "0x181286FB0", Slot = "23")]
    public int GetVariableValue(MongoID variableId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ADA token=0x6013ADA RVA=0x1286FB0");
    }

    [Token(Token = "0x6013ADB")]
    [Address(RVA = "0x1287110", Offset = "0x1285B10", VA = "0x181287110")]
    public OperationResult<SetDialogProgressResult> GetDialogProgressResult(ProgressDialogData progressDialogData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ADB token=0x6013ADB RVA=0x1287110");
    }

    [Token(Token = "0x6013ADC")]
    [Address(RVA = "0x1287140", Offset = "0x1285B40", VA = "0x181287140", Slot = "30")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ADC token=0x6013ADC RVA=0x1287140");
    }

    [Token(Token = "0x6013ADD")]
    [Address(RVA = "0x1287160", Offset = "0x1285B60", VA = "0x181287160")]
    protected Option InitNewDialog(MongoID traderId, MongoID dialogId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ADD token=0x6013ADD RVA=0x1287160");
    }

    [Token(Token = "0x6013ADE")]
    [Address(RVA = "0x1287430", Offset = "0x1285E30", VA = "0x181287430")]
    protected void ForceQuitDialog()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ADE token=0x6013ADE RVA=0x1287430");
    }

    [Token(Token = "0x6013ADF")]
    [Address(RVA = "0x89A190", Offset = "0x898B90", VA = "0x18089A190")]
    protected void InvokeActionFinished(DialogAction dialogAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ADF token=0x6013ADF RVA=0x89A190");
    }

    [Token(Token = "0x6013AE0")]
    [Address(RVA = "0x89ACC0", Offset = "0x8996C0", VA = "0x18089ACC0")]
    protected void InvokeDialogBlock(bool isBlocked)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AE0 token=0x6013AE0 RVA=0x89ACC0");
    }

    [Token(Token = "0x6013AE1")]
    [Address(RVA = "0x12874A0", Offset = "0x1285EA0", VA = "0x1812874A0")]
    public OperationResult<SetDialogProgressResult> ProgressDialog(ProgressDialogData dialogData, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AE1 token=0x6013AE1 RVA=0x12874A0");
    }

    [Token(Token = "0x6013AE2")]
    [Address(RVA = "0x1288BF0", Offset = "0x12875F0", VA = "0x181288BF0")]
    protected static BaseTraderDialog AssembleDialog(IDialogContext context, MongoID dialogId, [Optional] MongoID? startingPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AE2 token=0x6013AE2 RVA=0x1288BF0");
    }

    [Token(Token = "0x6013AE3")]
    [Address(RVA = "0x1288F00", Offset = "0x1287900", VA = "0x181288F00")]
    private static Option CheckDialogTransition(MongoID traderId, MongoID dialogId, IDialogContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AE3 token=0x6013AE3 RVA=0x1288F00");
    }

    [Token(Token = "0x6013AE4")]
    [Address(RVA = "0x12894E0", Offset = "0x1287EE0", VA = "0x1812894E0")]
    private static OperationResult<IDialogLineActionResult> ExecuteDialogAction(
        IDialogContext context,
        ProgressDialogData dialogData,
        DialogAction dialogAction,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AE4 token=0x6013AE4 RVA=0x12894E0");
    }

    [Token(Token = "0x6013AE5")]
    [Address(RVA = "0x1289B30", Offset = "0x1288530", VA = "0x181289B30")]
    private static OperationResult<QuestHandoverResult> HandoverItem(
        IDialogContext context,
        ProgressDialogData dialogData,
        DialogHandoverItemAction handoverAction,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AE5 token=0x6013AE5 RVA=0x1289B30");
    }

    [Token(Token = "0x6013AE6")]
    [Address(RVA = "0x1289FF0", Offset = "0x12889F0", VA = "0x181289FF0")]
    private static OperationResult<PurchaseTraderServiceOperationResult> PurchaseService(
        IDialogContext context,
        DialogPurchaseServiceAction dialogPurchaseServiceAction,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AE6 token=0x6013AE6 RVA=0x1289FF0");
    }

    [Token(Token = "0x6013AE7")]
    [Address(RVA = "0x128A650", Offset = "0x1289050", VA = "0x18128A650")]
    public void RedrawDialog(bool forced = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AE7 token=0x6013AE7 RVA=0x128A650");
    }

    [Token(Token = "0x6013AF2")]
    [Address(RVA = "0x128A760", Offset = "0x1289160", VA = "0x18128A760", Slot = "21")]
    private void EFT_002EDialogs_002EIDialogContext_002EClearTempData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AF2 token=0x6013AF2 RVA=0x128A760");
    }

    [Token(Token = "0x6013AF3")]
    [Address(RVA = "0x128A780", Offset = "0x1289180", VA = "0x18128A780", Slot = "11")]
    private int EFT_002EDialogs_002EIDialogContext_002EGetRandomValue(RandomLineCondition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AF3 token=0x6013AF3 RVA=0x128A780");
    }

    [Token(Token = "0x6013AF4")]
    [Address(RVA = "0x128AA50", Offset = "0x1289450", VA = "0x18128AA50", Slot = "18")]
    private void EFT_002EDialogs_002EIDialogContext_002ESelectSubService(DialogSelectSubServiceAction selectSubServiceAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AF4 token=0x6013AF4 RVA=0x128AA50");
    }

    [Token(Token = "0x6013AF5")]
    [Address(RVA = "0x128AB90", Offset = "0x1289590", VA = "0x18128AB90")]
    [CompilerGenerated]
    private void _003C_002Ector_003Eb__0_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AF5 token=0x6013AF5 RVA=0x128AB90");
    }
}
