// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x2000509")]
public class BotMedecine : BotData
{
    [Token(Token = "0x4001BB3")]
    [FieldOffset(Offset = "0x0")]
    public static readonly EquipmentSlot[] secureSlots;

    [Token(Token = "0x4001BB4")]
    [FieldOffset(Offset = "0x8")]
    public static readonly EquipmentSlot[] anySlots;

    [Token(Token = "0x4001BB5")]
    [FieldOffset(Offset = "0x10")]
    public static readonly EquipmentSlot[] pockets;

    [Token(Token = "0x4001BB6")]
    [FieldOffset(Offset = "0x18")]
    public static readonly EquipmentSlot[] allVisible;

    [Token(Token = "0x4001BB7")]
    [FieldOffset(Offset = "0x18")]
    public BotFirstAid FirstAid;

    [Token(Token = "0x4001BB8")]
    [FieldOffset(Offset = "0x20")]
    public BotStimulators Stimulators;

    [Token(Token = "0x4001BB9")]
    [FieldOffset(Offset = "0x28")]
    public BotSurgicalKit SurgicalKit;

    [Token(Token = "0x4001BBA")]
    [FieldOffset(Offset = "0x30")]
    private float _recheckPeriod;

    [Token(Token = "0x4001BBB")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private bool Using__BackingField;

    [Token(Token = "0x170005EE")]
    public bool Using
    {
        [Token(Token = "0x6002557")]
        [Address(RVA = "0xA1E640", Offset = "0xA1D040", VA = "0x180A1E640")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002557 nativeRVA=0xA1E640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Using__BackingField;
        }
        [Token(Token = "0x6002558")]
        [Address(RVA = "0xA1E650", Offset = "0xA1D050", VA = "0x180A1E650")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002558 nativeRVA=0xA1E650.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Using__BackingField = value;
        }
    }

    [Token(Token = "0x6002559")]
    [Address(RVA = "0x1ABACD0", Offset = "0x1AB96D0", VA = "0x181ABACD0")]
    public BotMedecine(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002559 token=0x6002559 RVA=0x1ABACD0");
    }

    [Token(Token = "0x600255A")]
    [Address(RVA = "0x1ABB2D0", Offset = "0x1AB9CD0", VA = "0x181ABB2D0")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600255A token=0x600255A RVA=0x1ABB2D0");
    }

    [Token(Token = "0x600255B")]
    [Address(RVA = "0x1ABB340", Offset = "0x1AB9D40", VA = "0x181ABB340")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600255B token=0x600255B RVA=0x1ABB340");
    }

    [Token(Token = "0x600255C")]
    [Address(RVA = "0x1ABB450", Offset = "0x1AB9E50", VA = "0x181ABB450")]
    public void RefreshCurMeds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600255C token=0x600255C RVA=0x1ABB450");
    }

    [Token(Token = "0x600255D")]
    [Address(RVA = "0x1ABB4F0", Offset = "0x1AB9EF0", VA = "0x181ABB4F0")]
    public void GetDamaged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600255D token=0x600255D RVA=0x1ABB4F0");
    }

    [Token(Token = "0x600255E")]
    [Address(RVA = "0xA1E650", Offset = "0xA1D050", VA = "0x180A1E650")]
    private void AidCallback(bool obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600255E token=0x600255E RVA=0xA1E650");
    }

    [Token(Token = "0x600255F")]
    [Address(RVA = "0x1ABB540", Offset = "0x1AB9F40", VA = "0x181ABB540")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600255F token=0x600255F RVA=0x1ABB540");
    }

    [Token(Token = "0x6002560")]
    [Address(RVA = "0x1ABB5B0", Offset = "0x1AB9FB0", VA = "0x181ABB5B0")]
    static BotMedecine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002560 token=0x6002560 RVA=0x1ABB5B0");
    }
}
