// Reviewed RenderStack volume-parameter behavior reconstructed from matching native artifacts.
// See evidence/renderstack-volumes-recovery.json for provenance and verification limits.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x2000242")]
public sealed class VolumeColor : VolumeLinearParameter<Color>
{
    [Token(Token = "0x6000FD7")]
    [Address(RVA = "0x4B4E0C0", Offset = "0x4B4CAC0", VA = "0x184B4E0C0")]
    public VolumeColor(Color value, bool @override = false, RenderStackVolumeOperation operation = RenderStackVolumeOperation.Set)
        : base(value, @override, operation)
    {
        // Reimplemented token=0x06000FD7; native variants in evidence/renderstack-volumes-native.json.
        // Evidence: evidence/renderstack-volumes-recovery.json.
    }

    [Token(Token = "0x6000FD8")]
    [Address(RVA = "0x4B4E130", Offset = "0x4B4CB30", VA = "0x184B4E130", Slot = "7")]
    protected override Vector4 Pack(Color value)
    {
        // Reimplemented token=0x06000FD8; native variants in evidence/renderstack-volumes-native.json.
        // Evidence: evidence/renderstack-volumes-recovery.json.
        return new Vector4(value.r, value.g, value.b, value.a);
    }

    [Token(Token = "0x6000FD9")]
    [Address(RVA = "0x4B4E130", Offset = "0x4B4CB30", VA = "0x184B4E130", Slot = "8")]
    protected override Color Unpack(Vector4 value)
    {
        // Reimplemented token=0x06000FD9; native variants in evidence/renderstack-volumes-native.json.
        // Evidence: evidence/renderstack-volumes-recovery.json.
        return new Color(value.x, value.y, value.z, value.w);
    }
}
