// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Comfort.Common;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20038CA")]
public sealed class PocketMapContextInteractions : ContextInteractions<EPocketMapContextInteractions>
{
    [Token(Token = "0x4012426")]
    [FieldOffset(Offset = "0x38")]
    private MapMarker _marker;

    [Token(Token = "0x4012427")]
    [FieldOffset(Offset = "0x40")]
    private Vector2 _markerPos;

    [Token(Token = "0x4012428")]
    [FieldOffset(Offset = "0x48")]
    private Action<Vector2> _markerCreate;

    [Token(Token = "0x4012429")]
    [FieldOffset(Offset = "0x50")]
    private Action<MapMarker> _markerDelete;

    [Token(Token = "0x401242A")]
    [FieldOffset(Offset = "0x58")]
    private Action<Vector2, MapMarker> _markerEdit;

    [Token(Token = "0x6015BAF")]
    [Address(RVA = "0x153ECB0", Offset = "0x153D6B0", VA = "0x18153ECB0")]
    public PocketMapContextInteractions(
        MapMarker marker,
        Vector2 markerPos,
        Action<Vector2> markerCreate,
        Action<MapMarker> markerDelete,
        Action<Vector2, MapMarker> markerEdit
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BAF token=0x6015BAF RVA=0x153ECB0");
    }

    [Token(Token = "0x6015BB0")]
    [Address(RVA = "0x153EEA0", Offset = "0x153D8A0", VA = "0x18153EEA0", Slot = "10")]
    protected override void ExecuteInteractionInternal(EPocketMapContextInteractions interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BB0 token=0x6015BB0 RVA=0x153EEA0");
    }

    [Token(Token = "0x6015BB1")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "11")]
    public override bool IsActive(EPocketMapContextInteractions button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BB1 token=0x6015BB1 RVA=0x746A10");
    }

    [Token(Token = "0x6015BB2")]
    [Address(RVA = "0x153EFC0", Offset = "0x153D9C0", VA = "0x18153EFC0", Slot = "12")]
    public override IResult IsInteractive(EPocketMapContextInteractions button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BB2 token=0x6015BB2 RVA=0x153EFC0");
    }

    [Token(Token = "0x6015BB3")]
    [Address(RVA = "0x153F020", Offset = "0x153DA20", VA = "0x18153F020")]
    private void CreateMarker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BB3 token=0x6015BB3 RVA=0x153F020");
    }

    [Token(Token = "0x6015BB4")]
    [Address(RVA = "0x153F060", Offset = "0x153DA60", VA = "0x18153F060")]
    private void DeleteMarker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BB4 token=0x6015BB4 RVA=0x153F060");
    }

    [Token(Token = "0x6015BB5")]
    [Address(RVA = "0x153F090", Offset = "0x153DA90", VA = "0x18153F090")]
    private void EditMarker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BB5 token=0x6015BB5 RVA=0x153F090");
    }
}
