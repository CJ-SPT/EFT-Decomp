// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Serializable]
[Token(Token = "0x2001F07")]
public class AudioMultipleClipContainer : IAudioClipContainer
{
    [Token(Token = "0x400B5DF")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private AudioClip[] _clips;

    [Token(Token = "0x400B5E0")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _volume;

    [Token(Token = "0x400B5E1")]
    [FieldOffset(Offset = "0x1C")]
    [SerializeField]
    private int _maxDistance;

    [NonSerialized]
    [Token(Token = "0x400B5E2")]
    [FieldOffset(Offset = "0x20")]
    private ShuffledClipIndexState _shuffleState;

    [Token(Token = "0x17001D30")]
    public bool IsValid
    {
        [Token(Token = "0x600C822")]
        [Address(RVA = "0xA81770", Offset = "0xA80170", VA = "0x180A81770", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C822 token=0x600C822 RVA=0xA81770"); }
    }

    [Token(Token = "0x600C823")]
    [Address(RVA = "0xA81790", Offset = "0xA80190", VA = "0x180A81790", Slot = "5")]
    private AudioClip EFT_002EIAudioClipContainer_002EGetClip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C823 token=0x600C823 RVA=0xA81790");
    }

    [Token(Token = "0x600C824")]
    [Address(RVA = "0xA817F0", Offset = "0xA801F0", VA = "0x180A817F0")]
    public AudioClip GetClip(bool shuffleWithoutRepeat = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C824 token=0x600C824 RVA=0xA817F0");
    }

    [Token(Token = "0x600C825")]
    [Address(RVA = "0xA81860", Offset = "0xA80260", VA = "0x180A81860")]
    public void ResetClipSelection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C825 token=0x600C825 RVA=0xA81860");
    }

    [Token(Token = "0x600C826")]
    [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "6")]
    public float GetVolume()
    {
        // Reimplemented token=0x0600C826 nativeRVA=0x8B9A90.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._volume;
    }

    [Token(Token = "0x600C827")]
    [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20", Slot = "7")]
    public int GetMaxDistance()
    {
        // Reimplemented token=0x0600C827 nativeRVA=0x7DDD20.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._maxDistance;
    }

    [Token(Token = "0x600C828")]
    [Address(RVA = "0xA81760", Offset = "0xA80160", VA = "0x180A81760")]
    public AudioMultipleClipContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C828 token=0x600C828 RVA=0xA81760");
    }
}
