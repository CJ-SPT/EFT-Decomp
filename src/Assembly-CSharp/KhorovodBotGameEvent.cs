// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000332")]
public class KhorovodBotGameEvent : BotData
{
    [Token(Token = "0x400109F")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly ChristmasTreePoI ChristmasTree__BackingField;

    [Token(Token = "0x40010A0")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private bool IsActive__BackingField;

    [Token(Token = "0x40010A1")]
    [FieldOffset(Offset = "0x21")]
    [CompilerGenerated]
    private bool InKhorovod__BackingField;

    [Token(Token = "0x170004BC")]
    public ChristmasTreePoI ChristmasTree
    {
        [Token(Token = "0x6001493")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001493 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ChristmasTree__BackingField;
        }
    }

    [Token(Token = "0x170004BD")]
    public bool IsActive
    {
        [Token(Token = "0x6001494")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001494 nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsActive__BackingField;
        }
        [Token(Token = "0x6001495")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001495 nativeRVA=0x6C3760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsActive__BackingField = value;
        }
    }

    [Token(Token = "0x170004BE")]
    public bool InKhorovod
    {
        [Token(Token = "0x6001496")]
        [Address(RVA = "0x6C3770", Offset = "0x6C2170", VA = "0x1806C3770")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001496 nativeRVA=0x6C3770.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InKhorovod__BackingField;
        }
        [Token(Token = "0x6001497")]
        [Address(RVA = "0x6C3780", Offset = "0x6C2180", VA = "0x1806C3780")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001497 nativeRVA=0x6C3780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.InKhorovod__BackingField = value;
        }
    }

    [Token(Token = "0x6001498")]
    [Address(RVA = "0x8D13B0", Offset = "0x8CFDB0", VA = "0x1808D13B0")]
    public KhorovodBotGameEvent(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001498 token=0x6001498 RVA=0x8D13B0");
    }

    [Token(Token = "0x6001499")]
    [Address(RVA = "0x8D1840", Offset = "0x8D0240", VA = "0x1808D1840")]
    public void OnEnterKhorovod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001499 token=0x6001499 RVA=0x8D1840");
    }
}
