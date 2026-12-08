// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

namespace EFT.Interactive;

[Serializable]
[Token(Token = "0x20034F1")]
public class ExitTriggerSettings
{
    [Token(Token = "0x4010F37")]
    [FieldOffset(Offset = "0x10")]
    public string Id;

    [Token(Token = "0x4010F38")]
    [FieldOffset(Offset = "0x18")]
    public string Name;

    [Token(Token = "0x4010F39")]
    [FieldOffset(Offset = "0x20")]
    public EExfiltrationType ExfiltrationType;

    [Token(Token = "0x4010F3A")]
    [FieldOffset(Offset = "0x24")]
    public float ExfiltrationTime;

    [Token(Token = "0x4010F3B")]
    [FieldOffset(Offset = "0x28")]
    public int PlayersCount;

    [Token(Token = "0x4010F3C")]
    [FieldOffset(Offset = "0x2C")]
    [Header("Presence settings")]
    public float Chance;

    [Token(Token = "0x4010F3D")]
    [FieldOffset(Offset = "0x30")]
    public float MinTime;

    [Token(Token = "0x4010F3E")]
    [FieldOffset(Offset = "0x34")]
    public float MaxTime;

    [Token(Token = "0x4010F3F")]
    [FieldOffset(Offset = "0x38")]
    public int StartTime;

    [Token(Token = "0x4010F40")]
    [FieldOffset(Offset = "0x40")]
    public string EntryPoints;

    [Token(Token = "0x4010F41")]
    [FieldOffset(Offset = "0x48")]
    public bool EventAvailable;

    [Token(Token = "0x60144A5")]
    [Address(RVA = "0x1350280", Offset = "0x134EC80", VA = "0x181350280")]
    public void Load(BackendExitTriggerSettings settings, ExfiltrationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144A5 token=0x60144A5 RVA=0x1350280");
    }

    [Token(Token = "0x60144A6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ExitTriggerSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144A6 token=0x60144A6 RVA=0x6C2000");
    }
}
