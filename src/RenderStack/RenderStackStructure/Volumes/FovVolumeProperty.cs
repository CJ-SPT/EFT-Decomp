// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x2000224")]
[RenderStackVolumePropertyMenu("Graphics Quality/FOV")]
public sealed class FovVolumeProperty : RenderStackVolumeProperty
{
    [Token(Token = "0x2000225")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4000F42")]
        [FieldOffset(Offset = "0x0")]
        public static Func<RenderStack, VolumeValue<float>> _003C0_003E__SelectFov;
    }

    [Token(Token = "0x4000F41")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    [RenderStackVolumeParameter(1f, 179f)]
    [Tooltip("Vertical degrees. Only affects the MainCamera registered with RenderStack.")]
    private VolumeFloat _angle;

    [Token(Token = "0x17000647")]
    public VolumeFloat Angle
    {
        [Token(Token = "0x6000F0C")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000F0C nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._angle;
        }
    }

    [Token(Token = "0x6000F0D")]
    [Address(RVA = "0x4B43B90", Offset = "0x4B42590", VA = "0x184B43B90", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F0D token=0x6000F0D RVA=0x4B43B90");
    }

    [Token(Token = "0x6000F0E")]
    [Address(RVA = "0x4B43C30", Offset = "0x4B42630", VA = "0x184B43C30", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack renderStack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F0E token=0x6000F0E RVA=0x4B43C30");
    }

    [Token(Token = "0x6000F0F")]
    [Address(RVA = "0x4B43E70", Offset = "0x4B42870", VA = "0x184B43E70")]
    private static VolumeValue<float> SelectFov(RenderStack renderStack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F0F token=0x6000F0F RVA=0x4B43E70");
    }

    [Token(Token = "0x6000F10")]
    [Address(RVA = "0x4B440A0", Offset = "0x4B42AA0", VA = "0x184B440A0")]
    private void ResolveAngle(VolumePropertyState state, ref float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F10 token=0x6000F10 RVA=0x4B440A0");
    }

    [Token(Token = "0x6000F11")]
    [Address(RVA = "0x4B44110", Offset = "0x4B42B10", VA = "0x184B44110")]
    public FovVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F11 token=0x6000F11 RVA=0x4B44110");
    }
}
