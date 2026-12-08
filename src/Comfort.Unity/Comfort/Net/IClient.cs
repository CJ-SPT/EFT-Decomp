// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Comfort.Net;

[Token(Token = "0x2000005")]
public interface IClient : IPeer
{
	[Token(Token = "0x6000021")]
	void Connect(string connectionPoint, string clientId, string versionId);

	[Token(Token = "0x6000022")]
	void Connect(string connectionPoint, string clientId, string versionId, TimeSpan connectTimeout, TimeSpan reconnectTimeout);

	[Token(Token = "0x6000023")]
	void Reconnect();

	[Token(Token = "0x6000024")]
	void Disconnect();
}
