// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000A08")]
public static class RendererExtensions
{
    [Token(Token = "0x2000A09")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass4_0
    {
        [Token(Token = "0x4003C53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Bounds bounds;

        [Token(Token = "0x60047C9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047C9 token=0x60047C9 RVA=0x6C2000");
        }

        [Token(Token = "0x60047CA")]
        [Address(RVA = "0x1DCB2A0", Offset = "0x1DC9CA0", VA = "0x181DCB2A0")]
        internal bool _003CIsFullyVisibleByCamera_003Eb__0(Plane plane)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047CA token=0x60047CA RVA=0x1DCB2A0");
        }
    }

    [Token(Token = "0x4003C50")]
    private const int Z_POSITION = -3;

    [Token(Token = "0x4003C51")]
    private const float STEP = 0.15f;

    [Token(Token = "0x4003C52")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<string, Vector3> _cachedPositions;

    [Token(Token = "0x60047BF")]
    [Address(RVA = "0x1DC9670", Offset = "0x1DC8070", VA = "0x181DC9670")]
    public static bool IsVisibleFrom(this Renderer renderer, Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047BF token=0x60047BF RVA=0x1DC9670");
    }

    [Token(Token = "0x60047C0")]
    [Address(RVA = "0x1DC98B0", Offset = "0x1DC82B0", VA = "0x181DC98B0")]
    public static bool IsFullyVisibleByCamera(this Camera camera, Bounds bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047C0 token=0x60047C0 RVA=0x1DC98B0");
    }

    [Token(Token = "0x60047C1")]
    [Address(RVA = "0x1DC9A40", Offset = "0x1DC8440", VA = "0x181DC9A40")]
    public static void ClearTexture(this RenderTexture tex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047C1 token=0x60047C1 RVA=0x1DC9A40");
    }

    [Token(Token = "0x60047C2")]
    [Address(RVA = "0x1DC9B80", Offset = "0x1DC8580", VA = "0x181DC9B80")]
    public static void PlaceInClosestPosition(
        this Camera camera,
        Bounds bounds,
        string itemTemplateId,
        [Optional] ClampValue<float>? clampPosition
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047C2 token=0x60047C2 RVA=0x1DC9B80");
    }

    [Token(Token = "0x60047C3")]
    [Address(RVA = "0x1DCA250", Offset = "0x1DC8C50", VA = "0x181DCA250")]
    private static IEnumerable<Vector3> GetAllBoundsPoints(Bounds bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047C3 token=0x60047C3 RVA=0x1DCA250");
    }

    [Token(Token = "0x60047C4")]
    [Address(RVA = "0x1DCA720", Offset = "0x1DC9120", VA = "0x181DCA720")]
    public static bool ContainsPointConsiderCenter(this BoxCollider box, Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047C4 token=0x60047C4 RVA=0x1DCA720");
    }

    [Token(Token = "0x60047C5")]
    [Address(RVA = "0x1DCAAE0", Offset = "0x1DC94E0", VA = "0x181DCAAE0")]
    public static bool ContainsPoint(this BoxCollider box, Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047C5 token=0x60047C5 RVA=0x1DCAAE0");
    }

    [Token(Token = "0x60047C6")]
    [Address(RVA = "0x1DCADF0", Offset = "0x1DC97F0", VA = "0x181DCADF0")]
    public static void BlitOrCopy(RenderTexture scr, RenderTexture dst)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047C6 token=0x60047C6 RVA=0x1DCADF0");
    }

    [Token(Token = "0x60047C7")]
    [Address(RVA = "0x1DCAF20", Offset = "0x1DC9920", VA = "0x181DCAF20")]
    public static void BlitOrCopy(CommandBuffer cmdBuf, RenderTexture scr, RenderTexture dst)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047C7 token=0x60047C7 RVA=0x1DCAF20");
    }

    [Token(Token = "0x60047C8")]
    [Address(RVA = "0x1DCB1C0", Offset = "0x1DC9BC0", VA = "0x181DCB1C0")]
    static RendererExtensions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047C8 token=0x60047C8 RVA=0x1DCB1C0");
    }
}
