// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.Water;

[Token(Token = "0x200222A")]
public class DynamicWaterRenderer : IWaterRenderer
{
    [Token(Token = "0x400C497")]
    [FieldOffset(Offset = "0x0")]
    public static DynamicWaterRenderer Instance;

    [Token(Token = "0x400C498")]
    [FieldOffset(Offset = "0x8")]
    private static HashSet<DynamicWaterObject> _dynamicWaterObjects;

    [Token(Token = "0x400C499")]
    [FieldOffset(Offset = "0x10")]
    private readonly WaterProperties _properties;

    [Token(Token = "0x17001F7F")]
    public bool Enabled
    {
        [Token(Token = "0x600DBF0")]
        [Address(RVA = "0xBF37F0", Offset = "0xBF21F0", VA = "0x180BF37F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBF0 token=0x600DBF0 RVA=0xBF37F0"); }
    }

    [Token(Token = "0x600DBF1")]
    [Address(RVA = "0xBF3820", Offset = "0xBF2220", VA = "0x180BF3820")]
    public DynamicWaterRenderer(WaterProperties properties)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBF1 token=0x600DBF1 RVA=0xBF3820");
    }

    [Token(Token = "0x600DBF2")]
    [Address(RVA = "0xBF39F0", Offset = "0xBF23F0", VA = "0x180BF39F0")]
    public void Add(DynamicWaterObject obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBF2 token=0x600DBF2 RVA=0xBF39F0");
    }

    [Token(Token = "0x600DBF3")]
    [Address(RVA = "0xBF3A70", Offset = "0xBF2470", VA = "0x180BF3A70")]
    public void Remove(DynamicWaterObject obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBF3 token=0x600DBF3 RVA=0xBF3A70");
    }

    [Token(Token = "0x600DBF4")]
    [Address(RVA = "0xBF3AE0", Offset = "0xBF24E0", VA = "0x180BF3AE0", Slot = "5")]
    public void Render(Camera camera, CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBF4 token=0x600DBF4 RVA=0xBF3AE0");
    }

    [Token(Token = "0x600DBF5")]
    [Address(RVA = "0xBF41A0", Offset = "0xBF2BA0", VA = "0x180BF41A0", Slot = "6")]
    public void Cleanup(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBF5 token=0x600DBF5 RVA=0xBF41A0");
    }

    [Token(Token = "0x600DBF6")]
    [Address(RVA = "0xBF4270", Offset = "0xBF2C70", VA = "0x180BF4270")]
    private void Update(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBF6 token=0x600DBF6 RVA=0xBF4270");
    }
}
