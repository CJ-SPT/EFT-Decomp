// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.BufferZone;

[Token(Token = "0x20034DA")]
public class BufferZoneContainer : MonoBehaviour
{
    [Token(Token = "0x4010EA2")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private BufferGates _gates;

    [Token(Token = "0x4010EA3")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private BufferInnerZone _innerZone;

    [Token(Token = "0x4010EA4")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private BufferOuterBattleZone _outerBattleZone;

    [Token(Token = "0x4010EA5")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private BufferGateSwitcher _innerSwitcher;

    [Token(Token = "0x4010EA6")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private BufferGateSwitcher _outerSwitcher;

    [Token(Token = "0x170034EF")]
    public BufferGates Gates
    {
        [Token(Token = "0x60141D9")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x060141D9 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._gates;
        }
    }

    [Token(Token = "0x170034F0")]
    public BufferInnerZone InnerZone
    {
        [Token(Token = "0x60141DA")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060141DA nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._innerZone;
        }
    }

    [Token(Token = "0x170034F1")]
    public BufferOuterBattleZone BattleOuterZone
    {
        [Token(Token = "0x60141DB")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060141DB nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._outerBattleZone;
        }
    }

    [Token(Token = "0x170034F2")]
    public BufferGateSwitcher InnerSwitcher
    {
        [Token(Token = "0x60141DC")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x060141DC nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._innerSwitcher;
        }
    }

    [Token(Token = "0x170034F3")]
    public BufferGateSwitcher OuterSwitcher
    {
        [Token(Token = "0x60141DD")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x060141DD nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._outerSwitcher;
        }
    }

    [Token(Token = "0x60141DE")]
    [Address(RVA = "0x12F7120", Offset = "0x12F5B20", VA = "0x1812F7120")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141DE token=0x60141DE RVA=0x12F7120");
    }

    [Token(Token = "0x60141DF")]
    [Address(RVA = "0x12F7170", Offset = "0x12F5B70", VA = "0x1812F7170")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141DF token=0x60141DF RVA=0x12F7170");
    }

    [Token(Token = "0x60141E0")]
    [Address(RVA = "0x12F7380", Offset = "0x12F5D80", VA = "0x1812F7380")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141E0 token=0x60141E0 RVA=0x12F7380");
    }

    [Token(Token = "0x60141E1")]
    [Address(RVA = "0x12F7400", Offset = "0x12F5E00", VA = "0x1812F7400")]
    private void RegisterThisContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141E1 token=0x60141E1 RVA=0x12F7400");
    }

    [Token(Token = "0x60141E2")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public BufferZoneContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141E2 token=0x60141E2 RVA=0x6C3700");
    }
}
