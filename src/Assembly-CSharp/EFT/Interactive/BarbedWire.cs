// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x200352B")]
public class BarbedWire : DamageTrigger
{
    [Token(Token = "0x4011015")]
    private const float _speedLimitPenalty = 0.15f;

    [Token(Token = "0x4011016")]
    private const float _soundMinInterval = 0.5f;

    [Token(Token = "0x4011017")]
    [FieldOffset(Offset = "0x58")]
    private float _lastSoundTime;

    [Token(Token = "0x4011018")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private SoundBank _soundBank;

    [Token(Token = "0x4011019")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x17003523")]
    protected override bool IsStatic
    {
        [Token(Token = "0x60145CB")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "11")]
        get
        {
            // Reimplemented token=0x060145CB nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17003524")]
    public override string Description
    {
        [Token(Token = "0x60145CC")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060145CC nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x60145CD")]
    [Address(RVA = "0x1368FE0", Offset = "0x13679E0", VA = "0x181368FE0", Slot = "12")]
    protected override void ProceedDamage(IObserverToPlayerBridge player, BodyPartCollider bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145CD token=0x60145CD RVA=0x1368FE0");
    }

    [Token(Token = "0x60145CE")]
    [Address(RVA = "0x1369320", Offset = "0x1367D20", VA = "0x181369320", Slot = "13")]
    protected override void AddPenalty(IObserverToPlayerBridge player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145CE token=0x60145CE RVA=0x1369320");
    }

    [Token(Token = "0x60145CF")]
    [Address(RVA = "0x13694D0", Offset = "0x1367ED0", VA = "0x1813694D0", Slot = "14")]
    protected override void RemovePenalty(IObserverToPlayerBridge player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145CF token=0x60145CF RVA=0x13694D0");
    }

    [Token(Token = "0x60145D0")]
    [Address(RVA = "0x1369670", Offset = "0x1368070", VA = "0x181369670", Slot = "15")]
    protected override void PlaySound(Collider playerCollider, bool useOcclusion = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145D0 token=0x60145D0 RVA=0x1369670");
    }

    [Token(Token = "0x60145D1")]
    [Address(RVA = "0x1369E00", Offset = "0x1368800", VA = "0x181369E00")]
    public BarbedWire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145D1 token=0x60145D1 RVA=0x1369E00");
    }
}
