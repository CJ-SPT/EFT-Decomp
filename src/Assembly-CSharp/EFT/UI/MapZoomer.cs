// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003671")]
public class MapZoomer : MonoBehaviour
{
    [Token(Token = "0x40116D5")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private float minCof;

    [Token(Token = "0x40116D6")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    private float maxCof;

    [Token(Token = "0x40116D7")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private float scrollSensitivity;

    [Token(Token = "0x40116D8")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private GameObject _fullMap;

    [Token(Token = "0x40116D9")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Scrollbar _zoomScroll;

    [Token(Token = "0x40116DA")]
    [FieldOffset(Offset = "0x40")]
    private RectTransform _mapTransform;

    [Token(Token = "0x40116DB")]
    [FieldOffset(Offset = "0x48")]
    private Vector3 positionDelta;

    [Token(Token = "0x40116DC")]
    [FieldOffset(Offset = "0x54")]
    private Vector3 previousScale;

    [Token(Token = "0x40116DD")]
    [FieldOffset(Offset = "0x60")]
    private float _minZoom;

    [Token(Token = "0x40116DE")]
    [FieldOffset(Offset = "0x64")]
    private float _maxZoom;

    [Token(Token = "0x40116DF")]
    [FieldOffset(Offset = "0x68")]
    private float locationCoefficient;

    [Token(Token = "0x6014DAB")]
    [Address(RVA = "0x14248A0", Offset = "0x14232A0", VA = "0x1814248A0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DAB token=0x6014DAB RVA=0x14248A0");
    }

    [Token(Token = "0x6014DAC")]
    [Address(RVA = "0x1424D60", Offset = "0x1423760", VA = "0x181424D60")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DAC token=0x6014DAC RVA=0x1424D60");
    }

    [Token(Token = "0x6014DAD")]
    [Address(RVA = "0x14251F0", Offset = "0x1423BF0", VA = "0x1814251F0")]
    private Vector3 CorrectPosition(float h, float v)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DAD token=0x6014DAD RVA=0x14251F0");
    }

    [Token(Token = "0x6014DAE")]
    [Address(RVA = "0x1425820", Offset = "0x1424220", VA = "0x181425820")]
    public MapZoomer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DAE token=0x6014DAE RVA=0x1425820");
    }
}
