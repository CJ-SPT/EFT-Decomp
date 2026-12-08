// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ChatShared;
using Comfort.Common;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F1C")]
public sealed class ChatCreateDialoguePanel : UIElement, IPointerClickHandler, IEventSystemHandler
{
    [Serializable]
    [Token(Token = "0x2003F1D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40146E2")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40146E3")]
        [FieldOffset(Offset = "0x8")]
        public static Func<UpdatableChatMember, string> _003C_003E9__9_2;

        [Token(Token = "0x6018152")]
        [Address(RVA = "0x1885210", Offset = "0x1883C10", VA = "0x181885210")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018152 token=0x6018152 RVA=0x1885210");
        }

        [Token(Token = "0x6018153")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018153 token=0x6018153 RVA=0x6C2000");
        }

        [Token(Token = "0x6018154")]
        [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
        internal string _003CAwake_003Eb__9_2(UpdatableChatMember x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018154 token=0x6018154 RVA=0x9381A0");
        }
    }

    [Token(Token = "0x2003F1E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x40146E4")]
        [FieldOffset(Offset = "0x10")]
        public SocialNetwork social;

        [Token(Token = "0x40146E5")]
        [FieldOffset(Offset = "0x18")]
        public ChatCreateDialoguePanel _003C_003E4__this;

        [Token(Token = "0x6018155")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018155 token=0x6018155 RVA=0x6C2000");
        }

        [Token(Token = "0x6018156")]
        [Address(RVA = "0x18852B0", Offset = "0x1883CB0", VA = "0x1818852B0")]
        internal void _003CShow_003Eb__0(UpdatableChatMember member, ChatMember view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018156 token=0x6018156 RVA=0x18852B0");
        }
    }

    [Token(Token = "0x2003F1F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_1
    {
        [Token(Token = "0x40146E6")]
        [FieldOffset(Offset = "0x10")]
        public UpdatableChatMember member;

        [Token(Token = "0x40146E7")]
        [FieldOffset(Offset = "0x18")]
        public ChatMember view;

        [Token(Token = "0x40146E8")]
        [FieldOffset(Offset = "0x20")]
        public _003C_003Ec__DisplayClass10_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6018157")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018157 token=0x6018157 RVA=0x6C2000");
        }

        [Token(Token = "0x6018158")]
        [Address(RVA = "0x18854B0", Offset = "0x1883EB0", VA = "0x1818854B0")]
        internal void _003CShow_003Eb__1(Vector2 pos)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018158 token=0x6018158 RVA=0x18854B0");
        }
    }

    [Token(Token = "0x2003F20")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x40146E9")]
        [FieldOffset(Offset = "0x10")]
        public string dialogName;

        [Token(Token = "0x6018159")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018159 token=0x6018159 RVA=0x6C2000");
        }

        [Token(Token = "0x601815A")]
        [Address(RVA = "0x1885620", Offset = "0x1884020", VA = "0x181885620")]
        internal void _003CAwake_003Eb__3(IResult _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601815A token=0x601815A RVA=0x1885620");
        }
    }

    [Token(Token = "0x40146D9")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private GameObject _captionPanel;

    [Token(Token = "0x40146DA")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Button _closeButton;

    [Token(Token = "0x40146DB")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private ValidationInputField _dialogNameInputField;

    [Token(Token = "0x40146DC")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private DefaultUIButton _createButton;

    [Token(Token = "0x40146DD")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private DefaultUIButton _cancelButton;

    [Token(Token = "0x40146DE")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private ChatMember _chatMemberTemplate;

    [Token(Token = "0x40146DF")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private RectTransform _membersPlaceholder;

    [Token(Token = "0x40146E0")]
    [FieldOffset(Offset = "0xA8")]
    private readonly List<UpdatableChatMember> _chosenMembers;

    [Token(Token = "0x40146E1")]
    [FieldOffset(Offset = "0xB0")]
    private SocialNetwork _social;

    [Token(Token = "0x601814A")]
    [Address(RVA = "0x1884690", Offset = "0x1883090", VA = "0x181884690")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601814A token=0x601814A RVA=0x1884690");
    }

    [Token(Token = "0x601814B")]
    [Address(RVA = "0x18848D0", Offset = "0x18832D0", VA = "0x1818848D0")]
    public void Show(SocialNetwork social)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601814B token=0x601814B RVA=0x18848D0");
    }

    [Token(Token = "0x601814C")]
    [Address(RVA = "0x1884BC0", Offset = "0x18835C0", VA = "0x181884BC0")]
    private void SetCreateButtonInteractable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601814C token=0x601814C RVA=0x1884BC0");
    }

    [Token(Token = "0x601814D")]
    [Address(RVA = "0x1884C50", Offset = "0x1883650", VA = "0x181884C50", Slot = "19")]
    public void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601814D token=0x601814D RVA=0x1884C50");
    }

    [Token(Token = "0x601814E")]
    [Address(RVA = "0x1884C60", Offset = "0x1883660", VA = "0x181884C60")]
    private void SetPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601814E token=0x601814E RVA=0x1884C60");
    }

    [Token(Token = "0x601814F")]
    [Address(RVA = "0x1884D00", Offset = "0x1883700", VA = "0x181884D00")]
    public ChatCreateDialoguePanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601814F token=0x601814F RVA=0x1884D00");
    }

    [Token(Token = "0x6018150")]
    [Address(RVA = "0x1884DD0", Offset = "0x18837D0", VA = "0x181884DD0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__9_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018150 token=0x6018150 RVA=0x1884DD0");
    }

    [Token(Token = "0x6018151")]
    [Address(RVA = "0x1885200", Offset = "0x1883C00", VA = "0x181885200")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__9_1(string arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018151 token=0x6018151 RVA=0x1885200");
    }
}
