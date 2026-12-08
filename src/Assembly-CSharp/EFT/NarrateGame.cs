// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Achievements;
using EFT.CameraControl;
using EFT.Dialogs;
using EFT.InputSystem;
using EFT.Quests;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2002055")]
internal class NarrateGame : AbstractGame
{
    [Serializable]
    [Token(Token = "0x2002056")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400BBB2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400BBB3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<float> _003C_003E9__26_0;

        [Token(Token = "0x400BBB4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<float> _003C_003E9__26_1;

        [Token(Token = "0x600D0B0")]
        [Address(RVA = "0xB168B0", Offset = "0xB152B0", VA = "0x180B168B0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0B0 token=0x600D0B0 RVA=0xB168B0");
        }

        [Token(Token = "0x600D0B1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0B1 token=0x600D0B1 RVA=0x6C2000");
        }

        [Token(Token = "0x600D0B2")]
        [Address(RVA = "0xB16950", Offset = "0xB15350", VA = "0x180B16950")]
        internal float _003CPlayerFactory_003Eb__26_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0B2 token=0x600D0B2 RVA=0xB16950");
        }

        [Token(Token = "0x600D0B3")]
        [Address(RVA = "0xB16A50", Offset = "0xB15450", VA = "0x180B16A50")]
        internal float _003CPlayerFactory_003Eb__26_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0B3 token=0x600D0B3 RVA=0xB16A50");
        }
    }

    [Token(Token = "0x2002057")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass22_0
    {
        [Token(Token = "0x400BBB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IInputTree inputTree;

        [Token(Token = "0x400BBB6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public IEftSession backEndSession;

        [Token(Token = "0x400BBB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GameUI gameUI;

        [Token(Token = "0x400BBB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public NarrateGame game;

        [Token(Token = "0x600D0B4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass22_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0B4 token=0x600D0B4 RVA=0x6C2000");
        }

        [Token(Token = "0x600D0B5")]
        [Address(RVA = "0xB16B50", Offset = "0xB15550", VA = "0x180B16B50")]
        internal NarratePlayerOwner _003CCreate_003Eb__0(LocalPlayer player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0B5 token=0x600D0B5 RVA=0xB16B50");
        }
    }

    [Token(Token = "0x2002058")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass22_1
    {
        [Token(Token = "0x400BBB9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public NarratePlayerOwner owner;

        [Token(Token = "0x400BBBA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass22_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x600D0B6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass22_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0B6 token=0x600D0B6 RVA=0x6C2000");
        }

        [Token(Token = "0x600D0B7")]
        [Address(RVA = "0xB16D50", Offset = "0xB15750", VA = "0x180B16D50")]
        internal void _003CCreate_003Eg__StopGame_007C1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0B7 token=0x600D0B7 RVA=0xB16D50");
        }
    }

    [Token(Token = "0x2002059")]
    [CompilerGenerated]
    private sealed class _003CAdjustCameraRoutine_003Ed__30 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400BBBB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400BBBC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400BBBD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public NarrateGame _003C_003E4__this;

        [Token(Token = "0x17001E36")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600D0BB")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0BB token=0x600D0BB RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001E37")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600D0BD")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0BD token=0x600D0BD RVA=0x765DD0"); }
        }

        [Token(Token = "0x600D0B8")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CAdjustCameraRoutine_003Ed__30(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0B8 token=0x600D0B8 RVA=0x6C2010");
        }

        [Token(Token = "0x600D0B9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0B9 token=0x600D0B9 RVA=0x6C2000");
        }

        [Token(Token = "0x600D0BA")]
        [Address(RVA = "0xB16E90", Offset = "0xB15890", VA = "0x180B16E90", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0BA token=0x600D0BA RVA=0xB16E90");
        }

        [Token(Token = "0x600D0BC")]
        [Address(RVA = "0xB173C0", Offset = "0xB15DC0", VA = "0x180B173C0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0BC token=0x600D0BC RVA=0xB173C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200205A")]
    [CompilerGenerated]
    private struct _003CDisposeAsync_003Ed__33 : IAsyncStateMachine
    {
        [Token(Token = "0x400BBBE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BBBF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BBC0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public NarrateGame _003C_003E4__this;

        [Token(Token = "0x400BBC1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D0BE")]
        [Address(RVA = "0xB17400", Offset = "0xB15E00", VA = "0x180B17400", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0BE token=0x600D0BE RVA=0xB17400");
        }

        [Token(Token = "0x600D0BF")]
        [Address(RVA = "0xB176F0", Offset = "0xB160F0", VA = "0x180B176F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0BF token=0x600D0BF RVA=0xB176F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200205B")]
    [CompilerGenerated]
    private struct _003CPlayerFactory_003Ed__26 : IAsyncStateMachine
    {
        [Token(Token = "0x400BBC2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BBC3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<LocalPlayer> _003C_003Et__builder;

        [Token(Token = "0x400BBC4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public NarrateGame _003C_003E4__this;

        [Token(Token = "0x400BBC5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<NarratePlayer> _003C_003Eu__1;

        [Token(Token = "0x600D0C0")]
        [Address(RVA = "0xB17750", Offset = "0xB16150", VA = "0x180B17750", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0C0 token=0x600D0C0 RVA=0xB17750");
        }

        [Token(Token = "0x600D0C1")]
        [Address(RVA = "0xB17F60", Offset = "0xB16960", VA = "0x180B17F60", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0C1 token=0x600D0C1 RVA=0xB17F60");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200205C")]
    [CompilerGenerated]
    private struct _003CRun_003Ed__27 : IAsyncStateMachine
    {
        [Token(Token = "0x400BBC6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BBC7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BBC8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public NarrateGame _003C_003E4__this;

        [Token(Token = "0x400BBC9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<LocalPlayer> _003C_003Eu__1;

        [Token(Token = "0x600D0C2")]
        [Address(RVA = "0xB17FD0", Offset = "0xB169D0", VA = "0x180B17FD0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0C2 token=0x600D0C2 RVA=0xB17FD0");
        }

        [Token(Token = "0x600D0C3")]
        [Address(RVA = "0xB18750", Offset = "0xB17150", VA = "0x180B18750", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0C3 token=0x600D0C3 RVA=0xB18750");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200205D")]
    [CompilerGenerated]
    private struct _003CStop_003Ed__32 : IAsyncStateMachine
    {
        [Token(Token = "0x400BBCA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BBCB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BBCC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public NarrateGame _003C_003E4__this;

        [Token(Token = "0x400BBCD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D0C4")]
        [Address(RVA = "0xB187B0", Offset = "0xB171B0", VA = "0x180B187B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0C4 token=0x600D0C4 RVA=0xB187B0");
        }

        [Token(Token = "0x600D0C5")]
        [Address(RVA = "0xB18C60", Offset = "0xB17660", VA = "0x180B18C60", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0C5 token=0x600D0C5 RVA=0xB18C60");
        }
    }

    [Token(Token = "0x400BBA6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private GameWorld _gameWorld;

    [Token(Token = "0x400BBA7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private IEftSession _backEnd;

    [Token(Token = "0x400BBA8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private Action _callback;

    [Token(Token = "0x400BBA9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private Func<LocalPlayer, NarratePlayerOwner> _ownerFactory;

    [Token(Token = "0x400BBAA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private GameUI _gameUI;

    [Token(Token = "0x400BBAB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private Profile _profile;

    [Token(Token = "0x400BBAC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private StaticCameraObservationPoint _observationPoint;

    [Token(Token = "0x400BBAD")]
    private const float FOV = 55f;

    [Token(Token = "0x400BBAE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private EftGamePlayerOwner PlayerOwner__BackingField;

    [Token(Token = "0x400BBAF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private QuestController _questController;

    [Token(Token = "0x400BBB0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private AchievementsController _achievementsController;

    [Token(Token = "0x400BBB1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private BaseTraderDialogController _dialogController;

    [Token(Token = "0x17001E30")]
    public EftGamePlayerOwner PlayerOwner
    {
        [Token(Token = "0x600D09D")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D09D nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerOwner__BackingField;
        }
        [Token(Token = "0x600D09E")]
        [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D09E token=0x600D09E RVA=0x722AA0"); }
    }

    [Token(Token = "0x17001E31")]
    public override string LocationObjectId
    {
        [Token(Token = "0x600D09F")]
        [Address(RVA = "0xA8D1C0", Offset = "0xA8BBC0", VA = "0x180A8D1C0", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D09F token=0x600D09F RVA=0xA8D1C0"); }
    }

    [Token(Token = "0x17001E32")]
    public override string LocationId
    {
        [Token(Token = "0x600D0A0")]
        [Address(RVA = "0xA8D1C0", Offset = "0xA8BBC0", VA = "0x180A8D1C0", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0A0 token=0x600D0A0 RVA=0xA8D1C0"); }
    }

    [Token(Token = "0x17001E33")]
    protected override GameUI GameUi
    {
        [Token(Token = "0x600D0A1")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "18")]
        get
        {
            // Reimplemented token=0x0600D0A1 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._gameUI;
        }
    }

    [Token(Token = "0x17001E34")]
    protected override string ProfileId
    {
        [Token(Token = "0x600D0A2")]
        [Address(RVA = "0xB15080", Offset = "0xB13A80", VA = "0x180B15080", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0A2 token=0x600D0A2 RVA=0xB15080"); }
    }

    [Token(Token = "0x17001E35")]
    protected override int RaidID
    {
        [Token(Token = "0x600D0A3")]
        [Address(RVA = "0xB150A0", Offset = "0xB13AA0", VA = "0x180B150A0", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0A3 token=0x600D0A3 RVA=0xB150A0"); }
    }

    [Token(Token = "0x600D0A4")]
    [Address(RVA = "0xB150D0", Offset = "0xB13AD0", VA = "0x180B150D0")]
    public static NarrateGame Create(
        IInputTree inputTree,
        GameWorld gameWorld,
        GameUI gameUI,
        Action callback,
        float fixedDeltaTime,
        EUpdateQueue updateQueue,
        IEftSession backEndSession,
        MainMenuShowOperation mainMenuShowOperation
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0A4 token=0x600D0A4 RVA=0xB150D0");
    }

    [Token(Token = "0x600D0A5")]
    [Address(RVA = "0xB157C0", Offset = "0xB141C0", VA = "0x180B157C0")]
    [AsyncStateMachine(typeof(_003CPlayerFactory_003Ed__26))]
    private Task<LocalPlayer> PlayerFactory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0A5 token=0x600D0A5 RVA=0xB157C0");
    }

    [Token(Token = "0x600D0A6")]
    [Address(RVA = "0xB15940", Offset = "0xB14340", VA = "0x180B15940")]
    [AsyncStateMachine(typeof(_003CRun_003Ed__27))]
    public Task Run()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0A6 token=0x600D0A6 RVA=0xB15940");
    }

    [Token(Token = "0x600D0A7")]
    [Address(RVA = "0xB15AF0", Offset = "0xB144F0", VA = "0x180B15AF0")]
    public void Move()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0A7 token=0x600D0A7 RVA=0xB15AF0");
    }

    [Token(Token = "0x600D0A8")]
    [Address(RVA = "0xB15EC0", Offset = "0xB148C0", VA = "0x180B15EC0")]
    public static bool TryGetObservationPoint(out StaticCameraObservationPoint observationPoint, out Transform observationTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0A8 token=0x600D0A8 RVA=0xB15EC0");
    }

    [Token(Token = "0x600D0A9")]
    [Address(RVA = "0xB160E0", Offset = "0xB14AE0", VA = "0x180B160E0")]
    [IteratorStateMachine(typeof(_003CAdjustCameraRoutine_003Ed__30))]
    private IEnumerator AdjustCameraRoutine(PlayerCameraController cameraController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0A9 token=0x600D0A9 RVA=0xB160E0");
    }

    [Token(Token = "0x600D0AA")]
    [Address(RVA = "0xB16180", Offset = "0xB14B80", VA = "0x180B16180")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0AA token=0x600D0AA RVA=0xB16180");
    }

    [Token(Token = "0x600D0AB")]
    [Address(RVA = "0xB16300", Offset = "0xB14D00", VA = "0x180B16300")]
    [AsyncStateMachine(typeof(_003CStop_003Ed__32))]
    public Task Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0AB token=0x600D0AB RVA=0xB16300");
    }

    [Token(Token = "0x600D0AC")]
    [Address(RVA = "0xB164B0", Offset = "0xB14EB0", VA = "0x180B164B0")]
    [AsyncStateMachine(typeof(_003CDisposeAsync_003Ed__33))]
    private Task DisposeAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0AC token=0x600D0AC RVA=0xB164B0");
    }

    [Token(Token = "0x600D0AD")]
    [Address(RVA = "0xB16660", Offset = "0xB15060", VA = "0x180B16660", Slot = "9")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0AD token=0x600D0AD RVA=0xB16660");
    }

    [Token(Token = "0x600D0AE")]
    [Address(RVA = "0xB168A0", Offset = "0xB152A0", VA = "0x180B168A0")]
    public NarrateGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0AE token=0x600D0AE RVA=0xB168A0");
    }

    [Token(Token = "0x600D0AF")]
    [Address(RVA = "0xB0DAB0", Offset = "0xB0C4B0", VA = "0x180B0DAB0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private void _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0AF token=0x600D0AF RVA=0xB0DAB0");
    }
}
