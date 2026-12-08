// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20037E3")]
public class TransformClampedTranslateController : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x20037E4")]
    public class CameraPoint
    {
        [Token(Token = "0x4011FBE")]
        [FieldOffset(Offset = "0x10")]
        public string Key;

        [Token(Token = "0x4011FBF")]
        [FieldOffset(Offset = "0x18")]
        public Transform DefaultPosition;

        [Token(Token = "0x4011FC0")]
        [FieldOffset(Offset = "0x20")]
        public Transform MinPosition;

        [Token(Token = "0x4011FC1")]
        [FieldOffset(Offset = "0x28")]
        public Transform MaxPosition;

        [Token(Token = "0x60156B6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public CameraPoint()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156B6 token=0x60156B6 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4011FB8")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private CameraPoint[] _points;

    [Token(Token = "0x4011FB9")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Transform _moveTransform;

    [Token(Token = "0x4011FBA")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _speed;

    [Token(Token = "0x4011FBB")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _forceMul;

    [Token(Token = "0x4011FBC")]
    [FieldOffset(Offset = "0x38")]
    private CameraPoint _currentPoint;

    [Token(Token = "0x4011FBD")]
    [FieldOffset(Offset = "0x40")]
    private float _force;

    [Token(Token = "0x60156B1")]
    [Address(RVA = "0x14D4EC0", Offset = "0x14D38C0", VA = "0x1814D4EC0")]
    public void SelectPoint(string key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156B1 token=0x60156B1 RVA=0x14D4EC0");
    }

    [Token(Token = "0x60156B2")]
    [Address(RVA = "0x14D50D0", Offset = "0x14D3AD0", VA = "0x1814D50D0")]
    public void Translate(int side)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156B2 token=0x60156B2 RVA=0x14D50D0");
    }

    [Token(Token = "0x60156B3")]
    [Address(RVA = "0x14D5350", Offset = "0x14D3D50", VA = "0x1814D5350")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156B3 token=0x60156B3 RVA=0x14D5350");
    }

    [Token(Token = "0x60156B4")]
    [Address(RVA = "0x14D5380", Offset = "0x14D3D80", VA = "0x1814D5380")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156B4 token=0x60156B4 RVA=0x14D5380");
    }

    [Token(Token = "0x60156B5")]
    [Address(RVA = "0x14D5500", Offset = "0x14D3F00", VA = "0x1814D5500")]
    public TransformClampedTranslateController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156B5 token=0x60156B5 RVA=0x14D5500");
    }
}
