// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002B7")]
public class StationaryWeaponLink : MonoBehaviour, IAICorePointLink
{
    [Token(Token = "0x20002B8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_0
    {
        [Token(Token = "0x4000DFB")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 pos;

        [Token(Token = "0x600102E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600102E token=0x600102E RVA=0x6C2000");
        }

        [Token(Token = "0x600102F")]
        [Address(RVA = "0x243CCB0", Offset = "0x243B6B0", VA = "0x18243CCB0")]
        internal StationaryWeapon _003CInit_003Eb__0(StationaryWeapon x1, StationaryWeapon x2)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600102F token=0x600102F RVA=0x243CCB0");
        }
    }

    [Token(Token = "0x4000DF1")]
    [FieldOffset(Offset = "0x20")]
    public StationaryWeapon Weapon;

    [Token(Token = "0x4000DF2")]
    [FieldOffset(Offset = "0x28")]
    public Vector3 InitialDir;

    [Token(Token = "0x4000DF3")]
    [FieldOffset(Offset = "0x34")]
    public float CosAngleBase;

    [Token(Token = "0x4000DF4")]
    [FieldOffset(Offset = "0x38")]
    private Weapon _weaponItem;

    [Token(Token = "0x4000DF5")]
    [FieldOffset(Offset = "0x40")]
    private BotOwner _curOwner;

    [Token(Token = "0x4000DF6")]
    [FieldOffset(Offset = "0x48")]
    private int _curOwnerId;

    [Token(Token = "0x4000DF7")]
    [FieldOffset(Offset = "0x4C")]
    private float _lastDeathAtStationary;

    [Token(Token = "0x4000DF8")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private bool BadLoad__BackingField;

    [Token(Token = "0x4000DF9")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    private int _corePointId;

    [Token(Token = "0x4000DFA")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private AICorePoint _corePoint;

    [Token(Token = "0x1700040E")]
    public int CurOwnerId
    {
        [Token(Token = "0x600101C")]
        [Address(RVA = "0xBE6A50", Offset = "0xBE5450", VA = "0x180BE6A50")]
        get
        {
            // Reimplemented token=0x0600101C nativeRVA=0xBE6A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._curOwnerId;
        }
    }

    [Token(Token = "0x1700040F")]
    public bool BadLoad
    {
        [Token(Token = "0x600101D")]
        [Address(RVA = "0x7187F0", Offset = "0x7171F0", VA = "0x1807187F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600101D nativeRVA=0x7187F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BadLoad__BackingField;
        }
        [Token(Token = "0x600101E")]
        [Address(RVA = "0x718800", Offset = "0x717200", VA = "0x180718800")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600101E nativeRVA=0x718800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BadLoad__BackingField = value;
        }
    }

    [Token(Token = "0x17000410")]
    public AICorePoint CorePointInGame
    {
        [Token(Token = "0x600102B")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600102B nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._corePoint;
        }
    }

    [Token(Token = "0x17000411")]
    public Vector3 Position
    {
        [Token(Token = "0x600102C")]
        [Address(RVA = "0x11FD4B0", Offset = "0x11FBEB0", VA = "0x1811FD4B0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600102C token=0x600102C RVA=0x11FD4B0"); }
    }

    [Token(Token = "0x600101F")]
    [Address(RVA = "0x243B7C0", Offset = "0x243A1C0", VA = "0x18243B7C0")]
    public bool Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600101F token=0x600101F RVA=0x243B7C0");
    }

    [Token(Token = "0x6001020")]
    [Address(RVA = "0x243C120", Offset = "0x243AB20", VA = "0x18243C120")]
    public bool IsGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001020 token=0x6001020 RVA=0x243C120");
    }

    [Token(Token = "0x6001021")]
    [Address(RVA = "0x243C150", Offset = "0x243AB50", VA = "0x18243C150")]
    public bool IsFree(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001021 token=0x6001021 RVA=0x243C150");
    }

    [Token(Token = "0x6001022")]
    [Address(RVA = "0x243C190", Offset = "0x243AB90", VA = "0x18243C190")]
    public void ClearOwner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001022 token=0x6001022 RVA=0x243C190");
    }

    [Token(Token = "0x6001023")]
    [Address(RVA = "0x243C2B0", Offset = "0x243ACB0", VA = "0x18243C2B0")]
    public void SetOwner(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001023 token=0x6001023 RVA=0x243C2B0");
    }

    [Token(Token = "0x6001024")]
    [Address(RVA = "0x243C400", Offset = "0x243AE00", VA = "0x18243C400")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001024 token=0x6001024 RVA=0x243C400");
    }

    [Token(Token = "0x6001025")]
    [Address(RVA = "0x243C520", Offset = "0x243AF20", VA = "0x18243C520")]
    public bool HaveAmmo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001025 token=0x6001025 RVA=0x243C520");
    }

    [Token(Token = "0x6001026")]
    [Address(RVA = "0x243C660", Offset = "0x243B060", VA = "0x18243C660")]
    public string AmmoInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001026 token=0x6001026 RVA=0x243C660");
    }

    [Token(Token = "0x6001027")]
    [Address(RVA = "0x243C850", Offset = "0x243B250", VA = "0x18243C850")]
    public void SetCorePoint(AICorePoint core)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001027 token=0x6001027 RVA=0x243C850");
    }

    [Token(Token = "0x6001028")]
    [Address(RVA = "0x243C8C0", Offset = "0x243B2C0", VA = "0x18243C8C0")]
    public void Restore(AICorePointHolder holder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001028 token=0x6001028 RVA=0x243C8C0");
    }

    [Token(Token = "0x6001029")]
    [Address(RVA = "0x243CA00", Offset = "0x243B400", VA = "0x18243CA00")]
    public bool CanTakeByPrevDeath(float needPeriod)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001029 token=0x6001029 RVA=0x243CA00");
    }

    [Token(Token = "0x600102A")]
    [Address(RVA = "0x243CA80", Offset = "0x243B480", VA = "0x18243CA80")]
    public void DeathAtStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600102A token=0x600102A RVA=0x243CA80");
    }

    [Token(Token = "0x600102D")]
    [Address(RVA = "0x243CC50", Offset = "0x243B650", VA = "0x18243CC50")]
    public StationaryWeaponLink()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600102D token=0x600102D RVA=0x243CC50");
    }
}
