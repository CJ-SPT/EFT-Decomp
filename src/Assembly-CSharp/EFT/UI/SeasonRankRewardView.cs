// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.UI.Seasons;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A41")]
public class SeasonRankRewardView : SeasonalRewardView<SeasonRankReward>
{
    [Serializable]
    [Token(Token = "0x2003A42")]
    public class SideNode
    {
        [Token(Token = "0x4012CFC")]
        [FieldOffset(Offset = "0x10")]
        public EPlayerSide Side;

        [Token(Token = "0x4012CFD")]
        [FieldOffset(Offset = "0x18")]
        public GameObject Icon;

        [Token(Token = "0x6016473")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SideNode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016473 token=0x6016473 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4012CF7")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private GameObject _lockIcon;

    [Token(Token = "0x4012CF8")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private GameObject _checkmarkIcon;

    [Token(Token = "0x4012CF9")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private List<SideNode> _modeIcons;

    [Token(Token = "0x4012CFA")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private CanvasGroup _iconAlpha;

    [Token(Token = "0x4012CFB")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private GameObject _hoverImage;

    [Token(Token = "0x601646E")]
    [Address(RVA = "0x161B520", Offset = "0x1619F20", VA = "0x18161B520")]
    public new void Show(SeasonRankReward reward, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601646E token=0x601646E RVA=0x161B520");
    }

    [Token(Token = "0x601646F")]
    [Address(RVA = "0x161B9B0", Offset = "0x161A3B0", VA = "0x18161B9B0")]
    private void UpdateStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601646F token=0x601646F RVA=0x161B9B0");
    }

    [Token(Token = "0x6016470")]
    [Address(RVA = "0x161BA70", Offset = "0x161A470", VA = "0x18161BA70", Slot = "24")]
    protected override void OnPointerEnter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016470 token=0x6016470 RVA=0x161BA70");
    }

    [Token(Token = "0x6016471")]
    [Address(RVA = "0x161BAC0", Offset = "0x161A4C0", VA = "0x18161BAC0", Slot = "25")]
    protected override void OnPointerExit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016471 token=0x6016471 RVA=0x161BAC0");
    }

    [Token(Token = "0x6016472")]
    [Address(RVA = "0x161BB10", Offset = "0x161A510", VA = "0x18161BB10")]
    public SeasonRankRewardView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016472 token=0x6016472 RVA=0x161BB10");
    }
}
