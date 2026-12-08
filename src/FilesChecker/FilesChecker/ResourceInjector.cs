// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.IO;
using Il2CppDummyDll;

namespace FilesChecker;

[Token(Token = "0x2000017")]
internal class ResourceInjector
{
    [Token(Token = "0x4000040")]
    [FieldOffset(Offset = "0x10")]
    private readonly byte[] _resourceSignature;

    [Token(Token = "0x6000045")]
    [Address(RVA = "0x287A5B0", Offset = "0x2878FB0", VA = "0x18287A5B0")]
    public void Read(Stream resourceOutStream, string filePath, string cipherKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000045 token=0x6000045 RVA=0x287A5B0");
    }

    [Token(Token = "0x6000046")]
    [Address(RVA = "0x287AD50", Offset = "0x2879750", VA = "0x18287AD50")]
    public void Write(Stream resourceStream, string filePath, string cipherKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000046 token=0x6000046 RVA=0x287AD50");
    }

    [Token(Token = "0x6000047")]
    [Address(RVA = "0x287B710", Offset = "0x287A110", VA = "0x18287B710")]
    private static byte[] GetHash(string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000047 token=0x6000047 RVA=0x287B710");
    }

    [Token(Token = "0x6000048")]
    [Address(RVA = "0x287B920", Offset = "0x287A320", VA = "0x18287B920")]
    private long FindSignatureOffset(Stream stream, byte[] signature)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000048 token=0x6000048 RVA=0x287B920");
    }

    [Token(Token = "0x6000049")]
    [Address(RVA = "0x287BB20", Offset = "0x287A520", VA = "0x18287BB20")]
    public ResourceInjector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000049 token=0x6000049 RVA=0x287BB20");
    }
}
