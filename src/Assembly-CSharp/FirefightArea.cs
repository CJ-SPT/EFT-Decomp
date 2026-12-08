// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B06")]
[DisallowMultipleComponent]
public class FirefightArea : MonoBehaviour
{
    [Token(Token = "0x4004283")]
    [FieldOffset(Offset = "0x20")]
    [Min(0f)]
    public float Radius;

    [Token(Token = "0x4004284")]
    [FieldOffset(Offset = "0x24")]
    [Range(0f, 1f)]
    public float LocalDensity;

    [Token(Token = "0x4004285")]
    [FieldOffset(Offset = "0x28")]
    public FirefightAreaAudioPreset AudioPreset;

    [Token(Token = "0x4004286")]
    [FieldOffset(Offset = "0x30")]
    public bool UseSector;

    [Token(Token = "0x4004287")]
    [FieldOffset(Offset = "0x34")]
    [Range(0f, 360f)]
    public float SectorApertureDeg;

    [Token(Token = "0x4004288")]
    [FieldOffset(Offset = "0x38")]
    public Vector2 ForwardOffsetPercentRange;

    [Token(Token = "0x4004289")]
    [FieldOffset(Offset = "0x40")]
    private Transform _cachedTransform;

    [Token(Token = "0x17000C1E")]
    public Vector3 Position
    {
        [Token(Token = "0x6004DFF")]
        [Address(RVA = "0x1E42B00", Offset = "0x1E41500", VA = "0x181E42B00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DFF token=0x6004DFF RVA=0x1E42B00"); }
    }

    [Token(Token = "0x6004E00")]
    [Address(RVA = "0x1E42BD0", Offset = "0x1E415D0", VA = "0x181E42BD0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E00 token=0x6004E00 RVA=0x1E42BD0");
    }

    [Token(Token = "0x6004E01")]
    [Address(RVA = "0xE86D40", Offset = "0xE85740", VA = "0x180E86D40")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E01 token=0x6004E01 RVA=0xE86D40");
    }

    [Token(Token = "0x6004E02")]
    [Address(RVA = "0x1E42C40", Offset = "0x1E41640", VA = "0x181E42C40")]
    public FirefightArea()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E02 token=0x6004E02 RVA=0x1E42C40");
    }
}
