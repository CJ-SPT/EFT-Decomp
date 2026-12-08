// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C5F")]
public sealed class HideoutData
{
    [Token(Token = "0x400A601")]
    [FieldOffset(Offset = "0x10")]
    public readonly Dictionary<EAreaType, CompoundItem> AreasStashes;

    [Token(Token = "0x400A602")]
    [FieldOffset(Offset = "0x18")]
    public readonly CompoundItem CustomizationStash;

    [Token(Token = "0x400A603")]
    [FieldOffset(Offset = "0x20")]
    public readonly HideoutInfo Info;

    [Token(Token = "0x400A604")]
    [FieldOffset(Offset = "0x28")]
    public readonly bool IsGuest;

    [Token(Token = "0x400A605")]
    [FieldOffset(Offset = "0x30")]
    public readonly string OwnerName;

    [Token(Token = "0x400A606")]
    [FieldOffset(Offset = "0x38")]
    public readonly string OwnerAccountId;

    [Token(Token = "0x600BC33")]
    [Address(RVA = "0x8F6D10", Offset = "0x8F5710", VA = "0x1808F6D10")]
    public HideoutData(
        HideoutInfo info,
        Dictionary<EAreaType, CompoundItem> areasStashes,
        CompoundItem customizationStash,
        bool isGuest,
        string ownerAccountId,
        string ownerName = ""
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC33 token=0x600BC33 RVA=0x8F6D10");
    }
}
