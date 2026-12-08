// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.ScreenWaterStructure;

[Token(Token = "0x2000057")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Screen Water")]
public class ScreenWaterProfile : ImageEffectProfile<ScreenWater>
{
    [Token(Token = "0x4000264")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x4000265")]
    [FieldOffset(Offset = "0x30")]
    [Space]
    [SerializeField]
    private float _initialIntensity;

    [Token(Token = "0x4000266")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _speed;

    [Token(Token = "0x4000267")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _distortionCooldownTime;

    [Token(Token = "0x4000268")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Texture2D _waterFlows;

    [Token(Token = "0x4000269")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Texture2D _waterMask;

    [Token(Token = "0x400026A")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Texture2D _wetScreen;

    [Token(Token = "0x170000C5")]
    public Shader Shader
    {
        [Token(Token = "0x60001E9")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060001E9 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x170000C6")]
    public float InitialIntensity
    {
        [Token(Token = "0x60001EA")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x060001EA nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._initialIntensity;
        }
    }

    [Token(Token = "0x170000C7")]
    public float Speed
    {
        [Token(Token = "0x60001EB")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x060001EB nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._speed;
        }
    }

    [Token(Token = "0x170000C8")]
    public float DistortionCooldownTime
    {
        [Token(Token = "0x60001EC")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x060001EC nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._distortionCooldownTime;
        }
    }

    [Token(Token = "0x170000C9")]
    public Texture2D WaterFlows
    {
        [Token(Token = "0x60001ED")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x060001ED nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._waterFlows;
        }
    }

    [Token(Token = "0x170000CA")]
    public Texture2D WaterMask
    {
        [Token(Token = "0x60001EE")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x060001EE nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._waterMask;
        }
    }

    [Token(Token = "0x170000CB")]
    public Texture2D WetScreen
    {
        [Token(Token = "0x60001EF")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x060001EF nativeRVA=0x7226E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._wetScreen;
        }
    }

    [Token(Token = "0x60001F0")]
    [Address(RVA = "0x4A0E4C0", Offset = "0x4A0CEC0", VA = "0x184A0E4C0", Slot = "6")]
    protected override ScreenWater CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001F0 token=0x60001F0 RVA=0x4A0E4C0");
    }

    [Token(Token = "0x60001F1")]
    [Address(RVA = "0x4A0E520", Offset = "0x4A0CF20", VA = "0x184A0E520")]
    public ScreenWaterProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001F1 token=0x60001F1 RVA=0x4A0E520");
    }
}
