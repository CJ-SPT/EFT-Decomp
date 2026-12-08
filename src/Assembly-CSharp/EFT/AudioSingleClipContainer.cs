// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Serializable]
[Token(Token = "0x2001F06")]
public class AudioSingleClipContainer : IAudioClipContainer
{
    [Token(Token = "0x400B5DC")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private AudioClip _clip;

    [Token(Token = "0x400B5DD")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _volume;

    [Token(Token = "0x400B5DE")]
    [FieldOffset(Offset = "0x1C")]
    [SerializeField]
    private int _maxDistance;

    [Token(Token = "0x17001D2F")]
    public bool IsValid
    {
        [Token(Token = "0x600C81D")]
        [Address(RVA = "0xA81690", Offset = "0xA80090", VA = "0x180A81690", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C81D token=0x600C81D RVA=0xA81690"); }
    }

    [Token(Token = "0x600C81E")]
    [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "5")]
    public AudioClip GetClip()
    {
        // Reimplemented token=0x0600C81E nativeRVA=0x747140.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._clip;
    }

    [Token(Token = "0x600C81F")]
    [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "6")]
    public float GetVolume()
    {
        // Reimplemented token=0x0600C81F nativeRVA=0x8B9A90.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._volume;
    }

    [Token(Token = "0x600C820")]
    [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20", Slot = "7")]
    public int GetMaxDistance()
    {
        // Reimplemented token=0x0600C820 nativeRVA=0x7DDD20.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._maxDistance;
    }

    [Token(Token = "0x600C821")]
    [Address(RVA = "0xA81760", Offset = "0xA80160", VA = "0x180A81760")]
    public AudioSingleClipContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C821 token=0x600C821 RVA=0xA81760");
    }
}
