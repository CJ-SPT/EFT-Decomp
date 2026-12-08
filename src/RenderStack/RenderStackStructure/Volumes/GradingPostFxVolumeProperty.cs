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
[Token(Token = "0x2000213")]
[RenderStackVolumePropertyMenu("Post Processing/Grading/Grading Post FX")]
public sealed class GradingPostFxVolumeProperty : RenderStackVolumeProperty
{
    [Serializable]
    [Token(Token = "0x2000214")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000F0F")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000F10")]
        [FieldOffset(Offset = "0x8")]
        public static Func<GradingPostFx, VolumeValue<GradingPostFxSettings>> _003C_003E9__22_0;

        [Token(Token = "0x6000EB2")]
        [Address(RVA = "0x4B3FAA0", Offset = "0x4B3E4A0", VA = "0x184B3FAA0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EB2 token=0x6000EB2 RVA=0x4B3FAA0");
        }

        [Token(Token = "0x6000EB3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EB3 token=0x6000EB3 RVA=0x6C2000");
        }

        [Token(Token = "0x6000EB4")]
        [Address(RVA = "0x9C74B0", Offset = "0x9C5EB0", VA = "0x1809C74B0")]
        internal VolumeValue<GradingPostFxSettings> _003CBind_003Eb__22_0(GradingPostFx effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EB4 token=0x6000EB4 RVA=0x9C74B0");
        }
    }

    [Token(Token = "0x4000F08")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    private VolumeChoice<bool> _enabled;

    [Token(Token = "0x4000F09")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 1f)]
    private VolumeFloat _clarity;

    [Token(Token = "0x4000F0A")]
    [FieldOffset(Offset = "0x28")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 1f)]
    private VolumeFloat _brightness;

    [Token(Token = "0x4000F0B")]
    [FieldOffset(Offset = "0x30")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 1f)]
    private VolumeFloat _lumaSharpen;

    [Token(Token = "0x4000F0C")]
    [FieldOffset(Offset = "0x38")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 1f)]
    private VolumeFloat _adaptiveSharpen;

    [Token(Token = "0x4000F0D")]
    [FieldOffset(Offset = "0x40")]
    [SerializeReference]
    private VolumeChoice<Filter> _filter;

    [Token(Token = "0x4000F0E")]
    [FieldOffset(Offset = "0x48")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 1f)]
    private VolumeFloat _filterAmount;

    [Token(Token = "0x1700061E")]
    public VolumeChoice<bool> Enabled
    {
        [Token(Token = "0x6000EA7")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000EA7 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x1700061F")]
    public VolumeFloat Clarity
    {
        [Token(Token = "0x6000EA8")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000EA8 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._clarity;
        }
    }

    [Token(Token = "0x17000620")]
    public VolumeFloat Brightness
    {
        [Token(Token = "0x6000EA9")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000EA9 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._brightness;
        }
    }

    [Token(Token = "0x17000621")]
    public VolumeFloat LumaSharpen
    {
        [Token(Token = "0x6000EAA")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000EAA nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lumaSharpen;
        }
    }

    [Token(Token = "0x17000622")]
    public VolumeFloat AdaptiveSharpen
    {
        [Token(Token = "0x6000EAB")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000EAB nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._adaptiveSharpen;
        }
    }

    [Token(Token = "0x17000623")]
    public VolumeChoice<Filter> Filter
    {
        [Token(Token = "0x6000EAC")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06000EAC nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._filter;
        }
    }

    [Token(Token = "0x17000624")]
    public VolumeFloat FilterAmount
    {
        [Token(Token = "0x6000EAD")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x06000EAD nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._filterAmount;
        }
    }

    [Token(Token = "0x6000EAE")]
    [Address(RVA = "0x4B3F090", Offset = "0x4B3DA90", VA = "0x184B3F090", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EAE token=0x6000EAE RVA=0x4B3F090");
    }

    [Token(Token = "0x6000EAF")]
    [Address(RVA = "0x4B3F2C0", Offset = "0x4B3DCC0", VA = "0x184B3F2C0", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EAF token=0x6000EAF RVA=0x4B3F2C0");
    }

    [Token(Token = "0x6000EB0")]
    [Address(RVA = "0x4B3F570", Offset = "0x4B3DF70", VA = "0x184B3F570")]
    private void Resolve(VolumePropertyState state, ref GradingPostFxSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EB0 token=0x6000EB0 RVA=0x4B3F570");
    }

    [Token(Token = "0x6000EB1")]
    [Address(RVA = "0x4B3F690", Offset = "0x4B3E090", VA = "0x184B3F690")]
    public GradingPostFxVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EB1 token=0x6000EB1 RVA=0x4B3F690");
    }
}
