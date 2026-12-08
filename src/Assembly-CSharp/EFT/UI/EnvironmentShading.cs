// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003817")]
public sealed class EnvironmentShading : SerializedMonoBehaviour
{
    [Token(Token = "0x4012083")]
    private const float STANDARD_TRANSITION = 0.8f;

    [Token(Token = "0x4012084")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Dictionary<EShadingType, CanvasGroup> _environmentShadings;

    [Token(Token = "0x4012085")]
    [FieldOffset(Offset = "0x68")]
    private bool _currentVisibility;

    [Token(Token = "0x4012086")]
    [FieldOffset(Offset = "0x70")]
    private CanvasGroup _currentShading;

    [Token(Token = "0x4012087")]
    [FieldOffset(Offset = "0x78")]
    private EShadingType _currentShadingType;

    [Token(Token = "0x6015783")]
    [Address(RVA = "0x14E2C50", Offset = "0x14E1650", VA = "0x1814E2C50")]
    public void SetDefaultShading(CanvasGroup canvasGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015783 token=0x6015783 RVA=0x14E2C50");
    }

    [Token(Token = "0x6015784")]
    [Address(RVA = "0x14E2F10", Offset = "0x14E1910", VA = "0x1814E2F10")]
    public void ResetShading()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015784 token=0x6015784 RVA=0x14E2F10");
    }

    [Token(Token = "0x6015785")]
    [Address(RVA = "0x14E2F20", Offset = "0x14E1920", VA = "0x1814E2F20")]
    public void SetShading(EShadingType type, bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015785 token=0x6015785 RVA=0x14E2F20");
    }

    [Token(Token = "0x6015786")]
    [Address(RVA = "0x14E3250", Offset = "0x14E1C50", VA = "0x1814E3250")]
    public void SetShadingVisibility(bool visible, float duration = 0.8f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015786 token=0x6015786 RVA=0x14E3250");
    }

    [Token(Token = "0x6015787")]
    [Address(RVA = "0x14E34C0", Offset = "0x14E1EC0", VA = "0x1814E34C0")]
    private static void DisableCanvasGroup(CanvasGroup canvasGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015787 token=0x6015787 RVA=0x14E34C0");
    }

    [Token(Token = "0x6015788")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public EnvironmentShading()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015788 token=0x6015788 RVA=0x6C3700");
    }
}
