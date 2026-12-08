// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.Rendering.Clouds;

[Token(Token = "0x2002243")]
public class AmbientBuffer : IDisposable
{
    [Token(Token = "0x400C551")]
    [FieldOffset(Offset = "0x10")]
    private readonly ComputeBuffer _buffer;

    [Token(Token = "0x400C552")]
    [FieldOffset(Offset = "0x18")]
    private SphericalHarmonicsL2 _currentSH;

    [Token(Token = "0x17001FA5")]
    public SphericalHarmonicsL2 CurrentSH
    {
        [Token(Token = "0x600DC8C")]
        [Address(RVA = "0xC02110", Offset = "0xC00B10", VA = "0x180C02110")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC8C token=0x600DC8C RVA=0xC02110"); }
    }

    [Token(Token = "0x600DC8D")]
    [Address(RVA = "0xC02160", Offset = "0xC00B60", VA = "0x180C02160")]
    public bool SetData(SphericalHarmonicsL2 sh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC8D token=0x600DC8D RVA=0xC02160");
    }

    [Token(Token = "0x600DC8E")]
    [Address(RVA = "0xC02620", Offset = "0xC01020", VA = "0x180C02620", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC8E token=0x600DC8E RVA=0xC02620");
    }

    [Token(Token = "0x600DC8F")]
    [Address(RVA = "0xC02640", Offset = "0xC01040", VA = "0x180C02640")]
    public static implicit operator ComputeBuffer(AmbientBuffer ambientBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC8F token=0x600DC8F RVA=0xC02640");
    }

    [Token(Token = "0x600DC90")]
    [Address(RVA = "0xC02660", Offset = "0xC01060", VA = "0x180C02660")]
    public AmbientBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC90 token=0x600DC90 RVA=0xC02660");
    }
}
