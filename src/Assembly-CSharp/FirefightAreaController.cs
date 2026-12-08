// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.AuxiliaryAudioUtils;
using EFT.CameraControl;
using EFT.GlobalEvents.AudioEvents;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B08")]
public class FirefightAreaController : ISequenceEndSync
{
    [Token(Token = "0x400429B")]
    [FieldOffset(Offset = "0x10")]
    private float _cooldown;

    [Token(Token = "0x400429C")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<double> _activeSequenceEndTimes;

    [Token(Token = "0x400429D")]
    [FieldOffset(Offset = "0x20")]
    private bool _disposed;

    [Token(Token = "0x400429E")]
    [FieldOffset(Offset = "0x28")]
    private double _nextAllowedResponseTime;

    [Token(Token = "0x400429F")]
    [FieldOffset(Offset = "0x30")]
    private double _busyUntil;

    [Token(Token = "0x40042A0")]
    [FieldOffset(Offset = "0x38")]
    private readonly AudioSourcePriorityCalculator _priorityCalculator;

    [Token(Token = "0x40042A1")]
    [FieldOffset(Offset = "0x40")]
    private readonly IPlaybackStrategySelector _playbackStrategySelector;

    [Token(Token = "0x40042A2")]
    [FieldOffset(Offset = "0x48")]
    private readonly IFirePlaybackStrategy _grenadeFireStrategy;

    [Token(Token = "0x40042A3")]
    [FieldOffset(Offset = "0x50")]
    private Action _unsubOnDestroy;

    [Token(Token = "0x40042A4")]
    [FieldOffset(Offset = "0x58")]
    private Vector3 _cachedForwardXZ;

    [Token(Token = "0x40042A5")]
    [FieldOffset(Offset = "0x64")]
    private Vector3 _cachedDirStart;

    [Token(Token = "0x40042A6")]
    [FieldOffset(Offset = "0x70")]
    private Vector3 _cachedDirEnd;

    [Token(Token = "0x40042A7")]
    [FieldOffset(Offset = "0x7C")]
    private bool _sectorDirsCached;

    [Token(Token = "0x40042A8")]
    [FieldOffset(Offset = "0x80")]
    private float _cachedApertureDeg;

    [Token(Token = "0x40042A9")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private readonly FirefightArea FirefightArea__BackingField;

    [Token(Token = "0x40042AA")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private int MaxActiveSequences__BackingField;

    [Token(Token = "0x17000C1F")]
    public FirefightArea FirefightArea
    {
        [Token(Token = "0x6004E0B")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004E0B nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FirefightArea__BackingField;
        }
    }

    [Token(Token = "0x17000C20")]
    public int ActiveSequenceCount
    {
        [Token(Token = "0x6004E0C")]
        [Address(RVA = "0x1E439C0", Offset = "0x1E423C0", VA = "0x181E439C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E0C token=0x6004E0C RVA=0x1E439C0"); }
    }

    [Token(Token = "0x17000C21")]
    public int MaxActiveSequences
    {
        [Token(Token = "0x6004E0D")]
        [Address(RVA = "0x85C030", Offset = "0x85AA30", VA = "0x18085C030")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004E0D nativeRVA=0x85C030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxActiveSequences__BackingField;
        }
        [Token(Token = "0x6004E0E")]
        [Address(RVA = "0x85C040", Offset = "0x85AA40", VA = "0x18085C040")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06004E0E nativeRVA=0x85C040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxActiveSequences__BackingField = value;
        }
    }

    [Token(Token = "0x6004E0A")]
    [Address(RVA = "0x1E43490", Offset = "0x1E41E90", VA = "0x181E43490")]
    public FirefightAreaController(FirefightArea firefightArea, AudioSourcePriorityCalculator priorityCalculator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E0A token=0x6004E0A RVA=0x1E43490");
    }

    [Token(Token = "0x6004E0F")]
    [Address(RVA = "0x1E43A10", Offset = "0x1E42410", VA = "0x181E43A10")]
    public void SetMaxActiveSequences(int slotsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E0F token=0x6004E0F RVA=0x1E43A10");
    }

    [Token(Token = "0x6004E10")]
    [Address(RVA = "0x1E43A20", Offset = "0x1E42420", VA = "0x181E43A20")]
    public void Tick(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E10 token=0x6004E10 RVA=0x1E43A20");
    }

    [Token(Token = "0x6004E11")]
    [Address(RVA = "0x1E443A0", Offset = "0x1E42DA0", VA = "0x181E443A0")]
    private void TryScheduleGrenade(float dt, float density, ICameraManager camManager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E11 token=0x6004E11 RVA=0x1E443A0");
    }

    [Token(Token = "0x6004E12")]
    [Address(RVA = "0x1E44840", Offset = "0x1E43240", VA = "0x181E44840")]
    private Vector3 GetRandomPositionInAreaSector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E12 token=0x6004E12 RVA=0x1E44840");
    }

    [Token(Token = "0x6004E13")]
    [Address(RVA = "0x1E44C30", Offset = "0x1E43630", VA = "0x181E44C30")]
    private void InitializeSectorCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E13 token=0x6004E13 RVA=0x1E44C30");
    }

    [Token(Token = "0x6004E14")]
    [Address(RVA = "0x1E452E0", Offset = "0x1E43CE0", VA = "0x181E452E0")]
    private Vector3 ComputeNormalizedForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E14 token=0x6004E14 RVA=0x1E452E0");
    }

    [Token(Token = "0x6004E15")]
    [Address(RVA = "0x1E45460", Offset = "0x1E43E60", VA = "0x181E45460")]
    private void OnOtherAreaGunfire(FirefightDirectorGunfireEvent gunfireEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E15 token=0x6004E15 RVA=0x1E45460");
    }

    [Token(Token = "0x6004E16")]
    [Address(RVA = "0x1E45A60", Offset = "0x1E44460", VA = "0x181E45A60")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E16 token=0x6004E16 RVA=0x1E45A60");
    }

    [Token(Token = "0x6004E17")]
    [Address(RVA = "0x1E45BF0", Offset = "0x1E445F0", VA = "0x181E45BF0", Slot = "4")]
    public void ReportSequenceEnd(double end, AudioEventType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E17 token=0x6004E17 RVA=0x1E45BF0");
    }

    [Token(Token = "0x6004E18")]
    [Address(RVA = "0x1E45CA0", Offset = "0x1E446A0", VA = "0x181E45CA0", Slot = "5")]
    public void ReportSequenceBusyUntil(double end, AudioEventType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E18 token=0x6004E18 RVA=0x1E45CA0");
    }
}
