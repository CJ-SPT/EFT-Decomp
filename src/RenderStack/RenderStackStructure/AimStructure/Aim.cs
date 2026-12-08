// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.AimStructure;

[Token(Token = "0x200037A")]
public class Aim : IAim, IFeature
{
    [Token(Token = "0x4001736")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly AimProfile Profile__BackingField;

    [Token(Token = "0x4001737")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x17000895")]
    public AimProfile Profile
    {
        [Token(Token = "0x6001766")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001766 nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x17000896")]
    public bool IsEnabled
    {
        [Token(Token = "0x6001767")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001767 nativeRVA=0x8BBC40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x6001768")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06001768 nativeRVA=0x9624D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x6001769")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public Aim(AimProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001769 token=0x6001769 RVA=0x700780");
    }

    [Token(Token = "0x600176A")]
    [Address(RVA = "0x4A5F550", Offset = "0x4A5DF50", VA = "0x184A5F550", Slot = "6")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600176A token=0x600176A RVA=0x4A5F550");
    }

    [Token(Token = "0x600176B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600176B token=0x600176B RVA=0x6C2000");
    }

    [Token(Token = "0x600176C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600176C token=0x600176C RVA=0x6C2000");
    }

    [Token(Token = "0x600176D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600176D token=0x600176D RVA=0x6C2000");
    }
}
