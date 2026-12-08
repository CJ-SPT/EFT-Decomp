// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.TAA;

[Token(Token = "0x2000393")]
public class JitterMath
{
    [Token(Token = "0x4001831")]
    private const int BaseSampleCount = 8;

    [Token(Token = "0x4001832")]
    [FieldOffset(Offset = "0x10")]
    public int SampleCount;

    [Token(Token = "0x4001833")]
    [FieldOffset(Offset = "0x14")]
    private readonly float _jitterSpread;

    [Token(Token = "0x4001834")]
    [FieldOffset(Offset = "0x18")]
    private int _sampleIndex;

    [Token(Token = "0x4001835")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private Vector2 Jitter__BackingField;

    [Token(Token = "0x4001836")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private Vector2 JitterPixelSpace__BackingField;

    [Token(Token = "0x170008E8")]
    public Vector2 Jitter
    {
        [Token(Token = "0x6001821")]
        [Address(RVA = "0xE7E610", Offset = "0xE7D010", VA = "0x180E7E610")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001821 token=0x6001821 RVA=0xE7E610"); }
        [Token(Token = "0x6001822")]
        [Address(RVA = "0xE7E630", Offset = "0xE7D030", VA = "0x180E7E630")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001822 token=0x6001822 RVA=0xE7E630"); }
    }

    [Token(Token = "0x170008E9")]
    public Vector2 JitterPixelSpace
    {
        [Token(Token = "0x6001823")]
        [Address(RVA = "0xE16D10", Offset = "0xE15710", VA = "0x180E16D10")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001823 token=0x6001823 RVA=0xE16D10"); }
        [Token(Token = "0x6001824")]
        [Address(RVA = "0xE16D30", Offset = "0xE15730", VA = "0x180E16D30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001824 token=0x6001824 RVA=0xE16D30"); }
    }

    [Token(Token = "0x6001825")]
    [Address(RVA = "0x4A71C50", Offset = "0x4A70650", VA = "0x184A71C50")]
    public JitterMath(float jitterSpread)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001825 token=0x6001825 RVA=0x4A71C50");
    }

    [Token(Token = "0x6001826")]
    [Address(RVA = "0x4A71C60", Offset = "0x4A70660", VA = "0x184A71C60")]
    public void SetSampleCount(Vector2Int renderSize, Vector2Int outputSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001826 token=0x6001826 RVA=0x4A71C60");
    }

    [Token(Token = "0x6001827")]
    [Address(RVA = "0x4A71CB0", Offset = "0x4A706B0", VA = "0x184A71CB0")]
    public void CalculateJitter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001827 token=0x6001827 RVA=0x4A71CB0");
    }

    [Token(Token = "0x6001828")]
    [Address(RVA = "0x4A71DA0", Offset = "0x4A707A0", VA = "0x184A71DA0")]
    public Matrix4x4 CalculateJitteredProjectionMatrix(Camera camera, out Vector2 jitter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001828 token=0x6001828 RVA=0x4A71DA0");
    }

    [Token(Token = "0x6001829")]
    [Address(RVA = "0x4A720F0", Offset = "0x4A70AF0", VA = "0x184A720F0")]
    private Vector2 GenerateRandomOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001829 token=0x6001829 RVA=0x4A720F0");
    }

    [Token(Token = "0x600182A")]
    [Address(RVA = "0x4A721D0", Offset = "0x4A70BD0", VA = "0x184A721D0")]
    private Matrix4x4 GetJitteredOrthographicProjectionMatrix(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600182A token=0x600182A RVA=0x4A721D0");
    }

    [Token(Token = "0x600182B")]
    [Address(RVA = "0x4A72640", Offset = "0x4A71040", VA = "0x184A72640")]
    private Matrix4x4 GetJitteredPerspectiveProjectionMatrix(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600182B token=0x600182B RVA=0x4A72640");
    }
}
