// Reviewed RenderStack volume-parameter behavior reconstructed from matching native artifacts.
// See evidence/renderstack-volumes-recovery.json for provenance and verification limits.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x200025E")]
public sealed class VolumeVector4 : VolumeLinearParameter<Vector4>
{
    [Token(Token = "0x600106C")]
    [Address(RVA = "0x4B55EE0", Offset = "0x4B548E0", VA = "0x184B55EE0")]
    public VolumeVector4(Vector4 value, bool @override = false, RenderStackVolumeOperation operation = RenderStackVolumeOperation.Set)
        : base(value, @override, operation)
    {
        // Reimplemented token=0x0600106C; native variants in evidence/renderstack-volumes-native.json.
        // Evidence: evidence/renderstack-volumes-recovery.json.
    }

    [Token(Token = "0x600106D")]
    [Address(RVA = "0x2D86E30", Offset = "0x2D85830", VA = "0x182D86E30", Slot = "7")]
    protected override Vector4 Pack(Vector4 value)
    {
        // Reimplemented token=0x0600106D; native variants in evidence/renderstack-volumes-native.json.
        // Evidence: evidence/renderstack-volumes-recovery.json.
        return value;
    }

    [Token(Token = "0x600106E")]
    [Address(RVA = "0x2D86E30", Offset = "0x2D85830", VA = "0x182D86E30", Slot = "8")]
    protected override Vector4 Unpack(Vector4 value)
    {
        // Reimplemented token=0x0600106E; native variants in evidence/renderstack-volumes-native.json.
        // Evidence: evidence/renderstack-volumes-recovery.json.
        return value;
    }
}
