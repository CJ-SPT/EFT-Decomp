// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.SeasonalPerks;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003B22")]
public sealed class SeasonalPerksList : UIElement
{
    [Token(Token = "0x2003B23")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass15_0
    {
        [Token(Token = "0x401313C")]
        [FieldOffset(Offset = "0x10")]
        public Profile profile;

        [Token(Token = "0x401313D")]
        [FieldOffset(Offset = "0x18")]
        public SeasonalPerksList _003C_003E4__this;

        [Token(Token = "0x601683E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass15_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601683E token=0x601683E RVA=0x6C2000");
        }

        [Token(Token = "0x601683F")]
        [Address(RVA = "0x16768B0", Offset = "0x16752B0", VA = "0x1816768B0")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601683F token=0x601683F RVA=0x16768B0");
        }
    }

    [Token(Token = "0x401312E")]
    [FieldOffset(Offset = "0x70")]
    [Header("Common")]
    [SerializeField]
    private SeasonalCommonPerkView _commonPerkTemplate;

    [Token(Token = "0x401312F")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Transform _commonPerksContainer;

    [Token(Token = "0x4013130")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GameObject _commonPerksGO;

    [Token(Token = "0x4013131")]
    [FieldOffset(Offset = "0x88")]
    [Header("Personal Positive")]
    [SerializeField]
    private SeasonalPersonalPerkView _personalPerkTemplate;

    [Token(Token = "0x4013132")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Transform _positivePerksContainer;

    [Token(Token = "0x4013133")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GameObject _positivePerksGO;

    [Token(Token = "0x4013134")]
    [FieldOffset(Offset = "0xA0")]
    [Header("Personal Negative")]
    [SerializeField]
    private Transform _negativePerksContainer;

    [Token(Token = "0x4013135")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private GameObject _negativePerksGO;

    [Token(Token = "0x4013136")]
    [FieldOffset(Offset = "0xB0")]
    private readonly Dictionary<CommonPerkData, SeasonalCommonPerkView> _commonPerkViews;

    [Token(Token = "0x4013137")]
    [FieldOffset(Offset = "0xB8")]
    private readonly Dictionary<PersonalPerkData, SeasonalPersonalPerkView> _personalPerkViews;

    [Token(Token = "0x4013138")]
    [FieldOffset(Offset = "0xC0")]
    private PerkManager _perkManager;

    [Token(Token = "0x4013139")]
    [FieldOffset(Offset = "0xC8")]
    private IImageLoader _imageLoader;

    [Token(Token = "0x401313A")]
    [FieldOffset(Offset = "0xD0")]
    private IEnumerable<CommonPerk> _commonPerks;

    [Token(Token = "0x401313B")]
    [FieldOffset(Offset = "0xD8")]
    private IEnumerable<PersonalPerk> _personalPerks;

    [Token(Token = "0x6016837")]
    [Address(RVA = "0x1674CE0", Offset = "0x16736E0", VA = "0x181674CE0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016837 token=0x6016837 RVA=0x1674CE0");
    }

    [Token(Token = "0x6016838")]
    [Address(RVA = "0x1674EA0", Offset = "0x16738A0", VA = "0x181674EA0")]
    public void Show(Profile profile, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016838 token=0x6016838 RVA=0x1674EA0");
    }

    [Token(Token = "0x6016839")]
    [Address(RVA = "0x16756F0", Offset = "0x16740F0", VA = "0x1816756F0")]
    private void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016839 token=0x6016839 RVA=0x16756F0");
    }

    [Token(Token = "0x601683A")]
    [Address(RVA = "0x1676040", Offset = "0x1674A40", VA = "0x181676040")]
    private void ShowCommonPerk(CommonPerk perk)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601683A token=0x601683A RVA=0x1676040");
    }

    [Token(Token = "0x601683B")]
    [Address(RVA = "0x16762D0", Offset = "0x1674CD0", VA = "0x1816762D0")]
    private void ShowPersonalPerk(PersonalPerk perk)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601683B token=0x601683B RVA=0x16762D0");
    }

    [Token(Token = "0x601683C")]
    [Address(RVA = "0x1676590", Offset = "0x1674F90", VA = "0x181676590")]
    private static void SetSectionActive(GameObject sectionObject, Transform sectionContainer, bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601683C token=0x601683C RVA=0x1676590");
    }

    [Token(Token = "0x601683D")]
    [Address(RVA = "0x1676730", Offset = "0x1675130", VA = "0x181676730")]
    public SeasonalPerksList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601683D token=0x601683D RVA=0x1676730");
    }
}
