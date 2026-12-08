// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.GlobalFogStructure;

[Token(Token = "0x2000283")]
public class GlobalFog : IFeature
{
    [Token(Token = "0x400110E")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly GlobalFogProfile Profile__BackingField;

    [Token(Token = "0x400110F")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x170006AE")]
    public GlobalFogProfile Profile
    {
        [Token(Token = "0x60010E5")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060010E5 nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x170006AF")]
    public bool IsEnabled
    {
        [Token(Token = "0x60010E6")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060010E6 nativeRVA=0x8BBC40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x60010E7")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060010E7 nativeRVA=0x9624D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x60010E8")]
    [Address(RVA = "0x4B5E220", Offset = "0x4B5CC20", VA = "0x184B5E220")]
    public GlobalFog(GlobalFogProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010E8 token=0x60010E8 RVA=0x4B5E220");
    }

    [Token(Token = "0x60010E9")]
    [Address(RVA = "0x4B5E290", Offset = "0x4B5CC90", VA = "0x184B5E290", Slot = "4")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010E9 token=0x60010E9 RVA=0x4B5E290");
    }

    [Token(Token = "0x60010EA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010EA token=0x60010EA RVA=0x6C2000");
    }

    [Token(Token = "0x60010EB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010EB token=0x60010EB RVA=0x6C2000");
    }

    [Token(Token = "0x60010EC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010EC token=0x60010EC RVA=0x6C2000");
    }
}
