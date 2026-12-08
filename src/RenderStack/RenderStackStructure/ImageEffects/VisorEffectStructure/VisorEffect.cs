// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.VisorEffectStructure;

[Token(Token = "0x2000027")]
public class VisorEffect : IImageEffect
{
    [Token(Token = "0x40000C0")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int MaskId;

    [Token(Token = "0x40000C1")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int ParameterId;

    [Token(Token = "0x40000C2")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int SwingValueId;

    [Token(Token = "0x40000C3")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int ScratchesId;

    [Token(Token = "0x40000C4")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int ScratchesIntensityId;

    [Token(Token = "0x40000C5")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int BlurMaskId;

    [Token(Token = "0x40000C6")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int DistorMaskId;

    [Token(Token = "0x40000C7")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int GlassDamageTexId;

    [Token(Token = "0x40000C8")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int RotationId;

    [Token(Token = "0x40000C9")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int DistortIntensityId;

    [Token(Token = "0x40000CA")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int IntensityId;

    [Token(Token = "0x40000CB")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int EdgeFadeId;

    [Token(Token = "0x40000CC")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int BlurTexId;

    [Token(Token = "0x40000CD")]
    [FieldOffset(Offset = "0x34")]
    private static readonly int MinLightValueId;

    [Token(Token = "0x40000CE")]
    [FieldOffset(Offset = "0x38")]
    private static readonly int IsAffectedByLightId;

    [Token(Token = "0x40000CF")]
    [FieldOffset(Offset = "0x10")]
    private RenderTexture _glassDamageRenderTexture;

    [Token(Token = "0x40000D0")]
    [FieldOffset(Offset = "0x18")]
    private float _curveTime;

    [Token(Token = "0x40000D1")]
    [FieldOffset(Offset = "0x1C")]
    private Vector2 _swingValue;

    [Token(Token = "0x40000D2")]
    [FieldOffset(Offset = "0x24")]
    private float _currentWalkRotation;

    [Token(Token = "0x40000D3")]
    [FieldOffset(Offset = "0x28")]
    private bool _visible;

    [Token(Token = "0x40000D4")]
    [FieldOffset(Offset = "0x30")]
    private readonly Material _material;

    [Token(Token = "0x40000D5")]
    [FieldOffset(Offset = "0x38")]
    private readonly Dictionary<EMask, Texture> _visorMaskDictionary;

    [Token(Token = "0x40000D6")]
    [FieldOffset(Offset = "0x40")]
    private readonly Material _blurMaterial;

    [Token(Token = "0x40000D7")]
    [FieldOffset(Offset = "0x48")]
    private GameObject _visorPoint;

    [Token(Token = "0x40000D8")]
    [FieldOffset(Offset = "0x50")]
    private readonly VisorEffectProfile _profile;

    [Token(Token = "0x40000D9")]
    [FieldOffset(Offset = "0x58")]
    private Camera _camera;

    [Token(Token = "0x40000DA")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x40000DB")]
    [FieldOffset(Offset = "0x64")]
    [CompilerGenerated]
    private float Intensity__BackingField;

    [Token(Token = "0x40000DC")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private float Velocity__BackingField;

    [Token(Token = "0x40000DD")]
    [FieldOffset(Offset = "0x6C")]
    [CompilerGenerated]
    private float StepFrequency__BackingField;

    [Token(Token = "0x1700003E")]
    public bool IsEnabled
    {
        [Token(Token = "0x60000B1")]
        [Address(RVA = "0x8C8230", Offset = "0x8C6C30", VA = "0x1808C8230", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060000B1 nativeRVA=0x8C8230.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x60000B2")]
        [Address(RVA = "0x7A4C60", Offset = "0x7A3660", VA = "0x1807A4C60", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060000B2 nativeRVA=0x7A4C60.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x1700003F")]
    public float Intensity
    {
        [Token(Token = "0x60000B3")]
        [Address(RVA = "0x78D420", Offset = "0x78BE20", VA = "0x18078D420")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060000B3 nativeRVA=0x78D420.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Intensity__BackingField;
        }
        [Token(Token = "0x60000B4")]
        [Address(RVA = "0xFBB7E0", Offset = "0xFBA1E0", VA = "0x180FBB7E0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060000B4 nativeRVA=0xFBB7E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Intensity__BackingField = value;
        }
    }

    [Token(Token = "0x17000040")]
    public float Velocity
    {
        [Token(Token = "0x60000B5")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060000B5 nativeRVA=0xBE6AB0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Velocity__BackingField;
        }
        [Token(Token = "0x60000B6")]
        [Address(RVA = "0xFBB7F0", Offset = "0xFBA1F0", VA = "0x180FBB7F0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060000B6 nativeRVA=0xFBB7F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Velocity__BackingField = value;
        }
    }

    [Token(Token = "0x17000041")]
    public float StepFrequency
    {
        [Token(Token = "0x60000B7")]
        [Address(RVA = "0xBE6AC0", Offset = "0xBE54C0", VA = "0x180BE6AC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060000B7 nativeRVA=0xBE6AC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.StepFrequency__BackingField;
        }
        [Token(Token = "0x60000B8")]
        [Address(RVA = "0xFBB800", Offset = "0xFBA200", VA = "0x180FBB800")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060000B8 nativeRVA=0xFBB800.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.StepFrequency__BackingField = value;
        }
    }

    [Token(Token = "0x17000042")]
    public bool Visible
    {
        [Token(Token = "0x60000B9")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        get
        {
            // Reimplemented token=0x060000B9 nativeRVA=0x90B210.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._visible;
        }
        [Token(Token = "0x60000BA")]
        [Address(RVA = "0x49F9060", Offset = "0x49F7A60", VA = "0x1849F9060")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BA token=0x60000BA RVA=0x49F9060"); }
    }

    [Token(Token = "0x60000BB")]
    [Address(RVA = "0x49F9080", Offset = "0x49F7A80", VA = "0x1849F9080")]
    public VisorEffect(ImageEffectContext context, VisorEffectProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BB token=0x60000BB RVA=0x49F9080");
    }

    [Token(Token = "0x60000BC")]
    [Address(RVA = "0x49F9510", Offset = "0x49F7F10", VA = "0x1849F9510", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BC token=0x60000BC RVA=0x49F9510");
    }

    [Token(Token = "0x60000BD")]
    [Address(RVA = "0x49F9590", Offset = "0x49F7F90", VA = "0x1849F9590")]
    private void Initialize(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BD token=0x60000BD RVA=0x49F9590");
    }

    [Token(Token = "0x60000BE")]
    [Address(RVA = "0x49F99B0", Offset = "0x49F83B0", VA = "0x1849F99B0")]
    public void SetIntensity(float intensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BE token=0x60000BE RVA=0x49F99B0");
    }

    [Token(Token = "0x60000BF")]
    [Address(RVA = "0x49F99D0", Offset = "0x49F83D0", VA = "0x1849F99D0")]
    public void SetMask(EMask mask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BF token=0x60000BF RVA=0x49F99D0");
    }

    [Token(Token = "0x60000C0")]
    [Address(RVA = "0x49F9D30", Offset = "0x49F8730", VA = "0x1849F9D30")]
    public void DrawScratches(byte seed, int hitCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C0 token=0x60000C0 RVA=0x49F9D30");
    }

    [Token(Token = "0x60000C1")]
    [Address(RVA = "0x49FA1F0", Offset = "0x49F8BF0", VA = "0x1849FA1F0")]
    public void BreakCompletely(byte seed, bool isBroken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C1 token=0x60000C1 RVA=0x49FA1F0");
    }

    [Token(Token = "0x60000C2")]
    [Address(RVA = "0x49FAFB0", Offset = "0x49F99B0", VA = "0x1849FAFB0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C2 token=0x60000C2 RVA=0x49FAFB0");
    }

    [Token(Token = "0x60000C3")]
    [Address(RVA = "0x49FBB60", Offset = "0x49FA560", VA = "0x1849FBB60")]
    private void Modify(ImageEffectContext context, int source, int myTex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C3 token=0x60000C3 RVA=0x49FBB60");
    }

    [Token(Token = "0x60000C4")]
    [Address(RVA = "0x49FC870", Offset = "0x49FB270", VA = "0x1849FC870")]
    private void SetDefault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C4 token=0x60000C4 RVA=0x49FC870");
    }

    [Token(Token = "0x60000C5")]
    [Address(RVA = "0x49FC9D0", Offset = "0x49FB3D0", VA = "0x1849FC9D0")]
    private void ClearAllTextures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C5 token=0x60000C5 RVA=0x49FC9D0");
    }

    [Token(Token = "0x60000C6")]
    [Address(RVA = "0x49FCAF0", Offset = "0x49FB4F0", VA = "0x1849FCAF0")]
    private void SetSwing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C6 token=0x60000C6 RVA=0x49FCAF0");
    }

    [Token(Token = "0x60000C7")]
    [Address(RVA = "0x49FCF40", Offset = "0x49FB940", VA = "0x1849FCF40")]
    private void Draw(Vector3 position, Vector3 scale, float rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C7 token=0x60000C7 RVA=0x49FCF40");
    }

    [Token(Token = "0x60000C8")]
    [Address(RVA = "0x49FD210", Offset = "0x49FBC10", VA = "0x1849FD210")]
    static VisorEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C8 token=0x60000C8 RVA=0x49FD210");
    }
}
