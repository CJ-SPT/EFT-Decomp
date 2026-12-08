// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000382")]
public class BotStationaryWeaponData : BotData
{
    [Token(Token = "0x2000383")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass70_0
    {
        [Token(Token = "0x4001265")]
        [FieldOffset(Offset = "0x10")]
        public BotStationaryWeaponData _003C_003E4__this;

        [Token(Token = "0x4001266")]
        [FieldOffset(Offset = "0x18")]
        public Player.FirearmController fireArms;

        [Token(Token = "0x4001267")]
        [FieldOffset(Offset = "0x20")]
        public bool isInSpawn;

        [Token(Token = "0x600172E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass70_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600172E token=0x600172E RVA=0x6C2000");
        }

        [Token(Token = "0x600172F")]
        [Address(RVA = "0xD9DF10", Offset = "0xD9C910", VA = "0x180D9DF10")]
        internal void _003COnHandsControllerChanged_003Eg__OnReady_007C0(Player.FirearmController controller)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600172F token=0x600172F RVA=0xD9DF10");
        }
    }

    [Token(Token = "0x400124F")]
    private const float SQR_DIST_LIMIT_FROM_OPERATOR_POSITION = 0.040000003f;

    [Token(Token = "0x4001250")]
    private const float MAX_STATIONARY_SDIST = 22500f;

    [Token(Token = "0x4001251")]
    private const float AFTER_DROP_SEARCH_DELAY = 15f;

    [Token(Token = "0x4001252")]
    private const float SIMPLE_SEARCH_DELAY = 3f;

    [Token(Token = "0x4001253")]
    [FieldOffset(Offset = "0x18")]
    private AIStationaryController _curStationaryWeapons;

    [Token(Token = "0x4001254")]
    [FieldOffset(Offset = "0x20")]
    private TimerManager.ITimer _stationaryBlockVisionTimer;

    [Token(Token = "0x4001255")]
    [FieldOffset(Offset = "0x28")]
    private float _lastSpottedTime;

    [Token(Token = "0x4001256")]
    [FieldOffset(Offset = "0x2C")]
    private float _nextPosibleSearchTime;

    [Token(Token = "0x4001257")]
    [FieldOffset(Offset = "0x30")]
    private float _nextPosibleStartUseTime;

    [Token(Token = "0x4001258")]
    [FieldOffset(Offset = "0x34")]
    private float _sitTime;

    [Token(Token = "0x4001259")]
    [FieldOffset(Offset = "0x38")]
    private float _comeCloseTime;

    [Token(Token = "0x400125A")]
    [FieldOffset(Offset = "0x3C")]
    private float _shallEndShootFromCover;

    [Token(Token = "0x400125B")]
    [FieldOffset(Offset = "0x40")]
    private float _cosToLeave;

    [Token(Token = "0x400125C")]
    [FieldOffset(Offset = "0x44")]
    private int _spottedTimes;

    [Token(Token = "0x400125D")]
    [FieldOffset(Offset = "0x48")]
    private float _dropTime;

    [Token(Token = "0x400125E")]
    [FieldOffset(Offset = "0x4C")]
    [CompilerGenerated]
    private bool WantToTake__BackingField;

    [Token(Token = "0x400125F")]
    [FieldOffset(Offset = "0x4D")]
    [CompilerGenerated]
    private bool Taken__BackingField;

    [Token(Token = "0x4001260")]
    [FieldOffset(Offset = "0x4E")]
    [CompilerGenerated]
    private bool CanLeave__BackingField;

    [Token(Token = "0x4001261")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private StationaryWeaponLink CurLink__BackingField;

    [Token(Token = "0x4001262")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private bool IsInSpawnState__BackingField;

    [Token(Token = "0x4001263")]
    [FieldOffset(Offset = "0x5C")]
    [CompilerGenerated]
    private float LastDistToWeapon__BackingField;

    [Token(Token = "0x4001264")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Action<StationaryWeaponLink> m_OnLinkedWeaponChange;

    [Token(Token = "0x1700050D")]
    public bool WantToTake
    {
        [Token(Token = "0x6001700")]
        [Address(RVA = "0xBE6A60", Offset = "0xBE5460", VA = "0x180BE6A60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001700 nativeRVA=0xBE6A60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WantToTake__BackingField;
        }
        [Token(Token = "0x6001701")]
        [Address(RVA = "0xCA9AB0", Offset = "0xCA84B0", VA = "0x180CA9AB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001701 nativeRVA=0xCA9AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.WantToTake__BackingField = value;
        }
    }

    [Token(Token = "0x1700050E")]
    public bool Taken
    {
        [Token(Token = "0x6001702")]
        [Address(RVA = "0xD99210", Offset = "0xD97C10", VA = "0x180D99210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001702 nativeRVA=0xD99210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Taken__BackingField;
        }
        [Token(Token = "0x6001703")]
        [Address(RVA = "0xD99220", Offset = "0xD97C20", VA = "0x180D99220")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001703 nativeRVA=0xD99220.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Taken__BackingField = value;
        }
    }

    [Token(Token = "0x1700050F")]
    public bool CanLeave
    {
        [Token(Token = "0x6001704")]
        [Address(RVA = "0xD99230", Offset = "0xD97C30", VA = "0x180D99230")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001704 nativeRVA=0xD99230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanLeave__BackingField;
        }
        [Token(Token = "0x6001705")]
        [Address(RVA = "0xD99240", Offset = "0xD97C40", VA = "0x180D99240")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001705 nativeRVA=0xD99240.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CanLeave__BackingField = value;
        }
    }

    [Token(Token = "0x17000510")]
    public bool HaveLink
    {
        [Token(Token = "0x6001706")]
        [Address(RVA = "0xD99250", Offset = "0xD97C50", VA = "0x180D99250")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001706 token=0x6001706 RVA=0xD99250"); }
    }

    [Token(Token = "0x17000511")]
    public StationaryWeaponLink CurLink
    {
        [Token(Token = "0x6001707")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001707 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurLink__BackingField;
        }
        [Token(Token = "0x6001708")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001708 token=0x6001708 RVA=0x7226F0"); }
    }

    [Token(Token = "0x17000512")]
    public bool IsInSpawnState
    {
        [Token(Token = "0x6001709")]
        [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001709 nativeRVA=0xC20910.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInSpawnState__BackingField;
        }
        [Token(Token = "0x600170A")]
        [Address(RVA = "0xC20920", Offset = "0xC1F320", VA = "0x180C20920")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600170A nativeRVA=0xC20920.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInSpawnState__BackingField = value;
        }
    }

    [Token(Token = "0x17000513")]
    public float LastDistToWeapon
    {
        [Token(Token = "0x600170B")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600170B nativeRVA=0xBE6B20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastDistToWeapon__BackingField;
        }
        [Token(Token = "0x600170C")]
        [Address(RVA = "0xD99320", Offset = "0xD97D20", VA = "0x180D99320")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600170C nativeRVA=0xD99320.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastDistToWeapon__BackingField = value;
        }
    }

    [Token(Token = "0x1400003C")]
    public event Action<StationaryWeaponLink> OnLinkedWeaponChange
    {
        [Token(Token = "0x600170D")]
        [Address(RVA = "0xD99330", Offset = "0xD97D30", VA = "0x180D99330")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600170D token=0x600170D RVA=0xD99330"); }
        [Token(Token = "0x600170E")]
        [Address(RVA = "0xD99440", Offset = "0xD97E40", VA = "0x180D99440")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600170E token=0x600170E RVA=0xD99440"); }
    }

    [Token(Token = "0x600170F")]
    [Address(RVA = "0xD99550", Offset = "0xD97F50", VA = "0x180D99550")]
    public BotStationaryWeaponData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600170F token=0x600170F RVA=0xD99550");
    }

    [Token(Token = "0x6001710")]
    [Address(RVA = "0xD995B0", Offset = "0xD97FB0", VA = "0x180D995B0")]
    public void StartMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001710 token=0x6001710 RVA=0xD995B0");
    }

    [Token(Token = "0x6001711")]
    [Address(RVA = "0xD99670", Offset = "0xD98070", VA = "0x180D99670")]
    public StationaryWeaponLink CheckWantTakeStationary(
        float maxRadius,
        bool igoneEnemy = false,
        float delatAfterDeathPeriod = -1f,
        bool needStraightShoot = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001711 token=0x6001711 RVA=0xD99670");
    }

    [Token(Token = "0x6001712")]
    [Address(RVA = "0xD9A130", Offset = "0xD98B30", VA = "0x180D9A130")]
    private bool IsDistanceGoodToTake(float magnitude, StationaryWeaponLink stationary)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001712 token=0x6001712 RVA=0xD9A130");
    }

    [Token(Token = "0x6001713")]
    [Address(RVA = "0xD9A1C0", Offset = "0xD98BC0", VA = "0x180D9A1C0")]
    private bool CantShootToCurrentEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001713 token=0x6001713 RVA=0xD9A1C0");
    }

    [Token(Token = "0x6001714")]
    [Address(RVA = "0xD9A350", Offset = "0xD98D50", VA = "0x180D9A350")]
    public bool TryFindClosests(Vector3 pos, bool withSetTarget, out StationaryWeaponLink closest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001714 token=0x6001714 RVA=0xD9A350");
    }

    [Token(Token = "0x6001715")]
    [Address(RVA = "0xD9AB30", Offset = "0xD99530", VA = "0x180D9AB30")]
    public bool IsEnemyAtSector(StationaryWeaponLink stationary)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001715 token=0x6001715 RVA=0xD9AB30");
    }

    [Token(Token = "0x6001716")]
    [Address(RVA = "0xD9AD40", Offset = "0xD99740", VA = "0x180D9AD40")]
    public bool IsEnemyAtSector(StationaryWeaponLink stationary, Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001716 token=0x6001716 RVA=0xD9AD40");
    }

    [Token(Token = "0x6001717")]
    [Address(RVA = "0xD9AE60", Offset = "0xD99860", VA = "0x180D9AE60")]
    public void SetTargetStationary(StationaryWeaponLink link)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001717 token=0x6001717 RVA=0xD9AE60");
    }

    [Token(Token = "0x6001718")]
    [Address(RVA = "0xD9AE70", Offset = "0xD99870", VA = "0x180D9AE70")]
    public void DropCurWeapon(bool withDelay, bool withLeavingAsPlayer = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001718 token=0x6001718 RVA=0xD9AE70");
    }

    [Token(Token = "0x6001719")]
    [Address(RVA = "0xD9B3C0", Offset = "0xD99DC0", VA = "0x180D9B3C0")]
    private void SetCurLink(StationaryWeaponLink link)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001719 token=0x6001719 RVA=0xD9B3C0");
    }

    [Token(Token = "0x600171A")]
    [Address(RVA = "0xD9B8F0", Offset = "0xD9A2F0", VA = "0x180D9B8F0")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600171A token=0x600171A RVA=0xD9B8F0");
    }

    [Token(Token = "0x600171B")]
    [Address(RVA = "0xD9BA90", Offset = "0xD9A490", VA = "0x180D9BA90")]
    public void Take()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600171B token=0x600171B RVA=0xD9BA90");
    }

    [Token(Token = "0x600171C")]
    [Address(RVA = "0xD9BD80", Offset = "0xD9A780", VA = "0x180D9BD80")]
    public BotLogicDecision? GetCurrentDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600171C token=0x600171C RVA=0xD9BD80");
    }

    [Token(Token = "0x600171D")]
    [Address(RVA = "0xD9C080", Offset = "0xD9AA80", VA = "0x180D9C080")]
    public bool IsClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600171D token=0x600171D RVA=0xD9C080");
    }

    [Token(Token = "0x600171E")]
    [Address(RVA = "0xD9C2A0", Offset = "0xD9ACA0", VA = "0x180D9C2A0")]
    public void Spotted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600171E token=0x600171E RVA=0xD9C2A0");
    }

    [Token(Token = "0x600171F")]
    [Address(RVA = "0xD9C300", Offset = "0xD9AD00", VA = "0x180D9C300")]
    public bool CheckEndShootFromStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600171F token=0x600171F RVA=0xD9C300");
    }

    [Token(Token = "0x6001720")]
    [Address(RVA = "0xD9C6A0", Offset = "0xD9B0A0", VA = "0x180D9C6A0")]
    public bool CheckAmmonProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001720 token=0x6001720 RVA=0xD9C6A0");
    }

    [Token(Token = "0x6001721")]
    [Address(RVA = "0xD9C6D0", Offset = "0xD9B0D0", VA = "0x180D9C6D0")]
    public bool CheckIsCloseToTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001721 token=0x6001721 RVA=0xD9C6D0");
    }

    [Token(Token = "0x6001722")]
    [Address(RVA = "0xD9C6E0", Offset = "0xD9B0E0", VA = "0x180D9C6E0")]
    public float DeltaSitTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001722 token=0x6001722 RVA=0xD9C6E0");
    }

    [Token(Token = "0x6001723")]
    [Address(RVA = "0xD9C740", Offset = "0xD9B140", VA = "0x180D9C740")]
    public bool CheckeEnemyOutOfSector(EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001723 token=0x6001723 RVA=0xD9C740");
    }

    [Token(Token = "0x6001724")]
    [Address(RVA = "0xD9C8E0", Offset = "0xD9B2E0", VA = "0x180D9C8E0")]
    public bool IsPointAtSector(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001724 token=0x6001724 RVA=0xD9C8E0");
    }

    [Token(Token = "0x6001725")]
    [Address(RVA = "0xD9CA40", Offset = "0xD9B440", VA = "0x180D9CA40")]
    public bool LeaveCauseNoAmmo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001725 token=0x6001725 RVA=0xD9CA40");
    }

    [Token(Token = "0x6001726")]
    [Address(RVA = "0xD9CB40", Offset = "0xD9B540", VA = "0x180D9CB40")]
    public string GetAmmoInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001726 token=0x6001726 RVA=0xD9CB40");
    }

    [Token(Token = "0x6001727")]
    [Address(RVA = "0xD9CC50", Offset = "0xD9B650", VA = "0x180D9CC50")]
    public bool ShallEndShootFromCurrent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001727 token=0x6001727 RVA=0xD9CC50");
    }

    [Token(Token = "0x6001728")]
    [Address(RVA = "0xD9CEE0", Offset = "0xD9B8E0", VA = "0x180D9CEE0")]
    public float CurDistToLeave()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001728 token=0x6001728 RVA=0xD9CEE0");
    }

    [Token(Token = "0x6001729")]
    [Address(RVA = "0xD9D010", Offset = "0xD9BA10", VA = "0x180D9D010")]
    private void OnHandsControllerChanged(Player.AbstractHandsController arg1, Player.AbstractHandsController arg2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001729 token=0x6001729 RVA=0xD9D010");
    }

    [Token(Token = "0x600172A")]
    [Address(RVA = "0xD9D6E0", Offset = "0xD9C0E0", VA = "0x180D9D6E0")]
    private void ImplementStationary(Player.FirearmController fireArms)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600172A token=0x600172A RVA=0xD9D6E0");
    }

    [Token(Token = "0x600172B")]
    [Address(RVA = "0xD9D8F0", Offset = "0xD9C2F0", VA = "0x180D9D8F0")]
    private bool IsSpotted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600172B token=0x600172B RVA=0xD9D8F0");
    }

    [Token(Token = "0x600172C")]
    [Address(RVA = "0xD9D990", Offset = "0xD9C390", VA = "0x180D9D990")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600172C token=0x600172C RVA=0xD9D990");
    }

    [Token(Token = "0x600172D")]
    [Address(RVA = "0xD9DB20", Offset = "0xD9C520", VA = "0x180D9DB20")]
    [CompilerGenerated]
    private void _003CTake_003Eb__56_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600172D token=0x600172D RVA=0xD9DB20");
    }
}
