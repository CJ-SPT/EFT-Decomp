// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.CameraControl;
using Il2CppDummyDll;
using RenderStackStructure.CrosshairFeatureStructure;
using UnityEngine;

[Token(Token = "0x2000A57")]
public class CrosshairOpticController : ICrosshairOpticController
{
    [Token(Token = "0x4003D10")]
    [FieldOffset(Offset = "0x10")]
    private readonly SkinnedMeshRenderer _renderer;

    [Token(Token = "0x4003D11")]
    [FieldOffset(Offset = "0x18")]
    private ICrosshairFeature _feature;

    [Token(Token = "0x17000B71")]
    public bool IsEnabled
    {
        [Token(Token = "0x6004941")]
        [Address(RVA = "0x1DD6970", Offset = "0x1DD5370", VA = "0x181DD6970", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004941 token=0x6004941 RVA=0x1DD6970"); }
    }

    [Token(Token = "0x17000B72")]
    public SkinnedMeshRenderer Renderer
    {
        [Token(Token = "0x6004942")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "5")]
        get
        {
            // Reimplemented token=0x06004942 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._renderer;
        }
    }

    [Token(Token = "0x6004943")]
    [Address(RVA = "0x1DD69C0", Offset = "0x1DD53C0", VA = "0x181DD69C0")]
    public CrosshairOpticController(SkinnedMeshRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004943 token=0x6004943 RVA=0x1DD69C0");
    }

    [Token(Token = "0x6004944")]
    [Address(RVA = "0x1DD6B60", Offset = "0x1DD5560", VA = "0x181DD6B60")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004944 token=0x6004944 RVA=0x1DD6B60");
    }

    [Token(Token = "0x6004945")]
    [Address(RVA = "0x1DD6CC0", Offset = "0x1DD56C0", VA = "0x181DD6CC0", Slot = "6")]
    public void SetCrosshair(OpticSight opticSight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004945 token=0x6004945 RVA=0x1DD6CC0");
    }

    [Token(Token = "0x6004946")]
    [Address(RVA = "0x1DD7060", Offset = "0x1DD5A60", VA = "0x181DD7060", Slot = "8")]
    public void SetBlendShapeWeight(int index, float to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004946 token=0x6004946 RVA=0x1DD7060");
    }

    [Token(Token = "0x6004947")]
    [Address(RVA = "0x1DD7080", Offset = "0x1DD5A80", VA = "0x181DD7080", Slot = "7")]
    public void UpdateTransform(Vector3 position, Vector3 rotation, float scale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004947 token=0x6004947 RVA=0x1DD7080");
    }
}
