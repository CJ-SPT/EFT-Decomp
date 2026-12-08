// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.Game.Spawning;

[Token(Token = "0x2003234")]
public interface ISpawnPointsCollection : IReadOnlyCollection<ISpawnPoint>, IEnumerable<ISpawnPoint>, IEnumerable
{
	[Token(Token = "0x60130D3")]
	ISpawnPoint CreateSpawnPoint(SpawnPointParams @params);

	[Token(Token = "0x60130D4")]
	void DestroySpawnPoint(ISpawnPoint spawnPoint);

	[Token(Token = "0x60130D5")]
	bool TryGetSpawnPointById(string id, out ISpawnPoint spawnPoint);

	[Token(Token = "0x60130D6")]
	void Validate();
}
