// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003CC4")]
public sealed class GroupInviteWindow : DialogWindow<DialogWindowContext>
{
    [Serializable]
    [Token(Token = "0x2003CC5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013A08")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013A09")]
        [FieldOffset(Offset = "0x8")]
        public static Action<GroupPlayer, GroupMemberView> _003C_003E9__6_0;

        [Token(Token = "0x6017196")]
        [Address(RVA = "0x17669A0", Offset = "0x17653A0", VA = "0x1817669A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017196 token=0x6017196 RVA=0x17669A0");
        }

        [Token(Token = "0x6017197")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017197 token=0x6017197 RVA=0x6C2000");
        }

        [Token(Token = "0x6017198")]
        [Address(RVA = "0x1766A40", Offset = "0x1765440", VA = "0x181766A40")]
        internal void _003CParseInvite_003Eb__6_0(GroupPlayer player, GroupMemberView playerPanel)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017198 token=0x6017198 RVA=0x1766A40");
        }
    }

    [Token(Token = "0x4013A03")]
    private const string ACCEPT_INVITE_MESSAGE = "GroupInviteDescription";

    [Token(Token = "0x4013A04")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private TextMeshProUGUI _description;

    [Token(Token = "0x4013A05")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private Transform _groupListContainer;

    [Token(Token = "0x4013A06")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private GroupMemberView _groupMemberTemplate;

    [Token(Token = "0x4013A07")]
    [FieldOffset(Offset = "0xF8")]
    private ChatSpecialIconSettings _iconsSettings;

    [Token(Token = "0x6017191")]
    [Address(RVA = "0x1766570", Offset = "0x1764F70", VA = "0x181766570")]
    public DialogWindowContext Show(GroupInvite groupInvite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017191 token=0x6017191 RVA=0x1766570");
    }

    [Token(Token = "0x6017192")]
    [Address(RVA = "0x1766600", Offset = "0x1765000", VA = "0x181766600")]
    private void ParseInvite(GroupInvite invite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017192 token=0x6017192 RVA=0x1766600");
    }

    [Token(Token = "0x6017193")]
    [Address(RVA = "0x142C8A0", Offset = "0x142B2A0", VA = "0x18142C8A0", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017193 token=0x6017193 RVA=0x142C8A0");
    }

    [Token(Token = "0x6017194")]
    [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017194 token=0x6017194 RVA=0x90B070");
    }

    [Token(Token = "0x6017195")]
    [Address(RVA = "0x1766960", Offset = "0x1765360", VA = "0x181766960")]
    public GroupInviteWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017195 token=0x6017195 RVA=0x1766960");
    }
}
