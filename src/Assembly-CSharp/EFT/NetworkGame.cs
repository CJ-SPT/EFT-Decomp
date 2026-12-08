// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using BitPacking;
using Comfort.Common;
using CommonAssets.Scripts.Cutscenes;
using Dissonance.Networking.Client;
using EFT.Airdrop;
using EFT.BufferZone;
using EFT.InputSystem;
using EFT.Interactive;
using EFT.Interactive.SecretExfiltrations;
using EFT.Network;
using EFT.NextObservedPlayer;
using EFT.Settings.Sound;
using EFT.UI;
using EFT.UI.Insurance;
using EFT.Utilities;
using EFT.Vehicle;
using EFT.VolumePropagation;
using EFT.Weather;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;
using Mirror;
using UnityEngine;
using UnityEngine.LowLevel;

namespace EFT;

[Token(Token = "0x200207C")]
internal abstract class NetworkGame<TPlayerOwner> : AbstractGame, INetworkGame, IFrameIndexer, IClientHearingTable
    where TPlayerOwner : GamePlayerOwner
{
    [Token(Token = "0x200207D")]
    private class CustomUpdateTextureStreamingManager
    {
        [Token(Token = "0x600D1ED")]
        public CustomUpdateTextureStreamingManager()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1ED token=0x600D1ED RVA=unavailable");
        }
    }

    [Token(Token = "0x200207E")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400BC5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static PlayerLoopSystem.UpdateFunction _003C0_003E__CustomUpdate;
    }

    [Serializable]
    [Token(Token = "0x200207F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400BC5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400BC5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<string, MongoID> _003C_003E9__87_0;

        [Token(Token = "0x400BC60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Action<SmallPhysicsObject> _003C_003E9__146_0;

        [Token(Token = "0x600D1EE")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1EE token=0x600D1EE RVA=unavailable");
        }

        [Token(Token = "0x600D1EF")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1EF token=0x600D1EF RVA=unavailable");
        }

        [Token(Token = "0x600D1F0")]
        internal MongoID _003CEFT_002EINetworkGame_002ERun_003Eb__87_0(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1F0 token=0x600D1F0 RVA=unavailable");
        }

        [Token(Token = "0x600D1F1")]
        internal void _003CGameRestarting_003Eb__146_0(SmallPhysicsObject x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1F1 token=0x600D1F1 RVA=unavailable");
        }
    }

    [Token(Token = "0x2002080")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass108_0
    {
        [Token(Token = "0x400BC61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public NetworkGame<TPlayerOwner> _003C_003E4__this;

        [Token(Token = "0x400BC62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Callback<int> callback;

        [Token(Token = "0x400BC63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int id;

        [Token(Token = "0x600D1F2")]
        public _003C_003Ec__DisplayClass108_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1F2 token=0x600D1F2 RVA=unavailable");
        }

        [Token(Token = "0x600D1F3")]
        internal void _003CEFT_002EINetworkGame_002EPlayerSpawn_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1F3 token=0x600D1F3 RVA=unavailable");
        }
    }

    [Token(Token = "0x2002081")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass124_0
    {
        [Token(Token = "0x400BC64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ExfiltrationPoint point;

        [Token(Token = "0x400BC65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public NetworkGame<TPlayerOwner> _003C_003E4__this;

        [Token(Token = "0x600D1F4")]
        public _003C_003Ec__DisplayClass124_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1F4 token=0x600D1F4 RVA=unavailable");
        }

        [Token(Token = "0x600D1F5")]
        internal void _003CGameStartingAsync_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1F5 token=0x600D1F5 RVA=unavailable");
        }
    }

    [Token(Token = "0x2002082")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass124_1
    {
        [Token(Token = "0x400BC66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SecretExfiltrationPoint point;

        [Token(Token = "0x400BC67")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public NetworkGame<TPlayerOwner> _003C_003E4__this;

        [Token(Token = "0x600D1F6")]
        public _003C_003Ec__DisplayClass124_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1F6 token=0x600D1F6 RVA=unavailable");
        }

        [Token(Token = "0x600D1F7")]
        internal void _003CGameStartingAsync_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1F7 token=0x600D1F7 RVA=unavailable");
        }
    }

    [Token(Token = "0x2002083")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass149_0
    {
        [Token(Token = "0x400BC68")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Vector3 minePosition;

        [Token(Token = "0x600D1F8")]
        public _003C_003Ec__DisplayClass149_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1F8 token=0x600D1F8 RVA=unavailable");
        }

        [Token(Token = "0x600D1F9")]
        internal bool _003CParseMineExplosionData_003Eb__0(MineDirectional mine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1F9 token=0x600D1F9 RVA=unavailable");
        }
    }

    [Token(Token = "0x2002084")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass175_0
    {
        [Token(Token = "0x400BC69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public NetworkGame<TPlayerOwner> _003C_003E4__this;

        [Token(Token = "0x400BC6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool complete;

        [Token(Token = "0x600D1FA")]
        public _003C_003Ec__DisplayClass175_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1FA token=0x600D1FA RVA=unavailable");
        }

        [Token(Token = "0x600D1FB")]
        internal void _003CFadeOutCoroutine_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1FB token=0x600D1FB RVA=unavailable");
        }
    }

    [Token(Token = "0x2002085")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass177_0
    {
        [Token(Token = "0x400BC6B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool complete;

        [Token(Token = "0x400BC6C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ErrorWindowContext context;

        [Token(Token = "0x600D1FC")]
        public _003C_003Ec__DisplayClass177_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1FC token=0x600D1FC RVA=unavailable");
        }

        [Token(Token = "0x600D1FD")]
        internal void _003CErrorShowCoroutine_003Eg__Continue_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1FD token=0x600D1FD RVA=unavailable");
        }

        [Token(Token = "0x600D1FE")]
        internal void _003CErrorShowCoroutine_003Eg__CloseHandler_007C1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1FE token=0x600D1FE RVA=unavailable");
        }
    }

    [Token(Token = "0x2002086")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass87_0
    {
        [Token(Token = "0x400BC6D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public PlayerLoopSystem[] originalSubsystems;

        [Token(Token = "0x400BC6E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public PlayerLoopSystem parent;

        [Token(Token = "0x400BC6F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public PlayerLoopSystem currentLoop;

        [Token(Token = "0x600D1FF")]
        public _003C_003Ec__DisplayClass87_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1FF token=0x600D1FF RVA=unavailable");
        }

        [Token(Token = "0x600D200")]
        internal void _003CEFT_002EINetworkGame_002ERun_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D200 token=0x600D200 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002087")]
    [CompilerGenerated]
    private struct _003CEFT_002DINetworkGame_002DRun_003Ed__87 : IAsyncStateMachine
    {
        [Token(Token = "0x400BC70")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BC71")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BC72")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public NetworkGame<TPlayerOwner> _003C_003E4__this;

        [Token(Token = "0x400BC73")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool fastReconnect;

        [Token(Token = "0x400BC74")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public INetworkGameSession session;

        [Token(Token = "0x400BC75")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool canRespawn;

        [Token(Token = "0x400BC76")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public GameDateTime gameDateTime;

        [Token(Token = "0x400BC77")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public float fixedDeltaTime;

        [Token(Token = "0x400BC78")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public VoipSettings voipSettings;

        [Token(Token = "0x400BC79")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string[] customizations;

        [Token(Token = "0x400BC7A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ResourceKey[] prefabs;

        [Token(Token = "0x400BC7B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool speedLimitsEnabled;

        [Token(Token = "0x400BC7C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SpeedLimiter.Config speedLimits;

        [Token(Token = "0x400BC7D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public WeatherNode[] weathers;

        [Token(Token = "0x400BC7E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ESeason season;

        [Token(Token = "0x400BC7F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SeasonsSettings seasonsSettings;

        [Token(Token = "0x400BC80")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool snowWetRendererDisabled;

        [Token(Token = "0x400BC81")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IDictionary<string, int> interactables;

        [Token(Token = "0x400BC82")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private Task _003CbackgroundMusicFadeTask_003E5__2;

        [Token(Token = "0x400BC83")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private bool _003CshouldForceMode_003E5__3;

        [Token(Token = "0x400BC84")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private GlobalConfiguration _003CglobalSettings_003E5__4;

        [Token(Token = "0x400BC85")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private SoundSettingsController _003CsoundController_003E5__5;

        [Token(Token = "0x400BC86")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400BC87")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TasksExtensions.OperationAwaiter _003C_003Eu__2;

        [Token(Token = "0x600D201")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D201 token=0x600D201 RVA=unavailable");
        }

        [Token(Token = "0x600D202")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D202 token=0x600D202 RVA=unavailable");
        }
    }

    [Token(Token = "0x2002088")]
    [CompilerGenerated]
    private sealed class _003CErrorShowCoroutine_003Ed__177 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400BC88")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private int _003C_003E1__state;

        [Token(Token = "0x400BC89")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private object _003C_003E2__current;

        [Token(Token = "0x400BC8A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string error;

        [Token(Token = "0x400BC8B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private _003C_003Ec__DisplayClass177_0 _003C_003E8__1;

        [Token(Token = "0x400BC8C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap1;

        [Token(Token = "0x17001E53")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600D207")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D207 token=0x600D207 RVA=unavailable"); }
        }

        [Token(Token = "0x17001E54")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600D209")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D209 token=0x600D209 RVA=unavailable"); }
        }

        [Token(Token = "0x600D203")]
        [DebuggerHidden]
        public _003CErrorShowCoroutine_003Ed__177(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D203 token=0x600D203 RVA=unavailable");
        }

        [Token(Token = "0x600D204")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D204 token=0x600D204 RVA=unavailable");
        }

        [Token(Token = "0x600D205")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D205 token=0x600D205 RVA=unavailable");
        }

        [Token(Token = "0x600D206")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D206 token=0x600D206 RVA=unavailable");
        }

        [Token(Token = "0x600D208")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D208 token=0x600D208 RVA=unavailable");
        }
    }

    [Token(Token = "0x2002089")]
    [CompilerGenerated]
    private sealed class _003CFadeOutCoroutine_003Ed__175 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400BC8D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private int _003C_003E1__state;

        [Token(Token = "0x400BC8E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private object _003C_003E2__current;

        [Token(Token = "0x400BC8F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public NetworkGame<TPlayerOwner> _003C_003E4__this;

        [Token(Token = "0x400BC90")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private _003C_003Ec__DisplayClass175_0 _003C_003E8__1;

        [Token(Token = "0x400BC91")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap1;

        [Token(Token = "0x400BC92")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private float _003Ctime_003E5__3;

        [Token(Token = "0x17001E55")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600D20E")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D20E token=0x600D20E RVA=unavailable"); }
        }

        [Token(Token = "0x17001E56")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600D210")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D210 token=0x600D210 RVA=unavailable"); }
        }

        [Token(Token = "0x600D20A")]
        [DebuggerHidden]
        public _003CFadeOutCoroutine_003Ed__175(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D20A token=0x600D20A RVA=unavailable");
        }

        [Token(Token = "0x600D20B")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D20B token=0x600D20B RVA=unavailable");
        }

        [Token(Token = "0x600D20C")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D20C token=0x600D20C RVA=unavailable");
        }

        [Token(Token = "0x600D20D")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D20D token=0x600D20D RVA=unavailable");
        }

        [Token(Token = "0x600D20F")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D20F token=0x600D20F RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200208A")]
    [CompilerGenerated]
    private struct _003CGameStartingAsync_003Ed__124 : IAsyncStateMachine
    {
        [Token(Token = "0x400BC93")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BC94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BC95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public NetworkGame<TPlayerOwner> _003C_003E4__this;

        [Token(Token = "0x400BC96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public float pastTime;

        [Token(Token = "0x400BC97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int sessionSeconds;

        [Token(Token = "0x400BC98")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D211")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D211 token=0x600D211 RVA=unavailable");
        }

        [Token(Token = "0x600D212")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D212 token=0x600D212 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200208B")]
    [CompilerGenerated]
    private struct _003CProcessPlayerSpawnProfileChunk_003Ed__132 : IAsyncStateMachine
    {
        [Token(Token = "0x400BC99")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BC9A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BC9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public NetworkGame<TPlayerOwner> _003C_003E4__this;

        [Token(Token = "0x400BC9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public NetworkMessage networkMessage;

        [Token(Token = "0x400BC9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private ClientPlayer.ChunkedProfileSpawnParameters _003Cpending_003E5__2;

        [Token(Token = "0x400BC9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D213")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D213 token=0x600D213 RVA=unavailable");
        }

        [Token(Token = "0x600D214")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D214 token=0x600D214 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200208C")]
    [CompilerGenerated]
    private struct _003CProcessVolumetricInitialStateChunk_003Ed__135 : IAsyncStateMachine
    {
        [Token(Token = "0x400BC9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BCA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BCA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public NetworkMessage networkMessage;

        [Token(Token = "0x400BCA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public NetworkGame<TPlayerOwner> _003C_003E4__this;

        [Token(Token = "0x400BCA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<VolumeInitialStateMessage> _003C_003Eu__1;

        [Token(Token = "0x600D215")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D215 token=0x600D215 RVA=unavailable");
        }

        [Token(Token = "0x600D216")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D216 token=0x600D216 RVA=unavailable");
        }
    }

    [Token(Token = "0x200208D")]
    [CompilerGenerated]
    private sealed class _003CRestartGameCoroutine_003Ed__142 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400BCA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private int _003C_003E1__state;

        [Token(Token = "0x400BCA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private object _003C_003E2__current;

        [Token(Token = "0x400BCA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public NetworkGame<TPlayerOwner> _003C_003E4__this;

        [Token(Token = "0x17001E57")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600D21A")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D21A token=0x600D21A RVA=unavailable"); }
        }

        [Token(Token = "0x17001E58")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600D21C")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D21C token=0x600D21C RVA=unavailable"); }
        }

        [Token(Token = "0x600D217")]
        [DebuggerHidden]
        public _003CRestartGameCoroutine_003Ed__142(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D217 token=0x600D217 RVA=unavailable");
        }

        [Token(Token = "0x600D218")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D218 token=0x600D218 RVA=unavailable");
        }

        [Token(Token = "0x600D219")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D219 token=0x600D219 RVA=unavailable");
        }

        [Token(Token = "0x600D21B")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D21B token=0x600D21B RVA=unavailable");
        }
    }

    [Token(Token = "0x200208E")]
    [CompilerGenerated]
    private sealed class _003CStopCoroutine_003Ed__158 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400BCA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private int _003C_003E1__state;

        [Token(Token = "0x400BCA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private object _003C_003E2__current;

        [Token(Token = "0x400BCA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public NetworkGame<TPlayerOwner> _003C_003E4__this;

        [Token(Token = "0x400BCAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private bool _003CisCutscenePlay_003E5__2;

        [Token(Token = "0x400BCAB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap2;

        [Token(Token = "0x400BCAC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private float _003CstopTime_003E5__4;

        [Token(Token = "0x400BCAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private ClientMetrics _003CclientMetrics_003E5__5;

        [Token(Token = "0x400BCAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private Result<ExitStatus, TimeSpan> _003Cresult_003E5__6;

        [Token(Token = "0x400BCAF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private IDisposable _003C_003E7__wrap6;

        [Token(Token = "0x400BCB0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap7;

        [Token(Token = "0x400BCB1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private ExitStatus _003CexitStatus_003E5__9;

        [Token(Token = "0x400BCB2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private Task _003CsessionEndTask_003E5__10;

        [Token(Token = "0x17001E59")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600D224")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D224 token=0x600D224 RVA=unavailable"); }
        }

        [Token(Token = "0x17001E5A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600D226")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D226 token=0x600D226 RVA=unavailable"); }
        }

        [Token(Token = "0x600D21D")]
        [DebuggerHidden]
        public _003CStopCoroutine_003Ed__158(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D21D token=0x600D21D RVA=unavailable");
        }

        [Token(Token = "0x600D21E")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D21E token=0x600D21E RVA=unavailable");
        }

        [Token(Token = "0x600D21F")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D21F token=0x600D21F RVA=unavailable");
        }

        [Token(Token = "0x600D220")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D220 token=0x600D220 RVA=unavailable");
        }

        [Token(Token = "0x600D221")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D221 token=0x600D221 RVA=unavailable");
        }

        [Token(Token = "0x600D222")]
        private void _003C_003Em__Finally3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D222 token=0x600D222 RVA=unavailable");
        }

        [Token(Token = "0x600D223")]
        private void _003C_003Em__Finally4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D223 token=0x600D223 RVA=unavailable");
        }

        [Token(Token = "0x600D225")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D225 token=0x600D225 RVA=unavailable");
        }
    }

    [Token(Token = "0x400BC29")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private float _lastSpawnTime;

    [Token(Token = "0x400BC2A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected VoipSettings _voipSettings;

    [Token(Token = "0x400BC2B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private float _sqrVoipDistance;

    [Token(Token = "0x400BC2C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x400BC2D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected readonly Dictionary<int, IPlayer> _players;

    [Token(Token = "0x400BC2E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected ObservedPlayerControllers _observedPlayerControllers;

    [Token(Token = "0x400BC2F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected ClientWorld _clientWorld;

    [Token(Token = "0x400BC30")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected ClientGameWorld _gameWorld;

    [Token(Token = "0x400BC31")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected Action _runCallback;

    [Token(Token = "0x400BC32")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected Callback<ExitStatus, TimeSpan, ClientMetrics> _callback;

    [Token(Token = "0x400BC33")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected Action _restoreSubSystemsAction;

    [Token(Token = "0x400BC34")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private Coroutine _stopCoroutine;

    [Token(Token = "0x400BC35")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected LocationSettings.Location _location;

    [Token(Token = "0x400BC36")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected InsuranceCompany _insurance;

    [Token(Token = "0x400BC37")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected bool _canRespawn;

    [Token(Token = "0x400BC38")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected ClientPlayer _clientPlayer;

    [Token(Token = "0x400BC39")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected TPlayerOwner _playerOwner;

    [Token(Token = "0x400BC3A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected ESideType _menuSideType;

    [Token(Token = "0x400BC3B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected ERaidMode _raidMode;

    [Token(Token = "0x400BC3C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected ProfileStatus _profileStatus;

    [Token(Token = "0x400BC3D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected Profile _playerProfile;

    [Token(Token = "0x400BC3E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected Profile _savageProfile;

    [Token(Token = "0x400BC3F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected BufferZoneDataReciever _bufferZoneDataReciever;

    [Token(Token = "0x400BC40")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected IInputTree _inputTree;

    [Token(Token = "0x400BC41")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected GameUI _gameUI;

    [Token(Token = "0x400BC42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected IClientSession _backEndSession;

    [Token(Token = "0x400BC43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected ClientMetricsCollector _metricsCollector;

    [Token(Token = "0x400BC44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected ClientMetricsEvents _metricsEvents;

    [Token(Token = "0x400BC45")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected AirdropDataReceiver _airdropDataReceiver;

    [Token(Token = "0x400BC46")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected InRaidSpectatorController _inRaidSpectatorController;

    [Token(Token = "0x400BC47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected INetworkGameSession _session;

    [Token(Token = "0x400BC48")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CanBeNull]
    protected ReleaseProfilerSpikeAnalyser _releaseProfilerSpikeAnalyser;

    [Token(Token = "0x400BC49")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CanBeNull]
    protected ObservedPlayerMessageReceiver _observedPlayerMessageReceiver;

    [Token(Token = "0x400BC4A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly IBitReaderStream _dataReader;

    [Token(Token = "0x400BC4B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private VehicleMessageReceiver _vehicleMessageReceiver;

    [Token(Token = "0x400BC4C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private GameDateTime GameDateTime__BackingField;

    [Token(Token = "0x400BC4D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private ulong LocalIndex__BackingField;

    [Token(Token = "0x400BC4E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private float LocalTime__BackingField;

    [Token(Token = "0x400BC4F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_UpdateByUnity;

    [Token(Token = "0x400BC50")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private DisconnectionReason _disconnectionReason;

    [Token(Token = "0x400BC51")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _fastReconnect;

    [Token(Token = "0x400BC52")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected readonly CancellationTokenSource _stopTokenSource;

    [Token(Token = "0x400BC53")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    internal Task MapLoadGate;

    [Token(Token = "0x400BC54")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private Result<ExitStatus, TimeSpan>? _result;

    [Token(Token = "0x400BC55")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private uint _maxDiffDateTime;

    [Token(Token = "0x400BC56")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private DateTime _lastFixedUpdate;

    [Token(Token = "0x400BC57")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private DateTime _lastUpdate;

    [Token(Token = "0x400BC58")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private DateTime _lastLateUpdate;

    [Token(Token = "0x400BC59")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private string _lifecycleLogFormat;

    [Token(Token = "0x400BC5A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private ClientPlayer.ChunkedProfileSpawnParameters _pendingChunkedProfileSpawn;

    [Token(Token = "0x400BC5B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private byte[] _playerSpawnProfileChunkBuffer;

    [Token(Token = "0x400BC5C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private byte[] _volumetricInitialStateZipBuffer;

    [Token(Token = "0x17001E43")]
    public override float LastServerTimeStamp
    {
        [Token(Token = "0x600D176")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D176 token=0x600D176 RVA=unavailable"); }
    }

    [Token(Token = "0x17001E44")]
    protected Profile SelectedProfile
    {
        [Token(Token = "0x600D177")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D177 token=0x600D177 RVA=unavailable"); }
    }

    [Token(Token = "0x17001E45")]
    public IClientSession BackEndSession
    {
        [Token(Token = "0x600D178")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D178 token=0x600D178 RVA=unavailable"); }
    }

    [Token(Token = "0x17001E46")]
    public override int LastServerFrameId
    {
        [Token(Token = "0x600D179")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D179 token=0x600D179 RVA=unavailable"); }
    }

    [Token(Token = "0x17001E47")]
    public GameDateTime GameDateTime
    {
        [Token(Token = "0x600D17A")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D17A token=0x600D17A RVA=unavailable"); }
        [Token(Token = "0x600D17B")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D17B token=0x600D17B RVA=unavailable"); }
    }

    [Token(Token = "0x17001E48")]
    public ulong LocalIndex
    {
        [Token(Token = "0x600D17C")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D17C token=0x600D17C RVA=unavailable"); }
        [Token(Token = "0x600D17D")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D17D token=0x600D17D RVA=unavailable"); }
    }

    [Token(Token = "0x17001E49")]
    public float LocalTime
    {
        [Token(Token = "0x600D17E")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D17E token=0x600D17E RVA=unavailable"); }
        [Token(Token = "0x600D17F")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D17F token=0x600D17F RVA=unavailable"); }
    }

    [Token(Token = "0x17001E4A")]
    public override string LocationId
    {
        [Token(Token = "0x600D183")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D183 token=0x600D183 RVA=unavailable"); }
    }

    [Token(Token = "0x17001E4B")]
    public Transform Transform
    {
        [Token(Token = "0x600D184")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D184 token=0x600D184 RVA=unavailable"); }
    }

    [Token(Token = "0x17001E4C")]
    public override string LocationObjectId
    {
        [Token(Token = "0x600D185")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D185 token=0x600D185 RVA=unavailable"); }
    }

    [Token(Token = "0x17001E4D")]
    protected override string ProfileId
    {
        [Token(Token = "0x600D186")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D186 token=0x600D186 RVA=unavailable"); }
    }

    [Token(Token = "0x17001E4E")]
    protected override int RaidID
    {
        [Token(Token = "0x600D187")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D187 token=0x600D187 RVA=unavailable"); }
    }

    [Token(Token = "0x17001E4F")]
    public override int LocalRaidId
    {
        [Token(Token = "0x600D188")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D188 token=0x600D188 RVA=unavailable"); }
    }

    [Token(Token = "0x17001E50")]
    public override bool IsFastReconnect
    {
        [Token(Token = "0x600D189")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D189 token=0x600D189 RVA=unavailable"); }
    }

    [Token(Token = "0x17001E51")]
    public string ClientProfileId
    {
        [Token(Token = "0x600D18A")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D18A token=0x600D18A RVA=unavailable"); }
    }

    [Token(Token = "0x17001E52")]
    protected override GameUI GameUi
    {
        [Token(Token = "0x600D18B")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D18B token=0x600D18B RVA=unavailable"); }
    }

    [Token(Token = "0x14000266")]
    public event Action UpdateByUnity
    {
        [Token(Token = "0x600D180")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D180 token=0x600D180 RVA=unavailable"); }
        [Token(Token = "0x600D181")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D181 token=0x600D181 RVA=unavailable"); }
    }

    [Token(Token = "0x600D173")]
    private bool Dissonance_002ENetworking_002EClient_002EIClientHearingTable_002EIsHeard()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D173 token=0x600D173 RVA=unavailable");
    }

    [Token(Token = "0x600D174")]
    private void Dissonance_002ENetworking_002EClient_002EIClientHearingTable_002EReportAbuse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D174 token=0x600D174 RVA=unavailable");
    }

    [Token(Token = "0x600D175")]
    private static void CustomUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D175 token=0x600D175 RVA=unavailable");
    }

    [Token(Token = "0x600D182")]
    public void BotDespawn(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D182 token=0x600D182 RVA=unavailable");
    }

    [Token(Token = "0x600D18C")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D18C token=0x600D18C RVA=unavailable");
    }

    [Token(Token = "0x600D18D")]
    [AsyncStateMachine(typeof(NetworkGame<>._003CEFT_002DINetworkGame_002DRun_003Ed__87))]
    private Task EFT_002EINetworkGame_002ERun(
        INetworkGameSession session,
        bool canRespawn,
        GameDateTime gameDateTime,
        IDictionary<string, int> interactables,
        ResourceKey[] prefabs,
        string[] customizations,
        WeatherNode[] weathers,
        ESeason season,
        bool snowWetRendererDisabled,
        SeasonsSettings seasonsSettings,
        float fixedDeltaTime,
        bool speedLimitsEnabled,
        SpeedLimiter.Config speedLimits,
        bool fastReconnect,
        VoipSettings voipSettings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D18D token=0x600D18D RVA=unavailable");
    }

    [Token(Token = "0x600D18E")]
    internal void MarkAsFastReconnect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D18E token=0x600D18E RVA=unavailable");
    }

    [Token(Token = "0x600D18F")]
    protected override void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D18F token=0x600D18F RVA=unavailable");
    }

    [Token(Token = "0x600D190")]
    protected virtual ObservedPlayerControllerFactory GetPlayersControllerFactory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D190 token=0x600D190 RVA=unavailable");
    }

    [Token(Token = "0x600D191")]
    protected void RestoreSubSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D191 token=0x600D191 RVA=unavailable");
    }

    [Token(Token = "0x600D192")]
    public virtual void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D192 token=0x600D192 RVA=unavailable");
    }

    [Token(Token = "0x600D193")]
    protected virtual Task ApplyCoopSetting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D193 token=0x600D193 RVA=unavailable");
    }

    [Token(Token = "0x600D194")]
    public virtual void Abort(string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D194 token=0x600D194 RVA=unavailable");
    }

    [Token(Token = "0x600D195")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D195 token=0x600D195 RVA=unavailable");
    }

    [Token(Token = "0x600D196")]
    protected override void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D196 token=0x600D196 RVA=unavailable");
    }

    [Token(Token = "0x600D197")]
    private void OnFixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D197 token=0x600D197 RVA=unavailable");
    }

    [Token(Token = "0x600D198")]
    private void OnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D198 token=0x600D198 RVA=unavailable");
    }

    [Token(Token = "0x600D199")]
    private void OnLateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D199 token=0x600D199 RVA=unavailable");
    }

    [Token(Token = "0x600D19A")]
    private Task EFT_002EINetworkGame_002EWorldSpawn(NetworkMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D19A token=0x600D19A RVA=unavailable");
    }

    [Token(Token = "0x600D19B")]
    private void EFT_002EINetworkGame_002EReceiveWorldSyncAbles(NetworkMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D19B token=0x600D19B RVA=unavailable");
    }

    [Token(Token = "0x600D19C")]
    private void EFT_002EINetworkGame_002EWorldSpawnLoot(NetworkMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D19C token=0x600D19C RVA=unavailable");
    }

    [Token(Token = "0x600D19D")]
    private void EFT_002EINetworkGame_002EPlayerSpawn(NetworkReader reader, Callback<int> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D19D token=0x600D19D RVA=unavailable");
    }

    [Token(Token = "0x600D19E")]
    private void SendDelegate(NetworkChannel channel, NetworkMessageType messageType, in ArraySegment<byte> segment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D19E token=0x600D19E RVA=unavailable");
    }

    [Token(Token = "0x600D19F")]
    protected virtual void CallbackOnClientDeserializeInitialState(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D19F token=0x600D19F RVA=unavailable");
    }

    [Token(Token = "0x600D1A0")]
    protected virtual void ModifyMetabolism(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1A0 token=0x600D1A0 RVA=unavailable");
    }

    [Token(Token = "0x600D1A1")]
    protected ClientPlayer GetClientPlayer(int id, Vector3 position, int sendRate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1A1 token=0x600D1A1 RVA=unavailable");
    }

    [Token(Token = "0x600D1A2")]
    public virtual void ObserverDespawn(NetworkReader reader, Callback<int> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1A2 token=0x600D1A2 RVA=unavailable");
    }

    [Token(Token = "0x600D1A3")]
    private void OnStatusChanged(ExfiltrationPoint point, EExfiltrationStatus prevStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1A3 token=0x600D1A3 RVA=unavailable");
    }

    [Token(Token = "0x600D1A4")]
    private void ReceivePlayerSynchronization(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1A4 token=0x600D1A4 RVA=unavailable");
    }

    [Token(Token = "0x600D1A5")]
    private Task EFT_002EINetworkGame_002EGameSpawned()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1A5 token=0x600D1A5 RVA=unavailable");
    }

    [Token(Token = "0x600D1A6")]
    public virtual void GameMatching(float playersReady, float playersToWait, float secondsLeftToStart, float maxWaitSeconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1A6 token=0x600D1A6 RVA=unavailable");
    }

    [Token(Token = "0x600D1A7")]
    public virtual void GameStarting(int seconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1A7 token=0x600D1A7 RVA=unavailable");
    }

    [Token(Token = "0x600D1A8")]
    protected abstract void ShowFinalCountdownScreen(int seconds);

    [Token(Token = "0x600D1A9")]
    protected virtual void CreateCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1A9 token=0x600D1A9 RVA=unavailable");
    }

    [Token(Token = "0x600D1AA")]
    private void SyncEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1AA token=0x600D1AA RVA=unavailable");
    }

    [Token(Token = "0x600D1AB")]
    public virtual void GameStartingWithTeleport(Vector3 position, int exfiltrationId, string entryPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1AB token=0x600D1AB RVA=unavailable");
    }

    [Token(Token = "0x600D1AC")]
    public virtual void GameStarted(float pastTime, int sessionSeconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1AC token=0x600D1AC RVA=unavailable");
    }

    [Token(Token = "0x600D1AD")]
    [AsyncStateMachine(typeof(NetworkGame<>._003CGameStartingAsync_003Ed__124))]
    private Task GameStartingAsync(float pastTime, int sessionSeconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1AD token=0x600D1AD RVA=unavailable");
    }

    [Token(Token = "0x600D1AE")]
    private void RefreshCountdownExfiltrationUi(ExfiltrationPoint[] points, SecretExfiltrationPoint[] secretPoints)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1AE token=0x600D1AE RVA=unavailable");
    }

    [Token(Token = "0x600D1AF")]
    private void ReceiveWorldSynchronization(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1AF token=0x600D1AF RVA=unavailable");
    }

    [Token(Token = "0x600D1B0")]
    public void ReceiveVolumetricSystemInitialState(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1B0 token=0x600D1B0 RVA=unavailable");
    }

    [Token(Token = "0x600D1B1")]
    public void BeginChunkedPlayerSpawnProfile(
        ClientPlayer player,
        byte[] messageTail,
        ClientPlayer.ChunkedProfileSpawnParameters parameters
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1B1 token=0x600D1B1 RVA=unavailable");
    }

    [Token(Token = "0x600D1B2")]
    public void ReceivePlayerSpawnProfileChunk(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1B2 token=0x600D1B2 RVA=unavailable");
    }

    [Token(Token = "0x600D1B3")]
    [AsyncStateMachine(typeof(NetworkGame<>._003CProcessPlayerSpawnProfileChunk_003Ed__132))]
    private Task ProcessPlayerSpawnProfileChunk(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1B3 token=0x600D1B3 RVA=unavailable");
    }

    [Token(Token = "0x600D1B4")]
    private void FailChunkedPlayerSpawnProfile(string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1B4 token=0x600D1B4 RVA=unavailable");
    }

    [Token(Token = "0x600D1B5")]
    [AsyncStateMachine(typeof(NetworkGame<>._003CProcessVolumetricInitialStateChunk_003Ed__135))]
    private Task ProcessVolumetricInitialStateChunk(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1B5 token=0x600D1B5 RVA=unavailable");
    }

    [Token(Token = "0x600D1B6")]
    private void ReceiveChannelDataData(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1B6 token=0x600D1B6 RVA=unavailable");
    }

    [Token(Token = "0x600D1B7")]
    public virtual void Spawn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1B7 token=0x600D1B7 RVA=unavailable");
    }

    [Token(Token = "0x600D1B8")]
    public virtual void GameRestarted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1B8 token=0x600D1B8 RVA=unavailable");
    }

    [Token(Token = "0x600D1B9")]
    protected virtual void Go()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1B9 token=0x600D1B9 RVA=unavailable");
    }

    [Token(Token = "0x600D1BA")]
    protected abstract TPlayerOwner PlayerOwnerFactory();

    [Token(Token = "0x600D1BB")]
    protected abstract void NetworkLeaveGame();

    [Token(Token = "0x600D1BC")]
    [IteratorStateMachine(typeof(NetworkGame<>._003CRestartGameCoroutine_003Ed__142))]
    private IEnumerator RestartGameCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1BC token=0x600D1BC RVA=unavailable");
    }

    [Token(Token = "0x600D1BD")]
    public void StartGameTimerEventHandler(StartGameTimerEvent eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1BD token=0x600D1BD RVA=unavailable");
    }

    [Token(Token = "0x600D1BE")]
    public virtual void GetTraderServicesData(string profileID, string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1BE token=0x600D1BE RVA=unavailable");
    }

    [Token(Token = "0x600D1BF")]
    public void ReceiveRaidDialogEntryOccupancySync(string pointId, int occupantRaidID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1BF token=0x600D1BF RVA=unavailable");
    }

    [Token(Token = "0x600D1C0")]
    public virtual void GameRestarting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1C0 token=0x600D1C0 RVA=unavailable");
    }

    [Token(Token = "0x600D1C1")]
    public void OnDisconnectStatusAccepted(DisconnectionReason disconnectionReason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1C1 token=0x600D1C1 RVA=unavailable");
    }

    [Token(Token = "0x600D1C2")]
    public void VoipAbuseNotification()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1C2 token=0x600D1C2 RVA=unavailable");
    }

    [Token(Token = "0x600D1C3")]
    public void ParseMineExplosionData(byte[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1C3 token=0x600D1C3 RVA=unavailable");
    }

    [Token(Token = "0x600D1C4")]
    public void ParseAirdropContainerData(byte[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1C4 token=0x600D1C4 RVA=unavailable");
    }

    [Token(Token = "0x600D1C5")]
    public virtual void GameStopping()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1C5 token=0x600D1C5 RVA=unavailable");
    }

    [Token(Token = "0x600D1C6")]
    public virtual void GetRadioTransmitterData(string profileID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1C6 token=0x600D1C6 RVA=unavailable");
    }

    [Token(Token = "0x600D1C7")]
    public virtual void GameStopped(ExitStatus exitStatus, TimeSpan playTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1C7 token=0x600D1C7 RVA=unavailable");
    }

    [Token(Token = "0x600D1C8")]
    public virtual void GameOverSaveStatus(RpcGameOverSaveStatusMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1C8 token=0x600D1C8 RVA=unavailable");
    }

    [Token(Token = "0x600D1C9")]
    public virtual void SoftStopNotification(TimeSpan sessionTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1C9 token=0x600D1C9 RVA=unavailable");
    }

    [Token(Token = "0x600D1CA")]
    protected virtual void Stop(Result<ExitStatus, TimeSpan>? result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1CA token=0x600D1CA RVA=unavailable");
    }

    [Token(Token = "0x600D1CB")]
    private bool IsClientOnlyCutscenesPlay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1CB token=0x600D1CB RVA=unavailable");
    }

    [Token(Token = "0x600D1CC")]
    [IteratorStateMachine(typeof(NetworkGame<>._003CStopCoroutine_003Ed__158))]
    private IEnumerator StopCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1CC token=0x600D1CC RVA=unavailable");
    }

    [Token(Token = "0x600D1CD")]
    private void DestroyBotTool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1CD token=0x600D1CD RVA=unavailable");
    }

    [Token(Token = "0x600D1CE")]
    private void HideGameUIPanels()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1CE token=0x600D1CE RVA=unavailable");
    }

    [Token(Token = "0x600D1CF")]
    protected virtual ClientMetrics CollectMetrics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1CF token=0x600D1CF RVA=unavailable");
    }

    [Token(Token = "0x600D1D0")]
    protected void DestroyResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1D0 token=0x600D1D0 RVA=unavailable");
    }

    [Token(Token = "0x600D1D1")]
    public void AirdropFlareSuccessEvent(bool canSpawnAirdrop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1D1 token=0x600D1D1 RVA=unavailable");
    }

    [Token(Token = "0x600D1D2")]
    public void ParseCreateCorpseData(byte[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1D2 token=0x600D1D2 RVA=unavailable");
    }

    [Token(Token = "0x600D1D3")]
    public void ParseBufferZoneData(byte[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1D3 token=0x600D1D3 RVA=unavailable");
    }

    [Token(Token = "0x600D1D4")]
    public void ReceiveClientRadioTransmitterData(RadioTransmitterData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1D4 token=0x600D1D4 RVA=unavailable");
    }

    [Token(Token = "0x600D1D5")]
    public void ReceiveObserverRadioTransmitterData(RadioTransmitterData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1D5 token=0x600D1D5 RVA=unavailable");
    }

    [Token(Token = "0x600D1D6")]
    public void SendCommonEventData(ArraySegment<byte> segment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1D6 token=0x600D1D6 RVA=unavailable");
    }

    [Token(Token = "0x600D1D7")]
    public void GetNewQuestTemplates(byte[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1D7 token=0x600D1D7 RVA=unavailable");
    }

    [Token(Token = "0x600D1D8")]
    public void ConfirmQuestTemplates(string profileId, string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1D8 token=0x600D1D8 RVA=unavailable");
    }

    [Token(Token = "0x600D1D9")]
    public void ReceiveTraderServicesData(byte[] packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1D9 token=0x600D1D9 RVA=unavailable");
    }

    [Token(Token = "0x600D1DA")]
    public void ReceiveLighthouseTraderZoneData(LighthouseTraderZoneData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1DA token=0x600D1DA RVA=unavailable");
    }

    [Token(Token = "0x600D1DB")]
    public void ReceiveCompletedAchievementsData(CompletedAchievementConditionsData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1DB token=0x600D1DB RVA=unavailable");
    }

    [Token(Token = "0x600D1DC")]
    private bool TryFindMyPlayer(out ClientPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1DC token=0x600D1DC RVA=unavailable");
    }

    [Token(Token = "0x600D1DD")]
    [IteratorStateMachine(typeof(NetworkGame<>._003CFadeOutCoroutine_003Ed__175))]
    protected virtual IEnumerator FadeOutCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1DD token=0x600D1DD RVA=unavailable");
    }

    [Token(Token = "0x600D1DE")]
    protected abstract void CloseScreensForced();

    [Token(Token = "0x600D1DF")]
    [IteratorStateMachine(typeof(NetworkGame<>._003CErrorShowCoroutine_003Ed__177))]
    private IEnumerator ErrorShowCoroutine(string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1DF token=0x600D1DF RVA=unavailable");
    }

    [Token(Token = "0x600D1E0")]
    public void ReceiveLeftHandData(RpcSendLeftHandDataMessage.LeftHandData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1E0 token=0x600D1E0 RVA=unavailable");
    }

    [Token(Token = "0x600D1E1")]
    public void RecieveSyncWeaponData(ItemDescriptor weaponDescriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1E1 token=0x600D1E1 RVA=unavailable");
    }

    [Token(Token = "0x600D1E2")]
    public void SyncEffects(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1E2 token=0x600D1E2 RVA=unavailable");
    }

    [Token(Token = "0x600D1E3")]
    protected NetworkGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1E3 token=0x600D1E3 RVA=unavailable");
    }

    [Token(Token = "0x600D1E4")]
    [CompilerGenerated]
    private void _003CEFT_002EINetworkGame_002ERun_003Eb__87_1(InitLevelProgress p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1E4 token=0x600D1E4 RVA=unavailable");
    }

    [Token(Token = "0x600D1E5")]
    [CompilerGenerated]
    private bool _003COnStatusChanged_003Eb__114_0(Player x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1E5 token=0x600D1E5 RVA=unavailable");
    }

    [Token(Token = "0x600D1E6")]
    [CompilerGenerated]
    private bool _003CRefreshCountdownExfiltrationUi_003Eb__125_0(Player x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1E6 token=0x600D1E6 RVA=unavailable");
    }

    [Token(Token = "0x600D1E7")]
    [CompilerGenerated]
    private bool _003CRefreshCountdownExfiltrationUi_003Eb__125_1(Player x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1E7 token=0x600D1E7 RVA=unavailable");
    }

    [Token(Token = "0x600D1E8")]
    [CompilerGenerated]
    private VolumeInitialStateMessage _003CProcessVolumetricInitialStateChunk_003Eb__135_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1E8 token=0x600D1E8 RVA=unavailable");
    }

    [Token(Token = "0x600D1E9")]
    [CompilerGenerated]
    private void _003CGo_003Eb__139_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1E9 token=0x600D1E9 RVA=unavailable");
    }

    [Token(Token = "0x600D1EA")]
    [CompilerGenerated]
    private void _003CGo_003Eb__139_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1EA token=0x600D1EA RVA=unavailable");
    }

    [Token(Token = "0x600D1EB")]
    [CompilerGenerated]
    private void _003CGo_003Eg__DiedHandler_007C139_3(EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1EB token=0x600D1EB RVA=unavailable");
    }

    [Token(Token = "0x600D1EC")]
    [CompilerGenerated]
    private void _003CGo_003Eb__139_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D1EC token=0x600D1EC RVA=unavailable");
    }
}
