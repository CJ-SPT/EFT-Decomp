// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x200418D")]
public sealed class CompletedConditionsCollection
{
    [Token(Token = "0x401548D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly HashSet<MongoID> _backendData;

    [Token(Token = "0x401548E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly HashSet<MongoID> _localChanges;

    [Token(Token = "0x17003E59")]
    public IEnumerable<MongoID> LocalChanges
    {
        [Token(Token = "0x6018FBE")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FBE token=0x6018FBE RVA=0x765DD0"); }
    }

    [Token(Token = "0x6018FBF")]
    [Address(RVA = "0x19D32B0", Offset = "0x19D1CB0", VA = "0x1819D32B0")]
    public CompletedConditionsCollection([Optional] in HashSet<MongoID> backendData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FBF token=0x6018FBF RVA=0x19D32B0");
    }

    [Token(Token = "0x6018FC0")]
    [Address(RVA = "0x19D3400", Offset = "0x19D1E00", VA = "0x1819D3400")]
    public bool Contains(Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FC0 token=0x6018FC0 RVA=0x19D3400");
    }

    [Token(Token = "0x6018FC1")]
    [Address(RVA = "0x19D34F0", Offset = "0x19D1EF0", VA = "0x1819D34F0")]
    public bool Add(Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FC1 token=0x6018FC1 RVA=0x19D34F0");
    }

    [Token(Token = "0x6018FC2")]
    [Address(RVA = "0x19D3600", Offset = "0x19D2000", VA = "0x1819D3600")]
    public bool Remove(Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FC2 token=0x6018FC2 RVA=0x19D3600");
    }

    [Token(Token = "0x6018FC3")]
    [Address(RVA = "0x19D3700", Offset = "0x19D2100", VA = "0x1819D3700")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FC3 token=0x6018FC3 RVA=0x19D3700");
    }
}
