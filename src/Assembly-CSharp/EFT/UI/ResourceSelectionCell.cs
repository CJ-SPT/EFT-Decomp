// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003887")]
public sealed class ResourceSelectionCell : ItemSelectionCell
{
    [Token(Token = "0x4012340")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private TextMeshProUGUI _details;

    [Token(Token = "0x4012341")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Color _defaultDetailsColor;

    [Token(Token = "0x4012342")]
    [FieldOffset(Offset = "0x110")]
    private int _resourceCount;

    [Token(Token = "0x17003830")]
    private ResourceComponent ResourceHolderItem
    {
        [Token(Token = "0x6015A38")]
        [Address(RVA = "0x151FA10", Offset = "0x151E410", VA = "0x18151FA10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A38 token=0x6015A38 RVA=0x151FA10"); }
    }

    [Token(Token = "0x6015A39")]
    [Address(RVA = "0x151FA60", Offset = "0x151E460", VA = "0x18151FA60")]
    public void Show(
        Item currentSelectedItem,
        IEnumerable<MongoID> filters,
        Func<Item, bool> selectionChecker,
        Action<Item> selectionHandler
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A39 token=0x6015A39 RVA=0x151FA60");
    }

    [Token(Token = "0x6015A3A")]
    [Address(RVA = "0x151FAD0", Offset = "0x151E4D0", VA = "0x18151FAD0", Slot = "22")]
    public override void SetItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A3A token=0x6015A3A RVA=0x151FAD0");
    }

    [Token(Token = "0x6015A3B")]
    [Address(RVA = "0x151FAF0", Offset = "0x151E4F0", VA = "0x18151FAF0")]
    private void UpdateDetails()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A3B token=0x6015A3B RVA=0x151FAF0");
    }

    [Token(Token = "0x6015A3C")]
    [Address(RVA = "0x151FBB0", Offset = "0x151E5B0", VA = "0x18151FBB0", Slot = "25")]
    protected override string GetDetails(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A3C token=0x6015A3C RVA=0x151FBB0");
    }

    [Token(Token = "0x6015A3D")]
    [Address(RVA = "0x151FC40", Offset = "0x151E640", VA = "0x18151FC40")]
    private string GetDetailsText(ResourceComponent resourceHolder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A3D token=0x6015A3D RVA=0x151FC40");
    }

    [Token(Token = "0x6015A3E")]
    [Address(RVA = "0x151FDE0", Offset = "0x151E7E0", VA = "0x18151FDE0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A3E token=0x6015A3E RVA=0x151FDE0");
    }

    [Token(Token = "0x6015A3F")]
    [Address(RVA = "0x151E160", Offset = "0x151CB60", VA = "0x18151E160")]
    public ResourceSelectionCell()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A3F token=0x6015A3F RVA=0x151E160");
    }
}
