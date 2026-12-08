// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x200308E")]
public static class InventoryOperationExtensions
{
    [Token(Token = "0x60128B3")]
    [Address(RVA = "0x11633F0", Offset = "0x1161DF0", VA = "0x1811633F0")]
    public static bool Contains(this IEnumerable<ItemsCount> limitedItems, Item item, out ItemsCount numberToDestroy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128B3 token=0x60128B3 RVA=0x11633F0");
    }

    [Token(Token = "0x60128B4")]
    public static void RollBack<T>(this IReadOnlyList<OperationResult<T>> operationsList)
        where T : IOperationResult
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128B4 token=0x60128B4 RVA=unavailable");
    }

    [Token(Token = "0x60128B5")]
    public static void RollBack<T>(this IReadOnlyList<T> operationsList)
        where T : IOperationResult
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128B5 token=0x60128B5 RVA=unavailable");
    }

    [Token(Token = "0x60128B6")]
    public static void RollBack<T>(this IEnumerable<T> operationsList)
        where T : IOperationResult
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128B6 token=0x60128B6 RVA=unavailable");
    }

    [Token(Token = "0x60128B7")]
    [Address(RVA = "0x1163610", Offset = "0x1162010", VA = "0x181163610")]
    public static void RollBack(this IReadOnlyList<OperationResult> operationsList)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128B7 token=0x60128B7 RVA=0x1163610");
    }
}
