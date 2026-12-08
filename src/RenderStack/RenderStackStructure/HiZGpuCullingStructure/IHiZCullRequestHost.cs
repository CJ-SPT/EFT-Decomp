// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace RenderStackStructure.HiZGpuCullingStructure;

[Token(Token = "0x20001F0")]
internal interface IHiZCullRequestHost
{
	[Token(Token = "0x6000DD8")]
	void Add(IHiZCullRequest request);

	[Token(Token = "0x6000DD9")]
	void Remove(IHiZCullRequest request);

	[Token(Token = "0x6000DDA")]
	void Invalidate();
}
