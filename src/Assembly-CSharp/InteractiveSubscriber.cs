// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000BA6")]
public class InteractiveSubscriber : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000BA7")]
    public class ViewPerState
    {
        [Token(Token = "0x40045C5")]
        [FieldOffset(Offset = "0x10")]
        [EnumBitMask(typeof(EDoorState))]
        public EDoorState State;

        [Token(Token = "0x40045C6")]
        [FieldOffset(Offset = "0x18")]
        public GameObject GameObject;

        [Token(Token = "0x40045C7")]
        [FieldOffset(Offset = "0x20")]
        public bool EnableDisable;

        [Token(Token = "0x40045C8")]
        [FieldOffset(Offset = "0x21")]
        public bool EnableContentInCoroutine;

        [Token(Token = "0x40045C9")]
        [FieldOffset(Offset = "0x24")]
        public Vector3 Spin;

        [Token(Token = "0x60052B4")]
        [Address(RVA = "0xA1EC80", Offset = "0xA1D680", VA = "0x180A1EC80")]
        public ViewPerState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052B4 token=0x60052B4 RVA=0xA1EC80");
        }
    }

    [Serializable]
    [Token(Token = "0x2000BA8")]
    public class PlaySettings
    {
        [Token(Token = "0x40045CA")]
        [FieldOffset(Offset = "0x10")]
        public AudioClip Clip;

        [Token(Token = "0x40045CB")]
        [FieldOffset(Offset = "0x18")]
        public bool Loop;

        [Token(Token = "0x40045CC")]
        [FieldOffset(Offset = "0x1C")]
        public float Volume;

        [Token(Token = "0x40045CD")]
        [FieldOffset(Offset = "0x20")]
        public int MaxDistance;

        [Token(Token = "0x40045CE")]
        [FieldOffset(Offset = "0x24")]
        public float SpatialBlend;

        [Token(Token = "0x40045CF")]
        [FieldOffset(Offset = "0x28")]
        public AnimationCurve CustomCurve;

        [Token(Token = "0x40045D0")]
        [FieldOffset(Offset = "0x30")]
        public AnimationCurve SpreadCurve;

        [Token(Token = "0x40045D1")]
        [FieldOffset(Offset = "0x38")]
        public float StartDelay;

        [Token(Token = "0x40045D2")]
        [FieldOffset(Offset = "0x3C")]
        public float EndDelay;

        [Token(Token = "0x40045D3")]
        [FieldOffset(Offset = "0x40")]
        public float FadeOut;

        [Token(Token = "0x40045D4")]
        [FieldOffset(Offset = "0x44")]
        public float FadeIn;

        [Token(Token = "0x40045D5")]
        [FieldOffset(Offset = "0x48")]
        [EnumBitMask(typeof(EDoorState))]
        public EDoorState State;

        [Token(Token = "0x40045D6")]
        [FieldOffset(Offset = "0x49")]
        [Header("vvv For one shot sounds only vvv")]
        [EnumBitMask(typeof(EDoorState))]
        public EDoorState FromState;

        [Token(Token = "0x40045D7")]
        [FieldOffset(Offset = "0x50")]
        public Transform[] AdditionalPositions;

        [Token(Token = "0x40045D8")]
        [FieldOffset(Offset = "0x58")]
        public bool EnableAudioCulling;

        [Token(Token = "0x40045D9")]
        [FieldOffset(Offset = "0x59")]
        public bool Spatialize;

        [Token(Token = "0x40045DA")]
        [FieldOffset(Offset = "0x5C")]
        public EOcclusionTest occlusionTest;

        [Token(Token = "0x40045DB")]
        [FieldOffset(Offset = "0x60")]
        public BetterAudio.AudioSourceGroupType groupType;

        [Token(Token = "0x40045DC")]
        [FieldOffset(Offset = "0x68")]
        [CompilerGenerated]
        private BetterSource Source__BackingField;

        [Token(Token = "0x17000CC2")]
        public BetterSource Source
        {
            [Token(Token = "0x60052B5")]
            [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060052B5 nativeRVA=0x722830.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Source__BackingField;
            }
            [Token(Token = "0x60052B6")]
            [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052B6 token=0x60052B6 RVA=0x722840"); }
        }

        [Token(Token = "0x60052B7")]
        [Address(RVA = "0x1EAD9F0", Offset = "0x1EAC3F0", VA = "0x181EAD9F0")]
        public PlaySettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052B7 token=0x60052B7 RVA=0x1EAD9F0");
        }
    }

    [Token(Token = "0x2000BA9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x40045DD")]
        [FieldOffset(Offset = "0x10")]
        public PlaySettings sound;

        [Token(Token = "0x40045DE")]
        [FieldOffset(Offset = "0x18")]
        public BetterSource newSource;

        [Token(Token = "0x40045DF")]
        [FieldOffset(Offset = "0x20")]
        public InteractiveSubscriber _003C_003E4__this;

        [Token(Token = "0x60052B8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052B8 token=0x60052B8 RVA=0x6C2000");
        }

        [Token(Token = "0x60052B9")]
        [Address(RVA = "0x1EADA20", Offset = "0x1EAC420", VA = "0x181EADA20")]
        internal void _003CPlayLoopingSound_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052B9 token=0x60052B9 RVA=0x1EADA20");
        }
    }

    [Token(Token = "0x2000BAA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x40045E0")]
        [FieldOffset(Offset = "0x10")]
        public PlaySettings sound;

        [Token(Token = "0x40045E1")]
        [FieldOffset(Offset = "0x18")]
        public InteractiveSubscriber _003C_003E4__this;

        [Token(Token = "0x60052BA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052BA token=0x60052BA RVA=0x6C2000");
        }

        [Token(Token = "0x60052BB")]
        [Address(RVA = "0x1EADD90", Offset = "0x1EAC790", VA = "0x181EADD90")]
        internal void _003CPlayOneShotSound_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052BB token=0x60052BB RVA=0x1EADD90");
        }
    }

    [Token(Token = "0x2000BAB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_0
    {
        [Token(Token = "0x40045E2")]
        [FieldOffset(Offset = "0x10")]
        public BetterSource sourceToStop;

        [Token(Token = "0x40045E3")]
        [FieldOffset(Offset = "0x18")]
        public PlaySettings sound;

        [Token(Token = "0x40045E4")]
        [FieldOffset(Offset = "0x20")]
        public Action _003C_003E9__1;

        [Token(Token = "0x60052BC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052BC token=0x60052BC RVA=0x6C2000");
        }

        [Token(Token = "0x60052BD")]
        [Address(RVA = "0x1EAE2F0", Offset = "0x1EACCF0", VA = "0x181EAE2F0")]
        internal void _003CStopSound_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052BD token=0x60052BD RVA=0x1EAE2F0");
        }

        [Token(Token = "0x60052BE")]
        [Address(RVA = "0x1EAE4C0", Offset = "0x1EACEC0", VA = "0x181EAE4C0")]
        internal void _003CStopSound_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052BE token=0x60052BE RVA=0x1EAE4C0");
        }
    }

    [Token(Token = "0x2000BAC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_0
    {
        [Token(Token = "0x40045E5")]
        [FieldOffset(Offset = "0x10")]
        public Coroutine c;

        [Token(Token = "0x40045E6")]
        [FieldOffset(Offset = "0x18")]
        public InteractiveSubscriber _003C_003E4__this;

        [Token(Token = "0x60052BF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052BF token=0x60052BF RVA=0x6C2000");
        }

        [Token(Token = "0x60052C0")]
        [Address(RVA = "0x1EAE610", Offset = "0x1EAD010", VA = "0x181EAE610")]
        internal void _003CViewsSetActive_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052C0 token=0x60052C0 RVA=0x1EAE610");
        }
    }

    [Token(Token = "0x2000BAD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_1
    {
        [Token(Token = "0x40045E7")]
        [FieldOffset(Offset = "0x10")]
        public Coroutine c;

        [Token(Token = "0x40045E8")]
        [FieldOffset(Offset = "0x18")]
        public InteractiveSubscriber _003C_003E4__this;

        [Token(Token = "0x60052C1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass13_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052C1 token=0x60052C1 RVA=0x6C2000");
        }

        [Token(Token = "0x60052C2")]
        [Address(RVA = "0x1EAE610", Offset = "0x1EAD010", VA = "0x181EAE610")]
        internal void _003CViewsSetActive_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052C2 token=0x60052C2 RVA=0x1EAE610");
        }
    }

    [Token(Token = "0x2000BAE")]
    [CompilerGenerated]
    private sealed class _003CSetActiveToContents_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40045E9")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40045EA")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40045EB")]
        [FieldOffset(Offset = "0x20")]
        public Transform parent;

        [Token(Token = "0x40045EC")]
        [FieldOffset(Offset = "0x28")]
        public bool isActive;

        [Token(Token = "0x40045ED")]
        [FieldOffset(Offset = "0x30")]
        private IEnumerator _003C_003E7__wrap1;

        [Token(Token = "0x17000CC3")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60052C7")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052C7 token=0x60052C7 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000CC4")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60052C9")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052C9 token=0x60052C9 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60052C3")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSetActiveToContents_003Ed__14(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052C3 token=0x60052C3 RVA=0x6C2010");
        }

        [Token(Token = "0x60052C4")]
        [Address(RVA = "0x1EAE640", Offset = "0x1EAD040", VA = "0x181EAE640", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052C4 token=0x60052C4 RVA=0x1EAE640");
        }

        [Token(Token = "0x60052C5")]
        [Address(RVA = "0x1EAE720", Offset = "0x1EAD120", VA = "0x181EAE720", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052C5 token=0x60052C5 RVA=0x1EAE720");
        }

        [Token(Token = "0x60052C6")]
        [Address(RVA = "0x1EAEA30", Offset = "0x1EAD430", VA = "0x181EAEA30")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052C6 token=0x60052C6 RVA=0x1EAEA30");
        }

        [Token(Token = "0x60052C8")]
        [Address(RVA = "0x1EAEAA0", Offset = "0x1EAD4A0", VA = "0x181EAEAA0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052C8 token=0x60052C8 RVA=0x1EAEAA0");
        }
    }

    [Token(Token = "0x2000BAF")]
    [CompilerGenerated]
    private sealed class _003CSpin_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40045EE")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40045EF")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40045F0")]
        [FieldOffset(Offset = "0x20")]
        public Transform t;

        [Token(Token = "0x40045F1")]
        [FieldOffset(Offset = "0x28")]
        public Vector3 spin;

        [Token(Token = "0x17000CC5")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60052CD")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052CD token=0x60052CD RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000CC6")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60052CF")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052CF token=0x60052CF RVA=0x765DD0"); }
        }

        [Token(Token = "0x60052CA")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSpin_003Ed__16(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052CA token=0x60052CA RVA=0x6C2010");
        }

        [Token(Token = "0x60052CB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052CB token=0x60052CB RVA=0x6C2000");
        }

        [Token(Token = "0x60052CC")]
        [Address(RVA = "0x1EAEAE0", Offset = "0x1EAD4E0", VA = "0x181EAEAE0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052CC token=0x60052CC RVA=0x1EAEAE0");
        }

        [Token(Token = "0x60052CE")]
        [Address(RVA = "0x1EAEBA0", Offset = "0x1EAD5A0", VA = "0x181EAEBA0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052CE token=0x60052CE RVA=0x1EAEBA0");
        }
    }

    [Token(Token = "0x40045C0")]
    [FieldOffset(Offset = "0x20")]
    public WorldInteractiveObject Subscribee;

    [Token(Token = "0x40045C1")]
    [FieldOffset(Offset = "0x28")]
    public QueuePlayer QueuePlayer;

    [Token(Token = "0x40045C2")]
    [FieldOffset(Offset = "0x30")]
    public ViewPerState[] Views;

    [Token(Token = "0x40045C3")]
    [FieldOffset(Offset = "0x38")]
    public PlaySettings[] Sounds;

    [Token(Token = "0x40045C4")]
    [FieldOffset(Offset = "0x40")]
    private Action _cancelWorkingCoroutines;

    [Token(Token = "0x60052A8")]
    [Address(RVA = "0x1EABFC0", Offset = "0x1EAA9C0", VA = "0x181EABFC0", Slot = "4")]
    public virtual void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052A8 token=0x60052A8 RVA=0x1EABFC0");
    }

    [Token(Token = "0x60052A9")]
    [Address(RVA = "0x1EAC160", Offset = "0x1EAAB60", VA = "0x181EAC160", Slot = "5")]
    protected virtual void OnStatusChangedHandler(WorldInteractiveObject subscribee, EDoorState previous, EDoorState next)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052A9 token=0x60052A9 RVA=0x1EAC160");
    }

    [Token(Token = "0x60052AA")]
    [Address(RVA = "0x1EAC2A0", Offset = "0x1EAACA0", VA = "0x181EAC2A0")]
    public void PlaySounds(EDoorState fromState, EDoorState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052AA token=0x60052AA RVA=0x1EAC2A0");
    }

    [Token(Token = "0x60052AB")]
    [Address(RVA = "0x1EAC360", Offset = "0x1EAAD60", VA = "0x181EAC360")]
    private void PlayLoopingSound(PlaySettings sound)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052AB token=0x60052AB RVA=0x1EAC360");
    }

    [Token(Token = "0x60052AC")]
    [Address(RVA = "0x1EACB10", Offset = "0x1EAB510", VA = "0x181EACB10")]
    private void PlayOneShotSound(EDoorState fromState, PlaySettings sound)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052AC token=0x60052AC RVA=0x1EACB10");
    }

    [Token(Token = "0x60052AD")]
    [Address(RVA = "0x1EACDC0", Offset = "0x1EAB7C0", VA = "0x181EACDC0")]
    private void StopSound(PlaySettings sound)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052AD token=0x60052AD RVA=0x1EACDC0");
    }

    [Token(Token = "0x60052AE")]
    [Address(RVA = "0x1EAD090", Offset = "0x1EABA90", VA = "0x181EAD090", Slot = "6")]
    public virtual void ViewsSetActive(EDoorState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052AE token=0x60052AE RVA=0x1EAD090");
    }

    [Token(Token = "0x60052AF")]
    [Address(RVA = "0x1EAD410", Offset = "0x1EABE10", VA = "0x181EAD410")]
    [IteratorStateMachine(typeof(_003CSetActiveToContents_003Ed__14))]
    private IEnumerator SetActiveToContents(Transform parent, bool isActive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052AF token=0x60052AF RVA=0x1EAD410");
    }

    [Token(Token = "0x60052B0")]
    [Address(RVA = "0x1EAD4C0", Offset = "0x1EABEC0", VA = "0x181EAD4C0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052B0 token=0x60052B0 RVA=0x1EAD4C0");
    }

    [Token(Token = "0x60052B1")]
    [Address(RVA = "0x1EAD600", Offset = "0x1EAC000", VA = "0x181EAD600")]
    [IteratorStateMachine(typeof(_003CSpin_003Ed__16))]
    private IEnumerator Spin(Transform t, Vector3 spin)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052B1 token=0x60052B1 RVA=0x1EAD600");
    }

    [Token(Token = "0x60052B2")]
    [Address(RVA = "0x1EAD6B0", Offset = "0x1EAC0B0", VA = "0x181EAD6B0")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052B2 token=0x60052B2 RVA=0x1EAD6B0");
    }

    [Token(Token = "0x60052B3")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public InteractiveSubscriber()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052B3 token=0x60052B3 RVA=0x6C3700");
    }
}
