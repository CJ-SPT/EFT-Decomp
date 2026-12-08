// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.CrosshairFeatureStructure;

[Token(Token = "0x200034A")]
public class CrosshairFeature : ICrosshairFeature, IFeature
{
    [Token(Token = "0x400161E")]
    private const float SCALE_DECREASE_RATIO = 0.1f;

    [Token(Token = "0x400161F")]
    [FieldOffset(Offset = "0x10")]
    private float _scale;

    [Token(Token = "0x4001620")]
    [FieldOffset(Offset = "0x14")]
    private float _shrinkSize;

    [Token(Token = "0x4001621")]
    [FieldOffset(Offset = "0x18")]
    private float _minPixelCullSize;

    [Token(Token = "0x4001622")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly CrosshairFeatureProfile Profile__BackingField;

    [Token(Token = "0x4001623")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x4001624")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private SkinnedMeshRenderer Renderer__BackingField;

    [Token(Token = "0x4001625")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private bool UseGeometryShrinking__BackingField;

    [Token(Token = "0x1700082A")]
    public CrosshairFeatureProfile Profile
    {
        [Token(Token = "0x6001625")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001625 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x1700082B")]
    public bool IsEnabled
    {
        [Token(Token = "0x6001626")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001626 nativeRVA=0x90B210.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x6001627")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06001627 nativeRVA=0x90B200.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x1700082C")]
    public SkinnedMeshRenderer Renderer
    {
        [Token(Token = "0x6001628")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001628 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Renderer__BackingField;
        }
        [Token(Token = "0x6001629")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001629 token=0x6001629 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x1700082D")]
    public float Scale
    {
        [Token(Token = "0x600162A")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        get
        {
            // Reimplemented token=0x0600162A nativeRVA=0x7262B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._scale;
        }
    }

    [Token(Token = "0x1700082E")]
    public float ShrinkSize
    {
        [Token(Token = "0x600162B")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        get
        {
            // Reimplemented token=0x0600162B nativeRVA=0xA52A40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shrinkSize;
        }
    }

    [Token(Token = "0x1700082F")]
    public float MinPixelCullSize
    {
        [Token(Token = "0x600162C")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        get
        {
            // Reimplemented token=0x0600162C nativeRVA=0x8B9A90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._minPixelCullSize;
        }
    }

    [Token(Token = "0x17000830")]
    public bool UseGeometryShrinking
    {
        [Token(Token = "0x600162D")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600162D nativeRVA=0x73CB70.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.UseGeometryShrinking__BackingField;
        }
        [Token(Token = "0x600162E")]
        [Address(RVA = "0x73CB80", Offset = "0x73B580", VA = "0x18073CB80", Slot = "7")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600162E nativeRVA=0x73CB80.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.UseGeometryShrinking__BackingField = value;
        }
    }

    [Token(Token = "0x600162F")]
    [Address(RVA = "0x4A4B690", Offset = "0x4A4A090", VA = "0x184A4B690")]
    public CrosshairFeature(CrosshairFeatureProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600162F token=0x600162F RVA=0x4A4B690");
    }

    [Token(Token = "0x6001630")]
    [Address(RVA = "0x4A4B6F0", Offset = "0x4A4A0F0", VA = "0x184A4B6F0", Slot = "12")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001630 token=0x6001630 RVA=0x4A4B6F0");
    }

    [Token(Token = "0x6001631")]
    [Address(RVA = "0x4A4B760", Offset = "0x4A4A160", VA = "0x184A4B760", Slot = "8")]
    public void SetRenderer(SkinnedMeshRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001631 token=0x6001631 RVA=0x4A4B760");
    }

    [Token(Token = "0x6001632")]
    [Address(RVA = "0x4A4B920", Offset = "0x4A4A320", VA = "0x184A4B920", Slot = "9")]
    public void SetCrosshair(bool enabled, Mesh mesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001632 token=0x6001632 RVA=0x4A4B920");
    }

    [Token(Token = "0x6001633")]
    [Address(RVA = "0x4A4BB70", Offset = "0x4A4A570", VA = "0x184A4BB70", Slot = "10")]
    public void SetRasterizationProperties(float shrinkSize, float minPixelCullSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001633 token=0x6001633 RVA=0x4A4BB70");
    }

    [Token(Token = "0x6001634")]
    [Address(RVA = "0x4A4BB80", Offset = "0x4A4A580", VA = "0x184A4BB80", Slot = "11")]
    public void UpdateTransform(Vector3 position, Vector3 rotation, float scale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001634 token=0x6001634 RVA=0x4A4BB80");
    }

    [Token(Token = "0x6001635")]
    [Address(RVA = "0x4A4BDF0", Offset = "0x4A4A7F0", VA = "0x184A4BDF0", Slot = "16")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001635 token=0x6001635 RVA=0x4A4BDF0");
    }

    [Token(Token = "0x6001636")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "14")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001636 token=0x6001636 RVA=0x6C2000");
    }

    [Token(Token = "0x6001637")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "15")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001637 token=0x6001637 RVA=0x6C2000");
    }
}
