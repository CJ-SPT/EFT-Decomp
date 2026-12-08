// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core.Collections;
using UnityEngine;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002E7")]
internal sealed class DetailFoliageDrawBinding : DetailDrawBinding
{
    [Token(Token = "0x4001335")]
    private const string NormalMapKeyword = "DETAIL_FOLIAGE_NORMAL_MAP";

    [Token(Token = "0x4001336")]
    [FieldOffset(Offset = "0x10")]
    private readonly Texture2DList _textures;

    [Token(Token = "0x4001337")]
    [FieldOffset(Offset = "0x18")]
    private readonly Texture2DList _normalTextures;

    [Token(Token = "0x4001338")]
    [FieldOffset(Offset = "0x20")]
    private readonly GraphicsList<DetailFoliageGpuData> _params;

    [Token(Token = "0x4001339")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<int, Vector4> _layers;

    [Token(Token = "0x600138D")]
    [Address(RVA = "0x4B860A0", Offset = "0x4B84AA0", VA = "0x184B860A0")]
    public DetailFoliageDrawBinding(Texture2DList textures, Texture2DList normalTextures)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600138D token=0x600138D RVA=0x4B860A0");
    }

    [Token(Token = "0x600138E")]
    [Address(RVA = "0x4B86350", Offset = "0x4B84D50", VA = "0x184B86350", Slot = "5")]
    public override void Add(int prototypeIndex, DetailPrototypeAsset prototype, int lod)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600138E token=0x600138E RVA=0x4B86350");
    }

    [Token(Token = "0x600138F")]
    [Address(RVA = "0x4B868D0", Offset = "0x4B852D0", VA = "0x184B868D0", Slot = "6")]
    public override bool Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600138F token=0x600138F RVA=0x4B868D0");
    }

    [Token(Token = "0x6001390")]
    [Address(RVA = "0x4B86930", Offset = "0x4B85330", VA = "0x184B86930", Slot = "7")]
    public override void Bind(Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001390 token=0x6001390 RVA=0x4B86930");
    }

    [Token(Token = "0x6001391")]
    [Address(RVA = "0x4B86AD0", Offset = "0x4B854D0", VA = "0x184B86AD0", Slot = "8")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001391 token=0x6001391 RVA=0x4B86AD0");
    }

    [Token(Token = "0x6001392")]
    [Address(RVA = "0x4B86C90", Offset = "0x4B85690", VA = "0x184B86C90")]
    private Vector4 LayerData(int prototypeIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001392 token=0x6001392 RVA=0x4B86C90");
    }
}
