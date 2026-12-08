// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Achievements;
using EFT.Dialogs;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.UI;
using EFT.UI.Insurance;
using EFT.Utilities;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2002041")]
internal sealed class HideoutGame : BaseLocalGame<HideoutPlayerOwner>
{
    [Serializable]
    [Token(Token = "0x2002042")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400BB5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400BB60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<float> _003C_003E9__6_0;

        [Token(Token = "0x400BB61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<float> _003C_003E9__6_1;

        [Token(Token = "0x600D04B")]
        [Address(RVA = "0xB0DAC0", Offset = "0xB0C4C0", VA = "0x180B0DAC0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D04B token=0x600D04B RVA=0xB0DAC0");
        }

        [Token(Token = "0x600D04C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D04C token=0x600D04C RVA=0x6C2000");
        }

        [Token(Token = "0x600D04D")]
        [Address(RVA = "0xB0DB60", Offset = "0xB0C560", VA = "0x180B0DB60")]
        internal float _003CPlayerFactory_003Eb__6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D04D token=0x600D04D RVA=0xB0DB60");
        }

        [Token(Token = "0x600D04E")]
        [Address(RVA = "0xB0DC60", Offset = "0xB0C660", VA = "0x180B0DC60")]
        internal float _003CPlayerFactory_003Eb__6_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D04E token=0x600D04E RVA=0xB0DC60");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002043")]
    [CompilerGenerated]
    private struct _003CDisposeAsync_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x400BB62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BB63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BB64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutGame _003C_003E4__this;

        [Token(Token = "0x400BB65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D04F")]
        [Address(RVA = "0xB0DD60", Offset = "0xB0C760", VA = "0x180B0DD60", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D04F token=0x600D04F RVA=0xB0DD60");
        }

        [Token(Token = "0x600D050")]
        [Address(RVA = "0xB0E110", Offset = "0xB0CB10", VA = "0x180B0E110", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D050 token=0x600D050 RVA=0xB0E110");
        }
    }

    [Token(Token = "0x2002044")]
    [CompilerGenerated]
    private sealed class _003CInitSessionUI_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400BB66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400BB67")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400BB68")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutGame _003C_003E4__this;

        [Token(Token = "0x17001E23")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600D054")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D054 token=0x600D054 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001E24")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600D056")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D056 token=0x600D056 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600D051")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CInitSessionUI_003Ed__7(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D051 token=0x600D051 RVA=0x6C2010");
        }

        [Token(Token = "0x600D052")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D052 token=0x600D052 RVA=0x6C2000");
        }

        [Token(Token = "0x600D053")]
        [Address(RVA = "0xB0E170", Offset = "0xB0CB70", VA = "0x180B0E170", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D053 token=0x600D053 RVA=0xB0E170");
        }

        [Token(Token = "0x600D055")]
        [Address(RVA = "0xB0E3A0", Offset = "0xB0CDA0", VA = "0x180B0E3A0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D055 token=0x600D055 RVA=0xB0E3A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002045")]
    [CompilerGenerated]
    private struct _003CPlayerFactory_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x400BB69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BB6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<LocalPlayer> _003C_003Et__builder;

        [Token(Token = "0x400BB6B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GameWorld gameWorld;

        [Token(Token = "0x400BB6C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int playerId;

        [Token(Token = "0x400BB6D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public Vector3 position;

        [Token(Token = "0x400BB6E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Quaternion rotation;

        [Token(Token = "0x400BB6F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public Profile profile;

        [Token(Token = "0x400BB70")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public HideoutGame _003C_003E4__this;

        [Token(Token = "0x400BB71")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public Player.EUpdateMode armsUpdateMode;

        [Token(Token = "0x400BB72")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<HideoutPlayer> _003C_003Eu__1;

        [Token(Token = "0x600D057")]
        [Address(RVA = "0xB0E3E0", Offset = "0xB0CDE0", VA = "0x180B0E3E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D057 token=0x600D057 RVA=0xB0E3E0");
        }

        [Token(Token = "0x600D058")]
        [Address(RVA = "0xB0EB80", Offset = "0xB0D580", VA = "0x180B0EB80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D058 token=0x600D058 RVA=0xB0EB80");
        }
    }

    [Token(Token = "0x400BB5A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private OfflineInventoryController _originalInventory;

    [Token(Token = "0x400BB5B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private OfflineHealthController _healthController;

    [Token(Token = "0x400BB5C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private QuestController _questController;

    [Token(Token = "0x400BB5D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private AchievementsController _achievementsController;

    [Token(Token = "0x400BB5E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private ClientDialogController _dialogController;

    [Token(Token = "0x600D042")]
    [Address(RVA = "0xB0CE80", Offset = "0xB0B880", VA = "0x180B0CE80")]
    internal static HideoutGame Create(
        IInputTree inputTree,
        GameWorld gameWorld,
        Profile profile,
        OfflineInventoryController originalInventory,
        GameDateTime backendDateTime,
        InsuranceCompany insurance,
        GameUI gameUI,
        LocationSettings.Location location,
        TimeAndWeatherSettings timeAndWeather,
        WavesSettings wavesSettings,
        EDateTime dateTime,
        Callback<ExitStatus, TimeSpan, ClientMetrics> callback,
        float fixedDeltaTime,
        EUpdateQueue updateQueue,
        IEftSession backEndSession,
        OfflineHealthController healthController,
        ClientDialogController dialogController,
        QuestController questController,
        AchievementsController achievementsController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D042 token=0x600D042 RVA=0xB0CE80");
    }

    [Token(Token = "0x600D043")]
    [Address(RVA = "0xB0D200", Offset = "0xB0BC00", VA = "0x180B0D200", Slot = "32")]
    [AsyncStateMachine(typeof(_003CPlayerFactory_003Ed__6))]
    protected override Task<LocalPlayer> PlayerFactory(
        GameWorld gameWorld,
        int playerId,
        Vector3 position,
        Quaternion rotation,
        string layerName,
        string prefix,
        EPointOfView pointOfView,
        Profile profile,
        bool aiControl,
        EUpdateQueue updateQueue,
        Player.EUpdateMode armsUpdateMode,
        Player.EUpdateMode bodyUpdateMode,
        CharacterControllerSpawner.Mode characterControllerMode,
        Func<float> getSensitivity,
        Func<float> getAimingSensitivity,
        IStatisticsManager statisticsManager,
        IEftSession session,
        ELocalMode localMode
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D043 token=0x600D043 RVA=0xB0D200");
    }

    [Token(Token = "0x600D044")]
    [Address(RVA = "0xB0D490", Offset = "0xB0BE90", VA = "0x180B0D490", Slot = "31")]
    [IteratorStateMachine(typeof(_003CInitSessionUI_003Ed__7))]
    protected override IEnumerator InitSessionUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D044 token=0x600D044 RVA=0xB0D490");
    }

    [Token(Token = "0x600D045")]
    [Address(RVA = "0xB0D530", Offset = "0xB0BF30", VA = "0x180B0D530", Slot = "37")]
    protected override void SessionRun()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D045 token=0x600D045 RVA=0xB0D530");
    }

    [Token(Token = "0x600D046")]
    [Address(RVA = "0xB0D600", Offset = "0xB0C000", VA = "0x180B0D600", Slot = "33")]
    protected override void LocalLeaveGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D046 token=0x600D046 RVA=0xB0D600");
    }

    [Token(Token = "0x600D047")]
    [Address(RVA = "0xB0D680", Offset = "0xB0C080", VA = "0x180B0D680")]
    [AsyncStateMachine(typeof(_003CDisposeAsync_003Ed__10))]
    private Task DisposeAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D047 token=0x600D047 RVA=0xB0D680");
    }

    [Token(Token = "0x600D048")]
    [Address(RVA = "0xB0D830", Offset = "0xB0C230", VA = "0x180B0D830", Slot = "9")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D048 token=0x600D048 RVA=0xB0D830");
    }

    [Token(Token = "0x600D049")]
    [Address(RVA = "0xB0DA70", Offset = "0xB0C470", VA = "0x180B0DA70")]
    public HideoutGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D049 token=0x600D049 RVA=0xB0DA70");
    }

    [Token(Token = "0x600D04A")]
    [Address(RVA = "0xB0DAB0", Offset = "0xB0C4B0", VA = "0x180B0DAB0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private void _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D04A token=0x600D04A RVA=0xB0DAB0");
    }
}
