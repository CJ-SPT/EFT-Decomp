// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002DD")]
public class BossKilla : ABossLogic
{
    [Token(Token = "0x4000EDB")]
    public const string ALARM_EVENT_END = "autoId_00000_ALARM_KIBA_CONSOLE";

    [Token(Token = "0x4000EDC")]
    public const string ALARM_EVENT_START = "autoId_00000_ALARM_KIBA";

    [Token(Token = "0x4000EDD")]
    private const string ALARM_BOUNDS = "AlarmBounds";

    [Token(Token = "0x4000EDE")]
    private const string KILLA_PATROL_ALT = "KILLA_PATROL_ALT";

    [Token(Token = "0x4000EDF")]
    [FieldOffset(Offset = "0x20")]
    private BotSettingsInGameModif _last;

    [Token(Token = "0x4000EE0")]
    [FieldOffset(Offset = "0x28")]
    private int _burnPower;

    [Token(Token = "0x4000EE1")]
    [FieldOffset(Offset = "0x2C")]
    private bool _isAlarmed;

    [Token(Token = "0x4000EE2")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action<bool> m_OnAlarmChange;

    [Token(Token = "0x4000EE3")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private AIPlaceInfo AlarmBounds__BackingField;

    [Token(Token = "0x4000EE4")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool HaveSecurityInfo__BackingField;

    [Token(Token = "0x4000EE5")]
    [FieldOffset(Offset = "0x41")]
    [CompilerGenerated]
    private bool AlarmActivated__BackingField;

    [Token(Token = "0x1700043C")]
    public AIPlaceInfo AlarmBounds
    {
        [Token(Token = "0x6001160")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001160 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AlarmBounds__BackingField;
        }
        [Token(Token = "0x6001161")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001161 token=0x6001161 RVA=0x72C160"); }
    }

    [Token(Token = "0x1700043D")]
    public bool HaveSecurityInfo
    {
        [Token(Token = "0x6001162")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001162 nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HaveSecurityInfo__BackingField;
        }
        [Token(Token = "0x6001163")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001163 nativeRVA=0x756840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HaveSecurityInfo__BackingField = value;
        }
    }

    [Token(Token = "0x1700043E")]
    public bool AlarmActivated
    {
        [Token(Token = "0x6001164")]
        [Address(RVA = "0x8AB140", Offset = "0x8A9B40", VA = "0x1808AB140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001164 nativeRVA=0x8AB140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AlarmActivated__BackingField;
        }
        [Token(Token = "0x6001165")]
        [Address(RVA = "0x8AB150", Offset = "0x8A9B50", VA = "0x1808AB150")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001165 nativeRVA=0x8AB150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AlarmActivated__BackingField = value;
        }
    }

    [Token(Token = "0x1400001C")]
    public event Action<bool> OnAlarmChange
    {
        [Token(Token = "0x600115E")]
        [Address(RVA = "0x2456AE0", Offset = "0x24554E0", VA = "0x182456AE0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600115E token=0x600115E RVA=0x2456AE0"); }
        [Token(Token = "0x600115F")]
        [Address(RVA = "0x2456BF0", Offset = "0x24555F0", VA = "0x182456BF0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600115F token=0x600115F RVA=0x2456BF0"); }
    }

    [Token(Token = "0x6001166")]
    [Address(RVA = "0x2456D00", Offset = "0x2455700", VA = "0x182456D00")]
    public BossKilla(BotOwner owner, BotBoss bossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001166 token=0x6001166 RVA=0x2456D00");
    }

    [Token(Token = "0x6001167")]
    [Address(RVA = "0x2456E30", Offset = "0x2455830", VA = "0x182456E30", Slot = "4")]
    public override void SetPatrolMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001167 token=0x6001167 RVA=0x2456E30");
    }

    [Token(Token = "0x6001168")]
    [Address(RVA = "0x2456F00", Offset = "0x2455900", VA = "0x182456F00", Slot = "5")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001168 token=0x6001168 RVA=0x2456F00");
    }

    [Token(Token = "0x6001169")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public override void BossLogicUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001169 token=0x6001169 RVA=0x6C2000");
    }

    [Token(Token = "0x600116A")]
    [Address(RVA = "0x2457190", Offset = "0x2455B90", VA = "0x182457190")]
    private void OnPeaceChange(bool isPeace)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600116A token=0x600116A RVA=0x2457190");
    }

    [Token(Token = "0x600116B")]
    [Address(RVA = "0x2457200", Offset = "0x2455C00", VA = "0x182457200")]
    private void DismissLastBuff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600116B token=0x600116B RVA=0x2457200");
    }

    [Token(Token = "0x600116C")]
    [Address(RVA = "0x2457250", Offset = "0x2455C50", VA = "0x182457250")]
    private void OnBulletNear(BotOwner bot, IPlayer source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600116C token=0x600116C RVA=0x2457250");
    }

    [Token(Token = "0x600116D")]
    [Address(RVA = "0x2457450", Offset = "0x2455E50", VA = "0x182457450")]
    private void OnInteractObject(string doorId, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600116D token=0x600116D RVA=0x2457450");
    }

    [Token(Token = "0x600116E")]
    [Address(RVA = "0x2457550", Offset = "0x2455F50", VA = "0x182457550", Slot = "8")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600116E token=0x600116E RVA=0x2457550");
    }
}
