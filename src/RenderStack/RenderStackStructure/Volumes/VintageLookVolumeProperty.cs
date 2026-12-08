// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.VintageStructure;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x2000221")]
[RenderStackVolumePropertyMenu("Post Processing/Vintage Look")]
public sealed class VintageLookVolumeProperty : RenderStackVolumeProperty
{
    [Serializable]
    [Token(Token = "0x2000222")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000F3E")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000F3F")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Vintage, VolumeValue<VintageSettings>> _003C_003E9__10_0;

        [Token(Token = "0x6000F04")]
        [Address(RVA = "0x4B43840", Offset = "0x4B42240", VA = "0x184B43840")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F04 token=0x6000F04 RVA=0x4B43840");
        }

        [Token(Token = "0x6000F05")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F05 token=0x6000F05 RVA=0x6C2000");
        }

        [Token(Token = "0x6000F06")]
        [Address(RVA = "0xAD7900", Offset = "0xAD6300", VA = "0x180AD7900")]
        internal VolumeValue<VintageSettings> _003CBind_003Eb__10_0(Vintage effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F06 token=0x6000F06 RVA=0xAD7900");
        }
    }

    [Token(Token = "0x4000F3B")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    private VolumeChoice<bool> _enabled;

    [Token(Token = "0x4000F3C")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    [InspectorName("LUT")]
    private VolumeChoice<Texture2D> _lut;

    [Token(Token = "0x4000F3D")]
    [FieldOffset(Offset = "0x28")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 1f)]
    private VolumeFloat _amount;

    [Token(Token = "0x17000643")]
    public VolumeChoice<bool> Enabled
    {
        [Token(Token = "0x6000EFD")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000EFD nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x17000644")]
    public VolumeChoice<Texture2D> Lut
    {
        [Token(Token = "0x6000EFE")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000EFE nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lut;
        }
    }

    [Token(Token = "0x17000645")]
    public VolumeFloat Amount
    {
        [Token(Token = "0x6000EFF")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000EFF nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._amount;
        }
    }

    [Token(Token = "0x6000F00")]
    [Address(RVA = "0x4B43110", Offset = "0x4B41B10", VA = "0x184B43110", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F00 token=0x6000F00 RVA=0x4B43110");
    }

    [Token(Token = "0x6000F01")]
    [Address(RVA = "0x4B43240", Offset = "0x4B41C40", VA = "0x184B43240", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F01 token=0x6000F01 RVA=0x4B43240");
    }

    [Token(Token = "0x6000F02")]
    [Address(RVA = "0x4B434F0", Offset = "0x4B41EF0", VA = "0x184B434F0")]
    private void Resolve(VolumePropertyState state, ref VintageSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F02 token=0x6000F02 RVA=0x4B434F0");
    }

    [Token(Token = "0x6000F03")]
    [Address(RVA = "0x4B435F0", Offset = "0x4B41FF0", VA = "0x184B435F0")]
    public VintageLookVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F03 token=0x6000F03 RVA=0x4B435F0");
    }
}
