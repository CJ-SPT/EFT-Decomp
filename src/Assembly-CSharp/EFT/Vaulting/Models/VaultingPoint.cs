// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Models;

[Token(Token = "0x2002891")]
public struct VaultingPoint
{
    [Token(Token = "0x400E252")]
    [FieldOffset(Offset = "0x0")]
    public int Index;

    [Token(Token = "0x400E253")]
    [FieldOffset(Offset = "0x4")]
    public Vector3 LocalPoint;

    [Token(Token = "0x400E254")]
    [FieldOffset(Offset = "0x10")]
    public Vector3 WorldPoint;

    [Token(Token = "0x400E255")]
    [FieldOffset(Offset = "0x1C")]
    public float Weight;

    [Token(Token = "0x400E256")]
    [FieldOffset(Offset = "0x20")]
    public Collider Collider;
}
