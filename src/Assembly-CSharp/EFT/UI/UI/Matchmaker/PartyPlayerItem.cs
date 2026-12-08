// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.UI.Matchmaker;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.UI.Matchmaker;

[Token(Token = "0x2003E0E")]
public sealed class PartyPlayerItem : ButtonFeedback
{
    [Token(Token = "0x40140AB")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private PlayerLevelPanel _levelPanel;

    [Token(Token = "0x40140AC")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private ChatSpecialIcon _chatSpecialIcon;

    [Token(Token = "0x40140AD")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private GameObject _hoverBg;

    [Token(Token = "0x40140AE")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GameObject _borderNormal;

    [Token(Token = "0x40140AF")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private GameObject _borderLeader;

    [Token(Token = "0x40140B0")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private DefaultUiButtonNewStyle _eyeButton;

    [Token(Token = "0x40140B1")]
    [FieldOffset(Offset = "0xD8")]
    private RaidPlayer _raidPlayer;

    [Token(Token = "0x40140B2")]
    [FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private Action<RaidPlayer> m_OnViewEquipmentClick;

    [Token(Token = "0x40140B3")]
    [FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private Action<RaidPlayer> m_OnPlayerNameClick;

    [Token(Token = "0x140004B9")]
    public event Action<RaidPlayer> OnViewEquipmentClick
    {
        [Token(Token = "0x6017923")]
        [Address(RVA = "0x17EC2C0", Offset = "0x17EACC0", VA = "0x1817EC2C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017923 token=0x6017923 RVA=0x17EC2C0"); }
        [Token(Token = "0x6017924")]
        [Address(RVA = "0x17EC3E0", Offset = "0x17EADE0", VA = "0x1817EC3E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017924 token=0x6017924 RVA=0x17EC3E0"); }
    }

    [Token(Token = "0x140004BA")]
    public event Action<RaidPlayer> OnPlayerNameClick
    {
        [Token(Token = "0x6017925")]
        [Address(RVA = "0x17EC500", Offset = "0x17EAF00", VA = "0x1817EC500")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017925 token=0x6017925 RVA=0x17EC500"); }
        [Token(Token = "0x6017926")]
        [Address(RVA = "0x17EC620", Offset = "0x17EB020", VA = "0x1817EC620")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017926 token=0x6017926 RVA=0x17EC620"); }
    }

    [Token(Token = "0x6017927")]
    [Address(RVA = "0x17EC740", Offset = "0x17EB140", VA = "0x1817EC740")]
    public void Show(RaidPlayer raidPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017927 token=0x6017927 RVA=0x17EC740");
    }

    [Token(Token = "0x6017928")]
    [Address(RVA = "0x17EC9D0", Offset = "0x17EB3D0", VA = "0x1817EC9D0")]
    public void SetEyeButtonAvailability(bool available)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017928 token=0x6017928 RVA=0x17EC9D0");
    }

    [Token(Token = "0x6017929")]
    [Address(RVA = "0x17ECA00", Offset = "0x17EB400", VA = "0x1817ECA00", Slot = "27")]
    protected override void PointerEnterHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017929 token=0x6017929 RVA=0x17ECA00");
    }

    [Token(Token = "0x601792A")]
    [Address(RVA = "0x17ECA40", Offset = "0x17EB440", VA = "0x1817ECA40", Slot = "29")]
    protected override void PointerExitHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601792A token=0x601792A RVA=0x17ECA40");
    }

    [Token(Token = "0x601792B")]
    [Address(RVA = "0x17ECA90", Offset = "0x17EB490", VA = "0x1817ECA90", Slot = "31")]
    public override void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601792B token=0x601792B RVA=0x17ECA90");
    }

    [Token(Token = "0x601792C")]
    [Address(RVA = "0xD95F80", Offset = "0xD94980", VA = "0x180D95F80")]
    public PartyPlayerItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601792C token=0x601792C RVA=0xD95F80");
    }

    [Token(Token = "0x601792D")]
    [Address(RVA = "0x17ECB00", Offset = "0x17EB500", VA = "0x1817ECB00")]
    [CompilerGenerated]
    private void _003CShow_003Eb__13_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601792D token=0x601792D RVA=0x17ECB00");
    }
}
