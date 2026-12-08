// Reviewed RenderStack volume-parameter behavior reconstructed from matching native artifacts.
// See evidence/renderstack-volumes-recovery.json for provenance and verification limits.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x2000243")]
public sealed class VolumeFloat : VolumeLinearParameter<float>
{
    [Token(Token = "0x6000FDA")]
    [Address(RVA = "0x4B4E180", Offset = "0x4B4CB80", VA = "0x184B4E180")]
    public VolumeFloat(float value, bool @override = false, RenderStackVolumeOperation operation = RenderStackVolumeOperation.Set)
        : base(value, @override, operation)
    {
        // Reimplemented token=0x06000FDA; native variants in evidence/renderstack-volumes-native.json.
        // Evidence: evidence/renderstack-volumes-recovery.json.
    }

    [Token(Token = "0x6000FDB")]
    [Address(RVA = "0x4B4E1F0", Offset = "0x4B4CBF0", VA = "0x184B4E1F0", Slot = "7")]
    protected override Vector4 Pack(float value)
    {
        // Reimplemented token=0x06000FDB; native variants in evidence/renderstack-volumes-native.json.
        // Evidence: evidence/renderstack-volumes-recovery.json.
        return new Vector4(value, 0f, 0f, 0f);
    }

    [Token(Token = "0x6000FDC")]
    [Address(RVA = "0xE4A840", Offset = "0xE49240", VA = "0x180E4A840", Slot = "8")]
    protected override float Unpack(Vector4 value)
    {
        // Reimplemented token=0x06000FDC; native variants in evidence/renderstack-volumes-native.json.
        // Evidence: evidence/renderstack-volumes-recovery.json.
        return value.x;
    }
}
