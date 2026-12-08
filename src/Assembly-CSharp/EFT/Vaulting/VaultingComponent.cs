// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Vaulting.Controllers;
using EFT.Vaulting.Models;
using EFT.Vaulting.Views;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting;

[Token(Token = "0x2002853")]
public class VaultingComponent : IVaultingComponent, IVaultingComponentDebug, IVaultingParameters
{
    [Token(Token = "0x400E139")]
    [FieldOffset(Offset = "0x10")]
    private readonly IVaultingContext _vaultingContext;

    [Token(Token = "0x400E13A")]
    [FieldOffset(Offset = "0x18")]
    private readonly IVaultingSettings _vaultingSettings;

    [Token(Token = "0x400E13B")]
    [FieldOffset(Offset = "0x20")]
    private VaultingView _view;

    [Token(Token = "0x400E13C")]
    [FieldOffset(Offset = "0x28")]
    private VaultingModel _model;

    [Token(Token = "0x400E13D")]
    [FieldOffset(Offset = "0x30")]
    private VaultingController _controller;

    [Token(Token = "0x400E13E")]
    [FieldOffset(Offset = "0x38")]
    private readonly Func<bool> _isAutoVaultingSettingEnable;

    [Token(Token = "0x400E13F")]
    [FieldOffset(Offset = "0x40")]
    private readonly Func<bool> _canVaultByStaminaGetter;

    [Token(Token = "0x400E140")]
    [FieldOffset(Offset = "0x48")]
    private readonly Func<bool> _canClimbByStaminaGetter;

    [Token(Token = "0x17002555")]
    public IVaultingModelDebug VaultingModelDebug
    {
        [Token(Token = "0x600FC29")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC29 token=0x600FC29 RVA=0x7246A0"); }
    }

    [Token(Token = "0x17002556")]
    public VaultingController VaultingController
    {
        [Token(Token = "0x600FC2A")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "10")]
        get
        {
            // Reimplemented token=0x0600FC2A nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._controller;
        }
    }

    [Token(Token = "0x17002557")]
    public float VaultingLength
    {
        [Token(Token = "0x600FC2B")]
        [Address(RVA = "0xE93490", Offset = "0xE91E90", VA = "0x180E93490", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC2B token=0x600FC2B RVA=0xE93490"); }
    }

    [Token(Token = "0x17002558")]
    public float VaultingHeight
    {
        [Token(Token = "0x600FC2C")]
        [Address(RVA = "0xE934F0", Offset = "0xE91EF0", VA = "0x180E934F0", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC2C token=0x600FC2C RVA=0xE934F0"); }
    }

    [Token(Token = "0x17002559")]
    public float BehindObstacleRatio
    {
        [Token(Token = "0x600FC2D")]
        [Address(RVA = "0xE93550", Offset = "0xE91F50", VA = "0x180E93550", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC2D token=0x600FC2D RVA=0xE93550"); }
    }

    [Token(Token = "0x1700255A")]
    public float AbsoluteForwardVelocity
    {
        [Token(Token = "0x600FC2E")]
        [Address(RVA = "0xE935B0", Offset = "0xE91FB0", VA = "0x180E935B0", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC2E token=0x600FC2E RVA=0xE935B0"); }
    }

    [Token(Token = "0x1700255B")]
    public Vector3 MaxWeightPointPosition
    {
        [Token(Token = "0x600FC2F")]
        [Address(RVA = "0xE93610", Offset = "0xE92010", VA = "0x180E93610", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC2F token=0x600FC2F RVA=0xE93610"); }
    }

    [Token(Token = "0x600FC30")]
    [Address(RVA = "0xE93690", Offset = "0xE92090", VA = "0x180E93690")]
    public VaultingComponent(IVaultingContext movementContext, IVaultingSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC30 token=0x600FC30 RVA=0xE93690");
    }

    [Token(Token = "0x600FC31")]
    [Address(RVA = "0xE93770", Offset = "0xE92170", VA = "0x180E93770")]
    public VaultingComponent(
        IVaultingContext movementContext,
        IVaultingSettings settings,
        Func<bool> isAutoVaultingSettingEnable,
        Func<bool> canVaultByStaminaGetter,
        Func<bool> canClimbByStaminaGetter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC31 token=0x600FC31 RVA=0xE93770");
    }

    [Token(Token = "0x600FC32")]
    [Address(RVA = "0xE93940", Offset = "0xE92340", VA = "0x180E93940", Slot = "4")]
    public void DoVaultingTick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC32 token=0x600FC32 RVA=0xE93940");
    }

    [Token(Token = "0x600FC33")]
    [Address(RVA = "0xE93A20", Offset = "0xE92420", VA = "0x180E93A20", Slot = "5")]
    public bool TryVaulting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC33 token=0x600FC33 RVA=0xE93A20");
    }

    [Token(Token = "0x600FC34")]
    [Address(RVA = "0xE93A70", Offset = "0xE92470", VA = "0x180E93A70")]
    private void TryDoAutomaticVaulting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC34 token=0x600FC34 RVA=0xE93A70");
    }

    [Token(Token = "0x600FC35")]
    [Address(RVA = "0xE93AA0", Offset = "0xE924A0", VA = "0x180E93AA0")]
    private void InitializeModel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC35 token=0x600FC35 RVA=0xE93AA0");
    }

    [Token(Token = "0x600FC36")]
    [Address(RVA = "0xE93B70", Offset = "0xE92570", VA = "0x180E93B70")]
    private void InitializeController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC36 token=0x600FC36 RVA=0xE93B70");
    }

    [Token(Token = "0x600FC37")]
    [Address(RVA = "0xE93CE0", Offset = "0xE926E0", VA = "0x180E93CE0")]
    private void Tick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC37 token=0x600FC37 RVA=0xE93CE0");
    }

    [Token(Token = "0x600FC38")]
    [Address(RVA = "0xE93DC0", Offset = "0xE927C0", VA = "0x180E93DC0")]
    private bool CanVaulting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC38 token=0x600FC38 RVA=0xE93DC0");
    }

    [Token(Token = "0x600FC39")]
    [Address(RVA = "0xE93F00", Offset = "0xE92900", VA = "0x180E93F00")]
    private void SetParametersInAnimator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC39 token=0x600FC39 RVA=0xE93F00");
    }

    [Token(Token = "0x600FC3A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void SetGlobalParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC3A token=0x600FC3A RVA=0x6C2000");
    }

    [Token(Token = "0x600FC3B")]
    [Address(RVA = "0xE940C0", Offset = "0xE92AC0", VA = "0x180E940C0")]
    public bool IsVaulting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC3B token=0x600FC3B RVA=0xE940C0");
    }

    [Token(Token = "0x600FC3C")]
    [Address(RVA = "0xE94110", Offset = "0xE92B10", VA = "0x180E94110", Slot = "11")]
    public void SetCurrentMove(Vector3? motion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC3C token=0x600FC3C RVA=0xE94110");
    }

    [Token(Token = "0x600FC3D")]
    [Address(RVA = "0xE942A0", Offset = "0xE92CA0", VA = "0x180E942A0")]
    private bool DoVaultingByStrategy(EVaultingStrategy strategy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC3D token=0x600FC3D RVA=0xE942A0");
    }

    [Token(Token = "0x600FC3E")]
    [Address(RVA = "0xE94340", Offset = "0xE92D40", VA = "0x180E94340", Slot = "17")]
    public EVaultingStrategy GetVaultingStrategy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC3E token=0x600FC3E RVA=0xE94340");
    }

    [Token(Token = "0x600FC3F")]
    [Address(RVA = "0xE945F0", Offset = "0xE92FF0", VA = "0x180E945F0", Slot = "18")]
    public EVaultingStrategy GetAutoVaultingStrategy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC3F token=0x600FC3F RVA=0xE945F0");
    }

    [Token(Token = "0x600FC40")]
    [Address(RVA = "0xE94880", Offset = "0xE93280", VA = "0x180E94880", Slot = "6")]
    public bool CanDamageLegs(EVaultingStrategy strategy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC40 token=0x600FC40 RVA=0xE94880");
    }

    [Token(Token = "0x600FC41")]
    [Address(RVA = "0xE94A60", Offset = "0xE93460", VA = "0x180E94A60", Slot = "7")]
    public bool CanDamageLeftHand(EVaultingStrategy strategy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC41 token=0x600FC41 RVA=0xE94A60");
    }

    [Token(Token = "0x600FC42")]
    [Address(RVA = "0xE94C40", Offset = "0xE93640", VA = "0x180E94C40", Slot = "8")]
    public bool CanDamageRightHand(EVaultingStrategy strategy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC42 token=0x600FC42 RVA=0xE94C40");
    }
}
