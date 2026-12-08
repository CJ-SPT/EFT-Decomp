// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x2000047")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class PostEffectsBase : MonoBehaviour
{
    [Token(Token = "0x4000222")]
    [FieldOffset(Offset = "0x20")]
    protected bool supportHDRTextures;

    [Token(Token = "0x4000223")]
    [FieldOffset(Offset = "0x21")]
    protected bool supportDX11;

    [Token(Token = "0x4000224")]
    [FieldOffset(Offset = "0x22")]
    protected bool isSupported;

    [Token(Token = "0x4000225")]
    [FieldOffset(Offset = "0x23")]
    private bool supportsRenderTextureFormatDepth;

    [Token(Token = "0x4000226")]
    [FieldOffset(Offset = "0x28")]
    protected SSAAPropagator _ssaaPropagator;

    [Token(Token = "0x600011A")]
    [Address(RVA = "0x6E9370", Offset = "0x6E7D70", VA = "0x1806E9370")]
    protected Material CreateMaterial(Shader s, Material m2Create)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600011A token=0x600011A RVA=0x6E9370");
    }

    [Token(Token = "0x600011B")]
    [Address(RVA = "0x6E9610", Offset = "0x6E8010", VA = "0x1806E9610")]
    protected bool CheckSupport()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600011B token=0x600011B RVA=0x6E9610");
    }

    [Token(Token = "0x600011C")]
    [Address(RVA = "0x6E9620", Offset = "0x6E8020", VA = "0x1806E9620", Slot = "4")]
    public virtual bool CheckResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600011C token=0x600011C RVA=0x6E9620");
    }

    [Token(Token = "0x600011D")]
    [Address(RVA = "0x6E96D0", Offset = "0x6E80D0", VA = "0x1806E96D0")]
    protected void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600011D token=0x600011D RVA=0x6E96D0");
    }

    [Token(Token = "0x600011E")]
    [Address(RVA = "0x6E97D0", Offset = "0x6E81D0", VA = "0x1806E97D0")]
    protected bool CheckSupport(bool needDepth)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600011E token=0x600011E RVA=0x6E97D0");
    }

    [Token(Token = "0x600011F")]
    [Address(RVA = "0x6E9910", Offset = "0x6E8310", VA = "0x1806E9910")]
    protected bool CheckSupport(bool needDepth, bool needHdr)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600011F token=0x600011F RVA=0x6E9910");
    }

    [Token(Token = "0x6000120")]
    [Address(RVA = "0x6C3770", Offset = "0x6C2170", VA = "0x1806C3770")]
    public bool Dx11Support()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000120 token=0x6000120 RVA=0x6C3770");
    }

    [Token(Token = "0x6000121")]
    [Address(RVA = "0x6E9970", Offset = "0x6E8370", VA = "0x1806E9970")]
    protected void ReportAutoDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000121 token=0x6000121 RVA=0x6E9970");
    }

    [Token(Token = "0x6000122")]
    [Address(RVA = "0x6E9A20", Offset = "0x6E8420", VA = "0x1806E9A20")]
    protected void NotSupported()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000122 token=0x6000122 RVA=0x6E9A20");
    }

    [Token(Token = "0x6000123")]
    [Address(RVA = "0x6E9A40", Offset = "0x6E8440", VA = "0x1806E9A40")]
    protected void DrawBorder(RenderTexture dest, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000123 token=0x6000123 RVA=0x6E9A40");
    }

    [Token(Token = "0x6000124")]
    [Address(RVA = "0x6EA400", Offset = "0x6E8E00", VA = "0x1806EA400")]
    public PostEffectsBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000124 token=0x6000124 RVA=0x6EA400");
    }
}
