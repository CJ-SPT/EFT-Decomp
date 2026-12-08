// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003974")]
public class LocalizationButtonCap : UIElement
{
    [Token(Token = "0x4012810")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private UIAnimatedToggleSpawner _toggleSpawner;

    [Token(Token = "0x4012811")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x4012812")]
    [FieldOffset(Offset = "0x80")]
    private Action<bool> _onClick;

    [Token(Token = "0x4012813")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private CanvasGroup CanvasGroup__BackingField;

    [Token(Token = "0x170038FB")]
    public CanvasGroup CanvasGroup
    {
        [Token(Token = "0x6015F87")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06015F87 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanvasGroup__BackingField;
        }
        [Token(Token = "0x6015F88")]
        [Address(RVA = "0x7229E0", Offset = "0x7213E0", VA = "0x1807229E0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F88 token=0x6015F88 RVA=0x7229E0"); }
    }

    [Token(Token = "0x6015F89")]
    [Address(RVA = "0x15BB1B0", Offset = "0x15B9BB0", VA = "0x1815BB1B0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F89 token=0x6015F89 RVA=0x15BB1B0");
    }

    [Token(Token = "0x6015F8A")]
    [Address(RVA = "0x15BB310", Offset = "0x15B9D10", VA = "0x1815BB310")]
    private void OnClickHandler(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F8A token=0x6015F8A RVA=0x15BB310");
    }

    [Token(Token = "0x6015F8B")]
    [Address(RVA = "0x15BB3F0", Offset = "0x15B9DF0", VA = "0x1815BB3F0")]
    public void Show(Action<bool> onClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F8B token=0x6015F8B RVA=0x15BB3F0");
    }

    [Token(Token = "0x6015F8C")]
    [Address(RVA = "0x15BB4D0", Offset = "0x15B9ED0", VA = "0x1815BB4D0")]
    public void SetLoadedStatus(string text, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F8C token=0x6015F8C RVA=0x15BB4D0");
    }

    [Token(Token = "0x6015F8D")]
    [Address(RVA = "0x15BB560", Offset = "0x15B9F60", VA = "0x1815BB560")]
    public void SetToggle(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F8D token=0x6015F8D RVA=0x15BB560");
    }

    [Token(Token = "0x6015F8E")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public LocalizationButtonCap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F8E token=0x6015F8E RVA=0xBD6320");
    }
}
