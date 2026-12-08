// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003729")]
public sealed class ClientWatermark : UIElement
{
    [Token(Token = "0x4011AB5")]
    private const float MOVEMENT_DELAY = 4f;

    [Token(Token = "0x4011AB6")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _label;

    [Token(Token = "0x4011AB7")]
    [FieldOffset(Offset = "0x78")]
    private Profile _profile;

    [Token(Token = "0x4011AB8")]
    [FieldOffset(Offset = "0x80")]
    private Coroutine _watermarkCoroutine;

    [Token(Token = "0x6015228")]
    [Address(RVA = "0x1479420", Offset = "0x1477E20", VA = "0x181479420")]
    public void Show(Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015228 token=0x6015228 RVA=0x1479420");
    }

    [Token(Token = "0x6015229")]
    [Address(RVA = "0x14794E0", Offset = "0x1477EE0", VA = "0x1814794E0")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015229 token=0x6015229 RVA=0x14794E0");
    }

    [Token(Token = "0x601522A")]
    [Address(RVA = "0x1479530", Offset = "0x1477F30", VA = "0x181479530")]
    private void StartRandomWatermarkPlacement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601522A token=0x601522A RVA=0x1479530");
    }

    [Token(Token = "0x601522B")]
    [Address(RVA = "0x1479CB0", Offset = "0x14786B0", VA = "0x181479CB0")]
    private static Vector2 GetRandomScreenPoint(int screenHeight, int screenWidth, int rectHeight, int rectWidth)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601522B token=0x601522B RVA=0x1479CB0");
    }

    [Token(Token = "0x601522C")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public ClientWatermark()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601522C token=0x601522C RVA=0xBD6320");
    }
}
