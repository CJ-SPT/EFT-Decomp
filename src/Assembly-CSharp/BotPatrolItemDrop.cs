// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x20005A8")]
public class BotPatrolItemDrop : BotData
{
    [Token(Token = "0x4001EE5")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool CanDropItem__BackingField;

    [Token(Token = "0x17000686")]
    public bool CanDropItem
    {
        [Token(Token = "0x6002A18")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002A18 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanDropItem__BackingField;
        }
        [Token(Token = "0x6002A19")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002A19 nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CanDropItem__BackingField = value;
        }
    }

    [Token(Token = "0x6002A1A")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotPatrolItemDrop(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A1A token=0x6002A1A RVA=0x700780");
    }

    [Token(Token = "0x6002A1B")]
    [Address(RVA = "0x1B2BC70", Offset = "0x1B2A670", VA = "0x181B2BC70")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A1B token=0x6002A1B RVA=0x1B2BC70");
    }

    [Token(Token = "0x6002A1C")]
    [Address(RVA = "0x8BC6C0", Offset = "0x8BB0C0", VA = "0x1808BC6C0")]
    private void OnItemDrop(Item obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A1C token=0x6002A1C RVA=0x8BC6C0");
    }

    [Token(Token = "0x6002A1D")]
    [Address(RVA = "0x1ABAC60", Offset = "0x1AB9660", VA = "0x181ABAC60")]
    private void OnPatrolPointCome(PatrolPointContainer obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A1D token=0x6002A1D RVA=0x1ABAC60");
    }

    [Token(Token = "0x6002A1E")]
    [Address(RVA = "0x1B2BE70", Offset = "0x1B2A870", VA = "0x181B2BE70")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A1E token=0x6002A1E RVA=0x1B2BE70");
    }
}
