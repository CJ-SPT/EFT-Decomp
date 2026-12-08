// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

[Token(Token = "0x2000AC1")]
public struct PlayOptions
{
    [Token(Token = "0x40040CE")]
    [FieldOffset(Offset = "0x0")]
    public static readonly PlayOptions Default;

    [Token(Token = "0x40040CF")]
    [FieldOffset(Offset = "0x0")]
    public bool atListener;

    [Token(Token = "0x40040D0")]
    [FieldOffset(Offset = "0x8")]
    public AudioMixerGroup forceMixerGroup;

    [Token(Token = "0x40040D1")]
    [FieldOffset(Offset = "0x10")]
    public bool spatialize;

    [Token(Token = "0x40040D2")]
    [FieldOffset(Offset = "0x14")]
    public EOcclusionTest occlusionTest;

    [Token(Token = "0x40040D3")]
    [FieldOffset(Offset = "0x18")]
    public Vector3 occlusionPositionOffset;

    [Token(Token = "0x40040D4")]
    [FieldOffset(Offset = "0x24")]
    public bool occlusionPositionStatic;

    [Token(Token = "0x40040D5")]
    [FieldOffset(Offset = "0x28")]
    public BetterAudio.AudioSourceGroupType customOutputGroup;

    [Token(Token = "0x40040D6")]
    [FieldOffset(Offset = "0x2C")]
    public float volume;

    [Token(Token = "0x40040D7")]
    [FieldOffset(Offset = "0x30")]
    public bool needUpdate;

    [Token(Token = "0x40040D8")]
    [FieldOffset(Offset = "0x34")]
    public float bankBlendValue;

    [Token(Token = "0x40040D9")]
    [FieldOffset(Offset = "0x38")]
    public EnvironmentType environment;

    [Token(Token = "0x40040DA")]
    [FieldOffset(Offset = "0x3C")]
    public float spatialBlend;

    [Token(Token = "0x40040DB")]
    [FieldOffset(Offset = "0x40")]
    public bool useOcclusion;

    [Token(Token = "0x40040DC")]
    [FieldOffset(Offset = "0x41")]
    public bool isLooped;

    [Token(Token = "0x40040DD")]
    [FieldOffset(Offset = "0x42")]
    public bool enableStereo;

    [Token(Token = "0x40040DE")]
    [FieldOffset(Offset = "0x43")]
    public bool enableReverb;

    [Token(Token = "0x40040DF")]
    [FieldOffset(Offset = "0x44")]
    public float pitch;

    [Token(Token = "0x40040E0")]
    [FieldOffset(Offset = "0x48")]
    public bool enableEQ;

    [Token(Token = "0x40040E1")]
    [FieldOffset(Offset = "0x4C")]
    public float clipStartOffsetSeconds;

    [Token(Token = "0x6004B7C")]
    [Address(RVA = "0x1E19A80", Offset = "0x1E18480", VA = "0x181E19A80")]
    static PlayOptions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B7C token=0x6004B7C RVA=0x1E19A80");
    }
}
