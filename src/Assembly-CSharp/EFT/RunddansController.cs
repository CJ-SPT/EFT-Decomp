// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Interactive;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JsonType;
using Unity.Mathematics;

namespace EFT;

[Token(Token = "0x2001D29")]
public abstract class RunddansController : EventObjectController, IDisposable
{
    [Token(Token = "0x400AB2A")]
    [FieldOffset(Offset = "0x10")]
    public readonly Dictionary<int, EventObject> Objects;

    [Token(Token = "0x400AB2B")]
    [FieldOffset(Offset = "0x18")]
    protected readonly FlameDamageTrigger[] Flames;

    [Token(Token = "0x400AB2C")]
    [FieldOffset(Offset = "0x20")]
    protected readonly RunddansGlobalSettings settings;

    [Token(Token = "0x400AB2D")]
    [FieldOffset(Offset = "0x28")]
    protected readonly LocationSettings.Location location;

    [Token(Token = "0x400AB2E")]
    [FieldOffset(Offset = "0x30")]
    protected Unity.Mathematics.Random Random;

    [Token(Token = "0x400AB2F")]
    protected const string FROZEN_BUFF = "Buffs_Frostbite";

    [Token(Token = "0x400AB30")]
    [FieldOffset(Offset = "0x38")]
    protected readonly CancellationTokenSource _cts;

    [Token(Token = "0x17001CB1")]
    public float InteractionDistanceSqr
    {
        [Token(Token = "0x600C022")]
        [Address(RVA = "0x958F00", Offset = "0x957900", VA = "0x180958F00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C022 token=0x600C022 RVA=0x958F00"); }
    }

    [Token(Token = "0x17001CB2")]
    public float GetSecToBreak
    {
        [Token(Token = "0x600C023")]
        [Address(RVA = "0x958F30", Offset = "0x957930", VA = "0x180958F30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C023 token=0x600C023 RVA=0x958F30"); }
    }

    [Token(Token = "0x17001CB3")]
    public float GetDurability
    {
        [Token(Token = "0x600C024")]
        [Address(RVA = "0x958FA0", Offset = "0x9579A0", VA = "0x180958FA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C024 token=0x600C024 RVA=0x958FA0"); }
    }

    [Token(Token = "0x17001CB4")]
    public float GrenadeDistanceSqr
    {
        [Token(Token = "0x600C025")]
        [Address(RVA = "0x959010", Offset = "0x957A10", VA = "0x180959010")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C025 token=0x600C025 RVA=0x959010"); }
    }

    [Token(Token = "0x17001CB5")]
    public bool GetKnifeCritToBreak
    {
        [Token(Token = "0x600C026")]
        [Address(RVA = "0x959040", Offset = "0x957A40", VA = "0x180959040")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C026 token=0x600C026 RVA=0x959040"); }
    }

    [Token(Token = "0x600C01A")]
    [Address(RVA = "0x957A80", Offset = "0x956480", VA = "0x180957A80")]
    protected RunddansController(RunddansGlobalSettings settings, LocationSettings.Location location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C01A token=0x600C01A RVA=0x957A80");
    }

    [Token(Token = "0x600C01B")]
    [Address(RVA = "0x957E90", Offset = "0x956890", VA = "0x180957E90")]
    protected bool CheckBonfires(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C01B token=0x600C01B RVA=0x957E90");
    }

    [Token(Token = "0x600C01C")]
    [Address(RVA = "0x958070", Offset = "0x956A70", VA = "0x180958070")]
    public static void ToggleEventEnvironment(bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C01C token=0x600C01C RVA=0x958070");
    }

    [Token(Token = "0x600C01D")]
    [Address(RVA = "0x9582A0", Offset = "0x956CA0", VA = "0x1809582A0")]
    private static void DisableEventObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C01D token=0x600C01D RVA=0x9582A0");
    }

    [Token(Token = "0x600C01E")]
    [Address(RVA = "0x9584B0", Offset = "0x956EB0", VA = "0x1809584B0")]
    private void InitEventObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C01E token=0x600C01E RVA=0x9584B0");
    }

    [Token(Token = "0x600C01F")]
    [Address(RVA = "0x958770", Offset = "0x957170", VA = "0x180958770")]
    private void TimerSubscription(bool flag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C01F token=0x600C01F RVA=0x958770");
    }

    [Token(Token = "0x600C020")]
    [Address(RVA = "0x958B90", Offset = "0x957590", VA = "0x180958B90")]
    protected void HandleEventObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C020 token=0x600C020 RVA=0x958B90");
    }

    [Token(Token = "0x600C021")]
    [Address(RVA = "0x958E40", Offset = "0x957840", VA = "0x180958E40", Slot = "7")]
    protected virtual void OnTriggerStateChanged(EventObject.EState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C021 token=0x600C021 RVA=0x958E40");
    }

    [Token(Token = "0x600C027")]
    public bool IsValid<T>(Player player, out T transitController, out Transit info)
        where T : TransitController
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C027 token=0x600C027 RVA=unavailable");
    }

    [Token(Token = "0x600C028")]
    [Address(RVA = "0x9590A0", Offset = "0x957AA0", VA = "0x1809590A0")]
    protected void SetState(int objectId, EventObject.EState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C028 token=0x600C028 RVA=0x9590A0");
    }

    [Token(Token = "0x600C029")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public override void InteractWithEventObject(Player player, InteractWithEventObjectPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C029 token=0x600C029 RVA=0x6C2000");
    }

    [Token(Token = "0x600C02A")]
    [Address(RVA = "0x9591F0", Offset = "0x957BF0", VA = "0x1809591F0", Slot = "4")]
    public override InteractWithEventObjectPacket GetInteractPacket(int objectId, EventObject.EInteraction interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C02A token=0x600C02A RVA=0x9591F0");
    }

    [Token(Token = "0x600C02B")]
    [Address(RVA = "0x959210", Offset = "0x957C10", VA = "0x180959210")]
    protected bool TryGetConsumableItem(Player player, out Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C02B token=0x600C02B RVA=0x959210");
    }

    [Token(Token = "0x600C02C")]
    [Address(RVA = "0x9593E0", Offset = "0x957DE0", VA = "0x1809593E0")]
    public bool TryGetAirplaneId(out int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C02C token=0x600C02C RVA=0x9593E0");
    }

    [Token(Token = "0x600C02D")]
    [Address(RVA = "0x959470", Offset = "0x957E70", VA = "0x180959470")]
    public bool IsNonExitLocation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C02D token=0x600C02D RVA=0x959470");
    }

    [Token(Token = "0x600C02E")]
    public static bool Exist<T>(out T runddansController)
        where T : RunddansController
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C02E token=0x600C02E RVA=unavailable");
    }

    [Token(Token = "0x600C02F")]
    [Address(RVA = "0x9594E0", Offset = "0x957EE0", VA = "0x1809594E0", Slot = "8")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C02F token=0x600C02F RVA=0x9594E0");
    }

    [Token(Token = "0x600C030")]
    [Address(RVA = "0x959840", Offset = "0x958240", VA = "0x180959840")]
    [CompilerGenerated]
    private bool _003CTryGetConsumableItem_003Eb__29_0(Item i)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C030 token=0x600C030 RVA=0x959840");
    }
}
