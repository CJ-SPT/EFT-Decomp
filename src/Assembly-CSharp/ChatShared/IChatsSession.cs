// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using Comfort.Common;
using Il2CppDummyDll;

namespace ChatShared;

[Token(Token = "0x200106E")]
[ChatRPC]
[Obfuscation(Exclude = true)]
public interface IChatsSession
{
	[Token(Token = "0x6006D78")]
	void Start(IChatMember member, Callback<IChatHandle, ChatInfo> callback);

	[Token(Token = "0x6006D79")]
	void Start(IChatMember member, string chatId, Callback<IChatHandle, ChatInfo> callback);

	[Token(Token = "0x6006D7A")]
	void Close(Action callback);

	[Token(Token = "0x6006D7B")]
	void Ban(string profileId, TimeSpan timeSpan, string description, Callback<DateTime> callback);

	[Token(Token = "0x6006D7C")]
	void Unban(string profileId, string description, Callback callback);
}
