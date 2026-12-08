// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x200030F")]
internal readonly struct DetailDrawKey : IEquatable<DetailDrawKey>
{
    [Token(Token = "0x4001472")]
    [FieldOffset(Offset = "0x0")]
    public readonly int LodIndex;

    [Token(Token = "0x4001473")]
    [FieldOffset(Offset = "0x8")]
    public readonly Mesh Mesh;

    [Token(Token = "0x4001474")]
    [FieldOffset(Offset = "0x10")]
    public readonly Shader Shader;

    [Token(Token = "0x4001475")]
    [FieldOffset(Offset = "0x18")]
    public readonly Type Contract;

    [Token(Token = "0x4001476")]
    [FieldOffset(Offset = "0x20")]
    public readonly DetailTextureDescriptors Textures;

    [Token(Token = "0x60014A4")]
    [Address(RVA = "0x4B9F0E0", Offset = "0x4B9DAE0", VA = "0x184B9F0E0")]
    public DetailDrawKey(int lodIndex, Mesh mesh, Shader shader, Type contract, DetailTextureDescriptors textures)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014A4 token=0x60014A4 RVA=0x4B9F0E0");
    }

    [Token(Token = "0x60014A5")]
    [Address(RVA = "0x4B9F200", Offset = "0x4B9DC00", VA = "0x184B9F200", Slot = "4")]
    public bool Equals(DetailDrawKey other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014A5 token=0x60014A5 RVA=0x4B9F200");
    }

    [Token(Token = "0x60014A6")]
    [Address(RVA = "0x4B9F540", Offset = "0x4B9DF40", VA = "0x184B9F540", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014A6 token=0x60014A6 RVA=0x4B9F540");
    }

    [Token(Token = "0x60014A7")]
    [Address(RVA = "0x4B9F600", Offset = "0x4B9E000", VA = "0x184B9F600", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014A7 token=0x60014A7 RVA=0x4B9F600");
    }
}
