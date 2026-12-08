// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D3B")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/ChromaticAberration")]
public class ChromaticAberration : MonoBehaviour
{
    [Token(Token = "0x4004E8C")]
    [FieldOffset(Offset = "0x20")]
    public float Shift;

    [Token(Token = "0x4004E8D")]
    [FieldOffset(Offset = "0x24")]
    public int Aniso;

    [Token(Token = "0x4004E8E")]
    [FieldOffset(Offset = "0x28")]
    public bool Simple;

    [Token(Token = "0x4004E8F")]
    [FieldOffset(Offset = "0x30")]
    public Shader shader;

    [Token(Token = "0x4004E90")]
    [FieldOffset(Offset = "0x38")]
    private Material _material;

    [Token(Token = "0x4004E91")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _shift;

    [Token(Token = "0x4004E92")]
    [FieldOffset(Offset = "0x40")]
    private SSAAPropagator _ssaaPropagator;

    [Token(Token = "0x17000D9B")]
    private Material material
    {
        [Token(Token = "0x6005A6B")]
        [Address(RVA = "0x1F59560", Offset = "0x1F57F60", VA = "0x181F59560")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A6B token=0x6005A6B RVA=0x1F59560"); }
    }

    [Token(Token = "0x6005A69")]
    [Address(RVA = "0x1F59390", Offset = "0x1F57D90", VA = "0x181F59390")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A69 token=0x6005A69 RVA=0x1F59390");
    }

    [Token(Token = "0x6005A6A")]
    [Address(RVA = "0x1F59420", Offset = "0x1F57E20", VA = "0x181F59420")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A6A token=0x6005A6A RVA=0x1F59420");
    }

    [Token(Token = "0x6005A6C")]
    [Address(RVA = "0x1F596D0", Offset = "0x1F580D0", VA = "0x181F596D0")]
    protected void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A6C token=0x6005A6C RVA=0x1F596D0");
    }

    [Token(Token = "0x6005A6D")]
    [Address(RVA = "0x1F59800", Offset = "0x1F58200", VA = "0x181F59800")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A6D token=0x6005A6D RVA=0x1F59800");
    }

    [Token(Token = "0x6005A6E")]
    [Address(RVA = "0x1F59C20", Offset = "0x1F58620", VA = "0x181F59C20")]
    public ChromaticAberration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A6E token=0x6005A6E RVA=0x1F59C20");
    }

    [Token(Token = "0x6005A6F")]
    [Address(RVA = "0x1F59C80", Offset = "0x1F58680", VA = "0x181F59C80")]
    static ChromaticAberration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A6F token=0x6005A6F RVA=0x1F59C80");
    }
}
