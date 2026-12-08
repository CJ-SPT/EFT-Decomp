// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.GradingPostFxStructure;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x2000211")]
[RenderStackVolumePropertyMenu("Post Processing/Grading/Desaturate")]
public sealed class GradingDesaturationVolumeProperty : RenderStackVolumeProperty
{
    [Serializable]
    [Token(Token = "0x2000212")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000F06")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000F07")]
        [FieldOffset(Offset = "0x8")]
        public static Func<GradingPostFx, VolumeValue<float>> _003C_003E9__4_0;

        [Token(Token = "0x6000EA4")]
        [Address(RVA = "0x4B3EFF0", Offset = "0x4B3D9F0", VA = "0x184B3EFF0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EA4 token=0x6000EA4 RVA=0x4B3EFF0");
        }

        [Token(Token = "0x6000EA5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EA5 token=0x6000EA5 RVA=0x6C2000");
        }

        [Token(Token = "0x6000EA6")]
        [Address(RVA = "0x76A280", Offset = "0x768C80", VA = "0x18076A280")]
        internal VolumeValue<float> _003CBind_003Eb__4_0(GradingPostFx effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EA6 token=0x6000EA6 RVA=0x76A280");
        }
    }

    [Token(Token = "0x4000F05")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 1f)]
    private VolumeFloat _amount;

    [Token(Token = "0x1700061D")]
    public VolumeFloat Amount
    {
        [Token(Token = "0x6000E9F")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000E9F nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._amount;
        }
    }

    [Token(Token = "0x6000EA0")]
    [Address(RVA = "0x4B3EC50", Offset = "0x4B3D650", VA = "0x184B3EC50", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EA0 token=0x6000EA0 RVA=0x4B3EC50");
    }

    [Token(Token = "0x6000EA1")]
    [Address(RVA = "0x4B3ECF0", Offset = "0x4B3D6F0", VA = "0x184B3ECF0", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EA1 token=0x6000EA1 RVA=0x4B3ECF0");
    }

    [Token(Token = "0x6000EA2")]
    [Address(RVA = "0x4B3EEC0", Offset = "0x4B3D8C0", VA = "0x184B3EEC0")]
    private void Resolve(VolumePropertyState state, ref float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EA2 token=0x6000EA2 RVA=0x4B3EEC0");
    }

    [Token(Token = "0x6000EA3")]
    [Address(RVA = "0x4B3EF30", Offset = "0x4B3D930", VA = "0x184B3EF30")]
    public GradingDesaturationVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EA3 token=0x6000EA3 RVA=0x4B3EF30");
    }
}
