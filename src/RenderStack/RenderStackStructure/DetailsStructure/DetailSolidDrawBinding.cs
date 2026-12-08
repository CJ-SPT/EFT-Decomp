// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core.Collections;
using UnityEngine;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002F4")]
internal sealed class DetailSolidDrawBinding : DetailDrawBinding
{
    [Token(Token = "0x40013AB")]
    private const string NormalMapKeyword = "DETAIL_SOLID_NORMAL_MAP";

    [Token(Token = "0x40013AC")]
    [FieldOffset(Offset = "0x10")]
    private readonly Texture2DList _textures;

    [Token(Token = "0x40013AD")]
    [FieldOffset(Offset = "0x18")]
    private readonly Texture2DList _normalTextures;

    [Token(Token = "0x40013AE")]
    [FieldOffset(Offset = "0x20")]
    private readonly GraphicsList<DetailSolidGpuData> _params;

    [Token(Token = "0x40013AF")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<int, Vector4> _layers;

    [Token(Token = "0x60013D9")]
    [Address(RVA = "0x4B90710", Offset = "0x4B8F110", VA = "0x184B90710")]
    public DetailSolidDrawBinding(Texture2DList textures, Texture2DList normalTextures)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013D9 token=0x60013D9 RVA=0x4B90710");
    }

    [Token(Token = "0x60013DA")]
    [Address(RVA = "0x4B909C0", Offset = "0x4B8F3C0", VA = "0x184B909C0", Slot = "5")]
    public override void Add(int prototypeIndex, DetailPrototypeAsset prototype, int lod)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013DA token=0x60013DA RVA=0x4B909C0");
    }

    [Token(Token = "0x60013DB")]
    [Address(RVA = "0x4B90FB0", Offset = "0x4B8F9B0", VA = "0x184B90FB0", Slot = "6")]
    public override bool Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013DB token=0x60013DB RVA=0x4B90FB0");
    }

    [Token(Token = "0x60013DC")]
    [Address(RVA = "0x4B91010", Offset = "0x4B8FA10", VA = "0x184B91010", Slot = "7")]
    public override void Bind(Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013DC token=0x60013DC RVA=0x4B91010");
    }

    [Token(Token = "0x60013DD")]
    [Address(RVA = "0x4B911B0", Offset = "0x4B8FBB0", VA = "0x184B911B0", Slot = "8")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013DD token=0x60013DD RVA=0x4B911B0");
    }

    [Token(Token = "0x60013DE")]
    [Address(RVA = "0x4B91370", Offset = "0x4B8FD70", VA = "0x184B91370")]
    private Vector4 LayerData(int prototypeIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013DE token=0x60013DE RVA=0x4B91370");
    }
}
