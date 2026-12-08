// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.Vehicle;

[Serializable]
[Token(Token = "0x2003214")]
public class PathDestination : PathPartBase
{
    [Token(Token = "0x2003215")]
    public delegate void SelectedPathDestinationEventHandler(PathDestination part);

    [Token(Token = "0x2003216")]
    public delegate void DeselectedPathDestinationEventHandler(PathDestination part);

    [Token(Token = "0x40103AF")]
    [FieldOffset(Offset = "0x28")]
    public List<PathSpline> connectedPaths;

    [Token(Token = "0x40103B0")]
    [FieldOffset(Offset = "0x30")]
    public PathReverseData frontReverseData;

    [Token(Token = "0x40103B1")]
    [FieldOffset(Offset = "0x38")]
    public PathReverseData backReverseData;

    [Token(Token = "0x40103B2")]
    [FieldOffset(Offset = "0x40")]
    public bool useReverse;

    [Token(Token = "0x40103B3")]
    [FieldOffset(Offset = "0x48")]
    public SelectedPathDestinationEventHandler SelectedPathDestinationEvent;

    [Token(Token = "0x40103B4")]
    [FieldOffset(Offset = "0x50")]
    public DeselectedPathDestinationEventHandler DeselectedPathDestinationEvent;

    [Token(Token = "0x6013018")]
    [Address(RVA = "0x11E4830", Offset = "0x11E3230", VA = "0x1811E4830")]
    public void ConnectPathSplines()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013018 token=0x6013018 RVA=0x11E4830");
    }

    [Token(Token = "0x6013019")]
    [Address(RVA = "0x11E4F90", Offset = "0x11E3990", VA = "0x1811E4F90")]
    public void FindPaths()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013019 token=0x6013019 RVA=0x11E4F90");
    }

    [Token(Token = "0x601301A")]
    [Address(RVA = "0x11E51E0", Offset = "0x11E3BE0", VA = "0x1811E51E0")]
    public void DisconnectPathSplines()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601301A token=0x601301A RVA=0x11E51E0");
    }

    [Token(Token = "0x601301B")]
    [Address(RVA = "0x11E52B0", Offset = "0x11E3CB0", VA = "0x1811E52B0")]
    public PathDestination()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601301B token=0x601301B RVA=0x11E52B0");
    }
}
