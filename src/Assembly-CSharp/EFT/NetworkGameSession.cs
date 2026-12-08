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
using BattlEye;
using Comfort.Common;
using EFT.GlobalEvents;
using EFT.Network;
using EFT.UI.Matchmaker;
using Il2CppDummyDll;
using Mirror;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2002090")]
internal class NetworkGameSession
    : AbstractGameSession,
        ConnectionClient.ISession,
        INetworkGameSession,
        IAbstractSession,
        IBattlEyeClientRequestHandler
{
    [Token(Token = "0x2002091")]
    private sealed class AnticheatLogger : AbstractLogger
    {
        [Token(Token = "0x600D2A0")]
        [Address(RVA = "0xB2C520", Offset = "0xB2AF20", VA = "0x180B2C520")]
        internal AnticheatLogger()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2A0 token=0x600D2A0 RVA=0xB2C520");
        }
    }

    [Token(Token = "0x2002092")]
    private sealed class ResourcesLogger : AbstractLogger
    {
        [Token(Token = "0x600D2A1")]
        [Address(RVA = "0xB2C5A0", Offset = "0xB2AFA0", VA = "0x180B2C5A0")]
        internal ResourcesLogger()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2A1 token=0x600D2A1 RVA=0xB2C5A0");
        }
    }

    [Token(Token = "0x2002093")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400BCD0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Action _003C0_003E__Unload;
    }

    [Serializable]
    [Token(Token = "0x2002094")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400BCD1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400BCD2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<InitLevelProgress, float> _003C_003E9__66_1;

        [Token(Token = "0x600D2A2")]
        [Address(RVA = "0xB2C620", Offset = "0xB2B020", VA = "0x180B2C620")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2A2 token=0x600D2A2 RVA=0xB2C620");
        }

        [Token(Token = "0x600D2A3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2A3 token=0x600D2A3 RVA=0x6C2000");
        }

        [Token(Token = "0x600D2A4")]
        [Address(RVA = "0xB2C6C0", Offset = "0xB2B0C0", VA = "0x180B2C6C0")]
        internal float _003CLoadProfileResources_003Eb__66_1(InitLevelProgress p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2A4 token=0x600D2A4 RVA=0xB2C6C0");
        }
    }

    [Token(Token = "0x2002095")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass66_0
    {
        [Token(Token = "0x400BCD3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public byte[] prefabsData;

        [Token(Token = "0x400BCD4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public byte[] customizationsData;

        [Token(Token = "0x400BCD5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float time;

        [Token(Token = "0x400BCD6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public NetworkGameSession _003C_003E4__this;

        [Token(Token = "0x400BCD7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public int id;

        [Token(Token = "0x600D2A5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass66_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2A5 token=0x600D2A5 RVA=0x6C2000");
        }

        [Token(Token = "0x600D2A6")]
        [Address(RVA = "0xB2C6F0", Offset = "0xB2B0F0", VA = "0x180B2C6F0")]
        internal ResourceKey[] _003CLoadProfileResources_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2A6 token=0x600D2A6 RVA=0xB2C6F0");
        }

        [Token(Token = "0x600D2A7")]
        [Address(RVA = "0xB2C930", Offset = "0xB2B330", VA = "0x180B2C930")]
        internal void _003CLoadProfileResources_003Eb__0(float p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2A7 token=0x600D2A7 RVA=0xB2C930");
        }
    }

    [Token(Token = "0x2002096")]
    [CompilerGenerated]
    private sealed class _003CCompletePostRaidConnection_003Ed__130 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400BCD8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400BCD9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400BCDA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public NetworkGameSession _003C_003E4__this;

        [Token(Token = "0x17001E61")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600D2AB")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2AB token=0x600D2AB RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001E62")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600D2AD")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2AD token=0x600D2AD RVA=0x765DD0"); }
        }

        [Token(Token = "0x600D2A8")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCompletePostRaidConnection_003Ed__130(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2A8 token=0x600D2A8 RVA=0x6C2010");
        }

        [Token(Token = "0x600D2A9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2A9 token=0x600D2A9 RVA=0x6C2000");
        }

        [Token(Token = "0x600D2AA")]
        [Address(RVA = "0xB2CA00", Offset = "0xB2B400", VA = "0x180B2CA00", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2AA token=0x600D2AA RVA=0xB2CA00");
        }

        [Token(Token = "0x600D2AC")]
        [Address(RVA = "0xB2CC10", Offset = "0xB2B610", VA = "0x180B2CC10", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2AC token=0x600D2AC RVA=0xB2CC10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002097")]
    [CompilerGenerated]
    private struct _003CExecuteWorldSpawn_003Ed__80 : IAsyncStateMachine
    {
        [Token(Token = "0x400BCDB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BCDC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BCDD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public NetworkGameSession _003C_003E4__this;

        [Token(Token = "0x400BCDE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public NetworkMessage message;

        [Token(Token = "0x400BCDF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D2AE")]
        [Address(RVA = "0xB2CC50", Offset = "0xB2B650", VA = "0x180B2CC50", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2AE token=0x600D2AE RVA=0xB2CC50");
        }

        [Token(Token = "0x600D2AF")]
        [Address(RVA = "0xB2D070", Offset = "0xB2BA70", VA = "0x180B2D070", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2AF token=0x600D2AF RVA=0xB2D070");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002098")]
    [CompilerGenerated]
    private struct _003CLoadProfileResources_003Ed__66 : IAsyncStateMachine
    {
        [Token(Token = "0x400BCE0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BCE1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BCE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public byte[] prefabsData;

        [Token(Token = "0x400BCE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public byte[] customizationsData;

        [Token(Token = "0x400BCE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public NetworkGameSession _003C_003E4__this;

        [Token(Token = "0x400BCE5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public int id;

        [Token(Token = "0x400BCE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private _003C_003Ec__DisplayClass66_0 _003C_003E8__1;

        [Token(Token = "0x400BCE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<ResourceKey[]> _003C_003Eu__1;

        [Token(Token = "0x400BCE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600D2B0")]
        [Address(RVA = "0xB2D0D0", Offset = "0xB2BAD0", VA = "0x180B2D0D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2B0 token=0x600D2B0 RVA=0xB2D0D0");
        }

        [Token(Token = "0x600D2B1")]
        [Address(RVA = "0xB2DDE0", Offset = "0xB2C7E0", VA = "0x180B2DDE0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2B1 token=0x600D2B1 RVA=0xB2DDE0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002099")]
    [CompilerGenerated]
    private struct _003COnAcceptReconnectResponse_003Ed__59 : IAsyncStateMachine
    {
        [Token(Token = "0x400BCE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BCEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BCEB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AcceptResponse response;

        [Token(Token = "0x400BCEC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public NetworkGameSession _003C_003E4__this;

        [Token(Token = "0x400BCED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D2B2")]
        [Address(RVA = "0xB2DE40", Offset = "0xB2C840", VA = "0x180B2DE40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2B2 token=0x600D2B2 RVA=0xB2DE40");
        }

        [Token(Token = "0x600D2B3")]
        [Address(RVA = "0xB2E910", Offset = "0xB2D310", VA = "0x180B2E910", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2B3 token=0x600D2B3 RVA=0xB2E910");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200209A")]
    [CompilerGenerated]
    private struct _003COnAcceptResponse_003Ed__60 : IAsyncStateMachine
    {
        [Token(Token = "0x400BCEE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BCEF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BCF0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AcceptResponse response;

        [Token(Token = "0x400BCF1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public NetworkGameSession _003C_003E4__this;

        [Token(Token = "0x400BCF2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D2B4")]
        [Address(RVA = "0xB2E970", Offset = "0xB2D370", VA = "0x180B2E970", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2B4 token=0x600D2B4 RVA=0xB2E970");
        }

        [Token(Token = "0x600D2B5")]
        [Address(RVA = "0xB2F440", Offset = "0xB2DE40", VA = "0x180B2F440", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2B5 token=0x600D2B5 RVA=0xB2F440");
        }
    }

    [Token(Token = "0x400BCB4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private AbstractLogger _logger;

    [Token(Token = "0x400BCB5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static float CONNECTION_LAG_STAY_TIME;

    [Token(Token = "0x400BCB6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action<EMatchingStage, float?> m_OnStatusChanged;

    [Token(Token = "0x400BCB7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
    private static float lastClientServerConnectionLagsTime;

    [Token(Token = "0x400BCB8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private INetworkGame _game;

    [Token(Token = "0x400BCB9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private ResourcesLogger _resourcesLogger;

    [Token(Token = "0x400BCBA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private DateTime _syncDateTime;

    [Token(Token = "0x400BCBB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private readonly TimeSpan _syncTimeSpan;

    [Token(Token = "0x400BCBC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private readonly Dictionary<int, NetworkWriter> _preloads;

    [Token(Token = "0x400BCBD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly CompositeDisposable _unsubscriber;

    [Token(Token = "0x400BCBE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private ConnectionClient _connectionClient;

    [Token(Token = "0x400BCBF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private Action _onConnected;

    [Token(Token = "0x400BCC0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private int _beClientStopRequested;

    [Token(Token = "0x400BCC1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private Action _sendAcceptRequest;

    [Token(Token = "0x400BCC2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private bool _postRaid;

    [Token(Token = "0x400BCC3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA9")]
    private bool _gameOverSaveStatusReceived;

    [Token(Token = "0x400BCC4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
    private float _postRaidDisconnectAt;

    [Token(Token = "0x400BCC5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private Coroutine _postRaidDisconnectCoroutine;

    [Token(Token = "0x400BCC6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private bool _postRaidShutdownStarted;

    [Token(Token = "0x400BCC7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB9")]
    private bool _postRaidShutdownCompleted;

    [Token(Token = "0x400BCC8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xBC")]
    [CompilerGenerated]
    private int OpenEncryptionKeyLength__BackingField;

    [Token(Token = "0x400BCC9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private bool ObserveOnly__BackingField;

    [Token(Token = "0x400BCCA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private readonly NetworkReader _networkReader;

    [Token(Token = "0x400BCCB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly RangeTrend RANGE_TREND;

    [Token(Token = "0x400BCCC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static readonly AverageDouble AVERAGE_RANGE_TREND;

    [Token(Token = "0x400BCCD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private byte[] OpenEncryptionKey__BackingField;

    [Token(Token = "0x400BCCE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private static double _rtt;

    [Token(Token = "0x400BCCF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private static int LossPercent__BackingField;

    [Token(Token = "0x17001E5B")]
    public int OpenEncryptionKeyLength
    {
        [Token(Token = "0x600D22C")]
        [Address(RVA = "0x729990", Offset = "0x728390", VA = "0x180729990")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D22C nativeRVA=0x729990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OpenEncryptionKeyLength__BackingField;
        }
        [Token(Token = "0x600D22D")]
        [Address(RVA = "0x7299A0", Offset = "0x7283A0", VA = "0x1807299A0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600D22D nativeRVA=0x7299A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.OpenEncryptionKeyLength__BackingField = value;
        }
    }

    [Token(Token = "0x17001E5C")]
    public bool ObserveOnly
    {
        [Token(Token = "0x600D22E")]
        [Address(RVA = "0xB25070", Offset = "0xB23A70", VA = "0x180B25070", Slot = "18")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D22E nativeRVA=0xB25070.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ObserveOnly__BackingField;
        }
        [Token(Token = "0x600D22F")]
        [Address(RVA = "0xB25080", Offset = "0xB23A80", VA = "0x180B25080")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600D22F nativeRVA=0xB25080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ObserveOnly__BackingField = value;
        }
    }

    [Token(Token = "0x17001E5D")]
    public byte[] OpenEncryptionKey
    {
        [Token(Token = "0x600D230")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D230 nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OpenEncryptionKey__BackingField;
        }
        [Token(Token = "0x600D231")]
        [Address(RVA = "0x722D80", Offset = "0x721780", VA = "0x180722D80")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D231 token=0x600D231 RVA=0x722D80"); }
    }

    [Token(Token = "0x17001E5E")]
    public static double Rtt
    {
        [Token(Token = "0x600D232")]
        [Address(RVA = "0xB25090", Offset = "0xB23A90", VA = "0x180B25090")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D232 token=0x600D232 RVA=0xB25090"); }
        [Token(Token = "0x600D233")]
        [Address(RVA = "0xB250F0", Offset = "0xB23AF0", VA = "0x180B250F0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D233 token=0x600D233 RVA=0xB250F0"); }
    }

    [Token(Token = "0x17001E5F")]
    public static bool ClientServerConnectionLags
    {
        [Token(Token = "0x600D234")]
        [Address(RVA = "0xB25300", Offset = "0xB23D00", VA = "0x180B25300")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D234 token=0x600D234 RVA=0xB25300"); }
        [Token(Token = "0x600D235")]
        [Address(RVA = "0xB253B0", Offset = "0xB23DB0", VA = "0x180B253B0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D235 token=0x600D235 RVA=0xB253B0"); }
    }

    [Token(Token = "0x17001E60")]
    public static int LossPercent
    {
        [Token(Token = "0x600D236")]
        [Address(RVA = "0xB25450", Offset = "0xB23E50", VA = "0x180B25450")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D236 token=0x600D236 RVA=0xB25450"); }
        [Token(Token = "0x600D237")]
        [Address(RVA = "0xB254B0", Offset = "0xB23EB0", VA = "0x180B254B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D237 token=0x600D237 RVA=0xB254B0"); }
    }

    [Token(Token = "0x14000267")]
    public event Action<EMatchingStage, float?> OnStatusChanged
    {
        [Token(Token = "0x600D229")]
        [Address(RVA = "0xB24430", Offset = "0xB22E30", VA = "0x180B24430")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D229 token=0x600D229 RVA=0xB24430"); }
        [Token(Token = "0x600D22A")]
        [Address(RVA = "0xB24540", Offset = "0xB22F40", VA = "0x180B24540")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D22A token=0x600D22A RVA=0xB24540"); }
    }

    [Token(Token = "0x600D22B")]
    [Address(RVA = "0xB24650", Offset = "0xB23050", VA = "0x180B24650")]
    internal static NetworkGameSession Create(
        INetworkGame game,
        string profileId,
        string token,
        bool fastReconnect,
        AbstractLogger logger,
        [Optional] Action onConnected
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D22B token=0x600D22B RVA=0xB24650");
    }

    [Token(Token = "0x600D238")]
    [Address(RVA = "0xB25510", Offset = "0xB23F10", VA = "0x180B25510", Slot = "17")]
    private void EFT_002EConnectionClient_002EISession_002EOnDisconnect(NetworkConnection connection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D238 token=0x600D238 RVA=0xB25510");
    }

    [Token(Token = "0x600D239")]
    [Address(RVA = "0xB25920", Offset = "0xB24320", VA = "0x180B25920")]
    private void StopBEClientOnce()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D239 token=0x600D239 RVA=0xB25920");
    }

    [Token(Token = "0x600D23A")]
    [Address(RVA = "0xB25980", Offset = "0xB24380", VA = "0x180B25980")]
    private void SendAcceptRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D23A token=0x600D23A RVA=0xB25980");
    }

    [Token(Token = "0x600D23B")]
    [Address(RVA = "0xB25BA0", Offset = "0xB245A0", VA = "0x180B25BA0")]
    private void SendAcceptReconnectRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D23B token=0x600D23B RVA=0xB25BA0");
    }

    [Token(Token = "0x600D23C")]
    [Address(RVA = "0xB25DC0", Offset = "0xB247C0", VA = "0x180B25DC0")]
    private void OnAcceptReconnectResponse(NetworkMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D23C token=0x600D23C RVA=0xB25DC0");
    }

    [Token(Token = "0x600D23D")]
    [Address(RVA = "0xB25FC0", Offset = "0xB249C0", VA = "0x180B25FC0")]
    private void OnAcceptResponse(NetworkMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D23D token=0x600D23D RVA=0xB25FC0");
    }

    [Token(Token = "0x600D23E")]
    [Address(RVA = "0xB261C0", Offset = "0xB24BC0", VA = "0x180B261C0")]
    private void OnAcceptReject(NetworkMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D23E token=0x600D23E RVA=0xB261C0");
    }

    [Token(Token = "0x600D23F")]
    [Address(RVA = "0xB263C0", Offset = "0xB24DC0", VA = "0x180B263C0")]
    private void OnTotalProgressReport(NetworkMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D23F token=0x600D23F RVA=0xB263C0");
    }

    [Token(Token = "0x600D240")]
    [Address(RVA = "0xB26470", Offset = "0xB24E70", VA = "0x180B26470")]
    [AsyncStateMachine(typeof(_003COnAcceptReconnectResponse_003Ed__59))]
    private Task OnAcceptReconnectResponse(AcceptResponse response)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D240 token=0x600D240 RVA=0xB26470");
    }

    [Token(Token = "0x600D241")]
    [Address(RVA = "0xB26670", Offset = "0xB25070", VA = "0x180B26670")]
    [AsyncStateMachine(typeof(_003COnAcceptResponse_003Ed__60))]
    private Task OnAcceptResponse(AcceptResponse response)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D241 token=0x600D241 RVA=0xB26670");
    }

    [Token(Token = "0x600D242")]
    [Address(RVA = "0xB26870", Offset = "0xB25270", VA = "0x180B26870")]
    private void StartBEAnticheat(string serverIp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D242 token=0x600D242 RVA=0xB26870");
    }

    [Token(Token = "0x600D243")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "45")]
    private void BattlEye_002EIBattlEyeClientRequestHandler_002EOnRequestRestart(BEClient.ERestartReason reason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D243 token=0x600D243 RVA=0x6C2000");
    }

    [Token(Token = "0x600D244")]
    [Address(RVA = "0xB26C90", Offset = "0xB25690", VA = "0x180B26C90", Slot = "46")]
    private void BattlEye_002EIBattlEyeClientRequestHandler_002EOnSendPacket(byte[] bePacket, int packetOffset, int packetLength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D244 token=0x600D244 RVA=0xB26C90");
    }

    [Token(Token = "0x600D245")]
    [Address(RVA = "0xB26E70", Offset = "0xB25870", VA = "0x180B26E70")]
    private void OnAnticheatPacket(NetworkMessage netMsg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D245 token=0x600D245 RVA=0xB26E70");
    }

    [Token(Token = "0x600D246")]
    [Address(RVA = "0xB27060", Offset = "0xB25A60", VA = "0x180B27060")]
    private void OnLoadProfileResources(NetworkMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D246 token=0x600D246 RVA=0xB27060");
    }

    [Token(Token = "0x600D247")]
    [Address(RVA = "0xB27160", Offset = "0xB25B60", VA = "0x180B27160")]
    [AsyncStateMachine(typeof(_003CLoadProfileResources_003Ed__66))]
    private Task LoadProfileResources(int id, byte[] prefabsData, byte[] customizationsData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D247 token=0x600D247 RVA=0xB27160");
    }

    [Token(Token = "0x600D248")]
    [Address(RVA = "0xB273F0", Offset = "0xB25DF0", VA = "0x180B273F0")]
    private void ReportProgress(int id, float progressValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D248 token=0x600D248 RVA=0xB273F0");
    }

    [Token(Token = "0x600D249")]
    [Address(RVA = "0xB274E0", Offset = "0xB25EE0", VA = "0x180B274E0")]
    private void RpcSoftStopNotification(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D249 token=0x600D249 RVA=0xB274E0");
    }

    [Token(Token = "0x600D24A")]
    [Address(RVA = "0xB275F0", Offset = "0xB25FF0", VA = "0x180B275F0")]
    private void RpcStartDisconnectionProcedure(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D24A token=0x600D24A RVA=0xB275F0");
    }

    [Token(Token = "0x600D24B")]
    [Address(RVA = "0xB27890", Offset = "0xB26290", VA = "0x180B27890")]
    private void RpcCreateCorpse(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D24B token=0x600D24B RVA=0xB27890");
    }

    [Token(Token = "0x600D24C")]
    [Address(RVA = "0xB27920", Offset = "0xB26320", VA = "0x180B27920")]
    private void RpcVoipAbuseNotification(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D24C token=0x600D24C RVA=0xB27920");
    }

    [Token(Token = "0x600D24D")]
    [Address(RVA = "0xB279A0", Offset = "0xB263A0", VA = "0x180B279A0")]
    private void RpcAirdropContainerData(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D24D token=0x600D24D RVA=0xB279A0");
    }

    [Token(Token = "0x600D24E")]
    [Address(RVA = "0xB27A30", Offset = "0xB26430", VA = "0x180B27A30")]
    private void RpcSuccessAirdropFlareEvent(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D24E token=0x600D24E RVA=0xB27A30");
    }

    [Token(Token = "0x600D24F")]
    [Address(RVA = "0xB27AC0", Offset = "0xB264C0", VA = "0x180B27AC0")]
    private void RpcMineDirectionExplosion(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D24F token=0x600D24F RVA=0xB27AC0");
    }

    [Token(Token = "0x600D250")]
    [Address(RVA = "0xB27B50", Offset = "0xB26550", VA = "0x180B27B50")]
    private void RpcStartAuthority(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D250 token=0x600D250 RVA=0xB27B50");
    }

    [Token(Token = "0x600D251")]
    [Address(RVA = "0xB27BF0", Offset = "0xB265F0", VA = "0x180B27BF0", Slot = "19")]
    private void EFT_002EINetworkGameSession_002ESpawn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D251 token=0x600D251 RVA=0xB27BF0");
    }

    [Token(Token = "0x600D252")]
    [Address(RVA = "0xB28010", Offset = "0xB26A10", VA = "0x180B28010")]
    private void ReceiveWorldSyncAbles(NetworkMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D252 token=0x600D252 RVA=0xB28010");
    }

    [Token(Token = "0x600D253")]
    [Address(RVA = "0xB28080", Offset = "0xB26A80", VA = "0x180B28080")]
    private void ReceiveVolumetricSystemInitialState(NetworkMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D253 token=0x600D253 RVA=0xB28080");
    }

    [Token(Token = "0x600D254")]
    [Address(RVA = "0xB280F0", Offset = "0xB26AF0", VA = "0x180B280F0")]
    private void WorldSpawn(NetworkMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D254 token=0x600D254 RVA=0xB280F0");
    }

    [Token(Token = "0x600D255")]
    [Address(RVA = "0xB281D0", Offset = "0xB26BD0", VA = "0x180B281D0")]
    [AsyncStateMachine(typeof(_003CExecuteWorldSpawn_003Ed__80))]
    private Task ExecuteWorldSpawn(NetworkMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D255 token=0x600D255 RVA=0xB281D0");
    }

    [Token(Token = "0x600D256")]
    [Address(RVA = "0xB283F0", Offset = "0xB26DF0", VA = "0x180B283F0", Slot = "20")]
    private void EFT_002EINetworkGameSession_002ERespawn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D256 token=0x600D256 RVA=0xB283F0");
    }

    [Token(Token = "0x600D257")]
    [Address(RVA = "0xB28470", Offset = "0xB26E70", VA = "0x180B28470", Slot = "21")]
    private void EFT_002EINetworkGameSession_002EStartGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D257 token=0x600D257 RVA=0xB28470");
    }

    [Token(Token = "0x600D258")]
    [Address(RVA = "0xB284F0", Offset = "0xB26EF0", VA = "0x180B284F0", Slot = "22")]
    private void EFT_002EINetworkGameSession_002EStartGameAfterTeleport()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D258 token=0x600D258 RVA=0xB284F0");
    }

    [Token(Token = "0x600D259")]
    [Address(RVA = "0xB28570", Offset = "0xB26F70", VA = "0x180B28570", Slot = "23")]
    private void EFT_002EINetworkGameSession_002ERestartGameInitiate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D259 token=0x600D259 RVA=0xB28570");
    }

    [Token(Token = "0x600D25A")]
    [Address(RVA = "0xB285F0", Offset = "0xB26FF0", VA = "0x180B285F0", Slot = "24")]
    private void EFT_002EINetworkGameSession_002ERestartGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D25A token=0x600D25A RVA=0xB285F0");
    }

    [Token(Token = "0x600D25B")]
    [Address(RVA = "0xB28670", Offset = "0xB27070", VA = "0x180B28670", Slot = "26")]
    private void EFT_002EINetworkGameSession_002EStopGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D25B token=0x600D25B RVA=0xB28670");
    }

    [Token(Token = "0x600D25C")]
    [Address(RVA = "0xB286F0", Offset = "0xB270F0", VA = "0x180B286F0", Slot = "25")]
    private void EFT_002EINetworkGameSession_002EGameStarted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D25C token=0x600D25C RVA=0xB286F0");
    }

    [Token(Token = "0x600D25D")]
    [Address(RVA = "0xB28770", Offset = "0xB27170", VA = "0x180B28770", Slot = "28")]
    private void EFT_002EINetworkGameSession_002EReportVoipAbuse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D25D token=0x600D25D RVA=0xB28770");
    }

    [Token(Token = "0x600D25E")]
    [Address(RVA = "0xB28780", Offset = "0xB27180", VA = "0x180B28780")]
    internal void Run(NetworkConnectConfiguration configuration, string address, int port)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D25E token=0x600D25E RVA=0xB28780");
    }

    [Token(Token = "0x600D25F")]
    [Address(RVA = "0xB287B0", Offset = "0xB271B0", VA = "0x180B287B0", Slot = "16")]
    private void EFT_002EConnectionClient_002EISession_002EOnConnect(NetworkConnection connection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D25F token=0x600D25F RVA=0xB287B0");
    }

    [Token(Token = "0x600D260")]
    [Address(RVA = "0xB28850", Offset = "0xB27250", VA = "0x180B28850", Slot = "29")]
    private void EFT_002EINetworkGameSession_002EPlayerEffectsPause(string playerProfileID, bool isPaused)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D260 token=0x600D260 RVA=0xB28850");
    }

    [Token(Token = "0x600D261")]
    [Address(RVA = "0xB28860", Offset = "0xB27260", VA = "0x180B28860")]
    private void OnNeedToSendSpawnCmdToServerEvent(OnNeedToSendSpawnCmdToServerEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D261 token=0x600D261 RVA=0xB28860");
    }

    [Token(Token = "0x600D262")]
    [Address(RVA = "0xB28880", Offset = "0xB27280", VA = "0x180B28880")]
    private void OnPlayerEffectsPauseEvent(ClientPlayerEffectsPauseEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D262 token=0x600D262 RVA=0xB28880");
    }

    [Token(Token = "0x600D263")]
    [Address(RVA = "0xB288B0", Offset = "0xB272B0", VA = "0x180B288B0", Slot = "32")]
    private void EFT_002EINetworkGameSession_002EOnPlayerNpcStatisticsChanged(string playerProfileID, string statisticsType, int valueToSet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D263 token=0x600D263 RVA=0xB288B0");
    }

    [Token(Token = "0x600D264")]
    [Address(RVA = "0xB289E0", Offset = "0xB273E0", VA = "0x180B289E0")]
    private void RegisterHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D264 token=0x600D264 RVA=0xB289E0");
    }

    [Token(Token = "0x600D265")]
    [Address(RVA = "0xB291F0", Offset = "0xB27BF0", VA = "0x180B291F0")]
    private void CmdGameStarted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D265 token=0x600D265 RVA=0xB291F0");
    }

    [Token(Token = "0x600D266")]
    [Address(RVA = "0xB29200", Offset = "0xB27C00", VA = "0x180B29200")]
    private void CmdStopGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D266 token=0x600D266 RVA=0xB29200");
    }

    [Token(Token = "0x600D267")]
    [Address(RVA = "0xB29210", Offset = "0xB27C10", VA = "0x180B29210", Slot = "27")]
    private void EFT_002EINetworkGameSession_002EPrepareForPostRaid(float disconnectDelay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D267 token=0x600D267 RVA=0xB29210");
    }

    [Token(Token = "0x600D268")]
    [Address(RVA = "0xB294A0", Offset = "0xB27EA0", VA = "0x180B294A0")]
    private void CmdSyncGameTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D268 token=0x600D268 RVA=0xB294A0");
    }

    [Token(Token = "0x600D269")]
    [Address(RVA = "0xB294B0", Offset = "0xB27EB0", VA = "0x180B294B0")]
    private void CmdDisconnectAcceptedOnClient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D269 token=0x600D269 RVA=0xB294B0");
    }

    [Token(Token = "0x600D26A")]
    [Address(RVA = "0xB294C0", Offset = "0xB27EC0", VA = "0x180B294C0")]
    private void CmdWorldSpawnConfirm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D26A token=0x600D26A RVA=0xB294C0");
    }

    [Token(Token = "0x600D26B")]
    [Address(RVA = "0xB294D0", Offset = "0xB27ED0", VA = "0x180B294D0")]
    private void CmdSpawnConfirm(int playerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D26B token=0x600D26B RVA=0xB294D0");
    }

    [Token(Token = "0x600D26C")]
    [Address(RVA = "0xB29540", Offset = "0xB27F40", VA = "0x180B29540")]
    private void CmdSpawn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D26C token=0x600D26C RVA=0xB29540");
    }

    [Token(Token = "0x600D26D")]
    [Address(RVA = "0xB29670", Offset = "0xB28070", VA = "0x180B29670")]
    private void CmdRestartGameInitiate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D26D token=0x600D26D RVA=0xB29670");
    }

    [Token(Token = "0x600D26E")]
    [Address(RVA = "0xB29680", Offset = "0xB28080", VA = "0x180B29680")]
    private void CmdStartGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D26E token=0x600D26E RVA=0xB29680");
    }

    [Token(Token = "0x600D26F")]
    [Address(RVA = "0xB29690", Offset = "0xB28090", VA = "0x180B29690")]
    private void CmdRespawn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D26F token=0x600D26F RVA=0xB29690");
    }

    [Token(Token = "0x600D270")]
    [Address(RVA = "0xB296A0", Offset = "0xB280A0", VA = "0x180B296A0")]
    private void CmdStartGameAfterTeleport()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D270 token=0x600D270 RVA=0xB296A0");
    }

    [Token(Token = "0x600D271")]
    [Address(RVA = "0xB296B0", Offset = "0xB280B0", VA = "0x180B296B0")]
    private void CmdRestartGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D271 token=0x600D271 RVA=0xB296B0");
    }

    [Token(Token = "0x600D272")]
    [Address(RVA = "0xB28770", Offset = "0xB27170", VA = "0x180B28770")]
    private void CmdReportVoipAbuse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D272 token=0x600D272 RVA=0xB28770");
    }

    [Token(Token = "0x600D273")]
    [Address(RVA = "0xB296C0", Offset = "0xB280C0", VA = "0x180B296C0")]
    private void CmdPlayerEffectsPause(string playerProfileID, bool isPaused)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D273 token=0x600D273 RVA=0xB296C0");
    }

    [Token(Token = "0x600D274")]
    [Address(RVA = "0xB29780", Offset = "0xB28180", VA = "0x180B29780", Slot = "30")]
    private void EFT_002EINetworkGameSession_002ECmdGetRadiotransmitterData(string playerProfileID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D274 token=0x600D274 RVA=0xB29780");
    }

    [Token(Token = "0x600D275")]
    [Address(RVA = "0xB288B0", Offset = "0xB272B0", VA = "0x180B288B0")]
    private void CmdOnPlayerKeeperStatisticsChanged(string playerProfileID, string statisticsType, int valueToSet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D275 token=0x600D275 RVA=0xB288B0");
    }

    [Token(Token = "0x600D276")]
    [Address(RVA = "0xB29780", Offset = "0xB28180", VA = "0x180B29780")]
    private void CmdGetRadiotransmitterData(string playerProfileID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D276 token=0x600D276 RVA=0xB29780");
    }

    [Token(Token = "0x600D277")]
    [Address(RVA = "0xB29840", Offset = "0xB28240", VA = "0x180B29840")]
    private void CmdGetTraderServicesData(string playerProfileID, string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D277 token=0x600D277 RVA=0xB29840");
    }

    [Token(Token = "0x600D278")]
    [Address(RVA = "0xB29840", Offset = "0xB28240", VA = "0x180B29840", Slot = "31")]
    private void EFT_002EINetworkGameSession_002ECmdGetTraderServicesData(string playerProfileID, string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D278 token=0x600D278 RVA=0xB29840");
    }

    [Token(Token = "0x600D279")]
    [Address(RVA = "0xB29960", Offset = "0xB28360", VA = "0x180B29960")]
    private void RpcGameSpawned(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D279 token=0x600D279 RVA=0xB29960");
    }

    [Token(Token = "0x600D27A")]
    [Address(RVA = "0xB29A40", Offset = "0xB28440", VA = "0x180B29A40")]
    private void RpcGameStarting(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D27A token=0x600D27A RVA=0xB29A40");
    }

    [Token(Token = "0x600D27B")]
    [Address(RVA = "0xB29AD0", Offset = "0xB284D0", VA = "0x180B29AD0")]
    private void RpcGameMatching(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D27B token=0x600D27B RVA=0xB29AD0");
    }

    [Token(Token = "0x600D27C")]
    [Address(RVA = "0xB29C40", Offset = "0xB28640", VA = "0x180B29C40")]
    private void PlayerSpawn(NetworkMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D27C token=0x600D27C RVA=0xB29C40");
    }

    [Token(Token = "0x600D27D")]
    [Address(RVA = "0xB29D70", Offset = "0xB28770", VA = "0x180B29D70")]
    private void PlayerSpawnProfileChunk(NetworkMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D27D token=0x600D27D RVA=0xB29D70");
    }

    [Token(Token = "0x600D27E")]
    [Address(RVA = "0xB29DE0", Offset = "0xB287E0", VA = "0x180B29DE0")]
    private void ObserverDespawn(NetworkMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D27E token=0x600D27E RVA=0xB29DE0");
    }

    [Token(Token = "0x600D27F")]
    [Address(RVA = "0xB29F10", Offset = "0xB28910", VA = "0x180B29F10")]
    private void RpcGameStartingWithTeleport(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D27F token=0x600D27F RVA=0xB29F10");
    }

    [Token(Token = "0x600D280")]
    [Address(RVA = "0xB2A050", Offset = "0xB28A50", VA = "0x180B2A050")]
    private void RpcGameStarted(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D280 token=0x600D280 RVA=0xB2A050");
    }

    [Token(Token = "0x600D281")]
    [Address(RVA = "0xB2A0E0", Offset = "0xB28AE0", VA = "0x180B2A0E0")]
    private void RpcGameRestarting(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D281 token=0x600D281 RVA=0xB2A0E0");
    }

    [Token(Token = "0x600D282")]
    [Address(RVA = "0xB2A130", Offset = "0xB28B30", VA = "0x180B2A130")]
    private void RpcGameRestarted(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D282 token=0x600D282 RVA=0xB2A130");
    }

    [Token(Token = "0x600D283")]
    [Address(RVA = "0xB2A180", Offset = "0xB28B80", VA = "0x180B2A180")]
    private void RpcGameStopping(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D283 token=0x600D283 RVA=0xB2A180");
    }

    [Token(Token = "0x600D284")]
    [Address(RVA = "0xB2A1D0", Offset = "0xB28BD0", VA = "0x180B2A1D0")]
    private void RpcGameStopped(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D284 token=0x600D284 RVA=0xB2A1D0");
    }

    [Token(Token = "0x600D285")]
    [Address(RVA = "0xB2A350", Offset = "0xB28D50", VA = "0x180B2A350")]
    private void RpcGameOverSaveStatus(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D285 token=0x600D285 RVA=0xB2A350");
    }

    [Token(Token = "0x600D286")]
    [Address(RVA = "0xB2A560", Offset = "0xB28F60", VA = "0x180B2A560")]
    private void TryCompletePostRaidConnection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D286 token=0x600D286 RVA=0xB2A560");
    }

    [Token(Token = "0x600D287")]
    [Address(RVA = "0xB2A690", Offset = "0xB29090", VA = "0x180B2A690")]
    [IteratorStateMachine(typeof(_003CCompletePostRaidConnection_003Ed__130))]
    private IEnumerator CompletePostRaidConnection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D287 token=0x600D287 RVA=0xB2A690");
    }

    [Token(Token = "0x600D288")]
    [Address(RVA = "0xB2A730", Offset = "0xB29130", VA = "0x180B2A730")]
    private void ShutdownPostRaidNetwork()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D288 token=0x600D288 RVA=0xB2A730");
    }

    [Token(Token = "0x600D289")]
    [Address(RVA = "0xB2A7B0", Offset = "0xB291B0", VA = "0x180B2A7B0")]
    private void CompletePostRaidNetworkShutdown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D289 token=0x600D289 RVA=0xB2A7B0");
    }

    [Token(Token = "0x600D28A")]
    [Address(RVA = "0xB2AA10", Offset = "0xB29410", VA = "0x180B2AA10")]
    private void RpcSyncGameTime(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D28A token=0x600D28A RVA=0xB2AA10");
    }

    [Token(Token = "0x600D28B")]
    [Address(RVA = "0xB2AB10", Offset = "0xB29510", VA = "0x180B2AB10")]
    private void RpcBufferZoneData(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D28B token=0x600D28B RVA=0xB2AB10");
    }

    [Token(Token = "0x600D28C")]
    [Address(RVA = "0xB2ABA0", Offset = "0xB295A0", VA = "0x180B2ABA0")]
    private void RpcSendClientRadioTransmitterData(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D28C token=0x600D28C RVA=0xB2ABA0");
    }

    [Token(Token = "0x600D28D")]
    [Address(RVA = "0xB2AC40", Offset = "0xB29640", VA = "0x180B2AC40")]
    private void RpcSendObserverRadioTransmitterData(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D28D token=0x600D28D RVA=0xB2AC40");
    }

    [Token(Token = "0x600D28E")]
    [Address(RVA = "0xB2ACE0", Offset = "0xB296E0", VA = "0x180B2ACE0")]
    private void RpcSendLeftHandData(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D28E token=0x600D28E RVA=0xB2ACE0");
    }

    [Token(Token = "0x600D28F")]
    [Address(RVA = "0xB2ADF0", Offset = "0xB297F0", VA = "0x180B2ADF0")]
    private void RpcRecieveSyncWeaponData(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D28F token=0x600D28F RVA=0xB2ADF0");
    }

    [Token(Token = "0x600D290")]
    [Address(RVA = "0xB2AEF0", Offset = "0xB298F0", VA = "0x180B2AEF0")]
    private void RpcSendTraderServicesData(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D290 token=0x600D290 RVA=0xB2AEF0");
    }

    [Token(Token = "0x600D291")]
    [Address(RVA = "0xB2AF80", Offset = "0xB29980", VA = "0x180B2AF80")]
    private void RpcRaidDialogEntryOccupancySync(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D291 token=0x600D291 RVA=0xB2AF80");
    }

    [Token(Token = "0x600D292")]
    [Address(RVA = "0xB2B010", Offset = "0xB29A10", VA = "0x180B2B010")]
    private void RpcSyncLighthouseTraderZoneData(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D292 token=0x600D292 RVA=0xB2B010");
    }

    [Token(Token = "0x600D293")]
    [Address(RVA = "0xB2B120", Offset = "0xB29B20", VA = "0x180B2B120")]
    private void RpcSendCompletedAchievementsData(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D293 token=0x600D293 RVA=0xB2B120");
    }

    [Token(Token = "0x600D294")]
    [Address(RVA = "0xB2B220", Offset = "0xB29C20", VA = "0x180B2B220")]
    private void RpcGetNewQuestTemplates(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D294 token=0x600D294 RVA=0xB2B220");
    }

    [Token(Token = "0x600D295")]
    [Address(RVA = "0xB2B2B0", Offset = "0xB29CB0", VA = "0x180B2B2B0", Slot = "33")]
    private void EFT_002EINetworkGameSession_002ECmdConfirmQuestTemplates(string playerProfileId, string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D295 token=0x600D295 RVA=0xB2B2B0");
    }

    [Token(Token = "0x600D296")]
    [Address(RVA = "0xB2B2B0", Offset = "0xB29CB0", VA = "0x180B2B2B0")]
    private void CmdConfirmQuestTemplates(string playerProfileId, string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D296 token=0x600D296 RVA=0xB2B2B0");
    }

    [Token(Token = "0x600D297")]
    [Address(RVA = "0xB2B3D0", Offset = "0xB29DD0", VA = "0x180B2B3D0", Slot = "34")]
    public void CmdSyncEffects(string playerProfileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D297 token=0x600D297 RVA=0xB2B3D0");
    }

    [Token(Token = "0x600D298")]
    [Address(RVA = "0xB2B490", Offset = "0xB29E90", VA = "0x180B2B490")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D298 token=0x600D298 RVA=0xB2B490");
    }

    [Token(Token = "0x600D299")]
    [Address(RVA = "0xB2B5D0", Offset = "0xB29FD0", VA = "0x180B2B5D0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D299 token=0x600D299 RVA=0xB2B5D0");
    }

    [Token(Token = "0x600D29A")]
    [Address(RVA = "0xB2B770", Offset = "0xB2A170", VA = "0x180B2B770", Slot = "5")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D29A token=0x600D29A RVA=0xB2B770");
    }

    [Token(Token = "0x600D29B")]
    [Address(RVA = "0xB2B940", Offset = "0xB2A340", VA = "0x180B2B940")]
    public NetworkGameSession()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D29B token=0x600D29B RVA=0xB2B940");
    }

    [Token(Token = "0x600D29C")]
    [Address(RVA = "0xB2BDD0", Offset = "0xB2A7D0", VA = "0x180B2BDD0")]
    static NetworkGameSession()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D29C token=0x600D29C RVA=0xB2BDD0");
    }

    [Token(Token = "0x600D29D")]
    [Address(RVA = "0xB25920", Offset = "0xB24320", VA = "0x180B25920")]
    [CompilerGenerated]
    private void _003CEFT_002EConnectionClient_002EISession_002EOnDisconnect_003Eb__51_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D29D token=0x600D29D RVA=0xB25920");
    }

    [Token(Token = "0x600D29E")]
    [Address(RVA = "0xB2C070", Offset = "0xB2AA70", VA = "0x180B2C070")]
    [CompilerGenerated]
    private void _003CPlayerSpawn_003Eb__119_0(Result<int> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D29E token=0x600D29E RVA=0xB2C070");
    }

    [Token(Token = "0x600D29F")]
    [Address(RVA = "0xB2C220", Offset = "0xB2AC20", VA = "0x180B2C220")]
    [CompilerGenerated]
    private void _003CObserverDespawn_003Eb__121_0(Result<int> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D29F token=0x600D29F RVA=0xB2C220");
    }
}
