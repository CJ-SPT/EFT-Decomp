// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Comfort.Communication.Core;

[Token(Token = "0x20000B3")]
public interface ICommunicationErrorHandler
{
	[Token(Token = "0x6000372")]
	void Error(string message);

	[Token(Token = "0x6000373")]
	void Error(Exception e);

	[Token(Token = "0x6000374")]
	void ErrorFormat(string format, params object[] @params);
}
