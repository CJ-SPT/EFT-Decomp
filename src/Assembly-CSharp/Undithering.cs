// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000E61")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Undithering")]
public class Undithering : MonoBehaviour
{
    [Token(Token = "0x400585B")]
    [FieldOffset(Offset = "0x20")]
    public Shader shader;

    [Token(Token = "0x400585C")]
    [FieldOffset(Offset = "0x28")]
    public bool useTriangleBlit;

    [Token(Token = "0x400585D")]
    [FieldOffset(Offset = "0x29")]
    [SerializeField]
    private bool _distortion;

    [Token(Token = "0x400585E")]
    [FieldOffset(Offset = "0x2A")]
    private bool _scatter;

    [Token(Token = "0x400585F")]
    [FieldOffset(Offset = "0x30")]
    private Material _material;

    [Token(Token = "0x4005860")]
    [FieldOffset(Offset = "0x38")]
    private MaterialPropertyBlock _materialProperty;

    [Token(Token = "0x4005861")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _distortionID;

    [Token(Token = "0x4005862")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _scatterID;

    [Token(Token = "0x4005863")]
    [FieldOffset(Offset = "0x40")]
    private CommandBuffer _cmdBuf;

    [Token(Token = "0x17000F04")]
    private CommandBuffer CmdBuf
    {
        [Token(Token = "0x60061A2")]
        [Address(RVA = "0x2037F80", Offset = "0x2036980", VA = "0x182037F80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061A2 token=0x60061A2 RVA=0x2037F80"); }
    }

    [Token(Token = "0x17000F05")]
    private Material Material
    {
        [Token(Token = "0x60061A6")]
        [Address(RVA = "0x2038780", Offset = "0x2037180", VA = "0x182038780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061A6 token=0x60061A6 RVA=0x2038780"); }
    }

    [Token(Token = "0x60061A3")]
    [Address(RVA = "0x20380A0", Offset = "0x2036AA0", VA = "0x1820380A0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061A3 token=0x60061A3 RVA=0x20380A0");
    }

    [Token(Token = "0x60061A4")]
    [Address(RVA = "0x20382C0", Offset = "0x2036CC0", VA = "0x1820382C0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061A4 token=0x60061A4 RVA=0x20382C0");
    }

    [Token(Token = "0x60061A5")]
    [Address(RVA = "0x2038450", Offset = "0x2036E50", VA = "0x182038450")]
    [ImageEffectOpaque]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061A5 token=0x60061A5 RVA=0x2038450");
    }

    [Token(Token = "0x60061A7")]
    [Address(RVA = "0x122C830", Offset = "0x122B230", VA = "0x18122C830")]
    public Undithering()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061A7 token=0x60061A7 RVA=0x122C830");
    }

    [Token(Token = "0x60061A8")]
    [Address(RVA = "0x20388F0", Offset = "0x20372F0", VA = "0x1820388F0")]
    static Undithering()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061A8 token=0x60061A8 RVA=0x20388F0");
    }
}
