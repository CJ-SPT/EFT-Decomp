// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using Il2CppDummyDll;
using UnityEngine;

namespace Comfort.Common;

[Token(Token = "0x20000CE")]
public interface IUnityScheduller
{
	[Token(Token = "0x1400000F")]
	event Action Event;

	[Token(Token = "0x60003D5")]
	Coroutine StartCoroutine(IEnumerator enumerator);
}
