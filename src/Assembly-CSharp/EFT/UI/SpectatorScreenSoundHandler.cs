// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Audio.ConfiguredAudioPlayer;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003AAA")]
public sealed class SpectatorScreenSoundHandler : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2003AAB")]
    private struct GlitchPlaybackSettings
    {
        [Token(Token = "0x4012EFF")]
        [FieldOffset(Offset = "0x0")]
        public float volume;

        [Token(Token = "0x4012F00")]
        [FieldOffset(Offset = "0x4")]
        public Vector2 offsetRange;
    }

    [Token(Token = "0x2003AAC")]
    [CompilerGenerated]
    private sealed class _003CCO_GlitchLoop_003Ed__33 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4012F01")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4012F02")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4012F03")]
        [FieldOffset(Offset = "0x20")]
        public SpectatorScreenSoundHandler _003C_003E4__this;

        [Token(Token = "0x170039A1")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6016649")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016649 token=0x6016649 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170039A2")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601664B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601664B token=0x601664B RVA=0x765DD0"); }
        }

        [Token(Token = "0x6016646")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCO_GlitchLoop_003Ed__33(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016646 token=0x6016646 RVA=0x6C2010");
        }

        [Token(Token = "0x6016647")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016647 token=0x6016647 RVA=0x6C2000");
        }

        [Token(Token = "0x6016648")]
        [Address(RVA = "0x164D840", Offset = "0x164C240", VA = "0x18164D840", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016648 token=0x6016648 RVA=0x164D840");
        }

        [Token(Token = "0x601664A")]
        [Address(RVA = "0x164E140", Offset = "0x164CB40", VA = "0x18164E140", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601664A token=0x601664A RVA=0x164E140");
        }
    }

    [Token(Token = "0x4012EF1")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AudioSingleClipContainer _enterSound;

    [Token(Token = "0x4012EF2")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AudioSingleClipContainer _exitSound;

    [Token(Token = "0x4012EF3")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private AudioClipConfig _cameraNoiseLoopConfig;

    [Token(Token = "0x4012EF4")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AudioMultipleClipContainer _swapSounds;

    [Token(Token = "0x4012EF5")]
    [FieldOffset(Offset = "0x40")]
    [Space]
    [SerializeField]
    private AudioMultipleClipContainer _glitchSounds;

    [Token(Token = "0x4012EF6")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private GlitchPlaybackSettings _glitchSettings;

    [Token(Token = "0x4012EF7")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    private GlitchPlaybackSettings _infiniteGlitchSettings;

    [Token(Token = "0x4012EF8")]
    [FieldOffset(Offset = "0x60")]
    private ISpectatorAudio _audio;

    [Token(Token = "0x4012EF9")]
    [FieldOffset(Offset = "0x68")]
    private Coroutine _glitchLoopCoroutine;

    [Token(Token = "0x4012EFA")]
    [FieldOffset(Offset = "0x70")]
    private bool _noSignalGlitchesActive;

    [Token(Token = "0x4012EFB")]
    [FieldOffset(Offset = "0x71")]
    private bool _noSignalEnabled;

    [Token(Token = "0x4012EFC")]
    [FieldOffset(Offset = "0x72")]
    private bool _noSignalInfinite;

    [Token(Token = "0x4012EFD")]
    [FieldOffset(Offset = "0x78")]
    private ISpectatorController _spectatorController;

    [Token(Token = "0x4012EFE")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private bool IsActive__BackingField;

    [Token(Token = "0x170039A0")]
    public bool IsActive
    {
        [Token(Token = "0x6016633")]
        [Address(RVA = "0xA53B50", Offset = "0xA52550", VA = "0x180A53B50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016633 nativeRVA=0xA53B50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsActive__BackingField;
        }
        [Token(Token = "0x6016634")]
        [Address(RVA = "0xA53B60", Offset = "0xA52560", VA = "0x180A53B60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06016634 nativeRVA=0xA53B60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsActive__BackingField = value;
        }
    }

    [Token(Token = "0x6016635")]
    [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
    public void Bind(ISpectatorAudio audio)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016635 token=0x6016635 RVA=0x7227D0");
    }

    [Token(Token = "0x6016636")]
    [Address(RVA = "0x164BA80", Offset = "0x164A480", VA = "0x18164BA80")]
    public void OnEnter(ISpectatorController spectatorController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016636 token=0x6016636 RVA=0x164BA80");
    }

    [Token(Token = "0x6016637")]
    [Address(RVA = "0x164C270", Offset = "0x164AC70", VA = "0x18164C270")]
    public void OnExit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016637 token=0x6016637 RVA=0x164C270");
    }

    [Token(Token = "0x6016638")]
    [Address(RVA = "0x164C9D0", Offset = "0x164B3D0", VA = "0x18164C9D0")]
    public void PlaySwap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016638 token=0x6016638 RVA=0x164C9D0");
    }

    [Token(Token = "0x6016639")]
    [Address(RVA = "0x164D050", Offset = "0x164BA50", VA = "0x18164D050")]
    public void SyncNoSignalState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016639 token=0x6016639 RVA=0x164D050");
    }

    [Token(Token = "0x601663A")]
    [Address(RVA = "0x164D080", Offset = "0x164BA80", VA = "0x18164D080")]
    public void SetNoSignal(bool active, bool infinite = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601663A token=0x601663A RVA=0x164D080");
    }

    [Token(Token = "0x601663B")]
    [Address(RVA = "0x164D140", Offset = "0x164BB40", VA = "0x18164D140")]
    private void SubscribeWhiteNoise(ISpectatorController spectatorController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601663B token=0x601663B RVA=0x164D140");
    }

    [Token(Token = "0x601663C")]
    [Address(RVA = "0x164D250", Offset = "0x164BC50", VA = "0x18164D250")]
    private void UnsubscribeWhiteNoise()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601663C token=0x601663C RVA=0x164D250");
    }

    [Token(Token = "0x601663D")]
    [Address(RVA = "0x164D350", Offset = "0x164BD50", VA = "0x18164D350")]
    private void WhiteNoiseEffectStatusChangedHandler(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601663D token=0x601663D RVA=0x164D350");
    }

    [Token(Token = "0x601663E")]
    [Address(RVA = "0x164D410", Offset = "0x164BE10", VA = "0x18164D410")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601663E token=0x601663E RVA=0x164D410");
    }

    [Token(Token = "0x601663F")]
    [Address(RVA = "0x164D430", Offset = "0x164BE30", VA = "0x18164D430")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601663F token=0x601663F RVA=0x164D430");
    }

    [Token(Token = "0x6016640")]
    [Address(RVA = "0x164D460", Offset = "0x164BE60", VA = "0x18164D460")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016640 token=0x6016640 RVA=0x164D460");
    }

    [Token(Token = "0x6016641")]
    [Address(RVA = "0x164D470", Offset = "0x164BE70", VA = "0x18164D470")]
    private void ApplyNoSignalAudio()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016641 token=0x6016641 RVA=0x164D470");
    }

    [Token(Token = "0x6016642")]
    [Address(RVA = "0x164D5C0", Offset = "0x164BFC0", VA = "0x18164D5C0")]
    private void StartGlitchLoop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016642 token=0x6016642 RVA=0x164D5C0");
    }

    [Token(Token = "0x6016643")]
    [Address(RVA = "0x164D6F0", Offset = "0x164C0F0", VA = "0x18164D6F0")]
    private void StopGlitchLoop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016643 token=0x6016643 RVA=0x164D6F0");
    }

    [Token(Token = "0x6016644")]
    [Address(RVA = "0x164D710", Offset = "0x164C110", VA = "0x18164D710")]
    [IteratorStateMachine(typeof(_003CCO_GlitchLoop_003Ed__33))]
    private IEnumerator CO_GlitchLoop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016644 token=0x6016644 RVA=0x164D710");
    }

    [Token(Token = "0x6016645")]
    [Address(RVA = "0x164D7B0", Offset = "0x164C1B0", VA = "0x18164D7B0")]
    public SpectatorScreenSoundHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016645 token=0x6016645 RVA=0x164D7B0");
    }
}
