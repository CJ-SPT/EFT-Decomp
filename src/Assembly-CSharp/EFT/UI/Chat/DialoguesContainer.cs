// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using ChatShared;
using Diz.Binding;
using EFT.UI.Utilities.LightScroller;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F35")]
public sealed class DialoguesContainer : UIElement
{
    [Token(Token = "0x2003F36")]
    public enum EDialogType
    {
        [Token(Token = "0x40147B7")]
        None,

        [Token(Token = "0x40147B8")]
        Trader,

        [Token(Token = "0x40147B9")]
        User,
    }

    [Token(Token = "0x2003F37")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40147BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Comparison<DialogueData> _003C0_003E__Comparer;
    }

    [Serializable]
    [Token(Token = "0x2003F38")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40147BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40147BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static LightScroller.LightScrollerDataTypeGetter<DialogueData, Enum> _003C_003E9__17_3;

        [Token(Token = "0x40147BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Action<DialogueData, DialogueView> _003C_003E9__17_4;

        [Token(Token = "0x60181EE")]
        [Address(RVA = "0x18B45F0", Offset = "0x18B2FF0", VA = "0x1818B45F0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181EE token=0x60181EE RVA=0x18B45F0");
        }

        [Token(Token = "0x60181EF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181EF token=0x60181EF RVA=0x6C2000");
        }

        [Token(Token = "0x60181F0")]
        [Address(RVA = "0x18B4690", Offset = "0x18B3090", VA = "0x1818B4690")]
        internal Enum _003CShow_003Eb__17_3(DialogueData dialog)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181F0 token=0x60181F0 RVA=0x18B4690");
        }

        [Token(Token = "0x60181F1")]
        [Address(RVA = "0x18B4770", Offset = "0x18B3170", VA = "0x1818B4770")]
        internal void _003CShow_003Eb__17_4(DialogueData item, DialogueView view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181F1 token=0x60181F1 RVA=0x18B4770");
        }
    }

    [Token(Token = "0x2003F39")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x40147BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public DialoguesContainer _003C_003E4__this;

        [Token(Token = "0x40147BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ConvertedBindableList<UpdatableChatDialogue, DialogueData> dialogsList;

        [Token(Token = "0x40147C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SocialNetwork social;

        [Token(Token = "0x60181F2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181F2 token=0x60181F2 RVA=0x6C2000");
        }

        [Token(Token = "0x60181F3")]
        [Address(RVA = "0x18B47A0", Offset = "0x18B31A0", VA = "0x1818B47A0")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181F3 token=0x60181F3 RVA=0x18B47A0");
        }

        [Token(Token = "0x60181F4")]
        [Address(RVA = "0x18B47B0", Offset = "0x18B31B0", VA = "0x1818B47B0")]
        internal void _003CShow_003Eb__1(UpdatableChatDialogue dialog)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181F4 token=0x60181F4 RVA=0x18B47B0");
        }

        [Token(Token = "0x60181F5")]
        [Address(RVA = "0x16C92D0", Offset = "0x16C7CD0", VA = "0x1816C92D0")]
        internal DialogueView _003CShow_003Eb__2(DialogueData dialog)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181F5 token=0x60181F5 RVA=0x16C92D0");
        }

        [Token(Token = "0x60181F6")]
        [Address(RVA = "0x18B4810", Offset = "0x18B3210", VA = "0x1818B4810")]
        internal void _003CShow_003Eg__UpdatePlaceholders_007C5([Optional] bool? selectedOverride)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181F6 token=0x60181F6 RVA=0x18B4810");
        }
    }

    [Token(Token = "0x2003F3A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [Token(Token = "0x40147C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public DialoguesContainer _003C_003E4__this;

        [Token(Token = "0x40147C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public UpdatableChatDialogue dialogue;

        [Token(Token = "0x60181F7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181F7 token=0x60181F7 RVA=0x6C2000");
        }

        [Token(Token = "0x60181F8")]
        [Address(RVA = "0x18B48F0", Offset = "0x18B32F0", VA = "0x1818B48F0")]
        internal void _003CDialogueDataFromDialogue_003Eb__0(UpdatableChatDialogue view, Vector2 pos)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181F8 token=0x60181F8 RVA=0x18B48F0");
        }

        [Token(Token = "0x60181F9")]
        [Address(RVA = "0x18B4A50", Offset = "0x18B3450", VA = "0x1818B4A50")]
        internal void _003CDialogueDataFromDialogue_003Eb__1(Vector2 pos)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181F9 token=0x60181F9 RVA=0x18B4A50");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003F3B")]
    [CompilerGenerated]
    private struct _003CUpdateDialogueListAsync_003Ed__20 : IAsyncStateMachine
    {
        [Token(Token = "0x40147C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40147C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40147C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public DialoguesContainer _003C_003E4__this;

        [Token(Token = "0x40147C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60181FA")]
        [Address(RVA = "0x18B4CF0", Offset = "0x18B36F0", VA = "0x1818B4CF0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181FA token=0x60181FA RVA=0x18B4CF0");
        }

        [Token(Token = "0x60181FB")]
        [Address(RVA = "0x18B5020", Offset = "0x18B3A20", VA = "0x1818B5020", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181FB token=0x60181FB RVA=0x18B5020");
        }
    }

    [Token(Token = "0x40147A6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private LightScroller _scroller;

    [Token(Token = "0x40147A7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private DialogueView _cellViewPrefab;

    [Token(Token = "0x40147A8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private ChatMessageSendBlock _chatMessageSendBlock;

    [Token(Token = "0x40147A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private ChatInvitePlayersPanel _invitePlayersPanel;

    [Token(Token = "0x40147AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x40147AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GameObject _noDialogsPlaceholder;

    [Token(Token = "0x40147AC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private SimpleContextMenu _dialogueListContextMenu;

    [Token(Token = "0x40147AD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private SimpleContextMenu _channelContextMenu;

    [Token(Token = "0x40147AE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private CustomTextMeshProUGUI _dialogueHeaderLabel;

    [Token(Token = "0x40147AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private CustomTextMeshProUGUI _dialogueUsersCountLabel;

    [Token(Token = "0x40147B0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GameObject _showForGroupDialogue;

    [Token(Token = "0x40147B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private GameObject _emptyDialoguesPlaceholder;

    [Token(Token = "0x40147B2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private SocialNetwork _social;

    [Token(Token = "0x40147B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private Action<UpdatableChatDialogue> _onTransferAll;

    [Token(Token = "0x40147B4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private Action<UpdatableChatDialogue, DialogueView> _onSelected;

    [Token(Token = "0x40147B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private Action<UpdatableChatDialogue> _onRemoved;

    [Token(Token = "0x60181E6")]
    [Address(RVA = "0x18B2D70", Offset = "0x18B1770", VA = "0x1818B2D70")]
    public void Show(
        SocialNetwork social,
        Predicate<UpdatableChatDialogue> filterPredicate,
        Action<UpdatableChatDialogue> onTransferAll,
        Action<UpdatableChatDialogue, DialogueView> onSelected,
        Action<UpdatableChatDialogue> onRemoved
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181E6 token=0x60181E6 RVA=0x18B2D70");
    }

    [Token(Token = "0x60181E7")]
    [Address(RVA = "0x18B3740", Offset = "0x18B2140", VA = "0x1818B3740")]
    private bool DialogueDataFromDialogue(UpdatableChatDialogue dialogue, out DialogueData dialogueData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181E7 token=0x60181E7 RVA=0x18B3740");
    }

    [Token(Token = "0x60181E8")]
    [Address(RVA = "0x18B3E50", Offset = "0x18B2850", VA = "0x1818B3E50")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181E8 token=0x60181E8 RVA=0x18B3E50");
    }

    [Token(Token = "0x60181E9")]
    [Address(RVA = "0x18B4090", Offset = "0x18B2A90", VA = "0x1818B4090")]
    [AsyncStateMachine(typeof(_003CUpdateDialogueListAsync_003Ed__20))]
    private Task UpdateDialogueListAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181E9 token=0x60181E9 RVA=0x18B4090");
    }

    [Token(Token = "0x60181EA")]
    [Address(RVA = "0x18B4240", Offset = "0x18B2C40", VA = "0x1818B4240")]
    private void OnDialogueSelectedHandler(bool arg, UpdatableChatDialogue dialogue, DialogueView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181EA token=0x60181EA RVA=0x18B4240");
    }

    [Token(Token = "0x60181EB")]
    [Address(RVA = "0x18B44C0", Offset = "0x18B2EC0", VA = "0x1818B44C0")]
    private void OnDialogueRemovedHandler(UpdatableChatDialogue dialogue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181EB token=0x60181EB RVA=0x18B44C0");
    }

    [Token(Token = "0x60181EC")]
    [Address(RVA = "0x18B45B0", Offset = "0x18B2FB0", VA = "0x1818B45B0")]
    private void PinButtonPressedHandler(bool status, UpdatableChatDialogue item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181EC token=0x60181EC RVA=0x18B45B0");
    }

    [Token(Token = "0x60181ED")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public DialoguesContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181ED token=0x60181ED RVA=0xBD6320");
    }
}
