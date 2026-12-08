// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.GlobalEvents;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002B16")]
public class ObserverPlayerCulling : BasePlayerCulling
{
    [Token(Token = "0x400EF03")]
    private const float ACTIVATION_FALLBACK_DELAY = 30f;

    [Token(Token = "0x400EF04")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private ObservedPlayerView _view;

    [Token(Token = "0x400EF05")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private ObservedPlayerHandsController _handsController;

    [Token(Token = "0x400EF06")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private Action _unsubscribeFromEvent;

    [Token(Token = "0x400EF07")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private int _lastStateAnimatorIndex;

    [Token(Token = "0x400EF08")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private AnimationStateHashDictionary _animationStateHashDictionary;

    [Token(Token = "0x400EF09")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private bool _awaitActivation;

    [Token(Token = "0x400EF0A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x59")]
    private EPlayerState? _awaitState;

    [Token(Token = "0x400EF0B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    private float _awaitActivationRaidStartedTime;

    [Token(Token = "0x6010E68")]
    [Address(RVA = "0xFDEA40", Offset = "0xFDD440", VA = "0x180FDEA40")]
    public ObserverPlayerCulling(ObservedPlayerView view, AnimationStateHashDictionary animationStateHashDictionary)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E68 token=0x6010E68 RVA=0xFDEA40");
    }

    [Token(Token = "0x6010E69")]
    [Address(RVA = "0xFDEB20", Offset = "0xFDD520", VA = "0x180FDEB20", Slot = "5")]
    public override bool SetMode(EMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E69 token=0x6010E69 RVA=0xFDEB20");
    }

    [Token(Token = "0x6010E6A")]
    [Address(RVA = "0xFDEC50", Offset = "0xFDD650", VA = "0x180FDEC50")]
    public void Initialize(ObservedPlayerHandsController handsController, PlayerBones playerBones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E6A token=0x6010E6A RVA=0xFDEC50");
    }

    [Token(Token = "0x6010E6B")]
    [Address(RVA = "0xFDEF70", Offset = "0xFDD970", VA = "0x180FDEF70")]
    public void HideUntilActivated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E6B token=0x6010E6B RVA=0xFDEF70");
    }

    [Token(Token = "0x6010E6C")]
    [Address(RVA = "0xFDEF90", Offset = "0xFDD990", VA = "0x180FDEF90")]
    private void Activate([Optional] string fallbackReason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E6C token=0x6010E6C RVA=0xFDEF90");
    }

    [Token(Token = "0x6010E6D")]
    [Address(RVA = "0xFDEFC0", Offset = "0xFDD9C0", VA = "0x180FDEFC0")]
    private void UpdateActivationFallback(EPlayerState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E6D token=0x6010E6D RVA=0xFDEFC0");
    }

    [Token(Token = "0x6010E6E")]
    [Address(RVA = "0xFDF0E0", Offset = "0xFDDAE0", VA = "0x180FDF0E0")]
    private void OnWeaponChanged((Item item, WeaponPrefab weapon) prev, (Item item, WeaponPrefab weapon) next)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E6E token=0x6010E6E RVA=0xFDF0E0");
    }

    [Token(Token = "0x6010E6F")]
    [Address(RVA = "0xFDF580", Offset = "0xFDDF80", VA = "0x180FDF580", Slot = "6")]
    protected override void ApplyVisibleState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E6F token=0x6010E6F RVA=0xFDF580");
    }

    [Token(Token = "0x6010E70")]
    [Address(RVA = "0xFDFB30", Offset = "0xFDE530", VA = "0x180FDFB30")]
    private void SafeSetForceRenderingOffState(List<Renderer> renderers, int index, bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E70 token=0x6010E70 RVA=0xFDFB30");
    }

    [Token(Token = "0x6010E71")]
    [Address(RVA = "0xFDFE00", Offset = "0xFDE800", VA = "0x180FDFE00")]
    private void SyncBodyAnimator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E71 token=0x6010E71 RVA=0xFDFE00");
    }

    [Token(Token = "0x6010E72")]
    [Address(RVA = "0xFDFEE0", Offset = "0xFDE8E0", VA = "0x180FDFEE0")]
    public void Apply(ObservedPlayerMovementModel model)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E72 token=0x6010E72 RVA=0xFDFEE0");
    }

    [Token(Token = "0x6010E73")]
    [Address(RVA = "0xFE0030", Offset = "0xFDEA30", VA = "0x180FE0030")]
    private void ResetWeaponAnimatorToIdle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E73 token=0x6010E73 RVA=0xFE0030");
    }

    [Token(Token = "0x6010E74")]
    [Address(RVA = "0xFE00D0", Offset = "0xFDEAD0", VA = "0x180FE00D0")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E74 token=0x6010E74 RVA=0xFE00D0");
    }

    [Token(Token = "0x6010E75")]
    [Address(RVA = "0xFE00F0", Offset = "0xFDEAF0", VA = "0x180FE00F0", Slot = "7")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E75 token=0x6010E75 RVA=0xFE00F0");
    }

    [Token(Token = "0x6010E76")]
    [Address(RVA = "0xFE01B0", Offset = "0xFDEBB0", VA = "0x180FE01B0")]
    [CompilerGenerated]
    private void _003CInitialize_003Eb__11_0(ObservedPlayerChangedEquipEvent raisedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E76 token=0x6010E76 RVA=0xFE01B0");
    }

    [Token(Token = "0x6010E77")]
    [Address(RVA = "0xFE0230", Offset = "0xFDEC30", VA = "0x180FE0230")]
    [CompilerGenerated]
    private void _003CInitialize_003Eb__11_1(TurnAutoCullingOnSpawnedObserverPlayerEvent raisedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E77 token=0x6010E77 RVA=0xFE0230");
    }
}
