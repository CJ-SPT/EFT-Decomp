// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Features.CustomLights;
using RenderStackStructure.PbrSkyStructure;
using UnityEngine;

[Token(Token = "0x2000DB4")]
[ExecuteInEditMode]
public class DynamicFakeGI : MonoBehaviour
{
    [Token(Token = "0x400539C")]
    [FieldOffset(Offset = "0x20")]
    private Light light;

    [Token(Token = "0x400539D")]
    [FieldOffset(Offset = "0x28")]
    private RenderStackStructure.Features.CustomLights.AreaLight areaLight;

    [Token(Token = "0x400539E")]
    [FieldOffset(Offset = "0x30")]
    private Color finalColor;

    [Token(Token = "0x400539F")]
    [FieldOffset(Offset = "0x40")]
    private float h;

    [Token(Token = "0x40053A0")]
    [FieldOffset(Offset = "0x44")]
    private float s;

    [Token(Token = "0x40053A1")]
    [FieldOffset(Offset = "0x48")]
    private float v;

    [Token(Token = "0x40053A2")]
    [FieldOffset(Offset = "0x4C")]
    private float ambientColorResult;

    [Token(Token = "0x40053A3")]
    [FieldOffset(Offset = "0x50")]
    private IPbrSky _sky;

    [Token(Token = "0x40053A4")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private float intensityMultiplier;

    [Token(Token = "0x40053A5")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    private float lightSubtract;

    [Token(Token = "0x40053A6")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Color hue;

    [Token(Token = "0x40053A7")]
    [FieldOffset(Offset = "0x70")]
    [Range(0f, 1f)]
    public float minMaxWeatherInfluenceAmount;

    [Token(Token = "0x6005DA8")]
    [Address(RVA = "0x1FC41E0", Offset = "0x1FC2BE0", VA = "0x181FC41E0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DA8 token=0x6005DA8 RVA=0x1FC41E0");
    }

    [Token(Token = "0x6005DA9")]
    [Address(RVA = "0x1FC44A0", Offset = "0x1FC2EA0", VA = "0x181FC44A0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DA9 token=0x6005DA9 RVA=0x1FC44A0");
    }

    [Token(Token = "0x6005DAA")]
    [Address(RVA = "0x1FC4790", Offset = "0x1FC3190", VA = "0x181FC4790")]
    public DynamicFakeGI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DAA token=0x6005DAA RVA=0x1FC4790");
    }
}
