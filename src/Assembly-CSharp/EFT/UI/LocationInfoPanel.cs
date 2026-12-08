// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.UI.Matchmaker;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003983")]
public sealed class LocationInfoPanel : UIElement
{
    [Serializable]
    [Token(Token = "0x2003984")]
    public class SpecialInfo
    {
        [Token(Token = "0x4012877")]
        [FieldOffset(Offset = "0x10")]
        public Sprite banner;

        [Token(Token = "0x4012878")]
        [FieldOffset(Offset = "0x18")]
        public string name;

        [Token(Token = "0x4012879")]
        [FieldOffset(Offset = "0x20")]
        public string description;

        [Token(Token = "0x6015FDD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SpecialInfo()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FDD token=0x6015FDD RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2003985")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401287A")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401287B")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BossLocationSpawn, bool> _003C_003E9__29_0;

        [Token(Token = "0x401287C")]
        [FieldOffset(Offset = "0x10")]
        public static Func<BossLocationSpawn, bool> _003C_003E9__29_1;

        [Token(Token = "0x6015FDE")]
        [Address(RVA = "0x15C0150", Offset = "0x15BEB50", VA = "0x1815C0150")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FDE token=0x6015FDE RVA=0x15C0150");
        }

        [Token(Token = "0x6015FDF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FDF token=0x6015FDF RVA=0x6C2000");
        }

        [Token(Token = "0x6015FE0")]
        [Address(RVA = "0x15C01F0", Offset = "0x15BEBF0", VA = "0x1815C01F0")]
        internal bool _003CSet_003Eb__29_0(BossLocationSpawn x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FE0 token=0x6015FE0 RVA=0x15C01F0");
        }

        [Token(Token = "0x6015FE1")]
        [Address(RVA = "0x15C0210", Offset = "0x15BEC10", VA = "0x1815C0210")]
        internal bool _003CSet_003Eb__29_1(BossLocationSpawn x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FE1 token=0x6015FE1 RVA=0x15C0210");
        }
    }

    [Token(Token = "0x2003986")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass32_0
    {
        [Token(Token = "0x401287D")]
        [FieldOffset(Offset = "0x10")]
        public LocationInfoPanel _003C_003E4__this;

        [Token(Token = "0x401287E")]
        [FieldOffset(Offset = "0x18")]
        public ESideType playerSide;

        [Token(Token = "0x6015FE2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass32_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FE2 token=0x6015FE2 RVA=0x6C2000");
        }

        [Token(Token = "0x6015FE3")]
        [Address(RVA = "0x15C0230", Offset = "0x15BEC30", VA = "0x1815C0230")]
        internal void _003CSetupPveServerModeToggle_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FE3 token=0x6015FE3 RVA=0x15C0230");
        }
    }

    [Token(Token = "0x401285B")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private CustomTextMeshProUGUI _name;

    [Token(Token = "0x401285C")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _lockedPanel;

    [Token(Token = "0x401285D")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CustomTextMeshProUGUI _availableOnLevelLabel;

    [Token(Token = "0x401285E")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _watchIntro;

    [Token(Token = "0x401285F")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Sprite _defaultImage;

    [Token(Token = "0x4012860")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Image _banner;

    [Token(Token = "0x4012861")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private CustomTextMeshProUGUI _description;

    [Token(Token = "0x4012862")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private CustomTextMeshProUGUI _area;

    [Token(Token = "0x4012863")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private CustomTextMeshProUGUI _playTime;

    [Token(Token = "0x4012864")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private CustomTextMeshProUGUI _difficulty;

    [Token(Token = "0x4012865")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private CustomTextMeshProUGUI _players;

    [Token(Token = "0x4012866")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private GameObject _boss;

    [Token(Token = "0x4012867")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private ZombieEventLocationInfectionInfo _infectionInfo;

    [Token(Token = "0x4012868")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private LocationWarningPanel _warningPanel;

    [Token(Token = "0x4012869")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private LocationWarningPanel _levelWarningPanel;

    [Token(Token = "0x401286A")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private GameObject _bottomPanel;

    [Token(Token = "0x401286B")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private Dictionary<int, SpecialInfo> _specialInfos;

    [Token(Token = "0x401286C")]
    [FieldOffset(Offset = "0xF8")]
    [Space]
    [Header("PveServerMode")]
    [SerializeField]
    private GameObject _pveServerModePanel;

    [Token(Token = "0x401286D")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private UpdatableToggle _onlineModeToggle;

    [Token(Token = "0x401286E")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private UiElementBlocker _pveServerModeBlocker;

    [Token(Token = "0x401286F")]
    [FieldOffset(Offset = "0x110")]
    private LocationSettings.Location _location;

    [Token(Token = "0x4012870")]
    [FieldOffset(Offset = "0x118")]
    private MatchmakerPlayersController _matchmaker;

    [Token(Token = "0x4012871")]
    [FieldOffset(Offset = "0x120")]
    private RaidSettings _raidSettings;

    [Token(Token = "0x4012872")]
    [FieldOffset(Offset = "0x128")]
    private IEftSession _session;

    [Token(Token = "0x4012873")]
    [FieldOffset(Offset = "0x130")]
    private ESideType _chosenSideType;

    [Token(Token = "0x4012874")]
    [FieldOffset(Offset = "0x134")]
    private bool _unavailableByPmcLevel;

    [Token(Token = "0x4012875")]
    [FieldOffset(Offset = "0x135")]
    private bool _unavailableByQuest;

    [Token(Token = "0x4012876")]
    [FieldOffset(Offset = "0x138")]
    private readonly ZombieEventLocationInfectionController _infectionController;

    [Token(Token = "0x6015FD3")]
    [Address(RVA = "0x15BE6B0", Offset = "0x15BD0B0", VA = "0x1815BE6B0")]
    public void Set(
        [CanBeNull] LocationSettings.Location location,
        ESideType chosenSideType,
        int selfLevel,
        int minPlayerLevel,
        int maxPlayerLevel,
        bool unlockedForPlayer,
        EGameMode gameMode,
        MatchmakerPlayersController matchmaker,
        RaidSettings raidSettings,
        IEftSession session
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FD3 token=0x6015FD3 RVA=0x15BE6B0");
    }

    [Token(Token = "0x6015FD4")]
    [Address(RVA = "0x15BF180", Offset = "0x15BDB80", VA = "0x1815BF180")]
    private void UpdateSeasonalInfectionInfo(LocationSettings.Location location, LocationSettings locationSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FD4 token=0x6015FD4 RVA=0x15BF180");
    }

    [Token(Token = "0x6015FD5")]
    [Address(RVA = "0x15BF2A0", Offset = "0x15BDCA0", VA = "0x1815BF2A0")]
    private bool IsLocationForcedInRaidMode(ESideType playerSide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FD5 token=0x6015FD5 RVA=0x15BF2A0");
    }

    [Token(Token = "0x6015FD6")]
    [Address(RVA = "0x15BF2E0", Offset = "0x15BDCE0", VA = "0x1815BF2E0")]
    private void SetupPveServerModeToggle(bool isPve, ESideType playerSide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FD6 token=0x6015FD6 RVA=0x15BF2E0");
    }

    [Token(Token = "0x6015FD7")]
    [Address(RVA = "0x15BF6A0", Offset = "0x15BE0A0", VA = "0x1815BF6A0")]
    private void HandlePveServerModeBlock(ESideType playerSide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FD7 token=0x6015FD7 RVA=0x15BF6A0");
    }

    [Token(Token = "0x6015FD8")]
    [Address(RVA = "0x15BF8F0", Offset = "0x15BE2F0", VA = "0x1815BF8F0")]
    private void HandleOnlineModeToggle(bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FD8 token=0x6015FD8 RVA=0x15BF8F0");
    }

    [Token(Token = "0x6015FD9")]
    [Address(RVA = "0x15BFA30", Offset = "0x15BE430", VA = "0x1815BFA30")]
    public void SetSpecial(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FD9 token=0x6015FD9 RVA=0x15BFA30");
    }

    [Token(Token = "0x6015FDA")]
    [Address(RVA = "0x15BFC40", Offset = "0x15BE640", VA = "0x1815BFC40")]
    private void SetDefault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FDA token=0x6015FDA RVA=0x15BFC40");
    }

    [Token(Token = "0x6015FDB")]
    [Address(RVA = "0x15BFDC0", Offset = "0x15BE7C0", VA = "0x1815BFDC0")]
    private string GetUnavailableText(LocationSettings.Location location, bool unavailableByQuest, bool unavailableByLevel, ESideType side)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FDB token=0x6015FDB RVA=0x15BFDC0");
    }

    [Token(Token = "0x6015FDC")]
    [Address(RVA = "0x15C0010", Offset = "0x15BEA10", VA = "0x1815C0010")]
    public LocationInfoPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FDC token=0x6015FDC RVA=0x15C0010");
    }
}
