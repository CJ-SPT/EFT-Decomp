// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Vaulting.Debug.Models;
using Il2CppDummyDll;

namespace EFT.Vaulting.Debug.View;

[Token(Token = "0x2002867")]
public interface IApproximationVaultingPageView : IVaultingDebugPageView
{
	[Token(Token = "0x140002F6")]
	event Action OnClickSubmitButtonEvent;

	[Token(Token = "0x140002F7")]
	event Action OnClickBackButtonEvent;

	[Token(Token = "0x600FCD6")]
	void SetParameters(ApproximationVaultingDataModel model);

	[Token(Token = "0x600FCD7")]
	bool TryToApplyParameters(out ApproximationVaultingDataModel newModel);
}
