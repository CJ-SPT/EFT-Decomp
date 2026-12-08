// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AutoPanner;

[Token(Token = "0x200121C")]
public class AudioSourcePanner : ISoundPanner
{
    [Token(Token = "0x4006EFB")]
    [FieldOffset(Offset = "0x10")]
    private readonly AudioSource _source;

    [Token(Token = "0x4006EFC")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private float CurrentPan__BackingField;

    [Token(Token = "0x1700120C")]
    public float CurrentPan
    {
        [Token(Token = "0x60076A0")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060076A0 nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentPan__BackingField;
        }
        [Token(Token = "0x60076A1")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060076A1 nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentPan__BackingField = value;
        }
    }

    [Token(Token = "0x600769F")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public AudioSourcePanner(AudioSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600769F token=0x600769F RVA=0x700780");
    }

    [Token(Token = "0x60076A2")]
    [Address(RVA = "0x2231230", Offset = "0x222FC30", VA = "0x182231230", Slot = "5")]
    public void SetPan(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076A2 token=0x60076A2 RVA=0x2231230");
    }
}
