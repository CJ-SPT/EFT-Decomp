// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Interactive;

[Token(Token = "0x2003575")]
public abstract class ExtendedNodeReference
{
    [Token(Token = "0x2003576")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40111E8")]
        [FieldOffset(Offset = "0x0")]
        public static Func<LootPointNode, ExtendedNodeReference> _003C0_003E__CreateReferenceTree;
    }

    [Token(Token = "0x40111E5")]
    [FieldOffset(Offset = "0x10")]
    public LootPointNode Node;

    [Token(Token = "0x40111E6")]
    [FieldOffset(Offset = "0x18")]
    public int Quantity;

    [Token(Token = "0x40111E7")]
    [FieldOffset(Offset = "0x1C")]
    public int SpawnProbability;

    [Token(Token = "0x17003594")]
    public abstract ENodeStatus CurrentStatus
    {
        [Token(Token = "0x601481B")]
        get;
    }

    [Token(Token = "0x601481A")]
    [Address(RVA = "0x1394CA0", Offset = "0x13936A0", VA = "0x181394CA0")]
    public static ExtendedNodeReference CreateReferenceTree(LootPointNode root)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601481A token=0x601481A RVA=0x1394CA0");
    }

    [Token(Token = "0x601481C")]
    public abstract void SetSelectedRecursive(bool value);

    [Token(Token = "0x601481D")]
    public abstract IEnumerable<ExtendedNodeReference> GetSelected();

    [Token(Token = "0x601481E")]
    public abstract void SetFilter(IEnumerable<LootableContainerParameters> filters);

    [Token(Token = "0x601481F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected ExtendedNodeReference()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601481F token=0x601481F RVA=0x6C2000");
    }
}
