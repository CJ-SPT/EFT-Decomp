// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Vaulting.Debug.Models;
using Il2CppDummyDll;

namespace EFT.Vaulting.Debug.View;

[Token(Token = "0x2002869")]
public interface IAutomaticVaultingPageView : IVaultingDebugPageView
{
    [Token(Token = "0x140002FC")]
    event Action<bool> OnClickAutomaticVaultToggle;

    [Token(Token = "0x140002FD")]
    event Action<bool> OnClickAutomaticClimbToggle;

    [Token(Token = "0x140002FE")]
    event Action OnClickBackButton;

    [Token(Token = "0x140002FF")]
    event Action OnClickSublitButton;

    [Token(Token = "0x600FCF8")]
    void SetParameters(AutomaticVaultingDataModel model);

    [Token(Token = "0x600FCF9")]
    bool TryUpdateGridOptions(out AutomaticVaultingDataModel model);
}
