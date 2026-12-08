// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20006D1")]
public class PatrolWay : MonoBehaviour
{
    [Token(Token = "0x40028F6")]
    [FieldOffset(Offset = "0x20")]
    public PatrolType PatrolType;

    [Token(Token = "0x40028F7")]
    [FieldOffset(Offset = "0x28")]
    public List<PatrolPoint> Points;

    [Token(Token = "0x40028F8")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private int _maxPersons;

    [Token(Token = "0x40028F9")]
    [FieldOffset(Offset = "0x38")]
    private HashSet<BotOwner> _users;

    [Token(Token = "0x40028FA")]
    [FieldOffset(Offset = "0x40")]
    public float CoefSubPoints;

    [Token(Token = "0x1700086F")]
    public int MaxPersons
    {
        [Token(Token = "0x60032B4")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        get
        {
            // Reimplemented token=0x060032B4 nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._maxPersons;
        }
    }

    [Token(Token = "0x17000870")]
    private Vector3 MiddlePos
    {
        [Token(Token = "0x60032B5")]
        [Address(RVA = "0x1BF8350", Offset = "0x1BF6D50", VA = "0x181BF8350")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032B5 token=0x60032B5 RVA=0x1BF8350"); }
    }

    [Token(Token = "0x60032B6")]
    [Address(RVA = "0x1BF84F0", Offset = "0x1BF6EF0", VA = "0x181BF84F0")]
    public void InitPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032B6 token=0x60032B6 RVA=0x1BF84F0");
    }

    [Token(Token = "0x60032B7")]
    [Address(RVA = "0x1BF86B0", Offset = "0x1BF70B0", VA = "0x181BF86B0")]
    public void EditorInitPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032B7 token=0x60032B7 RVA=0x1BF86B0");
    }

    [Token(Token = "0x60032B8")]
    [Address(RVA = "0x1BF8EE0", Offset = "0x1BF78E0", VA = "0x181BF8EE0")]
    public void RemoveMe(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032B8 token=0x60032B8 RVA=0x1BF8EE0");
    }

    [Token(Token = "0x60032B9")]
    [Address(RVA = "0x1BF9080", Offset = "0x1BF7A80", VA = "0x181BF9080")]
    public void AddUser(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032B9 token=0x60032B9 RVA=0x1BF9080");
    }

    [Token(Token = "0x60032BA")]
    [Address(RVA = "0x1BF9300", Offset = "0x1BF7D00", VA = "0x181BF9300")]
    public bool HaveFreeSpace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032BA token=0x60032BA RVA=0x1BF9300");
    }

    [Token(Token = "0x60032BB")]
    [Address(RVA = "0x1BF9360", Offset = "0x1BF7D60", VA = "0x181BF9360")]
    public bool HaveFreeSpace(BotOwner exeptBot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032BB token=0x60032BB RVA=0x1BF9360");
    }

    [Token(Token = "0x60032BC")]
    [Address(RVA = "0x1BF9400", Offset = "0x1BF7E00", VA = "0x181BF9400")]
    public int UsersCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032BC token=0x60032BC RVA=0x1BF9400");
    }

    [Token(Token = "0x60032BD")]
    [Address(RVA = "0x1BF9450", Offset = "0x1BF7E50", VA = "0x181BF9450")]
    public string AllUsersDebugIdInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032BD token=0x60032BD RVA=0x1BF9450");
    }

    [Token(Token = "0x60032BE")]
    [Address(RVA = "0x1BF96B0", Offset = "0x1BF80B0", VA = "0x181BF96B0")]
    public string AllUsersDebugIdInfoRole()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032BE token=0x60032BE RVA=0x1BF96B0");
    }

    [Token(Token = "0x60032BF")]
    [Address(RVA = "0x1BF9900", Offset = "0x1BF8300", VA = "0x181BF9900")]
    public PatrolPoint GetNearestPatrolPoint(Vector3 point, out float sqrDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032BF token=0x60032BF RVA=0x1BF9900");
    }

    [Token(Token = "0x60032C0")]
    [Address(RVA = "0x1BF9B70", Offset = "0x1BF8570", VA = "0x181BF9B70")]
    public bool IsCloseToSelect(BotOwner owner, float closeToSelectReservWay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032C0 token=0x60032C0 RVA=0x1BF9B70");
    }

    [Token(Token = "0x60032C1")]
    [Address(RVA = "0x1BF9DA0", Offset = "0x1BF87A0", VA = "0x181BF9DA0", Slot = "4")]
    public virtual string SuitableData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032C1 token=0x60032C1 RVA=0x1BF9DA0");
    }

    [Token(Token = "0x60032C2")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "5")]
    public virtual bool Suitable(BotOwner bot, IGetProfileData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032C2 token=0x60032C2 RVA=0x6C3680");
    }

    [Token(Token = "0x60032C3")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10")]
    public bool CanBeUsedByRole(WildSpawnType settingsRole)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032C3 token=0x60032C3 RVA=0x746A10");
    }

    [Token(Token = "0x60032C4")]
    [Address(RVA = "0x1BF9DE0", Offset = "0x1BF87E0", VA = "0x181BF9DE0")]
    public PatrolWay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032C4 token=0x60032C4 RVA=0x1BF9DE0");
    }
}
