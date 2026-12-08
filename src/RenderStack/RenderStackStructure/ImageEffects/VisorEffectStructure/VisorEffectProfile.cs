// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.VisorEffectStructure;

[Token(Token = "0x2000028")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Visor Effect")]
public class VisorEffectProfile : ImageEffectProfile<VisorEffect>
{
    [Token(Token = "0x40000DE")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AnimationCurve _edgeFadeCurve;

    [Token(Token = "0x40000DF")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Shader _blurShader;

    [Token(Token = "0x40000E0")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Shader _visorShader;

    [Token(Token = "0x40000E1")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private VisorMask[] _visorMasks;

    [Token(Token = "0x40000E2")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Texture _mask;

    [Token(Token = "0x40000E3")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Texture _scratches;

    [Token(Token = "0x40000E4")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _scratchesIntensity;

    [Token(Token = "0x40000E5")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Material _glassDamageMaterial;

    [Token(Token = "0x40000E6")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _minLightValue;

    [Token(Token = "0x40000E7")]
    [FieldOffset(Offset = "0x6C")]
    [SerializeField]
    private bool _isAffectedByLight;

    [Token(Token = "0x40000E8")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private GameObject _visorEffectPrefab;

    [Token(Token = "0x40000E9")]
    [FieldOffset(Offset = "0x78")]
    [Header("Blur")]
    [SerializeField]
    private Texture _blurMask;

    [Token(Token = "0x40000EA")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    [Range(0f, 2f)]
    private int _downsample;

    [Token(Token = "0x40000EB")]
    [FieldOffset(Offset = "0x84")]
    [SerializeField]
    [Range(0f, 10f)]
    private float _blurSize;

    [Token(Token = "0x40000EC")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    [Range(1f, 4f)]
    private int _blurIterations;

    [Token(Token = "0x40000ED")]
    [FieldOffset(Offset = "0x90")]
    [Header("Distort")]
    [SerializeField]
    private Texture _distortMask;

    [Token(Token = "0x40000EE")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private float _distortIntensity;

    [Token(Token = "0x40000EF")]
    [FieldOffset(Offset = "0x9C")]
    [Header("Swing")]
    [SerializeField]
    [Range(-1f, 1f)]
    private float _swingValue;

    [Token(Token = "0x40000F0")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private AnimationCurve _dx;

    [Token(Token = "0x40000F1")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private AnimationCurve _dy;

    [Token(Token = "0x40000F2")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private AnimationCurve _hitSwingCurve;

    [Token(Token = "0x40000F3")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private AnimationCurve _walkRotation;

    [Token(Token = "0x40000F4")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private float _hitZoomMultiply;

    [Token(Token = "0x40000F5")]
    [FieldOffset(Offset = "0xC4")]
    [SerializeField]
    private float _stepFrequency;

    [Token(Token = "0x40000F6")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private float _velocity;

    [Token(Token = "0x17000043")]
    public AnimationCurve EdgeFadeCurve
    {
        [Token(Token = "0x60000C9")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060000C9 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._edgeFadeCurve;
        }
    }

    [Token(Token = "0x17000044")]
    public Shader BlurShader
    {
        [Token(Token = "0x60000CA")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060000CA nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blurShader;
        }
    }

    [Token(Token = "0x17000045")]
    public Shader VisorShader
    {
        [Token(Token = "0x60000CB")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x060000CB nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._visorShader;
        }
    }

    [Token(Token = "0x17000046")]
    public IReadOnlyList<VisorMask> VisorMasks
    {
        [Token(Token = "0x60000CC")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CC token=0x60000CC RVA=0x7397A0"); }
    }

    [Token(Token = "0x17000047")]
    public Texture Mask
    {
        [Token(Token = "0x60000CD")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x060000CD nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._mask;
        }
    }

    [Token(Token = "0x17000048")]
    public Texture Scratches
    {
        [Token(Token = "0x60000CE")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x060000CE nativeRVA=0x7226E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._scratches;
        }
    }

    [Token(Token = "0x17000049")]
    public float ScratchesIntensity
    {
        [Token(Token = "0x60000CF")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
        get
        {
            // Reimplemented token=0x060000CF nativeRVA=0x927B40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._scratchesIntensity;
        }
    }

    [Token(Token = "0x1700004A")]
    public Material GlassDamageMaterial
    {
        [Token(Token = "0x60000D0")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x060000D0 nativeRVA=0x7227C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._glassDamageMaterial;
        }
    }

    [Token(Token = "0x1700004B")]
    public float MinLightValue
    {
        [Token(Token = "0x60000D1")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
        get
        {
            // Reimplemented token=0x060000D1 nativeRVA=0xBE6AB0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._minLightValue;
        }
    }

    [Token(Token = "0x1700004C")]
    public bool IsAffectedByLight
    {
        [Token(Token = "0x60000D2")]
        [Address(RVA = "0x8F0E80", Offset = "0x8EF880", VA = "0x1808F0E80")]
        get
        {
            // Reimplemented token=0x060000D2 nativeRVA=0x8F0E80.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._isAffectedByLight;
        }
    }

    [Token(Token = "0x1700004D")]
    public GameObject VisorEffectPrefab
    {
        [Token(Token = "0x60000D3")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x060000D3 nativeRVA=0x6F3AD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._visorEffectPrefab;
        }
    }

    [Token(Token = "0x1700004E")]
    public Texture BlurMask
    {
        [Token(Token = "0x60000D4")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get
        {
            // Reimplemented token=0x060000D4 nativeRVA=0x722900.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blurMask;
        }
    }

    [Token(Token = "0x1700004F")]
    public int Downsample
    {
        [Token(Token = "0x60000D5")]
        [Address(RVA = "0xBAC3F0", Offset = "0xBAADF0", VA = "0x180BAC3F0")]
        get
        {
            // Reimplemented token=0x060000D5 nativeRVA=0xBAC3F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._downsample;
        }
    }

    [Token(Token = "0x17000050")]
    public float BlurSize
    {
        [Token(Token = "0x60000D6")]
        [Address(RVA = "0x8612B0", Offset = "0x85FCB0", VA = "0x1808612B0")]
        get
        {
            // Reimplemented token=0x060000D6 nativeRVA=0x8612B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blurSize;
        }
    }

    [Token(Token = "0x17000051")]
    public int BlurIterations
    {
        [Token(Token = "0x60000D7")]
        [Address(RVA = "0xD02510", Offset = "0xD00F10", VA = "0x180D02510")]
        get
        {
            // Reimplemented token=0x060000D7 nativeRVA=0xD02510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blurIterations;
        }
    }

    [Token(Token = "0x17000052")]
    public Texture DistortMask
    {
        [Token(Token = "0x60000D8")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        get
        {
            // Reimplemented token=0x060000D8 nativeRVA=0x702D30.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._distortMask;
        }
    }

    [Token(Token = "0x17000053")]
    public float DistortIntensity
    {
        [Token(Token = "0x60000D9")]
        [Address(RVA = "0x14A1320", Offset = "0x149FD20", VA = "0x1814A1320")]
        get
        {
            // Reimplemented token=0x060000D9 nativeRVA=0x14A1320.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._distortIntensity;
        }
    }

    [Token(Token = "0x17000054")]
    public float SwingValue
    {
        [Token(Token = "0x60000DA")]
        [Address(RVA = "0x8813E0", Offset = "0x87FDE0", VA = "0x1808813E0")]
        get
        {
            // Reimplemented token=0x060000DA nativeRVA=0x8813E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._swingValue;
        }
    }

    [Token(Token = "0x17000055")]
    public AnimationCurve Dx
    {
        [Token(Token = "0x60000DB")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        get
        {
            // Reimplemented token=0x060000DB nativeRVA=0x702D50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._dx;
        }
    }

    [Token(Token = "0x17000056")]
    public AnimationCurve Dy
    {
        [Token(Token = "0x60000DC")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        get
        {
            // Reimplemented token=0x060000DC nativeRVA=0x702D20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._dy;
        }
    }

    [Token(Token = "0x17000057")]
    public AnimationCurve HitSwingCurve
    {
        [Token(Token = "0x60000DD")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        get
        {
            // Reimplemented token=0x060000DD nativeRVA=0x722BC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._hitSwingCurve;
        }
    }

    [Token(Token = "0x17000058")]
    public AnimationCurve WalkRotation
    {
        [Token(Token = "0x60000DE")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        get
        {
            // Reimplemented token=0x060000DE nativeRVA=0x722C30.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._walkRotation;
        }
    }

    [Token(Token = "0x17000059")]
    public float HitZoomMultiply
    {
        [Token(Token = "0x60000DF")]
        [Address(RVA = "0x72C4F0", Offset = "0x72AEF0", VA = "0x18072C4F0")]
        get
        {
            // Reimplemented token=0x060000DF nativeRVA=0x72C4F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._hitZoomMultiply;
        }
    }

    [Token(Token = "0x1700005A")]
    public float StepFrequency
    {
        [Token(Token = "0x60000E0")]
        [Address(RVA = "0x72C510", Offset = "0x72AF10", VA = "0x18072C510")]
        get
        {
            // Reimplemented token=0x060000E0 nativeRVA=0x72C510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._stepFrequency;
        }
    }

    [Token(Token = "0x1700005B")]
    public float Velocity
    {
        [Token(Token = "0x60000E1")]
        [Address(RVA = "0x12DDB50", Offset = "0x12DC550", VA = "0x1812DDB50")]
        get
        {
            // Reimplemented token=0x060000E1 nativeRVA=0x12DDB50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._velocity;
        }
    }

    [Token(Token = "0x60000E2")]
    [Address(RVA = "0x49FD510", Offset = "0x49FBF10", VA = "0x1849FD510", Slot = "6")]
    protected override VisorEffect CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E2 token=0x60000E2 RVA=0x49FD510");
    }

    [Token(Token = "0x60000E3")]
    [Address(RVA = "0x49FD580", Offset = "0x49FBF80", VA = "0x1849FD580")]
    public VisorEffectProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E3 token=0x60000E3 RVA=0x49FD580");
    }
}
