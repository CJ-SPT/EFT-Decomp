// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT.InputSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x200368A")]
public sealed class UnknownErrorScreen : UIInputNode
{
    [Token(Token = "0x4011749")]
    private const string DEFAULT_HEADER = "ERROR";

    [Token(Token = "0x401174A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private Action _acceptCallback;

    [Token(Token = "0x401174B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private IDisposable _windowInput;

    [Token(Token = "0x401174C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private bool _shown;

    [Token(Token = "0x401174D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private CustomTextMeshProUGUI _errorHeader;

    [Token(Token = "0x401174E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private CustomTextMeshProUGUI _errorMessage;

    [Token(Token = "0x401174F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private CustomTextMeshProUGUI _errorDescription;

    [Token(Token = "0x4011750")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private DefaultUIButton _closeButton;

    [Token(Token = "0x4011751")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private DefaultUIButton _copyButton;

    [Token(Token = "0x6014E1B")]
    [Address(RVA = "0x142C1A0", Offset = "0x142ABA0", VA = "0x18142C1A0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E1B token=0x6014E1B RVA=0x142C1A0");
    }

    [Token(Token = "0x6014E1C")]
    [Address(RVA = "0x142C240", Offset = "0x142AC40", VA = "0x18142C240")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E1C token=0x6014E1C RVA=0x142C240");
    }

    [Token(Token = "0x6014E1D")]
    [Address(RVA = "0x142C240", Offset = "0x142AC40", VA = "0x18142C240")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E1D token=0x6014E1D RVA=0x142C240");
    }

    [Token(Token = "0x6014E1E")]
    [Address(RVA = "0x142C2F0", Offset = "0x142ACF0", VA = "0x18142C2F0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E1E token=0x6014E1E RVA=0x142C2F0");
    }

    [Token(Token = "0x6014E1F")]
    [Address(RVA = "0x142C340", Offset = "0x142AD40", VA = "0x18142C340")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E1F token=0x6014E1F RVA=0x142C340");
    }

    [Token(Token = "0x6014E20")]
    [Address(RVA = "0x142C450", Offset = "0x142AE50", VA = "0x18142C450")]
    public void Show(string header, string message, string fullDescription, [Optional] Action acceptCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E20 token=0x6014E20 RVA=0x142C450");
    }

    [Token(Token = "0x6014E21")]
    [Address(RVA = "0x142C820", Offset = "0x142B220", VA = "0x18142C820", Slot = "10")]
    protected override void TranslateInput(List<ECommand> commands, ref float[] axes, ref ECursorResult shouldLockCursor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E21 token=0x6014E21 RVA=0x142C820");
    }

    [Token(Token = "0x6014E22")]
    [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E22 token=0x6014E22 RVA=0x90B070");
    }

    [Token(Token = "0x6014E23")]
    [Address(RVA = "0x142C8A0", Offset = "0x142B2A0", VA = "0x18142C8A0", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E23 token=0x6014E23 RVA=0x142C8A0");
    }

    [Token(Token = "0x6014E24")]
    [Address(RVA = "0x142C900", Offset = "0x142B300", VA = "0x18142C900", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E24 token=0x6014E24 RVA=0x142C900");
    }

    [Token(Token = "0x6014E25")]
    [Address(RVA = "0x142CAA0", Offset = "0x142B4A0", VA = "0x18142CAA0")]
    private void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E25 token=0x6014E25 RVA=0x142CAA0");
    }

    [Token(Token = "0x6014E26")]
    [Address(RVA = "0x142CB40", Offset = "0x142B540", VA = "0x18142CB40")]
    private void CopyToClipboard()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E26 token=0x6014E26 RVA=0x142CB40");
    }

    [Token(Token = "0x6014E27")]
    [Address(RVA = "0xDC8C00", Offset = "0xDC7600", VA = "0x180DC8C00")]
    public UnknownErrorScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E27 token=0x6014E27 RVA=0xDC8C00");
    }
}
