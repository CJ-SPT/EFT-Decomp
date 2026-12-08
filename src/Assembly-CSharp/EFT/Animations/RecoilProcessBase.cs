// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Animations;

[Serializable]
[Token(Token = "0x2002996")]
public class RecoilProcessBase
{
    [Token(Token = "0x400E541")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Скорость возврата к исходному положению")]
    public float ReturnSpeed;

    [Token(Token = "0x400E542")]
    [FieldOffset(Offset = "0x14")]
    [Tooltip("Раскачивание")]
    public float Damping;

    [Token(Token = "0x400E543")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Сила отдачи")]
    public float Intensity;

    [Token(Token = "0x400E544")]
    [FieldOffset(Offset = "0x1C")]
    [Tooltip("Применение смещения извне, например эффект дыхния")]
    public bool UseOffset;

    [Token(Token = "0x400E545")]
    [FieldOffset(Offset = "0x20")]
    [HideInInspector]
    public Vector3 Offset;

    [Token(Token = "0x400E546")]
    [FieldOffset(Offset = "0x2C")]
    [HideInInspector]
    public Vector3 Velocity;

    [Token(Token = "0x400E547")]
    [FieldOffset(Offset = "0x38")]
    [HideInInspector]
    public Vector3 Current;

    [Token(Token = "0x400E548")]
    [FieldOffset(Offset = "0x44")]
    [HideInInspector]
    public Vector3 ForceAccumulatorLimitless;

    [Token(Token = "0x400E549")]
    [FieldOffset(Offset = "0x50")]
    [HideInInspector]
    public bool NeedUpdate;

    [Token(Token = "0x400E54A")]
    [FieldOffset(Offset = "0x51")]
    [HideInInspector]
    public bool StableOn;

    [Token(Token = "0x60102B4")]
    [Address(RVA = "0xEE4E60", Offset = "0xEE3860", VA = "0x180EE4E60", Slot = "4")]
    public virtual void CalculateRecoil(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102B4 token=0x60102B4 RVA=0xEE4E60");
    }

    [Token(Token = "0x60102B5")]
    [Address(RVA = "0xEE5010", Offset = "0xEE3A10", VA = "0x180EE5010", Slot = "5")]
    public virtual void AddAccelerationLimitless(int comp, float val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102B5 token=0x60102B5 RVA=0xEE5010");
    }

    [Token(Token = "0x60102B6")]
    [Address(RVA = "0xEE5060", Offset = "0xEE3A60", VA = "0x180EE5060", Slot = "6")]
    public virtual Vector3 GetRecoil(bool useOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102B6 token=0x60102B6 RVA=0xEE5060");
    }

    [Token(Token = "0x60102B7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RecoilProcessBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102B7 token=0x60102B7 RVA=0x6C2000");
    }
}
