// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Interactive;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine.Jobs;

namespace EFT;

[Token(Token = "0x20018EF")]
public class LampVisualScheduler
{
    [Token(Token = "0x40093DE")]
    [FieldOffset(Offset = "0x10")]
    private TransformAccessArray _transforms;

    [Token(Token = "0x40093DF")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<LampController> _controllers;

    [Token(Token = "0x40093E0")]
    [FieldOffset(Offset = "0x20")]
    private JobHandle _handle;

    [Token(Token = "0x40093E1")]
    [FieldOffset(Offset = "0x30")]
    private NativeList<int> _indexes;

    [Token(Token = "0x40093E2")]
    [FieldOffset(Offset = "0x38")]
    private bool _isDisposed;

    [Token(Token = "0x1700183E")]
    public int Count
    {
        [Token(Token = "0x6009EA2")]
        [Address(RVA = "0x25941B0", Offset = "0x2592BB0", VA = "0x1825941B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EA2 token=0x6009EA2 RVA=0x25941B0"); }
    }

    [Token(Token = "0x1700183F")]
    public bool HasControllers
    {
        [Token(Token = "0x6009EA3")]
        [Address(RVA = "0x2594200", Offset = "0x2592C00", VA = "0x182594200")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EA3 token=0x6009EA3 RVA=0x2594200"); }
    }

    [Token(Token = "0x6009EA4")]
    [Address(RVA = "0x2594250", Offset = "0x2592C50", VA = "0x182594250")]
    public LampVisualScheduler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EA4 token=0x6009EA4 RVA=0x2594250");
    }

    [Token(Token = "0x6009EA5")]
    [Address(RVA = "0x2594420", Offset = "0x2592E20", VA = "0x182594420")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EA5 token=0x6009EA5 RVA=0x2594420");
    }

    [Token(Token = "0x6009EA6")]
    [Address(RVA = "0x2594470", Offset = "0x2592E70", VA = "0x182594470")]
    public void UpdateByIndex(int index, float time, int currentUpdateIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EA6 token=0x6009EA6 RVA=0x2594470");
    }

    [Token(Token = "0x6009EA7")]
    [Address(RVA = "0x2594630", Offset = "0x2593030", VA = "0x182594630")]
    public void Execute(in CameraData cameraData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EA7 token=0x6009EA7 RVA=0x2594630");
    }

    [Token(Token = "0x6009EA8")]
    [Address(RVA = "0x2594890", Offset = "0x2593290", VA = "0x182594890")]
    public void Complete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EA8 token=0x6009EA8 RVA=0x2594890");
    }

    [Token(Token = "0x6009EA9")]
    [Address(RVA = "0x25948F0", Offset = "0x25932F0", VA = "0x1825948F0")]
    public void Add(LampController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EA9 token=0x6009EA9 RVA=0x25948F0");
    }

    [Token(Token = "0x6009EAA")]
    [Address(RVA = "0x25949B0", Offset = "0x25933B0", VA = "0x1825949B0")]
    public void Remove(LampController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EAA token=0x6009EAA RVA=0x25949B0");
    }
}
