// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Systems.Effects;

[Token(Token = "0x2000F8F")]
public class TreePlaneLod : MonoBehaviour
{
    [Token(Token = "0x4006129")]
    [FieldOffset(Offset = "0x0")]
    private static LinkedList<TreePlaneLod> _list;

    [Token(Token = "0x400612A")]
    [FieldOffset(Offset = "0x8")]
    private static TreePlaneLod[] _array;

    [Token(Token = "0x400612B")]
    [FieldOffset(Offset = "0x10")]
    private static Vector3[] _vertices;

    [Token(Token = "0x400612C")]
    [FieldOffset(Offset = "0x18")]
    private static Vector3[] _normals;

    [Token(Token = "0x400612D")]
    [FieldOffset(Offset = "0x20")]
    private static Vector4[] _tangents;

    [Token(Token = "0x400612E")]
    [FieldOffset(Offset = "0x28")]
    private static Vector2[] _uv;

    [Token(Token = "0x400612F")]
    [FieldOffset(Offset = "0x30")]
    private static Vector2[] _screenShift;

    [Token(Token = "0x4006130")]
    [FieldOffset(Offset = "0x38")]
    private static int[] _triangles;

    [Token(Token = "0x4006131")]
    [FieldOffset(Offset = "0x40")]
    private static Mesh _mesh;

    [Token(Token = "0x4006132")]
    [FieldOffset(Offset = "0x48")]
    private static Vector3 _bMin;

    [Token(Token = "0x4006133")]
    [FieldOffset(Offset = "0x54")]
    private static Vector3 _bMax;

    [Token(Token = "0x4006134")]
    [FieldOffset(Offset = "0x60")]
    private static bool _initialized;

    [Token(Token = "0x4006135")]
    [FieldOffset(Offset = "0x20")]
    public float Height;

    [Token(Token = "0x4006136")]
    [FieldOffset(Offset = "0x24")]
    public float Width;

    [Token(Token = "0x4006137")]
    [FieldOffset(Offset = "0x28")]
    public Material Mat;

    [Token(Token = "0x4006138")]
    [FieldOffset(Offset = "0x30")]
    private int _id;

    [Token(Token = "0x600695D")]
    [Address(RVA = "0x211E700", Offset = "0x211D100", VA = "0x18211E700")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600695D token=0x600695D RVA=0x211E700");
    }

    [Token(Token = "0x600695E")]
    [Address(RVA = "0x211E790", Offset = "0x211D190", VA = "0x18211E790")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600695E token=0x600695E RVA=0x211E790");
    }

    [Token(Token = "0x600695F")]
    [Address(RVA = "0x211FC90", Offset = "0x211E690", VA = "0x18211FC90")]
    private static void CalcBounds(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600695F token=0x600695F RVA=0x211FC90");
    }

    [Token(Token = "0x6006960")]
    [Address(RVA = "0x211FEB0", Offset = "0x211E8B0", VA = "0x18211FEB0")]
    private static void UpdateMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006960 token=0x6006960 RVA=0x211FEB0");
    }

    [Token(Token = "0x6006961")]
    [Address(RVA = "0x211FF50", Offset = "0x211E950", VA = "0x18211FF50")]
    private void OnBecameVisible()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006961 token=0x6006961 RVA=0x211FF50");
    }

    [Token(Token = "0x6006962")]
    [Address(RVA = "0x21200B0", Offset = "0x211EAB0", VA = "0x1821200B0")]
    private void OnBecameInvisible()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006962 token=0x6006962 RVA=0x21200B0");
    }

    [Token(Token = "0x6006963")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public TreePlaneLod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006963 token=0x6006963 RVA=0x6C3700");
    }

    [Token(Token = "0x6006964")]
    [Address(RVA = "0x2120210", Offset = "0x211EC10", VA = "0x182120210")]
    static TreePlaneLod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006964 token=0x6006964 RVA=0x2120210");
    }
}
