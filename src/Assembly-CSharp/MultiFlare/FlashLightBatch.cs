// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Jobs;

namespace MultiFlare;

[Token(Token = "0x2000F50")]
public class FlashLightBatch : FlareBatch
{
    [Token(Token = "0x4005F5E")]
    [FieldOffset(Offset = "0x58")]
    private readonly FlareOverlapSettings _settings;

    [Token(Token = "0x4005F5F")]
    [FieldOffset(Offset = "0x60")]
    private readonly LightStorage _lightStorage;

    [Token(Token = "0x17001009")]
    public override bool IsInstant
    {
        [Token(Token = "0x6006793")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
        get
        {
            // Reimplemented token=0x06006793 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6006794")]
    [Address(RVA = "0x20DA990", Offset = "0x20D9390", VA = "0x1820DA990")]
    public FlashLightBatch(ProFlareAtlas atlas, FlareOverlapSettings settings, LightStorage lightStorage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006794 token=0x6006794 RVA=0x20DA990");
    }

    [Token(Token = "0x6006795")]
    [Address(RVA = "0x20DAAC0", Offset = "0x20D94C0", VA = "0x1820DAAC0", Slot = "8")]
    protected override JobHandle ScheduleInternal(JobHandle dependsOn, NativeList<FlareData> flares, NativeList<FlareGpuData> gpuData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006795 token=0x6006795 RVA=0x20DAAC0");
    }
}
