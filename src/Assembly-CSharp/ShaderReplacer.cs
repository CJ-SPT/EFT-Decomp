// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000C09")]
public class ShaderReplacer : IShaderReplacer
{
    [Token(Token = "0x2000C0A")]
    private struct MaterialPath
    {
        [Token(Token = "0x40047FC")]
        [FieldOffset(Offset = "0x0")]
        public Renderer Renderer;

        [Token(Token = "0x40047FD")]
        [FieldOffset(Offset = "0x8")]
        public int MaterialIndex;

        [Token(Token = "0x40047FE")]
        [FieldOffset(Offset = "0x10")]
        public Shader OriginalShader;
    }

    [Serializable]
    [Token(Token = "0x2000C0B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40047FF")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4004800")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Renderer, bool> _003C_003E9__2_0;

        [Token(Token = "0x6005511")]
        [Address(RVA = "0x1ED9020", Offset = "0x1ED7A20", VA = "0x181ED9020")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005511 token=0x6005511 RVA=0x1ED9020");
        }

        [Token(Token = "0x6005512")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005512 token=0x6005512 RVA=0x6C2000");
        }

        [Token(Token = "0x6005513")]
        [Address(RVA = "0x7E4870", Offset = "0x7E3270", VA = "0x1807E4870")]
        internal bool _003CReplace_003Eb__2_0(Renderer renderer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005513 token=0x6005513 RVA=0x7E4870");
        }
    }

    [Token(Token = "0x40047FB")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<MaterialPath> _replacedShaders;

    [Token(Token = "0x600550E")]
    [Address(RVA = "0x1ED83F0", Offset = "0x1ED6DF0", VA = "0x181ED83F0", Slot = "4")]
    public void Replace(GameObject model)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600550E token=0x600550E RVA=0x1ED83F0");
    }

    [Token(Token = "0x600550F")]
    [Address(RVA = "0x1ED8CF0", Offset = "0x1ED76F0", VA = "0x181ED8CF0", Slot = "5")]
    public void Restore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600550F token=0x600550F RVA=0x1ED8CF0");
    }

    [Token(Token = "0x6005510")]
    [Address(RVA = "0x1ED8F60", Offset = "0x1ED7960", VA = "0x181ED8F60")]
    public ShaderReplacer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005510 token=0x6005510 RVA=0x1ED8F60");
    }
}
