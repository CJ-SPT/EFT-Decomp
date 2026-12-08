// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Prestige;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Prestige;

[Token(Token = "0x2003DF2")]
[UsedImplicitly]
public sealed class PrestigeRewardDetailsView : UIElement
{
    [Token(Token = "0x4014006")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _image;

    [Token(Token = "0x4014007")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TMP_Text _rewardType;

    [Token(Token = "0x4014008")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TMP_Text _rewardName;

    [Token(Token = "0x4014009")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private RewardGameModeView _gameModeTemplate;

    [Token(Token = "0x401400A")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Transform _gameModesContainer;

    [Token(Token = "0x401400B")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Button _infoButton;

    [Token(Token = "0x401400C")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Button _soundButton;

    [Token(Token = "0x401400D")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Button _playButton;

    [Token(Token = "0x401400E")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TMP_Text _description;

    [Token(Token = "0x401400F")]
    [FieldOffset(Offset = "0xB8")]
    private PrestigeReward _reward;

    [Token(Token = "0x4014010")]
    [FieldOffset(Offset = "0xC0")]
    private Dictionary<PrestigeReward.ERewardGameMode, RewardGameModeView> _gameModes;

    [Token(Token = "0x6017886")]
    [Address(RVA = "0x17DBB20", Offset = "0x17DA520", VA = "0x1817DBB20")]
    public void Show(PrestigeReward reward, IImageLoader session, bool bigImage = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017886 token=0x6017886 RVA=0x17DBB20");
    }

    [Token(Token = "0x6017887")]
    [Address(RVA = "0x17DC680", Offset = "0x17DB080", VA = "0x1817DC680")]
    private void SetupActionButtons()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017887 token=0x6017887 RVA=0x17DC680");
    }

    [Token(Token = "0x6017888")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public PrestigeRewardDetailsView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017888 token=0x6017888 RVA=0xBD6320");
    }
}
