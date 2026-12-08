// Reviewed RenderStack volume-parameter behavior reconstructed from matching native artifacts.
// See evidence/renderstack-volumes-recovery.json for provenance and verification limits.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x200025D")]
public sealed class VolumeVector2 : VolumeLinearParameter<Vector2>
{
    [Token(Token = "0x6001069")]
    [Address(RVA = "0x4B55E20", Offset = "0x4B54820", VA = "0x184B55E20")]
    public VolumeVector2(Vector2 value, bool @override = false, RenderStackVolumeOperation operation = RenderStackVolumeOperation.Set)
        : base(value, @override, operation)
    {
        // Reimplemented token=0x06001069; native variants in evidence/renderstack-volumes-native.json.
        // Evidence: evidence/renderstack-volumes-recovery.json.
    }

    [Token(Token = "0x600106A")]
    [Address(RVA = "0x4B55E90", Offset = "0x4B54890", VA = "0x184B55E90", Slot = "7")]
    protected override Vector4 Pack(Vector2 value)
    {
        // Reimplemented token=0x0600106A; native variants in evidence/renderstack-volumes-native.json.
        // Evidence: evidence/renderstack-volumes-recovery.json.
        return new Vector4(value.x, value.y, 0f, 0f);
    }

    [Token(Token = "0x600106B")]
    [Address(RVA = "0x4B55EC0", Offset = "0x4B548C0", VA = "0x184B55EC0", Slot = "8")]
    protected override Vector2 Unpack(Vector4 value)
    {
        // Reimplemented token=0x0600106B; native variants in evidence/renderstack-volumes-native.json.
        // Evidence: evidence/renderstack-volumes-recovery.json.
        return new Vector2(value.x, value.y);
    }
}
