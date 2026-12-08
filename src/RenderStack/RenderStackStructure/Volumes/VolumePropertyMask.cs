// Reviewed RenderStack volume-parameter behavior reconstructed from matching native artifacts.
// See evidence/renderstack-volumes-recovery.json for provenance and verification limits.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RenderStackStructure.Volumes;

[Token(Token = "0x200024A")]
internal readonly struct VolumePropertyMask
{
    [Token(Token = "0x4000FC2")]
    [FieldOffset(Offset = "0x0")]
    public readonly uint Override;

    [Token(Token = "0x4000FC3")]
    [FieldOffset(Offset = "0x4")]
    public readonly uint Add;

    [Token(Token = "0x4000FC4")]
    [FieldOffset(Offset = "0x8")]
    public readonly uint Discrete;

    [Token(Token = "0x6001000")]
    [Address(RVA = "0x149F2A0", Offset = "0x149DCA0", VA = "0x18149F2A0")]
    public VolumePropertyMask(uint @override, uint add, uint discrete = 0u)
    {
        // Reimplemented token=0x06001000; native variants in evidence/renderstack-volumes-native.json.
        // Evidence: evidence/renderstack-volumes-recovery.json.
        Override = @override;
        Add = add;
        Discrete = discrete;
    }

    [Token(Token = "0x6001001")]
    [Address(RVA = "0x4B4E3E0", Offset = "0x4B4CDE0", VA = "0x184B4E3E0")]
    public static VolumePropertyMask operator |(VolumePropertyMask left, VolumePropertyMask right)
    {
        // Reimplemented token=0x06001001; native variants in evidence/renderstack-volumes-native.json.
        // Evidence: evidence/renderstack-volumes-recovery.json.
        return new VolumePropertyMask(left.Override | right.Override, left.Add | right.Add, left.Discrete | right.Discrete);
    }
}
