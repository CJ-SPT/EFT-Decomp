// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Dialogs;
using Il2CppDummyDll;

namespace ChatShared;

[Token(Token = "0x200108B")]
public sealed class DialogInvitationMessagesStorage
{
    [Token(Token = "0x200108C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x4006644")]
        [FieldOffset(Offset = "0x10")]
        public string questId;

        [Token(Token = "0x6006DE0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DE0 token=0x6006DE0 RVA=0x6C2000");
        }

        [Token(Token = "0x6006DE1")]
        [Address(RVA = "0x219CED0", Offset = "0x219B8D0", VA = "0x18219CED0")]
        internal bool _003CRemoveMessageDataByQuestId_003Eb__0(DialogInvitationMessageData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DE1 token=0x6006DE1 RVA=0x219CED0");
        }
    }

    [Token(Token = "0x200108D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x4006645")]
        [FieldOffset(Offset = "0x10")]
        public EDialogEntryPoint entryPoint;

        [Token(Token = "0x6006DE2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DE2 token=0x6006DE2 RVA=0x6C2000");
        }

        [Token(Token = "0x6006DE3")]
        [Address(RVA = "0x219CF10", Offset = "0x219B910", VA = "0x18219CF10")]
        internal bool _003CTraderHasDialogueWithStartMethod_003Eb__0(DialogInvitationMessageData messageData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DE3 token=0x6006DE3 RVA=0x219CF10");
        }
    }

    [Token(Token = "0x4006642")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Lazy<DialogInvitationMessagesStorage> _instance;

    [Token(Token = "0x4006643")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<string, List<DialogInvitationMessageData>> _traderDialogInvitationMessagesData;

    [Token(Token = "0x170010B6")]
    public static DialogInvitationMessagesStorage Instance
    {
        [Token(Token = "0x6006DD5")]
        [Address(RVA = "0x219BEB0", Offset = "0x219A8B0", VA = "0x18219BEB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DD5 token=0x6006DD5 RVA=0x219BEB0"); }
    }

    [Token(Token = "0x170010B7")]
    public bool HasAnyMessages
    {
        [Token(Token = "0x6006DD6")]
        [Address(RVA = "0x219BF30", Offset = "0x219A930", VA = "0x18219BF30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DD6 token=0x6006DD6 RVA=0x219BF30"); }
    }

    [Token(Token = "0x6006DD7")]
    [Address(RVA = "0x219BFD0", Offset = "0x219A9D0", VA = "0x18219BFD0")]
    public void AddMessageData(DialogInvitationMessageData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DD7 token=0x6006DD7 RVA=0x219BFD0");
    }

    [Token(Token = "0x6006DD8")]
    [Address(RVA = "0x219C200", Offset = "0x219AC00", VA = "0x18219C200")]
    public void RemoveMessageDataByQuestId(string traderId, string questId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DD8 token=0x6006DD8 RVA=0x219C200");
    }

    [Token(Token = "0x6006DD9")]
    [Address(RVA = "0x219C4D0", Offset = "0x219AED0", VA = "0x18219C4D0")]
    public bool TraderHasMessageData(string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DD9 token=0x6006DD9 RVA=0x219C4D0");
    }

    [Token(Token = "0x6006DDA")]
    [Address(RVA = "0x219C560", Offset = "0x219AF60", VA = "0x18219C560")]
    public bool TraderHasDialogueWithStartMethod(
        string traderId,
        EDialogEntryPoint entryPoint,
        out List<DialogInvitationMessageData> messageDataList
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DDA token=0x6006DDA RVA=0x219C560");
    }

    [Token(Token = "0x6006DDB")]
    [Address(RVA = "0x219C750", Offset = "0x219B150", VA = "0x18219C750")]
    public DialogInvitationMessageData? GetFirstInvitationWithStartMethod(EDialogEntryPoint entryPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DDB token=0x6006DDB RVA=0x219C750");
    }

    [Token(Token = "0x6006DDC")]
    [Address(RVA = "0x219CC50", Offset = "0x219B650", VA = "0x18219CC50")]
    public List<DialogInvitationMessageData> GetMessagesDataBySenderId(string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DDC token=0x6006DDC RVA=0x219CC50");
    }

    [Token(Token = "0x6006DDD")]
    [Address(RVA = "0x219CCC0", Offset = "0x219B6C0", VA = "0x18219CCC0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DDD token=0x6006DDD RVA=0x219CCC0");
    }

    [Token(Token = "0x6006DDE")]
    [Address(RVA = "0x219CD10", Offset = "0x219B710", VA = "0x18219CD10")]
    public DialogInvitationMessagesStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DDE token=0x6006DDE RVA=0x219CD10");
    }

    [Token(Token = "0x6006DDF")]
    [Address(RVA = "0x219CDD0", Offset = "0x219B7D0", VA = "0x18219CDD0")]
    static DialogInvitationMessagesStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DDF token=0x6006DDF RVA=0x219CDD0");
    }
}
