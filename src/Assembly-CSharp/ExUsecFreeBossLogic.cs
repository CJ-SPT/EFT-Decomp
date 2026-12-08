// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000305")]
public class ExUsecFreeBossLogic : ABossLogic
{
    [Token(Token = "0x4000FB7")]
    private const float MAX_CORE_POINT_DIST = 100f;

    [Token(Token = "0x4000FB8")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private bool HaveCorePoint__BackingField;

    [Token(Token = "0x4000FB9")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private Vector3 CorePoint__BackingField;

    [Token(Token = "0x4000FBA")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool CorePointIsIndoor__BackingField;

    [Token(Token = "0x4000FBB")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private int CorePointPlaceId__BackingField;

    [Token(Token = "0x1700047E")]
    public bool HaveCorePoint
    {
        [Token(Token = "0x6001345")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001345 nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HaveCorePoint__BackingField;
        }
        [Token(Token = "0x6001346")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001346 nativeRVA=0x6C3760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HaveCorePoint__BackingField = value;
        }
    }

    [Token(Token = "0x1700047F")]
    public Vector3 CorePoint
    {
        [Token(Token = "0x6001347")]
        [Address(RVA = "0x75CC30", Offset = "0x75B630", VA = "0x18075CC30")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001347 token=0x6001347 RVA=0x75CC30"); }
        [Token(Token = "0x6001348")]
        [Address(RVA = "0x75CC50", Offset = "0x75B650", VA = "0x18075CC50")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001348 token=0x6001348 RVA=0x75CC50"); }
    }

    [Token(Token = "0x17000480")]
    public bool CorePointIsIndoor
    {
        [Token(Token = "0x6001349")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001349 nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CorePointIsIndoor__BackingField;
        }
        [Token(Token = "0x600134A")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600134A nativeRVA=0x75CC60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CorePointIsIndoor__BackingField = value;
        }
    }

    [Token(Token = "0x17000481")]
    public int CorePointPlaceId
    {
        [Token(Token = "0x600134B")]
        [Address(RVA = "0x70EAD0", Offset = "0x70D4D0", VA = "0x18070EAD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600134B nativeRVA=0x70EAD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CorePointPlaceId__BackingField;
        }
        [Token(Token = "0x600134C")]
        [Address(RVA = "0x75CC70", Offset = "0x75B670", VA = "0x18075CC70")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600134C nativeRVA=0x75CC70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CorePointPlaceId__BackingField = value;
        }
    }

    [Token(Token = "0x600134D")]
    [Address(RVA = "0x75CC80", Offset = "0x75B680", VA = "0x18075CC80")]
    public ExUsecFreeBossLogic(BotOwner owner, BotBoss bossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600134D token=0x600134D RVA=0x75CC80");
    }

    [Token(Token = "0x600134E")]
    [Address(RVA = "0x75CC90", Offset = "0x75B690", VA = "0x18075CC90", Slot = "4")]
    public override void SetPatrolMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600134E token=0x600134E RVA=0x75CC90");
    }

    [Token(Token = "0x600134F")]
    [Address(RVA = "0x75CDB0", Offset = "0x75B7B0", VA = "0x18075CDB0", Slot = "5")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600134F token=0x600134F RVA=0x75CDB0");
    }

    [Token(Token = "0x6001350")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public override void BossLogicUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001350 token=0x6001350 RVA=0x6C2000");
    }

    [Token(Token = "0x6001351")]
    [Address(RVA = "0x75CE00", Offset = "0x75B800", VA = "0x18075CE00", Slot = "8")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001351 token=0x6001351 RVA=0x75CE00");
    }

    [Token(Token = "0x6001352")]
    [Address(RVA = "0x75CF90", Offset = "0x75B990", VA = "0x18075CF90")]
    public void Support(Vector3 pos, BotOwner caller, int envId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001352 token=0x6001352 RVA=0x75CF90");
    }

    [Token(Token = "0x6001353")]
    [Address(RVA = "0x75D460", Offset = "0x75BE60", VA = "0x18075D460", Slot = "9")]
    public override void CopyData(ABossLogic bossBossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001353 token=0x6001353 RVA=0x75D460");
    }

    [Token(Token = "0x6001354")]
    [Address(RVA = "0x75D4F0", Offset = "0x75BEF0", VA = "0x18075D4F0")]
    public void EnsureCorePoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001354 token=0x6001354 RVA=0x75D4F0");
    }

    [Token(Token = "0x6001355")]
    [Address(RVA = "0x75D500", Offset = "0x75BF00", VA = "0x18075D500")]
    private void TryClaimCorePoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001355 token=0x6001355 RVA=0x75D500");
    }
}
