// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.RocketLauncher.Explosion;

[Token(Token = "0x200414B")]
public interface IExplosionModel
{
	[Token(Token = "0x14000507")]
	event Action OnExplosionCompleatedEvent;

	[Token(Token = "0x6018E23")]
	IEnumerator Explode(Vector3 epicenter);

	[Token(Token = "0x6018E24")]
	void Dispose();
}
