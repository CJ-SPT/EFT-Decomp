// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.WboitSmoke;

[Token(Token = "0x200221B")]
internal sealed class ParticleCompositeObject : IDisposable
{
    [Token(Token = "0x400C422")]
    private const string GAME_OBJECT_NAME = "Composition Quad";

    [Token(Token = "0x400C423")]
    private const float MIN_BOUNDS_SIZE = 0.01f;

    [Token(Token = "0x400C424")]
    [FieldOffset(Offset = "0x0")]
    private static Mesh _sharedQuadMesh;

    [Token(Token = "0x400C425")]
    [FieldOffset(Offset = "0x10")]
    private readonly GameObject _gameObject;

    [Token(Token = "0x400C426")]
    [FieldOffset(Offset = "0x18")]
    private readonly MeshRenderer _renderer;

    [Token(Token = "0x400C427")]
    [FieldOffset(Offset = "0x20")]
    private bool _isDisposed;

    [Token(Token = "0x400C428")]
    [FieldOffset(Offset = "0x24")]
    private Bounds _localBounds;

    [Token(Token = "0x17001F6C")]
    public Bounds LocalBounds
    {
        [Token(Token = "0x600DBA6")]
        [Address(RVA = "0xBEAF10", Offset = "0xBE9910", VA = "0x180BEAF10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBA6 token=0x600DBA6 RVA=0xBEAF10"); }
    }

    [Token(Token = "0x17001F6D")]
    public MeshRenderer Renderer
    {
        [Token(Token = "0x600DBA7")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600DBA7 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._renderer;
        }
    }

    [Token(Token = "0x600DBA8")]
    [Address(RVA = "0xBEAF30", Offset = "0xBE9930", VA = "0x180BEAF30")]
    public ParticleCompositeObject(Material material, Vector3 position, out ParticleCompositeBinder binder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBA8 token=0x600DBA8 RVA=0xBEAF30");
    }

    [Token(Token = "0x600DBA9")]
    [Address(RVA = "0xBEB620", Offset = "0xBEA020", VA = "0x180BEB620", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBA9 token=0x600DBA9 RVA=0xBEB620");
    }

    [Token(Token = "0x600DBAA")]
    [Address(RVA = "0xBEB650", Offset = "0xBEA050", VA = "0x180BEB650")]
    public void SetVisible(bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBAA token=0x600DBAA RVA=0xBEB650");
    }

    [Token(Token = "0x600DBAB")]
    [Address(RVA = "0xBEB750", Offset = "0xBEA150", VA = "0x180BEB750")]
    public void ResetBounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBAB token=0x600DBAB RVA=0xBEB750");
    }

    [Token(Token = "0x600DBAC")]
    [Address(RVA = "0xBEB9C0", Offset = "0xBEA3C0", VA = "0x180BEB9C0")]
    public void UpdateBounds(Bounds localBounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBAC token=0x600DBAC RVA=0xBEB9C0");
    }

    [Token(Token = "0x600DBAD")]
    [Address(RVA = "0xBEBC80", Offset = "0xBEA680", VA = "0x180BEBC80")]
    private static Bounds ExpandSmallBounds(Bounds bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBAD token=0x600DBAD RVA=0xBEBC80");
    }

    [Token(Token = "0x600DBAE")]
    [Address(RVA = "0xBEBD80", Offset = "0xBEA780", VA = "0x180BEBD80")]
    private static Mesh GetSharedQuadMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBAE token=0x600DBAE RVA=0xBEBD80");
    }
}
