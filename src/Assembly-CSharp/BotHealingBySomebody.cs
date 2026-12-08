// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000508")]
public class BotHealingBySomebody : BotData
{
    [Token(Token = "0x4001BB1")]
    [FieldOffset(Offset = "0x18")]
    private bool _healInProcess;

    [Token(Token = "0x4001BB2")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private float StartWaitHeal__BackingField;

    [Token(Token = "0x170005ED")]
    public float StartWaitHeal
    {
        [Token(Token = "0x6002550")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002550 nativeRVA=0x8ADD10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StartWaitHeal__BackingField;
        }
        [Token(Token = "0x6002551")]
        [Address(RVA = "0xE16D00", Offset = "0xE15700", VA = "0x180E16D00")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002551 nativeRVA=0xE16D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.StartWaitHeal__BackingField = value;
        }
    }

    [Token(Token = "0x6002552")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotHealingBySomebody(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002552 token=0x6002552 RVA=0x700780");
    }

    [Token(Token = "0x6002553")]
    [Address(RVA = "0x1ABAC60", Offset = "0x1AB9660", VA = "0x181ABAC60")]
    public void StartDoHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002553 token=0x6002553 RVA=0x1ABAC60");
    }

    [Token(Token = "0x6002554")]
    [Address(RVA = "0x1ABAC70", Offset = "0x1AB9670", VA = "0x181ABAC70")]
    public void StartWait()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002554 token=0x6002554 RVA=0x1ABAC70");
    }

    [Token(Token = "0x6002555")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002555 token=0x6002555 RVA=0x6C2000");
    }

    [Token(Token = "0x6002556")]
    [Address(RVA = "0x8BC6C0", Offset = "0x8BB0C0", VA = "0x1808BC6C0")]
    private void HealComplete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002556 token=0x6002556 RVA=0x8BC6C0");
    }
}
