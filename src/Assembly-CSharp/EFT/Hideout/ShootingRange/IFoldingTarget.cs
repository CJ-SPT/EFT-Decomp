// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Threading;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.Hideout.ShootingRange;

[Token(Token = "0x2002718")]
public interface IFoldingTarget
{
	[Token(Token = "0x600F410")]
	Task Fold(bool mute, CancellationToken token);

	[Token(Token = "0x600F411")]
	Task Unfold(bool mute, CancellationToken token);

	[Token(Token = "0x600F412")]
	Task Rocking(CancellationToken token);
}
