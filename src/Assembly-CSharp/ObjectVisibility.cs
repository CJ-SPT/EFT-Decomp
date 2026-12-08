// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20009C8")]
public class ObjectVisibility
{
    [Token(Token = "0x20009C9")]
    [Flags]
    public enum CheckType
    {
        [Token(Token = "0x40038C3")]
        Distance = 1,

        [Token(Token = "0x40038C4")]
        Frustrum = 2,
    }

    [Serializable]
    [Token(Token = "0x20009CA")]
    public struct Settings
    {
        [Token(Token = "0x40038C5")]
        [FieldOffset(Offset = "0x0")]
        public CheckType check;

        [Token(Token = "0x40038C6")]
        [FieldOffset(Offset = "0x4")]
        public float sqrDistance;
    }

    [Token(Token = "0x40038BE")]
    [FieldOffset(Offset = "0x10")]
    private Transform _transform;

    [Token(Token = "0x40038BF")]
    [FieldOffset(Offset = "0x18")]
    private Renderer[] _renderers;

    [Token(Token = "0x40038C0")]
    [FieldOffset(Offset = "0x20")]
    private Camera _camera;

    [Token(Token = "0x40038C1")]
    [FieldOffset(Offset = "0x28")]
    private Settings _settings;

    [Token(Token = "0x17000B11")]
    public bool IsInFrustrumView
    {
        [Token(Token = "0x6004623")]
        [Address(RVA = "0x1DB29F0", Offset = "0x1DB13F0", VA = "0x181DB29F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004623 token=0x6004623 RVA=0x1DB29F0"); }
    }

    [Token(Token = "0x17000B12")]
    public bool IsInDistance
    {
        [Token(Token = "0x6004624")]
        [Address(RVA = "0x1DB2B70", Offset = "0x1DB1570", VA = "0x181DB2B70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004624 token=0x6004624 RVA=0x1DB2B70"); }
    }

    [Token(Token = "0x17000B13")]
    public bool IsVisible
    {
        [Token(Token = "0x6004625")]
        [Address(RVA = "0x1DB2D40", Offset = "0x1DB1740", VA = "0x181DB2D40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004625 token=0x6004625 RVA=0x1DB2D40"); }
    }

    [Token(Token = "0x6004622")]
    [Address(RVA = "0x1DB2850", Offset = "0x1DB1250", VA = "0x181DB2850")]
    public ObjectVisibility(Camera camera, GameObject gameObject, Settings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004622 token=0x6004622 RVA=0x1DB2850");
    }
}
