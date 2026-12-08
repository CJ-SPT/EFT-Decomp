// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x2000004")]
public readonly struct SearchQuery
{
    [Token(Token = "0x4000002")]
    private const int PREFIX_SCORE = 300;

    [Token(Token = "0x4000003")]
    private const int PHRASE_SCORE = 200;

    [Token(Token = "0x4000004")]
    private const int TOKEN_SCORE = 100;

    [Token(Token = "0x4000005")]
    [FieldOffset(Offset = "0x0")]
    private readonly string _text;

    [Token(Token = "0x4000006")]
    [FieldOffset(Offset = "0x8")]
    private readonly int[] _tokenStarts;

    [Token(Token = "0x4000007")]
    [FieldOffset(Offset = "0x10")]
    private readonly int[] _tokenEnds;

    [Token(Token = "0x17000001")]
    public bool IsEmpty
    {
        [Token(Token = "0x6000003")]
        [Address(RVA = "0x27AE6B0", Offset = "0x27AD0B0", VA = "0x1827AE6B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000003 token=0x6000003 RVA=0x27AE6B0"); }
    }

    [Token(Token = "0x6000004")]
    [Address(RVA = "0x9B4D00", Offset = "0x9B3700", VA = "0x1809B4D00")]
    private SearchQuery(string text, int[] tokenStarts, int[] tokenEnds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000004 token=0x6000004 RVA=0x9B4D00");
    }

    [Token(Token = "0x6000005")]
    [Address(RVA = "0x27AE6D0", Offset = "0x27AD0D0", VA = "0x1827AE6D0")]
    public static SearchQuery Create(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000005 token=0x6000005 RVA=0x27AE6D0");
    }

    [Token(Token = "0x6000006")]
    [Address(RVA = "0x27AEA90", Offset = "0x27AD490", VA = "0x1827AEA90")]
    public int MatchScore(string source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000006 token=0x6000006 RVA=0x27AEA90");
    }

    [Token(Token = "0x6000007")]
    [Address(RVA = "0x27AECE0", Offset = "0x27AD6E0", VA = "0x1827AECE0")]
    private static int CountTokens(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000007 token=0x6000007 RVA=0x27AECE0");
    }

    [Token(Token = "0x6000008")]
    [Address(RVA = "0x27AEDE0", Offset = "0x27AD7E0", VA = "0x1827AEDE0")]
    private static void FillTokens(string text, int[] tokenStarts, int[] tokenEnds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000008 token=0x6000008 RVA=0x27AEDE0");
    }

    [Token(Token = "0x6000009")]
    [Address(RVA = "0x27AEF40", Offset = "0x27AD940", VA = "0x1827AEF40")]
    private static int SkipSeparators(string text, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=0x27AEF40");
    }
}
