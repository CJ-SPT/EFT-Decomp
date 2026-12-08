// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002A4")]
public class NavGraphClosestPointTester : MonoBehaviour
{
    [Token(Token = "0x4000D6E")]
    [FieldOffset(Offset = "0x20")]
    private NavGraphContainer _container;

    [Token(Token = "0x4000D6F")]
    [FieldOffset(Offset = "0x28")]
    private PlayerVoxelChecker _checker;

    [Token(Token = "0x4000D70")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool Inited__BackingField;

    [Token(Token = "0x170003F3")]
    public bool Inited
    {
        [Token(Token = "0x6000F61")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000F61 nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Inited__BackingField;
        }
        [Token(Token = "0x6000F62")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000F62 nativeRVA=0x75CC60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Inited__BackingField = value;
        }
    }

    [Token(Token = "0x6000F63")]
    [Address(RVA = "0x22CE2D0", Offset = "0x22CCCD0", VA = "0x1822CE2D0")]
    public void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F63 token=0x6000F63 RVA=0x22CE2D0");
    }

    [Token(Token = "0x6000F64")]
    [Address(RVA = "0x926010", Offset = "0x924A10", VA = "0x180926010")]
    public void TurnOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F64 token=0x6000F64 RVA=0x926010");
    }

    [Token(Token = "0x6000F65")]
    [Address(RVA = "0x22CE430", Offset = "0x22CCE30", VA = "0x1822CE430")]
    public void UpdateTest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F65 token=0x6000F65 RVA=0x22CE430");
    }

    [Token(Token = "0x6000F66")]
    [Address(RVA = "0x22CE5F0", Offset = "0x22CCFF0", VA = "0x1822CE5F0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F66 token=0x6000F66 RVA=0x22CE5F0");
    }

    [Token(Token = "0x6000F67")]
    [Address(RVA = "0x22CE600", Offset = "0x22CD000", VA = "0x1822CE600")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F67 token=0x6000F67 RVA=0x22CE600");
    }

    [Token(Token = "0x6000F68")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public NavGraphClosestPointTester()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F68 token=0x6000F68 RVA=0x6C3700");
    }
}
