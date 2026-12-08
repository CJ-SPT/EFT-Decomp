// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Serializable]
[Token(Token = "0x2003C5C")]
public class ColorMap
{
    [Serializable]
    [Token(Token = "0x2003C5D")]
    public class Data
    {
        [Token(Token = "0x4013826")]
        [FieldOffset(Offset = "0x10")]
        public string Id;

        [Token(Token = "0x4013827")]
        [FieldOffset(Offset = "0x18")]
        public Color Item;

        [Token(Token = "0x6016F21")]
        [Address(RVA = "0x1745000", Offset = "0x1743A00", VA = "0x181745000")]
        public Data(string id, Color color)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F21 token=0x6016F21 RVA=0x1745000");
        }
    }

    [Token(Token = "0x4013825")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private Data[] _items;

    [Token(Token = "0x17003A51")]
    public Color this[string key]
    {
        [Token(Token = "0x6016F1E")]
        [Address(RVA = "0x1744E50", Offset = "0x1743850", VA = "0x181744E50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F1E token=0x6016F1E RVA=0x1744E50"); }
    }

    [Token(Token = "0x17003A52")]
    public Color this[Enum key]
    {
        [Token(Token = "0x6016F1F")]
        [Address(RVA = "0x1744F10", Offset = "0x1743910", VA = "0x181744F10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F1F token=0x6016F1F RVA=0x1744F10"); }
    }

    [Token(Token = "0x6016F20")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public ColorMap(Data[] items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F20 token=0x6016F20 RVA=0x700780");
    }
}
