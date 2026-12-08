// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Audio.AmbientSubsystem;
using Audio.AudioCulling;
using CommonAssets.Scripts.Audio.RadioSystem;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.RadioSystem;

[Token(Token = "0x2001109")]
public class ClientBroadcastPlayer : MonoBehaviour, IBroadcastPlayer, IAudioCullingObject
{
    [Token(Token = "0x400689E")]
    private const float SYNC_THRESHOLD = 0.05f;

    [Token(Token = "0x400689F")]
    [FieldOffset(Offset = "0x20")]
    [Space]
    [SerializeField]
    private ERadioStation _radioStation;

    [Token(Token = "0x40068A0")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    protected AudioSource _sourceA;

    [Token(Token = "0x40068A1")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    protected AudioSource _sourceB;

    [Token(Token = "0x40068A2")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AudioMixerGroup _mixerGroup;

    [Token(Token = "0x40068A3")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private AnimationCurve _spreadCurve;

    [Token(Token = "0x40068A4")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private AnimationCurve _rolloffCurve;

    [Token(Token = "0x40068A5")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private float _volume;

    [Token(Token = "0x40068A6")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    private float _minDistance;

    [Token(Token = "0x40068A7")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private float _maxDistance;

    [Token(Token = "0x40068A8")]
    [FieldOffset(Offset = "0x60")]
    private AudioSourceCrossfader _crossfader;

    [Token(Token = "0x40068A9")]
    [FieldOffset(Offset = "0x68")]
    private Transform _cachedTransform;

    [Token(Token = "0x40068AA")]
    [FieldOffset(Offset = "0x70")]
    private bool _initialized;

    [Token(Token = "0x40068AB")]
    [FieldOffset(Offset = "0x74")]
    [CompilerGenerated]
    private EAudibleState CurrentAudibleState__BackingField;

    [Token(Token = "0x40068AC")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private float SqrMaxDistance__BackingField;

    [Token(Token = "0x40068AD")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Action<EAudibleState> m_AudibleStateChanged;

    [Token(Token = "0x17001108")]
    public ERadioStation RadioStation
    {
        [Token(Token = "0x600704F")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600704F nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._radioStation;
        }
    }

    [Token(Token = "0x17001109")]
    public EAudibleState CurrentAudibleState
    {
        [Token(Token = "0x6007050")]
        [Address(RVA = "0x1A08D10", Offset = "0x1A07710", VA = "0x181A08D10", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007050 nativeRVA=0x1A08D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentAudibleState__BackingField;
        }
        [Token(Token = "0x6007051")]
        [Address(RVA = "0x1A08D20", Offset = "0x1A07720", VA = "0x181A08D20")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007051 nativeRVA=0x1A08D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentAudibleState__BackingField = value;
        }
    }

    [Token(Token = "0x1700110A")]
    public Vector3 CurrentPosition
    {
        [Token(Token = "0x6007052")]
        [Address(RVA = "0x21C2970", Offset = "0x21C1370", VA = "0x1821C2970", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007052 token=0x6007052 RVA=0x21C2970"); }
    }

    [Token(Token = "0x1700110B")]
    public float SqrMaxDistance
    {
        [Token(Token = "0x6007053")]
        [Address(RVA = "0xBE6AE0", Offset = "0xBE54E0", VA = "0x180BE6AE0", Slot = "12")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007053 nativeRVA=0xBE6AE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SqrMaxDistance__BackingField;
        }
        [Token(Token = "0x6007054")]
        [Address(RVA = "0x1271540", Offset = "0x126FF40", VA = "0x181271540")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007054 nativeRVA=0x1271540.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SqrMaxDistance__BackingField = value;
        }
    }

    [Token(Token = "0x14000131")]
    public event Action<EAudibleState> AudibleStateChanged
    {
        [Token(Token = "0x6007055")]
        [Address(RVA = "0x21C2A40", Offset = "0x21C1440", VA = "0x1821C2A40", Slot = "13")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007055 token=0x6007055 RVA=0x21C2A40"); }
        [Token(Token = "0x6007056")]
        [Address(RVA = "0x21C2B60", Offset = "0x21C1560", VA = "0x1821C2B60", Slot = "14")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007056 token=0x6007056 RVA=0x21C2B60"); }
    }

    [Token(Token = "0x6007057")]
    [Address(RVA = "0x21C2C80", Offset = "0x21C1680", VA = "0x1821C2C80", Slot = "16")]
    public virtual void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007057 token=0x6007057 RVA=0x21C2C80");
    }

    [Token(Token = "0x6007058")]
    [Address(RVA = "0x21C2E00", Offset = "0x21C1800", VA = "0x1821C2E00")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007058 token=0x6007058 RVA=0x21C2E00");
    }

    [Token(Token = "0x6007059")]
    [Address(RVA = "0x21C2E00", Offset = "0x21C1800", VA = "0x1821C2E00")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007059 token=0x6007059 RVA=0x21C2E00");
    }

    [Token(Token = "0x600705A")]
    [Address(RVA = "0x21C2E30", Offset = "0x21C1830", VA = "0x1821C2E30", Slot = "7")]
    public void SyncBroadcast(AudioClip clip, double time = 0.0, float crossfadeDuration = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600705A token=0x600705A RVA=0x21C2E30");
    }

    [Token(Token = "0x600705B")]
    [Address(RVA = "0x21C31E0", Offset = "0x21C1BE0", VA = "0x1821C31E0")]
    private bool NeedSync(int newClipHashcode, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600705B token=0x600705B RVA=0x21C31E0");
    }

    [Token(Token = "0x600705C")]
    [Address(RVA = "0x21C3350", Offset = "0x21C1D50", VA = "0x1821C3350", Slot = "8")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600705C token=0x600705C RVA=0x21C3350");
    }

    [Token(Token = "0x600705D")]
    [Address(RVA = "0x21C34A0", Offset = "0x21C1EA0", VA = "0x1821C34A0", Slot = "9")]
    public void Mute(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600705D token=0x600705D RVA=0x21C34A0");
    }

    [Token(Token = "0x600705E")]
    [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760", Slot = "6")]
    public void ChangeStation(ERadioStation station)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600705E token=0x600705E RVA=0x6C3760");
    }

    [Token(Token = "0x600705F")]
    [Address(RVA = "0x21C34F0", Offset = "0x21C1EF0", VA = "0x1821C34F0", Slot = "17")]
    public virtual void ChangeAudibleState(EAudibleState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600705F token=0x600705F RVA=0x21C34F0");
    }

    [Token(Token = "0x6007060")]
    [Address(RVA = "0x21C3590", Offset = "0x21C1F90", VA = "0x1821C3590", Slot = "18")]
    protected virtual void SetupSource(AudioSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007060 token=0x6007060 RVA=0x21C3590");
    }

    [Token(Token = "0x6007061")]
    [Address(RVA = "0x21C3800", Offset = "0x21C2200", VA = "0x1821C3800")]
    private float ClampCrossfadeDuration(AudioClip clip, float targetCrossfadeDuration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007061 token=0x6007061 RVA=0x21C3800");
    }

    [Token(Token = "0x6007062")]
    [Address(RVA = "0x21C38E0", Offset = "0x21C22E0", VA = "0x1821C38E0")]
    public ClientBroadcastPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007062 token=0x6007062 RVA=0x21C38E0");
    }
}
