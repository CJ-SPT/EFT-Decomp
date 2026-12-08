// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.PbrSkyStructure;
using UnityEngine.Rendering;

namespace RenderStackStructure.AmbientHighlightStructure;

[Token(Token = "0x2000374")]
public class AmbientHighlight : IAmbientHighlight, IFeature
{
    [Token(Token = "0x4001717")]
    [FieldOffset(Offset = "0x10")]
    private ISky _sky;

    [Token(Token = "0x4001718")]
    [FieldOffset(Offset = "0x18")]
    private List<AmbientDirectionalLight> _additionalLights;

    [Token(Token = "0x4001719")]
    [FieldOffset(Offset = "0x20")]
    private SphericalHarmonicsL2 _harmonics;

    [Token(Token = "0x400171A")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private readonly AmbientHighlightProfile Profile__BackingField;

    [Token(Token = "0x400171B")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private float SunHeight__BackingField;

    [Token(Token = "0x400171C")]
    [FieldOffset(Offset = "0x9C")]
    [CompilerGenerated]
    private bool UseFullHarmonics__BackingField;

    [Token(Token = "0x17000887")]
    public AmbientHighlightProfile Profile
    {
        [Token(Token = "0x6001744")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001744 nativeRVA=0x702D30.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x17000888")]
    public float SunHeight
    {
        [Token(Token = "0x6001745")]
        [Address(RVA = "0x14A1320", Offset = "0x149FD20", VA = "0x1814A1320")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001745 nativeRVA=0x14A1320.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.SunHeight__BackingField;
        }
        [Token(Token = "0x6001746")]
        [Address(RVA = "0x4A5D410", Offset = "0x4A5BE10", VA = "0x184A5D410")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001746 nativeRVA=0x4A5D410.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.SunHeight__BackingField = value;
        }
    }

    [Token(Token = "0x17000889")]
    public bool UseFullHarmonics
    {
        [Token(Token = "0x6001747")]
        [Address(RVA = "0xDC9A00", Offset = "0xDC8400", VA = "0x180DC9A00", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001747 nativeRVA=0xDC9A00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.UseFullHarmonics__BackingField;
        }
        [Token(Token = "0x6001748")]
        [Address(RVA = "0x1894780", Offset = "0x1893180", VA = "0x181894780", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06001748 nativeRVA=0x1894780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.UseFullHarmonics__BackingField = value;
        }
    }

    [Token(Token = "0x1700088A")]
    internal SphericalHarmonicsL2 Harmonics
    {
        [Token(Token = "0x6001749")]
        [Address(RVA = "0x4A5D420", Offset = "0x4A5BE20", VA = "0x184A5D420")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001749 token=0x6001749 RVA=0x4A5D420"); }
    }

    [Token(Token = "0x600174A")]
    [Address(RVA = "0x4A5D470", Offset = "0x4A5BE70", VA = "0x184A5D470")]
    public AmbientHighlight(AmbientHighlightProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600174A token=0x600174A RVA=0x4A5D470");
    }

    [Token(Token = "0x600174B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600174B token=0x600174B RVA=0x6C2000");
    }

    [Token(Token = "0x600174C")]
    [Address(RVA = "0x4A5D590", Offset = "0x4A5BF90", VA = "0x184A5D590", Slot = "7")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600174C token=0x600174C RVA=0x4A5D590");
    }

    [Token(Token = "0x600174D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600174D token=0x600174D RVA=0x6C2000");
    }

    [Token(Token = "0x600174E")]
    [Address(RVA = "0x4A5D600", Offset = "0x4A5C000", VA = "0x184A5D600", Slot = "10")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600174E token=0x600174E RVA=0x4A5D600");
    }

    [Token(Token = "0x600174F")]
    [Address(RVA = "0x4A5DB00", Offset = "0x4A5C500", VA = "0x184A5DB00", Slot = "8")]
    public void Initialize(IFeatureSet featureSet, ICameraRegistry cameraRegistry)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600174F token=0x600174F RVA=0x4A5DB00");
    }

    [Token(Token = "0x6001750")]
    [Address(RVA = "0x4A5DBB0", Offset = "0x4A5C5B0", VA = "0x184A5DBB0", Slot = "6")]
    public void SetAdditionalLights(IEnumerable<AmbientDirectionalLight> lights)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001750 token=0x6001750 RVA=0x4A5DBB0");
    }
}
