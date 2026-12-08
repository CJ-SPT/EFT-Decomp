// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.CameraControl;
using Il2CppDummyDll;
using JetBrains.Annotations;
using RenderStackStructure.FlaresStructure;
using UnityEngine;

namespace EFT.Visual;

[Token(Token = "0x20022F7")]
public class IkLight : MonoBehaviour
{
    [Token(Token = "0x400C87A")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [CanBeNull]
    public Light Light;

    [Token(Token = "0x400C87B")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [CanBeNull]
    public FlareLight FlareLight;

    [Token(Token = "0x400C87C")]
    [FieldOffset(Offset = "0x30")]
    private float _prevIntensity;

    [Token(Token = "0x17001FE3")]
    private ICameraManager CameraManager
    {
        [Token(Token = "0x600DF92")]
        [Address(RVA = "0xC61D70", Offset = "0xC60770", VA = "0x180C61D70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF92 token=0x600DF92 RVA=0xC61D70"); }
    }

    [Token(Token = "0x17001FE4")]
    private IOpticCameraManager OpticCameraManager
    {
        [Token(Token = "0x600DF93")]
        [Address(RVA = "0xC61D80", Offset = "0xC60780", VA = "0x180C61D80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF93 token=0x600DF93 RVA=0xC61D80"); }
    }

    [Token(Token = "0x600DF94")]
    [Address(RVA = "0xC61DD0", Offset = "0xC607D0", VA = "0x180C61DD0")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF94 token=0x600DF94 RVA=0xC61DD0");
    }

    [Token(Token = "0x600DF95")]
    [Address(RVA = "0xC61FB0", Offset = "0xC609B0", VA = "0x180C61FB0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF95 token=0x600DF95 RVA=0xC61FB0");
    }

    [Token(Token = "0x600DF96")]
    [Address(RVA = "0xC62140", Offset = "0xC60B40", VA = "0x180C62140")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF96 token=0x600DF96 RVA=0xC62140");
    }

    [Token(Token = "0x600DF97")]
    [Address(RVA = "0xC622B0", Offset = "0xC60CB0", VA = "0x180C622B0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF97 token=0x600DF97 RVA=0xC622B0");
    }

    [Token(Token = "0x600DF98")]
    [Address(RVA = "0xC62420", Offset = "0xC60E20", VA = "0x180C62420")]
    private void OnPreCullLight(Camera cam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF98 token=0x600DF98 RVA=0xC62420");
    }

    [Token(Token = "0x600DF99")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public IkLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF99 token=0x600DF99 RVA=0x6C3700");
    }
}
