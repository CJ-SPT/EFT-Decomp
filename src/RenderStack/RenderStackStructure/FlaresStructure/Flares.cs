// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.FlaresStructure.Data;

namespace RenderStackStructure.FlaresStructure;

[Token(Token = "0x200028E")]
public class Flares : IFlares, IRenderStackObjectHost<FlareLight>, IRenderStackObjectHost, IFeature
{
    [Token(Token = "0x4001146")]
    [FieldOffset(Offset = "0x10")]
    private readonly FlaresProfile _profile;

    [Token(Token = "0x4001147")]
    [FieldOffset(Offset = "0x18")]
    private readonly LightStorage _lightStorage;

    [Token(Token = "0x4001148")]
    [FieldOffset(Offset = "0x20")]
    private readonly BatchCollection _batches;

    [Token(Token = "0x4001149")]
    [FieldOffset(Offset = "0x28")]
    private readonly DynamicValues _dynamicValues;

    [Token(Token = "0x170006DC")]
    internal LightStorage LightStorage
    {
        [Token(Token = "0x6001131")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06001131 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lightStorage;
        }
    }

    [Token(Token = "0x170006DD")]
    internal BatchCollection Batches
    {
        [Token(Token = "0x6001132")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06001132 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._batches;
        }
    }

    [Token(Token = "0x6001133")]
    [Address(RVA = "0x4B60760", Offset = "0x4B5F160", VA = "0x184B60760")]
    public Flares(FlaresProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001133 token=0x6001133 RVA=0x4B60760");
    }

    [Token(Token = "0x6001134")]
    [Address(RVA = "0x4B60C00", Offset = "0x4B5F600", VA = "0x184B60C00", Slot = "18")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001134 token=0x6001134 RVA=0x4B60C00");
    }

    [Token(Token = "0x6001135")]
    [Address(RVA = "0x4B61090", Offset = "0x4B5FA90", VA = "0x184B61090", Slot = "14")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001135 token=0x6001135 RVA=0x4B61090");
    }

    [Token(Token = "0x6001136")]
    [Address(RVA = "0x4B61130", Offset = "0x4B5FB30", VA = "0x184B61130", Slot = "16")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001136 token=0x6001136 RVA=0x4B61130");
    }

    [Token(Token = "0x6001137")]
    [Address(RVA = "0x4B61390", Offset = "0x4B5FD90", VA = "0x184B61390", Slot = "17")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001137 token=0x6001137 RVA=0x4B61390");
    }

    [Token(Token = "0x6001138")]
    [Address(RVA = "0x4B613B0", Offset = "0x4B5FDB0", VA = "0x184B613B0", Slot = "4")]
    public void ToggleNightVisionMode(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001138 token=0x6001138 RVA=0x4B613B0");
    }

    [Token(Token = "0x6001139")]
    [Address(RVA = "0x4B613D0", Offset = "0x4B5FDD0", VA = "0x184B613D0", Slot = "5")]
    public void SetBlindnessProtectionFactor(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001139 token=0x6001139 RVA=0x4B613D0");
    }

    [Token(Token = "0x600113A")]
    [Address(RVA = "0x4B61420", Offset = "0x4B5FE20", VA = "0x184B61420", Slot = "8")]
    public void Register(FlareLight flareLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600113A token=0x600113A RVA=0x4B61420");
    }

    [Token(Token = "0x600113B")]
    [Address(RVA = "0x4B61810", Offset = "0x4B60210", VA = "0x184B61810", Slot = "9")]
    public void Unregister(FlareLight flareLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600113B token=0x600113B RVA=0x4B61810");
    }

    [Token(Token = "0x600113C")]
    [Address(RVA = "0x4B61C20", Offset = "0x4B60620", VA = "0x184B61C20")]
    private void CompleteRendering()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600113C token=0x600113C RVA=0x4B61C20");
    }

    [Token(Token = "0x600113D")]
    [Address(RVA = "0x4B61E50", Offset = "0x4B60850", VA = "0x184B61E50", Slot = "10")]
    public void Changed(FlareLight flareLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600113D token=0x600113D RVA=0x4B61E50");
    }

    [Token(Token = "0x600113E")]
    [Address(RVA = "0x4B61E80", Offset = "0x4B60880", VA = "0x184B61E80", Slot = "6")]
    public bool Contains(FlareLight flareLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600113E token=0x600113E RVA=0x4B61E80");
    }

    [Token(Token = "0x600113F")]
    [Address(RVA = "0x4B61EA0", Offset = "0x4B608A0", VA = "0x184B61EA0", Slot = "13")]
    public void Flush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600113F token=0x600113F RVA=0x4B61EA0");
    }

    [Token(Token = "0x6001140")]
    [Address(RVA = "0x4B62160", Offset = "0x4B60B60", VA = "0x184B62160", Slot = "7")]
    public ref FlareLightData AccessLightData(FlareLight flareLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001140 token=0x6001140 RVA=0x4B62160");
    }

    [Token(Token = "0x6001141")]
    [Address(RVA = "0x4B62180", Offset = "0x4B60B80", VA = "0x184B62180")]
    private static bool HasFlares(IReadOnlyList<FlareBatch> batches)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001141 token=0x6001141 RVA=0x4B62180");
    }

    [Token(Token = "0x6001142")]
    [Address(RVA = "0x4B62270", Offset = "0x4B60C70", VA = "0x184B62270")]
    private void CalculateInstantBatches()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001142 token=0x6001142 RVA=0x4B62270");
    }
}
