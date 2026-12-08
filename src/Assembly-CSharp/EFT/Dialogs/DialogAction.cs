// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x200340B")]
[JsonObject(MemberSerialization.OptIn)]
[JsonConverter(typeof(DialogActionJsonConverter))]
public abstract class DialogAction
{
    [Token(Token = "0x200340C")]
    [JsonConverter(typeof(EnumConverter<EActionType>))]
    public enum EActionType
    {
        [Token(Token = "0x4010AB3")]
        [JsonEnumName("DiaryNote")]
        DiaryNote,

        [Token(Token = "0x4010AB4")]
        [JsonEnumName("AcceptQuest")]
        AcceptQuest,

        [Token(Token = "0x4010AB5")]
        [JsonEnumName("HandoverItem")]
        HandoverItem,

        [Token(Token = "0x4010AB6")]
        [JsonEnumName("FinishQuest")]
        FinishQuest,

        [Token(Token = "0x4010AB7")]
        [JsonEnumName("PurchaseService")]
        PurchaseService,

        [Token(Token = "0x4010AB8")]
        [JsonEnumName("SwitchQuestDialog")]
        EmbedQuestDialog,

        [Token(Token = "0x4010AB9")]
        [JsonEnumName("SetVariable")]
        SetVariable,

        [Token(Token = "0x4010ABA")]
        [JsonEnumName("SwitchDialog")]
        SwitchDialog,

        [Token(Token = "0x4010ABB")]
        [JsonEnumName("QuitAction")]
        QuitAction,

        [Token(Token = "0x4010ABC")]
        [JsonEnumName("TradingScreenAction")]
        TradingScreenAction,

        [Token(Token = "0x4010ABD")]
        [JsonEnumName("QuestsScreenAction")]
        QuestsScreenAction,

        [Token(Token = "0x4010ABE")]
        [JsonEnumName("SelectSubService")]
        SelectSubService,

        [Token(Token = "0x4010ABF")]
        [JsonEnumName("SelectQuest")]
        SelectQuest,

        [Token(Token = "0x4010AC0")]
        [JsonEnumName("PlayerReward")]
        PlayerReward,
    }

    [Token(Token = "0x4010AB0")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private MongoID Id__BackingField;

    [Token(Token = "0x4010AB1")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly bool Queued__BackingField;

    [Token(Token = "0x17003389")]
    [JsonProperty("id")]
    public MongoID Id
    {
        [Token(Token = "0x6013BE8")]
        [Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BE8 token=0x6013BE8 RVA=0x7FA000"); }
        [Token(Token = "0x6013BE9")]
        [Address(RVA = "0x7FA020", Offset = "0x7F8A20", VA = "0x1807FA020")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BE9 token=0x6013BE9 RVA=0x7FA020"); }
    }

    [Token(Token = "0x1700338A")]
    public virtual bool Queued
    {
        [Token(Token = "0x6013BEA")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013BEA nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Queued__BackingField;
        }
    }

    [Token(Token = "0x1700338B")]
    public virtual bool IsQuitAction
    {
        [Token(Token = "0x6013BEB")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "5")]
        get
        {
            // Reimplemented token=0x06013BEB nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700338C")]
    [JsonProperty("type")]
    public abstract EActionType Type
    {
        [Token(Token = "0x6013BEC")]
        get;
    }

    [Token(Token = "0x6013BED")]
    [Address(RVA = "0x1298A90", Offset = "0x1297490", VA = "0x181298A90")]
    protected DialogAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BED token=0x6013BED RVA=0x1298A90");
    }
}
