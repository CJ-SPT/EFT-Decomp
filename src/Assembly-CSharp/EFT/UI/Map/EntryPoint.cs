// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Map;

[Serializable]
[Token(Token = "0x20040D3")]
public class EntryPoint
{
    [NonSerialized]
    [Token(Token = "0x4015183")]
    [FieldOffset(Offset = "0x10")]
    public int Index;

    [Token(Token = "0x4015184")]
    [FieldOffset(Offset = "0x18")]
    public string Name;

    [Token(Token = "0x4015185")]
    [FieldOffset(Offset = "0x20")]
    public Vector2 PositionOnMap;

    [Token(Token = "0x4015186")]
    [FieldOffset(Offset = "0x28")]
    public bool IsActive;

    [Token(Token = "0x4015187")]
    [FieldOffset(Offset = "0x29")]
    public bool Locked;

    [Token(Token = "0x4015188")]
    [FieldOffset(Offset = "0x30")]
    public string[] OpenExtractionPoints;

    [Token(Token = "0x4015189")]
    [FieldOffset(Offset = "0x38")]
    public bool ShowRadius;

    [Token(Token = "0x401518A")]
    [FieldOffset(Offset = "0x3C")]
    public float Radius;

    [Token(Token = "0x401518B")]
    [FieldOffset(Offset = "0x40")]
    public Color32 MainColor;

    [Token(Token = "0x401518C")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action<EntryPoint> m_OnDisable;

    [Token(Token = "0x14000501")]
    public event Action<EntryPoint> OnDisable
    {
        [Token(Token = "0x6018BB2")]
        [Address(RVA = "0x1997D30", Offset = "0x1996730", VA = "0x181997D30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BB2 token=0x6018BB2 RVA=0x1997D30"); }
        [Token(Token = "0x6018BB3")]
        [Address(RVA = "0x1997E40", Offset = "0x1996840", VA = "0x181997E40")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BB3 token=0x6018BB3 RVA=0x1997E40"); }
    }

    [Token(Token = "0x6018BB4")]
    [Address(RVA = "0x1997F50", Offset = "0x1996950", VA = "0x181997F50")]
    public void Disable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BB4 token=0x6018BB4 RVA=0x1997F50");
    }

    [Token(Token = "0x6018BB5")]
    [Address(RVA = "0x1997F70", Offset = "0x1996970", VA = "0x181997F70")]
    public EntryPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BB5 token=0x6018BB5 RVA=0x1997F70");
    }
}
