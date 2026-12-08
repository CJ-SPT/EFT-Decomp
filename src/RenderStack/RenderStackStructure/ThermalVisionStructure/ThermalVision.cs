// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;

namespace RenderStackStructure.ThermalVisionStructure;

[Token(Token = "0x200012E")]
public class ThermalVision : IThermalVision, IFeature
{
    [Token(Token = "0x4000956")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly ThermalVisionProfile Profile__BackingField;

    [Token(Token = "0x4000957")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<CameraType> m_Activated;

    [Token(Token = "0x4000958")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<CameraType> m_Deactivated;

    [Token(Token = "0x4000959")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<CameraType, ThermalVisionState> m_StateApplied;

    [Token(Token = "0x17000370")]
    public ThermalVisionProfile Profile
    {
        [Token(Token = "0x600082E")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600082E nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x1400000B")]
    public event Action<CameraType> Activated
    {
        [Token(Token = "0x600082F")]
        [Address(RVA = "0x4ADD760", Offset = "0x4ADC160", VA = "0x184ADD760", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600082F token=0x600082F RVA=0x4ADD760"); }
        [Token(Token = "0x6000830")]
        [Address(RVA = "0x4ADD870", Offset = "0x4ADC270", VA = "0x184ADD870", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000830 token=0x6000830 RVA=0x4ADD870"); }
    }

    [Token(Token = "0x1400000C")]
    public event Action<CameraType> Deactivated
    {
        [Token(Token = "0x6000831")]
        [Address(RVA = "0x4ADD980", Offset = "0x4ADC380", VA = "0x184ADD980", Slot = "6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000831 token=0x6000831 RVA=0x4ADD980"); }
        [Token(Token = "0x6000832")]
        [Address(RVA = "0x4ADDA90", Offset = "0x4ADC490", VA = "0x184ADDA90", Slot = "7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000832 token=0x6000832 RVA=0x4ADDA90"); }
    }

    [Token(Token = "0x1400000D")]
    public event Action<CameraType, ThermalVisionState> StateApplied
    {
        [Token(Token = "0x6000833")]
        [Address(RVA = "0x4ADDBA0", Offset = "0x4ADC5A0", VA = "0x184ADDBA0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000833 token=0x6000833 RVA=0x4ADDBA0"); }
        [Token(Token = "0x6000834")]
        [Address(RVA = "0x4ADDCB0", Offset = "0x4ADC6B0", VA = "0x184ADDCB0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000834 token=0x6000834 RVA=0x4ADDCB0"); }
    }

    [Token(Token = "0x6000835")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public ThermalVision(ThermalVisionProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000835 token=0x6000835 RVA=0x700780");
    }

    [Token(Token = "0x6000836")]
    [Address(RVA = "0x1402750", Offset = "0x1401150", VA = "0x181402750", Slot = "15")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000836 token=0x6000836 RVA=0x1402750");
    }

    [Token(Token = "0x6000837")]
    [Address(RVA = "0x4ADDDC0", Offset = "0x4ADC7C0", VA = "0x184ADDDC0", Slot = "11")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000837 token=0x6000837 RVA=0x4ADDDC0");
    }

    [Token(Token = "0x6000838")]
    [Address(RVA = "0x89A190", Offset = "0x898B90", VA = "0x18089A190", Slot = "8")]
    public void Activate(CameraType cameraType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000838 token=0x6000838 RVA=0x89A190");
    }

    [Token(Token = "0x6000839")]
    [Address(RVA = "0x89ACC0", Offset = "0x8996C0", VA = "0x18089ACC0", Slot = "9")]
    public void Deactivate(CameraType cameraType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000839 token=0x6000839 RVA=0x89ACC0");
    }

    [Token(Token = "0x600083A")]
    [Address(RVA = "0x1217280", Offset = "0x1215C80", VA = "0x181217280", Slot = "10")]
    public void ApplyState(CameraType cameraType, ThermalVisionState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600083A token=0x600083A RVA=0x1217280");
    }

    [Token(Token = "0x600083B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600083B token=0x600083B RVA=0x6C2000");
    }

    [Token(Token = "0x600083C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "14")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600083C token=0x600083C RVA=0x6C2000");
    }
}
