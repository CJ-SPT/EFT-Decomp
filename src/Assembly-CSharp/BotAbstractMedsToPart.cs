// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x2000503")]
public abstract class BotAbstractMedsToPart : BotAbstractMeds
{
    [Token(Token = "0x4001B98")]
    [FieldOffset(Offset = "0x30")]
    protected IHealthController _health;

    [Token(Token = "0x4001B99")]
    [FieldOffset(Offset = "0x38")]
    protected EBodyPart? _bodyPartToHeal;

    [Token(Token = "0x4001B9A")]
    [FieldOffset(Offset = "0x40")]
    protected readonly EBodyPart[] parts;

    [Token(Token = "0x4001B9B")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Meds CurUsingMeds__BackingField;

    [Token(Token = "0x170005E5")]
    public bool HaveSmth2Use
    {
        [Token(Token = "0x600251E")]
        [Address(RVA = "0x8B53E0", Offset = "0x8B3DE0", VA = "0x1808B53E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600251E token=0x600251E RVA=0x8B53E0"); }
    }

    [Token(Token = "0x170005E6")]
    public Meds CurUsingMeds
    {
        [Token(Token = "0x600251F")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600251F nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurUsingMeds__BackingField;
        }
        [Token(Token = "0x6002520")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002520 token=0x6002520 RVA=0x718790"); }
    }

    [Token(Token = "0x6002521")]
    [Address(RVA = "0x1AB6F40", Offset = "0x1AB5940", VA = "0x181AB6F40")]
    protected BotAbstractMedsToPart(BotOwner owner, Action<bool> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002521 token=0x6002521 RVA=0x1AB6F40");
    }
}
