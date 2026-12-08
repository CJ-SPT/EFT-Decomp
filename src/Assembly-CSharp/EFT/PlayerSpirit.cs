// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001C03")]
[DisallowMultipleComponent]
public class PlayerSpirit : PlayerSpiritBase
{
    [Serializable]
    [Token(Token = "0x2001C04")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400A3B2")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400A3B3")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Slot, Item> _003C_003E9__17_0;

        [Token(Token = "0x600BA36")]
        [Address(RVA = "0x8D8A80", Offset = "0x8D7480", VA = "0x1808D8A80")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA36 token=0x600BA36 RVA=0x8D8A80");
        }

        [Token(Token = "0x600BA37")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA37 token=0x600BA37 RVA=0x6C2000");
        }

        [Token(Token = "0x600BA38")]
        [Address(RVA = "0x7BF060", Offset = "0x7BDA60", VA = "0x1807BF060")]
        internal Item _003CHasActiveLightMode_003Eb__17_0(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA38 token=0x600BA38 RVA=0x7BF060");
        }
    }

    [Token(Token = "0x2001C05")]
    [CompilerGenerated]
    private sealed class _003CHideUnusedPartOnNextFrameWorker_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400A3B4")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400A3B5")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400A3B6")]
        [FieldOffset(Offset = "0x20")]
        public PlayerSpirit _003C_003E4__this;

        [Token(Token = "0x17001BFD")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600BA3C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA3C token=0x600BA3C RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001BFE")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600BA3E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA3E token=0x600BA3E RVA=0x765DD0"); }
        }

        [Token(Token = "0x600BA39")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CHideUnusedPartOnNextFrameWorker_003Ed__14(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA39 token=0x600BA39 RVA=0x6C2010");
        }

        [Token(Token = "0x600BA3A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA3A token=0x600BA3A RVA=0x6C2000");
        }

        [Token(Token = "0x600BA3B")]
        [Address(RVA = "0x8D8B20", Offset = "0x8D7520", VA = "0x1808D8B20", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA3B token=0x600BA3B RVA=0x8D8B20");
        }

        [Token(Token = "0x600BA3D")]
        [Address(RVA = "0x8D8BD0", Offset = "0x8D75D0", VA = "0x1808D8BD0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA3D token=0x600BA3D RVA=0x8D8BD0");
        }
    }

    [Token(Token = "0x400A3AD")]
    [FieldOffset(Offset = "0x128")]
    protected SpriteRenderer _spiritDebugImage;

    [Token(Token = "0x400A3AE")]
    [FieldOffset(Offset = "0x130")]
    protected readonly Vector3 _unseenPlace;

    [Token(Token = "0x400A3AF")]
    [FieldOffset(Offset = "0x140")]
    protected readonly List<string> _slotIdsWithVisibleWeapons;

    [Token(Token = "0x400A3B0")]
    [FieldOffset(Offset = "0x148")]
    private int _playerStillVisibleFrameCount;

    [Token(Token = "0x400A3B1")]
    private const int _playerStillVisibleFrameCountThreshold = 10;

    [Token(Token = "0x600BA23")]
    [Address(RVA = "0x8D6F80", Offset = "0x8D5980", VA = "0x1808D6F80", Slot = "12")]
    public override void Init(
        Player player,
        Vector3 position,
        bool isBodyAnimatorUpdating,
        CharacterControllerSpawner.Mode characterControllerMode,
        CharacterControllerSpawner.Mode disconnectedCharacterControllerMode
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA23 token=0x600BA23 RVA=0x8D6F80");
    }

    [Token(Token = "0x600BA24")]
    [Address(RVA = "0x8D6FD0", Offset = "0x8D59D0", VA = "0x1808D6FD0", Slot = "14")]
    public override void PlayerSync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA24 token=0x600BA24 RVA=0x8D6FD0");
    }

    [Token(Token = "0x600BA25")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected void InitDebugImage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA25 token=0x600BA25 RVA=0x6C2000");
    }

    [Token(Token = "0x600BA26")]
    [Address(RVA = "0x8D7100", Offset = "0x8D5B00", VA = "0x1808D7100")]
    public void ConnectToPlayerEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA26 token=0x600BA26 RVA=0x8D7100");
    }

    [Token(Token = "0x600BA27")]
    [Address(RVA = "0x8D71C0", Offset = "0x8D5BC0", VA = "0x1808D71C0")]
    public void RecheckSwitch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA27 token=0x600BA27 RVA=0x8D71C0");
    }

    [Token(Token = "0x600BA28")]
    [Address(RVA = "0x8D72D0", Offset = "0x8D5CD0", VA = "0x1808D72D0")]
    public void Switch(bool toSpirit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA28 token=0x600BA28 RVA=0x8D72D0");
    }

    [Token(Token = "0x600BA29")]
    [Address(RVA = "0x8D73E0", Offset = "0x8D5DE0", VA = "0x1808D73E0")]
    protected void TranslateStateToPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA29 token=0x600BA29 RVA=0x8D73E0");
    }

    [Token(Token = "0x600BA2A")]
    [Address(RVA = "0x8D7840", Offset = "0x8D6240", VA = "0x1808D7840")]
    protected void TranslateStateToSpirit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA2A token=0x600BA2A RVA=0x8D7840");
    }

    [Token(Token = "0x600BA2B")]
    [Address(RVA = "0x8D7B30", Offset = "0x8D6530", VA = "0x1808D7B30")]
    protected void TranslateAnimatorState(IAnimator animatorRecipient, IAnimator animatorDonor, Player.EUpdateMode updateMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA2B token=0x600BA2B RVA=0x8D7B30");
    }

    [Token(Token = "0x600BA2C")]
    [Address(RVA = "0x8D7BF0", Offset = "0x8D65F0", VA = "0x1808D7BF0")]
    protected bool CanSwitchToSpirit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA2C token=0x600BA2C RVA=0x8D7BF0");
    }

    [Token(Token = "0x600BA2D")]
    [Address(RVA = "0x8D7C10", Offset = "0x8D6610", VA = "0x1808D7C10")]
    public void HideUnusedPart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA2D token=0x600BA2D RVA=0x8D7C10");
    }

    [Token(Token = "0x600BA2E")]
    [Address(RVA = "0x8D7E70", Offset = "0x8D6870", VA = "0x1808D7E70")]
    public void HideUnusedPartOnNextFrame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA2E token=0x600BA2E RVA=0x8D7E70");
    }

    [Token(Token = "0x600BA2F")]
    [Address(RVA = "0x8D7F20", Offset = "0x8D6920", VA = "0x1808D7F20")]
    [IteratorStateMachine(typeof(_003CHideUnusedPartOnNextFrameWorker_003Ed__14))]
    protected IEnumerator HideUnusedPartOnNextFrameWorker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA2F token=0x600BA2F RVA=0x8D7F20");
    }

    [Token(Token = "0x600BA30")]
    [Address(RVA = "0x8D7FC0", Offset = "0x8D69C0", VA = "0x1808D7FC0")]
    protected bool HasActiveLightMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA30 token=0x600BA30 RVA=0x8D7FC0");
    }

    [Token(Token = "0x600BA31")]
    [Address(RVA = "0x8D8290", Offset = "0x8D6C90", VA = "0x1808D8290")]
    protected bool HasActiveLightMode(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA31 token=0x600BA31 RVA=0x8D8290");
    }

    [Token(Token = "0x600BA32")]
    [Address(RVA = "0x8D85A0", Offset = "0x8D6FA0", VA = "0x1808D85A0")]
    protected void InventoryControllerOnAddItemEvent(AddItemEventArgs addItemEventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA32 token=0x600BA32 RVA=0x8D85A0");
    }

    [Token(Token = "0x600BA33")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnRenderObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA33 token=0x600BA33 RVA=0x6C2000");
    }

    [Token(Token = "0x600BA34")]
    [Address(RVA = "0x8D8730", Offset = "0x8D7130", VA = "0x1808D8730")]
    public PlayerSpirit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA34 token=0x600BA34 RVA=0x8D8730");
    }

    [Token(Token = "0x600BA35")]
    [Address(RVA = "0x8D8A20", Offset = "0x8D7420", VA = "0x1808D8A20")]
    [CompilerGenerated]
    private bool _003CHasActiveLightMode_003Eb__16_0(Slot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA35 token=0x600BA35 RVA=0x8D8A20");
    }
}
