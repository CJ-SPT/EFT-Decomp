// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.UI.Health;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20036BF")]
public class HealingLimbView : UIElement
{
    [Token(Token = "0x4011857")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private BodyPartView _bodyPartView;

    [Token(Token = "0x4011858")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x170036E8")]
    public BodyPartView BodyPartView
    {
        [Token(Token = "0x6014F59")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x06014F59 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._bodyPartView;
        }
    }

    [Token(Token = "0x6014F5A")]
    [Address(RVA = "0x144B210", Offset = "0x1449C10", VA = "0x18144B210")]
    public void SetBackgroundColor(Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F5A token=0x6014F5A RVA=0x144B210");
    }

    [Token(Token = "0x6014F5B")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public HealingLimbView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F5B token=0x6014F5B RVA=0xBD6320");
    }
}
