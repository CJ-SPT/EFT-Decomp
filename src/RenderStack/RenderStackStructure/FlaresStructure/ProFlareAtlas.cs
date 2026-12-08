// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

namespace RenderStackStructure.FlaresStructure;

[Token(Token = "0x200028B")]
public class ProFlareAtlas : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x200028C")]
    public struct Container
    {
        [Token(Token = "0x4001140")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        [FormerlySerializedAs("name")]
        private string _name;

        [Token(Token = "0x4001141")]
        [FieldOffset(Offset = "0x8")]
        [SerializeField]
        [FormerlySerializedAs("UV")]
        private Rect _rect;

        [Token(Token = "0x170006D9")]
        public string Name
        {
            [Token(Token = "0x6001128")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001128 token=0x6001128 RVA=0x9B4CF0"); }
        }

        [Token(Token = "0x170006DA")]
        public Rect UvRect
        {
            [Token(Token = "0x6001129")]
            [Address(RVA = "0x20D4E60", Offset = "0x20D3860", VA = "0x1820D4E60")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001129 token=0x6001129 RVA=0x20D4E60"); }
        }
    }

    [Token(Token = "0x400113F")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    [FormerlySerializedAs("elementsList")]
    private Container[] _containers;

    [Token(Token = "0x170006D8")]
    public IEnumerable<Container> GetAll
    {
        [Token(Token = "0x6001125")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001125 token=0x6001125 RVA=0x765DD0"); }
    }

    [Token(Token = "0x6001126")]
    [Address(RVA = "0x20D4E20", Offset = "0x20D3820", VA = "0x1820D4E20")]
    public Rect GetUvRectByIndex(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001126 token=0x6001126 RVA=0x20D4E20");
    }

    [Token(Token = "0x6001127")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public ProFlareAtlas()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001127 token=0x6001127 RVA=0x9624C0");
    }
}
