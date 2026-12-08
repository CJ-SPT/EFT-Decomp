// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT;

[Serializable]
[Token(Token = "0x2001D1D")]
[GenerateBinarySerialization]
public class ResourceKey
{
    [Token(Token = "0x400AAFA")]
    [FieldOffset(Offset = "0x0")]
    public static readonly ResourceKey EmptyResourceKey;

    [Token(Token = "0x400AAFB")]
    [FieldOffset(Offset = "0x10")]
    [Nullable]
    public string path;

    [Token(Token = "0x400AAFC")]
    [FieldOffset(Offset = "0x18")]
    [Nullable]
    public string rcid;

    [Token(Token = "0x17001CAB")]
    public string FileName
    {
        [Token(Token = "0x600BFD9")]
        [Address(RVA = "0x9531E0", Offset = "0x951BE0", VA = "0x1809531E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFD9 token=0x600BFD9 RVA=0x9531E0"); }
    }

    [Token(Token = "0x600BFDA")]
    [Address(RVA = "0x953280", Offset = "0x951C80", VA = "0x180953280")]
    [CanBeNull]
    public string ToAssetName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFDA token=0x600BFDA RVA=0x953280");
    }

    [Token(Token = "0x600BFDB")]
    [Address(RVA = "0x953390", Offset = "0x951D90", VA = "0x180953390")]
    protected bool Equals(ResourceKey other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFDB token=0x600BFDB RVA=0x953390");
    }

    [Token(Token = "0x600BFDC")]
    [Address(RVA = "0x953460", Offset = "0x951E60", VA = "0x180953460", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFDC token=0x600BFDC RVA=0x953460");
    }

    [Token(Token = "0x600BFDD")]
    [Address(RVA = "0x953560", Offset = "0x951F60", VA = "0x180953560", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFDD token=0x600BFDD RVA=0x953560");
    }

    [Token(Token = "0x600BFDE")]
    [Address(RVA = "0x9535E0", Offset = "0x951FE0", VA = "0x1809535E0")]
    public static bool operator ==(ResourceKey left, ResourceKey right)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFDE token=0x600BFDE RVA=0x9535E0");
    }

    [Token(Token = "0x600BFDF")]
    [Address(RVA = "0x953610", Offset = "0x952010", VA = "0x180953610")]
    public static bool operator !=(ResourceKey left, ResourceKey right)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFDF token=0x600BFDF RVA=0x953610");
    }

    [Token(Token = "0x600BFE0")]
    [Address(RVA = "0x953650", Offset = "0x952050", VA = "0x180953650", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFE0 token=0x600BFE0 RVA=0x953650");
    }

    [Token(Token = "0x600BFE1")]
    [Address(RVA = "0x9536F0", Offset = "0x9520F0", VA = "0x1809536F0")]
    public bool IsEmpty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFE1 token=0x600BFE1 RVA=0x9536F0");
    }

    [Token(Token = "0x600BFE2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ResourceKey()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFE2 token=0x600BFE2 RVA=0x6C2000");
    }

    [Token(Token = "0x600BFE3")]
    [Address(RVA = "0x953710", Offset = "0x952110", VA = "0x180953710")]
    static ResourceKey()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFE3 token=0x600BFE3 RVA=0x953710");
    }
}
