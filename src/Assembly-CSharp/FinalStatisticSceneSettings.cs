// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Audio.ConfiguredAudioPlayer;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000C89")]
public class FinalStatisticSceneSettings : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000C8A")]
    public struct FinalStatisticIconPair
    {
        [Token(Token = "0x4004AE8")]
        [FieldOffset(Offset = "0x0")]
        public FinalStatisticsScreen.EFinalStatisticsIcon IconType;

        [Token(Token = "0x4004AE9")]
        [FieldOffset(Offset = "0x8")]
        public Sprite Sprite;
    }

    [Serializable]
    [Token(Token = "0x2000C8B")]
    public struct FinalBackgroundPair
    {
        [Token(Token = "0x4004AEA")]
        [FieldOffset(Offset = "0x0")]
        public EFinalType IconType;

        [Token(Token = "0x4004AEB")]
        [FieldOffset(Offset = "0x8")]
        public Sprite Sprite;
    }

    [Serializable]
    [Token(Token = "0x2000C8C")]
    public struct FinalMusicPair
    {
        [Token(Token = "0x4004AEC")]
        [FieldOffset(Offset = "0x0")]
        public EFinalType MusicType;

        [Token(Token = "0x4004AED")]
        [FieldOffset(Offset = "0x8")]
        public AudioClipConfig AudioConfig;
    }

    [Token(Token = "0x4004AE3")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private List<FinalStatisticIconPair> _iconsLibrary;

    [Token(Token = "0x4004AE4")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private List<FinalBackgroundPair> _finalBackgroundLibrary;

    [Token(Token = "0x4004AE5")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private List<FinalMusicPair> _finalMusicLibrary;

    [Token(Token = "0x4004AE6")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    public FinalRewardView RewardViewTemplate;

    [Token(Token = "0x4004AE7")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    public StatItemRow RowOriginal;

    [Token(Token = "0x6005773")]
    [Address(RVA = "0x1F15340", Offset = "0x1F13D40", VA = "0x181F15340")]
    public bool TryGetIcon(FinalStatisticsScreen.EFinalStatisticsIcon iconType, out Sprite icon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005773 token=0x6005773 RVA=0x1F15340");
    }

    [Token(Token = "0x6005774")]
    [Address(RVA = "0x1F15580", Offset = "0x1F13F80", VA = "0x181F15580")]
    public bool TryGetIcon(EFinalType iconType, bool isPvp, out Sprite icon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005774 token=0x6005774 RVA=0x1F15580");
    }

    [Token(Token = "0x6005775")]
    [Address(RVA = "0x1F155E0", Offset = "0x1F13FE0", VA = "0x181F155E0")]
    public bool TryGetBackground(EFinalType iconType, out Sprite icon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005775 token=0x6005775 RVA=0x1F155E0");
    }

    [Token(Token = "0x6005776")]
    [Address(RVA = "0x1F15820", Offset = "0x1F14220", VA = "0x181F15820")]
    public bool TryGetMusic(EFinalType musicType, out AudioClipConfig clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005776 token=0x6005776 RVA=0x1F15820");
    }

    [Token(Token = "0x6005777")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public FinalStatisticSceneSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005777 token=0x6005777 RVA=0x6C3700");
    }
}
