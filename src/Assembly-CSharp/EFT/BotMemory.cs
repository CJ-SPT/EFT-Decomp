// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.Ballistics;
using EFT.HealthSystem;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20016C5")]
public class BotMemory
{
    [Token(Token = "0x20016C6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass121_0
    {
        [Token(Token = "0x400881B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotMemory _003C_003E4__this;

        [Token(Token = "0x400881C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public IPlayer enemy;

        [Token(Token = "0x6009421")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass121_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009421 token=0x6009421 RVA=0x6C2000");
        }

        [Token(Token = "0x6009422")]
        [Address(RVA = "0x24EBF70", Offset = "0x24EA970", VA = "0x1824EBF70")]
        internal void _003CAddEnemyInfo_003Eb__0(EDamageType health)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009422 token=0x6009422 RVA=0x24EBF70");
        }
    }

    [Token(Token = "0x20016C7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass128_0
    {
        [Token(Token = "0x400881D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotMemory _003C_003E4__this;

        [Token(Token = "0x400881E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public DamageInfo damageInfo;

        [Token(Token = "0x6009423")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass128_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009423 token=0x6009423 RVA=0x6C2000");
        }

        [Token(Token = "0x6009424")]
        [Address(RVA = "0x24EBFA0", Offset = "0x24EA9A0", VA = "0x1824EBFA0")]
        internal void _003CGetHit_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009424 token=0x6009424 RVA=0x24EBFA0");
        }
    }

    [Token(Token = "0x40087F3")]
    public const float SDIST_TO_AFFECT_CLOSE_ENEMY = 625f;

    [Token(Token = "0x40087F4")]
    public const float SDIST_CLOSE_COVER = 1.6f;

    [Token(Token = "0x40087F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public PlaceForCheck CurrentPlaceForCheck;

    [Token(Token = "0x40087F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public DangerData DangerData;

    [Token(Token = "0x40087F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public BotCurrentCoverInfo BotCurrentCoverInfo;

    [Token(Token = "0x40087F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public Vector3 ActivatedPos;

    [Token(Token = "0x40087F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public BotObserveData botObserveData;

    [Token(Token = "0x40087FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public BotGoalTarget GoalTarget;

    [Token(Token = "0x40087FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly BotsGroup _botsGroup;

    [Token(Token = "0x40087FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly BotOwner _owner;

    [Token(Token = "0x40087FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private bool _isInCover;

    [Token(Token = "0x40087FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private EnemyInfo _goalEnemy;

    [Token(Token = "0x40087FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private PlaceForCheck _goalTarget;

    [Token(Token = "0x4008800")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private float _lastTimeLoseVisionEnemy;

    [Token(Token = "0x4008801")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
    private float _damageEndTime;

    [Token(Token = "0x4008802")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private float _nextCheckPeace;

    [Token(Token = "0x4008803")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    private float _getInCoverPeriod;

    [Token(Token = "0x4008804")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly bool _modeChanging;

    [Token(Token = "0x4008805")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private BotSettingsInGameModif _peaceModeModif;

    [Token(Token = "0x4008806")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private float _lastUnderFireTimeEnd;

    [Token(Token = "0x4008807")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
    private float _resistAmbushTime;

    [Token(Token = "0x4008808")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private Action<IPlayer> m_OnAddEnemyInfo;

    [Token(Token = "0x4008809")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private Action<BotOwner> m_OnGoalEnemyChanged;

    [Token(Token = "0x400880A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private Action<bool, CustomNavigationPoint> m_OnInCoverChange;

    [Token(Token = "0x400880B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private Action<bool> m_OnPeaceChange;

    [Token(Token = "0x400880C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private Action<Vector3?> m_OnSpottedByHit;

    [Token(Token = "0x400880D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private Action<BotOwner, IPlayer> m_OnBulletNear;

    [Token(Token = "0x400880E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    public float nextTryMoveToEnemyLogTime;

    [Token(Token = "0x400880F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private BotDamageData LastDamageData__BackingField;

    [Token(Token = "0x4008810")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private float ComeToCoverTime__BackingField;

    [Token(Token = "0x4008811")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xDC")]
    [CompilerGenerated]
    private float LastTimeHit__BackingField;

    [Token(Token = "0x4008812")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private Vector3 LastHitPos__BackingField;

    [Token(Token = "0x4008813")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xEC")]
    [CompilerGenerated]
    private int LastAgressorId__BackingField;

    [Token(Token = "0x4008814")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private float EnemySetTime__BackingField;

    [Token(Token = "0x4008815")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF4")]
    [CompilerGenerated]
    private bool ShallRunIfNoAmmo__BackingField;

    [Token(Token = "0x4008816")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private EnemyInfo LastEnemy__BackingField;

    [Token(Token = "0x4008817")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private float LastEnemyTimeSeen__BackingField;

    [Token(Token = "0x4008818")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x104")]
    [CompilerGenerated]
    private bool IsPeace__BackingField;

    [Token(Token = "0x4008819")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x105")]
    [CompilerGenerated]
    private bool AttackImmediately__BackingField;

    [Token(Token = "0x400881A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private float UnderFireTime__BackingField;

    [Token(Token = "0x170015B8")]
    public CustomNavigationPoint CurCustomCoverPoint
    {
        [Token(Token = "0x60093DD")]
        [Address(RVA = "0x15F3A40", Offset = "0x15F2440", VA = "0x1815F3A40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093DD token=0x60093DD RVA=0x15F3A40"); }
    }

    [Token(Token = "0x170015B9")]
    public BotDamageData LastDamageData
    {
        [Token(Token = "0x60093DE")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060093DE nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastDamageData__BackingField;
        }
        [Token(Token = "0x60093DF")]
        [Address(RVA = "0x722D80", Offset = "0x721780", VA = "0x180722D80")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093DF token=0x60093DF RVA=0x722D80"); }
    }

    [Token(Token = "0x170015BA")]
    public bool LastDamageDataActive
    {
        [Token(Token = "0x60093E0")]
        [Address(RVA = "0x24E48A0", Offset = "0x24E32A0", VA = "0x1824E48A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093E0 token=0x60093E0 RVA=0x24E48A0"); }
    }

    [Token(Token = "0x170015BB")]
    public bool IsDamaged
    {
        [Token(Token = "0x60093E1")]
        [Address(RVA = "0x24E4990", Offset = "0x24E3390", VA = "0x1824E4990")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093E1 token=0x60093E1 RVA=0x24E4990"); }
    }

    [Token(Token = "0x170015BC")]
    public float ComeToCoverTime
    {
        [Token(Token = "0x60093E2")]
        [Address(RVA = "0x12BED50", Offset = "0x12BD750", VA = "0x1812BED50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060093E2 nativeRVA=0x12BED50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ComeToCoverTime__BackingField;
        }
        [Token(Token = "0x60093E3")]
        [Address(RVA = "0x12BED60", Offset = "0x12BD760", VA = "0x1812BED60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060093E3 nativeRVA=0x12BED60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ComeToCoverTime__BackingField = value;
        }
    }

    [Token(Token = "0x170015BD")]
    public float LeaveCoverTime
    {
        [Token(Token = "0x60093E4")]
        [Address(RVA = "0x24E49F0", Offset = "0x24E33F0", VA = "0x1824E49F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093E4 token=0x60093E4 RVA=0x24E49F0"); }
    }

    [Token(Token = "0x170015BE")]
    public float LastTimeHit
    {
        [Token(Token = "0x60093E5")]
        [Address(RVA = "0x1A9A4F0", Offset = "0x1A98EF0", VA = "0x181A9A4F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060093E5 nativeRVA=0x1A9A4F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastTimeHit__BackingField;
        }
        [Token(Token = "0x60093E6")]
        [Address(RVA = "0x1D0A300", Offset = "0x1D08D00", VA = "0x181D0A300")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060093E6 nativeRVA=0x1D0A300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastTimeHit__BackingField = value;
        }
    }

    [Token(Token = "0x170015BF")]
    public Vector3 LastHitPos
    {
        [Token(Token = "0x60093E7")]
        [Address(RVA = "0x72C680", Offset = "0x72B080", VA = "0x18072C680")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093E7 token=0x60093E7 RVA=0x72C680"); }
        [Token(Token = "0x60093E8")]
        [Address(RVA = "0x72C6A0", Offset = "0x72B0A0", VA = "0x18072C6A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093E8 token=0x60093E8 RVA=0x72C6A0"); }
    }

    [Token(Token = "0x170015C0")]
    public int LastAgressorId
    {
        [Token(Token = "0x60093E9")]
        [Address(RVA = "0x729B10", Offset = "0x728510", VA = "0x180729B10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060093E9 nativeRVA=0x729B10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastAgressorId__BackingField;
        }
        [Token(Token = "0x60093EA")]
        [Address(RVA = "0x729B20", Offset = "0x728520", VA = "0x180729B20")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060093EA nativeRVA=0x729B20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastAgressorId__BackingField = value;
        }
    }

    [Token(Token = "0x170015C1")]
    public float EnemySetTime
    {
        [Token(Token = "0x60093EB")]
        [Address(RVA = "0xFCDB50", Offset = "0xFCC550", VA = "0x180FCDB50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060093EB nativeRVA=0xFCDB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnemySetTime__BackingField;
        }
        [Token(Token = "0x60093EC")]
        [Address(RVA = "0x20389B0", Offset = "0x20373B0", VA = "0x1820389B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060093EC nativeRVA=0x20389B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EnemySetTime__BackingField = value;
        }
    }

    [Token(Token = "0x170015C2")]
    public bool ShallRunIfNoAmmo
    {
        [Token(Token = "0x60093ED")]
        [Address(RVA = "0xFCDB60", Offset = "0xFCC560", VA = "0x180FCDB60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060093ED nativeRVA=0xFCDB60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShallRunIfNoAmmo__BackingField;
        }
        [Token(Token = "0x60093EE")]
        [Address(RVA = "0x24E4A10", Offset = "0x24E3410", VA = "0x1824E4A10")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060093EE nativeRVA=0x24E4A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ShallRunIfNoAmmo__BackingField = value;
        }
    }

    [Token(Token = "0x170015C3")]
    public bool ShallChangeCoverToFindEnemy
    {
        [Token(Token = "0x60093EF")]
        [Address(RVA = "0x24E4A20", Offset = "0x24E3420", VA = "0x1824E4A20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093EF token=0x60093EF RVA=0x24E4A20"); }
    }

    [Token(Token = "0x170015C4")]
    public EnemyInfo LastEnemy
    {
        [Token(Token = "0x60093F0")]
        [Address(RVA = "0x722FA0", Offset = "0x7219A0", VA = "0x180722FA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060093F0 nativeRVA=0x722FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastEnemy__BackingField;
        }
        [Token(Token = "0x60093F1")]
        [Address(RVA = "0x722FB0", Offset = "0x7219B0", VA = "0x180722FB0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093F1 token=0x60093F1 RVA=0x722FB0"); }
    }

    [Token(Token = "0x170015C5")]
    public bool IsInCover
    {
        [Token(Token = "0x60093F2")]
        [Address(RVA = "0x24E4AB0", Offset = "0x24E34B0", VA = "0x1824E4AB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093F2 token=0x60093F2 RVA=0x24E4AB0"); }
        [Token(Token = "0x60093F3")]
        [Address(RVA = "0x24E4AE0", Offset = "0x24E34E0", VA = "0x1824E4AE0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093F3 token=0x60093F3 RVA=0x24E4AE0"); }
    }

    [Token(Token = "0x170015C6")]
    public EnemyInfo GoalEnemy
    {
        [Token(Token = "0x60093F4")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x060093F4 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._goalEnemy;
        }
        [Token(Token = "0x60093F5")]
        [Address(RVA = "0x24E4D40", Offset = "0x24E3740", VA = "0x1824E4D40")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093F5 token=0x60093F5 RVA=0x24E4D40"); }
    }

    [Token(Token = "0x170015C7")]
    public float LastEnemyTimeSeen
    {
        [Token(Token = "0x60093F7")]
        [Address(RVA = "0xBE6B40", Offset = "0xBE5540", VA = "0x180BE6B40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060093F7 nativeRVA=0xBE6B40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastEnemyTimeSeen__BackingField;
        }
        [Token(Token = "0x60093F8")]
        [Address(RVA = "0x16FE9D0", Offset = "0x16FD3D0", VA = "0x1816FE9D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060093F8 nativeRVA=0x16FE9D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastEnemyTimeSeen__BackingField = value;
        }
    }

    [Token(Token = "0x170015C8")]
    public bool IsPeace
    {
        [Token(Token = "0x60093F9")]
        [Address(RVA = "0x16FE9E0", Offset = "0x16FD3E0", VA = "0x1816FE9E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060093F9 nativeRVA=0x16FE9E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsPeace__BackingField;
        }
        [Token(Token = "0x60093FA")]
        [Address(RVA = "0x16FE9F0", Offset = "0x16FD3F0", VA = "0x1816FE9F0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060093FA nativeRVA=0x16FE9F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsPeace__BackingField = value;
        }
    }

    [Token(Token = "0x170015C9")]
    public bool AttackImmediately
    {
        [Token(Token = "0x60093FB")]
        [Address(RVA = "0x16FEA00", Offset = "0x16FD400", VA = "0x1816FEA00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060093FB nativeRVA=0x16FEA00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AttackImmediately__BackingField;
        }
        [Token(Token = "0x60093FC")]
        [Address(RVA = "0x16FEA10", Offset = "0x16FD410", VA = "0x1816FEA10")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060093FC nativeRVA=0x16FEA10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AttackImmediately__BackingField = value;
        }
    }

    [Token(Token = "0x170015CA")]
    public float UnderFireTime
    {
        [Token(Token = "0x60093FD")]
        [Address(RVA = "0x702D90", Offset = "0x701790", VA = "0x180702D90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060093FD nativeRVA=0x702D90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UnderFireTime__BackingField;
        }
        [Token(Token = "0x60093FE")]
        [Address(RVA = "0x16FEA20", Offset = "0x16FD420", VA = "0x1816FEA20")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060093FE nativeRVA=0x16FEA20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.UnderFireTime__BackingField = value;
        }
    }

    [Token(Token = "0x170015CB")]
    public bool IsUnderFire
    {
        [Token(Token = "0x60093FF")]
        [Address(RVA = "0x24E57F0", Offset = "0x24E41F0", VA = "0x1824E57F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093FF token=0x60093FF RVA=0x24E57F0"); }
    }

    [Token(Token = "0x170015CC")]
    public bool HaveEnemy
    {
        [Token(Token = "0x6009400")]
        [Address(RVA = "0x790780", Offset = "0x78F180", VA = "0x180790780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009400 token=0x6009400 RVA=0x790780"); }
    }

    [Token(Token = "0x170015CD")]
    public bool HaveGoal
    {
        [Token(Token = "0x6009401")]
        [Address(RVA = "0x24E5850", Offset = "0x24E4250", VA = "0x1824E5850")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009401 token=0x6009401 RVA=0x24E5850"); }
    }

    [Token(Token = "0x1400018F")]
    public event Action<IPlayer> OnAddEnemyInfo
    {
        [Token(Token = "0x60093D1")]
        [Address(RVA = "0x24E3B20", Offset = "0x24E2520", VA = "0x1824E3B20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093D1 token=0x60093D1 RVA=0x24E3B20"); }
        [Token(Token = "0x60093D2")]
        [Address(RVA = "0x24E3C40", Offset = "0x24E2640", VA = "0x1824E3C40")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093D2 token=0x60093D2 RVA=0x24E3C40"); }
    }

    [Token(Token = "0x14000190")]
    public event Action<BotOwner> OnGoalEnemyChanged
    {
        [Token(Token = "0x60093D3")]
        [Address(RVA = "0x24E3D60", Offset = "0x24E2760", VA = "0x1824E3D60")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093D3 token=0x60093D3 RVA=0x24E3D60"); }
        [Token(Token = "0x60093D4")]
        [Address(RVA = "0x24E3E80", Offset = "0x24E2880", VA = "0x1824E3E80")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093D4 token=0x60093D4 RVA=0x24E3E80"); }
    }

    [Token(Token = "0x14000191")]
    public event Action<bool, CustomNavigationPoint> OnInCoverChange
    {
        [Token(Token = "0x60093D5")]
        [Address(RVA = "0x24E3FA0", Offset = "0x24E29A0", VA = "0x1824E3FA0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093D5 token=0x60093D5 RVA=0x24E3FA0"); }
        [Token(Token = "0x60093D6")]
        [Address(RVA = "0x24E40C0", Offset = "0x24E2AC0", VA = "0x1824E40C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093D6 token=0x60093D6 RVA=0x24E40C0"); }
    }

    [Token(Token = "0x14000192")]
    public event Action<bool> OnPeaceChange
    {
        [Token(Token = "0x60093D7")]
        [Address(RVA = "0x24E41E0", Offset = "0x24E2BE0", VA = "0x1824E41E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093D7 token=0x60093D7 RVA=0x24E41E0"); }
        [Token(Token = "0x60093D8")]
        [Address(RVA = "0x24E4300", Offset = "0x24E2D00", VA = "0x1824E4300")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093D8 token=0x60093D8 RVA=0x24E4300"); }
    }

    [Token(Token = "0x14000193")]
    public event Action<Vector3?> OnSpottedByHit
    {
        [Token(Token = "0x60093D9")]
        [Address(RVA = "0x24E4420", Offset = "0x24E2E20", VA = "0x1824E4420")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093D9 token=0x60093D9 RVA=0x24E4420"); }
        [Token(Token = "0x60093DA")]
        [Address(RVA = "0x24E4540", Offset = "0x24E2F40", VA = "0x1824E4540")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093DA token=0x60093DA RVA=0x24E4540"); }
    }

    [Token(Token = "0x14000194")]
    public event Action<BotOwner, IPlayer> OnBulletNear
    {
        [Token(Token = "0x60093DB")]
        [Address(RVA = "0x24E4660", Offset = "0x24E3060", VA = "0x1824E4660")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093DB token=0x60093DB RVA=0x24E4660"); }
        [Token(Token = "0x60093DC")]
        [Address(RVA = "0x24E4780", Offset = "0x24E3180", VA = "0x1824E4780")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093DC token=0x60093DC RVA=0x24E4780"); }
    }

    [Token(Token = "0x60093F6")]
    [Address(RVA = "0x24E5370", Offset = "0x24E3D70", VA = "0x1824E5370")]
    private void ReportAboutEnemyToAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093F6 token=0x60093F6 RVA=0x24E5370");
    }

    [Token(Token = "0x6009402")]
    [Address(RVA = "0x24E5880", Offset = "0x24E4280", VA = "0x1824E5880")]
    public BotMemory(BotOwner owner, BotsGroup botsGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009402 token=0x6009402 RVA=0x24E5880");
    }

    [Token(Token = "0x6009403")]
    [Address(RVA = "0x24E5EB0", Offset = "0x24E48B0", VA = "0x1824E5EB0")]
    private void EffectStartedEvent(IHealthEffect obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009403 token=0x6009403 RVA=0x24E5EB0");
    }

    [Token(Token = "0x6009404")]
    [Address(RVA = "0x24E6010", Offset = "0x24E4A10", VA = "0x1824E6010")]
    public void Spotted(bool byHit, [Optional] Vector3? from, [Optional] float? secToBeSpotted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009404 token=0x6009404 RVA=0x24E6010");
    }

    [Token(Token = "0x6009405")]
    [Address(RVA = "0x24E6550", Offset = "0x24E4F50", VA = "0x1824E6550")]
    public bool LastEnemyVisionOld(float delta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009405 token=0x6009405 RVA=0x24E6550");
    }

    [Token(Token = "0x6009406")]
    [Address(RVA = "0x24E65C0", Offset = "0x24E4FC0", VA = "0x1824E65C0")]
    public void SetCoverPoints(CustomNavigationPoint value, string debugdata = "")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009406 token=0x6009406 RVA=0x24E65C0");
    }

    [Token(Token = "0x6009407")]
    [Address(RVA = "0x24E6730", Offset = "0x24E5130", VA = "0x1824E6730")]
    public void LoseVisionCurrentEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009407 token=0x6009407 RVA=0x24E6730");
    }

    [Token(Token = "0x6009408")]
    [Address(RVA = "0x24E6790", Offset = "0x24E5190", VA = "0x1824E6790")]
    public void CheckIsInCover2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009408 token=0x6009408 RVA=0x24E6790");
    }

    [Token(Token = "0x6009409")]
    [Address(RVA = "0x24E68A0", Offset = "0x24E52A0", VA = "0x1824E68A0")]
    public void ManualUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009409 token=0x6009409 RVA=0x24E68A0");
    }

    [Token(Token = "0x600940A")]
    [Address(RVA = "0x24E6A80", Offset = "0x24E5480", VA = "0x1824E6A80")]
    private void PeriodCheckPeace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600940A token=0x600940A RVA=0x24E6A80");
    }

    [Token(Token = "0x600940B")]
    [Address(RVA = "0x24E6B40", Offset = "0x24E5540", VA = "0x1824E6B40")]
    public void DeleteInfoAboutEnemy(IPlayer gamePerson)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600940B token=0x600940B RVA=0x24E6B40");
    }

    [Token(Token = "0x600940C")]
    [Address(RVA = "0x24E7270", Offset = "0x24E5C70", VA = "0x1824E7270")]
    public void AddEnemyInfo([NotNull] IPlayer enemy, BotGroupEnemyInfo groupInfo, bool onActivation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600940C token=0x600940C RVA=0x24E7270");
    }

    [Token(Token = "0x600940D")]
    [Address(RVA = "0x24E7AC0", Offset = "0x24E64C0", VA = "0x1824E7AC0")]
    public string MessageInfo(bool withN = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600940D token=0x600940D RVA=0x24E7AC0");
    }

    [Token(Token = "0x600940E")]
    [Address(RVA = "0x24E7E80", Offset = "0x24E6880", VA = "0x1824E7E80")]
    public void SetLastTimeSeeEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600940E token=0x600940E RVA=0x24E7E80");
    }

    [Token(Token = "0x600940F")]
    [Address(RVA = "0x24E7EE0", Offset = "0x24E68E0", VA = "0x1824E7EE0")]
    public void RemovePlaceForCheck(List<PlaceForCheck> list)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600940F token=0x600940F RVA=0x24E7EE0");
    }

    [Token(Token = "0x6009410")]
    [Address(RVA = "0x24E7FE0", Offset = "0x24E69E0", VA = "0x1824E7FE0")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009410 token=0x6009410 RVA=0x24E7FE0");
    }

    [Token(Token = "0x6009411")]
    [Address(RVA = "0x24E81F0", Offset = "0x24E6BF0", VA = "0x1824E81F0")]
    public bool ComeToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009411 token=0x6009411 RVA=0x24E81F0");
    }

    [Token(Token = "0x6009412")]
    [Address(RVA = "0x24E8210", Offset = "0x24E6C10", VA = "0x1824E8210")]
    public bool IsHit(float period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009412 token=0x6009412 RVA=0x24E8210");
    }

    [Token(Token = "0x6009413")]
    [Address(RVA = "0x24E8280", Offset = "0x24E6C80", VA = "0x1824E8280")]
    public void GetHit(DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009413 token=0x6009413 RVA=0x24E8280");
    }

    [Token(Token = "0x6009414")]
    [Address(RVA = "0x24E8630", Offset = "0x24E7030", VA = "0x1824E8630")]
    public void SetPanicPoint(PlaceForCheck placeForCheck, bool realDanger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009414 token=0x6009414 RVA=0x24E8630");
    }

    [Token(Token = "0x6009415")]
    [Address(RVA = "0x24E89C0", Offset = "0x24E73C0", VA = "0x1824E89C0")]
    public void TryGetInCoverSay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009415 token=0x6009415 RVA=0x24E89C0");
    }

    [Token(Token = "0x6009416")]
    [Address(RVA = "0x24E8AD0", Offset = "0x24E74D0", VA = "0x1824E8AD0")]
    public void BodyFound(DeadBody body)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009416 token=0x6009416 RVA=0x24E8AD0");
    }

    [Token(Token = "0x6009417")]
    [Address(RVA = "0x24E8DD0", Offset = "0x24E77D0", VA = "0x1824E8DD0")]
    public void CheckIsPeace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009417 token=0x6009417 RVA=0x24E8DD0");
    }

    [Token(Token = "0x6009418")]
    [Address(RVA = "0x24E91A0", Offset = "0x24E7BA0", VA = "0x1824E91A0")]
    public void SetUnderFire(IPlayer source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009418 token=0x6009418 RVA=0x24E91A0");
    }

    [Token(Token = "0x6009419")]
    [Address(RVA = "0x24E9430", Offset = "0x24E7E30", VA = "0x1824E9430")]
    public void UseDogFightOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009419 token=0x6009419 RVA=0x24E9430");
    }

    [Token(Token = "0x600941A")]
    [Address(RVA = "0x24E9450", Offset = "0x24E7E50", VA = "0x1824E9450")]
    private void ChangeTo(bool toChange)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600941A token=0x600941A RVA=0x24E9450");
    }

    [Token(Token = "0x600941B")]
    [Address(RVA = "0x24E9570", Offset = "0x24E7F70", VA = "0x1824E9570")]
    private void GoalTargetBeingHitAction(DamageInfo damageInfo, EBodyPart eBodyPart, float val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600941B token=0x600941B RVA=0x24E9570");
    }

    [Token(Token = "0x600941C")]
    [Address(RVA = "0x24E98B0", Offset = "0x24E82B0", VA = "0x1824E98B0")]
    private void ComeToPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600941C token=0x600941C RVA=0x24E98B0");
    }

    [Token(Token = "0x600941D")]
    [Address(RVA = "0x24E9AC0", Offset = "0x24E84C0", VA = "0x1824E9AC0")]
    private void CheckAttackImmediately()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600941D token=0x600941D RVA=0x24E9AC0");
    }

    [Token(Token = "0x600941E")]
    [Address(RVA = "0x24E9C60", Offset = "0x24E8660", VA = "0x1824E9C60")]
    private void CheckIsInCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600941E token=0x600941E RVA=0x24E9C60");
    }

    [Token(Token = "0x600941F")]
    [Address(RVA = "0x24E9D80", Offset = "0x24E8780", VA = "0x1824E9D80")]
    private void GetHitInner(DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600941F token=0x600941F RVA=0x24E9D80");
    }

    [Token(Token = "0x6009420")]
    [Address(RVA = "0x24EBE50", Offset = "0x24EA850", VA = "0x1824EBE50")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009420 token=0x6009420 RVA=0x24EBE50");
    }
}
