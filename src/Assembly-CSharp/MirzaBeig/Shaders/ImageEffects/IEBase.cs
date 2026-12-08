// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace MirzaBeig.Shaders.ImageEffects;

[Serializable]
[Token(Token = "0x2001384")]
[ExecuteInEditMode]
public class IEBase : MonoBehaviour
{
    [Token(Token = "0x40077A0")]
    [FieldOffset(Offset = "0x20")]
    private Material _material;

    [Token(Token = "0x40077A1")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Shader shader__BackingField;

    [Token(Token = "0x40077A2")]
    [FieldOffset(Offset = "0x30")]
    private Camera _camera;

    [Token(Token = "0x170012C3")]
    protected Material material
    {
        [Token(Token = "0x6007E72")]
        [Address(RVA = "0x2307C90", Offset = "0x2306690", VA = "0x182307C90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E72 token=0x6007E72 RVA=0x2307C90"); }
    }

    [Token(Token = "0x170012C4")]
    protected Shader shader
    {
        [Token(Token = "0x6007E73")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007E73 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.shader__BackingField;
        }
        [Token(Token = "0x6007E74")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E74 token=0x6007E74 RVA=0x7246B0"); }
    }

    [Token(Token = "0x170012C5")]
    protected Camera camera
    {
        [Token(Token = "0x6007E75")]
        [Address(RVA = "0x2307E10", Offset = "0x2306810", VA = "0x182307E10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E75 token=0x6007E75 RVA=0x2307E10"); }
    }

    [Token(Token = "0x6007E76")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E76 token=0x6007E76 RVA=0x6C2000");
    }

    [Token(Token = "0x6007E77")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E77 token=0x6007E77 RVA=0x6C2000");
    }

    [Token(Token = "0x6007E78")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E78 token=0x6007E78 RVA=0x6C2000");
    }

    [Token(Token = "0x6007E79")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E79 token=0x6007E79 RVA=0x6C2000");
    }

    [Token(Token = "0x6007E7A")]
    [Address(RVA = "0x2307F50", Offset = "0x2306950", VA = "0x182307F50")]
    protected void blit(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E7A token=0x6007E7A RVA=0x2307F50");
    }

    [Token(Token = "0x6007E7B")]
    [Address(RVA = "0x2307FD0", Offset = "0x23069D0", VA = "0x182307FD0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E7B token=0x6007E7B RVA=0x2307FD0");
    }

    [Token(Token = "0x6007E7C")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public IEBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E7C token=0x6007E7C RVA=0x6C3700");
    }
}
