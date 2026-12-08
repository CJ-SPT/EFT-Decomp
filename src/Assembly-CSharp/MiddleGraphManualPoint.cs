// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000290")]
public class MiddleGraphManualPoint : MonoBehaviour, IMiddleGraphPointIncome, IAICorePointLink
{
    [Token(Token = "0x4000D33")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AICorePoint _corePoint;

    [Token(Token = "0x170003DE")]
    public AICorePoint CorePointInGame
    {
        [Token(Token = "0x6000EF2")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x06000EF2 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._corePoint;
        }
    }

    [Token(Token = "0x170003DF")]
    public Vector3 Position
    {
        [Token(Token = "0x6000EF3")]
        [Address(RVA = "0x11FD4B0", Offset = "0x11FBEB0", VA = "0x1811FD4B0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EF3 token=0x6000EF3 RVA=0x11FD4B0"); }
    }

    [Token(Token = "0x6000EF1")]
    [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
    public void SetCore(AICorePoint cp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EF1 token=0x6000EF1 RVA=0x710A20");
    }

    [Token(Token = "0x6000EF4")]
    [Address(RVA = "0x22C1060", Offset = "0x22BFA60", VA = "0x1822C1060")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EF4 token=0x6000EF4 RVA=0x22C1060");
    }

    [Token(Token = "0x6000EF5")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public MiddleGraphManualPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EF5 token=0x6000EF5 RVA=0x6C3700");
    }
}
