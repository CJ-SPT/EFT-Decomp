// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.AnimationSequencePlayer;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x2003434")]
[JsonObject(MemberSerialization.OptIn)]
public sealed class DialogLineTemplate
{
    [Token(Token = "0x2003435")]
    [JsonConverter(typeof(EnumConverter<ESaveStateType>))]
    public enum ESaveStateType
    {
        [Token(Token = "0x4010B17")]
        [JsonEnumName("Dialogue")]
        Dialog,

        [Token(Token = "0x4010B18")]
        [JsonEnumName("Session")]
        Session,

        [Token(Token = "0x4010B19")]
        [JsonEnumName("Profile")]
        Profile,
    }

    [Token(Token = "0x2003436")]
    [JsonConverter(typeof(EnumConverter<EDialogLineIconType>))]
    public enum EDialogLineIconType
    {
        [Token(Token = "0x4010B1B")]
        [JsonEnumName("QuestionMark")]
        QuestionMark,

        [Token(Token = "0x4010B1C")]
        [JsonEnumName("QuestIcon")]
        QuestIcon,

        [Token(Token = "0x4010B1D")]
        [JsonEnumName("Suitcase")]
        Suitcase,

        [Token(Token = "0x4010B1E")]
        [JsonEnumName("IndexFinger")]
        IndexFinger,

        [Token(Token = "0x4010B1F")]
        [JsonEnumName("CheckMark")]
        CheckMark,

        [Token(Token = "0x4010B20")]
        [JsonEnumName("OpenPalm")]
        OpenPalm,

        [Token(Token = "0x4010B21")]
        [JsonEnumName("BackArrow")]
        BackArrow,

        [Token(Token = "0x4010B22")]
        [JsonEnumName("ForwardArrow")]
        ForwardArrow,

        [Token(Token = "0x4010B23")]
        [JsonEnumName("QuitIcon")]
        QuitIcon,

        [Token(Token = "0x4010B24")]
        [JsonEnumName("DialogBubble")]
        DialogBubble,

        [Token(Token = "0x4010B25")]
        [JsonEnumName("ShoppingCart")]
        ShoppingCart,

        [Token(Token = "0x4010B26")]
        [JsonEnumName("ItemsTaxiService")]
        BtrItemsDeliveryService,

        [Token(Token = "0x4010B27")]
        [JsonEnumName("PlayerTaxiService")]
        PlayerTaxiService,

        [Token(Token = "0x4010B28")]
        [JsonEnumName("BtrBotCoverIcon")]
        BtrBotCoverIcon,

        [Token(Token = "0x4010B29")]
        [JsonEnumName("ZryachiyAidIcon")]
        ZryachiyAidIcon,

        [Token(Token = "0x4010B2A")]
        [JsonEnumName("ExUsecLoyaltyIcon")]
        ExUsecLoyaltyIcon,

        [Token(Token = "0x4010B2B")]
        [JsonEnumName("CultistsAidIcon")]
        CultistsAidIcon,

        [Token(Token = "0x4010B2C")]
        [JsonEnumName("ChapterAccidentalWitness")]
        ChapterAccidentalWitness,

        [Token(Token = "0x4010B2D")]
        [JsonEnumName("ChapterAlreadyHere")]
        ChapterAlreadyHere,

        [Token(Token = "0x4010B2E")]
        [JsonEnumName("ChapterBatya")]
        ChapterBatya,

        [Token(Token = "0x4010B2F")]
        [JsonEnumName("ChapterBlueFire")]
        ChapterBlueFire,

        [Token(Token = "0x4010B30")]
        [JsonEnumName("ChapterFallingSkies")]
        ChapterFallingSkies,

        [Token(Token = "0x4010B31")]
        [JsonEnumName("ChapterLabyrinth")]
        ChapterLabyrinth,

        [Token(Token = "0x4010B32")]
        [JsonEnumName("ChapterLadyHeart")]
        ChapterLadyHeart,

        [Token(Token = "0x4010B33")]
        [JsonEnumName("ChapterTicket")]
        ChapterTicket,

        [Token(Token = "0x4010B34")]
        [JsonEnumName("ChapterTour")]
        ChapterTour,

        [Token(Token = "0x4010B35")]
        [JsonEnumName("ChapterUnknown")]
        ChapterUnknown,
    }

    [Serializable]
    [Token(Token = "0x2003437")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4010B36")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4010B37")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<SubtitleParams, string> _003C_003E9__15_0;

        [Token(Token = "0x4010B38")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<string, bool> _003C_003E9__15_1;

        [Token(Token = "0x6013CE0")]
        [Address(RVA = "0x129F3D0", Offset = "0x129DDD0", VA = "0x18129F3D0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CE0 token=0x6013CE0 RVA=0x129F3D0");
        }

        [Token(Token = "0x6013CE1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CE1 token=0x6013CE1 RVA=0x6C2000");
        }

        [Token(Token = "0x6013CE2")]
        [Address(RVA = "0x129F470", Offset = "0x129DE70", VA = "0x18129F470")]
        internal string _003CGetLocalizedLineDescription_003Eb__15_0(SubtitleParams s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CE2 token=0x6013CE2 RVA=0x129F470");
        }

        [Token(Token = "0x6013CE3")]
        [Address(RVA = "0x129F510", Offset = "0x129DF10", VA = "0x18129F510")]
        internal bool _003CGetLocalizedLineDescription_003Eb__15_1(string s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CE3 token=0x6013CE3 RVA=0x129F510");
        }
    }

    [Token(Token = "0x4010B0E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [JsonProperty("Id")]
    public readonly MongoID Id;

    [Token(Token = "0x4010B0F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [JsonProperty("TraderId")]
    public readonly MongoID? TraderId;

    [Token(Token = "0x4010B10")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [JsonProperty("DialogSide")]
    public readonly EDialogSide DialogSide;

    [Token(Token = "0x4010B11")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [JsonProperty("AnimationData")]
    public CombinedAnimationData AnimationData;

    [Token(Token = "0x4010B12")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [JsonProperty("Actions")]
    public readonly IReadOnlyList<DialogAction> Actions;

    [Token(Token = "0x4010B13")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [JsonProperty("Trigger")]
    public readonly DialogMainConditionGroup Trigger;

    [Token(Token = "0x4010B14")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [JsonProperty("IconType")]
    public readonly EDialogLineIconType IconType;

    [Token(Token = "0x4010B15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [JsonProperty("ConfirmationKey")]
    public readonly string ConfirmationKey;

    [Token(Token = "0x170033E6")]
    public string DescriptionLocalized
    {
        [Token(Token = "0x6013CDE")]
        [Address(RVA = "0x129F0A0", Offset = "0x129DAA0", VA = "0x18129F0A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CDE token=0x6013CDE RVA=0x129F0A0"); }
    }

    [Token(Token = "0x6013CDB")]
    [Address(RVA = "0x129EC50", Offset = "0x129D650", VA = "0x18129EC50")]
    public DialogLineTemplate(
        MongoID id,
        EDialogSide dialogSide,
        [Optional] [DefaultParameterValue(0)] EDialogLineIconType iconType,
        [Optional] DialogMainConditionGroup trigger,
        [Optional] IReadOnlyList<DialogAction> actions,
        [Optional] CombinedAnimationData animationData
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CDB token=0x6013CDB RVA=0x129EC50");
    }

    [Token(Token = "0x6013CDC")]
    [Address(RVA = "0x129EDD0", Offset = "0x129D7D0", VA = "0x18129EDD0")]
    public DialogLineTemplate(BackendDialogNodeData data, DialogMainConditionGroup trigger, IReadOnlyList<DialogAction> actions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CDC token=0x6013CDC RVA=0x129EDD0");
    }

    [Token(Token = "0x6013CDD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    [JsonConstructor]
    private DialogLineTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CDD token=0x6013CDD RVA=0x6C2000");
    }

    [Token(Token = "0x6013CDF")]
    [Address(RVA = "0x129F0B0", Offset = "0x129DAB0", VA = "0x18129F0B0")]
    private string GetLocalizedLineDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CDF token=0x6013CDF RVA=0x129F0B0");
    }
}
