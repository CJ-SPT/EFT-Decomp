// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

namespace MultiFlare;

[Token(Token = "0x2000F41")]
public class ProFlareAtlas : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x2000F42")]
    public struct Container
    {
        [Token(Token = "0x4005F21")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        [FormerlySerializedAs("name")]
        private string _name;

        [Token(Token = "0x4005F22")]
        [FieldOffset(Offset = "0x8")]
        [SerializeField]
        [FormerlySerializedAs("UV")]
        private Rect _rect;

        [Token(Token = "0x17000FF1")]
        public string Name
        {
            [Token(Token = "0x6006732")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006732 token=0x6006732 RVA=0x9B4CF0"); }
        }

        [Token(Token = "0x17000FF2")]
        public Rect UvRect
        {
            [Token(Token = "0x6006733")]
            [Address(RVA = "0x20D4E60", Offset = "0x20D3860", VA = "0x1820D4E60")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006733 token=0x6006733 RVA=0x20D4E60"); }
        }
    }

    [Token(Token = "0x4005F20")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    [FormerlySerializedAs("elementsList")]
    private Container[] _containers;

    [Token(Token = "0x17000FF0")]
    public IEnumerable<Container> GetAll
    {
        [Token(Token = "0x600672F")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600672F token=0x600672F RVA=0x765DD0"); }
    }

    [Token(Token = "0x6006730")]
    [Address(RVA = "0x20D4E20", Offset = "0x20D3820", VA = "0x1820D4E20")]
    public Rect GetUvRectByIndex(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006730 token=0x6006730 RVA=0x20D4E20");
    }

    [Token(Token = "0x6006731")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public ProFlareAtlas()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006731 token=0x6006731 RVA=0x9624C0");
    }
}
