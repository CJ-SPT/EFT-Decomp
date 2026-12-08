// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.Achievements;

[Token(Token = "0x20042BC")]
public abstract class AchievementsController : ConditionalController<Achievement>
{
    [Token(Token = "0x4015888")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private AchievementsBook AchievementsBook__BackingField;

    [Token(Token = "0x17003F42")]
    public AchievementsBook AchievementsBook
    {
        [Token(Token = "0x6019521")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06019521 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AchievementsBook__BackingField;
        }
        [Token(Token = "0x6019522")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019522 token=0x6019522 RVA=0x7227D0"); }
    }

    [Token(Token = "0x6019523")]
    [Address(RVA = "0x1A1F670", Offset = "0x1A1E070", VA = "0x181A1F670")]
    protected AchievementsController(Profile profile, InventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019523 token=0x6019523 RVA=0x1A1F670");
    }

    [Token(Token = "0x6019524")]
    [Address(RVA = "0x1A1F6D0", Offset = "0x1A1E0D0", VA = "0x181A1F6D0", Slot = "28")]
    protected override void OnConditionalStatusChangedEvent(Achievement achievement, bool notify)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019524 token=0x6019524 RVA=0x1A1F6D0");
    }

    [Token(Token = "0x6019525")]
    [Address(RVA = "0x1A1F980", Offset = "0x1A1E380", VA = "0x181A1F980", Slot = "25")]
    protected override ConditionalBook<Achievement> CreateConditionalList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019525 token=0x6019525 RVA=0x1A1F980");
    }

    [Token(Token = "0x6019526")]
    [Address(RVA = "0x1A1FBC0", Offset = "0x1A1E5C0", VA = "0x181A1FBC0", Slot = "38")]
    protected virtual bool UnlockAchievementForced(string tpl)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019526 token=0x6019526 RVA=0x1A1FBC0");
    }

    [Token(Token = "0x6019527")]
    [Address(RVA = "0x1A0ACB0", Offset = "0x1A096B0", VA = "0x181A0ACB0")]
    protected void OnAchievementUnlocked(string achId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019527 token=0x6019527 RVA=0x1A0ACB0");
    }
}
