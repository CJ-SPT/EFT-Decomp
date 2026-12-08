// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.WboitSmoke;

[Token(Token = "0x200221A")]
public sealed class ParticleCompositeBinder : MonoBehaviour
{
    [Token(Token = "0x400C41D")]
    [FieldOffset(Offset = "0x20")]
    private MeshRenderer _renderer;

    [Token(Token = "0x400C41E")]
    [FieldOffset(Offset = "0x28")]
    private IndirectParticlesProfile _profile;

    [Token(Token = "0x400C41F")]
    [FieldOffset(Offset = "0x30")]
    private Func<Camera, ParticleCameraContext> _contextResolver;

    [Token(Token = "0x400C420")]
    [FieldOffset(Offset = "0x38")]
    private Func<float> _alphaProvider;

    [Token(Token = "0x400C421")]
    [FieldOffset(Offset = "0x40")]
    private MaterialPropertyBlock _propertyBlock;

    [Token(Token = "0x600DB9F")]
    [Address(RVA = "0xBE9980", Offset = "0xBE8380", VA = "0x180BE9980")]
    internal void Initialize(
        MeshRenderer rend,
        IndirectParticlesProfile profile,
        Func<Camera, ParticleCameraContext> contextResolver,
        Func<float> alphaProvider
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB9F token=0x600DB9F RVA=0xBE9980");
    }

    [Token(Token = "0x600DBA0")]
    [Address(RVA = "0xBE9BD0", Offset = "0xBE85D0", VA = "0x180BE9BD0")]
    private void OnWillRenderObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBA0 token=0x600DBA0 RVA=0xBE9BD0");
    }

    [Token(Token = "0x600DBA1")]
    [Address(RVA = "0xBEA260", Offset = "0xBE8C60", VA = "0x180BEA260")]
    private bool TryGetContextForCurrentCamera(out ParticleCameraContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBA1 token=0x600DBA1 RVA=0xBEA260");
    }

    [Token(Token = "0x600DBA2")]
    [Address(RVA = "0xBEA540", Offset = "0xBE8F40", VA = "0x180BEA540")]
    private void ApplyContext(ParticleCameraContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBA2 token=0x600DBA2 RVA=0xBEA540");
    }

    [Token(Token = "0x600DBA3")]
    [Address(RVA = "0xBEABA0", Offset = "0xBE95A0", VA = "0x180BEABA0")]
    private void ApplyHiddenState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBA3 token=0x600DBA3 RVA=0xBEABA0");
    }

    [Token(Token = "0x600DBA4")]
    [Address(RVA = "0xBEAE20", Offset = "0xBE9820", VA = "0x180BEAE20")]
    private MaterialPropertyBlock GetPropertyBlock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBA4 token=0x600DBA4 RVA=0xBEAE20");
    }

    [Token(Token = "0x600DBA5")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ParticleCompositeBinder()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBA5 token=0x600DBA5 RVA=0x6C3700");
    }
}
