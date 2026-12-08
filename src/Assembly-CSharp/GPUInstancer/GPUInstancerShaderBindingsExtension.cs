// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x2001342")]
public interface GPUInstancerShaderBindingsExtension
{
    [Token(Token = "0x6007CB7")]
    Shader GetInstancedShader(List<ShaderInstance> shaderInstances, string shaderName);

    [Token(Token = "0x6007CB8")]
    Material GetInstancedMaterial(List<ShaderInstance> shaderInstances, Material originalMaterial);

    [Token(Token = "0x6007CB9")]
    bool ClearEmptyShaderInstances(List<ShaderInstance> shaderInstances);

    [Token(Token = "0x6007CBA")]
    bool IsShadersInstancedVersionExists(List<ShaderInstance> shaderInstances, string shaderName);

    [Token(Token = "0x6007CBB")]
    string GetExtensionCode();
}
