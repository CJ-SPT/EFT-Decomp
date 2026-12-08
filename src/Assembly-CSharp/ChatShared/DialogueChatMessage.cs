// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Diz.Binding;
using EFT.Communications;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace ChatShared;

[Token(Token = "0x2001091")]
public sealed class DialogueChatMessage : IUpdatable<DialogueChatMessage>
{
    [Token(Token = "0x2001092")]
    public class ChatMessageParams
    {
        [Token(Token = "0x4006664")]
        [FieldOffset(Offset = "0x10")]
        public EMessageParamsAction Action;

        [Token(Token = "0x4006665")]
        [FieldOffset(Offset = "0x18")]
        public UpdatableChatMember Member;

        [Token(Token = "0x4006666")]
        [FieldOffset(Offset = "0x20")]
        public UpdatableChatMember[] Users;

        [Token(Token = "0x6006DF9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ChatMessageParams()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DF9 token=0x6006DF9 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2001093")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4006667")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4006668")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Item, bool> _003C_003E9__23_0;

        [Token(Token = "0x4006669")]
        [FieldOffset(Offset = "0x10")]
        public static Func<Item, bool> _003C_003E9__25_0;

        [Token(Token = "0x400666A")]
        [FieldOffset(Offset = "0x18")]
        public static Func<ProfileChangeEvent, bool> _003C_003E9__30_0;

        [Token(Token = "0x6006DFA")]
        [Address(RVA = "0x219F780", Offset = "0x219E180", VA = "0x18219F780")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DFA token=0x6006DFA RVA=0x219F780");
        }

        [Token(Token = "0x6006DFB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DFB token=0x6006DFB RVA=0x6C2000");
        }

        [Token(Token = "0x6006DFC")]
        [Address(RVA = "0x17391D0", Offset = "0x1737BD0", VA = "0x1817391D0")]
        internal bool _003Cget_AnyNonQuestItems_003Eb__23_0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DFC token=0x6006DFC RVA=0x17391D0");
        }

        [Token(Token = "0x6006DFD")]
        [Address(RVA = "0xC5DE20", Offset = "0xC5C820", VA = "0x180C5DE20")]
        internal bool _003Cget_AnyQuestItems_003Eb__25_0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DFD token=0x6006DFD RVA=0xC5DE20");
        }

        [Token(Token = "0x6006DFE")]
        [Address(RVA = "0x18ACF20", Offset = "0x18AB920", VA = "0x1818ACF20")]
        internal bool _003Cget_HasProfileEvents_003Eb__30_0(ProfileChangeEvent @event)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DFE token=0x6006DFE RVA=0x18ACF20");
        }

        [Token(Token = "0x6006DFF")]
        [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
        internal string _003C_002Ecctor_003Eb__47_0(ChatMessageSystemData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DFF token=0x6006DFF RVA=0x9381A0");
        }

        [Token(Token = "0x6006E00")]
        [Address(RVA = "0xAD7900", Offset = "0xAD6300", VA = "0x180AD7900")]
        internal string _003C_002Ecctor_003Eb__47_1(ChatMessageSystemData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E00 token=0x6006E00 RVA=0xAD7900");
        }

        [Token(Token = "0x6006E01")]
        [Address(RVA = "0x219F820", Offset = "0x219E220", VA = "0x18219F820")]
        internal string _003C_002Ecctor_003Eb__47_2(ChatMessageSystemData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E01 token=0x6006E01 RVA=0x219F820");
        }

        [Token(Token = "0x6006E02")]
        [Address(RVA = "0x9C74B0", Offset = "0x9C5EB0", VA = "0x1809C74B0")]
        internal string _003C_002Ecctor_003Eb__47_3(ChatMessageSystemData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E02 token=0x6006E02 RVA=0x9C74B0");
        }

        [Token(Token = "0x6006E03")]
        [Address(RVA = "0x219F8A0", Offset = "0x219E2A0", VA = "0x18219F8A0")]
        internal string _003C_002Ecctor_003Eb__47_4(ChatMessageSystemData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E03 token=0x6006E03 RVA=0x219F8A0");
        }

        [Token(Token = "0x6006E04")]
        [Address(RVA = "0x219F960", Offset = "0x219E360", VA = "0x18219F960")]
        internal string _003C_002Ecctor_003Eb__47_5(ChatMessageSystemData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E04 token=0x6006E04 RVA=0x219F960");
        }
    }

    [Token(Token = "0x2001094")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass39_0
    {
        [Token(Token = "0x400666B")]
        [FieldOffset(Offset = "0x10")]
        public ChatMessageSystemData data;

        [Token(Token = "0x6006E05")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass39_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E05 token=0x6006E05 RVA=0x6C2000");
        }

        [Token(Token = "0x6006E06")]
        [Address(RVA = "0x219F9D0", Offset = "0x219E3D0", VA = "0x18219F9D0")]
        internal string _003CResolveTags_003Eb__0(Match match)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E06 token=0x6006E06 RVA=0x219F9D0");
        }
    }

    [Token(Token = "0x4006650")]
    public const string RICH_TEXT_TAG = "<.*?>";

    [Token(Token = "0x4006651")]
    private const string LINK_COLOR = "#4db1d0";

    [Token(Token = "0x4006652")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Regex _tagsRegex;

    [Token(Token = "0x4006653")]
    [FieldOffset(Offset = "0x8")]
    private static readonly IReadOnlyDictionary<string, Func<ChatMessageSystemData, string>> _tagValues;

    [Token(Token = "0x4006654")]
    [FieldOffset(Offset = "0x10")]
    public string _id;

    [Token(Token = "0x4006655")]
    [FieldOffset(Offset = "0x18")]
    public string templateId;

    [Token(Token = "0x4006656")]
    [FieldOffset(Offset = "0x20")]
    public ChatMessageSystemData systemData;

    [Token(Token = "0x4006657")]
    [FieldOffset(Offset = "0x28")]
    public EMessageType Type;

    [Token(Token = "0x4006658")]
    [FieldOffset(Offset = "0x30")]
    public string Text;

    [Token(Token = "0x4006659")]
    [FieldOffset(Offset = "0x38")]
    public DateTime LocalDateTime;

    [Token(Token = "0x400665A")]
    [FieldOffset(Offset = "0x40")]
    public DateTime UtcDateTime;

    [Token(Token = "0x400665B")]
    [FieldOffset(Offset = "0x48")]
    public UpdatableChatMember Member;

    [Token(Token = "0x400665C")]
    [FieldOffset(Offset = "0x50")]
    public DialogueChatMessage ReplyTo;

    [Token(Token = "0x400665D")]
    [FieldOffset(Offset = "0x58")]
    public ChatMessageParams Params;

    [Token(Token = "0x400665E")]
    [FieldOffset(Offset = "0x60")]
    public long MaxStorageTime;

    [Token(Token = "0x400665F")]
    [FieldOffset(Offset = "0x68")]
    public ChatMessageItems Items;

    [Token(Token = "0x4006660")]
    [FieldOffset(Offset = "0x70")]
    public ProfileChangeEvent[] ProfileChangeEvents;

    [Token(Token = "0x4006661")]
    [FieldOffset(Offset = "0x78")]
    public bool HasRewards;

    [Token(Token = "0x4006662")]
    [FieldOffset(Offset = "0x79")]
    public bool IsFirstMessageOfTheDate;

    [NonSerialized]
    [Token(Token = "0x4006663")]
    [FieldOffset(Offset = "0x80")]
    public BindableEvent UpdateRewardStatus;

    [Token(Token = "0x170010B8")]
    public bool AnyItems
    {
        [Token(Token = "0x6006DE6")]
        [Address(RVA = "0x219D000", Offset = "0x219BA00", VA = "0x18219D000")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DE6 token=0x6006DE6 RVA=0x219D000"); }
    }

    [Token(Token = "0x170010B9")]
    public bool AnyNonQuestItems
    {
        [Token(Token = "0x6006DE7")]
        [Address(RVA = "0x219D090", Offset = "0x219BA90", VA = "0x18219D090")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DE7 token=0x6006DE7 RVA=0x219D090"); }
    }

    [Token(Token = "0x170010BA")]
    public bool AnyQuestItems
    {
        [Token(Token = "0x6006DE8")]
        [Address(RVA = "0x219D250", Offset = "0x219BC50", VA = "0x18219D250")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DE8 token=0x6006DE8 RVA=0x219D250"); }
    }

    [Token(Token = "0x170010BB")]
    public DateTime ExpirationTime
    {
        [Token(Token = "0x6006DE9")]
        [Address(RVA = "0x219D410", Offset = "0x219BE10", VA = "0x18219D410")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DE9 token=0x6006DE9 RVA=0x219D410"); }
    }

    [Token(Token = "0x170010BC")]
    public bool HasProfileEvents
    {
        [Token(Token = "0x6006DEA")]
        [Address(RVA = "0x219D4C0", Offset = "0x219BEC0", VA = "0x18219D4C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DEA token=0x6006DEA RVA=0x219D4C0"); }
    }

    [Token(Token = "0x170010BD")]
    public bool DisplayRewardStatus
    {
        [Token(Token = "0x6006DEB")]
        [Address(RVA = "0x219D6B0", Offset = "0x219C0B0", VA = "0x18219D6B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DEB token=0x6006DEB RVA=0x219D6B0"); }
    }

    [Token(Token = "0x170010BE")]
    public string SystemText
    {
        [Token(Token = "0x6006DEC")]
        [Address(RVA = "0x219D800", Offset = "0x219C200", VA = "0x18219D800")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DEC token=0x6006DEC RVA=0x219D800"); }
    }

    [Token(Token = "0x170010BF")]
    public bool ParseLocalizationForMessage
    {
        [Token(Token = "0x6006DED")]
        [Address(RVA = "0x219D990", Offset = "0x219C390", VA = "0x18219D990")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DED token=0x6006DED RVA=0x219D990"); }
    }

    [Token(Token = "0x6006DEE")]
    [Address(RVA = "0x219D9E0", Offset = "0x219C3E0", VA = "0x18219D9E0")]
    public string ParsedText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DEE token=0x6006DEE RVA=0x219D9E0");
    }

    [Token(Token = "0x6006DEF")]
    [Address(RVA = "0x219DA00", Offset = "0x219C400", VA = "0x18219DA00")]
    public string ParsedText(string startingValue, EViewRule viewRule)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DEF token=0x6006DEF RVA=0x219DA00");
    }

    [Token(Token = "0x6006DF0")]
    [Address(RVA = "0x219E220", Offset = "0x219CC20", VA = "0x18219E220")]
    private static string ResolveTags(string text, ChatMessageSystemData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DF0 token=0x6006DF0 RVA=0x219E220");
    }

    [Token(Token = "0x6006DF1")]
    [Address(RVA = "0x219E410", Offset = "0x219CE10", VA = "0x18219E410")]
    private static string ShortLink(string color, string link)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DF1 token=0x6006DF1 RVA=0x219E410");
    }

    [Token(Token = "0x6006DF2")]
    [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0", Slot = "4")]
    public bool Compare(DialogueChatMessage other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DF2 token=0x6006DF2 RVA=0x966AF0");
    }

    [Token(Token = "0x6006DF3")]
    [Address(RVA = "0x219E560", Offset = "0x219CF60", VA = "0x18219E560")]
    public static DialogueChatMessage FindOrCreate(string id, Func<DialogueChatMessage> constructor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DF3 token=0x6006DF3 RVA=0x219E560");
    }

    [Token(Token = "0x6006DF4")]
    [Address(RVA = "0x219E6E0", Offset = "0x219D0E0", VA = "0x18219E6E0", Slot = "5")]
    public void UpdateFromAnotherItem(DialogueChatMessage other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DF4 token=0x6006DF4 RVA=0x219E6E0");
    }

    [Token(Token = "0x6006DF5")]
    [Address(RVA = "0x219EC80", Offset = "0x219D680", VA = "0x18219EC80")]
    public DialogueChatMessage ToSystemMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DF5 token=0x6006DF5 RVA=0x219EC80");
    }

    [Token(Token = "0x6006DF6")]
    [Address(RVA = "0x219EF00", Offset = "0x219D900", VA = "0x18219EF00")]
    public DialogueChatMessage ToSystemMessageWithParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DF6 token=0x6006DF6 RVA=0x219EF00");
    }

    [Token(Token = "0x6006DF7")]
    [Address(RVA = "0x219F1A0", Offset = "0x219DBA0", VA = "0x18219F1A0")]
    public DialogueChatMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DF7 token=0x6006DF7 RVA=0x219F1A0");
    }

    [Token(Token = "0x6006DF8")]
    [Address(RVA = "0x219F230", Offset = "0x219DC30", VA = "0x18219F230")]
    static DialogueChatMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DF8 token=0x6006DF8 RVA=0x219F230");
    }
}
