// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20004CC")]
public class ShooterBTRLayersStrategy : BaseBrain
{
    [Token(Token = "0x4001A60")]
    private const int BASE_LOGIC = 1;

    [Token(Token = "0x4001A61")]
    private const int SUPPRESS_LOGIC = 2;

    [Token(Token = "0x4001A62")]
    [FieldOffset(Offset = "0x58")]
    private bool _btrIsCrashed;

    [Token(Token = "0x4001A63")]
    [FieldOffset(Offset = "0x59")]
    private bool _inited;

    [Token(Token = "0x600237A")]
    [Address(RVA = "0x1A8BC50", Offset = "0x1A8A650", VA = "0x181A8BC50")]
    public ShooterBTRLayersStrategy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600237A token=0x600237A RVA=0x1A8BC50");
    }

    [Token(Token = "0x600237B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void TryInitBTR()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600237B token=0x600237B RVA=0x6C2000");
    }

    [Token(Token = "0x600237C")]
    [Address(RVA = "0x1A8BE10", Offset = "0x1A8A810", VA = "0x181A8BE10")]
    private void ProcessBTRBeingHit(IPlayer aggressor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600237C token=0x600237C RVA=0x1A8BE10");
    }

    [Token(Token = "0x600237D")]
    [Address(RVA = "0x1A8C1C0", Offset = "0x1A8ABC0", VA = "0x181A8C1C0", Slot = "4")]
    public override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600237D token=0x600237D RVA=0x1A8C1C0");
    }

    [Token(Token = "0x600237E")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        // Reimplemented token=0x0600237E nativeRVA=0x6C36F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return null;
    }

    [Token(Token = "0x600237F")]
    [Address(RVA = "0x1A8C490", Offset = "0x1A8AE90", VA = "0x181A8C490", Slot = "6")]
    public override string ShortName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600237F token=0x600237F RVA=0x1A8C490");
    }
}
