// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem.Data;

[Token(Token = "0x20012A8")]
public interface ISeasonSoundStorage<in T> where T : Enum
{
	[Token(Token = "0x60079BD")]
	bool TryGetClip(ESeasonStatus seasonStatus, T type, EnvironmentType environment, out AudioClip clip);
}
