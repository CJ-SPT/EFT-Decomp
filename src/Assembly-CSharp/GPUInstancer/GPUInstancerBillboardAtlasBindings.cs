// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x2001322")]
public class GPUInstancerBillboardAtlasBindings : ScriptableObject
{
    [Token(Token = "0x40074C5")]
    [FieldOffset(Offset = "0x18")]
    public List<BillboardAtlasBinding> billboardAtlasBindings;

    [Token(Token = "0x6007C5A")]
    [Address(RVA = "0x2297CA0", Offset = "0x22966A0", VA = "0x182297CA0")]
    public BillboardAtlasBinding GetBillboardAtlasBinding(GameObject prefab, int atlasResolution, int frameCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C5A token=0x6007C5A RVA=0x2297CA0");
    }

    [Token(Token = "0x6007C5B")]
    [Address(RVA = "0x2297F40", Offset = "0x2296940", VA = "0x182297F40")]
    public void ResetBillboardAtlases()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C5B token=0x6007C5B RVA=0x2297F40");
    }

    [Token(Token = "0x6007C5C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void ClearEmptyBillboardAtlases()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C5C token=0x6007C5C RVA=0x6C2000");
    }

    [Token(Token = "0x6007C5D")]
    [Address(RVA = "0x2298040", Offset = "0x2296A40", VA = "0x182298040")]
    public void AddBillboardAtlas(
        GameObject prefab,
        int atlasResolution,
        int frameCount,
        Texture2D albedoAtlasTexture,
        Texture2D normalAtlasTexture,
        float quadSize,
        float yPivotOffset
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C5D token=0x6007C5D RVA=0x2298040");
    }

    [Token(Token = "0x6007C5E")]
    [Address(RVA = "0x2298170", Offset = "0x2296B70", VA = "0x182298170")]
    public void RemoveBillboardAtlas(BillboardAtlasBinding billboardAtlasBinding)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C5E token=0x6007C5E RVA=0x2298170");
    }

    [Token(Token = "0x6007C5F")]
    [Address(RVA = "0x22981D0", Offset = "0x2296BD0", VA = "0x1822981D0")]
    public bool IsBillboardAtlasExists(GameObject prefab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C5F token=0x6007C5F RVA=0x22981D0");
    }

    [Token(Token = "0x6007C60")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
    public bool DeleteBillboardTextures(GPUInstancerPrototype selectedPrototype)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C60 token=0x6007C60 RVA=0x6C3680");
    }

    [Token(Token = "0x6007C61")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public GPUInstancerBillboardAtlasBindings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C61 token=0x6007C61 RVA=0x9624C0");
    }
}
