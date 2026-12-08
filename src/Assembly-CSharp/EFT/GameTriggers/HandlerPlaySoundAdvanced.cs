// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace EFT.GameTriggers;

[Token(Token = "0x200334D")]
[Obfuscation(Exclude = true)]
public class HandlerPlaySoundAdvanced : MonoBehaviour, ITriggerEntity
{
    [Serializable]
    [Token(Token = "0x200334E")]
    internal struct PlaySoundConfig
    {
        [Token(Token = "0x40107A9")]
        [FieldOffset(Offset = "0x0")]
        public AudioClip AudioClip;

        [Token(Token = "0x40107AA")]
        [FieldOffset(Offset = "0x8")]
        [Range(0f, 1f)]
        public float Volume;

        [Token(Token = "0x40107AB")]
        [FieldOffset(Offset = "0xC")]
        public float StartFade;

        [Token(Token = "0x40107AC")]
        [FieldOffset(Offset = "0x10")]
        public float EndFade;

        [Token(Token = "0x40107AD")]
        [FieldOffset(Offset = "0x14")]
        public BetterAudio.AudioSourceGroupType GroupType;

        [Token(Token = "0x40107AE")]
        [FieldOffset(Offset = "0x18")]
        public int RollOff;

        [Token(Token = "0x40107AF")]
        [FieldOffset(Offset = "0x1C")]
        public float Pitch;

        [Token(Token = "0x40107B0")]
        [FieldOffset(Offset = "0x20")]
        public bool IsForceStereo;

        [Token(Token = "0x40107B1")]
        [FieldOffset(Offset = "0x21")]
        public bool Loop;

        [Token(Token = "0x40107B2")]
        [FieldOffset(Offset = "0x24")]
        public EOcclusionTest OcclusionTest;

        [Token(Token = "0x40107B3")]
        [FieldOffset(Offset = "0x28")]
        public AudioMixerGroup MixerGroup;

        [Token(Token = "0x40107B4")]
        [FieldOffset(Offset = "0x30")]
        public AnimationCurve SpreadCurve;

        [Token(Token = "0x40107B5")]
        [FieldOffset(Offset = "0x38")]
        public bool EnableHighPassFilter;

        [Token(Token = "0x40107B6")]
        [FieldOffset(Offset = "0x39")]
        public bool NeedSubtitles;

        [Token(Token = "0x40107B7")]
        [FieldOffset(Offset = "0x40")]
        public string SubtitlesId;
    }

    [Token(Token = "0x200334F")]
    [CompilerGenerated]
    private sealed class _003Cget_InputTriggerIds_003Ed__18
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x40107B8")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40107B9")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x40107BA")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x40107BB")]
        [FieldOffset(Offset = "0x28")]
        public HandlerPlaySoundAdvanced _003C_003E4__this;

        [Token(Token = "0x17003252")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x6013715")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013715 token=0x6013715 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003253")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6013717")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013717 token=0x6013717 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6013712")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_InputTriggerIds_003Ed__18(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013712 token=0x6013712 RVA=0x76B320");
        }

        [Token(Token = "0x6013713")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013713 token=0x6013713 RVA=0x6C2000");
        }

        [Token(Token = "0x6013714")]
        [Address(RVA = "0x1230C20", Offset = "0x122F620", VA = "0x181230C20", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013714 token=0x6013714 RVA=0x1230C20");
        }

        [Token(Token = "0x6013716")]
        [Address(RVA = "0x123A1B0", Offset = "0x1238BB0", VA = "0x18123A1B0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013716 token=0x6013716 RVA=0x123A1B0");
        }

        [Token(Token = "0x6013718")]
        [Address(RVA = "0x123A1F0", Offset = "0x1238BF0", VA = "0x18123A1F0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013718 token=0x6013718 RVA=0x123A1F0");
        }

        [Token(Token = "0x6013719")]
        [Address(RVA = "0x123A1F0", Offset = "0x1238BF0", VA = "0x18123A1F0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013719 token=0x6013719 RVA=0x123A1F0");
        }
    }

    [Token(Token = "0x2003350")]
    [CompilerGenerated]
    private sealed class _003Cget_OutputTriggerIds_003Ed__21
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x40107BC")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40107BD")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x40107BE")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x17003254")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x601371D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601371D token=0x601371D RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003255")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601371F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601371F token=0x601371F RVA=0x765DD0"); }
        }

        [Token(Token = "0x601371A")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_OutputTriggerIds_003Ed__21(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601371A token=0x601371A RVA=0x76B320");
        }

        [Token(Token = "0x601371B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601371B token=0x601371B RVA=0x6C2000");
        }

        [Token(Token = "0x601371C")]
        [Address(RVA = "0x117AC60", Offset = "0x1179660", VA = "0x18117AC60", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601371C token=0x601371C RVA=0x117AC60");
        }

        [Token(Token = "0x601371E")]
        [Address(RVA = "0x123A2C0", Offset = "0x1238CC0", VA = "0x18123A2C0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601371E token=0x601371E RVA=0x123A2C0");
        }

        [Token(Token = "0x6013720")]
        [Address(RVA = "0x123A300", Offset = "0x1238D00", VA = "0x18123A300", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013720 token=0x6013720 RVA=0x123A300");
        }

        [Token(Token = "0x6013721")]
        [Address(RVA = "0x123A300", Offset = "0x1238D00", VA = "0x18123A300", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013721 token=0x6013721 RVA=0x123A300");
        }
    }

    [Token(Token = "0x401079F")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private string _playTriggerId;

    [Token(Token = "0x40107A0")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private string _stopTriggerId;

    [Token(Token = "0x40107A1")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private PlaySoundConfig[] _soundsPool;

    [Token(Token = "0x40107A2")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private bool _playOnce;

    [Token(Token = "0x40107A3")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Transform _overrideSoundPosition;

    [Token(Token = "0x40107A4")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private bool _trackTransform;

    [Token(Token = "0x40107A5")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private AnimationCurve _rolloffCurve;

    [Token(Token = "0x40107A6")]
    [FieldOffset(Offset = "0x58")]
    private BetterSource _betterSource;

    [Token(Token = "0x40107A7")]
    [FieldOffset(Offset = "0x60")]
    private bool _isPlayed;

    [Token(Token = "0x40107A8")]
    [FieldOffset(Offset = "0x68")]
    private PlaySoundConfig _lastPlayedSoundConfig;

    [Token(Token = "0x1700324E")]
    public IEnumerable<string> InputTriggerIds
    {
        [Token(Token = "0x601370C")]
        [Address(RVA = "0x123A0B0", Offset = "0x1238AB0", VA = "0x18123A0B0", Slot = "4")]
        [IteratorStateMachine(typeof(_003Cget_InputTriggerIds_003Ed__18))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601370C token=0x601370C RVA=0x123A0B0"); }
    }

    [Token(Token = "0x1700324F")]
    public IEnumerable<string> OutputTriggerIds
    {
        [Token(Token = "0x601370E")]
        [Address(RVA = "0x123A160", Offset = "0x1238B60", VA = "0x18123A160", Slot = "5")]
        [IteratorStateMachine(typeof(_003Cget_OutputTriggerIds_003Ed__21))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601370E token=0x601370E RVA=0x123A160"); }
    }

    [Token(Token = "0x17003250")]
    public GameObject GameObject
    {
        [Token(Token = "0x601370F")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601370F token=0x601370F RVA=0x1229920"); }
    }

    [Token(Token = "0x17003251")]
    public bool IsClientAuthority
    {
        [Token(Token = "0x6013710")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get
        {
            // Reimplemented token=0x06013710 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6013706")]
    [Address(RVA = "0x1238F20", Offset = "0x1237920", VA = "0x181238F20")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013706 token=0x6013706 RVA=0x1238F20");
    }

    [Token(Token = "0x6013707")]
    [Address(RVA = "0x1239030", Offset = "0x1237A30", VA = "0x181239030")]
    private void PlaySound(TriggerEvent triggerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013707 token=0x6013707 RVA=0x1239030");
    }

    [Token(Token = "0x6013708")]
    [Address(RVA = "0x1239340", Offset = "0x1237D40", VA = "0x181239340")]
    private void PlaySubtitles(PlaySoundConfig soundConfig)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013708 token=0x6013708 RVA=0x1239340");
    }

    [Token(Token = "0x6013709")]
    [Address(RVA = "0x1239580", Offset = "0x1237F80", VA = "0x181239580")]
    private void PlaySound(PlaySoundConfig soundConfig)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013709 token=0x6013709 RVA=0x1239580");
    }

    [Token(Token = "0x601370A")]
    [Address(RVA = "0x1239D30", Offset = "0x1238730", VA = "0x181239D30")]
    private void StopSound(TriggerEvent triggerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601370A token=0x601370A RVA=0x1239D30");
    }

    [Token(Token = "0x601370B")]
    [Address(RVA = "0x1239F00", Offset = "0x1238900", VA = "0x181239F00")]
    private void ReleaseSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601370B token=0x601370B RVA=0x1239F00");
    }

    [Token(Token = "0x601370D")]
    [Address(RVA = "0x1230210", Offset = "0x122EC10", VA = "0x181230210", Slot = "6")]
    public bool TryRenameId(string oldId, string newId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601370D token=0x601370D RVA=0x1230210");
    }

    [Token(Token = "0x6013711")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public HandlerPlaySoundAdvanced()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013711 token=0x6013711 RVA=0x6C3700");
    }
}
