// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.StencilShadowsStructure.SceneObjects;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x2003606")]
[ExecuteInEditMode]
[ScriptOrder(10000)]
public class DoorAmbuent : MonoBehaviour
{
    [Token(Token = "0x40114CB")]
    [FieldOffset(Offset = "0x20")]
    public RenderStackStructure.StencilShadowsStructure.SceneObjects.AnalyticSource Source;

    [Token(Token = "0x40114CC")]
    [FieldOffset(Offset = "0x28")]
    public Transform DoorTransform;

    [Token(Token = "0x40114CD")]
    [FieldOffset(Offset = "0x30")]
    public Door DoorScript;

    [Token(Token = "0x40114CE")]
    [FieldOffset(Offset = "0x38")]
    public float Angle;

    [Token(Token = "0x40114CF")]
    [FieldOffset(Offset = "0x3C")]
    public bool InvertDoorPosition;

    [Token(Token = "0x40114D0")]
    [FieldOffset(Offset = "0x3D")]
    public bool InvertDoorRotation;

    [Token(Token = "0x40114D1")]
    [FieldOffset(Offset = "0x3E")]
    public bool Rotate180;

    [Token(Token = "0x40114D2")]
    [FieldOffset(Offset = "0x40")]
    public float DoorShift;

    [Token(Token = "0x40114D3")]
    [FieldOffset(Offset = "0x44")]
    public float MinTurningOffAngle;

    [Token(Token = "0x40114D4")]
    [FieldOffset(Offset = "0x48")]
    public float MinDeltaAngle;

    [Token(Token = "0x40114D5")]
    [FieldOffset(Offset = "0x4C")]
    private float _lastAngle;

    [Token(Token = "0x40114D6")]
    [FieldOffset(Offset = "0x50")]
    private bool _doorTransformExists;

    [Token(Token = "0x40114D7")]
    [FieldOffset(Offset = "0x54")]
    private Quaternion _localRotation;

    [Token(Token = "0x40114D8")]
    [FieldOffset(Offset = "0x64")]
    private float _lastDoorShift;

    [Token(Token = "0x40114D9")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _doorPoses;

    [Token(Token = "0x40114DA")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _openingVals;

    [Token(Token = "0x6014B9E")]
    [Address(RVA = "0x13D6F20", Offset = "0x13D5920", VA = "0x1813D6F20")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B9E token=0x6014B9E RVA=0x13D6F20");
    }

    [Token(Token = "0x6014B9F")]
    [Address(RVA = "0x13D7000", Offset = "0x13D5A00", VA = "0x1813D7000")]
    public void PlacePerfect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B9F token=0x6014B9F RVA=0x13D7000");
    }

    [Token(Token = "0x6014BA0")]
    [Address(RVA = "0x13D7A70", Offset = "0x13D6470", VA = "0x1813D7A70")]
    private static Vector3 GetAxis(WorldInteractiveObject.EDoorAxis doorAxis)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BA0 token=0x6014BA0 RVA=0x13D7A70");
    }

    [Token(Token = "0x6014BA1")]
    [Address(RVA = "0x13D7B80", Offset = "0x13D6580", VA = "0x1813D7B80")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BA1 token=0x6014BA1 RVA=0x13D7B80");
    }

    [Token(Token = "0x6014BA2")]
    [Address(RVA = "0x13D8120", Offset = "0x13D6B20", VA = "0x1813D8120")]
    public DoorAmbuent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BA2 token=0x6014BA2 RVA=0x13D8120");
    }

    [Token(Token = "0x6014BA3")]
    [Address(RVA = "0x13D8180", Offset = "0x13D6B80", VA = "0x1813D8180")]
    static DoorAmbuent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BA3 token=0x6014BA3 RVA=0x13D8180");
    }
}
