// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20020A5")]
public interface ILocalizationLoader
{
	[Token(Token = "0x600D2EA")]
	Task LoadMainMenuLocale([Optional] string locale);

	[Token(Token = "0x600D2EB")]
	Task LoadLocale([Optional] string locale);
}
