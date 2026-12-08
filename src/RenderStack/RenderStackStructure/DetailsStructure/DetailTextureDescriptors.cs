// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core.Collections;
using UnityEngine;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x2000313")]
internal readonly struct DetailTextureDescriptors : IEquatable<DetailTextureDescriptors>
{
    [Token(Token = "0x4001484")]
    [FieldOffset(Offset = "0x0")]
    public readonly Texture2DDescriptor Main;

    [Token(Token = "0x4001485")]
    [FieldOffset(Offset = "0x14")]
    public readonly Texture2DDescriptor Normal;

    [Token(Token = "0x170007E0")]
    public bool HasNormal
    {
        [Token(Token = "0x60014AA")]
        [Address(RVA = "0x4B9F860", Offset = "0x4B9E260", VA = "0x184B9F860")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014AA token=0x60014AA RVA=0x4B9F860"); }
    }

    [Token(Token = "0x60014A9")]
    [Address(RVA = "0x3BAE340", Offset = "0x3BACD40", VA = "0x183BAE340")]
    private DetailTextureDescriptors(Texture2DDescriptor main, Texture2DDescriptor normal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014A9 token=0x60014A9 RVA=0x3BAE340");
    }

    [Token(Token = "0x60014AB")]
    [Address(RVA = "0x4B9F8C0", Offset = "0x4B9E2C0", VA = "0x184B9F8C0")]
    public static DetailTextureDescriptors From(Texture2D main, Texture2D normal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014AB token=0x60014AB RVA=0x4B9F8C0");
    }

    [Token(Token = "0x60014AC")]
    [Address(RVA = "0x4B9FBD0", Offset = "0x4B9E5D0", VA = "0x184B9FBD0", Slot = "4")]
    public bool Equals(DetailTextureDescriptors other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014AC token=0x60014AC RVA=0x4B9FBD0");
    }

    [Token(Token = "0x60014AD")]
    [Address(RVA = "0x4B9FD30", Offset = "0x4B9E730", VA = "0x184B9FD30", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014AD token=0x60014AD RVA=0x4B9FD30");
    }

    [Token(Token = "0x60014AE")]
    [Address(RVA = "0x4B9FDE0", Offset = "0x4B9E7E0", VA = "0x184B9FDE0", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014AE token=0x60014AE RVA=0x4B9FDE0");
    }
}
