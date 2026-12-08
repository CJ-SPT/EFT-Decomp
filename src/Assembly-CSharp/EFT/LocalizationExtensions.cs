// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20020A8")]
public static class LocalizationExtensions
{
    [Token(Token = "0x20020A9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass15_0
    {
        [Token(Token = "0x400BD25")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EStringCase stringCase;

        [Token(Token = "0x600D301")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass15_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D301 token=0x600D301 RVA=0x6C2000");
        }

        [Token(Token = "0x600D302")]
        [Address(RVA = "0xB35460", Offset = "0xB33E60", VA = "0x180B35460")]
        internal string _003CLocalized_003Eb__0(string id)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D302 token=0x600D302 RVA=0xB35460");
        }
    }

    [Token(Token = "0x600D2EF")]
    [Address(RVA = "0xB34410", Offset = "0xB32E10", VA = "0x180B34410")]
    public static string FormatSeparate(this float number, string separator = " ")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2EF token=0x600D2EF RVA=0xB34410");
    }

    [Token(Token = "0x600D2F0")]
    [Address(RVA = "0xB34420", Offset = "0xB32E20", VA = "0x180B34420")]
    public static string FormatSeparate(this double number, string separator = " ")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2F0 token=0x600D2F0 RVA=0xB34420");
    }

    [Token(Token = "0x600D2F1")]
    [Address(RVA = "0xB34510", Offset = "0xB32F10", VA = "0x180B34510")]
    public static string FormatSeparate(this int number, string separator = " ")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2F1 token=0x600D2F1 RVA=0xB34510");
    }

    [Token(Token = "0x600D2F2")]
    [Address(RVA = "0xB34650", Offset = "0xB33050", VA = "0x180B34650")]
    public static string FormatSeparate(this long number, string separator = " ")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2F2 token=0x600D2F2 RVA=0xB34650");
    }

    [Token(Token = "0x600D2F3")]
    [Address(RVA = "0xB34790", Offset = "0xB33190", VA = "0x180B34790")]
    public static string Localized(this string id, [Optional] string prefix)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2F3 token=0x600D2F3 RVA=0xB34790");
    }

    [Token(Token = "0x600D2F4")]
    [Address(RVA = "0xB34840", Offset = "0xB33240", VA = "0x180B34840")]
    public static string LocalizeAreaName(this EAreaType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2F4 token=0x600D2F4 RVA=0xB34840");
    }

    [Token(Token = "0x600D2F5")]
    public static string LocalizedEnum<T>(this T value, [Optional] string prefix)
        where T : Enum
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2F5 token=0x600D2F5 RVA=unavailable");
    }

    [Token(Token = "0x600D2F6")]
    [Address(RVA = "0xB34940", Offset = "0xB33340", VA = "0x180B34940")]
    public static string LocalizedName(this Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2F6 token=0x600D2F6 RVA=0xB34940");
    }

    [Token(Token = "0x600D2F7")]
    [Address(RVA = "0xB349A0", Offset = "0xB333A0", VA = "0x180B349A0")]
    public static string LocalizedName(this MongoID itemTemplateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2F7 token=0x600D2F7 RVA=0xB349A0");
    }

    [Token(Token = "0x600D2F8")]
    [Address(RVA = "0xB34A70", Offset = "0xB33470", VA = "0x180B34A70")]
    public static string LocalizedShortName(this Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2F8 token=0x600D2F8 RVA=0xB34A70");
    }

    [Token(Token = "0x600D2F9")]
    [Address(RVA = "0xB34AD0", Offset = "0xB334D0", VA = "0x180B34AD0")]
    public static string LocalizedShortName(this MongoID itemTemplateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2F9 token=0x600D2F9 RVA=0xB34AD0");
    }

    [Token(Token = "0x600D2FA")]
    public static string LocalizedShort<TEnum>(this TEnum id, EStringCase @case)
        where TEnum : struct, Enum
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2FA token=0x600D2FA RVA=unavailable");
    }

    [Token(Token = "0x600D2FB")]
    public static string Localized<TEnum>(this TEnum id, EStringCase stringCase = EStringCase.None)
        where TEnum : struct, Enum
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2FB token=0x600D2FB RVA=unavailable");
    }

    [Token(Token = "0x600D2FC")]
    public static string Localized<TError>(this TError error)
        where TError : Error
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2FC token=0x600D2FC RVA=unavailable");
    }

    [Token(Token = "0x600D2FD")]
    [Address(RVA = "0xB34BE0", Offset = "0xB335E0", VA = "0x180B34BE0")]
    public static string Localized(this string id, EStringCase stringCase)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2FD token=0x600D2FD RVA=0xB34BE0");
    }

    [Token(Token = "0x600D2FE")]
    [Address(RVA = "0xB34DF0", Offset = "0xB337F0", VA = "0x180B34DF0")]
    public static string[] Localized(this IReadOnlyList<string> idArray, EStringCase stringCase = EStringCase.None)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2FE token=0x600D2FE RVA=0xB34DF0");
    }

    [Token(Token = "0x600D2FF")]
    [Address(RVA = "0xB34F50", Offset = "0xB33950", VA = "0x180B34F50")]
    public static string ParseLocalization(this string original)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2FF token=0x600D2FF RVA=0xB34F50");
    }

    [Token(Token = "0x600D300")]
    [Address(RVA = "0xB35040", Offset = "0xB33A40", VA = "0x180B35040")]
    private static string ParseTag(string tag1, string tag2, string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D300 token=0x600D300 RVA=0xB35040");
    }
}
