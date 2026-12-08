// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20000B4")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public abstract class TOD_ImageEffect : MonoBehaviour
{
    [Token(Token = "0x4000398")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _mainTex;

    [Token(Token = "0x4000399")]
    [FieldOffset(Offset = "0x20")]
    protected Camera cam;

    [Token(Token = "0x400039A")]
    [FieldOffset(Offset = "0x28")]
    private TOD_Sky _sky;

    [Token(Token = "0x400039B")]
    [FieldOffset(Offset = "0x30")]
    private bool _supportsRenderTextureFormatDepth;

    [Token(Token = "0x400039C")]
    [FieldOffset(Offset = "0x31")]
    private bool _supportsRenderTextureFormatARGBHalf;

    [Token(Token = "0x1700015F")]
    public TOD_Sky Sky
    {
        [Token(Token = "0x6000427")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000427 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._sky;
        }
        [Token(Token = "0x6000428")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000428 token=0x6000428 RVA=0x7246B0"); }
    }

    [Token(Token = "0x6000429")]
    [Address(RVA = "0x724710", Offset = "0x723110", VA = "0x180724710")]
    protected Material CreateMaterial(Shader shader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000429 token=0x6000429 RVA=0x724710");
    }

    [Token(Token = "0x600042A")]
    [Address(RVA = "0x724A10", Offset = "0x723410", VA = "0x180724A10")]
    protected void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600042A token=0x600042A RVA=0x724A10");
    }

    [Token(Token = "0x600042B")]
    [Address(RVA = "0x724CA0", Offset = "0x7236A0", VA = "0x180724CA0")]
    protected bool CheckSupport(bool needDepth = false, bool needHdr = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600042B token=0x600042B RVA=0x724CA0");
    }

    [Token(Token = "0x600042C")]
    [Address(RVA = "0x724F70", Offset = "0x723970", VA = "0x180724F70")]
    protected void DrawBorder(RenderTexture dest, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600042C token=0x600042C RVA=0x724F70");
    }

    [Token(Token = "0x600042D")]
    [Address(RVA = "0x725530", Offset = "0x723F30", VA = "0x180725530")]
    protected void CustomBlit(RenderTexture source, RenderTexture dest, Material fxMaterial, int passNr = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600042D token=0x600042D RVA=0x725530");
    }

    [Token(Token = "0x600042E")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    protected TOD_ImageEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600042E token=0x600042E RVA=0x6C3700");
    }

    [Token(Token = "0x600042F")]
    [Address(RVA = "0x725940", Offset = "0x724340", VA = "0x180725940")]
    static TOD_ImageEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600042F token=0x600042F RVA=0x725940");
    }
}
