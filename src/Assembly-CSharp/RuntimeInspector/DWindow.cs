// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Reflection;
using Il2CppDummyDll;

namespace RuntimeInspector;

[Token(Token = "0x2000F2D")]
public class DWindow
{
    [Token(Token = "0x2000F2E")]
    public struct FieldObject
    {
        [Token(Token = "0x4005EB8")]
        [FieldOffset(Offset = "0x0")]
        public object Obj;

        [Token(Token = "0x4005EB9")]
        [FieldOffset(Offset = "0x8")]
        public string Name;

        [Token(Token = "0x60066AD")]
        [Address(RVA = "0x6F8190", Offset = "0x6F6B90", VA = "0x1806F8190")]
        public FieldObject(object obj, string name)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066AD token=0x60066AD RVA=0x6F8190");
        }

        [Token(Token = "0x60066AE")]
        [Address(RVA = "0x20C9A80", Offset = "0x20C8480", VA = "0x1820C9A80")]
        public static bool operator ==(FieldObject a, FieldObject b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066AE token=0x60066AE RVA=0x20C9A80");
        }

        [Token(Token = "0x60066AF")]
        [Address(RVA = "0x20C9A90", Offset = "0x20C8490", VA = "0x1820C9A90")]
        public static bool operator !=(FieldObject a, FieldObject b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066AF token=0x60066AF RVA=0x20C9A90");
        }

        [Token(Token = "0x60066B0")]
        [Address(RVA = "0x20C9AA0", Offset = "0x20C84A0", VA = "0x1820C9AA0")]
        public bool Equals(FieldObject other)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066B0 token=0x60066B0 RVA=0x20C9AA0");
        }

        [Token(Token = "0x60066B1")]
        [Address(RVA = "0x20C9B40", Offset = "0x20C8540", VA = "0x1820C9B40", Slot = "0")]
        public override bool Equals(object obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066B1 token=0x60066B1 RVA=0x20C9B40");
        }

        [Token(Token = "0x60066B2")]
        [Address(RVA = "0x20C9BE0", Offset = "0x20C85E0", VA = "0x1820C9BE0", Slot = "2")]
        public override int GetHashCode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066B2 token=0x60066B2 RVA=0x20C9BE0");
        }
    }

    [Token(Token = "0x4005EB1")]
    [FieldOffset(Offset = "0x10")]
    private LinkedList<FieldObject> history;

    [Token(Token = "0x4005EB2")]
    [FieldOffset(Offset = "0x18")]
    private Type type;

    [Token(Token = "0x4005EB3")]
    [FieldOffset(Offset = "0x20")]
    private FieldObject selfObject;

    [Token(Token = "0x4005EB4")]
    [FieldOffset(Offset = "0x30")]
    public N[] Refs;

    [Token(Token = "0x4005EB5")]
    [FieldOffset(Offset = "0x38")]
    public int selected;

    [Token(Token = "0x4005EB6")]
    [FieldOffset(Offset = "0x3C")]
    private int newSelected;

    [Token(Token = "0x4005EB7")]
    [FieldOffset(Offset = "0x40")]
    public FieldObject newObject;

    [Token(Token = "0x60066A6")]
    [Address(RVA = "0x20C84E0", Offset = "0x20C6EE0", VA = "0x1820C84E0")]
    public DWindow(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066A6 token=0x60066A6 RVA=0x20C84E0");
    }

    [Token(Token = "0x60066A7")]
    [Address(RVA = "0x20C8670", Offset = "0x20C7070", VA = "0x1820C8670")]
    private void AddHistory(FieldObject obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066A7 token=0x60066A7 RVA=0x20C8670");
    }

    [Token(Token = "0x60066A8")]
    [Address(RVA = "0x20C87F0", Offset = "0x20C71F0", VA = "0x1820C87F0")]
    public void DrawFields()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066A8 token=0x60066A8 RVA=0x20C87F0");
    }

    [Token(Token = "0x60066A9")]
    [Address(RVA = "0x20C8AA0", Offset = "0x20C74A0", VA = "0x1820C8AA0")]
    public void DrawHistory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066A9 token=0x60066A9 RVA=0x20C8AA0");
    }

    [Token(Token = "0x60066AA")]
    [Address(RVA = "0x20C8EB0", Offset = "0x20C78B0", VA = "0x1820C8EB0")]
    private static HashSet<MemberInfo> GetMembers(Type type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066AA token=0x60066AA RVA=0x20C8EB0");
    }

    [Token(Token = "0x60066AB")]
    [Address(RVA = "0x20C9260", Offset = "0x20C7C60", VA = "0x1820C9260")]
    private void Init(FieldObject node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066AB token=0x60066AB RVA=0x20C9260");
    }

    [Token(Token = "0x60066AC")]
    [Address(RVA = "0x20C9A60", Offset = "0x20C8460", VA = "0x1820C9A60")]
    public void ReInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066AC token=0x60066AC RVA=0x20C9A60");
    }
}
