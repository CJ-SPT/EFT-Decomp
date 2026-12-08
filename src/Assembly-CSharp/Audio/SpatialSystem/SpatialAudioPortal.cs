// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.Ballistics;
using EFT.GlobalEvents;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Serializable]
[Token(Token = "0x2001198")]
[RequireComponent(typeof(BoxCollider))]
public class SpatialAudioPortal : BaseSpatialAudioPortal, IIdentifiable
{
    [Token(Token = "0x4006C14")]
    [FieldOffset(Offset = "0x88")]
    public string DoorID;

    [Token(Token = "0x4006C15")]
    [FieldOffset(Offset = "0x90")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x4006C16")]
    [FieldOffset(Offset = "0x98")]
    private List<string> _ids;

    [Token(Token = "0x170011D3")]
    public IReadOnlyCollection<string> Ids
    {
        [Token(Token = "0x60074C8")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074C8 token=0x60074C8 RVA=0x702D40"); }
    }

    [Token(Token = "0x60074C9")]
    [Address(RVA = "0x220EF10", Offset = "0x220D910", VA = "0x18220EF10", Slot = "7")]
    protected override void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074C9 token=0x60074C9 RVA=0x220EF10");
    }

    [Token(Token = "0x60074CA")]
    [Address(RVA = "0x220F090", Offset = "0x220DA90", VA = "0x18220F090", Slot = "8")]
    protected override void OnAwake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074CA token=0x60074CA RVA=0x220F090");
    }

    [Token(Token = "0x60074CB")]
    [Address(RVA = "0x220F140", Offset = "0x220DB40", VA = "0x18220F140", Slot = "6")]
    public override void Sync(GameWorld gameWorld)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074CB token=0x60074CB RVA=0x220F140");
    }

    [Token(Token = "0x60074CC")]
    [Address(RVA = "0x220F2F0", Offset = "0x220DCF0", VA = "0x18220F2F0")]
    private void SyncOpeningState(GameWorld gameWorld)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074CC token=0x60074CC RVA=0x220F2F0");
    }

    [Token(Token = "0x60074CD")]
    [Address(RVA = "0x220F480", Offset = "0x220DE80", VA = "0x18220F480")]
    private void SyncWindowState(GameWorld gameWorld)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074CD token=0x60074CD RVA=0x220F480");
    }

    [Token(Token = "0x60074CE")]
    [Address(RVA = "0x220F640", Offset = "0x220E040", VA = "0x18220F640")]
    private void OnDoorInteracted(InteractiveObjectInteractionResultEvent resultEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074CE token=0x60074CE RVA=0x220F640");
    }

    [Token(Token = "0x60074CF")]
    [Address(RVA = "0x220F730", Offset = "0x220E130", VA = "0x18220F730")]
    private void OnHitWindow(WindowBreaker breaker, DamageInfo info, WindowBreakingConfig.Crack crack, float damage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074CF token=0x60074CF RVA=0x220F730");
    }

    [Token(Token = "0x60074D0")]
    [Address(RVA = "0x220F8E0", Offset = "0x220E2E0", VA = "0x18220F8E0", Slot = "9")]
    protected override void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074D0 token=0x60074D0 RVA=0x220F8E0");
    }

    [Token(Token = "0x60074D1")]
    [Address(RVA = "0x220F9F0", Offset = "0x220E3F0", VA = "0x18220F9F0")]
    public SpatialAudioPortal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074D1 token=0x60074D1 RVA=0x220F9F0");
    }
}
