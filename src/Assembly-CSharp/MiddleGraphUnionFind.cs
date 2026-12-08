// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x2000297")]
internal sealed class MiddleGraphUnionFind
{
    [Token(Token = "0x4000D3A")]
    [FieldOffset(Offset = "0x10")]
    private readonly int[] _parent;

    [Token(Token = "0x4000D3B")]
    [FieldOffset(Offset = "0x18")]
    private readonly int[] _rank;

    [Token(Token = "0x4000D3C")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private int ComponentCount__BackingField;

    [Token(Token = "0x170003E2")]
    public int ComponentCount
    {
        [Token(Token = "0x6000F1A")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000F1A nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ComponentCount__BackingField;
        }
        [Token(Token = "0x6000F1B")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000F1B nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ComponentCount__BackingField = value;
        }
    }

    [Token(Token = "0x6000F1C")]
    [Address(RVA = "0x22C7390", Offset = "0x22C5D90", VA = "0x1822C7390")]
    public MiddleGraphUnionFind(int n)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F1C token=0x6000F1C RVA=0x22C7390");
    }

    [Token(Token = "0x6000F1D")]
    [Address(RVA = "0x22C74D0", Offset = "0x22C5ED0", VA = "0x1822C74D0")]
    public int Find(int x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F1D token=0x6000F1D RVA=0x22C74D0");
    }

    [Token(Token = "0x6000F1E")]
    [Address(RVA = "0x22C7540", Offset = "0x22C5F40", VA = "0x1822C7540")]
    public void Union(int a, int b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F1E token=0x6000F1E RVA=0x22C7540");
    }
}
