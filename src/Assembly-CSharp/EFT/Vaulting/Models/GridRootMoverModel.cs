// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Models;

[Token(Token = "0x20028A4")]
public class GridRootMoverModel : IGridRootMoverModel, IGridRootMoverModelDebug
{
    [Token(Token = "0x400E29A")]
    [FieldOffset(Offset = "0x10")]
    private readonly Transform _gridRoot;

    [Token(Token = "0x400E29B")]
    [FieldOffset(Offset = "0x18")]
    private Vector3 _currentVelocity;

    [Token(Token = "0x1700264E")]
    public float AbsoluteForwardVelocity
    {
        [Token(Token = "0x600FF63")]
        [Address(RVA = "0xEBBA50", Offset = "0xEBA450", VA = "0x180EBBA50", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF63 token=0x600FF63 RVA=0xEBBA50"); }
    }

    [Token(Token = "0x600FF64")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public GridRootMoverModel(Transform gridRoot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF64 token=0x600FF64 RVA=0x700780");
    }

    [Token(Token = "0x600FF65")]
    [Address(RVA = "0xEBBA60", Offset = "0xEBA460", VA = "0x180EBBA60", Slot = "5")]
    public void RecalculateGridOffset(GridRootMoverTransferModel data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF65 token=0x600FF65 RVA=0xEBBA60");
    }

    [Token(Token = "0x600FF66")]
    [Address(RVA = "0xEBBBC0", Offset = "0xEBA5C0", VA = "0x180EBBBC0")]
    private Vector3 CalculateVelocityProjection(Vector3 playerRealForward, Vector3 projection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF66 token=0x600FF66 RVA=0xEBBBC0");
    }
}
