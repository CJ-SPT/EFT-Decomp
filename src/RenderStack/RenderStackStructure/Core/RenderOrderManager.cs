// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine.Rendering;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003B8")]
public class RenderOrderManager
{
    [Token(Token = "0x40018AD")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<InjectionPoint, OrderedBufferCollection> _map;

    [Token(Token = "0x60018E6")]
    [Address(RVA = "0x4A7AE00", Offset = "0x4A79800", VA = "0x184A7AE00")]
    public RenderOrderManager(ICameraHandle camera, RenderOrderProfile orderProfile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018E6 token=0x60018E6 RVA=0x4A7AE00");
    }

    [Token(Token = "0x60018E7")]
    [Address(RVA = "0x4A7B250", Offset = "0x4A79C50", VA = "0x184A7B250")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018E7 token=0x60018E7 RVA=0x4A7B250");
    }

    [Token(Token = "0x60018E8")]
    [Address(RVA = "0x4A7B4C0", Offset = "0x4A79EC0", VA = "0x184A7B4C0")]
    public void AddCommandBuffer(InjectionPoint point, CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018E8 token=0x60018E8 RVA=0x4A7B4C0");
    }

    [Token(Token = "0x60018E9")]
    [Address(RVA = "0x4A7B540", Offset = "0x4A79F40", VA = "0x184A7B540")]
    public void RemoveCommandBuffer(InjectionPoint point, CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018E9 token=0x60018E9 RVA=0x4A7B540");
    }

    [Token(Token = "0x60018EA")]
    [Address(RVA = "0x4A7B5E0", Offset = "0x4A79FE0", VA = "0x184A7B5E0")]
    public int GetOrder(InjectionPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018EA token=0x60018EA RVA=0x4A7B5E0");
    }
}
