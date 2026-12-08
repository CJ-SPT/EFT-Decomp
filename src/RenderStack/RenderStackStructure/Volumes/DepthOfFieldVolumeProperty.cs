// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.DepthOfFieldStructure;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x2000209")]
[RenderStackVolumePropertyMenu("Post Processing/Depth of Field")]
public sealed class DepthOfFieldVolumeProperty : RenderStackVolumeProperty
{
    [Serializable]
    [Token(Token = "0x200020A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000EF0")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000EF1")]
        [FieldOffset(Offset = "0x8")]
        public static Func<DepthOfField, VolumeValue<DepthOfFieldSettings>> _003C_003E9__22_0;

        [Token(Token = "0x6000E7A")]
        [Address(RVA = "0x4B3D310", Offset = "0x4B3BD10", VA = "0x184B3D310")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E7A token=0x6000E7A RVA=0x4B3D310");
        }

        [Token(Token = "0x6000E7B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E7B token=0x6000E7B RVA=0x6C2000");
        }

        [Token(Token = "0x6000E7C")]
        [Address(RVA = "0x2D86980", Offset = "0x2D85380", VA = "0x182D86980")]
        internal VolumeValue<DepthOfFieldSettings> _003CBind_003Eb__22_0(DepthOfField effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E7C token=0x6000E7C RVA=0x2D86980");
        }
    }

    [Token(Token = "0x4000EE9")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    private VolumeChoice<bool> _enabled;

    [Token(Token = "0x4000EEA")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _focusDistance;

    [Token(Token = "0x4000EEB")]
    [FieldOffset(Offset = "0x28")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 2f)]
    private VolumeFloat _focusRange;

    [Token(Token = "0x4000EEC")]
    [FieldOffset(Offset = "0x30")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _aperture;

    [Token(Token = "0x4000EED")]
    [FieldOffset(Offset = "0x38")]
    [SerializeReference]
    [RenderStackVolumeParameter(0.1f)]
    [Tooltip("Maximum blur radius.")]
    private VolumeFloat _maxBlur;

    [Token(Token = "0x4000EEE")]
    [FieldOffset(Offset = "0x40")]
    [SerializeReference]
    private VolumeChoice<bool> _nearBlur;

    [Token(Token = "0x4000EEF")]
    [FieldOffset(Offset = "0x48")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    [Tooltip("Foreground mask overlap.")]
    private VolumeFloat _foregroundOverlap;

    [Token(Token = "0x17000609")]
    public VolumeChoice<bool> Enabled
    {
        [Token(Token = "0x6000E6F")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000E6F nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x1700060A")]
    public VolumeFloat FocusDistance
    {
        [Token(Token = "0x6000E70")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000E70 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._focusDistance;
        }
    }

    [Token(Token = "0x1700060B")]
    public VolumeFloat FocusRange
    {
        [Token(Token = "0x6000E71")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000E71 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._focusRange;
        }
    }

    [Token(Token = "0x1700060C")]
    public VolumeFloat Aperture
    {
        [Token(Token = "0x6000E72")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000E72 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._aperture;
        }
    }

    [Token(Token = "0x1700060D")]
    public VolumeFloat MaxBlur
    {
        [Token(Token = "0x6000E73")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000E73 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._maxBlur;
        }
    }

    [Token(Token = "0x1700060E")]
    public VolumeChoice<bool> NearBlur
    {
        [Token(Token = "0x6000E74")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06000E74 nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._nearBlur;
        }
    }

    [Token(Token = "0x1700060F")]
    public VolumeFloat ForegroundOverlap
    {
        [Token(Token = "0x6000E75")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x06000E75 nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._foregroundOverlap;
        }
    }

    [Token(Token = "0x6000E76")]
    [Address(RVA = "0x4B3C930", Offset = "0x4B3B330", VA = "0x184B3C930", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E76 token=0x6000E76 RVA=0x4B3C930");
    }

    [Token(Token = "0x6000E77")]
    [Address(RVA = "0x4B3CB60", Offset = "0x4B3B560", VA = "0x184B3CB60", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E77 token=0x6000E77 RVA=0x4B3CB60");
    }

    [Token(Token = "0x6000E78")]
    [Address(RVA = "0x4B3CE10", Offset = "0x4B3B810", VA = "0x184B3CE10")]
    private void Resolve(VolumePropertyState state, ref DepthOfFieldSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E78 token=0x6000E78 RVA=0x4B3CE10");
    }

    [Token(Token = "0x6000E79")]
    [Address(RVA = "0x4B3CF10", Offset = "0x4B3B910", VA = "0x184B3CF10")]
    public DepthOfFieldVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E79 token=0x6000E79 RVA=0x4B3CF10");
    }
}
