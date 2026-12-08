// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.WboitSmokeStructure;

[Token(Token = "0x20000F1")]
public sealed class WboitObject : IDisposable
{
    [Token(Token = "0x4000723")]
    private const string GAME_OBJECT_NAME = "Composition Quad";

    [Token(Token = "0x4000724")]
    private const float MIN_BOUNDS_SIZE = 0.01f;

    [Token(Token = "0x4000725")]
    [FieldOffset(Offset = "0x0")]
    private static Mesh _sharedQuadMesh;

    [Token(Token = "0x4000726")]
    [FieldOffset(Offset = "0x10")]
    private readonly WboitSmokeSettings _settings;

    [Token(Token = "0x4000727")]
    [FieldOffset(Offset = "0x18")]
    private readonly MaterialPropertyBlock _propertyBlock;

    [Token(Token = "0x4000728")]
    [FieldOffset(Offset = "0x20")]
    private GameObject _gameObject;

    [Token(Token = "0x4000729")]
    [FieldOffset(Offset = "0x28")]
    private MeshRenderer _renderer;

    [Token(Token = "0x400072A")]
    [FieldOffset(Offset = "0x30")]
    private Bounds _localBounds;

    [Token(Token = "0x400072B")]
    [FieldOffset(Offset = "0x48")]
    private bool _isDisposed;

    [Token(Token = "0x6000658")]
    [Address(RVA = "0x4AB7B20", Offset = "0x4AB6520", VA = "0x184AB7B20")]
    public WboitObject(WboitSmokeSettings settings, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000658 token=0x6000658 RVA=0x4AB7B20");
    }

    [Token(Token = "0x6000659")]
    [Address(RVA = "0x4AB7CA0", Offset = "0x4AB66A0", VA = "0x184AB7CA0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000659 token=0x6000659 RVA=0x4AB7CA0");
    }

    [Token(Token = "0x600065A")]
    [Address(RVA = "0x4AB7D10", Offset = "0x4AB6710", VA = "0x184AB7D10")]
    public void SetVisible(bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600065A token=0x600065A RVA=0x4AB7D10");
    }

    [Token(Token = "0x600065B")]
    [Address(RVA = "0x4AB7E10", Offset = "0x4AB6810", VA = "0x184AB7E10")]
    public void ResetBounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600065B token=0x600065B RVA=0x4AB7E10");
    }

    [Token(Token = "0x600065C")]
    [Address(RVA = "0x4AB8080", Offset = "0x4AB6A80", VA = "0x184AB8080")]
    public void UpdateBounds(Bounds localBounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600065C token=0x600065C RVA=0x4AB8080");
    }

    [Token(Token = "0x600065D")]
    [Address(RVA = "0x4AB8340", Offset = "0x4AB6D40", VA = "0x184AB8340")]
    public void ApplyContext(WboitTargetHandler targetHandler, float totalAlpha)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600065D token=0x600065D RVA=0x4AB8340");
    }

    [Token(Token = "0x600065E")]
    [Address(RVA = "0x4AB8820", Offset = "0x4AB7220", VA = "0x184AB8820")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600065E token=0x600065E RVA=0x4AB8820");
    }

    [Token(Token = "0x600065F")]
    [Address(RVA = "0x4AB8AD0", Offset = "0x4AB74D0", VA = "0x184AB8AD0")]
    private void CreateObject(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600065F token=0x600065F RVA=0x4AB8AD0");
    }

    [Token(Token = "0x6000660")]
    [Address(RVA = "0xBEBC80", Offset = "0xBEA680", VA = "0x180BEBC80")]
    private static Bounds ExpandSmallBounds(Bounds bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000660 token=0x6000660 RVA=0xBEBC80");
    }

    [Token(Token = "0x6000661")]
    [Address(RVA = "0x4AB9150", Offset = "0x4AB7B50", VA = "0x184AB9150")]
    private static Mesh GetSharedQuadMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000661 token=0x6000661 RVA=0x4AB9150");
    }
}
