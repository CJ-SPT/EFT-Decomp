// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Dissonance;
using EFT.Settings.Sound;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002B14")]
public class ObservedPlayerVoIP : MonoBehaviour, IDissonancePlayer
{
    [Serializable]
    [Token(Token = "0x2002B15")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400EF01")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400EF02")]
        [FieldOffset(Offset = "0x8")]
        public static Action<AudioSource> _003C_003E9__56_0;

        [Token(Token = "0x6010E65")]
        [Address(RVA = "0xFDE9A0", Offset = "0xFDD3A0", VA = "0x180FDE9A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E65 token=0x6010E65 RVA=0xFDE9A0");
        }

        [Token(Token = "0x6010E66")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E66 token=0x6010E66 RVA=0x6C2000");
        }

        [Token(Token = "0x6010E67")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003C_002Ector_003Eb__56_0(AudioSource source)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E67 token=0x6010E67 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400EEF2")]
    private const float VOIP_FADE_IN_TIME_MS = 50f;

    [Token(Token = "0x400EEF3")]
    private const float VOIP_FADE_OUT_TIME_MS = 150f;

    [Token(Token = "0x400EEF4")]
    [FieldOffset(Offset = "0x20")]
    private AudioSource _voipAudioSource;

    [Token(Token = "0x400EEF5")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private BetterSource VoipEftSource__BackingField;

    [Token(Token = "0x400EEF6")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private IPlayerVoipController VoipController__BackingField;

    [Token(Token = "0x400EEF7")]
    [FieldOffset(Offset = "0x38")]
    private ObservedPlayerView _observedPlayer;

    [Token(Token = "0x400EEF8")]
    [FieldOffset(Offset = "0x40")]
    private VoiceBroadcastTrigger _broadcastTrigger;

    [Token(Token = "0x400EEF9")]
    [FieldOffset(Offset = "0x48")]
    private SoundSettingsGroup _soundSettings;

    [Token(Token = "0x400EEFA")]
    [FieldOffset(Offset = "0x50")]
    private readonly CompositeDisposable CompositeDisposable;

    [Token(Token = "0x400EEFB")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private DissonanceComms DissonanceComms__BackingField;

    [Token(Token = "0x400EEFC")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Player.EVoipState VoipState__BackingField;

    [Token(Token = "0x400EEFD")]
    [FieldOffset(Offset = "0x61")]
    private bool _disposed;

    [Token(Token = "0x400EEFE")]
    [FieldOffset(Offset = "0x62")]
    private bool _sourceInitialized;

    [Token(Token = "0x400EEFF")]
    [FieldOffset(Offset = "0x64")]
    private float _rolloff;

    [Token(Token = "0x400EF00")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Action<AudioSource> m_OnVoipSourceCreated;

    [Token(Token = "0x17002920")]
    public AudioSource VoipAudioSource
    {
        [Token(Token = "0x6010E44")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x06010E44 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._voipAudioSource;
        }
        [Token(Token = "0x6010E45")]
        [Address(RVA = "0xFDCAB0", Offset = "0xFDB4B0", VA = "0x180FDCAB0", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E45 token=0x6010E45 RVA=0xFDCAB0"); }
    }

    [Token(Token = "0x17002921")]
    public string PlayerId
    {
        [Token(Token = "0x6010E46")]
        [Address(RVA = "0xFDCBF0", Offset = "0xFDB5F0", VA = "0x180FDCBF0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E46 token=0x6010E46 RVA=0xFDCBF0"); }
    }

    [Token(Token = "0x17002922")]
    public Vector3 Position
    {
        [Token(Token = "0x6010E47")]
        [Address(RVA = "0xFDCC10", Offset = "0xFDB610", VA = "0x180FDCC10", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E47 token=0x6010E47 RVA=0xFDCC10"); }
    }

    [Token(Token = "0x17002923")]
    public Quaternion Rotation
    {
        [Token(Token = "0x6010E48")]
        [Address(RVA = "0xFDCE00", Offset = "0xFDB800", VA = "0x180FDCE00", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E48 token=0x6010E48 RVA=0xFDCE00"); }
    }

    [Token(Token = "0x17002924")]
    public NetworkPlayerType Type
    {
        [Token(Token = "0x6010E49")]
        [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E49 token=0x6010E49 RVA=0x90B070"); }
    }

    [Token(Token = "0x17002925")]
    public bool IsTracking
    {
        [Token(Token = "0x6010E4A")]
        [Address(RVA = "0xFDCFE0", Offset = "0xFDB9E0", VA = "0x180FDCFE0", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E4A token=0x6010E4A RVA=0xFDCFE0"); }
    }

    [Token(Token = "0x17002926")]
    public BetterSource VoipEftSource
    {
        [Token(Token = "0x6010E4B")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010E4B nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VoipEftSource__BackingField;
        }
        [Token(Token = "0x6010E4C")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E4C token=0x6010E4C RVA=0x7246B0"); }
    }

    [Token(Token = "0x17002927")]
    public IPlayerVoipController VoipController
    {
        [Token(Token = "0x6010E4D")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010E4D nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VoipController__BackingField;
        }
        [Token(Token = "0x6010E4E")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E4E token=0x6010E4E RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17002928")]
    private DissonanceComms DissonanceComms
    {
        [Token(Token = "0x6010E4F")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010E4F nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DissonanceComms__BackingField;
        }
        [Token(Token = "0x6010E50")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E50 token=0x6010E50 RVA=0x722760"); }
    }

    [Token(Token = "0x17002929")]
    private Player.EVoipState VoipState
    {
        [Token(Token = "0x6010E51")]
        [Address(RVA = "0x8C8230", Offset = "0x8C6C30", VA = "0x1808C8230")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010E51 nativeRVA=0x8C8230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VoipState__BackingField;
        }
        [Token(Token = "0x6010E52")]
        [Address(RVA = "0x7A4C60", Offset = "0x7A3660", VA = "0x1807A4C60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06010E52 nativeRVA=0x7A4C60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.VoipState__BackingField = value;
        }
    }

    [Token(Token = "0x1400033F")]
    public event Action<AudioSource> OnVoipSourceCreated
    {
        [Token(Token = "0x6010E53")]
        [Address(RVA = "0xFDD060", Offset = "0xFDBA60", VA = "0x180FDD060")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E53 token=0x6010E53 RVA=0xFDD060"); }
        [Token(Token = "0x6010E54")]
        [Address(RVA = "0xFDD170", Offset = "0xFDBB70", VA = "0x180FDD170")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E54 token=0x6010E54 RVA=0xFDD170"); }
    }

    [Token(Token = "0x6010E55")]
    [Address(RVA = "0xFDD280", Offset = "0xFDBC80", VA = "0x180FDD280")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E55 token=0x6010E55 RVA=0xFDD280");
    }

    [Token(Token = "0x6010E56")]
    [Address(RVA = "0xFDD2B0", Offset = "0xFDBCB0", VA = "0x180FDD2B0")]
    public void InitVoip(ObservedPlayerView player, Player.EVoipState voipState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E56 token=0x6010E56 RVA=0xFDD2B0");
    }

    [Token(Token = "0x6010E57")]
    [Address(RVA = "0xFDD540", Offset = "0xFDBF40", VA = "0x180FDD540")]
    public (bool, bool) IsHeard(in Vector3 voicePos, float sqrDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E57 token=0x6010E57 RVA=0xFDD540");
    }

    [Token(Token = "0x6010E58")]
    [Address(RVA = "0xFDD700", Offset = "0xFDC100", VA = "0x180FDD700")]
    public void Execute(ICommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E58 token=0x6010E58 RVA=0xFDD700");
    }

    [Token(Token = "0x6010E59")]
    [Address(RVA = "0xFDD7A0", Offset = "0xFDC1A0", VA = "0x180FDD7A0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E59 token=0x6010E59 RVA=0xFDD7A0");
    }

    [Token(Token = "0x6010E5A")]
    [Address(RVA = "0xFDD910", Offset = "0xFDC310", VA = "0x180FDD910")]
    private void ApplyVoIPStatusCommand(VoIPCommandMessage voIPCommandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E5A token=0x6010E5A RVA=0xFDD910");
    }

    [Token(Token = "0x6010E5B")]
    [Address(RVA = "0x7A4C60", Offset = "0x7A3660", VA = "0x1807A4C60")]
    private void SetVoIPState(Player.EVoipState voipState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E5B token=0x6010E5B RVA=0x7A4C60");
    }

    [Token(Token = "0x6010E5C")]
    [Address(RVA = "0xFDD930", Offset = "0xFDC330", VA = "0x180FDD930")]
    private void AddVoiceBroadcastTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E5C token=0x6010E5C RVA=0xFDD930");
    }

    [Token(Token = "0x6010E5D")]
    [Address(RVA = "0xFDDD20", Offset = "0xFDC720", VA = "0x180FDDD20")]
    private void TrackPlayerPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E5D token=0x6010E5D RVA=0xFDDD20");
    }

    [Token(Token = "0x6010E5E")]
    [Address(RVA = "0xFDDD50", Offset = "0xFDC750", VA = "0x180FDDD50")]
    private void InitializeVoipSource(AudioSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E5E token=0x6010E5E RVA=0xFDDD50");
    }

    [Token(Token = "0x6010E5F")]
    [Address(RVA = "0xFDE110", Offset = "0xFDCB10", VA = "0x180FDE110")]
    public void SetRolloff(float rolloff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E5F token=0x6010E5F RVA=0xFDE110");
    }

    [Token(Token = "0x6010E60")]
    [Address(RVA = "0xFDE220", Offset = "0xFDCC20", VA = "0x180FDE220")]
    public void SetSpatialBlend(float spatialBlend)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E60 token=0x6010E60 RVA=0xFDE220");
    }

    [Token(Token = "0x6010E61")]
    [Address(RVA = "0xFDE320", Offset = "0xFDCD20", VA = "0x180FDE320")]
    public void RegisterInOcclusion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E61 token=0x6010E61 RVA=0xFDE320");
    }

    [Token(Token = "0x6010E62")]
    [Address(RVA = "0xFDE4F0", Offset = "0xFDCEF0", VA = "0x180FDE4F0")]
    private bool CheckIsHeard(in Vector3 voicePos, float sqrDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E62 token=0x6010E62 RVA=0xFDE4F0");
    }

    [Token(Token = "0x6010E63")]
    [Address(RVA = "0xFDE5A0", Offset = "0xFDCFA0", VA = "0x180FDE5A0")]
    public ObservedPlayerVoIP()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E63 token=0x6010E63 RVA=0xFDE5A0");
    }

    [Token(Token = "0x6010E64")]
    [Address(RVA = "0xFDE860", Offset = "0xFDD260", VA = "0x180FDE860")]
    [CompilerGenerated]
    private void _003CAddVoiceBroadcastTrigger_003Eb__49_0(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E64 token=0x6010E64 RVA=0xFDE860");
    }
}
