// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core.Collections;
using UnityEngine;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002E1")]
internal sealed class DetailBillboardDrawBinding : DetailDrawBinding
{
    [Token(Token = "0x40012FE")]
    [FieldOffset(Offset = "0x10")]
    private readonly Texture2DList _textures;

    [Token(Token = "0x40012FF")]
    [FieldOffset(Offset = "0x18")]
    private readonly GraphicsList<DetailBillboardGpuData> _params;

    [Token(Token = "0x4001300")]
    [FieldOffset(Offset = "0x20")]
    private readonly Dictionary<int, Vector4> _layers;

    [Token(Token = "0x600135B")]
    [Address(RVA = "0x4B80440", Offset = "0x4B7EE40", VA = "0x184B80440")]
    public DetailBillboardDrawBinding(Texture2DList textures)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600135B token=0x600135B RVA=0x4B80440");
    }

    [Token(Token = "0x600135C")]
    [Address(RVA = "0x4B806A0", Offset = "0x4B7F0A0", VA = "0x184B806A0", Slot = "5")]
    public override void Add(int prototypeIndex, DetailPrototypeAsset prototype, int lod)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600135C token=0x600135C RVA=0x4B806A0");
    }

    [Token(Token = "0x600135D")]
    [Address(RVA = "0x4B80C70", Offset = "0x4B7F670", VA = "0x184B80C70", Slot = "6")]
    public override bool Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600135D token=0x600135D RVA=0x4B80C70");
    }

    [Token(Token = "0x600135E")]
    [Address(RVA = "0x4B80CD0", Offset = "0x4B7F6D0", VA = "0x184B80CD0", Slot = "7")]
    public override void Bind(Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600135E token=0x600135E RVA=0x4B80CD0");
    }

    [Token(Token = "0x600135F")]
    [Address(RVA = "0x4B80DA0", Offset = "0x4B7F7A0", VA = "0x184B80DA0", Slot = "8")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600135F token=0x600135F RVA=0x4B80DA0");
    }

    [Token(Token = "0x6001360")]
    [Address(RVA = "0x4B80F60", Offset = "0x4B7F960", VA = "0x184B80F60")]
    private Vector4 LayerData(int prototypeIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001360 token=0x6001360 RVA=0x4B80F60");
    }
}
