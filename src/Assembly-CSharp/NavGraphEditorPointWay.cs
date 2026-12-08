// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x20002AB")]
public class NavGraphEditorPointWay : IComparable<NavGraphEditorPointWay>
{
    [Token(Token = "0x4000DA8")]
    [FieldOffset(Offset = "0x10")]
    public int TargetPointId;

    [Token(Token = "0x4000DA9")]
    [FieldOffset(Offset = "0x14")]
    public int StartPointId;

    [Token(Token = "0x4000DAA")]
    [FieldOffset(Offset = "0x18")]
    public int PathId;

    [Token(Token = "0x4000DAB")]
    [FieldOffset(Offset = "0x1C")]
    public int Id;

    [Token(Token = "0x4000DAC")]
    [FieldOffset(Offset = "0x20")]
    public int ReverseId;

    [NonSerialized]
    [Token(Token = "0x4000DAD")]
    [FieldOffset(Offset = "0x28")]
    public NavGraphEditorPoint StartPoint;

    [NonSerialized]
    [Token(Token = "0x4000DAE")]
    [FieldOffset(Offset = "0x30")]
    public NavGraphEditorPoint TargetPoint;

    [NonSerialized]
    [Token(Token = "0x4000DAF")]
    [FieldOffset(Offset = "0x38")]
    public NavGraphEditorPath Path;

    [NonSerialized]
    [Token(Token = "0x4000DB0")]
    [FieldOffset(Offset = "0x40")]
    public NavGraphEditorPointWay Reverse;

    [Token(Token = "0x17000404")]
    public float Value
    {
        [Token(Token = "0x6000FBB")]
        [Address(RVA = "0x22D80B0", Offset = "0x22D6AB0", VA = "0x1822D80B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FBB token=0x6000FBB RVA=0x22D80B0"); }
    }

    [Token(Token = "0x6000FBC")]
    [Address(RVA = "0x22D80E0", Offset = "0x22D6AE0", VA = "0x1822D80E0")]
    public NavGraphEditorPointWay(NavGraphEditorPoint targetPoint, NavGraphEditorPoint startPoint, NavGraphEditorPath path, int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FBC token=0x6000FBC RVA=0x22D80E0");
    }

    [Token(Token = "0x6000FBD")]
    [Address(RVA = "0x22D8180", Offset = "0x22D6B80", VA = "0x1822D8180", Slot = "4")]
    public int CompareTo(NavGraphEditorPointWay other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FBD token=0x6000FBD RVA=0x22D8180");
    }
}
