// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Visual;

[Token(Token = "0x20022D4")]
public class Dress : MonoBehaviour, IDress
{
    [Token(Token = "0x400C811")]
    [FieldOffset(Offset = "0x20")]
    public EDecalTextureType DecalTextureType;

    [Token(Token = "0x400C812")]
    [FieldOffset(Offset = "0x28")]
    protected PlayerBody PlayerBody;

    [Token(Token = "0x400C813")]
    [FieldOffset(Offset = "0x30")]
    protected readonly CompositeDisposable CompositeDisposable;

    [Token(Token = "0x400C814")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    protected Renderer[] Renderers;

    [Token(Token = "0x600DF07")]
    [Address(RVA = "0xC5A9A0", Offset = "0xC593A0", VA = "0x180C5A9A0", Slot = "6")]
    public virtual void Init(PlayerBody playerBody)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF07 token=0x600DF07 RVA=0xC5A9A0");
    }

    [Token(Token = "0x600DF08")]
    [Address(RVA = "0xC5AD00", Offset = "0xC59700", VA = "0x180C5AD00")]
    public void Skin(Transform playerTransform, Transform meshTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF08 token=0x600DF08 RVA=0xC5AD00");
    }

    [Token(Token = "0x600DF09")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public virtual void Init(Item item, bool isAnimated)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF09 token=0x600DF09 RVA=0x6C2000");
    }

    [Token(Token = "0x600DF0A")]
    [Address(RVA = "0xC5AF40", Offset = "0xC59940", VA = "0x180C5AF40", Slot = "8")]
    public virtual void Deinit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF0A token=0x600DF0A RVA=0xC5AF40");
    }

    [Token(Token = "0x600DF0B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    protected virtual void OnSkin(Transform playerTransform, Transform meshTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF0B token=0x600DF0B RVA=0x6C2000");
    }

    [Token(Token = "0x600DF0C")]
    [Address(RVA = "0xC5AF60", Offset = "0xC59960", VA = "0x180C5AF60", Slot = "10")]
    public virtual void Unskin()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF0C token=0x600DF0C RVA=0xC5AF60");
    }

    [Token(Token = "0x600DF0D")]
    [Address(RVA = "0xC5AFE0", Offset = "0xC599E0", VA = "0x180C5AFE0")]
    public BodyRenderer GetBodyRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF0D token=0x600DF0D RVA=0xC5AFE0");
    }

    [Token(Token = "0x600DF0E")]
    [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "11")]
    protected virtual IEnumerable<Renderer> GetRenderers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF0E token=0x600DF0E RVA=0x72C150");
    }

    [Token(Token = "0x600DF0F")]
    [Address(RVA = "0xC5B050", Offset = "0xC59A50", VA = "0x180C5B050", Slot = "12")]
    protected virtual void AdjustShadowMode(EPointOfView pointOfView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF0F token=0x600DF0F RVA=0xC5B050");
    }

    [Token(Token = "0x600DF10")]
    [Address(RVA = "0xC5B260", Offset = "0xC59C60", VA = "0x180C5B260")]
    public Dress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF10 token=0x600DF10 RVA=0xC5B260");
    }
}
