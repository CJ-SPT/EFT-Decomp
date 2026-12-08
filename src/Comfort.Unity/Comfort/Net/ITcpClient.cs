// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Net;
using Il2CppDummyDll;

namespace Comfort.Net;

[Token(Token = "0x2000006")]
public interface ITcpClient : IClient, IPeer
{
	[Token(Token = "0x6000025")]
	void Connect(IPEndPoint endPoint, string clientId, string versionId);

	[Token(Token = "0x6000026")]
	void Connect(IPEndPoint endPoint, string clientId, string versionId, TimeSpan connectTimeout);

	[Token(Token = "0x6000027")]
	void Connect(IPEndPoint endPoint, string clientId, string versionId, TimeSpan connectTimeout, TimeSpan reconnectTimeout);
}
