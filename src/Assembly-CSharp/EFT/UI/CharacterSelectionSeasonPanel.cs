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

[Token(Token = "0x2003716")]
public sealed class CharacterSelectionSeasonPanel : UIElement
{
    [Serializable]
    [Token(Token = "0x2003717")]
    public sealed class StatIconDictionary : SerializableEnumDictionary<ECharacterSelectionSeasonStat, Sprite>
    {
        [Token(Token = "0x60151CD")]
        [Address(RVA = "0x1471310", Offset = "0x146FD10", VA = "0x181471310")]
        public StatIconDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151CD token=0x60151CD RVA=0x1471310");
        }
    }

    [Token(Token = "0x2003718")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x4011A41")]
        [FieldOffset(Offset = "0x10")]
        public CharacterSelectionSeasonInfo seasonInfo;

        [Token(Token = "0x4011A42")]
        [FieldOffset(Offset = "0x18")]
        public CharacterSelectionSeasonPanel _003C_003E4__this;

        [Token(Token = "0x60151CE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151CE token=0x60151CE RVA=0x6C2000");
        }

        [Token(Token = "0x60151CF")]
        [Address(RVA = "0x1471350", Offset = "0x146FD50", VA = "0x181471350")]
        internal void _003CFillStats_003Eb__0(ECharacterSelectionSeasonStat stat, CharacterSelectionSeasonStatView view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151CF token=0x60151CF RVA=0x1471350");
        }
    }

    [Token(Token = "0x4011A3B")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private CharacterSelectionSeasonPerkView _perkTemplate;

    [Token(Token = "0x4011A3C")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Transform _perksContainer;

    [Token(Token = "0x4011A3D")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CharacterSelectionSeasonStatView _statTemplate;

    [Token(Token = "0x4011A3E")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Transform _statsContainer;

    [Token(Token = "0x4011A3F")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private StatIconDictionary _statIcons;

    [Token(Token = "0x4011A40")]
    [FieldOffset(Offset = "0x98")]
    private readonly List<CharacterSelectionSeasonPerkView> _perkViews;

    [Token(Token = "0x60151C7")]
    [Address(RVA = "0x14703E0", Offset = "0x146EDE0", VA = "0x1814703E0")]
    public bool Show(CharacterSelectionSeasonInfo seasonInfo, SeasonalPerksData seasonalPerks)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151C7 token=0x60151C7 RVA=0x14703E0");
    }

    [Token(Token = "0x60151C8")]
    [Address(RVA = "0x1470490", Offset = "0x146EE90", VA = "0x181470490", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151C8 token=0x60151C8 RVA=0x1470490");
    }

    [Token(Token = "0x60151C9")]
    [Address(RVA = "0x14704E0", Offset = "0x146EEE0", VA = "0x1814704E0")]
    private void FillStats(CharacterSelectionSeasonInfo seasonInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151C9 token=0x60151C9 RVA=0x14704E0");
    }

    [Token(Token = "0x60151CA")]
    [Address(RVA = "0x14709B0", Offset = "0x146F3B0", VA = "0x1814709B0")]
    private void ShowPerks(SeasonalPerksData seasonalPerks)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151CA token=0x60151CA RVA=0x14709B0");
    }

    [Token(Token = "0x60151CB")]
    [Address(RVA = "0x1470E30", Offset = "0x146F830", VA = "0x181470E30")]
    private void ClosePerkViews()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151CB token=0x60151CB RVA=0x1470E30");
    }

    [Token(Token = "0x60151CC")]
    [Address(RVA = "0x1471180", Offset = "0x146FB80", VA = "0x181471180")]
    public CharacterSelectionSeasonPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151CC token=0x60151CC RVA=0x1471180");
    }
}
