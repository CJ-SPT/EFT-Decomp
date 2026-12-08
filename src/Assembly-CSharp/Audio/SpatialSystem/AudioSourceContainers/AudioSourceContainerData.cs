// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.DataProviding;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem.AudioSourceContainers;

[Token(Token = "0x20011E8")]
public class AudioSourceContainerData : IDataContainer
{
    [Token(Token = "0x4006E13")]
    private const int POOL_SIZE = 50;

    [Token(Token = "0x4006E14")]
    private const int INCREASE_POOL_STEP = 5;

    [Token(Token = "0x4006E15")]
    [FieldOffset(Offset = "0x10")]
    private readonly PoolWithoutAlloc<AudioSourceContainer> _audioContainersPool;

    [Token(Token = "0x4006E16")]
    [FieldOffset(Offset = "0x18")]
    private int _nextID;

    [Token(Token = "0x60075DD")]
    [Address(RVA = "0x2224D80", Offset = "0x2223780", VA = "0x182224D80")]
    public AudioSourceContainer GetContainer(Transform transform, EOcclusionTest test, bool isLongTermSupported = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075DD token=0x60075DD RVA=0x2224D80");
    }

    [Token(Token = "0x60075DE")]
    [Address(RVA = "0x2224F30", Offset = "0x2223930", VA = "0x182224F30")]
    public void ReturnContainer(AudioSourceContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075DE token=0x60075DE RVA=0x2224F30");
    }

    [Token(Token = "0x60075DF")]
    [Address(RVA = "0x2224FA0", Offset = "0x22239A0", VA = "0x182224FA0")]
    public AudioSourceContainerData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075DF token=0x60075DF RVA=0x2224FA0");
    }
}
