// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E1C")]
public sealed class MatchmakerBanner : UIElement
{
    [Token(Token = "0x4014111")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _bannerImage;

    [Token(Token = "0x4014112")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private CanvasGroup _imageCanvasGroup;

    [Token(Token = "0x4014113")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CanvasGroup _bannerCanvasGroup;

    [Token(Token = "0x4014114")]
    [FieldOffset(Offset = "0x88")]
    [HideInInspector]
    public string BannerName;

    [Token(Token = "0x4014115")]
    [FieldOffset(Offset = "0x90")]
    [HideInInspector]
    public string BannerDescription;

    [Token(Token = "0x4014116")]
    private const float SWITCH_SPEED = 2f;

    [Token(Token = "0x4014117")]
    [FieldOffset(Offset = "0x98")]
    private bool _isVisible;

    [Token(Token = "0x4014118")]
    [FieldOffset(Offset = "0xA0")]
    private Coroutine _showCoroutine;

    [Token(Token = "0x17003B9B")]
    public Transform BannerImageTransform
    {
        [Token(Token = "0x6017980")]
        [Address(RVA = "0x17F14E0", Offset = "0x17EFEE0", VA = "0x1817F14E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017980 token=0x6017980 RVA=0x17F14E0"); }
    }

    [Token(Token = "0x6017981")]
    [Address(RVA = "0x17F1500", Offset = "0x17EFF00", VA = "0x1817F1500")]
    public void Init(string bannerName, string description, Sprite sprite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017981 token=0x6017981 RVA=0x17F1500");
    }

    [Token(Token = "0x6017982")]
    [Address(RVA = "0x17F15E0", Offset = "0x17EFFE0", VA = "0x1817F15E0")]
    public void SetSelected(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017982 token=0x6017982 RVA=0x17F15E0");
    }

    [Token(Token = "0x6017983")]
    [Address(RVA = "0x17F16E0", Offset = "0x17F00E0", VA = "0x1817F16E0")]
    private void ResetForPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017983 token=0x6017983 RVA=0x17F16E0");
    }

    [Token(Token = "0x6017984")]
    [Address(RVA = "0x17F17C0", Offset = "0x17F01C0", VA = "0x1817F17C0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017984 token=0x6017984 RVA=0x17F17C0");
    }

    [Token(Token = "0x6017985")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public MatchmakerBanner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017985 token=0x6017985 RVA=0xBD6320");
    }

    [Token(Token = "0x6017986")]
    [Address(RVA = "0x17F18D0", Offset = "0x17F02D0", VA = "0x1817F18D0")]
    [CompilerGenerated]
    private void _003CSetSelected_003Eb__11_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017986 token=0x6017986 RVA=0x17F18D0");
    }
}
