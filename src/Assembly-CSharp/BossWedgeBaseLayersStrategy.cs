// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000494")]
public abstract class BossWedgeBaseLayersStrategy : BaseBrain
{
    [Token(Token = "0x4001878")]
    [FieldOffset(Offset = "0x58")]
    private readonly BossWedgeDistTracker _wedgeDistTracker;

    [Token(Token = "0x17000589")]
    protected BossWedgeDistTracker WedgeDistTracker
    {
        [Token(Token = "0x600224B")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x0600224B nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._wedgeDistTracker;
        }
    }

    [Token(Token = "0x600224C")]
    [Address(RVA = "0x1A6EBC0", Offset = "0x1A6D5C0", VA = "0x181A6EBC0")]
    protected BossWedgeBaseLayersStrategy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600224C token=0x600224C RVA=0x1A6EBC0");
    }

    [Token(Token = "0x600224D")]
    [Address(RVA = "0x1A6EC90", Offset = "0x1A6D690", VA = "0x181A6EC90", Slot = "4")]
    public override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600224D token=0x600224D RVA=0x1A6EC90");
    }

    [Token(Token = "0x600224E")]
    [Address(RVA = "0x1A6ECE0", Offset = "0x1A6D6E0", VA = "0x181A6ECE0", Slot = "5")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600224E token=0x600224E RVA=0x1A6ECE0");
    }
}
