// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine.Rendering;

namespace RenderStackStructure.HiZGpuCullingStructure;

[Token(Token = "0x20001EF")]
internal interface IHiZCullRequest : IDisposable
{
	[Token(Token = "0x6000DD7")]
	void Record(CommandBuffer cmd, in HiZCullContext context);
}
