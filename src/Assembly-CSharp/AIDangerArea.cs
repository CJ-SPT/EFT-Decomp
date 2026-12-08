// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000280")]
public class AIDangerArea
{
    [Token(Token = "0x4000CEA")]
    [FieldOffset(Offset = "0x10")]
    public Vector3 Point;

    [Token(Token = "0x4000CEB")]
    [FieldOffset(Offset = "0x1C")]
    public float Rad;

    [Token(Token = "0x4000CEC")]
    [FieldOffset(Offset = "0x20")]
    public float Period;

    [Token(Token = "0x4000CED")]
    [FieldOffset(Offset = "0x24")]
    public float EndTime;

    [Token(Token = "0x4000CEE")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private bool IsAssaultIsReady__BackingField;

    [Token(Token = "0x4000CEF")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private readonly float SRad__BackingField;

    [Token(Token = "0x4000CF0")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly int Id__BackingField;

    [Token(Token = "0x4000CF1")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private readonly bool IsActive__BackingField;

    [Token(Token = "0x170003C4")]
    public bool IsAssaultIsReady
    {
        [Token(Token = "0x6000E7C")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000E7C nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsAssaultIsReady__BackingField;
        }
        [Token(Token = "0x6000E7D")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000E7D nativeRVA=0x90B200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsAssaultIsReady__BackingField = value;
        }
    }

    [Token(Token = "0x170003C5")]
    public float SRad
    {
        [Token(Token = "0x6000E7E")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000E7E nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SRad__BackingField;
        }
    }

    [Token(Token = "0x170003C6")]
    public int Id
    {
        [Token(Token = "0x6000E7F")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000E7F nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id__BackingField;
        }
    }

    [Token(Token = "0x170003C7")]
    public bool IsActive
    {
        [Token(Token = "0x6000E80")]
        [Address(RVA = "0xA1E640", Offset = "0xA1D040", VA = "0x180A1E640")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000E80 nativeRVA=0xA1E640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsActive__BackingField;
        }
    }

    [Token(Token = "0x6000E81")]
    [Address(RVA = "0x2169BC0", Offset = "0x21685C0", VA = "0x182169BC0")]
    public AIDangerArea(Vector3 point, float rad, float period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E81 token=0x6000E81 RVA=0x2169BC0");
    }

    [Token(Token = "0x6000E82")]
    [Address(RVA = "0x2169E00", Offset = "0x2168800", VA = "0x182169E00")]
    public bool IsPointInside(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E82 token=0x6000E82 RVA=0x2169E00");
    }

    [Token(Token = "0x6000E83")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void Complete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E83 token=0x6000E83 RVA=0x6C2000");
    }

    [Token(Token = "0x6000E84")]
    [Address(RVA = "0x2169E50", Offset = "0x2168850", VA = "0x182169E50")]
    public void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E84 token=0x6000E84 RVA=0x2169E50");
    }
}
