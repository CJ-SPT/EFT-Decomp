// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.IO;
using Il2CppDummyDll;

namespace Comfort.Communication.Core;

[Token(Token = "0x20000A9")]
public struct CommunicationId
{
    [Token(Token = "0x40001A4")]
    [FieldOffset(Offset = "0x0")]
    public readonly long RegistryId;

    [Token(Token = "0x40001A5")]
    [FieldOffset(Offset = "0x8")]
    public readonly long Index;

    [Token(Token = "0x40001A6")]
    [FieldOffset(Offset = "0x0")]
    public static readonly CommunicationId None;

    [Token(Token = "0x6000337")]
    [Address(RVA = "0x26A9840", Offset = "0x26A8240", VA = "0x1826A9840")]
    public CommunicationId(long registryId, long index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000337 token=0x6000337 RVA=0x26A9840");
    }

    [Token(Token = "0x6000338")]
    [Address(RVA = "0x279BDF0", Offset = "0x279A7F0", VA = "0x18279BDF0")]
    public void Serialize(BinaryWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000338 token=0x6000338 RVA=0x279BDF0");
    }

    [Token(Token = "0x6000339")]
    [Address(RVA = "0x279BE50", Offset = "0x279A850", VA = "0x18279BE50")]
    public static CommunicationId Deserialize(BinaryReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000339 token=0x6000339 RVA=0x279BE50");
    }

    [Token(Token = "0x600033A")]
    [Address(RVA = "0x279BEC0", Offset = "0x279A8C0", VA = "0x18279BEC0")]
    public bool Valid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600033A token=0x600033A RVA=0x279BEC0");
    }

    [Token(Token = "0x600033B")]
    [Address(RVA = "0x279BED0", Offset = "0x279A8D0", VA = "0x18279BED0")]
    static CommunicationId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600033B token=0x600033B RVA=0x279BED0");
    }
}
