// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.GlobalFogStructure;

[Token(Token = "0x2000285")]
public class GlobalFogRenderer : IFeatureRenderer
{
    [Token(Token = "0x4001119")]
    private const int DISTANCE_HEIGHT_MODE = 0;

    [Token(Token = "0x400111A")]
    private const int DISTANCE_ONLY_MODE = 1;

    [Token(Token = "0x400111B")]
    private const int HEIGHT_ONLY_MODE = 2;

    [Token(Token = "0x400111C")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int FrustumCornersWsId;

    [Token(Token = "0x400111D")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int CameraWsId;

    [Token(Token = "0x400111E")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int HeightParamsId;

    [Token(Token = "0x400111F")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int DistanceParamsId;

    [Token(Token = "0x4001120")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int SceneFogParamsId;

    [Token(Token = "0x4001121")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int SceneFogModeId;

    [Token(Token = "0x4001122")]
    [FieldOffset(Offset = "0x10")]
    private readonly FeatureContext _context;

    [Token(Token = "0x4001123")]
    [FieldOffset(Offset = "0x18")]
    private readonly GlobalFog _feature;

    [Token(Token = "0x4001124")]
    [FieldOffset(Offset = "0x20")]
    private readonly CommandBuffer _commandBuffer;

    [Token(Token = "0x4001125")]
    [FieldOffset(Offset = "0x28")]
    private readonly Material _material;

    [Token(Token = "0x170006B9")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x60010F8")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010F8 token=0x60010F8 RVA=0xB5B000"); }
    }

    [Token(Token = "0x60010F9")]
    [Address(RVA = "0x4B5E410", Offset = "0x4B5CE10", VA = "0x184B5E410")]
    public GlobalFogRenderer(FeatureContext context, GlobalFog feature)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010F9 token=0x60010F9 RVA=0x4B5E410");
    }

    [Token(Token = "0x60010FA")]
    [Address(RVA = "0x4B5E6C0", Offset = "0x4B5D0C0", VA = "0x184B5E6C0", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010FA token=0x60010FA RVA=0x4B5E6C0");
    }

    [Token(Token = "0x60010FB")]
    [Address(RVA = "0x4B5E760", Offset = "0x4B5D160", VA = "0x184B5E760", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010FB token=0x60010FB RVA=0x4B5E760");
    }

    [Token(Token = "0x60010FC")]
    [Address(RVA = "0x4B5EBD0", Offset = "0x4B5D5D0", VA = "0x184B5EBD0")]
    private int GetPass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010FC token=0x60010FC RVA=0x4B5EBD0");
    }

    [Token(Token = "0x60010FD")]
    [Address(RVA = "0x4B5EC30", Offset = "0x4B5D630", VA = "0x184B5EC30")]
    private Matrix4x4 CalculateFrustumCorners()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010FD token=0x60010FD RVA=0x4B5EC30");
    }

    [Token(Token = "0x60010FE")]
    [Address(RVA = "0x4B5F590", Offset = "0x4B5DF90", VA = "0x184B5F590")]
    private void SetupMaterialProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010FE token=0x60010FE RVA=0x4B5F590");
    }

    [Token(Token = "0x60010FF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010FF token=0x60010FF RVA=0x6C2000");
    }

    [Token(Token = "0x6001100")]
    [Address(RVA = "0x4B5FBC0", Offset = "0x4B5E5C0", VA = "0x184B5FBC0")]
    static GlobalFogRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001100 token=0x6001100 RVA=0x4B5FBC0");
    }
}
