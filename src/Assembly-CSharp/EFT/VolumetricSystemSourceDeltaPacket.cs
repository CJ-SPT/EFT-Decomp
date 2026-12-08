// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using EFT.VolumePropagation;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200173B")]
public struct VolumetricSystemSourceDeltaPacket
{
	[Token(Token = "0x4008AEA")]
	[FieldOffset(Offset = "0x0")]
	public int SourceId;

	[Token(Token = "0x4008AEB")]
	[FieldOffset(Offset = "0x8")]
	public List<VoxelUnit> Voxels;
}
