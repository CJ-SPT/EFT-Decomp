// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200055D")]
public abstract class AReserveWayAction : MonoBehaviour
{
    [Token(Token = "0x4001D74")]
    [FieldOffset(Offset = "0x20")]
    protected EReserveWayResult CurrentResult;

    [Token(Token = "0x4001D75")]
    [FieldOffset(Offset = "0x24")]
    private float _nextCheckClose;

    [Token(Token = "0x4001D76")]
    [FieldOffset(Offset = "0x28")]
    private bool _lastDesicion;

    [Token(Token = "0x1700064C")]
    public abstract Vector3 GoTo
    {
        [Token(Token = "0x60027F7")]
        get;
    }

    [Token(Token = "0x1700064D")]
    public abstract Vector3 LookShootTo
    {
        [Token(Token = "0x60027F8")]
        get;
    }

    [Token(Token = "0x60027F9")]
    public abstract EReserveWayResult ManualUpdate(BotOwner owner);

    [Token(Token = "0x60027FA")]
    public abstract void RefreshData();

    [Token(Token = "0x60027FB")]
    public abstract void RefreshBot();

    [Token(Token = "0x60027FC")]
    public abstract void DrawGizmos();

    [Token(Token = "0x60027FD")]
    [Address(RVA = "0x1AFF270", Offset = "0x1AFDC70", VA = "0x181AFF270")]
    public void SetCurrentUser(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027FD token=0x60027FD RVA=0x1AFF270");
    }

    [Token(Token = "0x60027FE")]
    public abstract void AutoFix();

    [Token(Token = "0x60027FF")]
    public abstract void ComeTo(BotOwner bot);

    [Token(Token = "0x6002800")]
    [Address(RVA = "0x1AFF350", Offset = "0x1AFDD50", VA = "0x181AFF350", Slot = "12")]
    public virtual float TimeToUse(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002800 token=0x6002800 RVA=0x1AFF350");
    }

    [Token(Token = "0x6002801")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    public virtual void SetLeaveUser(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002801 token=0x6002801 RVA=0x6C2000");
    }

    [Token(Token = "0x6002802")]
    [Address(RVA = "0x1AFF390", Offset = "0x1AFDD90", VA = "0x181AFF390")]
    protected void CheckPoint(Vector3 point, string data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002802 token=0x6002802 RVA=0x1AFF390");
    }

    [Token(Token = "0x6002803")]
    [Address(RVA = "0x1AFF720", Offset = "0x1AFE120", VA = "0x181AFF720")]
    protected void CheckWayFromParent(string nameInfo, Vector3 from)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002803 token=0x6002803 RVA=0x1AFF720");
    }

    [Token(Token = "0x6002804")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    protected AReserveWayAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002804 token=0x6002804 RVA=0x6C3700");
    }
}
