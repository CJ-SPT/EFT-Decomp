// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003D01")]
public sealed class TraderDialogConfirmationWindow : DialogWindow<DialogWindowContext>
{
    [Token(Token = "0x4013B27")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Image _leftImage;

    [Token(Token = "0x4013B28")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private Image _rightImage;

    [Token(Token = "0x4013B29")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private Image _leftMask;

    [Token(Token = "0x4013B2A")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private Image _rightMask;

    [Token(Token = "0x4013B2B")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private TextMeshProUGUI _confirmationText;

    [Token(Token = "0x4013B2C")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private DialogConfirmationWindowConfig _confirmationConfig;

    [Token(Token = "0x4013B2D")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private float _maskFadeDuration;

    [Token(Token = "0x4013B2E")]
    [FieldOffset(Offset = "0x114")]
    [SerializeField]
    private float _maskAlpha;

    [Token(Token = "0x17003ACA")]
    protected override bool DragEnabled
    {
        [Token(Token = "0x60172FF")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "33")]
        get
        {
            // Reimplemented token=0x060172FF nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6017300")]
    [Address(RVA = "0x1782620", Offset = "0x1781020", VA = "0x181782620")]
    public DialogWindowContext Show(string selectionKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017300 token=0x6017300 RVA=0x1782620");
    }

    [Token(Token = "0x6017301")]
    [Address(RVA = "0x1782D80", Offset = "0x1781780", VA = "0x181782D80")]
    private void ApplyEntry(DialogConfirmationWindowConfig.Entry entry)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017301 token=0x6017301 RVA=0x1782D80");
    }

    [Token(Token = "0x6017302")]
    [Address(RVA = "0x1783090", Offset = "0x1781A90", VA = "0x181783090")]
    private void OnAcceptHoverIn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017302 token=0x6017302 RVA=0x1783090");
    }

    [Token(Token = "0x6017303")]
    [Address(RVA = "0x17830B0", Offset = "0x1781AB0", VA = "0x1817830B0")]
    private void OnAcceptHoverOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017303 token=0x6017303 RVA=0x17830B0");
    }

    [Token(Token = "0x6017304")]
    [Address(RVA = "0x17830D0", Offset = "0x1781AD0", VA = "0x1817830D0")]
    private void OnCancelHoverIn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017304 token=0x6017304 RVA=0x17830D0");
    }

    [Token(Token = "0x6017305")]
    [Address(RVA = "0x17830F0", Offset = "0x1781AF0", VA = "0x1817830F0")]
    private void OnCancelHoverOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017305 token=0x6017305 RVA=0x17830F0");
    }

    [Token(Token = "0x6017306")]
    [Address(RVA = "0x1783110", Offset = "0x1781B10", VA = "0x181783110")]
    private void FadeMask(Image mask, float toAlpha)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017306 token=0x6017306 RVA=0x1783110");
    }

    [Token(Token = "0x6017307")]
    [Address(RVA = "0x17832A0", Offset = "0x1781CA0", VA = "0x1817832A0")]
    public TraderDialogConfirmationWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017307 token=0x6017307 RVA=0x17832A0");
    }
}
