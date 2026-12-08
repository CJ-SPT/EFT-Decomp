// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003B9")]
[CreateAssetMenu(menuName = "RenderStack/Data/OrderProfile")]
public class RenderOrderProfile : ScriptableObject
{
    [Token(Token = "0x40018AE")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private InjectionEventData[] _collections;

    [Token(Token = "0x17000926")]
    public IEnumerable<InjectionEventData> Collections
    {
        [Token(Token = "0x60018EB")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018EB token=0x60018EB RVA=0x765DD0"); }
    }

    [Token(Token = "0x60018EC")]
    public static T Create<T>(IEnumerable<InjectionEventData> collections)
        where T : RenderOrderProfile
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018EC token=0x60018EC RVA=unavailable");
    }

    [Token(Token = "0x60018ED")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public RenderOrderProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018ED token=0x60018ED RVA=0x9624C0");
    }
}
