// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20016B5")]
public static class StringExtensions
{
    [Serializable]
    [Token(Token = "0x20016B6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40087C9")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40087CA")]
        [FieldOffset(Offset = "0x8")]
        public static Func<string, string> _003C_003E9__28_0;

        [Token(Token = "0x6009378")]
        [Address(RVA = "0x24DB800", Offset = "0x24DA200", VA = "0x1824DB800")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009378 token=0x6009378 RVA=0x24DB800");
        }

        [Token(Token = "0x6009379")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009379 token=0x6009379 RVA=0x6C2000");
        }

        [Token(Token = "0x600937A")]
        [Address(RVA = "0x24DB8A0", Offset = "0x24DA2A0", VA = "0x1824DB8A0")]
        internal string _003CToPascalCase_003Eb__28_0(string part)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600937A token=0x600937A RVA=0x24DB8A0");
        }
    }

    [Token(Token = "0x40087C5")]
    public const string BULLET_POINT = "•";

    [Token(Token = "0x40087C6")]
    private const string DIGITS = "0123456789";

    [Token(Token = "0x40087C7")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<TMP_FontAsset, float> _digitSizesCache;

    [Token(Token = "0x40087C8")]
    [FieldOffset(Offset = "0x8")]
    private static readonly Regex _monospacePattern;

    [Token(Token = "0x600935B")]
    [Address(RVA = "0x24D92F0", Offset = "0x24D7CF0", VA = "0x1824D92F0")]
    public static string ToBulletPointList(IEnumerable<string> items, string itemPrefix = "  ")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600935B token=0x600935B RVA=0x24D92F0");
    }

    [Token(Token = "0x600935C")]
    [Address(RVA = "0x24D9590", Offset = "0x24D7F90", VA = "0x1824D9590")]
    public static bool IsNullOrEmpty(this string @string)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600935C token=0x600935C RVA=0x24D9590");
    }

    [Token(Token = "0x600935D")]
    [Address(RVA = "0x24D95B0", Offset = "0x24D7FB0", VA = "0x1824D95B0")]
    public static string ReplaceFirst(this string text, string search, string replace)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600935D token=0x600935D RVA=0x24D95B0");
    }

    [Token(Token = "0x600935E")]
    [Address(RVA = "0x24D97F0", Offset = "0x24D81F0", VA = "0x1824D97F0")]
    public static string Yellow(this string input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600935E token=0x600935E RVA=0x24D97F0");
    }

    [Token(Token = "0x600935F")]
    [Address(RVA = "0x24D9850", Offset = "0x24D8250", VA = "0x1824D9850")]
    public static string Red(this string input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600935F token=0x600935F RVA=0x24D9850");
    }

    [Token(Token = "0x6009360")]
    [Address(RVA = "0x24D98B0", Offset = "0x24D82B0", VA = "0x1824D98B0")]
    public static string Green(this string input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009360 token=0x6009360 RVA=0x24D98B0");
    }

    [Token(Token = "0x6009361")]
    [Address(RVA = "0x24D9910", Offset = "0x24D8310", VA = "0x1824D9910")]
    public static string Blue(this string input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009361 token=0x6009361 RVA=0x24D9910");
    }

    [Token(Token = "0x6009362")]
    [Address(RVA = "0x24D9970", Offset = "0x24D8370", VA = "0x1824D9970")]
    public static void CopyToClipboard(this string s)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009362 token=0x6009362 RVA=0x24D9970");
    }

    [Token(Token = "0x6009363")]
    [Address(RVA = "0x24D9980", Offset = "0x24D8380", VA = "0x1824D9980")]
    public static void SetMonospaceText(this TMP_Text textField, string text, bool onlyDigits = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009363 token=0x6009363 RVA=0x24D9980");
    }

    [Token(Token = "0x6009364")]
    [Address(RVA = "0x24DA0D0", Offset = "0x24D8AD0", VA = "0x1824DA0D0")]
    private static float CacheFontDigits(TMP_FontAsset fontAsset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009364 token=0x6009364 RVA=0x24DA0D0");
    }

    [Token(Token = "0x6009365")]
    [Address(RVA = "0x24DA2E0", Offset = "0x24D8CE0", VA = "0x1824DA2E0")]
    public static string ConvertToMonospace(this string text, bool onlyDigits = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009365 token=0x6009365 RVA=0x24DA2E0");
    }

    [Token(Token = "0x6009366")]
    [Address(RVA = "0x24DA430", Offset = "0x24D8E30", VA = "0x1824DA430")]
    public static string ToEscapedLiteral(this string input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009366 token=0x6009366 RVA=0x24DA430");
    }

    [Token(Token = "0x6009367")]
    [Address(RVA = "0x24DA510", Offset = "0x24D8F10", VA = "0x1824DA510")]
    public static bool EqualsAndNotNull(this string s1, string s2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009367 token=0x6009367 RVA=0x24DA510");
    }

    [Token(Token = "0x6009368")]
    [Address(RVA = "0x24DA550", Offset = "0x24D8F50", VA = "0x1824DA550")]
    public static string ConvertToResourceLocation(this string s, bool removeExtension = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009368 token=0x6009368 RVA=0x24DA550");
    }

    [Token(Token = "0x6009369")]
    [Address(RVA = "0x24DA900", Offset = "0x24D9300", VA = "0x1824DA900")]
    public static string ValidateDoubleSlash(this string s)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009369 token=0x6009369 RVA=0x24DA900");
    }

    [Token(Token = "0x600936A")]
    [Address(RVA = "0x24DA990", Offset = "0x24D9390", VA = "0x1824DA990")]
    public static string SetColor(this string s, Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600936A token=0x600936A RVA=0x24DA990");
    }

    [Token(Token = "0x600936B")]
    [Address(RVA = "0x24DAAD0", Offset = "0x24D94D0", VA = "0x1824DAAD0")]
    public static void Append(this StringBuilder builder, string text, Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600936B token=0x600936B RVA=0x24DAAD0");
    }

    [Token(Token = "0x600936C")]
    [Address(RVA = "0x24DAB80", Offset = "0x24D9580", VA = "0x1824DAB80")]
    public static void AppendLine(this StringBuilder builder, string text, Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600936C token=0x600936C RVA=0x24DAB80");
    }

    [Token(Token = "0x600936D")]
    [Address(RVA = "0x24DAC30", Offset = "0x24D9630", VA = "0x1824DAC30")]
    public static void AppendLabeledValue(
        this StringBuilder builder,
        string label,
        string data,
        Color labelColor,
        Color dataColor,
        bool labelEnabled = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600936D token=0x600936D RVA=0x24DAC30");
    }

    [Token(Token = "0x600936E")]
    [Address(RVA = "0x24DAD40", Offset = "0x24D9740", VA = "0x1824DAD40")]
    public static void AppendLabeledValue(
        this StringBuilder builder,
        string label,
        string data,
        string labelColor,
        Color dataColor,
        bool labelEnabled = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600936E token=0x600936E RVA=0x24DAD40");
    }

    [Token(Token = "0x600936F")]
    [Address(RVA = "0x24DAE30", Offset = "0x24D9830", VA = "0x1824DAE30")]
    public static void AppendLabeledValue(
        this StringBuilder builder,
        string label,
        string data,
        Color labelColor,
        string dataColor,
        bool labelEnabled = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600936F token=0x600936F RVA=0x24DAE30");
    }

    [Token(Token = "0x6009370")]
    [Address(RVA = "0x24DAF10", Offset = "0x24D9910", VA = "0x1824DAF10")]
    public static void AppendLabeledValue(
        this StringBuilder builder,
        string label,
        string data,
        string labelColor,
        string dataColor,
        bool labelEnabled = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009370 token=0x6009370 RVA=0x24DAF10");
    }

    [Token(Token = "0x6009371")]
    [Address(RVA = "0x24DAFD0", Offset = "0x24D99D0", VA = "0x1824DAFD0")]
    public static string ToStringReduceThousands(this int num)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009371 token=0x6009371 RVA=0x24DAFD0");
    }

    [Token(Token = "0x6009372")]
    [Address(RVA = "0x24DB0D0", Offset = "0x24D9AD0", VA = "0x1824DB0D0")]
    public static string Capitalize(this string input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009372 token=0x6009372 RVA=0x24DB0D0");
    }

    [Token(Token = "0x6009373")]
    [Address(RVA = "0x24DB200", Offset = "0x24D9C00", VA = "0x1824DB200")]
    public static string ToPascalCase(this string input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009373 token=0x6009373 RVA=0x24DB200");
    }

    [Token(Token = "0x6009374")]
    [Address(RVA = "0x24DB480", Offset = "0x24D9E80", VA = "0x1824DB480")]
    public static bool IsPunctuation(char character)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009374 token=0x6009374 RVA=0x24DB480");
    }

    [Token(Token = "0x6009375")]
    [Address(RVA = "0x24DB4A0", Offset = "0x24D9EA0", VA = "0x1824DB4A0")]
    public static string SplitByCapitalLetters(this string input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009375 token=0x6009375 RVA=0x24DB4A0");
    }

    [Token(Token = "0x6009376")]
    [Address(RVA = "0x24DB520", Offset = "0x24D9F20", VA = "0x1824DB520")]
    public static string RemoveHtml(this string source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009376 token=0x6009376 RVA=0x24DB520");
    }

    [Token(Token = "0x6009377")]
    [Address(RVA = "0x24DB660", Offset = "0x24DA060", VA = "0x1824DB660")]
    static StringExtensions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009377 token=0x6009377 RVA=0x24DB660");
    }
}
