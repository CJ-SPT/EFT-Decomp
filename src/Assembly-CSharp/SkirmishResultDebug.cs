// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000CFE")]
public class SkirmishResultDebug : MonoBehaviour
{
    [Token(Token = "0x4004CCE")]
    [FieldOffset(Offset = "0x20")]
    public Vector3 FromAgressor;

    [Token(Token = "0x4004CCF")]
    [FieldOffset(Offset = "0x2C")]
    public Vector3 ToVictim;

    [Token(Token = "0x4004CD0")]
    [FieldOffset(Offset = "0x38")]
    public string Aggressor;

    [Token(Token = "0x4004CD1")]
    [FieldOffset(Offset = "0x40")]
    public string Victim;

    [Token(Token = "0x4004CD2")]
    [FieldOffset(Offset = "0x48")]
    public float Dist;

    [Token(Token = "0x4004CD3")]
    [FieldOffset(Offset = "0x4C")]
    public ESkirmishLogType LogType;

    [Token(Token = "0x4004CD4")]
    [FieldOffset(Offset = "0x50")]
    public string Part;

    [Token(Token = "0x4004CD5")]
    [FieldOffset(Offset = "0x58")]
    public string Ricochet;

    [Token(Token = "0x4004CD6")]
    [FieldOffset(Offset = "0x60")]
    public string Penetrate;

    [Token(Token = "0x600594A")]
    [Address(RVA = "0x1F3A6A0", Offset = "0x1F390A0", VA = "0x181F3A6A0")]
    public void Init(
        Vector3 from,
        Vector3 to,
        string aggressor,
        string victim,
        ESkirmishLogType logType,
        string part,
        string isRicochet,
        string isPenetrate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600594A token=0x600594A RVA=0x1F3A6A0");
    }

    [Token(Token = "0x600594B")]
    [Address(RVA = "0x1F3AC70", Offset = "0x1F39670", VA = "0x181F3AC70")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600594B token=0x600594B RVA=0x1F3AC70");
    }

    [Token(Token = "0x600594C")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public SkirmishResultDebug()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600594C token=0x600594C RVA=0x6C3700");
    }
}
