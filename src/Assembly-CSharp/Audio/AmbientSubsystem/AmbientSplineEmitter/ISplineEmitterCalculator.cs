// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem.AmbientSplineEmitter;

[Token(Token = "0x20012C0")]
public interface ISplineEmitterCalculator
{
	[Token(Token = "0x60079F5")]
	void Init(Transform target);

	[Token(Token = "0x60079F6")]
	void Tick();

	[Token(Token = "0x60079F7")]
	void LateTick(float dt = 1f);
}
