// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Dialogs;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003673")]
[UsedImplicitly]
public sealed class DialogPlayerView : UIElement, IDialogContext, ISaveStateStorage
{
    [Token(Token = "0x2003674")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x40116F2")]
        [FieldOffset(Offset = "0x10")]
        public DialogLineTemplate line;

        [Token(Token = "0x40116F3")]
        [FieldOffset(Offset = "0x18")]
        public DialogPlayerView _003C_003E4__this;

        [Token(Token = "0x6014DD0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DD0 token=0x6014DD0 RVA=0x6C2000");
        }

        [Token(Token = "0x6014DD1")]
        [Address(RVA = "0x1427620", Offset = "0x1426020", VA = "0x181427620")]
        internal void _003CRedraw_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DD1 token=0x6014DD1 RVA=0x1427620");
        }
    }

    [Token(Token = "0x40116E4")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    [UsedImplicitly]
    private RectTransform _linesContainer;

    [Token(Token = "0x40116E5")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    [UsedImplicitly]
    private DialogPlayerLineView _lineTemplate;

    [Token(Token = "0x40116E6")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    [UsedImplicitly]
    private Button _closeButton;

    [Token(Token = "0x40116E7")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    [UsedImplicitly]
    private Button _resetTagsButton;

    [Token(Token = "0x40116E8")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    [UsedImplicitly]
    private Button _fromStartButton;

    [Token(Token = "0x40116E9")]
    [FieldOffset(Offset = "0x98")]
    private TraderDialogTemplate _dialog;

    [Token(Token = "0x40116EA")]
    [FieldOffset(Offset = "0xA0")]
    private readonly Dictionary<MongoID, int> _storage;

    [Token(Token = "0x40116EB")]
    [FieldOffset(Offset = "0xA8")]
    private readonly Dictionary<DialogLineTemplate, DialogPlayerLineView> _lines;

    [Token(Token = "0x40116EC")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private Action<bool> m_OnBlockDialog;

    [Token(Token = "0x40116ED")]
    [FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private ETraderServiceType SelectedServiceType__BackingField;

    [Token(Token = "0x40116EE")]
    [FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private string SelectedSubServiceId__BackingField;

    [Token(Token = "0x40116EF")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private int SelectedRandomGroup__BackingField;

    [Token(Token = "0x40116F0")]
    [FieldOffset(Offset = "0xD0")]
    private readonly Dictionary<MongoID, int> _randomVariables;

    [Token(Token = "0x40116F1")]
    [FieldOffset(Offset = "0xD8")]
    private readonly Dictionary<int, int> _randomGroupValues;

    [Token(Token = "0x170036BB")]
    private Profile EFT_002EDialogs_002EIDialogContext_002EProfile
    {
        [Token(Token = "0x6014DBA")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "21")]
        get
        {
            // Reimplemented token=0x06014DBA nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170036BC")]
    private Dictionary<MongoID, Profile.TraderInfo> EFT_002EDialogs_002EIDialogContext_002ETradersInfo
    {
        [Token(Token = "0x6014DBB")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "22")]
        get
        {
            // Reimplemented token=0x06014DBB nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170036BD")]
    private IReadOnlyDictionary<MongoID, TaskConditionCounter> EFT_002EDialogs_002EIDialogContext_002ETaskConditionCounters
    {
        [Token(Token = "0x6014DBC")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "23")]
        get
        {
            // Reimplemented token=0x06014DBC nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170036BE")]
    private IEnumerable<QuestStatusData> EFT_002EDialogs_002EIDialogContext_002EQuestsData
    {
        [Token(Token = "0x6014DBD")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "24")]
        get
        {
            // Reimplemented token=0x06014DBD nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170036BF")]
    private IReadOnlyDictionary<ETraderServiceType, GlobalConfiguration.ServiceData> EFT_002EDialogs_002EIDialogContext_002EServicesData
    {
        [Token(Token = "0x6014DBE")]
        [Address(RVA = "0x1426D60", Offset = "0x1425760", VA = "0x181426D60", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DBE token=0x6014DBE RVA=0x1426D60"); }
    }

    [Token(Token = "0x170036C0")]
    private QuestController EFT_002EDialogs_002EIDialogContext_002EQuestController
    {
        [Token(Token = "0x6014DBF")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "27")]
        get
        {
            // Reimplemented token=0x06014DBF nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170036C1")]
    private InventoryController EFT_002EDialogs_002EIDialogContext_002EInventoryController
    {
        [Token(Token = "0x6014DC0")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "28")]
        get
        {
            // Reimplemented token=0x06014DC0 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170036C2")]
    private Profile.TraderInfo EFT_002EDialogs_002EIDialogContext_002ETrader
    {
        [Token(Token = "0x6014DC1")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "29")]
        get
        {
            // Reimplemented token=0x06014DC1 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170036C3")]
    public ETraderServiceType SelectedServiceType
    {
        [Token(Token = "0x6014DC2")]
        [Address(RVA = "0x729970", Offset = "0x728370", VA = "0x180729970", Slot = "30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014DC2 nativeRVA=0x729970.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SelectedServiceType__BackingField;
        }
        [Token(Token = "0x6014DC3")]
        [Address(RVA = "0x729980", Offset = "0x728380", VA = "0x180729980")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06014DC3 nativeRVA=0x729980.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SelectedServiceType__BackingField = value;
        }
    }

    [Token(Token = "0x170036C4")]
    public string SelectedSubServiceId
    {
        [Token(Token = "0x6014DC4")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0", Slot = "31")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014DC4 nativeRVA=0x722CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SelectedSubServiceId__BackingField;
        }
        [Token(Token = "0x6014DC5")]
        [Address(RVA = "0x722CB0", Offset = "0x7216B0", VA = "0x180722CB0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DC5 token=0x6014DC5 RVA=0x722CB0"); }
    }

    [Token(Token = "0x170036C5")]
    public BaseTraderDialog CurrentDialog
    {
        [Token(Token = "0x6014DC6")]
        [Address(RVA = "0x1426DC0", Offset = "0x14257C0", VA = "0x181426DC0", Slot = "32")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DC6 token=0x6014DC6 RVA=0x1426DC0"); }
    }

    [Token(Token = "0x170036C6")]
    public int SelectedRandomGroup
    {
        [Token(Token = "0x6014DC8")]
        [Address(RVA = "0x7299F0", Offset = "0x7283F0", VA = "0x1807299F0", Slot = "34")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014DC8 nativeRVA=0x7299F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SelectedRandomGroup__BackingField;
        }
        [Token(Token = "0x6014DC9")]
        [Address(RVA = "0x729A00", Offset = "0x728400", VA = "0x180729A00", Slot = "35")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06014DC9 nativeRVA=0x729A00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SelectedRandomGroup__BackingField = value;
        }
    }

    [Token(Token = "0x14000423")]
    public event Action<bool> OnBlockDialog
    {
        [Token(Token = "0x6014DB8")]
        [Address(RVA = "0x1426B20", Offset = "0x1425520", VA = "0x181426B20", Slot = "19")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DB8 token=0x6014DB8 RVA=0x1426B20"); }
        [Token(Token = "0x6014DB9")]
        [Address(RVA = "0x1426C40", Offset = "0x1425640", VA = "0x181426C40", Slot = "20")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DB9 token=0x6014DB9 RVA=0x1426C40"); }
    }

    [Token(Token = "0x6014DB2")]
    [Address(RVA = "0x1425B60", Offset = "0x1424560", VA = "0x181425B60")]
    public void Show(TraderDialogTemplate dialog)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DB2 token=0x6014DB2 RVA=0x1425B60");
    }

    [Token(Token = "0x6014DB3")]
    [Address(RVA = "0x1425E70", Offset = "0x1424870", VA = "0x181425E70")]
    private void Redraw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DB3 token=0x6014DB3 RVA=0x1425E70");
    }

    [Token(Token = "0x6014DB4")]
    [Address(RVA = "0x1426360", Offset = "0x1424D60", VA = "0x181426360")]
    private void ResetVariablesHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DB4 token=0x6014DB4 RVA=0x1426360");
    }

    [Token(Token = "0x6014DB5")]
    [Address(RVA = "0x14263F0", Offset = "0x1424DF0", VA = "0x1814263F0")]
    private void GoToStartHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DB5 token=0x6014DB5 RVA=0x14263F0");
    }

    [Token(Token = "0x6014DB6")]
    [Address(RVA = "0x14264D0", Offset = "0x1424ED0", VA = "0x1814264D0")]
    private void LineClickHandler(DialogLineTemplate line)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DB6 token=0x6014DB6 RVA=0x14264D0");
    }

    [Token(Token = "0x6014DB7")]
    [Address(RVA = "0x1426790", Offset = "0x1425190", VA = "0x181426790")]
    private void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DB7 token=0x6014DB7 RVA=0x1426790");
    }

    [Token(Token = "0x6014DC7")]
    [Address(RVA = "0x1426E00", Offset = "0x1425800", VA = "0x181426E00", Slot = "33")]
    private void EFT_002EDialogs_002EIDialogContext_002ESelectSubService(DialogSelectSubServiceAction selectSubServiceAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DC7 token=0x6014DC7 RVA=0x1426E00");
    }

    [Token(Token = "0x6014DCA")]
    [Address(RVA = "0x1426360", Offset = "0x1424D60", VA = "0x181426360", Slot = "36")]
    public void ClearTempData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DCA token=0x6014DCA RVA=0x1426360");
    }

    [Token(Token = "0x6014DCB")]
    [Address(RVA = "0x1426E70", Offset = "0x1425870", VA = "0x181426E70", Slot = "38")]
    private int EFT_002EDialogs_002EISaveStateStorage_002EGetVariableValue(MongoID variableId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DCB token=0x6014DCB RVA=0x1426E70");
    }

    [Token(Token = "0x6014DCC")]
    [Address(RVA = "0x1426FE0", Offset = "0x14259E0", VA = "0x181426FE0")]
    private void SetVariableValue(DialogSetVariableAction.SaveStateData saveData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DCC token=0x6014DCC RVA=0x1426FE0");
    }

    [Token(Token = "0x6014DCD")]
    [Address(RVA = "0x1426FE0", Offset = "0x14259E0", VA = "0x181426FE0", Slot = "37")]
    private void EFT_002EDialogs_002EISaveStateStorage_002ESetVariableValue(DialogSetVariableAction.SaveStateData saveData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DCD token=0x6014DCD RVA=0x1426FE0");
    }

    [Token(Token = "0x6014DCE")]
    [Address(RVA = "0x1427080", Offset = "0x1425A80", VA = "0x181427080", Slot = "26")]
    private int EFT_002EDialogs_002EIDialogContext_002EGetRandomValue(RandomLineCondition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DCE token=0x6014DCE RVA=0x1427080");
    }

    [Token(Token = "0x6014DCF")]
    [Address(RVA = "0x1427330", Offset = "0x1425D30", VA = "0x181427330")]
    public DialogPlayerView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DCF token=0x6014DCF RVA=0x1427330");
    }
}
