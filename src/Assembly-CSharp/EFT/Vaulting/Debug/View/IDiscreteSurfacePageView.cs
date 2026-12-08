// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Vaulting.Debug.Models;
using Il2CppDummyDll;

namespace EFT.Vaulting.Debug.View;

[Token(Token = "0x200286B")]
public interface IDiscreteSurfacePageView : IVaultingDebugPageView
{
    [Token(Token = "0x14000303")]
    event Action OnNeedUpdateData;

    [Token(Token = "0x14000304")]
    event Action OnClickSubmitButton;

    [Token(Token = "0x14000305")]
    event Action OnClickBackButton;

    [Token(Token = "0x600FD13")]
    void SetParameters(DiscreteSurfaceDataModel model);

    [Token(Token = "0x600FD14")]
    bool TryUpdateGridOptions(out DiscreteSurfaceDataModel model);
}
