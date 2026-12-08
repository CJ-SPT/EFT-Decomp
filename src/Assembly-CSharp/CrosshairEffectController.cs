// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Data;
using RenderStackStructure.ImageEffects.CrosshairEffectStructure;
using RenderStackStructure.ScopeMaskRenderingStructure;
using RenderStackStructure.ThermalVisionStructure;

[Token(Token = "0x2000A56")]
public class CrosshairEffectController : ICrosshairEffectController, IDisposable
{
    [Token(Token = "0x4003D0A")]
    [FieldOffset(Offset = "0x10")]
    private readonly CameraType _cameraType;

    [Token(Token = "0x4003D0B")]
    [FieldOffset(Offset = "0x18")]
    private ICrosshairEffect _effect;

    [Token(Token = "0x4003D0C")]
    [FieldOffset(Offset = "0x20")]
    private RenderStackStructure.ThermalVisionStructure.IThermalVision _thermalVision;

    [Token(Token = "0x4003D0D")]
    [FieldOffset(Offset = "0x28")]
    private IOpticSight _opticSight;

    [Token(Token = "0x4003D0E")]
    [FieldOffset(Offset = "0x30")]
    private bool _isThermalVisionOn;

    [Token(Token = "0x4003D0F")]
    [FieldOffset(Offset = "0x31")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x17000B70")]
    public bool IsEnabled
    {
        [Token(Token = "0x6004936")]
        [Address(RVA = "0xC814D0", Offset = "0xC7FED0", VA = "0x180C814D0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004936 nativeRVA=0xC814D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x6004937")]
        [Address(RVA = "0xC814E0", Offset = "0xC7FEE0", VA = "0x180C814E0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06004937 nativeRVA=0xC814E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x6004938")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public CrosshairEffectController(CameraType cameraType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004938 token=0x6004938 RVA=0x700780");
    }

    [Token(Token = "0x6004939")]
    [Address(RVA = "0x1DD5EA0", Offset = "0x1DD48A0", VA = "0x181DD5EA0", Slot = "5")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004939 token=0x6004939 RVA=0x1DD5EA0");
    }

    [Token(Token = "0x600493A")]
    [Address(RVA = "0x1DD6080", Offset = "0x1DD4A80", VA = "0x181DD6080", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600493A token=0x600493A RVA=0x1DD6080");
    }

    [Token(Token = "0x600493B")]
    [Address(RVA = "0x1DD6250", Offset = "0x1DD4C50", VA = "0x181DD6250", Slot = "6")]
    public void SetOpticSight(IOpticSight opticSight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600493B token=0x600493B RVA=0x1DD6250");
    }

    [Token(Token = "0x600493C")]
    [Address(RVA = "0x1DD62E0", Offset = "0x1DD4CE0", VA = "0x181DD62E0")]
    private void OnThermalVisionActivated(CameraType cameraType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600493C token=0x600493C RVA=0x1DD62E0");
    }

    [Token(Token = "0x600493D")]
    [Address(RVA = "0x1DD62F0", Offset = "0x1DD4CF0", VA = "0x181DD62F0")]
    private void OnThermalVisionDeactivated(CameraType cameraType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600493D token=0x600493D RVA=0x1DD62F0");
    }

    [Token(Token = "0x600493E")]
    [Address(RVA = "0x1DD6300", Offset = "0x1DD4D00", VA = "0x181DD6300")]
    private void SetThermalVisionOn(CameraType cameraType, bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600493E token=0x600493E RVA=0x1DD6300");
    }

    [Token(Token = "0x600493F")]
    [Address(RVA = "0x1DD6450", Offset = "0x1DD4E50", VA = "0x181DD6450")]
    private void Apply()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600493F token=0x600493F RVA=0x1DD6450");
    }

    [Token(Token = "0x6004940")]
    [Address(RVA = "0x1DD6580", Offset = "0x1DD4F80", VA = "0x181DD6580")]
    private void SetCollimatorRendererVisible(IOpticSight opticSight, bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004940 token=0x6004940 RVA=0x1DD6580");
    }
}
