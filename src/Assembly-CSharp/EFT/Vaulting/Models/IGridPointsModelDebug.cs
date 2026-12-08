// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Models;

[Token(Token = "0x20028A3")]
public interface IGridPointsModelDebug : IGridPointsModel
{
    [Token(Token = "0x1700264B")]
    Vector3 GridRootPosition
    {
        [Token(Token = "0x600FF60")]
        get;
    }

    [Token(Token = "0x1700264C")]
    List<Vector3> FrontFromPositions
    {
        [Token(Token = "0x600FF61")]
        get;
    }

    [Token(Token = "0x1700264D")]
    List<Vector3> TopFromPositions
    {
        [Token(Token = "0x600FF62")]
        get;
    }
}
