// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Audio;
using Audio.BackendSettings;
using Audio.Data;
using Audio.Weapons;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

[Token(Token = "0x2000B8A")]
[Obfuscation(Exclude = true)]
public class WeaponSoundPlayer : BaseSoundPlayer
{
    [Token(Token = "0x2000B8B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass50_0
    {
        [Token(Token = "0x400456A")]
        [FieldOffset(Offset = "0x10")]
        public WeaponSoundPlayer _003C_003E4__this;

        [Token(Token = "0x400456B")]
        [FieldOffset(Offset = "0x18")]
        public IObserverToPlayerBridge bridge;

        [Token(Token = "0x6005201")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass50_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005201 token=0x6005201 RVA=0x6C2000");
        }

        [Token(Token = "0x6005202")]
        [Address(RVA = "0x1EA0A50", Offset = "0x1E9F450", VA = "0x181EA0A50")]
        internal void _003CInitInternal_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005202 token=0x6005202 RVA=0x1EA0A50");
        }
    }

    [Token(Token = "0x2000B8C")]
    [CompilerGenerated]
    private sealed class _003CCO_AutoFireCheckLoop_003Ed__64 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400456C")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400456D")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400456E")]
        [FieldOffset(Offset = "0x20")]
        public WeaponSoundPlayer _003C_003E4__this;

        [Token(Token = "0x17000CB4")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6005206")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005206 token=0x6005206 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000CB5")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6005208")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005208 token=0x6005208 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6005203")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCO_AutoFireCheckLoop_003Ed__64(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005203 token=0x6005203 RVA=0x6C2010");
        }

        [Token(Token = "0x6005204")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005204 token=0x6005204 RVA=0x6C2000");
        }

        [Token(Token = "0x6005205")]
        [Address(RVA = "0x1EA0B10", Offset = "0x1E9F510", VA = "0x181EA0B10", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005205 token=0x6005205 RVA=0x1EA0B10");
        }

        [Token(Token = "0x6005207")]
        [Address(RVA = "0x1EA0CD0", Offset = "0x1E9F6D0", VA = "0x181EA0CD0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005207 token=0x6005207 RVA=0x1EA0CD0");
        }
    }

    [Token(Token = "0x400454A")]
    [FieldOffset(Offset = "0x80")]
    public SoundBank Body;

    [Token(Token = "0x400454B")]
    [FieldOffset(Offset = "0x88")]
    public SoundBank Doublet;

    [Token(Token = "0x400454C")]
    [FieldOffset(Offset = "0x90")]
    public SoundBank BodySilenced;

    [Token(Token = "0x400454D")]
    [FieldOffset(Offset = "0x98")]
    public SoundBank DoubletSilenced;

    [Token(Token = "0x400454E")]
    [FieldOffset(Offset = "0xA0")]
    public bool Non_auto;

    [Token(Token = "0x400454F")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private AnimationCurve _pitchByAmmoCurve;

    [Token(Token = "0x4004550")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private ClientAudioWeaponSettings.WeaponPlaybackSettings _playbackSettings;

    [Token(Token = "0x4004551")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private ClientAudioWeaponSettings.WeaponPoolSettings _poolSettings;

    [Token(Token = "0x4004552")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private WeaponTemplateAudioSettings _templateSettings;

    [Token(Token = "0x4004553")]
    [FieldOffset(Offset = "0xC8")]
    private bool _isSilenced;

    [Token(Token = "0x4004554")]
    [FieldOffset(Offset = "0xD0")]
    private AudioMixerGroup _gunshotAudioMixerGroup;

    [Token(Token = "0x4004555")]
    [FieldOffset(Offset = "0xD8")]
    private AudioMixerGroup _currentMixerGroup;

    [Token(Token = "0x4004556")]
    [FieldOffset(Offset = "0xE0")]
    private SoundBankWithSettings _aimingSoundsBank;

    [Token(Token = "0x4004557")]
    [FieldOffset(Offset = "0xE8")]
    private SoundBank _verticalMountSounds;

    [Token(Token = "0x4004558")]
    [FieldOffset(Offset = "0xF0")]
    private IEnumerator _mountCoroutine;

    [Token(Token = "0x4004559")]
    [FieldOffset(Offset = "0xF8")]
    private Coroutine _autoFireCheckCoroutine;

    [Token(Token = "0x400455A")]
    [FieldOffset(Offset = "0x100")]
    private IAudioGunshotEmitter _soundEmitter;

    [Token(Token = "0x400455B")]
    [FieldOffset(Offset = "0x108")]
    private IAudioGunshotEmitterFactory _emitterFactory;

    [Token(Token = "0x400455C")]
    [FieldOffset(Offset = "0x110")]
    private Ammo _lastShotAmmo;

    [Token(Token = "0x400455D")]
    [FieldOffset(Offset = "0x118")]
    private Vector3 _lastShotPosition;

    [Token(Token = "0x400455E")]
    [FieldOffset(Offset = "0x124")]
    private Vector3 _lastShotDirection;

    [Token(Token = "0x400455F")]
    [FieldOffset(Offset = "0x130")]
    private float _lastShotRolloff;

    [Token(Token = "0x4004560")]
    [FieldOffset(Offset = "0x134")]
    private float _lastDistanceToListener;

    [Token(Token = "0x4004561")]
    [FieldOffset(Offset = "0x138")]
    private float _lastShotRealTime;

    [Token(Token = "0x4004562")]
    [FieldOffset(Offset = "0x13C")]
    private float _lastShotDuration;

    [Token(Token = "0x4004563")]
    [FieldOffset(Offset = "0x140")]
    private SoundBank _currentActiveBank;

    [Token(Token = "0x4004564")]
    [FieldOffset(Offset = "0x148")]
    private bool _currentIsMultiShot;

    [Token(Token = "0x4004565")]
    [FieldOffset(Offset = "0x149")]
    private bool _currentIsSilenced;

    [Token(Token = "0x4004566")]
    [FieldOffset(Offset = "0x150")]
    private IAudioFireModeSelector _emitterFireModeSelector;

    [Token(Token = "0x4004567")]
    [FieldOffset(Offset = "0x158")]
    private bool _initialized;

    [Token(Token = "0x4004568")]
    [FieldOffset(Offset = "0x159")]
    [CompilerGenerated]
    private bool IsFiring__BackingField;

    [Token(Token = "0x4004569")]
    [FieldOffset(Offset = "0x15A")]
    [CompilerGenerated]
    private bool IsOccludedToListener__BackingField;

    [Token(Token = "0x17000CAE")]
    private bool IsFirstPersonView
    {
        [Token(Token = "0x60051DE")]
        [Address(RVA = "0x1E9CBD0", Offset = "0x1E9B5D0", VA = "0x181E9CBD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051DE token=0x60051DE RVA=0x1E9CBD0"); }
    }

    [Token(Token = "0x17000CAF")]
    public bool IsFiring
    {
        [Token(Token = "0x60051DF")]
        [Address(RVA = "0x1E9CC30", Offset = "0x1E9B630", VA = "0x181E9CC30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060051DF nativeRVA=0x1E9CC30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsFiring__BackingField;
        }
        [Token(Token = "0x60051E0")]
        [Address(RVA = "0x1E9CC40", Offset = "0x1E9B640", VA = "0x181E9CC40")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060051E0 nativeRVA=0x1E9CC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsFiring__BackingField = value;
        }
    }

    [Token(Token = "0x17000CB0")]
    public override bool IsSilenced
    {
        [Token(Token = "0x60051E1")]
        [Address(RVA = "0x171B860", Offset = "0x171A260", VA = "0x18171B860", Slot = "54")]
        get
        {
            // Reimplemented token=0x060051E1 nativeRVA=0x171B860.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isSilenced;
        }
        [Token(Token = "0x60051E2")]
        [Address(RVA = "0x1E9CC50", Offset = "0x1E9B650", VA = "0x181E9CC50", Slot = "55")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051E2 token=0x60051E2 RVA=0x1E9CC50"); }
    }

    [Token(Token = "0x17000CB1")]
    private bool IsAutoWeapon
    {
        [Token(Token = "0x60051E3")]
        [Address(RVA = "0x1E9CF50", Offset = "0x1E9B950", VA = "0x181E9CF50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051E3 token=0x60051E3 RVA=0x1E9CF50"); }
    }

    [Token(Token = "0x17000CB2")]
    public bool IsOccludedToListener
    {
        [Token(Token = "0x60051E4")]
        [Address(RVA = "0x1E9CF60", Offset = "0x1E9B960", VA = "0x181E9CF60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060051E4 nativeRVA=0x1E9CF60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsOccludedToListener__BackingField;
        }
        [Token(Token = "0x60051E5")]
        [Address(RVA = "0x1E9CF70", Offset = "0x1E9B970", VA = "0x181E9CF70")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060051E5 nativeRVA=0x1E9CF70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsOccludedToListener__BackingField = value;
        }
    }

    [Token(Token = "0x17000CB3")]
    private float DistanceToListener
    {
        [Token(Token = "0x60051E6")]
        [Address(RVA = "0x1E9CF80", Offset = "0x1E9B980", VA = "0x181E9CF80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051E6 token=0x60051E6 RVA=0x1E9CF80"); }
    }

    [Token(Token = "0x60051E7")]
    [Address(RVA = "0x1E9D060", Offset = "0x1E9BA60", VA = "0x181E9D060")]
    private void InitializeActiveBank()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051E7 token=0x60051E7 RVA=0x1E9D060");
    }

    [Token(Token = "0x60051E8")]
    [Address(RVA = "0x1E9D0B0", Offset = "0x1E9BAB0", VA = "0x181E9D0B0")]
    private SoundBank GetTargetBank(bool multiShot, bool isSilenced)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051E8 token=0x60051E8 RVA=0x1E9D0B0");
    }

    [Token(Token = "0x60051E9")]
    [Address(RVA = "0x1E9D0E0", Offset = "0x1E9BAE0", VA = "0x181E9D0E0")]
    private void UpdateActiveBank(bool multiShot, bool isSilenced)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051E9 token=0x60051E9 RVA=0x1E9D0E0");
    }

    [Token(Token = "0x60051EA")]
    [Address(RVA = "0x1E9D290", Offset = "0x1E9BC90", VA = "0x181E9D290", Slot = "56")]
    protected override void InitInternal(BifacialTransform weaponHierarchy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051EA token=0x60051EA RVA=0x1E9D290");
    }

    [Token(Token = "0x60051EB")]
    [Address(RVA = "0x1E9DC20", Offset = "0x1E9C620", VA = "0x181E9DC20")]
    private bool TryReinit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051EB token=0x60051EB RVA=0x1E9DC20");
    }

    [Token(Token = "0x60051EC")]
    [Address(RVA = "0x1E9DCB0", Offset = "0x1E9C6B0", VA = "0x181E9DCB0", Slot = "57")]
    protected override void OnApplySettings(ClientAudioSettings audioSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051EC token=0x60051EC RVA=0x1E9DCB0");
    }

    [Token(Token = "0x60051ED")]
    [Address(RVA = "0x1E9DF00", Offset = "0x1E9C900", VA = "0x181E9DF00", Slot = "58")]
    protected override void SetParametersFromBackend(ClientAudioSettings.ItemInHandsSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051ED token=0x60051ED RVA=0x1E9DF00");
    }

    [Token(Token = "0x60051EE")]
    [Address(RVA = "0x1E9DFE0", Offset = "0x1E9C9E0", VA = "0x181E9DFE0")]
    private void InitializeEmitter(BifacialTransform weaponTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051EE token=0x60051EE RVA=0x1E9DFE0");
    }

    [Token(Token = "0x60051EF")]
    [Address(RVA = "0x1E9E510", Offset = "0x1E9CF10", VA = "0x181E9E510", Slot = "61")]
    protected override void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051EF token=0x60051EF RVA=0x1E9E510");
    }

    [Token(Token = "0x60051F0")]
    [Address(RVA = "0x1E9E650", Offset = "0x1E9D050", VA = "0x181E9E650", Slot = "60")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051F0 token=0x60051F0 RVA=0x1E9E650");
    }

    [Token(Token = "0x60051F1")]
    [Address(RVA = "0x1E9E7A0", Offset = "0x1E9D1A0", VA = "0x181E9E7A0")]
    private void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051F1 token=0x60051F1 RVA=0x1E9E7A0");
    }

    [Token(Token = "0x60051F2")]
    [Address(RVA = "0x1E9EA70", Offset = "0x1E9D470", VA = "0x181E9EA70")]
    private void UnsubscribeMountStateEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051F2 token=0x60051F2 RVA=0x1E9EA70");
    }

    [Token(Token = "0x60051F3")]
    [Address(RVA = "0x1E9EBA0", Offset = "0x1E9D5A0", VA = "0x181E9EBA0")]
    private void EnterMountedStateHandler(float timeToMount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051F3 token=0x60051F3 RVA=0x1E9EBA0");
    }

    [Token(Token = "0x60051F4")]
    [Address(RVA = "0x1E9ECA0", Offset = "0x1E9D6A0", VA = "0x181E9ECA0")]
    private void ExitMountedStateHandler(float timeToUnmount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051F4 token=0x60051F4 RVA=0x1E9ECA0");
    }

    [Token(Token = "0x60051F5")]
    [Address(RVA = "0x1E9ECB0", Offset = "0x1E9D6B0", VA = "0x181E9ECB0")]
    private void PlayMountSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051F5 token=0x60051F5 RVA=0x1E9ECB0");
    }

    [Token(Token = "0x60051F6")]
    [Address(RVA = "0x1E9F030", Offset = "0x1E9DA30", VA = "0x181E9F030")]
    private void UpdateMixerGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051F6 token=0x60051F6 RVA=0x1E9F030");
    }

    [Token(Token = "0x60051F7")]
    [Address(RVA = "0x1E9F250", Offset = "0x1E9DC50", VA = "0x181E9F250")]
    public void FireBullet(Ammo ammo, Vector3 shotPosition, Vector3 shotDirection, bool multiShot = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051F7 token=0x60051F7 RVA=0x1E9F250");
    }

    [Token(Token = "0x60051F8")]
    [Address(RVA = "0x1E9FCC0", Offset = "0x1E9E6C0", VA = "0x181E9FCC0")]
    [IteratorStateMachine(typeof(_003CCO_AutoFireCheckLoop_003Ed__64))]
    private IEnumerator CO_AutoFireCheckLoop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051F8 token=0x60051F8 RVA=0x1E9FCC0");
    }

    [Token(Token = "0x60051F9")]
    [Address(RVA = "0x1E9FD60", Offset = "0x1E9E760", VA = "0x181E9FD60")]
    private void StopFiringLoop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051F9 token=0x60051F9 RVA=0x1E9FD60");
    }

    [Token(Token = "0x60051FA")]
    [Address(RVA = "0x1E9FDE0", Offset = "0x1E9E7E0", VA = "0x181E9FDE0")]
    private bool TryGetBank(bool multiShot, out SoundBank bank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051FA token=0x60051FA RVA=0x1E9FDE0");
    }

    [Token(Token = "0x60051FB")]
    [Address(RVA = "0x1E9FF70", Offset = "0x1E9E970", VA = "0x181E9FF70")]
    private void OnBreakLoop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051FB token=0x60051FB RVA=0x1E9FF70");
    }

    [Token(Token = "0x60051FC")]
    [Address(RVA = "0x1EA0030", Offset = "0x1E9EA30", VA = "0x181EA0030")]
    private void TryPlayFireSonicSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051FC token=0x60051FC RVA=0x1EA0030");
    }

    [Token(Token = "0x60051FD")]
    [Address(RVA = "0x1EA00F0", Offset = "0x1E9EAF0", VA = "0x181EA00F0")]
    private void FireSonicSound(float rolloff, Ammo ammo, Vector3 shotPosition, Vector3 shotDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051FD token=0x60051FD RVA=0x1EA00F0");
    }

    [Token(Token = "0x60051FE")]
    [Address(RVA = "0x1EA0360", Offset = "0x1E9ED60", VA = "0x181EA0360")]
    public void PlayAimingSound(float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051FE token=0x60051FE RVA=0x1EA0360");
    }

    [Token(Token = "0x60051FF")]
    [Address(RVA = "0x1EA06E0", Offset = "0x1E9F0E0", VA = "0x181EA06E0")]
    public WeaponSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051FF token=0x60051FF RVA=0x1EA06E0");
    }

    [Token(Token = "0x6005200")]
    [Address(RVA = "0x1EA09F0", Offset = "0x1E9F3F0", VA = "0x181EA09F0")]
    [CompilerGenerated]
    private double _003CInitializeEmitter_003Eb__54_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005200 token=0x6005200 RVA=0x1EA09F0");
    }
}
