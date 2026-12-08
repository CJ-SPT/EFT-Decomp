// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x2004270")]
public abstract class ConditionalTemplatesCollection<TTemplate> : IReadOnlyCollection<TTemplate>, IEnumerable<TTemplate>, IEnumerable
    where TTemplate : class
{
    [Token(Token = "0x40157A6")]
    [FieldOffset(Offset = "0x0")]
    protected readonly List<TTemplate> _templates;

    [Token(Token = "0x17003F15")]
    public int Count
    {
        [Token(Token = "0x60193D9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193D9 token=0x60193D9 RVA=unavailable"); }
    }

    [Token(Token = "0x60193DA")]
    public abstract bool Contains(TTemplate template);

    [Token(Token = "0x60193DB")]
    public abstract void Remove(TTemplate template);

    [Token(Token = "0x60193DC")]
    public bool Add(TTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193DC token=0x60193DC RVA=unavailable");
    }

    [Token(Token = "0x60193DD")]
    public void AddRange(IEnumerable<TTemplate> templates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193DD token=0x60193DD RVA=unavailable");
    }

    [Token(Token = "0x60193DE")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193DE token=0x60193DE RVA=unavailable");
    }

    [Token(Token = "0x60193DF")]
    public IEnumerator<TTemplate> GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193DF token=0x60193DF RVA=unavailable");
    }

    [Token(Token = "0x60193E0")]
    private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193E0 token=0x60193E0 RVA=unavailable");
    }

    [Token(Token = "0x60193E1")]
    protected ConditionalTemplatesCollection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193E1 token=0x60193E1 RVA=unavailable");
    }
}
