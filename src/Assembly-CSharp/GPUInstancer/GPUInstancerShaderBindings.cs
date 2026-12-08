// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x200133E")]
public class GPUInstancerShaderBindings : ScriptableObject
{
    [Token(Token = "0x200133F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass5_0
    {
        [Token(Token = "0x4007639")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string extensionCode;

        [Token(Token = "0x6007CB1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass5_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CB1 token=0x6007CB1 RVA=0x6C2000");
        }

        [Token(Token = "0x6007CB2")]
        [Address(RVA = "0x22A5830", Offset = "0x22A4230", VA = "0x1822A5830")]
        internal bool _003CHasExtension_003Eb__0(GPUInstancerShaderBindingsExtension ex)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CB2 token=0x6007CB2 RVA=0x22A5830");
        }
    }

    [Token(Token = "0x2001340")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x400763A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public GPUInstancerShaderBindingsExtension extension;

        [Token(Token = "0x6007CB3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CB3 token=0x6007CB3 RVA=0x6C2000");
        }

        [Token(Token = "0x6007CB4")]
        [Address(RVA = "0x22A58E0", Offset = "0x22A42E0", VA = "0x1822A58E0")]
        internal bool _003CAddExtension_003Eb__0(GPUInstancerShaderBindingsExtension ex)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CB4 token=0x6007CB4 RVA=0x22A58E0");
        }
    }

    [Token(Token = "0x4007634")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public List<ShaderInstance> shaderInstances;

    [Token(Token = "0x4007635")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly List<string> _standardUnityShaders;

    [Token(Token = "0x4007636")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly List<string> _standardUnityShadersGPUI;

    [Token(Token = "0x4007637")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static readonly List<string> _extraGPUIShaders;

    [Token(Token = "0x4007638")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public List<GPUInstancerShaderBindingsExtension> shaderBindingsExtensions;

    [Token(Token = "0x6007CA6")]
    [Address(RVA = "0x22A3500", Offset = "0x22A1F00", VA = "0x1822A3500", Slot = "4")]
    public virtual bool HasExtension(string extensionCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CA6 token=0x6007CA6 RVA=0x22A3500");
    }

    [Token(Token = "0x6007CA7")]
    [Address(RVA = "0x22A3660", Offset = "0x22A2060", VA = "0x1822A3660", Slot = "5")]
    public virtual void AddExtension(GPUInstancerShaderBindingsExtension extension)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CA7 token=0x6007CA7 RVA=0x22A3660");
    }

    [Token(Token = "0x6007CA8")]
    [Address(RVA = "0x22A38D0", Offset = "0x22A22D0", VA = "0x1822A38D0", Slot = "6")]
    public virtual GPUInstancerShaderBindingsExtension GetExtension(string extensionCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CA8 token=0x6007CA8 RVA=0x22A38D0");
    }

    [Token(Token = "0x6007CA9")]
    [Address(RVA = "0x22A3B30", Offset = "0x22A2530", VA = "0x1822A3B30", Slot = "7")]
    public virtual Shader GetInstancedShader(string shaderName, [Optional] string extensionCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CA9 token=0x6007CA9 RVA=0x22A3B30");
    }

    [Token(Token = "0x6007CAA")]
    [Address(RVA = "0x22A41A0", Offset = "0x22A2BA0", VA = "0x1822A41A0", Slot = "8")]
    public virtual Material GetInstancedMaterial(Material originalMaterial, [Optional] string extensionCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CAA token=0x6007CAA RVA=0x22A41A0");
    }

    [Token(Token = "0x6007CAB")]
    [Address(RVA = "0x22A45A0", Offset = "0x22A2FA0", VA = "0x1822A45A0", Slot = "9")]
    public virtual void ResetShaderInstances()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CAB token=0x6007CAB RVA=0x22A45A0");
    }

    [Token(Token = "0x6007CAC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    public virtual void ClearEmptyShaderInstances()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CAC token=0x6007CAC RVA=0x6C2000");
    }

    [Token(Token = "0x6007CAD")]
    [Address(RVA = "0x22A46A0", Offset = "0x22A30A0", VA = "0x1822A46A0", Slot = "11")]
    public virtual void AddShaderInstance(
        string name,
        Shader instancedShader,
        [Optional] [DefaultParameterValue(false)] bool isOriginalInstanced,
        [Optional] string extensionCode
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CAD token=0x6007CAD RVA=0x22A46A0");
    }

    [Token(Token = "0x6007CAE")]
    [Address(RVA = "0x22A47A0", Offset = "0x22A31A0", VA = "0x1822A47A0", Slot = "12")]
    public virtual bool IsShadersInstancedVersionExists(string shaderName, [Optional] string extensionCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CAE token=0x6007CAE RVA=0x22A47A0");
    }

    [Token(Token = "0x6007CAF")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public GPUInstancerShaderBindings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CAF token=0x6007CAF RVA=0x9624C0");
    }

    [Token(Token = "0x6007CB0")]
    [Address(RVA = "0x22A4B40", Offset = "0x22A3540", VA = "0x1822A4B40")]
    static GPUInstancerShaderBindings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CB0 token=0x6007CB0 RVA=0x22A4B40");
    }
}
