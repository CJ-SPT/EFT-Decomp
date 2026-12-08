// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Serializable]
[Token(Token = "0x2001F09")]
public class SoundBank : ScriptableObject
{
    [Token(Token = "0x400B5E3")]
    [FieldOffset(Offset = "0x18")]
    public float CustomLength;

    [Token(Token = "0x400B5E4")]
    [FieldOffset(Offset = "0x1C")]
    public float BaseVolume;

    [Token(Token = "0x400B5E5")]
    [FieldOffset(Offset = "0x20")]
    public float BasePitch;

    [Token(Token = "0x400B5E6")]
    [FieldOffset(Offset = "0x24")]
    public float DeltaVolume;

    [Token(Token = "0x400B5E7")]
    [FieldOffset(Offset = "0x28")]
    public float DeltaPitch;

    [Token(Token = "0x400B5E8")]
    [FieldOffset(Offset = "0x2C")]
    public float Rolloff;

    [Token(Token = "0x400B5E9")]
    [FieldOffset(Offset = "0x30")]
    public bool IgnoreOcclusion;

    [Token(Token = "0x400B5EA")]
    [FieldOffset(Offset = "0x31")]
    public bool Physical;

    [Token(Token = "0x400B5EB")]
    [FieldOffset(Offset = "0x32")]
    public bool HasEnvironment;

    [Token(Token = "0x400B5EC")]
    [FieldOffset(Offset = "0x34")]
    private int _maxClipsCount;

    [Token(Token = "0x400B5ED")]
    [FieldOffset(Offset = "0x38")]
    private int _loadRefs;

    [Token(Token = "0x400B5EE")]
    [FieldOffset(Offset = "0x3C")]
    public BetterAudio.AudioSourceGroupType SourceType;

    [Token(Token = "0x400B5EF")]
    [FieldOffset(Offset = "0x40")]
    public bool AllowLimitedPlay;

    [Token(Token = "0x400B5F0")]
    [FieldOffset(Offset = "0x41")]
    public bool LimitIfVisible;

    [Token(Token = "0x400B5F1")]
    [FieldOffset(Offset = "0x44")]
    public Vector2 LimitRadius;

    [Token(Token = "0x400B5F2")]
    [FieldOffset(Offset = "0x4C")]
    [Range(0f, 1f)]
    public float LimitPercentOfClip;

    [Token(Token = "0x400B5F3")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private float _clipLiength;

    [Token(Token = "0x400B5F4")]
    [FieldOffset(Offset = "0x58")]
    public EnvironmentVariety[] Environments;

    [Token(Token = "0x400B5F5")]
    [FieldOffset(Offset = "0x60")]
    public DistanceBlendOptions BlendOptions;

    [NonSerialized]
    [Token(Token = "0x400B5F6")]
    [FieldOffset(Offset = "0x68")]
    private bool? _hasDistanceBlend;

    [Token(Token = "0x400B5F7")]
    [FieldOffset(Offset = "0x70")]
    private ShuffledClipIndexState _shuffleState;

    [Token(Token = "0x17001D31")]
    public int MaxClipsCount
    {
        [Token(Token = "0x600C82A")]
        [Address(RVA = "0xA81870", Offset = "0xA80270", VA = "0x180A81870")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C82A token=0x600C82A RVA=0xA81870"); }
    }

    [Token(Token = "0x17001D32")]
    public float RandomVolume
    {
        [Token(Token = "0x600C82B")]
        [Address(RVA = "0xA81920", Offset = "0xA80320", VA = "0x180A81920")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C82B token=0x600C82B RVA=0xA81920"); }
    }

    [Token(Token = "0x17001D33")]
    public float RandomPitch
    {
        [Token(Token = "0x600C82C")]
        [Address(RVA = "0xA819D0", Offset = "0xA803D0", VA = "0x180A819D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C82C token=0x600C82C RVA=0xA819D0"); }
    }

    [Token(Token = "0x17001D34")]
    public float ClipLength
    {
        [Token(Token = "0x600C82D")]
        [Address(RVA = "0xA81A10", Offset = "0xA80410", VA = "0x180A81A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C82D token=0x600C82D RVA=0xA81A10"); }
        [Token(Token = "0x600C82E")]
        [Address(RVA = "0x8A9140", Offset = "0x8A7B40", VA = "0x1808A9140")]
        set
        {
            // Reimplemented token=0x0600C82E nativeRVA=0x8A9140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._clipLiength = value;
        }
    }

    [Token(Token = "0x17001D35")]
    public bool HasDistanceBlend
    {
        [Token(Token = "0x600C82F")]
        [Address(RVA = "0xA81A30", Offset = "0xA80430", VA = "0x180A81A30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C82F token=0x600C82F RVA=0xA81A30"); }
    }

    [Token(Token = "0x17001D36")]
    public float[] BlendValues
    {
        [Token(Token = "0x600C830")]
        [Address(RVA = "0xA81B60", Offset = "0xA80560", VA = "0x180A81B60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C830 token=0x600C830 RVA=0xA81B60"); }
    }

    [Token(Token = "0x600C831")]
    [Address(RVA = "0xA81B80", Offset = "0xA80580", VA = "0x180A81B80")]
    public int GetRandomClipIndex(int ln)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C831 token=0x600C831 RVA=0xA81B80");
    }

    [Token(Token = "0x600C832")]
    [Address(RVA = "0xA81BF0", Offset = "0xA805F0", VA = "0x180A81BF0")]
    public AudioClip PickSingleClip(int environment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C832 token=0x600C832 RVA=0xA81BF0");
    }

    [Token(Token = "0x600C833")]
    [Address(RVA = "0xA81D00", Offset = "0xA80700", VA = "0x180A81D00")]
    public void PickClipsByDistance(ref AudioClip clip1, ref AudioClip clip2, ref float proportions, int environment, float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C833 token=0x600C833 RVA=0xA81D00");
    }

    [Token(Token = "0x600C834")]
    [Address(RVA = "0xA820C0", Offset = "0xA80AC0", VA = "0x180A820C0")]
    private void SelectRandomClip(DistanceVarity clips, ref AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C834 token=0x600C834 RVA=0xA820C0");
    }

    [Token(Token = "0x600C835")]
    [Address(RVA = "0xA82170", Offset = "0xA80B70", VA = "0x180A82170")]
    public float PlayOn(
        BetterSource source,
        EnvironmentType pos = EnvironmentType.Outdoor,
        float distance = 0f,
        float volume = 1f,
        bool forceStereo = false,
        bool oneShot = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C835 token=0x600C835 RVA=0xA82170");
    }

    [Token(Token = "0x600C836")]
    [Address(RVA = "0xA82620", Offset = "0xA81020", VA = "0x180A82620")]
    public float PlayWithConstantRolloffDistance(
        BetterSource source,
        EnvironmentType pos = EnvironmentType.Outdoor,
        float distance = 0f,
        float volume = 1f,
        float blendParameter = 0f,
        bool forceStereo = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C836 token=0x600C836 RVA=0xA82620");
    }

    [Token(Token = "0x600C837")]
    [Address(RVA = "0xA82AB0", Offset = "0xA814B0", VA = "0x180A82AB0")]
    public float PlayWithCustomRolloffDistance(
        BetterSource source,
        EnvironmentType pos = EnvironmentType.Outdoor,
        float distance = 0f,
        float volume = 1f,
        float blendParameter = 0f,
        bool forceStereo = false,
        float customRolloff = 120f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C837 token=0x600C837 RVA=0xA82AB0");
    }

    [Token(Token = "0x600C838")]
    [Address(RVA = "0xA82F50", Offset = "0xA81950", VA = "0x180A82F50")]
    public void Play(
        BetterSource source,
        EnvironmentType pos = EnvironmentType.Outdoor,
        float distance = 0f,
        float volume = 1f,
        float blendParameter = 0f,
        bool forceStereo = false,
        bool oneShot = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C838 token=0x600C838 RVA=0xA82F50");
    }

    [Token(Token = "0x600C839")]
    [Address(RVA = "0xA831E0", Offset = "0xA81BE0", VA = "0x180A831E0")]
    public float PlayOnScheduled(
        BetterSource source,
        double time,
        EnvironmentType pos = EnvironmentType.Outdoor,
        float distance = 0f,
        float volume = 1f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C839 token=0x600C839 RVA=0xA831E0");
    }

    [Token(Token = "0x600C83A")]
    [Address(RVA = "0xA83680", Offset = "0xA82080", VA = "0x180A83680")]
    public float PickClips(
        float distance,
        ref AudioClip clip1,
        ref AudioClip clip2,
        ref float proportions,
        EnvironmentType pos = EnvironmentType.Outdoor
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C83A token=0x600C83A RVA=0xA83680");
    }

    [Token(Token = "0x600C83B")]
    [Address(RVA = "0xA83870", Offset = "0xA82270", VA = "0x180A83870")]
    public float PickClips(
        out AudioClip clip1,
        out AudioClip clip2,
        out float proportions,
        float distance,
        EnvironmentType pos = EnvironmentType.Outdoor
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C83B token=0x600C83B RVA=0xA83870");
    }

    [Token(Token = "0x600C83C")]
    [Address(RVA = "0xA83960", Offset = "0xA82360", VA = "0x180A83960")]
    internal void Balance(BetterSource source, float d)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C83C token=0x600C83C RVA=0xA83960");
    }

    [Token(Token = "0x600C83D")]
    [Address(RVA = "0xA83C80", Offset = "0xA82680", VA = "0x180A83C80")]
    private int FindRange(AudioClip audioClip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C83D token=0x600C83D RVA=0xA83C80");
    }

    [Token(Token = "0x600C83E")]
    [Address(RVA = "0xA83D40", Offset = "0xA82740", VA = "0x180A83D40")]
    public void LoadAudioData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C83E token=0x600C83E RVA=0xA83D40");
    }

    [Token(Token = "0x600C83F")]
    [Address(RVA = "0xA83F60", Offset = "0xA82960", VA = "0x180A83F60")]
    public void UnloadAudioData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C83F token=0x600C83F RVA=0xA83F60");
    }

    [Token(Token = "0x600C840")]
    [Address(RVA = "0xA84170", Offset = "0xA82B70", VA = "0x180A84170")]
    private int CalculateMaxClipsCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C840 token=0x600C840 RVA=0xA84170");
    }

    [Token(Token = "0x600C841")]
    [Address(RVA = "0xA84210", Offset = "0xA82C10", VA = "0x180A84210")]
    public SoundBank()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C841 token=0x600C841 RVA=0xA84210");
    }
}
