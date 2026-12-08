// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A29")]
public sealed class ScreenPositionAnchor : MonoBehaviour
{
    [Token(Token = "0x2003A2A")]
    private enum EAnchorType
    {
        [Token(Token = "0x4012C5D")]
        RelativeByHeight,

        [Token(Token = "0x4012C5E")]
        RelativeByWidth,

        [Token(Token = "0x4012C5F")]
        Absolute,
    }

    [Token(Token = "0x4012C56")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Camera _camera;

    [Token(Token = "0x4012C57")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private EAnchorType _type;

    [Token(Token = "0x4012C58")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private TextAnchor _alignment;

    [Token(Token = "0x4012C59")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Vector2 _position;

    [Token(Token = "0x4012C5A")]
    [FieldOffset(Offset = "0x38")]
    private int _screenHeight;

    [Token(Token = "0x4012C5B")]
    [FieldOffset(Offset = "0x3C")]
    private int _screenWidth;

    [Token(Token = "0x60163F8")]
    [Address(RVA = "0x1610520", Offset = "0x160EF20", VA = "0x181610520")]
    public void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163F8 token=0x60163F8 RVA=0x1610520");
    }

    [Token(Token = "0x60163F9")]
    [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
    public void SetCamera(Camera newCam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163F9 token=0x60163F9 RVA=0x710A20");
    }

    [Token(Token = "0x60163FA")]
    [Address(RVA = "0x1610530", Offset = "0x160EF30", VA = "0x181610530")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163FA token=0x60163FA RVA=0x1610530");
    }

    [Token(Token = "0x60163FB")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ScreenPositionAnchor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163FB token=0x60163FB RVA=0x6C3700");
    }
}
