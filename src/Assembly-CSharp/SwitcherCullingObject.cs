// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000EDE")]
[ExecuteInEditMode]
public class SwitcherCullingObject : DisablerCullingObject
{
    [Token(Token = "0x4005C4E")]
    [FieldOffset(Offset = "0xF8")]
    [Header("Синяя стрелка (ось Z) коллайдеров должна указывать на вход в помещение")]
    [Header("Первая проверка делается по радиусу, дальше по коллайдерам")]
    [SerializeField]
    private float _firstCheckRadius;

    [Token(Token = "0x4005C4F")]
    [FieldOffset(Offset = "0xFC")]
    private bool _isFirstCheck;

    [Token(Token = "0x4005C50")]
    [FieldOffset(Offset = "0x100")]
    private ColliderReporter _enteredSwitcher;

    [Token(Token = "0x4005C51")]
    [FieldOffset(Offset = "0x108")]
    private Vector3 _enterPoint;

    [Token(Token = "0x4005C52")]
    [FieldOffset(Offset = "0x114")]
    private bool _hasEntered;

    [Token(Token = "0x17000F99")]
    public override bool HasEntered
    {
        [Token(Token = "0x600651E")]
        [Address(RVA = "0x208BFA0", Offset = "0x208A9A0", VA = "0x18208BFA0", Slot = "9")]
        get
        {
            // Reimplemented token=0x0600651E nativeRVA=0x208BFA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._hasEntered;
        }
    }

    [Token(Token = "0x600651F")]
    [Address(RVA = "0x208BFB0", Offset = "0x208A9B0", VA = "0x18208BFB0", Slot = "7")]
    public override void ManualUpdate(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600651F token=0x600651F RVA=0x208BFB0");
    }

    [Token(Token = "0x6006520")]
    [Address(RVA = "0x208C0E0", Offset = "0x208AAE0", VA = "0x18208C0E0")]
    private bool SphereCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006520 token=0x6006520 RVA=0x208C0E0");
    }

    [Token(Token = "0x6006521")]
    [Address(RVA = "0x208C4F0", Offset = "0x208AEF0", VA = "0x18208C4F0", Slot = "16")]
    protected override void OnTriggerEnterEvent(ColliderReporter colliderReporter, Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006521 token=0x6006521 RVA=0x208C4F0");
    }

    [Token(Token = "0x6006522")]
    [Address(RVA = "0x208C710", Offset = "0x208B110", VA = "0x18208C710", Slot = "15")]
    protected override void OnSpectatorTriggerStateReset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006522 token=0x6006522 RVA=0x208C710");
    }

    [Token(Token = "0x6006523")]
    [Address(RVA = "0x208C780", Offset = "0x208B180", VA = "0x18208C780", Slot = "17")]
    protected override void OnTriggerExitEvent(ColliderReporter colliderReporter, Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006523 token=0x6006523 RVA=0x208C780");
    }

    [Token(Token = "0x6006524")]
    [Address(RVA = "0x208CA60", Offset = "0x208B460", VA = "0x18208CA60")]
    private Camera GetCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006524 token=0x6006524 RVA=0x208CA60");
    }

    [Token(Token = "0x6006525")]
    [Address(RVA = "0x208CB90", Offset = "0x208B590", VA = "0x18208CB90")]
    public SwitcherCullingObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006525 token=0x6006525 RVA=0x208CB90");
    }
}
