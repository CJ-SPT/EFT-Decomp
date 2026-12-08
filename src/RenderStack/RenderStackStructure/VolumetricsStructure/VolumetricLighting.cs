// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Core.Attributes;
using Unity.Jobs;
using UnityEngine;

namespace RenderStackStructure.VolumetricsStructure;

[Token(Token = "0x2000126")]
public class VolumetricLighting : IVolumetricLight, IRenderStackObjectHost<VolumetricLight>, IRenderStackObjectHost, IFeature
{
    [Token(Token = "0x4000924")]
    [FieldOffset(Offset = "0x10")]
    private readonly VolumetricLightingProfile _profile;

    [Token(Token = "0x4000925")]
    [FieldOffset(Offset = "0x18")]
    private readonly Mesh _pointLightMesh;

    [Token(Token = "0x4000926")]
    [FieldOffset(Offset = "0x20")]
    private readonly Mesh _spotLightMesh;

    [Token(Token = "0x4000927")]
    [FieldOffset(Offset = "0x28")]
    private readonly VolumetricLightStorage _storage;

    [Token(Token = "0x4000928")]
    [FieldOffset(Offset = "0x30")]
    private readonly VolumetricBatchCollection _batches;

    [Token(Token = "0x4000929")]
    [FieldOffset(Offset = "0x38")]
    private bool _enabled;

    [Token(Token = "0x400092A")]
    [FieldOffset(Offset = "0x3C")]
    private VolumetricResolution _resolution;

    [Token(Token = "0x400092B")]
    [FieldOffset(Offset = "0x40")]
    private JobHandle _handle;

    [Token(Token = "0x400092C")]
    [FieldOffset(Offset = "0x50")]
    private bool _scheduled;

    [Token(Token = "0x400092D")]
    [FieldOffset(Offset = "0x54")]
    private int _preparedFrame;

    [Token(Token = "0x400092E")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private readonly Texture2D DitheringTexture__BackingField;

    [Token(Token = "0x400092F")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private readonly Texture3D NoiseTexture__BackingField;

    [Token(Token = "0x4000930")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Action<bool> m_EnabledChanged;

    [Token(Token = "0x4000931")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action<VolumetricResolution> m_ResolutionChanged;

    [Token(Token = "0x1700035A")]
    public Texture2D DitheringTexture
    {
        [Token(Token = "0x60007E7")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060007E7 nativeRVA=0x722750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.DitheringTexture__BackingField;
        }
    }

    [Token(Token = "0x1700035B")]
    public Texture3D NoiseTexture
    {
        [Token(Token = "0x60007E8")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060007E8 nativeRVA=0x7227C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.NoiseTexture__BackingField;
        }
    }

    [Token(Token = "0x1700035C")]
    public Texture DefaultSpotCookie
    {
        [Token(Token = "0x60007E9")]
        [Address(RVA = "0x11BF360", Offset = "0x11BDD60", VA = "0x1811BF360")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007E9 token=0x60007E9 RVA=0x11BF360"); }
    }

    [Token(Token = "0x1700035D")]
    [Observable]
    public int LightCount
    {
        [Token(Token = "0x60007EA")]
        [Address(RVA = "0x4AD88D0", Offset = "0x4AD72D0", VA = "0x184AD88D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007EA token=0x60007EA RVA=0x4AD88D0"); }
    }

    [Token(Token = "0x1700035E")]
    internal VolumetricLightStorage Storage
    {
        [Token(Token = "0x60007EB")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060007EB nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._storage;
        }
    }

    [Token(Token = "0x1700035F")]
    internal VolumetricBatchCollection Batches
    {
        [Token(Token = "0x60007EC")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060007EC nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._batches;
        }
    }

    [Token(Token = "0x17000360")]
    public bool IsEnabled
    {
        [Token(Token = "0x60007ED")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70", Slot = "4")]
        get
        {
            // Reimplemented token=0x060007ED nativeRVA=0x73CB70.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
        [Token(Token = "0x60007EE")]
        [Address(RVA = "0x4AD8930", Offset = "0x4AD7330", VA = "0x184AD8930", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007EE token=0x60007EE RVA=0x4AD8930"); }
    }

    [Token(Token = "0x17000361")]
    public VolumetricResolution Resolution
    {
        [Token(Token = "0x60007EF")]
        [Address(RVA = "0x871A80", Offset = "0x870480", VA = "0x180871A80", Slot = "6")]
        get
        {
            // Reimplemented token=0x060007EF nativeRVA=0x871A80.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._resolution;
        }
        [Token(Token = "0x60007F0")]
        [Address(RVA = "0x4AD8960", Offset = "0x4AD7360", VA = "0x184AD8960", Slot = "7")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007F0 token=0x60007F0 RVA=0x4AD8960"); }
    }

    [Token(Token = "0x14000007")]
    public event Action<bool> EnabledChanged
    {
        [Token(Token = "0x60007F1")]
        [Address(RVA = "0x4AD8990", Offset = "0x4AD7390", VA = "0x184AD8990")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007F1 token=0x60007F1 RVA=0x4AD8990"); }
        [Token(Token = "0x60007F2")]
        [Address(RVA = "0x4AD8AA0", Offset = "0x4AD74A0", VA = "0x184AD8AA0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007F2 token=0x60007F2 RVA=0x4AD8AA0"); }
    }

    [Token(Token = "0x14000008")]
    public event Action<VolumetricResolution> ResolutionChanged
    {
        [Token(Token = "0x60007F3")]
        [Address(RVA = "0x4AD8BB0", Offset = "0x4AD75B0", VA = "0x184AD8BB0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007F3 token=0x60007F3 RVA=0x4AD8BB0"); }
        [Token(Token = "0x60007F4")]
        [Address(RVA = "0x4AD8CC0", Offset = "0x4AD76C0", VA = "0x184AD8CC0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007F4 token=0x60007F4 RVA=0x4AD8CC0"); }
    }

    [Token(Token = "0x60007F5")]
    [Address(RVA = "0x4AD8DD0", Offset = "0x4AD77D0", VA = "0x184AD8DD0")]
    public VolumetricLighting(VolumetricLightingProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007F5 token=0x60007F5 RVA=0x4AD8DD0");
    }

    [Token(Token = "0x60007F6")]
    [Address(RVA = "0x4AD91E0", Offset = "0x4AD7BE0", VA = "0x184AD91E0", Slot = "14")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007F6 token=0x60007F6 RVA=0x4AD91E0");
    }

    [Token(Token = "0x60007F7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "16")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007F7 token=0x60007F7 RVA=0x6C2000");
    }

    [Token(Token = "0x60007F8")]
    [Address(RVA = "0x4AD9260", Offset = "0x4AD7C60", VA = "0x184AD9260", Slot = "17")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007F8 token=0x60007F8 RVA=0x4AD9260");
    }

    [Token(Token = "0x60007F9")]
    [Address(RVA = "0x4AD92E0", Offset = "0x4AD7CE0", VA = "0x184AD92E0", Slot = "18")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007F9 token=0x60007F9 RVA=0x4AD92E0");
    }

    [Token(Token = "0x60007FA")]
    [Address(RVA = "0x4AD9540", Offset = "0x4AD7F40", VA = "0x184AD9540", Slot = "8")]
    public void Register(VolumetricLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007FA token=0x60007FA RVA=0x4AD9540");
    }

    [Token(Token = "0x60007FB")]
    [Address(RVA = "0x4AD9DE0", Offset = "0x4AD87E0", VA = "0x184AD9DE0", Slot = "9")]
    public void Unregister(VolumetricLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007FB token=0x60007FB RVA=0x4AD9DE0");
    }

    [Token(Token = "0x60007FC")]
    [Address(RVA = "0x4AD9E40", Offset = "0x4AD8840", VA = "0x184AD9E40", Slot = "10")]
    public void Changed(VolumetricLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007FC token=0x60007FC RVA=0x4AD9E40");
    }

    [Token(Token = "0x60007FD")]
    [Address(RVA = "0x4ADA6D0", Offset = "0x4AD90D0", VA = "0x184ADA6D0", Slot = "13")]
    public void Flush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007FD token=0x60007FD RVA=0x4ADA6D0");
    }

    [Token(Token = "0x60007FE")]
    [Address(RVA = "0x4ADA8D0", Offset = "0x4AD92D0", VA = "0x184ADA8D0")]
    internal Mesh GetMesh(VolumetricLightKind kind)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007FE token=0x60007FE RVA=0x4ADA8D0");
    }

    [Token(Token = "0x60007FF")]
    [Address(RVA = "0x4ADA8E0", Offset = "0x4AD92E0", VA = "0x184ADA8E0")]
    internal bool PrepareFrameData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007FF token=0x60007FF RVA=0x4ADA8E0");
    }

    [Token(Token = "0x6000800")]
    [Address(RVA = "0x4ADAA00", Offset = "0x4AD9400", VA = "0x184ADAA00")]
    private void ScheduleFrameData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000800 token=0x6000800 RVA=0x4ADAA00");
    }

    [Token(Token = "0x6000801")]
    [Address(RVA = "0x4ADAB20", Offset = "0x4AD9520", VA = "0x184ADAB20")]
    private void CompleteJobs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000801 token=0x6000801 RVA=0x4ADAB20");
    }

    [Token(Token = "0x6000802")]
    [Address(RVA = "0x4ADAB90", Offset = "0x4AD9590", VA = "0x184ADAB90")]
    private void InvalidateFrameData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000802 token=0x6000802 RVA=0x4ADAB90");
    }

    [Token(Token = "0x6000803")]
    [Address(RVA = "0x4ADAC00", Offset = "0x4AD9600", VA = "0x184ADAC00")]
    private VolumetricLightData CreateData(VolumetricLight light, Light source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000803 token=0x6000803 RVA=0x4ADAC00");
    }

    [Token(Token = "0x6000804")]
    [Address(RVA = "0x4ADB030", Offset = "0x4AD9A30", VA = "0x184ADB030")]
    private static bool TryGetSource(VolumetricLight light, out Light source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000804 token=0x6000804 RVA=0x4ADB030");
    }
}
