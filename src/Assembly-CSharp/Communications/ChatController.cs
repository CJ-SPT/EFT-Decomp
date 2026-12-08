// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using ChatShared;
using Comfort.Common;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace Communications;

[Token(Token = "0x2001061")]
[RequireComponent(typeof(ChatClient))]
internal sealed class ChatController : MonoBehaviour, IChatMember
{
    [Serializable]
    [Token(Token = "0x2001062")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40065B2")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40065B3")]
        [FieldOffset(Offset = "0x8")]
        public static Func<string, UpdatableChatMember> _003C_003E9__13_1;

        [Token(Token = "0x40065B4")]
        [FieldOffset(Offset = "0x10")]
        public static Func<ChatRoomMember, UpdatableChatMember> _003C_003E9__13_0;

        [Token(Token = "0x40065B5")]
        [FieldOffset(Offset = "0x18")]
        public static Func<UpdatableChatMember, bool> _003C_003E9__15_0;

        [Token(Token = "0x40065B6")]
        [FieldOffset(Offset = "0x20")]
        public static Func<UpdatableChatMember, bool> _003C_003E9__16_0;

        [Token(Token = "0x40065B7")]
        [FieldOffset(Offset = "0x28")]
        public static Func<UpdatableChatMember, bool> _003C_003E9__16_2;

        [Token(Token = "0x40065B8")]
        [FieldOffset(Offset = "0x30")]
        public static Func<UpdatableChatMember, bool> _003C_003E9__19_0;

        [Token(Token = "0x40065B9")]
        [FieldOffset(Offset = "0x38")]
        public static Func<UpdatableChatMember, bool> _003C_003E9__20_0;

        [Token(Token = "0x40065BA")]
        [FieldOffset(Offset = "0x40")]
        public static Func<UpdatableChatMember, bool> _003C_003E9__21_0;

        [Token(Token = "0x40065BB")]
        [FieldOffset(Offset = "0x48")]
        public static Action _003C_003E9__22_0;

        [Token(Token = "0x6006D5C")]
        [Address(RVA = "0x2197DD0", Offset = "0x21967D0", VA = "0x182197DD0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D5C token=0x6006D5C RVA=0x2197DD0");
        }

        [Token(Token = "0x6006D5D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D5D token=0x6006D5D RVA=0x6C2000");
        }

        [Token(Token = "0x6006D5E")]
        [Address(RVA = "0x2197E70", Offset = "0x2196870", VA = "0x182197E70")]
        internal UpdatableChatMember _003CCreateChatDialog_003Eb__13_0(ChatRoomMember info)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D5E token=0x6006D5E RVA=0x2197E70");
        }

        [Token(Token = "0x6006D5F")]
        [Address(RVA = "0x2198000", Offset = "0x2196A00", VA = "0x182198000")]
        internal UpdatableChatMember _003CCreateChatDialog_003Eb__13_1(string id)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D5F token=0x6006D5F RVA=0x2198000");
        }

        [Token(Token = "0x6006D60")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CChatShared_002EIChatMember_002EReceive_003Eb__15_0(UpdatableChatMember x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D60 token=0x6006D60 RVA=0x76A2A0");
        }

        [Token(Token = "0x6006D61")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CChatShared_002EIChatMember_002EReceiveReplay_003Eb__16_0(UpdatableChatMember x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D61 token=0x6006D61 RVA=0x76A2A0");
        }

        [Token(Token = "0x6006D62")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CChatShared_002EIChatMember_002EReceiveReplay_003Eb__16_2(UpdatableChatMember x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D62 token=0x6006D62 RVA=0x76A2A0");
        }

        [Token(Token = "0x6006D63")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CChatShared_002EIChatMember_002ERemove_003Eb__19_0(UpdatableChatMember x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D63 token=0x6006D63 RVA=0x76A2A0");
        }

        [Token(Token = "0x6006D64")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CChatShared_002EIChatMember_002ESetBanned_003Eb__20_0(UpdatableChatMember x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D64 token=0x6006D64 RVA=0x76A2A0");
        }

        [Token(Token = "0x6006D65")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CChatShared_002EIChatMember_002ESetUnbanned_003Eb__21_0(UpdatableChatMember x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D65 token=0x6006D65 RVA=0x76A2A0");
        }

        [Token(Token = "0x6006D66")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003COnDestroy_003Eb__22_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D66 token=0x6006D66 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001063")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass15_0
    {
        [Token(Token = "0x40065BC")]
        [FieldOffset(Offset = "0x10")]
        public Message message;

        [Token(Token = "0x6006D67")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass15_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D67 token=0x6006D67 RVA=0x6C2000");
        }

        [Token(Token = "0x6006D68")]
        [Address(RVA = "0x1395310", Offset = "0x1393D10", VA = "0x181395310")]
        internal bool _003CChatShared_002EIChatMember_002EReceive_003Eb__1(UpdatableChatMember member)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D68 token=0x6006D68 RVA=0x1395310");
        }
    }

    [Token(Token = "0x2001064")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass16_0
    {
        [Token(Token = "0x40065BD")]
        [FieldOffset(Offset = "0x10")]
        public Message replayMessage;

        [Token(Token = "0x40065BE")]
        [FieldOffset(Offset = "0x18")]
        public Message message;

        [Token(Token = "0x6006D69")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass16_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D69 token=0x6006D69 RVA=0x6C2000");
        }

        [Token(Token = "0x6006D6A")]
        [Address(RVA = "0x1395310", Offset = "0x1393D10", VA = "0x181395310")]
        internal bool _003CChatShared_002EIChatMember_002EReceiveReplay_003Eb__1(UpdatableChatMember member)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D6A token=0x6006D6A RVA=0x1395310");
        }

        [Token(Token = "0x6006D6B")]
        [Address(RVA = "0x2198060", Offset = "0x2196A60", VA = "0x182198060")]
        internal bool _003CChatShared_002EIChatMember_002EReceiveReplay_003Eb__3(UpdatableChatMember member)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D6B token=0x6006D6B RVA=0x2198060");
        }
    }

    [Token(Token = "0x2001065")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [Token(Token = "0x40065BF")]
        [FieldOffset(Offset = "0x10")]
        public ChatRoomMember member;

        [Token(Token = "0x6006D6C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D6C token=0x6006D6C RVA=0x6C2000");
        }

        [Token(Token = "0x6006D6D")]
        [Address(RVA = "0x21980D0", Offset = "0x2196AD0", VA = "0x1821980D0")]
        internal UpdatableChatMember _003CChatShared_002EIChatMember_002EAdd_003Eb__0(string id)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D6D token=0x6006D6D RVA=0x21980D0");
        }
    }

    [Token(Token = "0x2001066")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x40065C0")]
        [FieldOffset(Offset = "0x10")]
        public string[] members;

        [Token(Token = "0x6006D6E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D6E token=0x6006D6E RVA=0x6C2000");
        }

        [Token(Token = "0x6006D6F")]
        [Address(RVA = "0x2198150", Offset = "0x2196B50", VA = "0x182198150")]
        internal bool _003CChatShared_002EIChatMember_002ERemove_003Eb__1(UpdatableChatMember member)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D6F token=0x6006D6F RVA=0x2198150");
        }
    }

    [Token(Token = "0x2001067")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x40065C1")]
        [FieldOffset(Offset = "0x10")]
        public string memberId;

        [Token(Token = "0x6006D70")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D70 token=0x6006D70 RVA=0x6C2000");
        }

        [Token(Token = "0x6006D71")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CChatShared_002EIChatMember_002ESetBanned_003Eb__1(UpdatableChatMember x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D71 token=0x6006D71 RVA=0x966AF0");
        }
    }

    [Token(Token = "0x2001068")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass21_0
    {
        [Token(Token = "0x40065C2")]
        [FieldOffset(Offset = "0x10")]
        public string memberId;

        [Token(Token = "0x6006D72")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D72 token=0x6006D72 RVA=0x6C2000");
        }

        [Token(Token = "0x6006D73")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CChatShared_002EIChatMember_002ESetUnbanned_003Eb__1(UpdatableChatMember x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D73 token=0x6006D73 RVA=0x966AF0");
        }
    }

    [Token(Token = "0x40065AD")]
    [FieldOffset(Offset = "0x20")]
    private ChatClient _chatClient;

    [Token(Token = "0x40065AE")]
    [FieldOffset(Offset = "0x28")]
    private SocialNetwork _socialNetwork;

    [Token(Token = "0x40065AF")]
    [FieldOffset(Offset = "0x30")]
    private IChatHandle _chatHandle;

    [Token(Token = "0x40065B0")]
    [FieldOffset(Offset = "0x38")]
    private UpdatableChatDialogue _dialogue;

    [Token(Token = "0x40065B1")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private string ChatId__BackingField;

    [Token(Token = "0x170010AE")]
    public string ChatId
    {
        [Token(Token = "0x6006D4B")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006D4B nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ChatId__BackingField;
        }
        [Token(Token = "0x6006D4C")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D4C token=0x6006D4C RVA=0x7397B0"); }
    }

    [Token(Token = "0x6006D4A")]
    [Address(RVA = "0x2195390", Offset = "0x2193D90", VA = "0x182195390")]
    public static ChatController Create(ChatClient chatClient)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D4A token=0x6006D4A RVA=0x2195390");
    }

    [Token(Token = "0x6006D4D")]
    [Address(RVA = "0x2195440", Offset = "0x2193E40", VA = "0x182195440")]
    public void SessionStart(SocialNetwork socialNetwork)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D4D token=0x6006D4D RVA=0x2195440");
    }

    [Token(Token = "0x6006D4E")]
    [Address(RVA = "0x2195620", Offset = "0x2194020", VA = "0x182195620")]
    public void SessionRestart(string chatId, string ip, int port)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D4E token=0x6006D4E RVA=0x2195620");
    }

    [Token(Token = "0x6006D4F")]
    [Address(RVA = "0x21956B0", Offset = "0x21940B0", VA = "0x1821956B0")]
    public void SessionStop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D4F token=0x6006D4F RVA=0x21956B0");
    }

    [Token(Token = "0x6006D50")]
    [Address(RVA = "0x2195850", Offset = "0x2194250", VA = "0x182195850")]
    private void StartCallback(Result<IChatHandle, ChatInfo> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D50 token=0x6006D50 RVA=0x2195850");
    }

    [Token(Token = "0x6006D51")]
    [Address(RVA = "0x2195A00", Offset = "0x2194400", VA = "0x182195A00")]
    private void CreateChatDialog(Result<IChatHandle, ChatInfo> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D51 token=0x6006D51 RVA=0x2195A00");
    }

    [Token(Token = "0x6006D52")]
    [Address(RVA = "0x2196250", Offset = "0x2194C50", VA = "0x182196250")]
    private void Send(DialogueChatMessage message, DialogueChatMessage replayToMessage, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D52 token=0x6006D52 RVA=0x2196250");
    }

    [Token(Token = "0x6006D53")]
    [Address(RVA = "0x2196350", Offset = "0x2194D50", VA = "0x182196350", Slot = "4")]
    private void ChatShared_002EIChatMember_002EReceive(Message message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D53 token=0x6006D53 RVA=0x2196350");
    }

    [Token(Token = "0x6006D54")]
    [Address(RVA = "0x2196780", Offset = "0x2195180", VA = "0x182196780", Slot = "5")]
    private void ChatShared_002EIChatMember_002EReceiveReplay(Message message, Message replayMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D54 token=0x6006D54 RVA=0x2196780");
    }

    [Token(Token = "0x6006D55")]
    [Address(RVA = "0x2196F50", Offset = "0x2195950", VA = "0x182196F50", Slot = "10")]
    private void ChatShared_002EIChatMember_002EDrop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D55 token=0x6006D55 RVA=0x2196F50");
    }

    [Token(Token = "0x6006D56")]
    [Address(RVA = "0x2196F60", Offset = "0x2195960", VA = "0x182196F60", Slot = "6")]
    private void ChatShared_002EIChatMember_002EAdd(ChatRoomMember[] members)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D56 token=0x6006D56 RVA=0x2196F60");
    }

    [Token(Token = "0x6006D57")]
    [Address(RVA = "0x2197360", Offset = "0x2195D60", VA = "0x182197360", Slot = "7")]
    private void ChatShared_002EIChatMember_002ERemove(string[] members)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D57 token=0x6006D57 RVA=0x2197360");
    }

    [Token(Token = "0x6006D58")]
    [Address(RVA = "0x21976B0", Offset = "0x21960B0", VA = "0x1821976B0", Slot = "8")]
    private void ChatShared_002EIChatMember_002ESetBanned(string memberId, DateTime toDateTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D58 token=0x6006D58 RVA=0x21976B0");
    }

    [Token(Token = "0x6006D59")]
    [Address(RVA = "0x2197950", Offset = "0x2196350", VA = "0x182197950", Slot = "9")]
    private void ChatShared_002EIChatMember_002ESetUnbanned(string memberId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D59 token=0x6006D59 RVA=0x2197950");
    }

    [Token(Token = "0x6006D5A")]
    [Address(RVA = "0x2197BE0", Offset = "0x21965E0", VA = "0x182197BE0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D5A token=0x6006D5A RVA=0x2197BE0");
    }

    [Token(Token = "0x6006D5B")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ChatController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D5B token=0x6006D5B RVA=0x6C3700");
    }
}
