// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20018B2")]
public static class LocationAccessRequirementsUtility
{
    [Serializable]
    [Token(Token = "0x20018B3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40092CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40092CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<string, int>, string> _003C_003E9__4_0;

        [Token(Token = "0x40092CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Comparison<Item> _003C_003E9__6_0;

        [Token(Token = "0x6009D77")]
        [Address(RVA = "0x257A320", Offset = "0x2578D20", VA = "0x18257A320")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D77 token=0x6009D77 RVA=0x257A320");
        }

        [Token(Token = "0x6009D78")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D78 token=0x6009D78 RVA=0x6C2000");
        }

        [Token(Token = "0x6009D79")]
        [Address(RVA = "0x257A3C0", Offset = "0x2578DC0", VA = "0x18257A3C0")]
        internal string _003CTryFindSatisfiedRequirement_003Eb__4_0(KeyValuePair<string, int> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D79 token=0x6009D79 RVA=0x257A3C0");
        }

        [Token(Token = "0x6009D7A")]
        [Address(RVA = "0x257A400", Offset = "0x2578E00", VA = "0x18257A400")]
        internal int _003CTryConsumeByTemplate_003Eb__6_0(Item left, Item right)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D7A token=0x6009D7A RVA=0x257A400");
        }
    }

    [Token(Token = "0x6009D6E")]
    [Address(RVA = "0x2578880", Offset = "0x2577280", VA = "0x182578880")]
    public static bool TrySelectAccessItem(
        IEnumerable<Item> inventoryItems,
        IReadOnlyDictionary<string, int> accessKeyCount,
        Func<Item, bool> canUseItem,
        out Item selectedItem
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D6E token=0x6009D6E RVA=0x2578880");
    }

    [Token(Token = "0x6009D6F")]
    [Address(RVA = "0x2578910", Offset = "0x2577310", VA = "0x182578910")]
    public static bool HasAnyValidAccessRequirement(
        IEnumerable<Item> inventoryItems,
        IReadOnlyDictionary<string, int> accessKeyCount,
        [Optional] Func<Item, bool> canUseItem
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D6F token=0x6009D6F RVA=0x2578910");
    }

    [Token(Token = "0x6009D70")]
    [Address(RVA = "0x2578950", Offset = "0x2577350", VA = "0x182578950")]
    public static bool TryGetUsedLocationItemRequirement(
        IEnumerable<Item> inventoryItems,
        IReadOnlyDictionary<string, int> accessKeyCount,
        Func<Item, bool> canUseItem,
        out string selectedTemplateId,
        out int requiredCount
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D70 token=0x6009D70 RVA=0x2578950");
    }

    [Token(Token = "0x6009D71")]
    [Address(RVA = "0x2578980", Offset = "0x2577380", VA = "0x182578980")]
    public static bool TryConsumeAccessRequirement(
        IEnumerable<Item> inventoryItems,
        IReadOnlyDictionary<string, int> accessKeyCount,
        Func<Item, bool> canUseItem
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D71 token=0x6009D71 RVA=0x2578980");
    }

    [Token(Token = "0x6009D72")]
    [Address(RVA = "0x25789F0", Offset = "0x25773F0", VA = "0x1825789F0")]
    private static bool TryFindSatisfiedRequirement(
        IEnumerable<Item> inventoryItems,
        IReadOnlyDictionary<string, int> accessKeyCount,
        Func<Item, bool> canUseItem,
        out Item selectedItem,
        out string selectedTemplateId,
        out int requiredCount
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D72 token=0x6009D72 RVA=0x25789F0");
    }

    [Token(Token = "0x6009D73")]
    [Address(RVA = "0x2579210", Offset = "0x2577C10", VA = "0x182579210")]
    private static bool HasSufficientKeyCharges(KeyComponent keyComponent, int requiredCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D73 token=0x6009D73 RVA=0x2579210");
    }

    [Token(Token = "0x6009D74")]
    [Address(RVA = "0x25792A0", Offset = "0x2577CA0", VA = "0x1825792A0")]
    private static bool TryConsumeByTemplate(
        IEnumerable<Item> inventoryItems,
        string templateId,
        int requiredCount,
        Func<Item, bool> canUseItem
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D74 token=0x6009D74 RVA=0x25792A0");
    }

    [Token(Token = "0x6009D75")]
    [Address(RVA = "0x2579D70", Offset = "0x2578770", VA = "0x182579D70")]
    public static void RemoveAllNonKeyItemsByTemplate(IEnumerable<Item> inventoryItems, string templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D75 token=0x6009D75 RVA=0x2579D70");
    }

    [Token(Token = "0x6009D76")]
    [Address(RVA = "0x257A260", Offset = "0x2578C60", VA = "0x18257A260")]
    public static bool TryRemoveItem(Item itemToRemove)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D76 token=0x6009D76 RVA=0x257A260");
    }
}
