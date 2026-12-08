// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200077D")]
[ExecuteInEditMode]
public class CheatShotLogVisualizer : MonoBehaviour
{
    [Token(Token = "0x4002C51")]
    [FieldOffset(Offset = "0x20")]
    private Vector3 _aggressorPosition;

    [Token(Token = "0x4002C52")]
    [FieldOffset(Offset = "0x2C")]
    private Vector3 _shotStart;

    [Token(Token = "0x4002C53")]
    [FieldOffset(Offset = "0x38")]
    private Vector3 _shotEnd;

    [Token(Token = "0x4002C54")]
    [FieldOffset(Offset = "0x44")]
    private Vector3 _victimPosition;

    [Token(Token = "0x4002C55")]
    [FieldOffset(Offset = "0x50")]
    private Vector3 _victimPartPosition;

    [Token(Token = "0x4002C56")]
    [FieldOffset(Offset = "0x60")]
    private string _bodyPart;

    [Token(Token = "0x4002C57")]
    [FieldOffset(Offset = "0x68")]
    private Vector3[] _collisions;

    [Token(Token = "0x4002C58")]
    [FieldOffset(Offset = "0x70")]
    private Vector3[] _invalidCollisions;

    [Token(Token = "0x4002C59")]
    [FieldOffset(Offset = "0x78")]
    private float _distance;

    [Token(Token = "0x4002C5A")]
    [FieldOffset(Offset = "0x7C")]
    [SerializeField]
    private float _radius1;

    [Token(Token = "0x4002C5B")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private float _radius2;

    [Token(Token = "0x4002C5C")]
    [FieldOffset(Offset = "0x84")]
    [SerializeField]
    private float _radius3;

    [Token(Token = "0x6003612")]
    [Address(RVA = "0x1C42BF0", Offset = "0x1C415F0", VA = "0x181C42BF0")]
    public static CheatShotLogVisualizer Create(
        string name,
        Vector3 aggressorPosition,
        Vector3 shotDirection,
        Vector3 shotStart,
        Vector3 shotEnd,
        Vector3 victimPosition,
        Vector3 victimPartPosition,
        string bodyPart,
        Vector3[] collisions,
        Vector3[] invalidCollisions
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003612 token=0x6003612 RVA=0x1C42BF0");
    }

    [Token(Token = "0x6003613")]
    [Address(RVA = "0x1C42ED0", Offset = "0x1C418D0", VA = "0x181C42ED0")]
    public void Init(
        Vector3 aggressorPosition,
        Vector3 shotDirection,
        Vector3 shotStart,
        Vector3 shotEnd,
        Vector3 victimPosition,
        Vector3 victimPartPosition,
        string bodyPart,
        Vector3[] collisions,
        Vector3[] invalidCollisions
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003613 token=0x6003613 RVA=0x1C42ED0");
    }

    [Token(Token = "0x6003614")]
    [Address(RVA = "0x1C431C0", Offset = "0x1C41BC0", VA = "0x181C431C0")]
    public CheatShotLogVisualizer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003614 token=0x6003614 RVA=0x1C431C0");
    }
}
