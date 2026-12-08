// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Water;

[Token(Token = "0x2002233")]
public sealed class WaterHashTracker
{
    [Token(Token = "0x400C4B3")]
    [FieldOffset(Offset = "0x10")]
    private int _propertiesHash;

    [Token(Token = "0x400C4B4")]
    [FieldOffset(Offset = "0x14")]
    private int _version;

    [Token(Token = "0x400C4B5")]
    [FieldOffset(Offset = "0x18")]
    private EWaterFeatureDirty _lastDirty;

    [Token(Token = "0x400C4B6")]
    [FieldOffset(Offset = "0x1C")]
    private EWaterFeatureDirty _pendingDirty;

    [Token(Token = "0x17001F88")]
    public int Version
    {
        [Token(Token = "0x600DC29")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        get
        {
            // Reimplemented token=0x0600DC29 nativeRVA=0x871A20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._version;
        }
    }

    [Token(Token = "0x17001F89")]
    public EWaterFeatureDirty LastDirty
    {
        [Token(Token = "0x600DC2A")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x0600DC2A nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lastDirty;
        }
    }

    [Token(Token = "0x17001F8A")]
    public bool HasPendingDirty
    {
        [Token(Token = "0x600DC2B")]
        [Address(RVA = "0xBF98A0", Offset = "0xBF82A0", VA = "0x180BF98A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC2B token=0x600DC2B RVA=0xBF98A0"); }
    }

    [Token(Token = "0x600DC2C")]
    [Address(RVA = "0xBF98B0", Offset = "0xBF82B0", VA = "0x180BF98B0")]
    public EWaterFeatureDirty DetectChanges(WaterProperties props)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC2C token=0x600DC2C RVA=0xBF98B0");
    }

    [Token(Token = "0x600DC2D")]
    [Address(RVA = "0xBF9920", Offset = "0xBF8320", VA = "0x180BF9920")]
    public void Invalidate(EWaterFeatureDirty dirty)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC2D token=0x600DC2D RVA=0xBF9920");
    }

    [Token(Token = "0x600DC2E")]
    [Address(RVA = "0xBF9930", Offset = "0xBF8330", VA = "0x180BF9930")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC2E token=0x600DC2E RVA=0xBF9930");
    }

    [Token(Token = "0x600DC2F")]
    [Address(RVA = "0xBF9940", Offset = "0xBF8340", VA = "0x180BF9940")]
    private static int ComputeHash(WaterProperties props)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC2F token=0x600DC2F RVA=0xBF9940");
    }

    [Token(Token = "0x600DC30")]
    [Address(RVA = "0xBF9DA0", Offset = "0xBF87A0", VA = "0x180BF9DA0")]
    private static int HashDynamicFoam(WaterProperties.DynamicWaterFoam prop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC30 token=0x600DC30 RVA=0xBF9DA0");
    }

    [Token(Token = "0x600DC31")]
    [Address(RVA = "0xBFA050", Offset = "0xBF8A50", VA = "0x180BFA050")]
    private static int HashUnderwaterColor(WaterProperties.UnderwaterColor prop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC31 token=0x600DC31 RVA=0xBFA050");
    }

    [Token(Token = "0x600DC32")]
    [Address(RVA = "0xBFA440", Offset = "0xBF8E40", VA = "0x180BFA440")]
    private static int HashUnderwaterDepth(WaterProperties.UnderwaterDepth prop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC32 token=0x600DC32 RVA=0xBFA440");
    }

    [Token(Token = "0x600DC33")]
    [Address(RVA = "0xBFA8B0", Offset = "0xBF92B0", VA = "0x180BFA8B0")]
    private static int HashUnderwaterScattering(WaterProperties.UnderwaterScattering prop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC33 token=0x600DC33 RVA=0xBFA8B0");
    }

    [Token(Token = "0x600DC34")]
    [Address(RVA = "0xBFAB90", Offset = "0xBF9590", VA = "0x180BFAB90")]
    private static int HashUnderwaterAbsorption(WaterProperties.UnderwaterAbsorption prop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC34 token=0x600DC34 RVA=0xBFAB90");
    }

    [Token(Token = "0x600DC35")]
    [Address(RVA = "0xBFAE70", Offset = "0xBF9870", VA = "0x180BFAE70")]
    private static int HashUnderwaterRefraction(WaterProperties.UnderwaterRefraction prop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC35 token=0x600DC35 RVA=0xBFAE70");
    }

    [Token(Token = "0x600DC36")]
    [Address(RVA = "0xBFB030", Offset = "0xBF9A30", VA = "0x180BFB030")]
    private static int HashVector3(Vector3 v)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC36 token=0x600DC36 RVA=0xBFB030");
    }

    [Token(Token = "0x600DC37")]
    [Address(RVA = "0xBFB0A0", Offset = "0xBF9AA0", VA = "0x180BFB0A0")]
    private static int HashColor(Color c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC37 token=0x600DC37 RVA=0xBFB0A0");
    }

    [Token(Token = "0x600DC38")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public WaterHashTracker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC38 token=0x600DC38 RVA=0x6C2000");
    }
}
