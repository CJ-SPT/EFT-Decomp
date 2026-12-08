// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x2000384")]
public sealed class BotUnderbarrelLauncherController : BotData
{
    [Token(Token = "0x2000385")]
    private enum ELauncherShootAttemptStatus
    {
        [Token(Token = "0x400127D")]
        Unsuccessful,

        [Token(Token = "0x400127E")]
        Successful,

        [Token(Token = "0x400127F")]
        UnsuccessfulWithDisable,
    }

    [Token(Token = "0x2000386")]
    private enum ESwitchReason
    {
        [Token(Token = "0x4001281")]
        UseInsteadOfReload,

        [Token(Token = "0x4001282")]
        ForceSwitchInFight,

        [Token(Token = "0x4001283")]
        PeaceReload,
    }

    [Token(Token = "0x2000387")]
    private struct EnemyHysteresisEvaluation
    {
        [Token(Token = "0x4001284")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public EHysteresisState LastHysteresisState;

        [Token(Token = "0x4001285")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public bool LastEvaluation;

        [Token(Token = "0x600174A")]
        [Address(RVA = "0xDA7260", Offset = "0xDA5C60", VA = "0x180DA7260")]
        public EnemyHysteresisEvaluation(EHysteresisState lastHysteresisState, bool lastEvaluation)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600174A token=0x600174A RVA=0xDA7260");
        }
    }

    [Serializable]
    [Token(Token = "0x2000388")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4001286")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4001287")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<NavGraphVoxelSimple, ushort> _003C_003E9__42_0;

        [Token(Token = "0x600174B")]
        [Address(RVA = "0xDA7270", Offset = "0xDA5C70", VA = "0x180DA7270")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600174B token=0x600174B RVA=0xDA7270");
        }

        [Token(Token = "0x600174C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600174C token=0x600174C RVA=0x6C2000");
        }

        [Token(Token = "0x600174D")]
        [Address(RVA = "0xDA7310", Offset = "0xDA5D10", VA = "0x180DA7310")]
        internal ushort _003CHasOneMoreEnemyNearCurrent_003Eb__42_0(NavGraphVoxelSimple voxel)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600174D token=0x600174D RVA=0xDA7310");
        }
    }

    [Token(Token = "0x2000389")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass30_0
    {
        [Token(Token = "0x4001288")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotUnderbarrelLauncherController _003C_003E4__this;

        [Token(Token = "0x4001289")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action finishCallback;

        [Token(Token = "0x400128A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Callback _003C_003E9__1;

        [Token(Token = "0x600174E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass30_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600174E token=0x600174E RVA=0x6C2000");
        }

        [Token(Token = "0x600174F")]
        [Address(RVA = "0xDA7330", Offset = "0xDA5D30", VA = "0x180DA7330")]
        internal void _003CTryEnableReloadDisable_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600174F token=0x600174F RVA=0xDA7330");
        }

        [Token(Token = "0x6001750")]
        [Address(RVA = "0xDA7420", Offset = "0xDA5E20", VA = "0x180DA7420")]
        internal void _003CTryEnableReloadDisable_003Eb__1(IResult _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001750 token=0x6001750 RVA=0xDA7420");
        }
    }

    [Token(Token = "0x200038A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass34_0
    {
        [Token(Token = "0x400128B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotUnderbarrelLauncherController _003C_003E4__this;

        [Token(Token = "0x400128C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action operationFinishedCallback;

        [Token(Token = "0x6001751")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass34_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001751 token=0x6001751 RVA=0x6C2000");
        }

        [Token(Token = "0x6001752")]
        [Address(RVA = "0xDA7450", Offset = "0xDA5E50", VA = "0x180DA7450")]
        internal void _003CTryEnable_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001752 token=0x6001752 RVA=0xDA7450");
        }
    }

    [Token(Token = "0x200038B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass35_0
    {
        [Token(Token = "0x400128D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotUnderbarrelLauncherController _003C_003E4__this;

        [Token(Token = "0x400128E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action operationFinishedCallback;

        [Token(Token = "0x6001753")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass35_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001753 token=0x6001753 RVA=0x6C2000");
        }

        [Token(Token = "0x6001754")]
        [Address(RVA = "0xDA7510", Offset = "0xDA5F10", VA = "0x180DA7510")]
        internal void _003CTryDisable_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001754 token=0x6001754 RVA=0xDA7510");
        }
    }

    [Token(Token = "0x200038C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass36_0
    {
        [Token(Token = "0x400128F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotUnderbarrelLauncherController _003C_003E4__this;

        [Token(Token = "0x4001290")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Callback reloadFinishedCallback;

        [Token(Token = "0x6001755")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass36_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001755 token=0x6001755 RVA=0x6C2000");
        }

        [Token(Token = "0x6001756")]
        [Address(RVA = "0xDA7580", Offset = "0xDA5F80", VA = "0x180DA7580")]
        internal void _003CTryReload_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001756 token=0x6001756 RVA=0xDA7580");
        }
    }

    [Token(Token = "0x200038D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass38_0
    {
        [Token(Token = "0x4001291")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Launcher launcher;

        [Token(Token = "0x6001757")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass38_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001757 token=0x6001757 RVA=0x6C2000");
        }

        [Token(Token = "0x6001758")]
        [Address(RVA = "0xDA7760", Offset = "0xDA6160", VA = "0x180DA7760")]
        internal bool _003CAmmoQuery_003Eb__0(Ammo ammo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001758 token=0x6001758 RVA=0xDA7760");
        }
    }

    [Token(Token = "0x200038E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass42_0
    {
        [Token(Token = "0x4001292")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotUnderbarrelLauncherController _003C_003E4__this;

        [Token(Token = "0x4001293")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public EnemyInfo goalEnemy;

        [Token(Token = "0x4001294")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Func<KeyValuePair<IPlayer, EnemyInfo>, bool> _003C_003E9__1;

        [Token(Token = "0x6001759")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass42_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001759 token=0x6001759 RVA=0x6C2000");
        }

        [Token(Token = "0x600175A")]
        [Address(RVA = "0xDA7820", Offset = "0xDA6220", VA = "0x180DA7820")]
        internal bool _003CHasOneMoreEnemyNearCurrent_003Eb__1(KeyValuePair<IPlayer, EnemyInfo> enemyInfo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600175A token=0x600175A RVA=0xDA7820");
        }
    }

    [Token(Token = "0x4001268")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly EquipmentSlot[] _availableEquipmentSlots;

    [Token(Token = "0x4001269")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<bool> m_ReloadStausChangedEvent;

    [Token(Token = "0x400126A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly IList<Ammo> _foundAmmosBuffer;

    [Token(Token = "0x400126B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly Dictionary<int, EnemyHysteresisEvaluation> _goalToOtherEnemiesHysteresisMap;

    [Token(Token = "0x400126C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly HashSet<ushort> _nearGoalEnemyVoxelsIdsSet;

    [Token(Token = "0x400126D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private float _lastEnableTime;

    [Token(Token = "0x400126E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    private int _successShootAttemptsAfterSwitch;

    [Token(Token = "0x400126F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private float _nearTargetDistanceTresholdSqr;

    [Token(Token = "0x4001270")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    private float _deviationSqr;

    [Token(Token = "0x4001271")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private float _timeToCheckSwitchToGrenadeLauncher;

    [Token(Token = "0x4001272")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    private ESwitchReason _lastSwitchReason;

    [Token(Token = "0x4001273")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private bool _toggleOperationFinished;

    [Token(Token = "0x4001274")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x51")]
    private bool _disableUnderballer;

    [Token(Token = "0x4001275")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x52")]
    private bool _reloading;

    [Token(Token = "0x4001276")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    private float _lastEnableHandsTime;

    [Token(Token = "0x4001277")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private float _lastShootAttemptCheckTime;

    [Token(Token = "0x4001278")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    private int _canUseInsteadOfReloadLastFrame;

    [Token(Token = "0x4001279")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private bool _canUseInsteadOfReloadLastFrameResult;

    [Token(Token = "0x400127A")]
    private const int TIME_FOR_UNSUCCESSFUL_ATTEMPTS = 3;

    [Token(Token = "0x400127B")]
    private const float SHOOT_ATTEMT_CHECK_COOLDOWN = 0.25f;

    [Token(Token = "0x17000514")]
    public bool IsActive
    {
        [Token(Token = "0x6001732")]
        [Address(RVA = "0xD9E460", Offset = "0xD9CE60", VA = "0x180D9E460")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001732 token=0x6001732 RVA=0xD9E460"); }
    }

    [Token(Token = "0x1400003D")]
    public event Action<bool> ReloadStausChangedEvent
    {
        [Token(Token = "0x6001730")]
        [Address(RVA = "0xD9E240", Offset = "0xD9CC40", VA = "0x180D9E240")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001730 token=0x6001730 RVA=0xD9E240"); }
        [Token(Token = "0x6001731")]
        [Address(RVA = "0xD9E350", Offset = "0xD9CD50", VA = "0x180D9E350")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001731 token=0x6001731 RVA=0xD9E350"); }
    }

    [Token(Token = "0x6001733")]
    [Address(RVA = "0xD9E4A0", Offset = "0xD9CEA0", VA = "0x180D9E4A0")]
    public BotUnderbarrelLauncherController(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001733 token=0x6001733 RVA=0xD9E4A0");
    }

    [Token(Token = "0x6001734")]
    [Address(RVA = "0xD9E800", Offset = "0xD9D200", VA = "0x180D9E800")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001734 token=0x6001734 RVA=0xD9E800");
    }

    [Token(Token = "0x6001735")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001735 token=0x6001735 RVA=0x6C2000");
    }

    [Token(Token = "0x6001736")]
    [Address(RVA = "0xD9EA60", Offset = "0xD9D460", VA = "0x180D9EA60")]
    public void TryEnableReloadDisable([Optional] Action finishCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001736 token=0x6001736 RVA=0xD9EA60");
    }

    [Token(Token = "0x6001737")]
    [Address(RVA = "0xD9EBD0", Offset = "0xD9D5D0", VA = "0x180D9EBD0")]
    public bool CanUseInsteadOfReload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001737 token=0x6001737 RVA=0xD9EBD0");
    }

    [Token(Token = "0x6001738")]
    [Address(RVA = "0xD9FE10", Offset = "0xD9E810", VA = "0x180D9FE10")]
    public bool CheckShootAttemptAndDisableIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001738 token=0x6001738 RVA=0xD9FE10");
    }

    [Token(Token = "0x6001739")]
    [Address(RVA = "0xDA0690", Offset = "0xD9F090", VA = "0x180DA0690")]
    private ELauncherShootAttemptStatus CheckShootAttemptGdRules()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001739 token=0x6001739 RVA=0xDA0690");
    }

    [Token(Token = "0x600173A")]
    [Address(RVA = "0xDA26D0", Offset = "0xDA10D0", VA = "0x180DA26D0")]
    public bool TryEnable([Optional] Action operationFinishedCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600173A token=0x600173A RVA=0xDA26D0");
    }

    [Token(Token = "0x600173B")]
    [Address(RVA = "0xDA2DC0", Offset = "0xDA17C0", VA = "0x180DA2DC0")]
    public bool TryDisable([Optional] Action operationFinishedCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600173B token=0x600173B RVA=0xDA2DC0");
    }

    [Token(Token = "0x600173C")]
    [Address(RVA = "0xDA3110", Offset = "0xDA1B10", VA = "0x180DA3110")]
    public bool TryReload([Optional] Callback reloadFinishedCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600173C token=0x600173C RVA=0xDA3110");
    }

    [Token(Token = "0x600173D")]
    [Address(RVA = "0xDA3B60", Offset = "0xDA2560", VA = "0x180DA3B60")]
    public bool TryGetUnderbarrelWeapon(out Launcher underbarrelWeapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600173D token=0x600173D RVA=0xDA3B60");
    }

    [Token(Token = "0x600173E")]
    [Address(RVA = "0xDA3C00", Offset = "0xDA2600", VA = "0x180DA3C00")]
    public IList<Ammo> AmmoQuery(Launcher launcher)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600173E token=0x600173E RVA=0xDA3C00");
    }

    [Token(Token = "0x600173F")]
    [Address(RVA = "0xDA3F30", Offset = "0xDA2930", VA = "0x180DA3F30")]
    public bool NeedToReload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600173F token=0x600173F RVA=0xDA3F30");
    }

    [Token(Token = "0x6001740")]
    [Address(RVA = "0xDA4270", Offset = "0xDA2C70", VA = "0x180DA4270")]
    public static bool HasAmmoInChamber(Launcher underbarrelWeapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001740 token=0x6001740 RVA=0xDA4270");
    }

    [Token(Token = "0x6001741")]
    [Address(RVA = "0xDA4290", Offset = "0xDA2C90", VA = "0x180DA4290")]
    public bool CanSwitchInFight(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001741 token=0x6001741 RVA=0xDA4290");
    }

    [Token(Token = "0x6001742")]
    [Address(RVA = "0xDA5470", Offset = "0xDA3E70", VA = "0x180DA5470")]
    private bool HasOneMoreEnemyNearCurrent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001742 token=0x6001742 RVA=0xDA5470");
    }

    [Token(Token = "0x6001743")]
    [Address(RVA = "0xDA6A00", Offset = "0xDA5400", VA = "0x180DA6A00")]
    private void ResetEnableKd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001743 token=0x6001743 RVA=0xDA6A00");
    }

    [Token(Token = "0x6001744")]
    [Address(RVA = "0xDA6A90", Offset = "0xDA5490", VA = "0x180DA6A90")]
    private void OnEnemyChanged(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001744 token=0x6001744 RVA=0xDA6A90");
    }

    [Token(Token = "0x6001745")]
    [Address(RVA = "0xDA6B20", Offset = "0xDA5520", VA = "0x180DA6B20")]
    private static bool EvaluateHysteresisState(EHysteresisState lastState, bool lastEvaluation, EHysteresisState currentState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001745 token=0x6001745 RVA=0xDA6B20");
    }

    [Token(Token = "0x6001746")]
    [Address(RVA = "0xDA6B60", Offset = "0xDA5560", VA = "0x180DA6B60")]
    private static bool HasEnemyOnDistance(BotOwner owner, float distanceToEnemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001746 token=0x6001746 RVA=0xDA6B60");
    }

    [Token(Token = "0x6001747")]
    [Address(RVA = "0xDA6BA0", Offset = "0xDA55A0", VA = "0x180DA6BA0")]
    private static float GetLowDistanceToShoot(BotOwner owner, Launcher launcher)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001747 token=0x6001747 RVA=0xDA6BA0");
    }

    [Token(Token = "0x6001748")]
    [Address(RVA = "0xDA70D0", Offset = "0xDA5AD0", VA = "0x180DA70D0")]
    private static float GetCheckTime(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001748 token=0x6001748 RVA=0xDA70D0");
    }

    [Token(Token = "0x6001749")]
    [Address(RVA = "0xDA7180", Offset = "0xDA5B80", VA = "0x180DA7180")]
    static BotUnderbarrelLauncherController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001749 token=0x6001749 RVA=0xDA7180");
    }
}
