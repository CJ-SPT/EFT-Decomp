// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002E4")]
internal sealed class DetailDraw : IDisposable
{
    [Token(Token = "0x4001317")]
    [FieldOffset(Offset = "0x10")]
    internal readonly int Id;

    [Token(Token = "0x4001318")]
    [FieldOffset(Offset = "0x18")]
    internal readonly Mesh Mesh;

    [Token(Token = "0x4001319")]
    [FieldOffset(Offset = "0x20")]
    internal readonly Material Material;

    [Token(Token = "0x400131A")]
    [FieldOffset(Offset = "0x28")]
    internal readonly Material MotionMaterial;

    [Token(Token = "0x400131B")]
    [FieldOffset(Offset = "0x30")]
    internal readonly int LodIndex;

    [Token(Token = "0x400131C")]
    [FieldOffset(Offset = "0x38")]
    internal readonly List<int> Prototypes;

    [Token(Token = "0x400131D")]
    [FieldOffset(Offset = "0x40")]
    internal readonly List<int> ShadowPrototypes;

    [Token(Token = "0x400131E")]
    [FieldOffset(Offset = "0x48")]
    internal readonly ConstantBuffer<DetailDrawCB> RangeCb;

    [Token(Token = "0x400131F")]
    [FieldOffset(Offset = "0x50")]
    internal readonly int ArgsByteOffset;

    [Token(Token = "0x4001320")]
    [FieldOffset(Offset = "0x58")]
    private readonly DetailDrawBinding _binding;

    [Token(Token = "0x4001321")]
    [FieldOffset(Offset = "0x60")]
    private readonly bool _shadows;

    [Token(Token = "0x4001322")]
    [FieldOffset(Offset = "0x68")]
    internal Material ShadowMaterial;

    [Token(Token = "0x4001323")]
    [FieldOffset(Offset = "0x70")]
    internal ConstantBuffer<DetailDrawCB> ShadowRangeCb;

    [Token(Token = "0x4001324")]
    [FieldOffset(Offset = "0x78")]
    internal int ShadowRangeCapacity;

    [Token(Token = "0x600136B")]
    [Address(RVA = "0x4B83100", Offset = "0x4B81B00", VA = "0x184B83100")]
    internal DetailDraw(int id, Mesh mesh, Shader shader, DetailDrawBinding binding, int lod, bool motion, bool shadows)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600136B token=0x600136B RVA=0x4B83100");
    }

    [Token(Token = "0x600136C")]
    [Address(RVA = "0x4B83570", Offset = "0x4B81F70", VA = "0x184B83570")]
    internal void AddPrototype(int prototypeIndex, DetailPrototypeAsset prototype)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600136C token=0x600136C RVA=0x4B83570");
    }

    [Token(Token = "0x600136D")]
    [Address(RVA = "0x4B838E0", Offset = "0x4B822E0", VA = "0x184B838E0")]
    internal void UpdateBindings(bool textureArrayChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600136D token=0x600136D RVA=0x4B838E0");
    }

    [Token(Token = "0x600136E")]
    [Address(RVA = "0x4B83930", Offset = "0x4B82330", VA = "0x184B83930")]
    private void Bind()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600136E token=0x600136E RVA=0x4B83930");
    }

    [Token(Token = "0x600136F")]
    [Address(RVA = "0x4B83B00", Offset = "0x4B82500", VA = "0x184B83B00")]
    internal void Record(CommandBuffer cmd, GraphicsBuffer args, bool motion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600136F token=0x600136F RVA=0x4B83B00");
    }

    [Token(Token = "0x6001370")]
    [Address(RVA = "0x4B83C80", Offset = "0x4B82680", VA = "0x184B83C80")]
    internal void RenderShadow(GraphicsBuffer args, GraphicsBuffer visible, int shadowDrawStart, Bounds worldBounds, Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001370 token=0x6001370 RVA=0x4B83C80");
    }

    [Token(Token = "0x6001371")]
    [Address(RVA = "0x4B83E90", Offset = "0x4B82890", VA = "0x184B83E90", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001371 token=0x6001371 RVA=0x4B83E90");
    }

    [Token(Token = "0x6001372")]
    [Address(RVA = "0x4B841F0", Offset = "0x4B82BF0", VA = "0x184B841F0")]
    private static Material CreateMaterial(Shader shader, int id, string meshName, int lod, string role)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001372 token=0x6001372 RVA=0x4B841F0");
    }
}
