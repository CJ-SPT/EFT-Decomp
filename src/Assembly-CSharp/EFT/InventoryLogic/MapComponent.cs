// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Diz.LanguageExtensions;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002D94")]
public class MapComponent : ItemComponent
{
    [Token(Token = "0x400F51D")]
    [FieldOffset(Offset = "0x18")]
    [Diffable]
    public List<MapMarker> Markers;

    [Token(Token = "0x400F51E")]
    [FieldOffset(Offset = "0x20")]
    private readonly IMapComponentTemplate _template;

    [Token(Token = "0x17002B90")]
    public string ConfigPathStr
    {
        [Token(Token = "0x601198E")]
        [Address(RVA = "0x1070320", Offset = "0x106ED20", VA = "0x181070320")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601198E token=0x601198E RVA=0x1070320"); }
    }

    [Token(Token = "0x17002B91")]
    public int MaxMarkersCount
    {
        [Token(Token = "0x601198F")]
        [Address(RVA = "0x1070370", Offset = "0x106ED70", VA = "0x181070370")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601198F token=0x601198F RVA=0x1070370"); }
    }

    [Token(Token = "0x17002B92")]
    public float ScaleMin
    {
        [Token(Token = "0x6011990")]
        [Address(RVA = "0x10703C0", Offset = "0x106EDC0", VA = "0x1810703C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011990 token=0x6011990 RVA=0x10703C0"); }
    }

    [Token(Token = "0x17002B93")]
    public float ScaleMax
    {
        [Token(Token = "0x6011991")]
        [Address(RVA = "0x1070410", Offset = "0x106EE10", VA = "0x181070410")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011991 token=0x6011991 RVA=0x1070410"); }
    }

    [Token(Token = "0x6011992")]
    [Address(RVA = "0x1070460", Offset = "0x106EE60", VA = "0x181070460")]
    public MapComponent(Item item, IMapComponentTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011992 token=0x6011992 RVA=0x1070460");
    }

    [Token(Token = "0x6011993")]
    [Address(RVA = "0x10705E0", Offset = "0x106EFE0", VA = "0x1810705E0")]
    [CanBeNull]
    public MapMarker GetMarker(int x, int y)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011993 token=0x6011993 RVA=0x10705E0");
    }

    [Token(Token = "0x6011994")]
    [Address(RVA = "0x1070770", Offset = "0x106F170", VA = "0x181070770")]
    public OperationResult<CreateMapMarkerResult> CreateMarker(MapMarker marker, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011994 token=0x6011994 RVA=0x1070770");
    }

    [Token(Token = "0x6011995")]
    [Address(RVA = "0x1070A60", Offset = "0x106F460", VA = "0x181070A60")]
    public OperationResult<DeleteMapMarkerResult> DeleteMarker(int x, int y, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011995 token=0x6011995 RVA=0x1070A60");
    }

    [Token(Token = "0x6011996")]
    [Address(RVA = "0x1070DA0", Offset = "0x106F7A0", VA = "0x181070DA0")]
    public OperationResult<EditMapMarkerResult> EditMarker(MapMarker marker, int x, int y, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011996 token=0x6011996 RVA=0x1070DA0");
    }
}
