// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using Il2CppDummyDll;

namespace ChatShared;

[Token(Token = "0x2001071")]
[ChatRPC]
[Obfuscation(Exclude = true)]
public interface IChatHandle
{
	[Token(Token = "0x6006D85")]
	void Send(string text);

	[Token(Token = "0x6006D86")]
	void Replay(string text, string replayMessageId);

	[Token(Token = "0x6006D87")]
	void Close(Action callback);
}
