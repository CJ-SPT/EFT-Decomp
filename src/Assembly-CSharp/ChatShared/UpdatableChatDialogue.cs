// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Common;
using Diz.Binding;
using EFT;
using Il2CppDummyDll;

namespace ChatShared;

[Token(Token = "0x2001096")]
public class UpdatableChatDialogue : IUpdatable<UpdatableChatDialogue>
{
    [Serializable]
    [Token(Token = "0x2001097")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4006686")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4006687")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<DialogueChatMessage, bool> _003C_003E9__37_0;

        [Token(Token = "0x4006688")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<UpdatableChatMember, bool> _003C_003E9__41_0;

        [Token(Token = "0x4006689")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<string, UpdatableChatMember> _003C_003E9__41_1;

        [Token(Token = "0x400668A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Comparison<DialogueChatMessage> _003C_003E9__43_1;

        [Token(Token = "0x6006E1E")]
        [Address(RVA = "0x21A2910", Offset = "0x21A1310", VA = "0x1821A2910")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E1E token=0x6006E1E RVA=0x21A2910");
        }

        [Token(Token = "0x6006E1F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E1F token=0x6006E1F RVA=0x6C2000");
        }

        [Token(Token = "0x6006E20")]
        [Address(RVA = "0xB00F10", Offset = "0xAFF910", VA = "0x180B00F10")]
        internal bool _003Cget_AnyRewardMessage_003Eb__37_0(DialogueChatMessage x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E20 token=0x6006E20 RVA=0xB00F10");
        }

        [Token(Token = "0x6006E21")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003C_002Ector_003Eb__41_0(UpdatableChatMember x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E21 token=0x6006E21 RVA=0x76A2A0");
        }

        [Token(Token = "0x6006E22")]
        [Address(RVA = "0x21A29B0", Offset = "0x21A13B0", VA = "0x1821A29B0")]
        internal UpdatableChatMember _003C_002Ector_003Eb__41_1(string id)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E22 token=0x6006E22 RVA=0x21A29B0");
        }

        [Token(Token = "0x6006E23")]
        [Address(RVA = "0x21A2A10", Offset = "0x21A1410", VA = "0x1821A2A10")]
        internal int _003CUpdateDialogMessages_003Eb__43_1(DialogueChatMessage a, DialogueChatMessage b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E23 token=0x6006E23 RVA=0x21A2A10");
        }
    }

    [NonSerialized]
    [Token(Token = "0x400666E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public BindableEvent<bool> OnDialogueSelected;

    [NonSerialized]
    [Token(Token = "0x400666F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public BindableEvent OnDialogueRemoved;

    [NonSerialized]
    [Token(Token = "0x4006670")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public BindableEvent<bool> OnDialoguePinStatusChanged;

    [NonSerialized]
    [Token(Token = "0x4006671")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public BindableEvent<DialogueChatMessage> OnLastMessageUpdated;

    [NonSerialized]
    [Token(Token = "0x4006672")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public BindableEvent<bool> OnDialogueLoadingStatus;

    [NonSerialized]
    [Token(Token = "0x4006673")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public BindableEvent OnDialogueAttachmentsChanged;

    [Token(Token = "0x4006674")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public string _id;

    [Token(Token = "0x4006675")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public EMessageType Type;

    [Token(Token = "0x4006676")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public DialogueChatMessage Message;

    [Token(Token = "0x4006677")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public DateTime? DeleteTime;

    [Token(Token = "0x4006678")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public int New;

    [Token(Token = "0x4006679")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
    public int AttachmentsNew;

    [Token(Token = "0x400667A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public UpdatableChatMember Profile;

    [Token(Token = "0x400667B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public string Owner;

    [Token(Token = "0x400667C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public string Name;

    [Token(Token = "0x400667D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public bool Pinned;

    [Token(Token = "0x400667E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public UpdatableBindableList<UpdatableChatMember> ActiveUsers;

    [Token(Token = "0x400667F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    public LinkedList<UpdatableChatMember> SessionMentionedUsers;

    [Token(Token = "0x4006680")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    public UpdatableBindableList<DialogueChatMessage> ChatMessages;

    [Token(Token = "0x4006681")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    public DialogInvitationMessageData? DialogueInvitationMessageData;

    [Token(Token = "0x4006682")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private bool _hasMessagesWithRewards;

    [Token(Token = "0x4006683")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF1")]
    [CompilerGenerated]
    private bool MessagesLoaded__BackingField;

    [Token(Token = "0x4006684")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF2")]
    [CompilerGenerated]
    private bool FullyRead__BackingField;

    [Token(Token = "0x4006685")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF3")]
    [CompilerGenerated]
    private bool Updating__BackingField;

    [Token(Token = "0x170010C0")]
    public bool HasMessagesWithRewards
    {
        [Token(Token = "0x6006E08")]
        [Address(RVA = "0xCAB080", Offset = "0xCA9A80", VA = "0x180CAB080")]
        get
        {
            // Reimplemented token=0x06006E08 nativeRVA=0xCAB080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._hasMessagesWithRewards;
        }
        [Token(Token = "0x6006E09")]
        [Address(RVA = "0x219FB80", Offset = "0x219E580", VA = "0x18219FB80")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E09 token=0x6006E09 RVA=0x219FB80"); }
    }

    [Token(Token = "0x170010C1")]
    public bool MessagesLoaded
    {
        [Token(Token = "0x6006E0A")]
        [Address(RVA = "0x1B72050", Offset = "0x1B70A50", VA = "0x181B72050")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006E0A nativeRVA=0x1B72050.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MessagesLoaded__BackingField;
        }
        [Token(Token = "0x6006E0B")]
        [Address(RVA = "0x1B72060", Offset = "0x1B70A60", VA = "0x181B72060")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06006E0B nativeRVA=0x1B72060.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MessagesLoaded__BackingField = value;
        }
    }

    [Token(Token = "0x170010C2")]
    public bool FullyRead
    {
        [Token(Token = "0x6006E0C")]
        [Address(RVA = "0x219FBD0", Offset = "0x219E5D0", VA = "0x18219FBD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006E0C nativeRVA=0x219FBD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FullyRead__BackingField;
        }
        [Token(Token = "0x6006E0D")]
        [Address(RVA = "0x219FBE0", Offset = "0x219E5E0", VA = "0x18219FBE0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06006E0D nativeRVA=0x219FBE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.FullyRead__BackingField = value;
        }
    }

    [Token(Token = "0x170010C3")]
    public bool Updating
    {
        [Token(Token = "0x6006E0E")]
        [Address(RVA = "0x219FBF0", Offset = "0x219E5F0", VA = "0x18219FBF0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006E0E nativeRVA=0x219FBF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Updating__BackingField;
        }
        [Token(Token = "0x6006E0F")]
        [Address(RVA = "0x219FC00", Offset = "0x219E600", VA = "0x18219FC00")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06006E0F nativeRVA=0x219FC00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Updating__BackingField = value;
        }
    }

    [Token(Token = "0x170010C4")]
    public bool AnyRewardMessage
    {
        [Token(Token = "0x6006E10")]
        [Address(RVA = "0x219FC10", Offset = "0x219E610", VA = "0x18219FC10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E10 token=0x6006E10 RVA=0x219FC10"); }
    }

    [Token(Token = "0x170010C5")]
    public bool IsMultiUsersDialog
    {
        [Token(Token = "0x6006E11")]
        [Address(RVA = "0x219FDA0", Offset = "0x219E7A0", VA = "0x18219FDA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E11 token=0x6006E11 RVA=0x219FDA0"); }
    }

    [Token(Token = "0x6006E12")]
    [Address(RVA = "0x219FE20", Offset = "0x219E820", VA = "0x18219FE20")]
    public UpdatableChatDialogue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E12 token=0x6006E12 RVA=0x219FE20");
    }

    [Token(Token = "0x6006E13")]
    [Address(RVA = "0x21A0170", Offset = "0x219EB70", VA = "0x1821A0170")]
    public UpdatableChatDialogue(
        ChatRoomInformation info,
        UpdatableChatMember playerMember,
        [Optional] UpdatableBindableList<DialogueChatMessage> messages
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E13 token=0x6006E13 RVA=0x21A0170");
    }

    [Token(Token = "0x6006E14")]
    [Address(RVA = "0x21A11D0", Offset = "0x219FBD0", VA = "0x1821A11D0")]
    public bool CanSendMessage(bool isFriend, out string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E14 token=0x6006E14 RVA=0x21A11D0");
    }

    [Token(Token = "0x6006E15")]
    [Address(RVA = "0x21A1430", Offset = "0x219FE30", VA = "0x1821A1430")]
    public void UpdateDialogMessages(ISocial session, double time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E15 token=0x6006E15 RVA=0x21A1430");
    }

    [Token(Token = "0x6006E16")]
    [Address(RVA = "0x21A1600", Offset = "0x21A0000", VA = "0x1821A1600")]
    private List<DialogueChatMessage> MergeUniqueMessages(DialogueChatMessage[] newMessages)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E16 token=0x6006E16 RVA=0x21A1600");
    }

    [Token(Token = "0x6006E17")]
    [Address(RVA = "0x21A19C0", Offset = "0x21A03C0", VA = "0x1821A19C0")]
    private void RemoveDuplicateMessages()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E17 token=0x6006E17 RVA=0x21A19C0");
    }

    [Token(Token = "0x6006E18")]
    [Address(RVA = "0x21A1C10", Offset = "0x21A0610", VA = "0x1821A1C10")]
    private static void TryAddUniqueMessage(List<DialogueChatMessage> uniqueMessages, HashSet<string> seenIds, DialogueChatMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E18 token=0x6006E18 RVA=0x21A1C10");
    }

    [Token(Token = "0x6006E19")]
    [Address(RVA = "0x21A1D30", Offset = "0x21A0730", VA = "0x1821A1D30")]
    public void SelectDialogue(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E19 token=0x6006E19 RVA=0x21A1D30");
    }

    [Token(Token = "0x6006E1A")]
    [Address(RVA = "0x14F3B70", Offset = "0x14F2570", VA = "0x1814F3B70")]
    public void RemoveDialogue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E1A token=0x6006E1A RVA=0x14F3B70");
    }

    [Token(Token = "0x6006E1B")]
    [Address(RVA = "0x21A1DA0", Offset = "0x21A07A0", VA = "0x1821A1DA0", Slot = "4")]
    public bool Compare(UpdatableChatDialogue other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E1B token=0x6006E1B RVA=0x21A1DA0");
    }

    [Token(Token = "0x6006E1C")]
    [Address(RVA = "0x21A1E00", Offset = "0x21A0800", VA = "0x1821A1E00", Slot = "5")]
    public void UpdateFromAnotherItem(UpdatableChatDialogue other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E1C token=0x6006E1C RVA=0x21A1E00");
    }

    [Token(Token = "0x6006E1D")]
    [Address(RVA = "0x21A23F0", Offset = "0x21A0DF0", VA = "0x1821A23F0")]
    [CompilerGenerated]
    private void _003CUpdateDialogMessages_003Eb__43_0(Result<ChatMessagesList> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E1D token=0x6006E1D RVA=0x21A23F0");
    }
}
