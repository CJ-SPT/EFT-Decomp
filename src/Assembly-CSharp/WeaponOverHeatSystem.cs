// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200091B")]
[DefaultExecutionOrder(100)]
public class WeaponOverHeatSystem : ComponentSystem<WeaponPrefab, WeaponOverHeatSystem>
{
    [Token(Token = "0x400352E")]
    [FieldOffset(Offset = "0x30")]
    private Vector3 _cameraPosition;

    [Token(Token = "0x17000A36")]
    protected override bool HasUpdate
    {
        [Token(Token = "0x6004160")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "6")]
        get
        {
            // Reimplemented token=0x06004160 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17000A37")]
    protected override bool HasLateUpdate
    {
        [Token(Token = "0x6004161")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
        get
        {
            // Reimplemented token=0x06004161 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6004162")]
    [Address(RVA = "0x1D4FD20", Offset = "0x1D4E720", VA = "0x181D4FD20", Slot = "11")]
    protected override void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004162 token=0x6004162 RVA=0x1D4FD20");
    }

    [Token(Token = "0x6004163")]
    [Address(RVA = "0x1D4FF10", Offset = "0x1D4E910", VA = "0x181D4FF10", Slot = "12")]
    protected override void UpdateComponent(WeaponPrefab component)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004163 token=0x6004163 RVA=0x1D4FF10");
    }

    [Token(Token = "0x6004164")]
    [Address(RVA = "0x1D4FF30", Offset = "0x1D4E930", VA = "0x181D4FF30", Slot = "13")]
    protected override void LateUpdateComponent(WeaponPrefab component)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004164 token=0x6004164 RVA=0x1D4FF30");
    }

    [Token(Token = "0x6004165")]
    [Address(RVA = "0x1D50150", Offset = "0x1D4EB50", VA = "0x181D50150")]
    public WeaponOverHeatSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004165 token=0x6004165 RVA=0x1D50150");
    }
}
