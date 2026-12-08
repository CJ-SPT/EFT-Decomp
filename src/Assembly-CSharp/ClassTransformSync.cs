// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using JsonType;

[Serializable]
[Token(Token = "0x2000787")]
[GenerateBinarySerialization]
public class ClassTransformSync
{
    [Token(Token = "0x4002C7E")]
    [FieldOffset(Offset = "0x10")]
    public ClassVector3 Position;

    [Token(Token = "0x4002C7F")]
    [FieldOffset(Offset = "0x18")]
    public ClassQuaternion Rotation;

    [Token(Token = "0x6003636")]
    [Address(RVA = "0x1C45960", Offset = "0x1C44360", VA = "0x181C45960")]
    public TransformSync ToUnity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003636 token=0x6003636 RVA=0x1C45960");
    }

    [Token(Token = "0x6003637")]
    [Address(RVA = "0x1C459C0", Offset = "0x1C443C0", VA = "0x181C459C0")]
    public static ClassTransformSync FromUnity(TransformSync transformSync)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003637 token=0x6003637 RVA=0x1C459C0");
    }

    [Token(Token = "0x6003638")]
    [Address(RVA = "0x1C45BB0", Offset = "0x1C445B0", VA = "0x181C45BB0")]
    public static TransformSync[] ToUnity(ClassTransformSync[] syncs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003638 token=0x6003638 RVA=0x1C45BB0");
    }

    [Token(Token = "0x6003639")]
    [Address(RVA = "0x1C45CC0", Offset = "0x1C446C0", VA = "0x181C45CC0")]
    public static ClassTransformSync[] FromUnity(TransformSync[] syncs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003639 token=0x6003639 RVA=0x1C45CC0");
    }

    [Token(Token = "0x600363A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ClassTransformSync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600363A token=0x600363A RVA=0x6C2000");
    }
}
