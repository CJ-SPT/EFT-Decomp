// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.Game.Spawning;

[Token(Token = "0x2003230")]
public interface IPlayersCollection : IEnumerable<IPlayer>, IEnumerable
{
	[Token(Token = "0x140003D8")]
	event Action<IPlayer> OnPersonAdd;
}
