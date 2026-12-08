// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D39")]
public class SpecialBlur : MonoBehaviour
{
    [Token(Token = "0x4004E7F")]
    [FieldOffset(Offset = "0x20")]
    public Shader Shader;

    [Token(Token = "0x4004E80")]
    [FieldOffset(Offset = "0x28")]
    public RenderTexture From;

    [Token(Token = "0x4004E81")]
    [FieldOffset(Offset = "0x30")]
    public RenderTexture To;

    [Token(Token = "0x4004E82")]
    [FieldOffset(Offset = "0x38")]
    public RectTransform Target;

    [Token(Token = "0x4004E83")]
    [FieldOffset(Offset = "0x40")]
    public int BlurIterations;

    [Token(Token = "0x4004E84")]
    [FieldOffset(Offset = "0x44")]
    public float Snrength;

    [Token(Token = "0x4004E85")]
    [FieldOffset(Offset = "0x48")]
    public float Aspect;

    [Token(Token = "0x4004E86")]
    [FieldOffset(Offset = "0x50")]
    private Material _material;

    [Token(Token = "0x4004E87")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _offsets;

    [Token(Token = "0x6005A5C")]
    [Address(RVA = "0x1F57500", Offset = "0x1F55F00", VA = "0x181F57500")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A5C token=0x6005A5C RVA=0x1F57500");
    }

    [Token(Token = "0x6005A5D")]
    [Address(RVA = "0x1F57500", Offset = "0x1F55F00", VA = "0x181F57500")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A5D token=0x6005A5D RVA=0x1F57500");
    }

    [Token(Token = "0x6005A5E")]
    [Address(RVA = "0x1F57570", Offset = "0x1F55F70", VA = "0x181F57570")]
    private Material GetMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A5E token=0x6005A5E RVA=0x1F57570");
    }

    [Token(Token = "0x6005A5F")]
    [Address(RVA = "0x1F576E0", Offset = "0x1F560E0", VA = "0x181F576E0")]
    private void CheckResizeForTarget(RenderTexture from, RenderTexture to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A5F token=0x6005A5F RVA=0x1F576E0");
    }

    [Token(Token = "0x6005A60")]
    [Address(RVA = "0x1F57A20", Offset = "0x1F56420", VA = "0x181F57A20")]
    private void MakeBlurTexture(RenderTexture from, RenderTexture to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A60 token=0x6005A60 RVA=0x1F57A20");
    }

    [Token(Token = "0x6005A61")]
    [Address(RVA = "0x1F58010", Offset = "0x1F56A10", VA = "0x181F58010")]
    public void OnPostRender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A61 token=0x6005A61 RVA=0x1F58010");
    }

    [Token(Token = "0x6005A62")]
    [Address(RVA = "0x1F58020", Offset = "0x1F56A20", VA = "0x181F58020")]
    public SpecialBlur()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A62 token=0x6005A62 RVA=0x1F58020");
    }

    [Token(Token = "0x6005A63")]
    [Address(RVA = "0x1F58080", Offset = "0x1F56A80", VA = "0x181F58080")]
    static SpecialBlur()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A63 token=0x6005A63 RVA=0x1F58080");
    }
}
