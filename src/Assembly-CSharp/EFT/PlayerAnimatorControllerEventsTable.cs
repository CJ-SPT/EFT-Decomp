// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using AnimationEventSystem;
using EFT.ZombieEventsConsumers;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001BB5")]
public class PlayerAnimatorControllerEventsTable : IPlayerAnimatorEvents
{
    [Token(Token = "0x400A194")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<IPlayerEventsConsumer> _playerEventsConsumers;

    [Token(Token = "0x400A195")]
    [FieldOffset(Offset = "0x18")]
    private readonly VaultSoundsEventConsumer _vaultingSoundsEventsConsumer;

    [Token(Token = "0x400A196")]
    [FieldOffset(Offset = "0x20")]
    private readonly SprintVaultSoundEventConsumer _sprintVaultSoundsEventsConsumer;

    [Token(Token = "0x400A197")]
    [FieldOffset(Offset = "0x28")]
    private readonly ClimbSoundsEventConsumer _climbSoundsEventsConsumer;

    [Token(Token = "0x400A198")]
    [FieldOffset(Offset = "0x30")]
    private readonly DropBackpackEventConsumer _dropBackpackEventsConsumer;

    [Token(Token = "0x400A199")]
    [FieldOffset(Offset = "0x38")]
    private readonly BipodToggleEvents _bipodToggleEventsConsumer;

    [Token(Token = "0x400A19A")]
    [FieldOffset(Offset = "0x40")]
    private readonly ZombieFireBulletEventConsumer _zombieFireBulletEventConsumer;

    [Token(Token = "0x400A19B")]
    [FieldOffset(Offset = "0x48")]
    private readonly ZombieFireEndEventConsumer _zombieFireEndEventConsumer;

    [Token(Token = "0x400A19C")]
    [FieldOffset(Offset = "0x50")]
    private readonly LeftHandInteractionsEventConsumer _leftHandInteractionsEventConsumer;

    [Token(Token = "0x400A19D")]
    [FieldOffset(Offset = "0x58")]
    private readonly IntroActionsEventConsumer _introActionsEventConsumer;

    [Token(Token = "0x17001B35")]
    public IVaultingSoundsEvents VaultingSoundsEvents
    {
        [Token(Token = "0x600B5E8")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5E8 token=0x600B5E8 RVA=0x765DD0"); }
    }

    [Token(Token = "0x17001B36")]
    public IVaultingSoundsEvents SprintVaultSoundsEvents
    {
        [Token(Token = "0x600B5E9")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5E9 token=0x600B5E9 RVA=0x710A10"); }
    }

    [Token(Token = "0x17001B37")]
    public IVaultingSoundsEvents ClimbSoundsEvents
    {
        [Token(Token = "0x600B5EA")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5EA token=0x600B5EA RVA=0x7246A0"); }
    }

    [Token(Token = "0x17001B38")]
    public IDropBackPackEvents DropBackpackEvents
    {
        [Token(Token = "0x600B5EB")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5EB token=0x600B5EB RVA=0x78C440"); }
    }

    [Token(Token = "0x17001B39")]
    public IBipodToggleEvents BipodToggleEvents
    {
        [Token(Token = "0x600B5EC")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5EC token=0x600B5EC RVA=0x72C150"); }
    }

    [Token(Token = "0x17001B3A")]
    public IZombieFireBulletEvents ZombieFireBulletEvents
    {
        [Token(Token = "0x600B5ED")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5ED token=0x600B5ED RVA=0x7397A0"); }
    }

    [Token(Token = "0x17001B3B")]
    public IZombieFireEndEvents ZombieFireEndEvents
    {
        [Token(Token = "0x600B5EE")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5EE token=0x600B5EE RVA=0x718780"); }
    }

    [Token(Token = "0x17001B3C")]
    public ILeftHandInteractionEvents LeftHandInteractionEvents
    {
        [Token(Token = "0x600B5EF")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5EF token=0x600B5EF RVA=0x7226E0"); }
    }

    [Token(Token = "0x17001B3D")]
    public IIntroActionsEvents IntroActionsEvents
    {
        [Token(Token = "0x600B5F0")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5F0 token=0x600B5F0 RVA=0x722750"); }
    }

    [Token(Token = "0x600B5F1")]
    [Address(RVA = "0x898E60", Offset = "0x897860", VA = "0x180898E60")]
    public PlayerAnimatorControllerEventsTable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5F1 token=0x600B5F1 RVA=0x898E60");
    }

    [Token(Token = "0x600B5F2")]
    [Address(RVA = "0x8998D0", Offset = "0x8982D0", VA = "0x1808998D0")]
    public void DispatchEvents(int functionNameHash, AnimationEventParameter parameter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5F2 token=0x600B5F2 RVA=0x8998D0");
    }
}
