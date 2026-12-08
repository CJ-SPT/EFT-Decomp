// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InputSystem;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI.Builds;

[Token(Token = "0x20040B7")]
public sealed class EditBuildNameWindow : Window<EditBuildNameWindowContext>
{
    [Token(Token = "0x40150C1")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private ValidationInputField _inputField;

    [Token(Token = "0x40150C2")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private DefaultUIButton _saveButtonSpawner;

    [Token(Token = "0x40150C3")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private TextMeshProUGUI _placeholderText;

    [Token(Token = "0x17003DA1")]
    protected override bool ShowOnTop
    {
        [Token(Token = "0x6018AFE")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "35")]
        get
        {
            // Reimplemented token=0x06018AFE nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6018AFF")]
    [Address(RVA = "0x1985490", Offset = "0x1983E90", VA = "0x181985490", Slot = "36")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AFF token=0x6018AFF RVA=0x1985490");
    }

    [Token(Token = "0x6018B00")]
    [Address(RVA = "0x1985560", Offset = "0x1983F60", VA = "0x181985560")]
    public EditBuildNameWindowContext Show(string savedName, string caption, string placeholderText)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B00 token=0x6018B00 RVA=0x1985560");
    }

    [Token(Token = "0x6018B01")]
    [Address(RVA = "0x1985750", Offset = "0x1984150", VA = "0x181985750")]
    private void InputFieldValueChanged(bool hasError)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B01 token=0x6018B01 RVA=0x1985750");
    }

    [Token(Token = "0x6018B02")]
    [Address(RVA = "0x1985790", Offset = "0x1984190", VA = "0x181985790")]
    private void Apply()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B02 token=0x6018B02 RVA=0x1985790");
    }

    [Token(Token = "0x6018B03")]
    [Address(RVA = "0x1985850", Offset = "0x1984250", VA = "0x181985850", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B03 token=0x6018B03 RVA=0x1985850");
    }

    [Token(Token = "0x6018B04")]
    [Address(RVA = "0x1985980", Offset = "0x1984380", VA = "0x181985980")]
    public EditBuildNameWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B04 token=0x6018B04 RVA=0x1985980");
    }
}
