// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002AD")]
public class NavGraphVoxelAffectorTester : MonoBehaviour
{
    [Token(Token = "0x4000DB8")]
    [FieldOffset(Offset = "0x20")]
    public bool WithLogs;

    [Token(Token = "0x4000DB9")]
    [FieldOffset(Offset = "0x28")]
    private NavGraphContainer _container;

    [Token(Token = "0x4000DBA")]
    [FieldOffset(Offset = "0x30")]
    private PlayerVoxelChecker _checker;

    [Token(Token = "0x4000DBB")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private bool Inited__BackingField;

    [Token(Token = "0x17000405")]
    public bool Inited
    {
        [Token(Token = "0x6000FC6")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000FC6 nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Inited__BackingField;
        }
        [Token(Token = "0x6000FC7")]
        [Address(RVA = "0x73CB80", Offset = "0x73B580", VA = "0x18073CB80")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000FC7 nativeRVA=0x73CB80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Inited__BackingField = value;
        }
    }

    [Token(Token = "0x6000FC8")]
    [Address(RVA = "0x22D8F60", Offset = "0x22D7960", VA = "0x1822D8F60")]
    public int AffectedElements()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FC8 token=0x6000FC8 RVA=0x22D8F60");
    }

    [Token(Token = "0x6000FC9")]
    [Address(RVA = "0x22D8FC0", Offset = "0x22D79C0", VA = "0x1822D8FC0")]
    public int AffectedDoorElements()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FC9 token=0x6000FC9 RVA=0x22D8FC0");
    }

    [Token(Token = "0x6000FCA")]
    [Address(RVA = "0x22D8FF0", Offset = "0x22D79F0", VA = "0x1822D8FF0")]
    public void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FCA token=0x6000FCA RVA=0x22D8FF0");
    }

    [Token(Token = "0x6000FCB")]
    [Address(RVA = "0xA61AA0", Offset = "0xA604A0", VA = "0x180A61AA0")]
    public void TurnOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FCB token=0x6000FCB RVA=0xA61AA0");
    }

    [Token(Token = "0x6000FCC")]
    [Address(RVA = "0x22D91B0", Offset = "0x22D7BB0", VA = "0x1822D91B0")]
    public void UpdateTest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FCC token=0x6000FCC RVA=0x22D91B0");
    }

    [Token(Token = "0x6000FCD")]
    [Address(RVA = "0x22D9340", Offset = "0x22D7D40", VA = "0x1822D9340")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FCD token=0x6000FCD RVA=0x22D9340");
    }

    [Token(Token = "0x6000FCE")]
    [Address(RVA = "0x22D9350", Offset = "0x22D7D50", VA = "0x1822D9350")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FCE token=0x6000FCE RVA=0x22D9350");
    }

    [Token(Token = "0x6000FCF")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public NavGraphVoxelAffectorTester()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FCF token=0x6000FCF RVA=0x6C3700");
    }
}
