// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT;
using EFT.GameTriggers;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace CommonAssets.Scripts.Game.GameTriggers.Handlers;

[Token(Token = "0x2001587")]
public class HandlerPlayContinousSound : MonoBehaviour, ITriggerEntity
{
    [Serializable]
    [Token(Token = "0x2001588")]
    private struct PlaySoundBankConfig
    {
        [Token(Token = "0x4008262")]
        [FieldOffset(Offset = "0x0")]
        public SoundBank SoundBank;

        [Token(Token = "0x4008263")]
        [FieldOffset(Offset = "0x8")]
        [Range(0f, 1f)]
        public float Volume;

        [Token(Token = "0x4008264")]
        [FieldOffset(Offset = "0xC")]
        public BetterAudio.AudioSourceGroupType GroupType;

        [Token(Token = "0x4008265")]
        [FieldOffset(Offset = "0x10")]
        public int RollOff;

        [Token(Token = "0x4008266")]
        [FieldOffset(Offset = "0x14")]
        public float Pitch;

        [Token(Token = "0x4008267")]
        [FieldOffset(Offset = "0x18")]
        public bool IsForceStereo;

        [Token(Token = "0x4008268")]
        [FieldOffset(Offset = "0x1C")]
        public EOcclusionTest OcclusionTest;

        [Token(Token = "0x4008269")]
        [FieldOffset(Offset = "0x20")]
        public AudioMixerGroup MixerGroup;
    }

    [Token(Token = "0x2001589")]
    [CompilerGenerated]
    private sealed class _003CPlaySoundCoroutine_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400826A")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400826B")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400826C")]
        [FieldOffset(Offset = "0x20")]
        public HandlerPlayContinousSound _003C_003E4__this;

        [Token(Token = "0x1700145A")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6008B62")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B62 token=0x6008B62 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700145B")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6008B64")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B64 token=0x6008B64 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6008B5F")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CPlaySoundCoroutine_003Ed__14(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B5F token=0x6008B5F RVA=0x6C2010");
        }

        [Token(Token = "0x6008B60")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B60 token=0x6008B60 RVA=0x6C2000");
        }

        [Token(Token = "0x6008B61")]
        [Address(RVA = "0x24268C0", Offset = "0x24252C0", VA = "0x1824268C0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B61 token=0x6008B61 RVA=0x24268C0");
        }

        [Token(Token = "0x6008B63")]
        [Address(RVA = "0x2426C00", Offset = "0x2425600", VA = "0x182426C00", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B63 token=0x6008B63 RVA=0x2426C00");
        }
    }

    [Token(Token = "0x200158A")]
    [CompilerGenerated]
    private sealed class _003Cget_InputTriggerIds_003Ed__21
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400826D")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400826E")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x400826F")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4008270")]
        [FieldOffset(Offset = "0x28")]
        public HandlerPlayContinousSound _003C_003E4__this;

        [Token(Token = "0x1700145C")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x6008B68")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B68 token=0x6008B68 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700145D")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6008B6A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B6A token=0x6008B6A RVA=0x765DD0"); }
        }

        [Token(Token = "0x6008B65")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_InputTriggerIds_003Ed__21(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B65 token=0x6008B65 RVA=0x76B320");
        }

        [Token(Token = "0x6008B66")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B66 token=0x6008B66 RVA=0x6C2000");
        }

        [Token(Token = "0x6008B67")]
        [Address(RVA = "0x1230C20", Offset = "0x122F620", VA = "0x181230C20", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B67 token=0x6008B67 RVA=0x1230C20");
        }

        [Token(Token = "0x6008B69")]
        [Address(RVA = "0x2426C40", Offset = "0x2425640", VA = "0x182426C40", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B69 token=0x6008B69 RVA=0x2426C40");
        }

        [Token(Token = "0x6008B6B")]
        [Address(RVA = "0x2426C80", Offset = "0x2425680", VA = "0x182426C80", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B6B token=0x6008B6B RVA=0x2426C80");
        }

        [Token(Token = "0x6008B6C")]
        [Address(RVA = "0x2426C80", Offset = "0x2425680", VA = "0x182426C80", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B6C token=0x6008B6C RVA=0x2426C80");
        }
    }

    [Token(Token = "0x200158B")]
    [CompilerGenerated]
    private sealed class _003Cget_OutputTriggerIds_003Ed__24
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4008271")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4008272")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x4008273")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x1700145E")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x6008B70")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B70 token=0x6008B70 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700145F")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6008B72")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B72 token=0x6008B72 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6008B6D")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_OutputTriggerIds_003Ed__24(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B6D token=0x6008B6D RVA=0x76B320");
        }

        [Token(Token = "0x6008B6E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B6E token=0x6008B6E RVA=0x6C2000");
        }

        [Token(Token = "0x6008B6F")]
        [Address(RVA = "0x117AC60", Offset = "0x1179660", VA = "0x18117AC60", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B6F token=0x6008B6F RVA=0x117AC60");
        }

        [Token(Token = "0x6008B71")]
        [Address(RVA = "0x2426D50", Offset = "0x2425750", VA = "0x182426D50", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B71 token=0x6008B71 RVA=0x2426D50");
        }

        [Token(Token = "0x6008B73")]
        [Address(RVA = "0x2426D90", Offset = "0x2425790", VA = "0x182426D90", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B73 token=0x6008B73 RVA=0x2426D90");
        }

        [Token(Token = "0x6008B74")]
        [Address(RVA = "0x2426D90", Offset = "0x2425790", VA = "0x182426D90", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B74 token=0x6008B74 RVA=0x2426D90");
        }
    }

    [Token(Token = "0x4008256")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private string _playTriggerId;

    [Token(Token = "0x4008257")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private string _stopTriggerId;

    [Token(Token = "0x4008258")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private PlaySoundBankConfig _soundsConfig;

    [Token(Token = "0x4008259")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private Transform _overrideSoundPosition;

    [Token(Token = "0x400825A")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private float _playingCooldown;

    [Token(Token = "0x400825B")]
    [FieldOffset(Offset = "0x64")]
    [SerializeField]
    private bool _trackListenerPosChange;

    [Token(Token = "0x400825C")]
    [FieldOffset(Offset = "0x68")]
    private AudioHandle _betterSourceHandle;

    [Token(Token = "0x400825D")]
    [FieldOffset(Offset = "0x78")]
    private float _nextPlayingTime;

    [Token(Token = "0x400825E")]
    [FieldOffset(Offset = "0x80")]
    private Coroutine _playingCoroutine;

    [Token(Token = "0x400825F")]
    [FieldOffset(Offset = "0x88")]
    private bool _isPlaying;

    [Token(Token = "0x4008260")]
    [FieldOffset(Offset = "0x90")]
    private Transform _listenerTransform;

    [Token(Token = "0x4008261")]
    [FieldOffset(Offset = "0x98")]
    private Vector3 _prevListenerPos;

    [Token(Token = "0x17001456")]
    public IEnumerable<string> InputTriggerIds
    {
        [Token(Token = "0x6008B57")]
        [Address(RVA = "0x2426760", Offset = "0x2425160", VA = "0x182426760", Slot = "4")]
        [IteratorStateMachine(typeof(_003Cget_InputTriggerIds_003Ed__21))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B57 token=0x6008B57 RVA=0x2426760"); }
    }

    [Token(Token = "0x17001457")]
    public IEnumerable<string> OutputTriggerIds
    {
        [Token(Token = "0x6008B59")]
        [Address(RVA = "0x2426810", Offset = "0x2425210", VA = "0x182426810", Slot = "5")]
        [IteratorStateMachine(typeof(_003Cget_OutputTriggerIds_003Ed__24))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B59 token=0x6008B59 RVA=0x2426810"); }
    }

    [Token(Token = "0x17001458")]
    public GameObject GameObject
    {
        [Token(Token = "0x6008B5A")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B5A token=0x6008B5A RVA=0x1229920"); }
    }

    [Token(Token = "0x17001459")]
    public bool IsClientAuthority
    {
        [Token(Token = "0x6008B5B")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get
        {
            // Reimplemented token=0x06008B5B nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6008B50")]
    [Address(RVA = "0x2425B60", Offset = "0x2424560", VA = "0x182425B60")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B50 token=0x6008B50 RVA=0x2425B60");
    }

    [Token(Token = "0x6008B51")]
    [Address(RVA = "0x2425DC0", Offset = "0x24247C0", VA = "0x182425DC0")]
    [IteratorStateMachine(typeof(_003CPlaySoundCoroutine_003Ed__14))]
    private IEnumerator PlaySoundCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B51 token=0x6008B51 RVA=0x2425DC0");
    }

    [Token(Token = "0x6008B52")]
    [Address(RVA = "0x2425E60", Offset = "0x2424860", VA = "0x182425E60")]
    private void PlaySound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B52 token=0x6008B52 RVA=0x2425E60");
    }

    [Token(Token = "0x6008B53")]
    [Address(RVA = "0x2426050", Offset = "0x2424A50", VA = "0x182426050")]
    private void PlaySound(PlaySoundBankConfig soundBankConfig)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B53 token=0x6008B53 RVA=0x2426050");
    }

    [Token(Token = "0x6008B54")]
    [Address(RVA = "0x24266B0", Offset = "0x24250B0", VA = "0x1824266B0")]
    private void StopSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B54 token=0x6008B54 RVA=0x24266B0");
    }

    [Token(Token = "0x6008B55")]
    [Address(RVA = "0x2426750", Offset = "0x2425150", VA = "0x182426750")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B55 token=0x6008B55 RVA=0x2426750");
    }

    [Token(Token = "0x6008B56")]
    [Address(RVA = "0x2426750", Offset = "0x2425150", VA = "0x182426750")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B56 token=0x6008B56 RVA=0x2426750");
    }

    [Token(Token = "0x6008B58")]
    [Address(RVA = "0x1230210", Offset = "0x122EC10", VA = "0x181230210", Slot = "6")]
    public bool TryRenameId(string oldId, string newId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B58 token=0x6008B58 RVA=0x1230210");
    }

    [Token(Token = "0x6008B5C")]
    [Address(RVA = "0x2426860", Offset = "0x2425260", VA = "0x182426860")]
    public HandlerPlayContinousSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B5C token=0x6008B5C RVA=0x2426860");
    }

    [Token(Token = "0x6008B5D")]
    [Address(RVA = "0x24268B0", Offset = "0x24252B0", VA = "0x1824268B0")]
    [CompilerGenerated]
    private void _003CStart_003Eb__13_0(TriggerEvent _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B5D token=0x6008B5D RVA=0x24268B0");
    }

    [Token(Token = "0x6008B5E")]
    [Address(RVA = "0x2426750", Offset = "0x2425150", VA = "0x182426750")]
    [CompilerGenerated]
    private void _003CStart_003Eb__13_1(TriggerEvent _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B5E token=0x6008B5E RVA=0x2426750");
    }
}
