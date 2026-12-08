// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x200357D")]
public static class MapEditableValidateIdProxy
{
    [Token(Token = "0x200357E")]
    public delegate void UniqueIdRequestDelegate(IMapEditable mapEditable);

    [Token(Token = "0x40111F9")]
    [FieldOffset(Offset = "0x0")]
    private static UniqueIdRequestDelegate _uniqueIdRequestHandler;

    [Token(Token = "0x6014838")]
    [Address(RVA = "0x1395DF0", Offset = "0x13947F0", VA = "0x181395DF0")]
    public static void SetRequestHandler(UniqueIdRequestDelegate requestHandler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014838 token=0x6014838 RVA=0x1395DF0");
    }

    [Token(Token = "0x6014839")]
    public static void ValidateOnDuplicateOrPaste<T>(T mapEditable)
        where T : MonoBehaviour, IMapEditable
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014839 token=0x6014839 RVA=unavailable");
    }

    [Token(Token = "0x601483A")]
    [Address(RVA = "0x1395E90", Offset = "0x1394890", VA = "0x181395E90")]
    private static void RequestUniqueId(IMapEditable mapEditable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601483A token=0x601483A RVA=0x1395E90");
    }
}
