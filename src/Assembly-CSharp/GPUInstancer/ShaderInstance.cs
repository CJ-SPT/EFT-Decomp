// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Serializable]
[Token(Token = "0x2001341")]
public class ShaderInstance
{
    [Token(Token = "0x400763B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public string name;

    [Token(Token = "0x400763C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public Shader instancedShader;

    [Token(Token = "0x400763D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public string modifiedDate;

    [Token(Token = "0x400763E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public bool isOriginalInstanced;

    [Token(Token = "0x400763F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public string extensionCode;

    [Token(Token = "0x6007CB5")]
    [Address(RVA = "0x22A59B0", Offset = "0x22A43B0", VA = "0x1822A59B0")]
    public ShaderInstance(string name, Shader instancedShader, bool isOriginalInstanced, [Optional] string extensionCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CB5 token=0x6007CB5 RVA=0x22A59B0");
    }

    [Token(Token = "0x6007CB6")]
    [Address(RVA = "0x22A5C90", Offset = "0x22A4690", VA = "0x1822A5C90", Slot = "4")]
    public virtual void Regenerate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CB6 token=0x6007CB6 RVA=0x22A5C90");
    }
}
