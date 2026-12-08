// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using ChatShared;
using Comfort.Common;
using Diz.Binding;
using EFT.Communications;
using EFT.UI.Chat;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;

namespace EFT;

[Token(Token = "0x2001FF6")]
public class SocialNetwork
{
    [Token(Token = "0x2001FF7")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400BA2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<ProfileChangeEvent, ChatMessageProfileEvent> _003C0_003E__Create;
    }

    [Serializable]
    [Token(Token = "0x2001FF8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400BA2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400BA30")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<string, UpdatableChatMember> _003C_003E9__108_0;

        [Token(Token = "0x400BA31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<string, UpdatableChatMember> _003C_003E9__108_1;

        [Token(Token = "0x400BA32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<UpdatableChatMember, bool> _003C_003E9__108_2;

        [Token(Token = "0x400BA33")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<string, UpdatableChatMember> _003C_003E9__108_5;

        [Token(Token = "0x400BA34")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<string, bool> _003C_003E9__108_6;

        [Token(Token = "0x400BA35")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<FriendsInvitation, UpdatableFriendsInvitation> _003C_003E9__108_3;

        [Token(Token = "0x400BA36")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<FriendsInvitation, UpdatableFriendsInvitation> _003C_003E9__108_4;

        [Token(Token = "0x400BA37")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public static Func<string, UpdatableChatMember> _003C_003E9__109_0;

        [Token(Token = "0x400BA38")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public static Func<string, UpdatableChatMember> _003C_003E9__109_1;

        [Token(Token = "0x400BA39")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public static Func<UpdatableChatMember, bool> _003C_003E9__109_2;

        [Token(Token = "0x400BA3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public static Func<string, UpdatableChatMember> _003C_003E9__109_5;

        [Token(Token = "0x400BA3B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public static Func<string, bool> _003C_003E9__109_6;

        [Token(Token = "0x400BA3C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public static Func<FriendsInvitation, UpdatableFriendsInvitation> _003C_003E9__109_3;

        [Token(Token = "0x400BA3D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public static Func<FriendsInvitation, UpdatableFriendsInvitation> _003C_003E9__109_4;

        [Token(Token = "0x400BA3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public static Func<UpdatableChatMember, bool> _003C_003E9__110_0;

        [Token(Token = "0x400BA3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public static Func<ChatRoomInformation, bool> _003C_003E9__122_0;

        [Token(Token = "0x400BA40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public static Callback<string> _003C_003E9__128_0;

        [Token(Token = "0x400BA41")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public static Func<UpdatableFriendsInvitation, UpdatableChatMember> _003C_003E9__133_0;

        [Token(Token = "0x400BA42")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        public static Callback<DateTime> _003C_003E9__138_0;

        [Token(Token = "0x400BA43")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        public static Callback _003C_003E9__139_0;

        [Token(Token = "0x400BA44")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        public static Func<UpdatableChatDialogue, bool> _003C_003E9__140_0;

        [Token(Token = "0x400BA45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        public static Func<UpdatableChatDialogue, bool> _003C_003E9__141_0;

        [Token(Token = "0x400BA46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
        public static Func<UpdatableChatMember, string> _003C_003E9__143_0;

        [Token(Token = "0x400BA47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
        public static Func<DialogueChatMessage, UpdatableChatMember> _003C_003E9__155_0;

        [Token(Token = "0x400BA48")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
        public static Func<UpdatableChatDialogue, string> _003C_003E9__157_0;

        [Token(Token = "0x400BA49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
        public static Func<DialogueChatMessage, bool> _003C_003E9__166_1;

        [Token(Token = "0x600CF33")]
        [Address(RVA = "0xB008F0", Offset = "0xAFF2F0", VA = "0x180B008F0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF33 token=0x600CF33 RVA=0xB008F0");
        }

        [Token(Token = "0x600CF34")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF34 token=0x600CF34 RVA=0x6C2000");
        }

        [Token(Token = "0x600CF35")]
        [Address(RVA = "0xB00990", Offset = "0xAFF390", VA = "0x180B00990")]
        internal UpdatableChatMember _003CInit_003Eb__108_0(string id)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF35 token=0x600CF35 RVA=0xB00990");
        }

        [Token(Token = "0x600CF36")]
        [Address(RVA = "0xB009F0", Offset = "0xAFF3F0", VA = "0x180B009F0")]
        internal UpdatableChatMember _003CInit_003Eb__108_1(string id)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF36 token=0x600CF36 RVA=0xB009F0");
        }

        [Token(Token = "0x600CF37")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CInit_003Eb__108_2(UpdatableChatMember x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF37 token=0x600CF37 RVA=0x76A2A0");
        }

        [Token(Token = "0x600CF38")]
        [Address(RVA = "0xB00A50", Offset = "0xAFF450", VA = "0x180B00A50")]
        internal UpdatableChatMember _003CInit_003Eb__108_5(string id)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF38 token=0x600CF38 RVA=0xB00A50");
        }

        [Token(Token = "0x600CF39")]
        [Address(RVA = "0xB00AB0", Offset = "0xAFF4B0", VA = "0x180B00AB0")]
        internal bool _003CInit_003Eb__108_6(string item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF39 token=0x600CF39 RVA=0xB00AB0");
        }

        [Token(Token = "0x600CF3A")]
        [Address(RVA = "0xB00B50", Offset = "0xAFF550", VA = "0x180B00B50")]
        internal UpdatableFriendsInvitation _003CInit_003Eb__108_3(FriendsInvitation x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF3A token=0x600CF3A RVA=0xB00B50");
        }

        [Token(Token = "0x600CF3B")]
        [Address(RVA = "0xB00BB0", Offset = "0xAFF5B0", VA = "0x180B00BB0")]
        internal UpdatableFriendsInvitation _003CInit_003Eb__108_4(FriendsInvitation x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF3B token=0x600CF3B RVA=0xB00BB0");
        }

        [Token(Token = "0x600CF3C")]
        [Address(RVA = "0xB00C10", Offset = "0xAFF610", VA = "0x180B00C10")]
        internal UpdatableChatMember _003CInit_003Eb__109_0(string id)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF3C token=0x600CF3C RVA=0xB00C10");
        }

        [Token(Token = "0x600CF3D")]
        [Address(RVA = "0xB00C70", Offset = "0xAFF670", VA = "0x180B00C70")]
        internal UpdatableChatMember _003CInit_003Eb__109_1(string id)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF3D token=0x600CF3D RVA=0xB00C70");
        }

        [Token(Token = "0x600CF3E")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CInit_003Eb__109_2(UpdatableChatMember x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF3E token=0x600CF3E RVA=0x76A2A0");
        }

        [Token(Token = "0x600CF3F")]
        [Address(RVA = "0xB00CD0", Offset = "0xAFF6D0", VA = "0x180B00CD0")]
        internal UpdatableChatMember _003CInit_003Eb__109_5(string id)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF3F token=0x600CF3F RVA=0xB00CD0");
        }

        [Token(Token = "0x600CF40")]
        [Address(RVA = "0xB00D30", Offset = "0xAFF730", VA = "0x180B00D30")]
        internal bool _003CInit_003Eb__109_6(string item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF40 token=0x600CF40 RVA=0xB00D30");
        }

        [Token(Token = "0x600CF41")]
        [Address(RVA = "0xB00DD0", Offset = "0xAFF7D0", VA = "0x180B00DD0")]
        internal UpdatableFriendsInvitation _003CInit_003Eb__109_3(FriendsInvitation x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF41 token=0x600CF41 RVA=0xB00DD0");
        }

        [Token(Token = "0x600CF42")]
        [Address(RVA = "0xB00E30", Offset = "0xAFF830", VA = "0x180B00E30")]
        internal UpdatableFriendsInvitation _003CInit_003Eb__109_4(FriendsInvitation x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF42 token=0x600CF42 RVA=0xB00E30");
        }

        [Token(Token = "0x600CF43")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CUpdateFriendsWithSteam_003Eb__110_0(UpdatableChatMember x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF43 token=0x600CF43 RVA=0x76A2A0");
        }

        [Token(Token = "0x600CF44")]
        [Address(RVA = "0xB00E90", Offset = "0xAFF890", VA = "0x180B00E90")]
        internal bool _003CUpdateDialogueList_003Eb__122_0(ChatRoomInformation x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF44 token=0x600CF44 RVA=0xB00E90");
        }

        [Token(Token = "0x600CF45")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CDeleteMessage_003Eb__128_0(Result<string> res)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF45 token=0x600CF45 RVA=0x6C2000");
        }

        [Token(Token = "0x600CF46")]
        [Address(RVA = "0x76A280", Offset = "0x768C80", VA = "0x18076A280")]
        internal UpdatableChatMember _003CAcceptAllFriendRequests_003Eb__133_0(UpdatableFriendsInvitation invitation)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF46 token=0x600CF46 RVA=0x76A280");
        }

        [Token(Token = "0x600CF47")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CBanPlayer_003Eb__138_0(Result<DateTime> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF47 token=0x600CF47 RVA=0x6C2000");
        }

        [Token(Token = "0x600CF48")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CUnbanPlayer_003Eb__139_0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF48 token=0x600CF48 RVA=0x6C2000");
        }

        [Token(Token = "0x600CF49")]
        [Address(RVA = "0xB00EB0", Offset = "0xAFF8B0", VA = "0x180B00EB0")]
        internal bool _003CSetBannedPlayerStatus_003Eb__140_0(UpdatableChatDialogue x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF49 token=0x600CF49 RVA=0xB00EB0");
        }

        [Token(Token = "0x600CF4A")]
        [Address(RVA = "0xB00EB0", Offset = "0xAFF8B0", VA = "0x180B00EB0")]
        internal bool _003CSetUnbannedPlayerStatus_003Eb__141_0(UpdatableChatDialogue x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF4A token=0x600CF4A RVA=0xB00EB0");
        }

        [Token(Token = "0x600CF4B")]
        [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
        internal string _003CInviteToDialogue_003Eb__143_0(UpdatableChatMember x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF4B token=0x600CF4B RVA=0x9381A0");
        }

        [Token(Token = "0x600CF4C")]
        [Address(RVA = "0xB00ED0", Offset = "0xAFF8D0", VA = "0x180B00ED0")]
        internal UpdatableChatMember _003CRemoveMessage_003Eb__155_0(DialogueChatMessage x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF4C token=0x600CF4C RVA=0xB00ED0");
        }

        [Token(Token = "0x600CF4D")]
        [Address(RVA = "0xB00EF0", Offset = "0xAFF8F0", VA = "0x180B00EF0")]
        internal string _003CReadDialogues_003Eb__157_0(UpdatableChatDialogue x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF4D token=0x600CF4D RVA=0xB00EF0");
        }

        [Token(Token = "0x600CF4E")]
        [Address(RVA = "0xB00F10", Offset = "0xAFF910", VA = "0x180B00F10")]
        internal bool _003CAllAttachmentsFromDialog_003Eb__166_1(DialogueChatMessage message)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF4E token=0x600CF4E RVA=0xB00F10");
        }
    }

    [Token(Token = "0x2001FF9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass116_0
    {
        [Token(Token = "0x400BA4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public NotificationAcceptedFriendsRequest _003CfriendsAccept_003E5__2;

        [Token(Token = "0x400BA4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public NotificationDeclinedFriendsRequest _003CfriendsDecline_003E5__3;

        [Token(Token = "0x400BA4C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public NotificationYouWasKickedFromDialogue _003CkickedFromGroup_003E5__4;

        [Token(Token = "0x600CF4F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass116_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF4F token=0x600CF4F RVA=0x6C2000");
        }

        [Token(Token = "0x600CF50")]
        [Address(RVA = "0xB00F30", Offset = "0xAFF930", VA = "0x180B00F30")]
        internal bool _003CNotificationReceived_003Eb__0(UpdatableFriendsInvitation x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF50 token=0x600CF50 RVA=0xB00F30");
        }

        [Token(Token = "0x600CF51")]
        [Address(RVA = "0xB00F60", Offset = "0xAFF960", VA = "0x180B00F60")]
        internal bool _003CNotificationReceived_003Eb__1(UpdatableFriendsInvitation x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF51 token=0x600CF51 RVA=0xB00F60");
        }

        [Token(Token = "0x600CF52")]
        [Address(RVA = "0xB00F90", Offset = "0xAFF990", VA = "0x180B00F90")]
        internal bool _003CNotificationReceived_003Eb__2(UpdatableChatDialogue x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF52 token=0x600CF52 RVA=0xB00F90");
        }
    }

    [Token(Token = "0x2001FFA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass118_0
    {
        [Token(Token = "0x400BA4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public NotificationFriendRequestCanceled friendRequestCanceled;

        [Token(Token = "0x600CF53")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass118_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF53 token=0x600CF53 RVA=0x6C2000");
        }

        [Token(Token = "0x600CF54")]
        [Address(RVA = "0xB01000", Offset = "0xAFFA00", VA = "0x180B01000")]
        internal bool _003CFriendRequestCanceled_003Eb__0(UpdatableFriendsInvitation x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF54 token=0x600CF54 RVA=0xB01000");
        }
    }

    [Token(Token = "0x2001FFB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass120_0
    {
        [Token(Token = "0x400BA4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string chatRoomId;

        [Token(Token = "0x600CF55")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass120_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF55 token=0x600CF55 RVA=0x6C2000");
        }

        [Token(Token = "0x600CF56")]
        [Address(RVA = "0xB01080", Offset = "0xAFFA80", VA = "0x180B01080")]
        internal bool _003CTryGetDialog_003Eb__0(UpdatableChatDialogue x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF56 token=0x600CF56 RVA=0xB01080");
        }
    }

    [Token(Token = "0x2001FFC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass125_0
    {
        [Token(Token = "0x400BA4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public DialogueChatMessage message;

        [Token(Token = "0x400BA50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action callback;

        [Token(Token = "0x600CF57")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass125_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF57 token=0x600CF57 RVA=0x6C2000");
        }

        [Token(Token = "0x600CF58")]
        [Address(RVA = "0xB010E0", Offset = "0xAFFAE0", VA = "0x180B010E0")]
        internal void _003CSendMessage_003Eb__0(Result<string> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF58 token=0x600CF58 RVA=0xB010E0");
        }
    }

    [Token(Token = "0x2001FFD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass130_0
    {
        [Token(Token = "0x400BA51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public UpdatableChatMember member;

        [Token(Token = "0x400BA52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public SocialNetwork _003C_003E4__this;

        [Token(Token = "0x400BA53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Callback callback;

        [Token(Token = "0x600CF59")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass130_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF59 token=0x600CF59 RVA=0x6C2000");
        }

        [Token(Token = "0x600CF5A")]
        [Address(RVA = "0xB011E0", Offset = "0xAFFBE0", VA = "0x180B011E0")]
        internal bool _003CSendFriendRequest_003Eb__0(UpdatableFriendsInvitation x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF5A token=0x600CF5A RVA=0xB011E0");
        }

        [Token(Token = "0x600CF5B")]
        [Address(RVA = "0xB01200", Offset = "0xAFFC00", VA = "0x180B01200")]
        internal bool _003CSendFriendRequest_003Eb__1(UpdatableFriendsInvitation x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF5B token=0x600CF5B RVA=0xB01200");
        }

        [Token(Token = "0x600CF5C")]
        [Address(RVA = "0xB01220", Offset = "0xAFFC20", VA = "0x180B01220")]
        internal void _003CSendFriendRequest_003Eb__2(Result<FriendsRequestResponse> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF5C token=0x600CF5C RVA=0xB01220");
        }
    }

    [Token(Token = "0x2001FFE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass131_0
    {
        [Token(Token = "0x400BA54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public UpdatableChatMember member;

        [Token(Token = "0x600CF5D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass131_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF5D token=0x600CF5D RVA=0x6C2000");
        }

        [Token(Token = "0x600CF5E")]
        [Address(RVA = "0xB01650", Offset = "0xB00050", VA = "0x180B01650")]
        internal bool _003CCancelFriendRequest_003Eb__0(UpdatableFriendsInvitation x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF5E token=0x600CF5E RVA=0xB01650");
        }
    }

    [Token(Token = "0x2001FFF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass132_0
    {
        [Token(Token = "0x400BA55")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public UpdatableFriendsInvitation invitation;

        [Token(Token = "0x400BA56")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public SocialNetwork _003C_003E4__this;

        [Token(Token = "0x400BA57")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public UpdatableFriendsInvitation request;

        [Token(Token = "0x400BA58")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action<UpdatableFriendsInvitation> callback;

        [Token(Token = "0x600CF5F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass132_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF5F token=0x600CF5F RVA=0x6C2000");
        }

        [Token(Token = "0x600CF60")]
        [Address(RVA = "0xA96F00", Offset = "0xA95900", VA = "0x180A96F00")]
        internal bool _003CAcceptFriendRequest_003Eb__0(UpdatableFriendsInvitation x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF60 token=0x600CF60 RVA=0xA96F00");
        }

        [Token(Token = "0x600CF61")]
        [Address(RVA = "0xB016C0", Offset = "0xB000C0", VA = "0x180B016C0")]
        internal void _003CAcceptFriendRequest_003Eb__1(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF61 token=0x600CF61 RVA=0xB016C0");
        }
    }

    [Token(Token = "0x2002000")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass134_0
    {
        [Token(Token = "0x400BA59")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public UpdatableFriendsInvitation invitation;

        [Token(Token = "0x600CF62")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass134_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF62 token=0x600CF62 RVA=0x6C2000");
        }

        [Token(Token = "0x600CF63")]
        [Address(RVA = "0xB01860", Offset = "0xB00260", VA = "0x180B01860")]
        internal bool _003CDeclineFriendRequest_003Eb__0(UpdatableFriendsInvitation x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF63 token=0x600CF63 RVA=0xB01860");
        }
    }

    [Token(Token = "0x2002001")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass146_0
    {
        [Token(Token = "0x400BA5A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public UpdatableChatDialogue dialogue;

        [Token(Token = "0x600CF64")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass146_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF64 token=0x600CF64 RVA=0x6C2000");
        }

        [Token(Token = "0x600CF65")]
        [Address(RVA = "0xB01860", Offset = "0xB00260", VA = "0x180B01860")]
        internal bool _003CLeaveDialogue_003Eb__0(UpdatableChatDialogue x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF65 token=0x600CF65 RVA=0xB01860");
        }
    }

    [Token(Token = "0x2002002")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass147_0
    {
        [Token(Token = "0x400BA5B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Action<ChatServerState[]> callback;

        [Token(Token = "0x600CF66")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass147_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF66 token=0x600CF66 RVA=0x6C2000");
        }

        [Token(Token = "0x600CF67")]
        [Address(RVA = "0xB01870", Offset = "0xB00270", VA = "0x180B01870")]
        internal void _003CGetChatServersList_003Eb__0(Result<ChatServerState[]> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF67 token=0x600CF67 RVA=0xB01870");
        }
    }

    [Token(Token = "0x2002003")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass149_0
    {
        [Token(Token = "0x400BA5C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SocialNetwork _003C_003E4__this;

        [Token(Token = "0x400BA5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action callback;

        [Token(Token = "0x600CF68")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass149_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF68 token=0x600CF68 RVA=0x6C2000");
        }

        [Token(Token = "0x600CF69")]
        [Address(RVA = "0xB018F0", Offset = "0xB002F0", VA = "0x180B018F0")]
        internal void _003CFindAccountByNickname_003Eb__0(Result<UpdatableChatMember[]> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF69 token=0x600CF69 RVA=0xB018F0");
        }
    }

    [Token(Token = "0x2002004")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass151_0
    {
        [Token(Token = "0x400BA5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public UpdatableChatMember member;

        [Token(Token = "0x400BA5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Func<UpdatableFriendsInvitation, bool> _003C_003E9__1;

        [Token(Token = "0x600CF6A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass151_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF6A token=0x600CF6A RVA=0x6C2000");
        }

        [Token(Token = "0x600CF6B")]
        [Address(RVA = "0xB01200", Offset = "0xAFFC00", VA = "0x180B01200")]
        internal bool _003CGetInvitationByProfile_003Eb__1(UpdatableFriendsInvitation item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF6B token=0x600CF6B RVA=0xB01200");
        }

        [Token(Token = "0x600CF6C")]
        [Address(RVA = "0xB011E0", Offset = "0xAFFBE0", VA = "0x180B011E0")]
        internal bool _003CGetInvitationByProfile_003Eb__0(UpdatableFriendsInvitation item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF6C token=0x600CF6C RVA=0xB011E0");
        }
    }

    [Token(Token = "0x2002005")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass153_0
    {
        [Token(Token = "0x400BA60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public UpdatableChatDialogue dialogue;

        [Token(Token = "0x400BA61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public SocialNetwork _003C_003E4__this;

        [Token(Token = "0x400BA62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public DialogueChatMessage message;

        [Token(Token = "0x600CF6D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass153_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF6D token=0x600CF6D RVA=0x6C2000");
        }

        [Token(Token = "0x600CF6E")]
        [Address(RVA = "0xB01AB0", Offset = "0xB004B0", VA = "0x180B01AB0")]
        internal void _003CDisplayMessage_003Eb__0(Result<ChatRoomInformation> arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF6E token=0x600CF6E RVA=0xB01AB0");
        }
    }

    [Token(Token = "0x2002006")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass155_0
    {
        [Token(Token = "0x400BA63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public DialogueChatMessage messageToDelete;

        [Token(Token = "0x600CF6F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass155_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF6F token=0x600CF6F RVA=0x6C2000");
        }

        [Token(Token = "0x600CF70")]
        [Address(RVA = "0xB01E00", Offset = "0xB00800", VA = "0x180B01E00")]
        internal bool _003CRemoveMessage_003Eb__1(UpdatableChatMember y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF70 token=0x600CF70 RVA=0xB01E00");
        }
    }

    [Token(Token = "0x2002007")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass157_0
    {
        [Token(Token = "0x400BA64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SocialNetwork _003C_003E4__this;

        [Token(Token = "0x400BA65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action callback;

        [Token(Token = "0x600CF71")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass157_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF71 token=0x600CF71 RVA=0x6C2000");
        }

        [Token(Token = "0x600CF72")]
        [Address(RVA = "0xB01E20", Offset = "0xB00820", VA = "0x180B01E20")]
        internal void _003CReadDialogues_003Eb__1(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF72 token=0x600CF72 RVA=0xB01E20");
        }
    }

    [Token(Token = "0x2002008")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass163_0
    {
        [Token(Token = "0x400BA66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public UpdatableChatMember member;

        [Token(Token = "0x600CF73")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass163_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF73 token=0x600CF73 RVA=0x6C2000");
        }

        [Token(Token = "0x600CF74")]
        [Address(RVA = "0xB01EB0", Offset = "0xB008B0", VA = "0x180B01EB0")]
        internal void _003CPinFriend_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF74 token=0x600CF74 RVA=0xB01EB0");
        }
    }

    [Token(Token = "0x2002009")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass164_0
    {
        [Token(Token = "0x400BA67")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public UpdatableChatMember member;

        [Token(Token = "0x600CF75")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass164_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF75 token=0x600CF75 RVA=0x6C2000");
        }

        [Token(Token = "0x600CF76")]
        [Address(RVA = "0xB01F50", Offset = "0xB00950", VA = "0x180B01F50")]
        internal void _003CUnpinFriend_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF76 token=0x600CF76 RVA=0xB01F50");
        }
    }

    [Token(Token = "0x200200A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass165_0
    {
        [Token(Token = "0x400BA68")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public UpdatableChatDialogue dialogue;

        [Token(Token = "0x600CF77")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass165_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF77 token=0x600CF77 RVA=0x6C2000");
        }

        [Token(Token = "0x600CF78")]
        [Address(RVA = "0xB01FF0", Offset = "0xB009F0", VA = "0x180B01FF0")]
        internal void _003CPinDialog_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF78 token=0x600CF78 RVA=0xB01FF0");
        }
    }

    [Token(Token = "0x200200B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass166_0
    {
        [Token(Token = "0x400BA69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SocialNetwork _003C_003E4__this;

        [Token(Token = "0x400BA6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string dialogId;

        [Token(Token = "0x400BA6B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action<DialogueChatMessage[]> callback;

        [Token(Token = "0x600CF79")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass166_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF79 token=0x600CF79 RVA=0x6C2000");
        }

        [Token(Token = "0x600CF7A")]
        [Address(RVA = "0xB02080", Offset = "0xB00A80", VA = "0x180B02080")]
        internal void _003CAllAttachmentsFromDialog_003Eb__0(Result<ChatMessagesList> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF7A token=0x600CF7A RVA=0xB02080");
        }
    }

    [Token(Token = "0x200200C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass167_0
    {
        [Token(Token = "0x400BA6C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public UpdatableChatDialogue dialogue;

        [Token(Token = "0x600CF7B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass167_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF7B token=0x600CF7B RVA=0x6C2000");
        }

        [Token(Token = "0x600CF7C")]
        [Address(RVA = "0xB023C0", Offset = "0xB00DC0", VA = "0x180B023C0")]
        internal void _003CUnpinDialog_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF7C token=0x600CF7C RVA=0xB023C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200200D")]
    [CompilerGenerated]
    private struct _003CAcceptAllFriendRequests_003Ed__133 : IAsyncStateMachine
    {
        [Token(Token = "0x400BA6D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BA6E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BA6F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SocialNetwork _003C_003E4__this;

        [Token(Token = "0x400BA70")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600CF7D")]
        [Address(RVA = "0xB02450", Offset = "0xB00E50", VA = "0x180B02450", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF7D token=0x600CF7D RVA=0xB02450");
        }

        [Token(Token = "0x600CF7E")]
        [Address(RVA = "0xB02B60", Offset = "0xB01560", VA = "0x180B02B60", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF7E token=0x600CF7E RVA=0xB02B60");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200200E")]
    [CompilerGenerated]
    private struct _003CCancelFriendRequest_003Ed__131 : IAsyncStateMachine
    {
        [Token(Token = "0x400BA71")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BA72")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BA73")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public UpdatableChatMember member;

        [Token(Token = "0x400BA74")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SocialNetwork _003C_003E4__this;

        [Token(Token = "0x400BA75")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private UpdatableFriendsInvitation _003CsentInvite_003E5__2;

        [Token(Token = "0x400BA76")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600CF7F")]
        [Address(RVA = "0xB02BC0", Offset = "0xB015C0", VA = "0x180B02BC0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF7F token=0x600CF7F RVA=0xB02BC0");
        }

        [Token(Token = "0x600CF80")]
        [Address(RVA = "0xB03140", Offset = "0xB01B40", VA = "0x180B03140", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF80 token=0x600CF80 RVA=0xB03140");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200200F")]
    [CompilerGenerated]
    private struct _003CDeleteDialog_003Ed__127 : IAsyncStateMachine
    {
        [Token(Token = "0x400BA77")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BA78")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BA79")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SocialNetwork _003C_003E4__this;

        [Token(Token = "0x400BA7A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public UpdatableChatDialogue dialogue;

        [Token(Token = "0x400BA7B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private bool _003CisSelected_003E5__2;

        [Token(Token = "0x400BA7C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x39")]
        private bool _003CisUnpinned_003E5__3;

        [Token(Token = "0x400BA7D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3A")]
        private bool _003CisPinned_003E5__4;

        [Token(Token = "0x400BA7E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private string _003CdialogueId_003E5__5;

        [Token(Token = "0x400BA7F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600CF81")]
        [Address(RVA = "0xB031A0", Offset = "0xB01BA0", VA = "0x180B031A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF81 token=0x600CF81 RVA=0xB031A0");
        }

        [Token(Token = "0x600CF82")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF82 token=0x600CF82 RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002010")]
    [CompilerGenerated]
    private struct _003CDeleteDialogMessages_003Ed__126 : IAsyncStateMachine
    {
        [Token(Token = "0x400BA80")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BA81")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BA82")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public UpdatableChatDialogue dialogue;

        [Token(Token = "0x400BA83")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public SocialNetwork _003C_003E4__this;

        [Token(Token = "0x400BA84")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private UpdatableChatDialogue _003CdeletingDialogueBackup_003E5__2;

        [Token(Token = "0x400BA85")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600CF83")]
        [Address(RVA = "0xB03790", Offset = "0xB02190", VA = "0x180B03790", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF83 token=0x600CF83 RVA=0xB03790");
        }

        [Token(Token = "0x600CF84")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF84 token=0x600CF84 RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002011")]
    [CompilerGenerated]
    private struct _003CInit_003Ed__109 : IAsyncStateMachine
    {
        [Token(Token = "0x400BA86")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BA87")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BA88")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SocialNetwork _003C_003E4__this;

        [Token(Token = "0x400BA89")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ISocial session;

        [Token(Token = "0x400BA8A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string matchingVersion;

        [Token(Token = "0x400BA8B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IDisposable _003C_003E7__wrap1;

        [Token(Token = "0x400BA8C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400BA8D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<Result<ChatContacts>> _003C_003Eu__2;

        [Token(Token = "0x600CF85")]
        [Address(RVA = "0xB03F80", Offset = "0xB02980", VA = "0x180B03F80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF85 token=0x600CF85 RVA=0xB03F80");
        }

        [Token(Token = "0x600CF86")]
        [Address(RVA = "0xB06010", Offset = "0xB04A10", VA = "0x180B06010", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF86 token=0x600CF86 RVA=0xB06010");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002012")]
    [CompilerGenerated]
    private struct _003CRedeemProfileRewards_003Ed__119 : IAsyncStateMachine
    {
        [Token(Token = "0x400BA8E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BA8F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400BA90")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IEnumerable<ProfileChangeEvent> rewards;

        [Token(Token = "0x400BA91")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SocialNetwork _003C_003E4__this;

        [Token(Token = "0x400BA92")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600CF87")]
        [Address(RVA = "0xB06070", Offset = "0xB04A70", VA = "0x180B06070", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF87 token=0x600CF87 RVA=0xB06070");
        }

        [Token(Token = "0x600CF88")]
        [Address(RVA = "0xB06570", Offset = "0xB04F70", VA = "0x180B06570", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF88 token=0x600CF88 RVA=0xB06570");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002013")]
    [CompilerGenerated]
    private struct _003CSyncSteamFriends_003Ed__115 : IAsyncStateMachine
    {
        [Token(Token = "0x400BA93")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BA94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400BA95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SocialNetwork _003C_003E4__this;

        [Token(Token = "0x400BA96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private IResult _003CoperationResult_003E5__2;

        [Token(Token = "0x400BA97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Result<SteamFriendsResponse>> _003C_003Eu__1;

        [Token(Token = "0x600CF89")]
        [Address(RVA = "0xB065E0", Offset = "0xB04FE0", VA = "0x180B065E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF89 token=0x600CF89 RVA=0xB065E0");
        }

        [Token(Token = "0x600CF8A")]
        [Address(RVA = "0xB06E80", Offset = "0xB05880", VA = "0x180B06E80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF8A token=0x600CF8A RVA=0xB06E80");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002014")]
    [CompilerGenerated]
    private struct _003CUpdateDialogueList_003Ed__123 : IAsyncStateMachine
    {
        [Token(Token = "0x400BA98")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BA99")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BA9A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SocialNetwork _003C_003E4__this;

        [Token(Token = "0x400BA9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<Result<ChatRoomInformation[]>> _003C_003Eu__1;

        [Token(Token = "0x600CF8B")]
        [Address(RVA = "0xB06EF0", Offset = "0xB058F0", VA = "0x180B06EF0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF8B token=0x600CF8B RVA=0xB06EF0");
        }

        [Token(Token = "0x600CF8C")]
        [Address(RVA = "0xB07280", Offset = "0xB05C80", VA = "0x180B07280", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF8C token=0x600CF8C RVA=0xB07280");
        }
    }

    [Token(Token = "0x400BA05")]
    public const int MAXIMUM_MESSAGES_RECEIVE_COUNT = 30;

    [Token(Token = "0x400BA06")]
    public const int MAXIMUM_DIALOGUES_RECEIVE_COUNT = 30;

    [Token(Token = "0x400BA07")]
    private const int MAXIMUM_LETTERS_IN_MESSAGE = 500;

    [Token(Token = "0x400BA08")]
    private const int MAXIMUM_MESSAGES_IN_DIALOG = 100;

    [Token(Token = "0x400BA09")]
    private const string SYSTEM_MEMBER_ID = "59e7125688a45068a6249071";

    [Token(Token = "0x400BA0A")]
    private const string TOO_MANY_REQUESTS_HEADER = "NetworkError/TooManyFriendRequestsHeader";

    [Token(Token = "0x400BA0B")]
    private const string TOO_MANY_REQUESTS_MESSAGE = "NetworkError/TooManyFriendRequestsMessage";

    [Token(Token = "0x400BA0C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private UpdatableBindableList<UpdatableChatDialogue> PinnedDialogues__BackingField;

    [Token(Token = "0x400BA0D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private UpdatableBindableList<UpdatableChatDialogue> UnpinnedDialogues__BackingField;

    [Token(Token = "0x400BA0E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private List<UpdatableChatDialogue> ReadDialoguesQueue__BackingField;

    [Token(Token = "0x400BA0F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private DialogueChatMessage ReplyToMessage__BackingField;

    [Token(Token = "0x400BA10")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private UpdatableChatDialogue SelectedDialogue__BackingField;

    [Token(Token = "0x400BA11")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private UpdatableChatMember PlayerMember__BackingField;

    [Token(Token = "0x400BA12")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private UpdatableChatMember SystemMember__BackingField;

    [Token(Token = "0x400BA13")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private ChatSendDelegate ChatSendDelegate__BackingField;

    [Token(Token = "0x400BA14")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private UpdatableBindableList<UpdatableChatMember> SearchedFriendsList__BackingField;

    [Token(Token = "0x400BA15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private UpdatableBindableList<UpdatableChatMember> FriendsList__BackingField;

    [Token(Token = "0x400BA16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private UpdatableBindableList<UpdatableChatMember> EftFriendsList__BackingField;

    [Token(Token = "0x400BA17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private UpdatableBindableList<UpdatableChatMember> SteamOnlyFriendsList__BackingField;

    [Token(Token = "0x400BA18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static UpdatableBindableList<UpdatableChatMember> IgnoringYouList__BackingField;

    [Token(Token = "0x400BA19")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private UpdatableBindableList<UpdatableFriendsInvitation> InputFriendsInvitations__BackingField;

    [Token(Token = "0x400BA1A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private UpdatableBindableList<UpdatableFriendsInvitation> OutputFriendsInvitations__BackingField;

    [Token(Token = "0x400BA1B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    public static bool MuteChatSounds;

    [Token(Token = "0x400BA1C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public static readonly Dictionary<string, UpdatableChatMember> AllMembers;

    [Token(Token = "0x400BA1D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public static readonly Dictionary<string, DialogueChatMessage> AllMessages;

    [NonSerialized]
    [Token(Token = "0x400BA1E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public readonly BindableEvent<KeyValuePair<UpdatableChatDialogue, DialogueChatMessage>> OnLastMessageUpdatedGlobal;

    [NonSerialized]
    [Token(Token = "0x400BA1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public readonly BindableEvent<UpdatableChatDialogue> OnDialogueSelectedGlobal;

    [Token(Token = "0x400BA20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private readonly List<UpdatableFriendsInvitation> _pendingInvitations;

    [Token(Token = "0x400BA21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private ISocial _session;

    [Token(Token = "0x400BA22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private string _matchingVersion;

    [Token(Token = "0x400BA23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private bool _sendingFriendsRequest;

    [Token(Token = "0x400BA24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA9")]
    private bool _chatScreenOpen;

    [Token(Token = "0x400BA25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private readonly Dictionary<string, DateTime> _nextFriendRequest;

    [Token(Token = "0x400BA26")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private DateTime _steamSyncReadyAt;

    [Token(Token = "0x400BA27")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private readonly HashSet<string> _allSteamFriendIds;

    [Token(Token = "0x400BA28")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private Action _eftFriendsUnsubscribe;

    [Token(Token = "0x400BA29")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private Action _steamFriendsUnsubscribe;

    [Token(Token = "0x400BA2A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private bool FullyRead__BackingField;

    [Token(Token = "0x400BA2B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD9")]
    [CompilerGenerated]
    private bool MessageListUpdating__BackingField;

    [Token(Token = "0x400BA2C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xDA")]
    [CompilerGenerated]
    private bool IsInitialized__BackingField;

    [Token(Token = "0x400BA2D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private Action m_InitializationFinishedEvent;

    [Token(Token = "0x17001DF8")]
    public IEnumerable<UpdatableChatDialogue> Dialogues
    {
        [Token(Token = "0x600CEC3")]
        [Address(RVA = "0xAF5150", Offset = "0xAF3B50", VA = "0x180AF5150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEC3 token=0x600CEC3 RVA=0xAF5150"); }
    }

    [Token(Token = "0x17001DF9")]
    public UpdatableBindableList<UpdatableChatDialogue> PinnedDialogues
    {
        [Token(Token = "0x600CEC4")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CEC4 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PinnedDialogues__BackingField;
        }
        [Token(Token = "0x600CEC5")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEC5 token=0x600CEC5 RVA=0x700780"); }
    }

    [Token(Token = "0x17001DFA")]
    public UpdatableBindableList<UpdatableChatDialogue> UnpinnedDialogues
    {
        [Token(Token = "0x600CEC6")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CEC6 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UnpinnedDialogues__BackingField;
        }
        [Token(Token = "0x600CEC7")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEC7 token=0x600CEC7 RVA=0x759C30"); }
    }

    [Token(Token = "0x17001DFB")]
    private List<UpdatableChatDialogue> ReadDialoguesQueue
    {
        [Token(Token = "0x600CEC8")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CEC8 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ReadDialoguesQueue__BackingField;
        }
        [Token(Token = "0x600CEC9")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEC9 token=0x600CEC9 RVA=0x710A20"); }
    }

    [Token(Token = "0x17001DFC")]
    public DialogueChatMessage ReplyToMessage
    {
        [Token(Token = "0x600CECA")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CECA nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ReplyToMessage__BackingField;
        }
        [Token(Token = "0x600CECB")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CECB token=0x600CECB RVA=0x7246B0"); }
    }

    [Token(Token = "0x17001DFD")]
    public UpdatableChatDialogue SelectedDialogue
    {
        [Token(Token = "0x600CECC")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CECC nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SelectedDialogue__BackingField;
        }
        [Token(Token = "0x600CECD")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CECD token=0x600CECD RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17001DFE")]
    public UpdatableChatMember PlayerMember
    {
        [Token(Token = "0x600CECE")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CECE nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerMember__BackingField;
        }
        [Token(Token = "0x600CECF")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CECF token=0x600CECF RVA=0x72C160"); }
    }

    [Token(Token = "0x17001DFF")]
    public UpdatableChatMember SystemMember
    {
        [Token(Token = "0x600CED0")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CED0 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SystemMember__BackingField;
        }
        [Token(Token = "0x600CED1")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CED1 token=0x600CED1 RVA=0x7397B0"); }
    }

    [Token(Token = "0x17001E00")]
    public ChatSendDelegate ChatSendDelegate
    {
        [Token(Token = "0x600CED2")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        private get
        {
            // Reimplemented token=0x0600CED2 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ChatSendDelegate__BackingField;
        }
        [Token(Token = "0x600CED3")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CED3 token=0x600CED3 RVA=0x718790"); }
    }

    [Token(Token = "0x17001E01")]
    public UpdatableBindableList<UpdatableChatMember> SearchedFriendsList
    {
        [Token(Token = "0x600CED4")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CED4 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SearchedFriendsList__BackingField;
        }
        [Token(Token = "0x600CED5")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CED5 token=0x600CED5 RVA=0x7226F0"); }
    }

    [Token(Token = "0x17001E02")]
    public UpdatableBindableList<UpdatableChatMember> FriendsList
    {
        [Token(Token = "0x600CED6")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CED6 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FriendsList__BackingField;
        }
        [Token(Token = "0x600CED7")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CED7 token=0x600CED7 RVA=0x722760"); }
    }

    [Token(Token = "0x17001E03")]
    public UpdatableBindableList<UpdatableChatMember> EftFriendsList
    {
        [Token(Token = "0x600CED8")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CED8 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EftFriendsList__BackingField;
        }
        [Token(Token = "0x600CED9")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CED9 token=0x600CED9 RVA=0x7227D0"); }
    }

    [Token(Token = "0x17001E04")]
    public UpdatableBindableList<UpdatableChatMember> SteamOnlyFriendsList
    {
        [Token(Token = "0x600CEDA")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CEDA nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SteamOnlyFriendsList__BackingField;
        }
        [Token(Token = "0x600CEDB")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEDB token=0x600CEDB RVA=0x722840"); }
    }

    [Token(Token = "0x17001E05")]
    public static UpdatableBindableList<UpdatableChatMember> IgnoringYouList
    {
        [Token(Token = "0x600CEDC")]
        [Address(RVA = "0xAF51A0", Offset = "0xAF3BA0", VA = "0x180AF51A0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEDC token=0x600CEDC RVA=0xAF51A0"); }
        [Token(Token = "0x600CEDD")]
        [Address(RVA = "0xAF5200", Offset = "0xAF3C00", VA = "0x180AF5200")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEDD token=0x600CEDD RVA=0xAF5200"); }
    }

    [Token(Token = "0x17001E06")]
    public UpdatableBindableList<UpdatableFriendsInvitation> InputFriendsInvitations
    {
        [Token(Token = "0x600CEDE")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CEDE nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InputFriendsInvitations__BackingField;
        }
        [Token(Token = "0x600CEDF")]
        [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEDF token=0x600CEDF RVA=0x7228A0"); }
    }

    [Token(Token = "0x17001E07")]
    public UpdatableBindableList<UpdatableFriendsInvitation> OutputFriendsInvitations
    {
        [Token(Token = "0x600CEE0")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CEE0 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OutputFriendsInvitations__BackingField;
        }
        [Token(Token = "0x600CEE1")]
        [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEE1 token=0x600CEE1 RVA=0x722910"); }
    }

    [Token(Token = "0x17001E08")]
    public bool FullyRead
    {
        [Token(Token = "0x600CEE2")]
        [Address(RVA = "0x7D7860", Offset = "0x7D6260", VA = "0x1807D7860")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CEE2 nativeRVA=0x7D7860.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FullyRead__BackingField;
        }
        [Token(Token = "0x600CEE3")]
        [Address(RVA = "0xAF52B0", Offset = "0xAF3CB0", VA = "0x180AF52B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600CEE3 nativeRVA=0xAF52B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.FullyRead__BackingField = value;
        }
    }

    [Token(Token = "0x17001E09")]
    public bool MessageListUpdating
    {
        [Token(Token = "0x600CEE4")]
        [Address(RVA = "0xAF52C0", Offset = "0xAF3CC0", VA = "0x180AF52C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CEE4 nativeRVA=0xAF52C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MessageListUpdating__BackingField;
        }
        [Token(Token = "0x600CEE5")]
        [Address(RVA = "0xAF52D0", Offset = "0xAF3CD0", VA = "0x180AF52D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600CEE5 nativeRVA=0xAF52D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MessageListUpdating__BackingField = value;
        }
    }

    [Token(Token = "0x17001E0A")]
    public bool ReportAvailable
    {
        [Token(Token = "0x600CEE6")]
        [Address(RVA = "0xAF52E0", Offset = "0xAF3CE0", VA = "0x180AF52E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEE6 token=0x600CEE6 RVA=0xAF52E0"); }
    }

    [Token(Token = "0x17001E0B")]
    private int SteamSyncCooldownSeconds
    {
        [Token(Token = "0x600CEE7")]
        [Address(RVA = "0xAF5340", Offset = "0xAF3D40", VA = "0x180AF5340")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEE7 token=0x600CEE7 RVA=0xAF5340"); }
    }

    [Token(Token = "0x17001E0C")]
    public bool IsSteamLinked
    {
        [Token(Token = "0x600CEE8")]
        [Address(RVA = "0xAF53B0", Offset = "0xAF3DB0", VA = "0x180AF53B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEE8 token=0x600CEE8 RVA=0xAF53B0"); }
    }

    [Token(Token = "0x17001E0D")]
    public bool IsInitialized
    {
        [Token(Token = "0x600CEE9")]
        [Address(RVA = "0xAF54A0", Offset = "0xAF3EA0", VA = "0x180AF54A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CEE9 nativeRVA=0xAF54A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInitialized__BackingField;
        }
        [Token(Token = "0x600CEEA")]
        [Address(RVA = "0xAF54B0", Offset = "0xAF3EB0", VA = "0x180AF54B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600CEEA nativeRVA=0xAF54B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInitialized__BackingField = value;
        }
    }

    [Token(Token = "0x14000264")]
    public event Action InitializationFinishedEvent
    {
        [Token(Token = "0x600CEEB")]
        [Address(RVA = "0xAF54C0", Offset = "0xAF3EC0", VA = "0x180AF54C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEEB token=0x600CEEB RVA=0xAF54C0"); }
        [Token(Token = "0x600CEEC")]
        [Address(RVA = "0xAF55C0", Offset = "0xAF3FC0", VA = "0x180AF55C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEEC token=0x600CEEC RVA=0xAF55C0"); }
    }

    [Token(Token = "0x600CEED")]
    [Address(RVA = "0xAF56C0", Offset = "0xAF40C0", VA = "0x180AF56C0")]
    public bool PlayerAlreadyReported(string aId, EReportType reportType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEED token=0x600CEED RVA=0xAF56C0");
    }

    [Token(Token = "0x600CEEE")]
    [Address(RVA = "0xAF5740", Offset = "0xAF4140", VA = "0x180AF5740")]
    public void ReportNickname(string playerId, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEEE token=0x600CEEE RVA=0xAF5740");
    }

    [Token(Token = "0x600CEEF")]
    [Address(RVA = "0xAF57C0", Offset = "0xAF41C0", VA = "0x180AF57C0")]
    private DialogueChatMessage SystemMessage(UpdatableChatMember member, EMessageParamsAction paramsAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEEF token=0x600CEEF RVA=0xAF57C0");
    }

    [Token(Token = "0x600CEF0")]
    [Address(RVA = "0xAF5AF0", Offset = "0xAF44F0", VA = "0x180AF5AF0")]
    internal void Init(ISocial session, string matchingVersion, ChatContacts chatContacts, Result<ChatRoomInformation[]> roomInformation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEF0 token=0x600CEF0 RVA=0xAF5AF0");
    }

    [Token(Token = "0x600CEF1")]
    [Address(RVA = "0xAF7530", Offset = "0xAF5F30", VA = "0x180AF7530")]
    [AsyncStateMachine(typeof(_003CInit_003Ed__109))]
    internal Task Init(ISocial session, string matchingVersion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEF1 token=0x600CEF1 RVA=0xAF7530");
    }

    [Token(Token = "0x600CEF2")]
    [Address(RVA = "0xAF77B0", Offset = "0xAF61B0", VA = "0x180AF77B0")]
    private void UpdateFriendsWithSteam(UpdatableChatMember[] steamMembers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEF2 token=0x600CEF2 RVA=0xAF77B0");
    }

    [Token(Token = "0x600CEF3")]
    [Address(RVA = "0xAF8340", Offset = "0xAF6D40", VA = "0x180AF8340")]
    private void RebuildCombinedFriendsList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEF3 token=0x600CEF3 RVA=0xAF8340");
    }

    [Token(Token = "0x600CEF4")]
    [Address(RVA = "0xAF8850", Offset = "0xAF7250", VA = "0x180AF8850")]
    public bool IsPlatformLinked(ELinkedPlatform platform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEF4 token=0x600CEF4 RVA=0xAF8850");
    }

    [Token(Token = "0x600CEF5")]
    [Address(RVA = "0xAF8950", Offset = "0xAF7350", VA = "0x180AF8950")]
    public int GetSteamSyncCooldownSeconds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEF5 token=0x600CEF5 RVA=0xAF8950");
    }

    [Token(Token = "0x600CEF6")]
    [Address(RVA = "0xAF8A50", Offset = "0xAF7450", VA = "0x180AF8A50")]
    public bool CanSyncSteam()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEF6 token=0x600CEF6 RVA=0xAF8A50");
    }

    [Token(Token = "0x600CEF7")]
    [Address(RVA = "0xAF8AF0", Offset = "0xAF74F0", VA = "0x180AF8AF0")]
    [AsyncStateMachine(typeof(_003CSyncSteamFriends_003Ed__115))]
    public Task<IResult> SyncSteamFriends()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEF7 token=0x600CEF7 RVA=0xAF8AF0");
    }

    [Token(Token = "0x600CEF8")]
    [Address(RVA = "0xAF8C70", Offset = "0xAF7670", VA = "0x180AF8C70")]
    private void NotificationReceived(Notification notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEF8 token=0x600CEF8 RVA=0xAF8C70");
    }

    [Token(Token = "0x600CEF9")]
    [Address(RVA = "0xAF93E0", Offset = "0xAF7DE0", VA = "0x180AF93E0")]
    private void NewFriendRequestReceived(NotificationNewFriendsRequest newFriend)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEF9 token=0x600CEF9 RVA=0xAF93E0");
    }

    [Token(Token = "0x600CEFA")]
    [Address(RVA = "0xAF9700", Offset = "0xAF8100", VA = "0x180AF9700")]
    private void FriendRequestCanceled(NotificationFriendRequestCanceled friendRequestCanceled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEFA token=0x600CEFA RVA=0xAF9700");
    }

    [Token(Token = "0x600CEFB")]
    [Address(RVA = "0xAF9980", Offset = "0xAF8380", VA = "0x180AF9980")]
    [AsyncStateMachine(typeof(_003CRedeemProfileRewards_003Ed__119))]
    public Task<bool> RedeemProfileRewards(IEnumerable<ProfileChangeEvent> rewards)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEFB token=0x600CEFB RVA=0xAF9980");
    }

    [Token(Token = "0x600CEFC")]
    [Address(RVA = "0xAF9B60", Offset = "0xAF8560", VA = "0x180AF9B60")]
    public bool TryGetDialog(string chatRoomId, out UpdatableChatDialogue dialog)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEFC token=0x600CEFC RVA=0xAF9B60");
    }

    [Token(Token = "0x600CEFD")]
    [Address(RVA = "0xAF9D40", Offset = "0xAF8740", VA = "0x180AF9D40")]
    [CanBeNull]
    public UpdatableChatDialogue CreateDialogue(ChatRoomInformation roomInformation, bool select = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEFD token=0x600CEFD RVA=0xAF9D40");
    }

    [Token(Token = "0x600CEFE")]
    [Address(RVA = "0xAF9E40", Offset = "0xAF8840", VA = "0x180AF9E40")]
    private void UpdateDialogueList(Result<ChatRoomInformation[]> dialogListResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEFE token=0x600CEFE RVA=0xAF9E40");
    }

    [Token(Token = "0x600CEFF")]
    [Address(RVA = "0xAFA210", Offset = "0xAF8C10", VA = "0x180AFA210")]
    [AsyncStateMachine(typeof(_003CUpdateDialogueList_003Ed__123))]
    public Task UpdateDialogueList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEFF token=0x600CEFF RVA=0xAFA210");
    }

    [Token(Token = "0x600CF00")]
    [Address(RVA = "0xAFA3C0", Offset = "0xAF8DC0", VA = "0x180AFA3C0")]
    public void UpdateDialogMessages(UpdatableChatDialogue dialogue, double time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF00 token=0x600CF00 RVA=0xAFA3C0");
    }

    [Token(Token = "0x600CF01")]
    [Address(RVA = "0xAFA3F0", Offset = "0xAF8DF0", VA = "0x180AFA3F0")]
    public void SendMessage(UpdatableChatDialogue dialogue, EMessageType messageType, DialogueChatMessage message, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF01 token=0x600CF01 RVA=0xAFA3F0");
    }

    [Token(Token = "0x600CF02")]
    [Address(RVA = "0xAFA810", Offset = "0xAF9210", VA = "0x180AFA810")]
    [AsyncStateMachine(typeof(_003CDeleteDialogMessages_003Ed__126))]
    public void DeleteDialogMessages(UpdatableChatDialogue dialogue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF02 token=0x600CF02 RVA=0xAFA810");
    }

    [Token(Token = "0x600CF03")]
    [Address(RVA = "0xAFAA30", Offset = "0xAF9430", VA = "0x180AFAA30")]
    [AsyncStateMachine(typeof(_003CDeleteDialog_003Ed__127))]
    public void DeleteDialog(UpdatableChatDialogue dialogue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF03 token=0x600CF03 RVA=0xAFAA30");
    }

    [Token(Token = "0x600CF04")]
    [Address(RVA = "0xAFAC60", Offset = "0xAF9660", VA = "0x180AFAC60")]
    public void DeleteMessage(UpdatableChatDialogue dialogue, DialogueChatMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF04 token=0x600CF04 RVA=0xAFAC60");
    }

    [Token(Token = "0x600CF05")]
    [Address(RVA = "0xAFAEA0", Offset = "0xAF98A0", VA = "0x180AFAEA0")]
    private void ShowTooManyRequestsMessage(int secondsLeft)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF05 token=0x600CF05 RVA=0xAFAEA0");
    }

    [Token(Token = "0x600CF06")]
    [Address(RVA = "0xAFAFE0", Offset = "0xAF99E0", VA = "0x180AFAFE0")]
    public void SendFriendRequest(UpdatableChatMember member, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF06 token=0x600CF06 RVA=0xAFAFE0");
    }

    [Token(Token = "0x600CF07")]
    [Address(RVA = "0xAFB4E0", Offset = "0xAF9EE0", VA = "0x180AFB4E0")]
    [AsyncStateMachine(typeof(_003CCancelFriendRequest_003Ed__131))]
    public Task CancelFriendRequest(UpdatableChatMember member)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF07 token=0x600CF07 RVA=0xAFB4E0");
    }

    [Token(Token = "0x600CF08")]
    [Address(RVA = "0xAFB6F0", Offset = "0xAFA0F0", VA = "0x180AFB6F0")]
    public void AcceptFriendRequest(UpdatableFriendsInvitation invitation, Action<UpdatableFriendsInvitation> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF08 token=0x600CF08 RVA=0xAFB6F0");
    }

    [Token(Token = "0x600CF09")]
    [Address(RVA = "0xAFBB30", Offset = "0xAFA530", VA = "0x180AFBB30")]
    [AsyncStateMachine(typeof(_003CAcceptAllFriendRequests_003Ed__133))]
    public Task AcceptAllFriendRequests()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF09 token=0x600CF09 RVA=0xAFBB30");
    }

    [Token(Token = "0x600CF0A")]
    [Address(RVA = "0xAFBCE0", Offset = "0xAFA6E0", VA = "0x180AFBCE0")]
    public void DeclineFriendRequest(UpdatableFriendsInvitation invitation, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF0A token=0x600CF0A RVA=0xAFBCE0");
    }

    [Token(Token = "0x600CF0B")]
    [Address(RVA = "0xAFBEE0", Offset = "0xAFA8E0", VA = "0x180AFBEE0")]
    public void RemoveFromFriendsList(UpdatableChatMember member, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF0B token=0x600CF0B RVA=0xAFBEE0");
    }

    [Token(Token = "0x600CF0C")]
    [Address(RVA = "0xAFBFE0", Offset = "0xAFA9E0", VA = "0x180AFBFE0")]
    public void MutePlayer(UpdatableChatMember member, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF0C token=0x600CF0C RVA=0xAFBFE0");
    }

    [Token(Token = "0x600CF0D")]
    [Address(RVA = "0xAFC090", Offset = "0xAFAA90", VA = "0x180AFC090")]
    public void UnmutePlayer(UpdatableChatMember member, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF0D token=0x600CF0D RVA=0xAFC090");
    }

    [Token(Token = "0x600CF0E")]
    [Address(RVA = "0xAFC140", Offset = "0xAFAB40", VA = "0x180AFC140")]
    public void BanPlayer(UpdatableChatMember member, TimeSpan duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF0E token=0x600CF0E RVA=0xAFC140");
    }

    [Token(Token = "0x600CF0F")]
    [Address(RVA = "0xAFC480", Offset = "0xAFAE80", VA = "0x180AFC480")]
    public void UnbanPlayer(UpdatableChatMember member)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF0F token=0x600CF0F RVA=0xAFC480");
    }

    [Token(Token = "0x600CF10")]
    [Address(RVA = "0xAFC690", Offset = "0xAFB090", VA = "0x180AFC690")]
    public void SetBannedPlayerStatus([CanBeNull] UpdatableChatMember member, DateTime toDateTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF10 token=0x600CF10 RVA=0xAFC690");
    }

    [Token(Token = "0x600CF11")]
    [Address(RVA = "0xAFC8B0", Offset = "0xAFB2B0", VA = "0x180AFC8B0")]
    public void SetUnbannedPlayerStatus([CanBeNull] UpdatableChatMember member)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF11 token=0x600CF11 RVA=0xAFC8B0");
    }

    [Token(Token = "0x600CF12")]
    [Address(RVA = "0xAFCAD0", Offset = "0xAFB4D0", VA = "0x180AFCAD0")]
    public void CreateGroupDialogue(string name, string[] members, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF12 token=0x600CF12 RVA=0xAFCAD0");
    }

    [Token(Token = "0x600CF13")]
    [Address(RVA = "0xAFCB50", Offset = "0xAFB550", VA = "0x180AFCB50")]
    public void InviteToDialogue(UpdatableChatDialogue dialogue, List<UpdatableChatMember> members, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF13 token=0x600CF13 RVA=0xAFCB50");
    }

    [Token(Token = "0x600CF14")]
    [Address(RVA = "0xAFCDB0", Offset = "0xAFB7B0", VA = "0x180AFCDB0")]
    public void RemoveMemberFromDialogue(UpdatableChatDialogue dialogue, UpdatableChatMember member, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF14 token=0x600CF14 RVA=0xAFCDB0");
    }

    [Token(Token = "0x600CF15")]
    [Address(RVA = "0xAFCE50", Offset = "0xAFB850", VA = "0x180AFCE50")]
    public void TransferLeadership(UpdatableChatDialogue dialogue, UpdatableChatMember to, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF15 token=0x600CF15 RVA=0xAFCE50");
    }

    [Token(Token = "0x600CF16")]
    [Address(RVA = "0xAFCEF0", Offset = "0xAFB8F0", VA = "0x180AFCEF0")]
    public void LeaveDialogue(UpdatableChatDialogue dialogue, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF16 token=0x600CF16 RVA=0xAFCEF0");
    }

    [Token(Token = "0x600CF17")]
    [Address(RVA = "0xAFD0A0", Offset = "0xAFBAA0", VA = "0x180AFD0A0")]
    public void GetChatServersList(Action<ChatServerState[]> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF17 token=0x600CF17 RVA=0xAFD0A0");
    }

    [Token(Token = "0x600CF18")]
    [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
    public void SetReplyToMessage([CanBeNull] DialogueChatMessage replyMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF18 token=0x600CF18 RVA=0x7246B0");
    }

    [Token(Token = "0x600CF19")]
    [Address(RVA = "0xAFD1E0", Offset = "0xAFBBE0", VA = "0x180AFD1E0")]
    public void FindAccountByNickname(string nickname, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF19 token=0x600CF19 RVA=0xAFD1E0");
    }

    [Token(Token = "0x600CF1A")]
    [Address(RVA = "0xAFD3F0", Offset = "0xAFBDF0", VA = "0x180AFD3F0")]
    public string GetDialogueHeaderByType(UpdatableChatDialogue info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF1A token=0x600CF1A RVA=0xAFD3F0");
    }

    [Token(Token = "0x600CF1B")]
    [Address(RVA = "0xAFD780", Offset = "0xAFC180", VA = "0x180AFD780")]
    [CanBeNull]
    public UpdatableFriendsInvitation GetInvitationByProfile(UpdatableChatMember member)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF1B token=0x600CF1B RVA=0xAFD780");
    }

    [Token(Token = "0x600CF1C")]
    [Address(RVA = "0xAFDAB0", Offset = "0xAFC4B0", VA = "0x180AFDAB0")]
    private void MessageReceivedHandler(DialogueChatMessage message, string dialogueId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF1C token=0x600CF1C RVA=0xAFDAB0");
    }

    [Token(Token = "0x600CF1D")]
    [Address(RVA = "0xAFDB90", Offset = "0xAFC590", VA = "0x180AFDB90")]
    private void DisplayMessage(DialogueChatMessage message, string dialogueId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF1D token=0x600CF1D RVA=0xAFDB90");
    }

    [Token(Token = "0x600CF1E")]
    [Address(RVA = "0xAFDDD0", Offset = "0xAFC7D0", VA = "0x180AFDDD0")]
    public void DisplayMessage(DialogueChatMessage message, UpdatableChatDialogue dialogue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF1E token=0x600CF1E RVA=0xAFDDD0");
    }

    [Token(Token = "0x600CF1F")]
    [Address(RVA = "0xAFE420", Offset = "0xAFCE20", VA = "0x180AFE420")]
    private void RemoveMessage([CanBeNull] UpdatableChatDialogue dialogue, [CanBeNull] DialogueChatMessage messageToDelete)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF1F token=0x600CF1F RVA=0xAFE420");
    }

    [Token(Token = "0x600CF20")]
    [Address(RVA = "0xAFE850", Offset = "0xAFD250", VA = "0x180AFE850")]
    public void RemoveDialogue([CanBeNull] UpdatableChatDialogue dialogue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF20 token=0x600CF20 RVA=0xAFE850");
    }

    [Token(Token = "0x600CF21")]
    [Address(RVA = "0xAFEA00", Offset = "0xAFD400", VA = "0x180AFEA00")]
    public void ReadDialogues([Optional] Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF21 token=0x600CF21 RVA=0xAFEA00");
    }

    [Token(Token = "0x600CF22")]
    [Address(RVA = "0xAFED80", Offset = "0xAFD780", VA = "0x180AFED80")]
    private void AddDialogueToReadQueue(UpdatableChatDialogue dialogue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF22 token=0x600CF22 RVA=0xAFED80");
    }

    [Token(Token = "0x600CF23")]
    [Address(RVA = "0xAFEE60", Offset = "0xAFD860", VA = "0x180AFEE60")]
    private void RemoveDialogueFromReadQueue(UpdatableChatDialogue dialogue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF23 token=0x600CF23 RVA=0xAFEE60");
    }

    [Token(Token = "0x600CF24")]
    [Address(RVA = "0xAFEEF0", Offset = "0xAFD8F0", VA = "0x180AFEEF0")]
    public void SetSelectedStatus(UpdatableChatDialogue dialogue, bool isSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF24 token=0x600CF24 RVA=0xAFEEF0");
    }

    [Token(Token = "0x600CF25")]
    [Address(RVA = "0xAFEF60", Offset = "0xAFD960", VA = "0x180AFEF60")]
    private void SetDialogueSelected(UpdatableChatDialogue dialogue, bool isSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF25 token=0x600CF25 RVA=0xAFEF60");
    }

    [Token(Token = "0x600CF26")]
    [Address(RVA = "0xAFF0D0", Offset = "0xAFDAD0", VA = "0x180AFF0D0")]
    public void UpdateReadMessages()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF26 token=0x600CF26 RVA=0xAFF0D0");
    }

    [Token(Token = "0x600CF27")]
    [Address(RVA = "0xAFF140", Offset = "0xAFDB40", VA = "0x180AFF140")]
    public void PinFriend(UpdatableChatMember member)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF27 token=0x600CF27 RVA=0xAFF140");
    }

    [Token(Token = "0x600CF28")]
    [Address(RVA = "0xAFF320", Offset = "0xAFDD20", VA = "0x180AFF320")]
    public void UnpinFriend(UpdatableChatMember member)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF28 token=0x600CF28 RVA=0xAFF320");
    }

    [Token(Token = "0x600CF29")]
    [Address(RVA = "0xAFF500", Offset = "0xAFDF00", VA = "0x180AFF500")]
    public void PinDialog(UpdatableChatDialogue dialogue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF29 token=0x600CF29 RVA=0xAFF500");
    }

    [Token(Token = "0x600CF2A")]
    [Address(RVA = "0xAFF740", Offset = "0xAFE140", VA = "0x180AFF740")]
    public void AllAttachmentsFromDialog(string dialogId, Action<DialogueChatMessage[]> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF2A token=0x600CF2A RVA=0xAFF740");
    }

    [Token(Token = "0x600CF2B")]
    [Address(RVA = "0xAFF9A0", Offset = "0xAFE3A0", VA = "0x180AFF9A0")]
    public void UnpinDialog(UpdatableChatDialogue dialogue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF2B token=0x600CF2B RVA=0xAFF9A0");
    }

    [Token(Token = "0x600CF2C")]
    [Address(RVA = "0xAFFBE0", Offset = "0xAFE5E0", VA = "0x180AFFBE0")]
    public void SetChatScreenOpenStatus(bool status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF2C token=0x600CF2C RVA=0xAFFBE0");
    }

    [Token(Token = "0x600CF2D")]
    [Address(RVA = "0xAFFBF0", Offset = "0xAFE5F0", VA = "0x180AFFBF0")]
    public bool CanReadDialogue(UpdatableChatDialogue dialogue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF2D token=0x600CF2D RVA=0xAFFBF0");
    }

    [Token(Token = "0x600CF2E")]
    [Address(RVA = "0xAFFC30", Offset = "0xAFE630", VA = "0x180AFFC30")]
    public void AddTraderDialogueInviteMessage(string chatId, DialogInvitationMessageData invitationMessageData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF2E token=0x600CF2E RVA=0xAFFC30");
    }

    [Token(Token = "0x600CF2F")]
    [Address(RVA = "0xB00100", Offset = "0xAFEB00", VA = "0x180B00100")]
    public void RemoveTraderDialogueInvitationMessage(string chatId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF2F token=0x600CF2F RVA=0xB00100");
    }

    [Token(Token = "0x600CF30")]
    [Address(RVA = "0xB003F0", Offset = "0xAFEDF0", VA = "0x180B003F0")]
    public SocialNetwork()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF30 token=0x600CF30 RVA=0xB003F0");
    }

    [Token(Token = "0x600CF31")]
    [Address(RVA = "0xB006F0", Offset = "0xAFF0F0", VA = "0x180B006F0")]
    static SocialNetwork()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF31 token=0x600CF31 RVA=0xB006F0");
    }

    [Token(Token = "0x600CF32")]
    [Address(RVA = "0xB00890", Offset = "0xAFF290", VA = "0x180B00890")]
    [CompilerGenerated]
    private bool _003CUpdateFriendsWithSteam_003Eb__110_1(UpdatableChatMember x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF32 token=0x600CF32 RVA=0xB00890");
    }
}
