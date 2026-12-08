// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Interactive;

[Serializable]
[Token(Token = "0x200357F")]
public abstract class MaterialData
{
    [Token(Token = "0x40111FA")]
    [FieldOffset(Offset = "0x10")]
    public Renderer Renderer;

    [Token(Token = "0x40111FB")]
    [FieldOffset(Offset = "0x18")]
    public int MaterialId;

    [Token(Token = "0x40111FC")]
    [FieldOffset(Offset = "0x20")]
    protected MaterialPropertyBlock _mpb;

    [Token(Token = "0x17003597")]
    [CanBeNull]
    protected Material Material
    {
        [Token(Token = "0x601483F")]
        [Address(RVA = "0x1395EF0", Offset = "0x13948F0", VA = "0x181395EF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601483F token=0x601483F RVA=0x1395EF0"); }
    }

    [Token(Token = "0x6014840")]
    [Address(RVA = "0x1396000", Offset = "0x1394A00", VA = "0x181396000", Slot = "4")]
    public virtual void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014840 token=0x6014840 RVA=0x1396000");
    }

    [Token(Token = "0x6014841")]
    public abstract void TurnLights(bool on);

    [Token(Token = "0x6014842")]
    public abstract void SetIntensity(float intensity);

    [Token(Token = "0x6014843")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected MaterialData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014843 token=0x6014843 RVA=0x6C2000");
    }
}
