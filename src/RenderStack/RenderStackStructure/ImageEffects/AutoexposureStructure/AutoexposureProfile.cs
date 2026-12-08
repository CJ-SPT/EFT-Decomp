// NATIVE-BACKED GAME SOURCE. Autoexposure behavior; original reviewed leaves retained.
// Evidence: evidence/renderstack-autoexposure-recovery.json; evidence/renderstack-autoexposure-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.AutoexposureStructure;

[Token(Token = "0x20000D3")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Autoexposure")]
public class AutoexposureProfile : ImageEffectProfile<Autoexposure>
{
    [Token(Token = "0x40006B5")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _exposurePyramid;

    [Token(Token = "0x40006B6")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Shader _composeShader;

    [Token(Token = "0x40006B7")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _exposureSpeed = 0.18f;

    [Token(Token = "0x40006B8")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _exposureMiddleGrey = 0.12f;

    [Token(Token = "0x40006B9")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _exposureLowerLimit = -6f;

    [Token(Token = "0x40006BA")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private float _exposureUpperLimit = 6f;

    [Token(Token = "0x1700028D")]
    public Shader ExposurePyramid
    {
        [Token(Token = "0x60005CE")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060005CE nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._exposurePyramid;
        }
    }

    [Token(Token = "0x1700028E")]
    public Shader ComposeShader
    {
        [Token(Token = "0x60005CF")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060005CF nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._composeShader;
        }
    }

    [Token(Token = "0x1700028F")]
    public float ExposureSpeed
    {
        [Token(Token = "0x60005D0")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x060005D0 nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._exposureSpeed;
        }
    }

    [Token(Token = "0x17000290")]
    public float ExposureMiddleGrey
    {
        [Token(Token = "0x60005D1")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get
        {
            // Reimplemented token=0x060005D1 nativeRVA=0x715F20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._exposureMiddleGrey;
        }
    }

    [Token(Token = "0x17000291")]
    public float ExposureLowerLimit
    {
        [Token(Token = "0x60005D2")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x060005D2 nativeRVA=0x715F40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._exposureLowerLimit;
        }
    }

    [Token(Token = "0x17000292")]
    public float ExposureUpperLimit
    {
        [Token(Token = "0x60005D3")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        get
        {
            // Reimplemented token=0x060005D3 nativeRVA=0xE16DA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._exposureUpperLimit;
        }
    }

    [Token(Token = "0x60005D4")]
    [Address(RVA = "0x4AB0E90", Offset = "0x4AAF890", VA = "0x184AB0E90", Slot = "6")]
    protected override Autoexposure CreateInternal(ImageEffectContext context)
    {
        // Reimplemented token=0x060005D4; native variants in evidence/renderstack-autoexposure-native.json.
        // Evidence: evidence/renderstack-autoexposure-recovery.json.
        return new Autoexposure(context, this);
    }

    [Token(Token = "0x60005D5")]
    [Address(RVA = "0x4AB0F00", Offset = "0x4AAF900", VA = "0x184AB0F00")]
    public AutoexposureProfile()
    {
        // Reimplemented token=0x060005D5; native variants in evidence/renderstack-autoexposure-native.json.
        // Evidence: evidence/renderstack-autoexposure-recovery.json.
    }
}
