// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.VolumePropagation;

[Token(Token = "0x200276F")]
public interface IVolumeNetSink
{
	[Token(Token = "0x600F693")]
	void EnqueueSpawn(int sourceId, Vector3 position, byte presetId);

	[Token(Token = "0x600F694")]
	void EnqueueRemove(int sourceId);

	[Token(Token = "0x600F695")]
	void EnqueueDelta(int sourceId, IReadOnlyList<VoxelUnit> renderable, int fromIndex, int count);
}
