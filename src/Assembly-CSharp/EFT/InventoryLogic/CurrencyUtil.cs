// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E22")]
public static class CurrencyUtil
{
    [Token(Token = "0x2002E23")]
    public sealed class CurrencyData
    {
        [Token(Token = "0x400F67D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly ECurrencyType Type;

        [Token(Token = "0x400F67E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public readonly string Char;

        [Token(Token = "0x400F67F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public readonly string Name;

        [Token(Token = "0x400F680")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public readonly MongoID Id;

        [Token(Token = "0x400F681")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        [CanBeNull]
        public readonly List<MongoID> FallbackIds;

        [Token(Token = "0x400F682")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private readonly HashSet<MongoID> _allIds;

        [Token(Token = "0x6011C1D")]
        [Address(RVA = "0x10954C0", Offset = "0x1093EC0", VA = "0x1810954C0")]
        public CurrencyData(ECurrencyType type, string character, string name, string id, [Optional] List<MongoID> fallbackIds)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C1D token=0x6011C1D RVA=0x10954C0");
        }

        [Token(Token = "0x6011C1E")]
        [Address(RVA = "0x1095940", Offset = "0x1094340", VA = "0x181095940")]
        public bool HasId(MongoID id)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C1E token=0x6011C1E RVA=0x1095940");
        }
    }

    [Token(Token = "0x400F671")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static readonly MongoID ROUBLE_ID;

    [Token(Token = "0x400F672")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public static readonly MongoID DOLLAR_ID;

    [Token(Token = "0x400F673")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public static readonly MongoID EURO_ID;

    [Token(Token = "0x400F674")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public static readonly MongoID GP_ID;

    [Token(Token = "0x400F675")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public static readonly MongoID ROUBLE_STACK_ID;

    [Token(Token = "0x400F676")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public static readonly Dictionary<ECurrencyType, Color> CurrencyColors;

    [Token(Token = "0x400F677")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public static readonly Dictionary<ECurrencyType, CurrencyData> CurrencyIndex;

    [Token(Token = "0x400F678")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private static readonly Dictionary<MongoID, ECurrencyType> _idTypeIndex;

    [Token(Token = "0x400F679")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private static readonly Dictionary<string, ECurrencyType> _nameTypeIndex;

    [Token(Token = "0x400F67A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private static readonly Dictionary<MongoID, string> _idCharIndex;

    [Token(Token = "0x400F67B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private static readonly List<string> _names;

    [Token(Token = "0x400F67C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private static bool _readyToUse;

    [Token(Token = "0x17002C2C")]
    public static IEnumerable<string> CurrencyNames
    {
        [Token(Token = "0x6011C11")]
        [Address(RVA = "0x1093710", Offset = "0x1092110", VA = "0x181093710")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C11 token=0x6011C11 RVA=0x1093710"); }
    }

    [Token(Token = "0x6011C12")]
    [Address(RVA = "0x1093770", Offset = "0x1092170", VA = "0x181093770")]
    static CurrencyUtil()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C12 token=0x6011C12 RVA=0x1093770");
    }

    [Token(Token = "0x6011C13")]
    [Address(RVA = "0x10945B0", Offset = "0x1092FB0", VA = "0x1810945B0")]
    public static void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C13 token=0x6011C13 RVA=0x10945B0");
    }

    [Token(Token = "0x6011C14")]
    [Address(RVA = "0x1094CE0", Offset = "0x10936E0", VA = "0x181094CE0")]
    public static bool IsCurrencyId(MongoID id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C14 token=0x6011C14 RVA=0x1094CE0");
    }

    [Token(Token = "0x6011C15")]
    [Address(RVA = "0x1094DA0", Offset = "0x10937A0", VA = "0x181094DA0")]
    public static bool TryGetCurrencyType(MongoID? id, out ECurrencyType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C15 token=0x6011C15 RVA=0x1094DA0");
    }

    [Token(Token = "0x6011C16")]
    [Address(RVA = "0x1094F00", Offset = "0x1093900", VA = "0x181094F00")]
    public static ECurrencyType GetCurrencyTypeByName(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C16 token=0x6011C16 RVA=0x1094F00");
    }

    [Token(Token = "0x6011C17")]
    [Address(RVA = "0x1094F90", Offset = "0x1093990", VA = "0x181094F90")]
    public static ECurrencyType GetCurrencyTypeById(MongoID id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C17 token=0x6011C17 RVA=0x1094F90");
    }

    [Token(Token = "0x6011C18")]
    [Address(RVA = "0x10950C0", Offset = "0x1093AC0", VA = "0x1810950C0")]
    public static MongoID GetCurrencyId(ECurrencyType currencyType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C18 token=0x6011C18 RVA=0x10950C0");
    }

    [Token(Token = "0x6011C19")]
    [Address(RVA = "0x1095170", Offset = "0x1093B70", VA = "0x181095170")]
    [CanBeNull]
    public static string GetCurrencyCharById(MongoID templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C19 token=0x6011C19 RVA=0x1095170");
    }

    [Token(Token = "0x6011C1A")]
    [Address(RVA = "0x1095210", Offset = "0x1093C10", VA = "0x181095210")]
    [CanBeNull]
    public static string GetCurrencyChar(ECurrencyType currencyType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C1A token=0x6011C1A RVA=0x1095210");
    }

    [Token(Token = "0x6011C1B")]
    [Address(RVA = "0x10952A0", Offset = "0x1093CA0", VA = "0x1810952A0")]
    public static string GetCurrencyString(ECurrencyType currencyType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C1B token=0x6011C1B RVA=0x10952A0");
    }

    [Token(Token = "0x6011C1C")]
    [Address(RVA = "0x1095330", Offset = "0x1093D30", VA = "0x181095330")]
    public static bool IsValidRagfairCurrency(ECurrencyType currencyType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C1C token=0x6011C1C RVA=0x1095330");
    }
}
