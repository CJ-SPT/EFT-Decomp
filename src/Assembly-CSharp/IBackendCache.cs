// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x2000717")]
public interface IBackendCache : IDisposable
{
	[Token(Token = "0x600342E")]
	void Save<T>(string cacheId, T data, string etag);

	[Token(Token = "0x600342F")]
	bool TryGet<T>(string cacheId, out T data, out string etag);
}
