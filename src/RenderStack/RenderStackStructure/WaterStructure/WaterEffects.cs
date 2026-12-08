// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.WaterStructure;

[Token(Token = "0x2000107")]
public class WaterEffects
{
    [Token(Token = "0x4000838")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static WaterEffects Instance__BackingField;

    [Token(Token = "0x4000839")]
    [FieldOffset(Offset = "0x8")]
    private static readonly List<WaterFoamObject> Objects;

    [Token(Token = "0x400083A")]
    [FieldOffset(Offset = "0x10")]
    private readonly WaterEffectsSettings _settings;

    [Token(Token = "0x400083B")]
    [FieldOffset(Offset = "0x18")]
    private int _width;

    [Token(Token = "0x400083C")]
    [FieldOffset(Offset = "0x1C")]
    private int _height;

    [Token(Token = "0x1700030D")]
    public static WaterEffects Instance
    {
        [Token(Token = "0x600072D")]
        [Address(RVA = "0x4AC7F60", Offset = "0x4AC6960", VA = "0x184AC7F60")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600072D token=0x600072D RVA=0x4AC7F60"); }
        [Token(Token = "0x600072E")]
        [Address(RVA = "0x4AC7FC0", Offset = "0x4AC69C0", VA = "0x184AC7FC0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600072E token=0x600072E RVA=0x4AC7FC0"); }
    }

    [Token(Token = "0x600072F")]
    [Address(RVA = "0x4AC8070", Offset = "0x4AC6A70", VA = "0x184AC8070")]
    public WaterEffects(Water feature)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600072F token=0x600072F RVA=0x4AC8070");
    }

    [Token(Token = "0x6000730")]
    [Address(RVA = "0x4AC81D0", Offset = "0x4AC6BD0", VA = "0x184AC81D0")]
    public void Prepare(RenderTextureDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000730 token=0x6000730 RVA=0x4AC81D0");
    }

    [Token(Token = "0x6000731")]
    [Address(RVA = "0x4AC81E0", Offset = "0x4AC6BE0", VA = "0x184AC81E0")]
    public void Add(WaterFoamObject waterFoamObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000731 token=0x6000731 RVA=0x4AC81E0");
    }

    [Token(Token = "0x6000732")]
    [Address(RVA = "0x4AC8300", Offset = "0x4AC6D00", VA = "0x184AC8300")]
    public void Remove(WaterFoamObject waterFoamObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000732 token=0x6000732 RVA=0x4AC8300");
    }

    [Token(Token = "0x6000733")]
    [Address(RVA = "0x4AC83E0", Offset = "0x4AC6DE0", VA = "0x184AC83E0")]
    public void Render(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000733 token=0x6000733 RVA=0x4AC83E0");
    }

    [Token(Token = "0x6000734")]
    [Address(RVA = "0x4AC8E90", Offset = "0x4AC7890", VA = "0x184AC8E90")]
    private void Cleanup(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000734 token=0x6000734 RVA=0x4AC8E90");
    }

    [Token(Token = "0x6000735")]
    [Address(RVA = "0x4AC8F60", Offset = "0x4AC7960", VA = "0x184AC8F60")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000735 token=0x6000735 RVA=0x4AC8F60");
    }

    [Token(Token = "0x6000736")]
    [Address(RVA = "0x4AC9000", Offset = "0x4AC7A00", VA = "0x184AC9000")]
    static WaterEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000736 token=0x6000736 RVA=0x4AC9000");
    }
}
