// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x20033ED")]
public sealed class TempDialogContext : IDialogContext, ISaveStateStorage
{
    [Token(Token = "0x4010A37")]
    [FieldOffset(Offset = "0x0")]
    private static readonly IReadOnlyDictionary<MongoID, int> _emptyDict;

    [Token(Token = "0x4010A38")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<bool> m_OnBlockDialog;

    [Token(Token = "0x4010A39")]
    [FieldOffset(Offset = "0x18")]
    private readonly IDialogContext _context;

    [Token(Token = "0x4010A3A")]
    [FieldOffset(Offset = "0x20")]
    private readonly Dictionary<MongoID, int> _localVariables;

    [Token(Token = "0x4010A3B")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<MongoID, int> _globalVariables;

    [Token(Token = "0x4010A3C")]
    [FieldOffset(Offset = "0x30")]
    private IReadOnlyDictionary<MongoID, int> _localSourceVariables;

    [Token(Token = "0x4010A3D")]
    [FieldOffset(Offset = "0x38")]
    private readonly IReadOnlyDictionary<MongoID, int> _globalSourceVariables;

    [Token(Token = "0x4010A3E")]
    [FieldOffset(Offset = "0x40")]
    private readonly Profile.TraderInfo _trader;

    [Token(Token = "0x4010A3F")]
    [FieldOffset(Offset = "0x48")]
    private ETraderServiceType _selectedServiceType;

    [Token(Token = "0x4010A40")]
    [FieldOffset(Offset = "0x50")]
    private string _selectedSubServiceId;

    [Token(Token = "0x4010A41")]
    [FieldOffset(Offset = "0x58")]
    private int _selectedRandomGroup;

    [Token(Token = "0x17003356")]
    private Profile EFT_002EDialogs_002EIDialogContext_002EProfile
    {
        [Token(Token = "0x6013B1D")]
        [Address(RVA = "0x128BDD0", Offset = "0x128A7D0", VA = "0x18128BDD0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B1D token=0x6013B1D RVA=0x128BDD0"); }
    }

    [Token(Token = "0x17003357")]
    private Dictionary<MongoID, Profile.TraderInfo> EFT_002EDialogs_002EIDialogContext_002ETradersInfo
    {
        [Token(Token = "0x6013B1E")]
        [Address(RVA = "0x128BE20", Offset = "0x128A820", VA = "0x18128BE20", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B1E token=0x6013B1E RVA=0x128BE20"); }
    }

    [Token(Token = "0x17003358")]
    private IReadOnlyDictionary<MongoID, TaskConditionCounter> EFT_002EDialogs_002EIDialogContext_002ETaskConditionCounters
    {
        [Token(Token = "0x6013B1F")]
        [Address(RVA = "0x128BE70", Offset = "0x128A870", VA = "0x18128BE70", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B1F token=0x6013B1F RVA=0x128BE70"); }
    }

    [Token(Token = "0x17003359")]
    private IEnumerable<QuestStatusData> EFT_002EDialogs_002EIDialogContext_002EQuestsData
    {
        [Token(Token = "0x6013B20")]
        [Address(RVA = "0x128BEC0", Offset = "0x128A8C0", VA = "0x18128BEC0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B20 token=0x6013B20 RVA=0x128BEC0"); }
    }

    [Token(Token = "0x1700335A")]
    private IReadOnlyDictionary<ETraderServiceType, GlobalConfiguration.ServiceData> EFT_002EDialogs_002EIDialogContext_002EServicesData
    {
        [Token(Token = "0x6013B21")]
        [Address(RVA = "0x128BF10", Offset = "0x128A910", VA = "0x18128BF10", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B21 token=0x6013B21 RVA=0x128BF10"); }
    }

    [Token(Token = "0x1700335B")]
    private QuestController EFT_002EDialogs_002EIDialogContext_002EQuestController
    {
        [Token(Token = "0x6013B22")]
        [Address(RVA = "0x128BF60", Offset = "0x128A960", VA = "0x18128BF60", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B22 token=0x6013B22 RVA=0x128BF60"); }
    }

    [Token(Token = "0x1700335C")]
    private InventoryController EFT_002EDialogs_002EIDialogContext_002EInventoryController
    {
        [Token(Token = "0x6013B23")]
        [Address(RVA = "0x128BFB0", Offset = "0x128A9B0", VA = "0x18128BFB0", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B23 token=0x6013B23 RVA=0x128BFB0"); }
    }

    [Token(Token = "0x1700335D")]
    private Profile.TraderInfo EFT_002EDialogs_002EIDialogContext_002ETrader
    {
        [Token(Token = "0x6013B24")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "14")]
        get
        {
            // Reimplemented token=0x06013B24 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._trader;
        }
    }

    [Token(Token = "0x1700335E")]
    private ETraderServiceType EFT_002EDialogs_002EIDialogContext_002ESelectedServiceType
    {
        [Token(Token = "0x6013B25")]
        [Address(RVA = "0xBE6A50", Offset = "0xBE5450", VA = "0x180BE6A50", Slot = "15")]
        get
        {
            // Reimplemented token=0x06013B25 nativeRVA=0xBE6A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._selectedServiceType;
        }
    }

    [Token(Token = "0x1700335F")]
    private string EFT_002EDialogs_002EIDialogContext_002ESelectedSubServiceId
    {
        [Token(Token = "0x6013B26")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "16")]
        get
        {
            // Reimplemented token=0x06013B26 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._selectedSubServiceId;
        }
    }

    [Token(Token = "0x17003360")]
    private BaseTraderDialog EFT_002EDialogs_002EIDialogContext_002ECurrentDialog
    {
        [Token(Token = "0x6013B27")]
        [Address(RVA = "0x128C000", Offset = "0x128AA00", VA = "0x18128C000", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B27 token=0x6013B27 RVA=0x128C000"); }
    }

    [Token(Token = "0x17003361")]
    private int EFT_002EDialogs_002EIDialogContext_002ESelectedRandomGroup
    {
        [Token(Token = "0x6013B2A")]
        [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470", Slot = "19")]
        get
        {
            // Reimplemented token=0x06013B2A nativeRVA=0xCB3470.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._selectedRandomGroup;
        }
        [Token(Token = "0x6013B2B")]
        [Address(RVA = "0xCC40B0", Offset = "0xCC2AB0", VA = "0x180CC40B0", Slot = "20")]
        set
        {
            // Reimplemented token=0x06013B2B nativeRVA=0xCC40B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._selectedRandomGroup = value;
        }
    }

    [Token(Token = "0x140003E3")]
    public event Action<bool> OnBlockDialog
    {
        [Token(Token = "0x6013B18")]
        [Address(RVA = "0x128B470", Offset = "0x1289E70", VA = "0x18128B470", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B18 token=0x6013B18 RVA=0x128B470"); }
        [Token(Token = "0x6013B19")]
        [Address(RVA = "0x128B580", Offset = "0x1289F80", VA = "0x18128B580", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B19 token=0x6013B19 RVA=0x128B580"); }
    }

    [Token(Token = "0x6013B1A")]
    [Address(RVA = "0x128B690", Offset = "0x128A090", VA = "0x18128B690")]
    public TempDialogContext(
        IDialogContext context,
        Profile.TraderInfo traderInfo,
        IReadOnlyDictionary<MongoID, int> localSourceVariables,
        IReadOnlyDictionary<MongoID, int> globalSourceVariables
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B1A token=0x6013B1A RVA=0x128B690");
    }

    [Token(Token = "0x6013B1B")]
    [Address(RVA = "0x128B9D0", Offset = "0x128A3D0", VA = "0x18128B9D0", Slot = "22")]
    private void EFT_002EDialogs_002EISaveStateStorage_002ESetVariableValue(DialogSetVariableAction.SaveStateData saveData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B1B token=0x6013B1B RVA=0x128B9D0");
    }

    [Token(Token = "0x6013B1C")]
    [Address(RVA = "0x128BAC0", Offset = "0x128A4C0", VA = "0x18128BAC0", Slot = "23")]
    private int EFT_002EDialogs_002EISaveStateStorage_002EGetVariableValue(MongoID variableId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B1C token=0x6013B1C RVA=0x128BAC0");
    }

    [Token(Token = "0x6013B28")]
    [Address(RVA = "0x905780", Offset = "0x904180", VA = "0x180905780", Slot = "11")]
    private int EFT_002EDialogs_002EIDialogContext_002EGetRandomValue(RandomLineCondition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B28 token=0x6013B28 RVA=0x905780");
    }

    [Token(Token = "0x6013B29")]
    [Address(RVA = "0x128C050", Offset = "0x128AA50", VA = "0x18128C050", Slot = "18")]
    private void EFT_002EDialogs_002EIDialogContext_002ESelectSubService(DialogSelectSubServiceAction selectSubServiceAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B29 token=0x6013B29 RVA=0x128C050");
    }

    [Token(Token = "0x6013B2C")]
    [Address(RVA = "0x128C0C0", Offset = "0x128AAC0", VA = "0x18128C0C0", Slot = "21")]
    private void EFT_002EDialogs_002EIDialogContext_002EClearTempData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B2C token=0x6013B2C RVA=0x128C0C0");
    }

    [Token(Token = "0x6013B2D")]
    [Address(RVA = "0x128C190", Offset = "0x128AB90", VA = "0x18128C190")]
    static TempDialogContext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B2D token=0x6013B2D RVA=0x128C190");
    }
}
