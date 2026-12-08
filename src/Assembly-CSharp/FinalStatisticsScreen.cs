// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Audio.ConfiguredAudioPlayer;
using Comfort.Common;
using EFT;
using EFT.Achievements;
using EFT.InputSystem;
using EFT.Prestige;
using EFT.Quests;
using EFT.Settings;
using EFT.Settings.Game;
using EFT.UI;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000C95")]
public class FinalStatisticsScreen : StatedEftScreen<FinalStatisticsScreen.FinalStatisticController, FinalStatisticsScreen>
{
    [Token(Token = "0x2000C96")]
    public enum EFinalStatisticsIcon
    {
        [Token(Token = "0x4004B2D")]
        None,

        [Token(Token = "0x4004B2E")]
        CharacterLevel,

        [Token(Token = "0x4004B2F")]
        FavoriteWeapon,

        [Token(Token = "0x4004B30")]
        PrestigeLevel,

        [Token(Token = "0x4004B31")]
        KdRate,

        [Token(Token = "0x4004B32")]
        TotalPlayedTime,

        [Token(Token = "0x4004B33")]
        GameStyle,

        [Token(Token = "0x4004B34")]
        GameEdition,

        [Token(Token = "0x4004B35")]
        PMCEliminated,

        [Token(Token = "0x4004B36")]
        GameMode,

        [Token(Token = "0x4004B37")]
        ScavEliminated,

        [Token(Token = "0x4004B38")]
        TotalRaidCount,

        [Token(Token = "0x4004B39")]
        BossEliminated,

        [Token(Token = "0x4004B3A")]
        LongestWinStreak,

        [Token(Token = "0x4004B3B")]
        SurvivalRate,
    }

    [Token(Token = "0x2000C97")]
    public class FinalStatsArgs
    {
        [Token(Token = "0x4004B3C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public FinalStatisticSceneSettings SceneSettings;

        [Token(Token = "0x4004B3D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool IsPvPMode;

        [Token(Token = "0x4004B3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public EFinalType FinalType;

        [Token(Token = "0x4004B3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public int UnlockedFinalsCount;

        [Token(Token = "0x4004B40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public int TotalEndingsCount;

        [Token(Token = "0x4004B41")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string FavoriteWeapon;

        [Token(Token = "0x4004B42")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public int FavoriteWeaponKillCount;

        [Token(Token = "0x4004B43")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public int TotalRaids;

        [Token(Token = "0x4004B44")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public string SurvivalRate;

        [Token(Token = "0x4004B45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public int LongestSurvivalStreak;

        [Token(Token = "0x4004B46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        public int Deaths;

        [Token(Token = "0x4004B47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public AchievementsController AchievementsController;

        [Token(Token = "0x4004B48")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public QuestController QuestController;

        [Token(Token = "0x4004B49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public IEftSession Session;

        [Token(Token = "0x4004B4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public List<PrestigeReward> Rewards;

        [Token(Token = "0x4004B4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public EndingElement CurrentEnding;

        [Token(Token = "0x4004B4C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public string PlayerNickname;

        [Token(Token = "0x4004B4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public int PlayerLevel;

        [Token(Token = "0x4004B4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
        public int PrestigeLevel;

        [Token(Token = "0x4004B4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public TimeSpan TotalPlayTime;

        [Token(Token = "0x4004B50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public string GameEdition;

        [Token(Token = "0x4004B51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public string GameMode;

        [Token(Token = "0x4004B52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        public float KillDeathRatio;

        [Token(Token = "0x4004B53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        public string PlayStyle;

        [Token(Token = "0x4004B54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        public int PmcKills;

        [Token(Token = "0x4004B55")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
        public int SavageKills;

        [Token(Token = "0x4004B56")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        public int BossKills;

        [Token(Token = "0x4004B57")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
        public Profile Profile;

        [Token(Token = "0x60057AB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public FinalStatsArgs()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057AB token=0x60057AB RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000C98")]
    public sealed class FinalStatisticController : EftSequenceScreenController<FinalStatisticController, FinalStatisticsScreen>
    {
        [Token(Token = "0x4004B58")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        [CompilerGenerated]
        private readonly FinalStatsArgs FinalStatsArgs__BackingField;

        [Token(Token = "0x17000D57")]
        public FinalStatsArgs FinalStatsArgs
        {
            [Token(Token = "0x60057AC")]
            [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060057AC nativeRVA=0x7227C0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.FinalStatsArgs__BackingField;
            }
        }

        [Token(Token = "0x17000D58")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x60057AE")]
            [Address(RVA = "0xF18ED0", Offset = "0xF178D0", VA = "0x180F18ED0", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057AE token=0x60057AE RVA=0xF18ED0"); }
        }

        [Token(Token = "0x60057AD")]
        [Address(RVA = "0x1F1A280", Offset = "0x1F18C80", VA = "0x181F1A280")]
        public FinalStatisticController(FinalStatsArgs args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057AD token=0x60057AD RVA=0x1F1A280");
        }
    }

    [Token(Token = "0x2000C99")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x4004B59")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public FinalStatisticsScreen _003C_003E4__this;

        [Token(Token = "0x4004B5A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public FinalStatisticController controller;

        [Token(Token = "0x60057AF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057AF token=0x60057AF RVA=0x6C2000");
        }

        [Token(Token = "0x60057B0")]
        [Address(RVA = "0x1F1A310", Offset = "0x1F18D10", VA = "0x181F1A310")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057B0 token=0x60057B0 RVA=0x1F1A310");
        }
    }

    [Token(Token = "0x2000C9A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x4004B5B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public FinalStatisticsScreen _003C_003E4__this;

        [Token(Token = "0x4004B5C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public AudioClipConfig musicConfig;

        [Token(Token = "0x4004B5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GUISounds guiSounds;

        [Token(Token = "0x60057B1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057B1 token=0x60057B1 RVA=0x6C2000");
        }

        [Token(Token = "0x60057B2")]
        [Address(RVA = "0x1F1A3D0", Offset = "0x1F18DD0", VA = "0x181F1A3D0")]
        internal void _003CTryPlayFinalMusic_003Eg__PlayFinalMusic_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057B2 token=0x60057B2 RVA=0x1F1A3D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000C9B")]
    [CompilerGenerated]
    private struct _003CTryCloseScreen_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x4004B5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4004B5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4004B60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public FinalStatisticController controller;

        [Token(Token = "0x4004B61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public FinalStatisticsScreen _003C_003E4__this;

        [Token(Token = "0x4004B62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private FinalStatsArgs _003CfinalStats_003E5__2;

        [Token(Token = "0x4004B63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x4004B64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x60057B3")]
        [Address(RVA = "0x1F1A510", Offset = "0x1F18F10", VA = "0x181F1A510", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057B3 token=0x60057B3 RVA=0x1F1A510");
        }

        [Token(Token = "0x60057B4")]
        [Address(RVA = "0x1F1AE30", Offset = "0x1F19830", VA = "0x181F1AE30", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057B4 token=0x60057B4 RVA=0x1F1AE30");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000C9C")]
    [CompilerGenerated]
    private struct _003CTrySetEndingBackground_003Ed__15 : IAsyncStateMachine
    {
        [Token(Token = "0x4004B65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4004B66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4004B67")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IResult rewardResult;

        [Token(Token = "0x4004B68")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EFinalType finalType;

        [Token(Token = "0x4004B69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public IEftSession session;

        [Token(Token = "0x4004B6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Profile profile;

        [Token(Token = "0x4004B6B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private EEnvironmentUIType _003CnewEnvType_003E5__2;

        [Token(Token = "0x4004B6C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private SettingsManager.SettingsWithController<GameSettingsGroup, GameSettingsController> _003CgameSettings_003E5__3;

        [Token(Token = "0x4004B6D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x4004B6E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x60057B5")]
        [Address(RVA = "0x1F1AE90", Offset = "0x1F19890", VA = "0x181F1AE90", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057B5 token=0x60057B5 RVA=0x1F1AE90");
        }

        [Token(Token = "0x60057B6")]
        [Address(RVA = "0x1F1B530", Offset = "0x1F19F30", VA = "0x181F1B530", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057B6 token=0x60057B6 RVA=0x1F1B530");
        }
    }

    [Token(Token = "0x4004B25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private FinalStatisticScreenStage[] _stages;

    [Token(Token = "0x4004B26")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    protected FinalStatisticSceneSettings _finalStatisticSceneSettings;

    [Token(Token = "0x4004B27")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x4004B28")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    protected Image _pveGlow;

    [Token(Token = "0x4004B29")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    protected Image _pvpGlow;

    [Token(Token = "0x4004B2A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private int _backgroundMusicMinVolumeIndex;

    [Token(Token = "0x4004B2B")]
    public const float ANIMATION_SPEED_FACTOR = 2f;

    [Token(Token = "0x600579E")]
    [Address(RVA = "0x1F18A80", Offset = "0x1F17480", VA = "0x181F18A80", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600579E token=0x600579E RVA=0x1F18A80");
    }

    [Token(Token = "0x600579F")]
    [Address(RVA = "0x1F18A90", Offset = "0x1F17490", VA = "0x181F18A90", Slot = "25")]
    public override void Show(FinalStatisticController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600579F token=0x600579F RVA=0x1F18A90");
    }

    [Token(Token = "0x60057A0")]
    [Address(RVA = "0x1F19340", Offset = "0x1F17D40", VA = "0x181F19340")]
    [AsyncStateMachine(typeof(_003CTryCloseScreen_003Ed__12))]
    private Task TryCloseScreen(FinalStatisticController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057A0 token=0x60057A0 RVA=0x1F19340");
    }

    [Token(Token = "0x60057A1")]
    [Address(RVA = "0x1F19550", Offset = "0x1F17F50", VA = "0x181F19550")]
    private static void ApplyObtainedEnding(FinalStatsArgs finalStats)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057A1 token=0x60057A1 RVA=0x1F19550");
    }

    [Token(Token = "0x60057A2")]
    [Address(RVA = "0x1F19790", Offset = "0x1F18190", VA = "0x181F19790")]
    private static void AddAvailableEnding(EndingInfo ending, MongoID endingId, bool isPve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057A2 token=0x60057A2 RVA=0x1F19790");
    }

    [Token(Token = "0x60057A3")]
    [Address(RVA = "0x1F19BE0", Offset = "0x1F185E0", VA = "0x181F19BE0")]
    [AsyncStateMachine(typeof(_003CTrySetEndingBackground_003Ed__15))]
    private static Task TrySetEndingBackground(IResult rewardResult, EFinalType finalType, IEftSession session, Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057A3 token=0x60057A3 RVA=0x1F19BE0");
    }

    [Token(Token = "0x60057A4")]
    [Address(RVA = "0xE41B50", Offset = "0xE40550", VA = "0x180E41B50", Slot = "27")]
    protected override bool CanGoBackOnState(int stateIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057A4 token=0x60057A4 RVA=0xE41B50");
    }

    [Token(Token = "0x60057A5")]
    [Address(RVA = "0x1F19E60", Offset = "0x1F18860", VA = "0x181F19E60", Slot = "32")]
    protected override bool ForceDisablePreviousButton(int stateIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057A5 token=0x60057A5 RVA=0x1F19E60");
    }

    [Token(Token = "0x60057A6")]
    [Address(RVA = "0x1F19EC0", Offset = "0x1F188C0", VA = "0x181F19EC0")]
    [ContextMenu("TEST")]
    private void Test()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057A6 token=0x60057A6 RVA=0x1F19EC0");
    }

    [Token(Token = "0x60057A7")]
    [Address(RVA = "0x1F19F50", Offset = "0x1F18950", VA = "0x181F19F50", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057A7 token=0x60057A7 RVA=0x1F19F50");
    }

    [Token(Token = "0x60057A8")]
    [Address(RVA = "0x1F19FE0", Offset = "0x1F189E0", VA = "0x181F19FE0")]
    private void TryPlayFinalMusic(EFinalType finalType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057A8 token=0x60057A8 RVA=0x1F19FE0");
    }

    [Token(Token = "0x60057A9")]
    [Address(RVA = "0x1F1A130", Offset = "0x1F18B30", VA = "0x181F1A130")]
    private void FadeOutBackgroundMusic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057A9 token=0x60057A9 RVA=0x1F1A130");
    }

    [Token(Token = "0x60057AA")]
    [Address(RVA = "0x1F1A180", Offset = "0x1F18B80", VA = "0x181F1A180")]
    public FinalStatisticsScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057AA token=0x60057AA RVA=0x1F1A180");
    }
}
