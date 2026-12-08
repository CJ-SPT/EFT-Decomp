// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using EFT.GlobalEvents.AudioEvents;
using EFT.HealthSystem;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem.GameEvents;

[Token(Token = "0x200129C")]
public class RunddansEventAudioPlayer : IGameEventAudioPlayer
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200129D")]
    [CompilerGenerated]
    private struct _003CInit_003Ed__35 : IAsyncStateMachine
    {
        [Token(Token = "0x400712A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400712B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400712C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RunddansEventAudioPlayer _003C_003E4__this;

        [Token(Token = "0x400712D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x400712E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private KeyValuePair<int, EventObject> _003Cdata_003E5__3;

        [Token(Token = "0x400712F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<AudioClip> _003C_003Eu__1;

        [Token(Token = "0x4007130")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<TagBank> _003C_003Eu__2;

        [Token(Token = "0x60079AD")]
        [Address(RVA = "0x225CB70", Offset = "0x225B570", VA = "0x18225CB70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079AD token=0x60079AD RVA=0x225CB70");
        }

        [Token(Token = "0x60079AE")]
        [Address(RVA = "0x225D8A0", Offset = "0x225C2A0", VA = "0x18225D8A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079AE token=0x60079AE RVA=0x225D8A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200129E")]
    [CompilerGenerated]
    private struct _003CLoadObject_003Ed__36<T> : IAsyncStateMachine
        where T : UnityEngine.Object
    {
        [Token(Token = "0x4007131")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4007132")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

        [Token(Token = "0x4007133")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string path;

        [Token(Token = "0x4007134")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4007135")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private ResourceRequest _003CloadOperation_003E5__2;

        [Token(Token = "0x4007136")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x60079AF")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079AF token=0x60079AF RVA=unavailable");
        }

        [Token(Token = "0x60079B0")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079B0 token=0x60079B0 RVA=unavailable");
        }
    }

    [Token(Token = "0x400710C")]
    private const string EVENT_SUCCESSFUL_CLIP_PATH = "Audio/Events/Runddans/runddans_quest_done";

    [Token(Token = "0x400710D")]
    private const string GENERATOR_REPAIR_CLIP_PATH = "Audio/Events/Runddans/generator_repair_loop";

    [Token(Token = "0x400710E")]
    private const string FROSTBITE_BANK_PATH = "Audio/Events/Runddans/FrozenBuff/RunddansFrozenBuffSoundBank";

    [Token(Token = "0x400710F")]
    private const string EVENT_MIXER_NAME = "EventRadio";

    [Token(Token = "0x4007110")]
    private const string EVENT_MIXER_VOLUME = "EventRadioVolume";

    [Token(Token = "0x4007111")]
    private const string EVENT_MIXER_PITCH = "EventRadioPitch";

    [Token(Token = "0x4007112")]
    private const float VOLUME_FADE_IN_DURATION = 1f;

    [Token(Token = "0x4007113")]
    private const float PITCH_FADE_IN_DURATION = 2f;

    [Token(Token = "0x4007114")]
    private const float VOLUME_FADE_OUT_DURATION = 3f;

    [Token(Token = "0x4007115")]
    private const float PITCH_FADE_OUT_DURATION = 2f;

    [Token(Token = "0x4007116")]
    private const float MIN_VOLUME_DB = -80f;

    [Token(Token = "0x4007117")]
    private const float MIN_PITCH = 0.1f;

    [Token(Token = "0x4007118")]
    private const float MAX_VOLUME_DB = 0f;

    [Token(Token = "0x4007119")]
    private const float MAX_PITCH = 1f;

    [Token(Token = "0x400711A")]
    private const float MAX_DISTANCE_TO_PLAY_EVENT_CLIP = 100f;

    [Token(Token = "0x400711B")]
    private const float FROSTBIT_COOLDOWN = 30f;

    [Token(Token = "0x400711C")]
    private const string GENERATOR_INTERACTION_TAG = "Generator/Repair";

    [Token(Token = "0x400711D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly AudioMixer _eventRadioMixer;

    [Token(Token = "0x400711E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private Action _unsubscribeOnStop;

    [Token(Token = "0x400711F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private EventObject.EState _prevState;

    [Token(Token = "0x4007120")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private CancellationTokenSource _tokenSource;

    [Token(Token = "0x4007121")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private AudioClip _eventSuccessfulClip;

    [Token(Token = "0x4007122")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private AudioClip _generatorRepairClip;

    [Token(Token = "0x4007123")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private TagBank _frostbiteSoundBank;

    [Token(Token = "0x4007124")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private EventObject _generatorData;

    [Token(Token = "0x4007125")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private float _frostbiteSoundNextPlayTime;

    [Token(Token = "0x4007126")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    private int _myRaidId;

    [Token(Token = "0x4007127")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private IHealthController _myPlayerHealthController;

    [Token(Token = "0x4007128")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private BetterSource _playerInteractionSource;

    [Token(Token = "0x4007129")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private bool IsRunning__BackingField;

    [Token(Token = "0x17001267")]
    public bool IsRunning
    {
        [Token(Token = "0x600799D")]
        [Address(RVA = "0x714AA0", Offset = "0x7134A0", VA = "0x180714AA0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600799D nativeRVA=0x714AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsRunning__BackingField;
        }
        [Token(Token = "0x600799E")]
        [Address(RVA = "0x10C6AA0", Offset = "0x10C54A0", VA = "0x1810C6AA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600799E nativeRVA=0x10C6AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsRunning__BackingField = value;
        }
    }

    [Token(Token = "0x600799C")]
    [Address(RVA = "0x225AE20", Offset = "0x2259820", VA = "0x18225AE20")]
    public RunddansEventAudioPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600799C token=0x600799C RVA=0x225AE20");
    }

    [Token(Token = "0x600799F")]
    [Address(RVA = "0x225AFC0", Offset = "0x22599C0", VA = "0x18225AFC0", Slot = "5")]
    public void Run()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600799F token=0x600799F RVA=0x225AFC0");
    }

    [Token(Token = "0x60079A0")]
    [Address(RVA = "0x225B210", Offset = "0x2259C10", VA = "0x18225B210")]
    [AsyncStateMachine(typeof(_003CInit_003Ed__35))]
    private Task Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079A0 token=0x60079A0 RVA=0x225B210");
    }

    [Token(Token = "0x60079A1")]
    [AsyncStateMachine(typeof(_003CLoadObject_003Ed__36<>))]
    private Task<T> LoadObject<T>(string path, CancellationToken cancellationToken)
        where T : UnityEngine.Object
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079A1 token=0x60079A1 RVA=unavailable");
    }

    [Token(Token = "0x60079A2")]
    [Address(RVA = "0x225B3D0", Offset = "0x2259DD0", VA = "0x18225B3D0")]
    private void HandleMyPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079A2 token=0x60079A2 RVA=0x225B3D0");
    }

    [Token(Token = "0x60079A3")]
    [Address(RVA = "0x225B7A0", Offset = "0x225A1A0", VA = "0x18225B7A0")]
    private void OnPersonAdded(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079A3 token=0x60079A3 RVA=0x225B7A0");
    }

    [Token(Token = "0x60079A4")]
    [Address(RVA = "0x225B900", Offset = "0x225A300", VA = "0x18225B900")]
    private void GeneratorFinishedWorkHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079A4 token=0x60079A4 RVA=0x225B900");
    }

    [Token(Token = "0x60079A5")]
    [Address(RVA = "0x225BBD0", Offset = "0x225A5D0", VA = "0x18225BBD0")]
    private bool IsMyPlayerInRunddans()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079A5 token=0x60079A5 RVA=0x225BBD0");
    }

    [Token(Token = "0x60079A6")]
    [Address(RVA = "0x225BE10", Offset = "0x225A810", VA = "0x18225BE10")]
    private void PlayerInteractionEventHandler(PlayerInteractionEvent interactionEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079A6 token=0x60079A6 RVA=0x225BE10");
    }

    [Token(Token = "0x60079A7")]
    [Address(RVA = "0x225C000", Offset = "0x225AA00", VA = "0x18225C000", Slot = "6")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079A7 token=0x60079A7 RVA=0x225C000");
    }

    [Token(Token = "0x60079A8")]
    [Address(RVA = "0x225C470", Offset = "0x225AE70", VA = "0x18225C470")]
    private void PlayFrostbiteEffect(IHealthEffect healthEffect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079A8 token=0x60079A8 RVA=0x225C470");
    }

    [Token(Token = "0x60079A9")]
    [Address(RVA = "0x225C630", Offset = "0x225B030", VA = "0x18225C630")]
    private void MyPlayerEnvironmentChangedHandler(int playerRaidId, EnvironmentType environment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079A9 token=0x60079A9 RVA=0x225C630");
    }

    [Token(Token = "0x60079AA")]
    [Address(RVA = "0x225C690", Offset = "0x225B090", VA = "0x18225C690")]
    private void GeneratorStateEventHandler(EventObject.EState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079AA token=0x60079AA RVA=0x225C690");
    }

    [Token(Token = "0x60079AB")]
    [Address(RVA = "0x225C690", Offset = "0x225B090", VA = "0x18225C690")]
    private void OnStateChanged(EventObject.EState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079AB token=0x60079AB RVA=0x225C690");
    }

    [Token(Token = "0x60079AC")]
    [Address(RVA = "0x225C830", Offset = "0x225B230", VA = "0x18225C830")]
    private void ResetMixerParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079AC token=0x60079AC RVA=0x225C830");
    }
}
