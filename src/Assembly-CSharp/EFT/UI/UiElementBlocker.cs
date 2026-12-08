// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003CA1")]
public sealed class UiElementBlocker : MonoBehaviour
{
    [Token(Token = "0x4013935")]
    private const string COMMON_BLOCK_SOURCE = "Common";

    [Token(Token = "0x4013936")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private CanvasGroup Group;

    [Token(Token = "0x4013937")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Graphic Graphic;

    [Token(Token = "0x4013938")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private HoverTooltipAreaBase Tooltip;

    [Token(Token = "0x4013939")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly Dictionary<string, string> _blockReasons;

    [Token(Token = "0x401393A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private string _currentReason;

    [Token(Token = "0x401393B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private bool _isBlocking;

    [Token(Token = "0x17003A93")]
    public Transform Container
    {
        [Token(Token = "0x60170C8")]
        [Address(RVA = "0xDC8C10", Offset = "0xDC7610", VA = "0x180DC8C10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170C8 token=0x60170C8 RVA=0xDC8C10"); }
    }

    [Token(Token = "0x17003A94")]
    public bool IsBlocking
    {
        [Token(Token = "0x60170C9")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
        get
        {
            // Reimplemented token=0x060170C9 nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isBlocking;
        }
    }

    [Token(Token = "0x60170CA")]
    [Address(RVA = "0x175A270", Offset = "0x1758C70", VA = "0x18175A270")]
    public void StartBlock([Optional] string blockSource)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170CA token=0x60170CA RVA=0x175A270");
    }

    [Token(Token = "0x60170CB")]
    [Address(RVA = "0x175A2D0", Offset = "0x1758CD0", VA = "0x18175A2D0")]
    public void SetBlock(bool block, [Optional] string reasonKey, [Optional] string blockSource)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170CB token=0x60170CB RVA=0x175A2D0");
    }

    [Token(Token = "0x60170CC")]
    public bool TryGetTooltip<T>(out T tooltip)
        where T : HoverTooltipAreaBase
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170CC token=0x60170CC RVA=unavailable");
    }

    [Token(Token = "0x60170CD")]
    [Address(RVA = "0x175A300", Offset = "0x1758D00", VA = "0x18175A300")]
    public void StartBlock(string reason, string blockSource)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170CD token=0x60170CD RVA=0x175A300");
    }

    [Token(Token = "0x60170CE")]
    [Address(RVA = "0x175A5F0", Offset = "0x1758FF0", VA = "0x18175A5F0")]
    public void RemoveBlock([Optional] string blockSource)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170CE token=0x60170CE RVA=0x175A5F0");
    }

    [Token(Token = "0x60170CF")]
    [Address(RVA = "0x175AC20", Offset = "0x1759620", VA = "0x18175AC20")]
    public UiElementBlocker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170CF token=0x60170CF RVA=0x175AC20");
    }
}
