// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Audio.Weapons;
using EFT.CameraControl;
using EFT.InventoryLogic;
using EFT.StreamingAnimatorSystem;
using Il2CppDummyDll;
using Microsoft.Extensions.Logging;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002AD5")]
public sealed class ObservedPlayerHandsController : ICommandExecutable, IFirearmAnimationDataRepresenter
{
    [Serializable]
    [Token(Token = "0x2002AD6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400ECD5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400ECD6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Slot, bool> _003C_003E9__145_0;

        [Token(Token = "0x400ECD7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Slot, Mod> _003C_003E9__145_1;

        [Token(Token = "0x400ECD8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<Mod, int> _003C_003E9__145_2;

        [Token(Token = "0x400ECD9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<ContainerCollection, IEnumerable<IContainer>> _003C_003E9__151_0;

        [Token(Token = "0x400ECDA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Action _003C_003E9__151_1;

        [Token(Token = "0x6010BEC")]
        [Address(RVA = "0xFAF7C0", Offset = "0xFAE1C0", VA = "0x180FAF7C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BEC token=0x6010BEC RVA=0xFAF7C0");
        }

        [Token(Token = "0x6010BED")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BED token=0x6010BED RVA=0x6C2000");
        }

        [Token(Token = "0x6010BEE")]
        [Address(RVA = "0xFAF860", Offset = "0xFAE260", VA = "0x180FAF860")]
        internal bool _003CSetMaxUniqueAnimationModId_003Eb__145_0(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BEE token=0x6010BEE RVA=0xFAF860");
        }

        [Token(Token = "0x6010BEF")]
        [Address(RVA = "0xFAF900", Offset = "0xFAE300", VA = "0x180FAF900")]
        internal Mod _003CSetMaxUniqueAnimationModId_003Eb__145_1(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BEF token=0x6010BEF RVA=0xFAF900");
        }

        [Token(Token = "0x6010BF0")]
        [Address(RVA = "0x7BF000", Offset = "0x7BDA00", VA = "0x1807BF000")]
        internal int _003CSetMaxUniqueAnimationModId_003Eb__145_2(Mod mod)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BF0 token=0x6010BF0 RVA=0x7BF000");
        }

        [Token(Token = "0x6010BF1")]
        [Address(RVA = "0x852580", Offset = "0x850F80", VA = "0x180852580")]
        internal IEnumerable<IContainer> _003CRemoveModeScheduled_003Eb__151_0(ContainerCollection x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BF1 token=0x6010BF1 RVA=0x852580");
        }

        [Token(Token = "0x6010BF2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CRemoveModeScheduled_003Eb__151_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BF2 token=0x6010BF2 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002AD7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass102_0
    {
        [Token(Token = "0x400ECDB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Item item;

        [Token(Token = "0x400ECDC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ObservedPlayerHandsController _003C_003E4__this;

        [Token(Token = "0x6010BF3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass102_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BF3 token=0x6010BF3 RVA=0x6C2000");
        }

        [Token(Token = "0x6010BF4")]
        [Address(RVA = "0xFAF9A0", Offset = "0xFAE3A0", VA = "0x180FAF9A0")]
        internal void _003CSetAnimatorsParameters_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BF4 token=0x6010BF4 RVA=0xFAF9A0");
        }
    }

    [Token(Token = "0x2002AD8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass102_1
    {
        [Token(Token = "0x400ECDD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IWeaponModAudioController audioMod;

        [Token(Token = "0x400ECDE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass102_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6010BF5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass102_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BF5 token=0x6010BF5 RVA=0x6C2000");
        }

        [Token(Token = "0x6010BF6")]
        [Address(RVA = "0xFAFA70", Offset = "0xFAE470", VA = "0x180FAFA70")]
        internal void _003CSetAnimatorsParameters_003Eg__OnHandsChange_007C0(
            (Item item, WeaponPrefab) oldHands,
            (Item, WeaponPrefab) newHands
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BF6 token=0x6010BF6 RVA=0xFAFA70");
        }
    }

    [Token(Token = "0x2002AD9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass149_0
    {
        [Token(Token = "0x400ECDF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ObservedPlayerHandsController _003C_003E4__this;

        [Token(Token = "0x400ECE0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public IWeaponModAudioController audioMod;

        [Token(Token = "0x400ECE1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Item currentItem;

        [Token(Token = "0x6010BF7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass149_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BF7 token=0x6010BF7 RVA=0x6C2000");
        }

        [Token(Token = "0x6010BF8")]
        [Address(RVA = "0xFAFB50", Offset = "0xFAE550", VA = "0x180FAFB50")]
        internal void _003CSetupMod_003Eg__OnHandsChange_007C0((Item item, WeaponPrefab) oldHands, (Item, WeaponPrefab) newHands)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BF8 token=0x6010BF8 RVA=0xFAFB50");
        }
    }

    [Token(Token = "0x2002ADA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass151_0
    {
        [Token(Token = "0x400ECE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Transform objectToDelete;

        [Token(Token = "0x6010BF9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass151_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BF9 token=0x6010BF9 RVA=0x6C2000");
        }

        [Token(Token = "0x6010BFA")]
        [Address(RVA = "0xFAFC20", Offset = "0xFAE620", VA = "0x180FAFC20")]
        internal void _003CRemoveModeScheduled_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BFA token=0x6010BFA RVA=0xFAFC20");
        }
    }

    [Token(Token = "0x2002ADB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass94_0
    {
        [Token(Token = "0x400ECE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ObservedPlayerView player;

        [Token(Token = "0x6010BFB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass94_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BFB token=0x6010BFB RVA=0x6C2000");
        }

        [Token(Token = "0x6010BFC")]
        [Address(RVA = "0xFAFC90", Offset = "0xFAE690", VA = "0x180FAFC90")]
        internal GameObject _003CGetCreateItemMethodByControllerType_003Eb__0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BFC token=0x6010BFC RVA=0xFAFC90");
        }

        [Token(Token = "0x6010BFD")]
        [Address(RVA = "0xFAFD80", Offset = "0xFAE780", VA = "0x180FAFD80")]
        internal GameObject _003CGetCreateItemMethodByControllerType_003Eb__1(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BFD token=0x6010BFD RVA=0xFAFD80");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002ADC")]
    [CompilerGenerated]
    private struct _003CAsyncExecute_003Ed__116 : IAsyncStateMachine
    {
        [Token(Token = "0x400ECE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400ECE5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400ECE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ObservedPlayerHandsController _003C_003E4__this;

        [Token(Token = "0x400ECE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6010BFE")]
        [Address(RVA = "0xFAFEA0", Offset = "0xFAE8A0", VA = "0x180FAFEA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BFE token=0x6010BFE RVA=0xFAFEA0");
        }

        [Token(Token = "0x6010BFF")]
        [Address(RVA = "0xFB0610", Offset = "0xFAF010", VA = "0x180FB0610", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BFF token=0x6010BFF RVA=0xFB0610");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002ADD")]
    [CompilerGenerated]
    private struct _003CCreateHandsController_003Ed__101 : IAsyncStateMachine
    {
        [Token(Token = "0x400ECE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400ECE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400ECEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ObservedPlayerHandsController _003C_003E4__this;

        [Token(Token = "0x400ECEB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EHandsControllerType controllerType;

        [Token(Token = "0x400ECEC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ItemDescriptor item;

        [Token(Token = "0x400ECED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Weapon.EMalfunctionState malfunctionState;

        [Token(Token = "0x400ECEE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public string malfunctionedAmmo;

        [Token(Token = "0x400ECEF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public bool armed;

        [Token(Token = "0x400ECF0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
        public int ammoInChamber;

        [Token(Token = "0x400ECF1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public float drawSpeedMultiplier;

        [Token(Token = "0x400ECF2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
        public float reloadSpeed;

        [Token(Token = "0x400ECF3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public bool ejectTape;

        [Token(Token = "0x400ECF4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x59")]
        public bool injectTape;

        [Token(Token = "0x400ECF5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
        public float animatorSpeed;

        [Token(Token = "0x400ECF6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public bool bipodActive;

        [Token(Token = "0x400ECF7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6010C00")]
        [Address(RVA = "0xFB0670", Offset = "0xFAF070", VA = "0x180FB0670", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C00 token=0x6010C00 RVA=0xFB0670");
        }

        [Token(Token = "0x6010C01")]
        [Address(RVA = "0xFB1A90", Offset = "0xFB0490", VA = "0x180FB1A90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C01 token=0x6010C01 RVA=0xFB1A90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002ADE")]
    [CompilerGenerated]
    private struct _003CExecuteCommand_003Ed__121 : IAsyncStateMachine
    {
        [Token(Token = "0x400ECF8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400ECF9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400ECFA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ICommandMessage command;

        [Token(Token = "0x400ECFB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ObservedPlayerHandsController _003C_003E4__this;

        [Token(Token = "0x400ECFC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6010C02")]
        [Address(RVA = "0xFB1AF0", Offset = "0xFB04F0", VA = "0x180FB1AF0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C02 token=0x6010C02 RVA=0xFB1AF0");
        }

        [Token(Token = "0x6010C03")]
        [Address(RVA = "0xFB30E0", Offset = "0xFB1AE0", VA = "0x180FB30E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C03 token=0x6010C03 RVA=0xFB30E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002ADF")]
    [CompilerGenerated]
    private struct _003CExecuteInside_003Ed__124 : IAsyncStateMachine
    {
        [Token(Token = "0x400ECFD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400ECFE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400ECFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ObservedPlayerHandsController _003C_003E4__this;

        [Token(Token = "0x400ED00")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ICommandMessage command;

        [Token(Token = "0x400ED01")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6010C04")]
        [Address(RVA = "0xFB3140", Offset = "0xFB1B40", VA = "0x180FB3140", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C04 token=0x6010C04 RVA=0xFB3140");
        }

        [Token(Token = "0x6010C05")]
        [Address(RVA = "0xFB34C0", Offset = "0xFB1EC0", VA = "0x180FB34C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C05 token=0x6010C05 RVA=0xFB34C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002AE0")]
    [CompilerGenerated]
    private struct _003CQueueExecute_003Ed__117 : IAsyncStateMachine
    {
        [Token(Token = "0x400ED02")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400ED03")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400ED04")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ObservedPlayerHandsController _003C_003E4__this;

        [Token(Token = "0x400ED05")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private ICommandMessage _003Ccommand_003E5__2;

        [Token(Token = "0x400ED06")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Task _003Ccmd_003E5__3;

        [Token(Token = "0x400ED07")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<Task> _003C_003Eu__1;

        [Token(Token = "0x6010C06")]
        [Address(RVA = "0xFB3520", Offset = "0xFB1F20", VA = "0x180FB3520", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C06 token=0x6010C06 RVA=0xFB3520");
        }

        [Token(Token = "0x6010C07")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C07 token=0x6010C07 RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002AE1")]
    [CompilerGenerated]
    private struct _003CSetStationaryWeaponOnSpawn_003Ed__96 : IAsyncStateMachine
    {
        [Token(Token = "0x400ED08")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400ED09")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400ED0A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ObservedPlayerHandsController _003C_003E4__this;

        [Token(Token = "0x400ED0B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6010C08")]
        [Address(RVA = "0xFB3E80", Offset = "0xFB2880", VA = "0x180FB3E80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C08 token=0x6010C08 RVA=0xFB3E80");
        }

        [Token(Token = "0x6010C09")]
        [Address(RVA = "0xFB4110", Offset = "0xFB2B10", VA = "0x180FB4110", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C09 token=0x6010C09 RVA=0xFB4110");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002AE2")]
    [CompilerGenerated]
    private struct _003CSpecificExecute_003Ed__123 : IAsyncStateMachine
    {
        [Token(Token = "0x400ED0C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400ED0D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400ED0E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SetHandsCommandMessage command;

        [Token(Token = "0x400ED0F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ObservedPlayerHandsController _003C_003E4__this;

        [Token(Token = "0x400ED10")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6010C0A")]
        [Address(RVA = "0xFB4170", Offset = "0xFB2B70", VA = "0x180FB4170", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C0A token=0x6010C0A RVA=0xFB4170");
        }

        [Token(Token = "0x6010C0B")]
        [Address(RVA = "0xFB4820", Offset = "0xFB3220", VA = "0x180FB4820", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C0B token=0x6010C0B RVA=0xFB4820");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002AE3")]
    [CompilerGenerated]
    private struct _003CSpecificExecute_003Ed__142 : IAsyncStateMachine
    {
        [Token(Token = "0x400ED11")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400ED12")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400ED13")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ObservedPlayerHandsController _003C_003E4__this;

        [Token(Token = "0x400ED14")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TacticalModeToggleCommandMessage command;

        [Token(Token = "0x400ED15")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6010C0C")]
        [Address(RVA = "0xFB4880", Offset = "0xFB3280", VA = "0x180FB4880", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C0C token=0x6010C0C RVA=0xFB4880");
        }

        [Token(Token = "0x6010C0D")]
        [Address(RVA = "0xFB4B10", Offset = "0xFB3510", VA = "0x180FB4B10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C0D token=0x6010C0D RVA=0xFB4B10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002AE4")]
    [CompilerGenerated]
    private struct _003CSpecificExecute_003Ed__143 : IAsyncStateMachine
    {
        [Token(Token = "0x400ED16")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400ED17")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400ED18")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ObservedPlayerHandsController _003C_003E4__this;

        [Token(Token = "0x400ED19")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ScopeModeToggleCommandMessage command;

        [Token(Token = "0x400ED1A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6010C0E")]
        [Address(RVA = "0xFB4B70", Offset = "0xFB3570", VA = "0x180FB4B70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C0E token=0x6010C0E RVA=0xFB4B70");
        }

        [Token(Token = "0x6010C0F")]
        [Address(RVA = "0xFB4E20", Offset = "0xFB3820", VA = "0x180FB4E20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C0F token=0x6010C0F RVA=0xFB4E20");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002AE5")]
    [CompilerGenerated]
    private struct _003CSpecificExecute_003Ed__144 : IAsyncStateMachine
    {
        [Token(Token = "0x400ED1B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400ED1C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400ED1D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ChangeModOnItemCommandMessage command;

        [Token(Token = "0x400ED1E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ObservedPlayerHandsController _003C_003E4__this;

        [Token(Token = "0x400ED1F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Slot _003CweaponSlot_003E5__2;

        [Token(Token = "0x400ED20")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6010C10")]
        [Address(RVA = "0xFB4E80", Offset = "0xFB3880", VA = "0x180FB4E80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C10 token=0x6010C10 RVA=0xFB4E80");
        }

        [Token(Token = "0x6010C11")]
        [Address(RVA = "0xFB5D30", Offset = "0xFB4730", VA = "0x180FB5D30", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C11 token=0x6010C11 RVA=0xFB5D30");
        }
    }

    [Token(Token = "0x400ECAB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<(Item, WeaponPrefab), (Item, WeaponPrefab)> m_OnChangeInHandItem;

    [Token(Token = "0x400ECAC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action m_OnUnequipWeaponFromDeadBody;

    [Token(Token = "0x400ECAD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<Item> m_OnWeaponOut;

    [Token(Token = "0x400ECAE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action m_BreakLoop;

    [Token(Token = "0x400ECAF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly ObservedPlayerView _player;

    [Token(Token = "0x400ECB0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly PlayerBones _playerBones;

    [Token(Token = "0x400ECB1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly IAnimator _playerAnimator;

    [Token(Token = "0x400ECB2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly ObservedPlayerInfoContainer _playerInfoContainer;

    [Token(Token = "0x400ECB3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly ObserverPlayerCulling _playerCullingController;

    [Token(Token = "0x400ECB4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private Item _item;

    [Token(Token = "0x400ECB5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private GameObject _itemGameObject;

    [Token(Token = "0x400ECB6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private WeaponPrefab _weaponPrefab;

    [Token(Token = "0x400ECB7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private BaseSoundPlayer _baseSoundPlayer;

    [Token(Token = "0x400ECB8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private FirearmsEffects _firstWeaponEffects;

    [Token(Token = "0x400ECB9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private EHandsControllerType _currentHandsControllerType;

    [Token(Token = "0x400ECBA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private WeaponPrefab _underbarrelWeaponPrefab;

    [Token(Token = "0x400ECBB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private BaseSoundPlayer _underbarrelWeaponSoundPlayer;

    [Token(Token = "0x400ECBC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private Firearms _underbarrelFirearms;

    [Token(Token = "0x400ECBD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private FirearmsEffects _underbarrelWeaponFirearmsEffects;

    [Token(Token = "0x400ECBE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private bool _hasPendingShotEffects;

    [Token(Token = "0x400ECBF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA9")]
    private bool _hasPendingUnderbarrelShotEffects;

    [Token(Token = "0x400ECC0")]
    private const float SHOT_EFFECTS_SQR_CAMERA_DISTANCE = 5f;

    [Token(Token = "0x400ECC1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private readonly BundleAnimationBones _bundleAnimationBones;

    [Token(Token = "0x400ECC2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private bool _isInventoryOpen;

    [Token(Token = "0x400ECC3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xBC")]
    private float _lastOverlapValue;

    [Token(Token = "0x400ECC4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private bool _isWeaponInHands;

    [Token(Token = "0x400ECC5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private Deferred<float> _deferredErgonomicWeight;

    [Token(Token = "0x400ECC6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private Deferred<float> _deferredErgonomic;

    [Token(Token = "0x400ECC7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private Action _resetAnimationOnDestroyHands;

    [Token(Token = "0x400ECC8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private bool _forceFastForwardAnimations;

    [Token(Token = "0x400ECC9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE1")]
    private bool _mainExecuteInProcess;

    [Token(Token = "0x400ECCA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private readonly CancellationTokenSource _disposeCancellationTokenSource;

    [Token(Token = "0x400ECCB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private bool _inReloadOperation;

    [Token(Token = "0x400ECCC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF1")]
    private bool _neverShotFromThisWeaponBefore;

    [Token(Token = "0x400ECCD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private BaseObservedPlayerHandsController _currentHandsController;

    [Token(Token = "0x400ECCE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private bool _isCurrentHandsControllerDestroyed;

    [Token(Token = "0x400ECCF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x101")]
    private bool _canPlayInventoryAnimation;

    [Token(Token = "0x400ECD0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x102")]
    private bool _firstInitPassed;

    [Token(Token = "0x400ECD1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private readonly Dictionary<Transform, IStreamingAnimator> _streamingAnimators;

    [Token(Token = "0x400ECD2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private readonly Queue<ICommandMessage> _privilegedQueue;

    [Token(Token = "0x400ECD3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private readonly Queue<ICommandMessage> _secondaryQueue;

    [Token(Token = "0x400ECD4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private bool _secondaryExecuteInProcess;

    [Token(Token = "0x1700286A")]
    private static Item EmptyHands
    {
        [Token(Token = "0x6010B76")]
        [Address(RVA = "0xFA24F0", Offset = "0xFA0EF0", VA = "0x180FA24F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B76 token=0x6010B76 RVA=0xFA24F0"); }
    }

    [Token(Token = "0x1700286B")]
    public WeaponPrefab CurrentWeaponPrefab
    {
        [Token(Token = "0x6010B7D")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x06010B7D nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._weaponPrefab;
        }
    }

    [Token(Token = "0x1700286C")]
    public Item ItemInHands
    {
        [Token(Token = "0x6010B7E")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x06010B7E nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._item;
        }
    }

    [Token(Token = "0x1700286D")]
    public EHandsControllerType CurrentHandsControllerType
    {
        [Token(Token = "0x6010B7F")]
        [Address(RVA = "0xBAC3F0", Offset = "0xBAADF0", VA = "0x180BAC3F0")]
        get
        {
            // Reimplemented token=0x06010B7F nativeRVA=0xBAC3F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentHandsControllerType;
        }
    }

    [Token(Token = "0x1700286E")]
    public bool IsWeaponTriggerPressing
    {
        [Token(Token = "0x6010B80")]
        [Address(RVA = "0xFA2C40", Offset = "0xFA1640", VA = "0x180FA2C40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B80 token=0x6010B80 RVA=0xFA2C40"); }
    }

    [Token(Token = "0x1700286F")]
    public BundleAnimationBones BundleAnimationBones
    {
        [Token(Token = "0x6010B81")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        get
        {
            // Reimplemented token=0x06010B81 nativeRVA=0x722BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._bundleAnimationBones;
        }
    }

    [Token(Token = "0x17002870")]
    public OpticSight UsableItemOpticSight
    {
        [Token(Token = "0x6010B82")]
        [Address(RVA = "0xFA2D50", Offset = "0xFA1750", VA = "0x180FA2D50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B82 token=0x6010B82 RVA=0xFA2D50"); }
    }

    [Token(Token = "0x17002871")]
    public TransformLinks HandsHierarchy
    {
        [Token(Token = "0x6010B85")]
        [Address(RVA = "0xFA3000", Offset = "0xFA1A00", VA = "0x180FA3000")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B85 token=0x6010B85 RVA=0xFA3000"); }
    }

    [Token(Token = "0x17002872")]
    public Weapon Weapon
    {
        [Token(Token = "0x6010B86")]
        [Address(RVA = "0xFA3020", Offset = "0xFA1A20", VA = "0x180FA3020", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B86 token=0x6010B86 RVA=0xFA3020"); }
    }

    [Token(Token = "0x17002873")]
    public WeaponSoundPlayer WeaponSoundPlayer
    {
        [Token(Token = "0x6010B87")]
        [Address(RVA = "0xFA30A0", Offset = "0xFA1AA0", VA = "0x180FA30A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B87 token=0x6010B87 RVA=0xFA30A0"); }
    }

    [Token(Token = "0x17002874")]
    public float ErgonomicWeight
    {
        [Token(Token = "0x6010B88")]
        [Address(RVA = "0xFA3120", Offset = "0xFA1B20", VA = "0x180FA3120", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B88 token=0x6010B88 RVA=0xFA3120"); }
    }

    [Token(Token = "0x17002875")]
    public float TotalErgonomics
    {
        [Token(Token = "0x6010B89")]
        [Address(RVA = "0xFA3150", Offset = "0xFA1B50", VA = "0x180FA3150", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B89 token=0x6010B89 RVA=0xFA3150"); }
    }

    [Token(Token = "0x17002876")]
    public BifacialTransform CurrentFireport
    {
        [Token(Token = "0x6010B8A")]
        [Address(RVA = "0xFA3180", Offset = "0xFA1B80", VA = "0x180FA3180", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B8A token=0x6010B8A RVA=0xFA3180"); }
    }

    [Token(Token = "0x17002877")]
    public bool MouseLookControl
    {
        [Token(Token = "0x6010B8B")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "10")]
        get
        {
            // Reimplemented token=0x06010B8B nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17002878")]
    public GameObject ItemGameObject
    {
        [Token(Token = "0x6010B8C")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x06010B8C nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._itemGameObject;
        }
    }

    [Token(Token = "0x17002879")]
    public ObservedPlayerView PlayerView
    {
        [Token(Token = "0x6010B8D")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06010B8D nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._player;
        }
    }

    [Token(Token = "0x1700287A")]
    public bool IsInventoryOpen
    {
        [Token(Token = "0x6010B8E")]
        [Address(RVA = "0x72C300", Offset = "0x72AD00", VA = "0x18072C300")]
        get
        {
            // Reimplemented token=0x06010B8E nativeRVA=0x72C300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isInventoryOpen;
        }
    }

    [Token(Token = "0x1700287B")]
    public bool InReloadOperation
    {
        [Token(Token = "0x6010B8F")]
        [Address(RVA = "0xCAB080", Offset = "0xCA9A80", VA = "0x180CAB080")]
        get
        {
            // Reimplemented token=0x06010B8F nativeRVA=0xCAB080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._inReloadOperation;
        }
    }

    [Token(Token = "0x1700287C")]
    public Vector3 KnifeGlobalSwingDirection
    {
        [Token(Token = "0x6010B91")]
        [Address(RVA = "0xFA31B0", Offset = "0xFA1BB0", VA = "0x180FA31B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B91 token=0x6010B91 RVA=0xFA31B0"); }
    }

    [Token(Token = "0x1700287D")]
    private FirearmsAnimator FirearmsAnimator
    {
        [Token(Token = "0x6010B92")]
        [Address(RVA = "0xFA3270", Offset = "0xFA1C70", VA = "0x180FA3270")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B92 token=0x6010B92 RVA=0xFA3270"); }
    }

    [Token(Token = "0x14000337")]
    public event Action<(Item, WeaponPrefab), (Item, WeaponPrefab)> OnChangeInHandItem
    {
        [Token(Token = "0x6010B77")]
        [Address(RVA = "0xFA2620", Offset = "0xFA1020", VA = "0x180FA2620")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B77 token=0x6010B77 RVA=0xFA2620"); }
        [Token(Token = "0x6010B78")]
        [Address(RVA = "0xFA2730", Offset = "0xFA1130", VA = "0x180FA2730")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B78 token=0x6010B78 RVA=0xFA2730"); }
    }

    [Token(Token = "0x14000338")]
    public event Action OnUnequipWeaponFromDeadBody
    {
        [Token(Token = "0x6010B79")]
        [Address(RVA = "0xFA2840", Offset = "0xFA1240", VA = "0x180FA2840")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B79 token=0x6010B79 RVA=0xFA2840"); }
        [Token(Token = "0x6010B7A")]
        [Address(RVA = "0xFA2930", Offset = "0xFA1330", VA = "0x180FA2930")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B7A token=0x6010B7A RVA=0xFA2930"); }
    }

    [Token(Token = "0x14000339")]
    public event Action<Item> OnWeaponOut
    {
        [Token(Token = "0x6010B7B")]
        [Address(RVA = "0xFA2A20", Offset = "0xFA1420", VA = "0x180FA2A20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B7B token=0x6010B7B RVA=0xFA2A20"); }
        [Token(Token = "0x6010B7C")]
        [Address(RVA = "0xFA2B30", Offset = "0xFA1530", VA = "0x180FA2B30")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B7C token=0x6010B7C RVA=0xFA2B30"); }
    }

    [Token(Token = "0x1400033A")]
    public event Action BreakLoop
    {
        [Token(Token = "0x6010B83")]
        [Address(RVA = "0xFA2E20", Offset = "0xFA1820", VA = "0x180FA2E20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B83 token=0x6010B83 RVA=0xFA2E20"); }
        [Token(Token = "0x6010B84")]
        [Address(RVA = "0xFA2F10", Offset = "0xFA1910", VA = "0x180FA2F10")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B84 token=0x6010B84 RVA=0xFA2F10"); }
    }

    [Token(Token = "0x6010B90")]
    [Address(RVA = "0xFA31A0", Offset = "0xFA1BA0", VA = "0x180FA31A0")]
    public bool FirearmInHands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B90 token=0x6010B90 RVA=0xFA31A0");
    }

    [Token(Token = "0x6010B93")]
    [Address(RVA = "0xFA3360", Offset = "0xFA1D60", VA = "0x180FA3360")]
    public ObservedPlayerHandsController(
        ObservedPlayerView player,
        ObservedPlayerInfoContainer playerInfoContainer,
        ObserverPlayerCulling playerCullingController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B93 token=0x6010B93 RVA=0xFA3360");
    }

    [Token(Token = "0x6010B94")]
    [Address(RVA = "0xFA3820", Offset = "0xFA2220", VA = "0x180FA3820")]
    public void SetCurrentWeaponMuzzleActiveState(bool isActive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B94 token=0x6010B94 RVA=0xFA3820");
    }

    [Token(Token = "0x6010B95")]
    [Address(RVA = "0xFA3840", Offset = "0xFA2240", VA = "0x180FA3840")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B95 token=0x6010B95 RVA=0xFA3840");
    }

    [Token(Token = "0x6010B96")]
    [Address(RVA = "0xFA38C0", Offset = "0xFA22C0", VA = "0x180FA38C0")]
    public void FlushPendingShotEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B96 token=0x6010B96 RVA=0xFA38C0");
    }

    [Token(Token = "0x6010B97")]
    [Address(RVA = "0xFA3AB0", Offset = "0xFA24B0", VA = "0x180FA3AB0")]
    private void ClearPendingShotEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B97 token=0x6010B97 RVA=0xFA3AB0");
    }

    [Token(Token = "0x6010B98")]
    [Address(RVA = "0xFA3AC0", Offset = "0xFA24C0", VA = "0x180FA3AC0")]
    private static int WeaponSizeModifier(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B98 token=0x6010B98 RVA=0xFA3AC0");
    }

    [Token(Token = "0x6010B99")]
    [Address(RVA = "0xFA3B40", Offset = "0xFA2540", VA = "0x180FA3B40")]
    private static Func<Item, GameObject> GetCreateItemMethodByControllerType(
        EHandsControllerType controllerType,
        ObservedPlayerView player
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B99 token=0x6010B99 RVA=0xFA3B40");
    }

    [Token(Token = "0x6010B9A")]
    [Address(RVA = "0xFA3C80", Offset = "0xFA2680", VA = "0x180FA3C80")]
    public static Ammo CreateAmmo(MongoID? ammoTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B9A token=0x6010B9A RVA=0xFA3C80");
    }

    [Token(Token = "0x6010B9B")]
    [Address(RVA = "0xFA3EB0", Offset = "0xFA28B0", VA = "0x180FA3EB0")]
    [AsyncStateMachine(typeof(_003CSetStationaryWeaponOnSpawn_003Ed__96))]
    public Task SetStationaryWeaponOnSpawn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B9B token=0x6010B9B RVA=0xFA3EB0");
    }

    [Token(Token = "0x6010B9C")]
    [Address(RVA = "0xFA4060", Offset = "0xFA2A60", VA = "0x180FA4060")]
    public void SetMountingState(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B9C token=0x6010B9C RVA=0xFA4060");
    }

    [Token(Token = "0x6010B9D")]
    [Address(RVA = "0xFA41E0", Offset = "0xFA2BE0", VA = "0x180FA41E0")]
    private void EnterMountingState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B9D token=0x6010B9D RVA=0xFA41E0");
    }

    [Token(Token = "0x6010B9E")]
    [Address(RVA = "0xFA42A0", Offset = "0xFA2CA0", VA = "0x180FA42A0")]
    private void ExitMountingState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B9E token=0x6010B9E RVA=0xFA42A0");
    }

    [Token(Token = "0x6010B9F")]
    [Address(RVA = "0xFA4360", Offset = "0xFA2D60", VA = "0x180FA4360")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B9F token=0x6010B9F RVA=0xFA4360");
    }

    [Token(Token = "0x6010BA0")]
    [Address(RVA = "0xFA4430", Offset = "0xFA2E30", VA = "0x180FA4430")]
    [AsyncStateMachine(typeof(_003CCreateHandsController_003Ed__101))]
    public Task CreateHandsController(
        EHandsControllerType controllerType,
        ItemDescriptor item,
        [Optional] [MetadataOffset(Offset = "0x10F47D")] Weapon.EMalfunctionState malfunctionState,
        string malfunctionedAmmo = "",
        bool armed = true,
        int ammoInChamber = 0,
        float drawSpeedMultiplier = 1f,
        bool bipodActive = false,
        float reloadSpeed = 1f,
        bool ejectTape = false,
        bool injectTape = false,
        float animatorSpeed = 1f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BA0 token=0x6010BA0 RVA=0xFA4430");
    }

    [Token(Token = "0x6010BA1")]
    [Address(RVA = "0xFA4700", Offset = "0xFA3100", VA = "0x180FA4700")]
    private void SetAnimatorsParameters(
        Item item,
        EHandsControllerType controllerType,
        Weapon.EMalfunctionState malfunctionState,
        string malfunctionedAmmo,
        bool armed,
        int ammoInChamber,
        float drawAnimSpeed,
        float reloadSpeed,
        bool ejectTape = false,
        bool injectTape = false,
        float animatorSpeed = 1f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BA1 token=0x6010BA1 RVA=0xFA4700");
    }

    [Token(Token = "0x6010BA2")]
    [Address(RVA = "0xFA57D0", Offset = "0xFA41D0", VA = "0x180FA57D0")]
    private void InitStreamingAnimators()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BA2 token=0x6010BA2 RVA=0xFA57D0");
    }

    [Token(Token = "0x6010BA3")]
    [Address(RVA = "0xFA5F20", Offset = "0xFA4920", VA = "0x180FA5F20")]
    public void ResetAnimatorOnDespawnHands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BA3 token=0x6010BA3 RVA=0xFA5F20");
    }

    [Token(Token = "0x6010BA4")]
    [Address(RVA = "0xFA5FB0", Offset = "0xFA49B0", VA = "0x180FA5FB0")]
    private void OnStateChanged(EPlayerState prevState, EPlayerState nextState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BA4 token=0x6010BA4 RVA=0xFA5FB0");
    }

    [Token(Token = "0x6010BA5")]
    [Address(RVA = "0xFA5FE0", Offset = "0xFA49E0", VA = "0x180FA5FE0")]
    public void DestroyHandsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BA5 token=0x6010BA5 RVA=0xFA5FE0");
    }

    [Token(Token = "0x6010BA6")]
    [Address(RVA = "0xFA6140", Offset = "0xFA4B40", VA = "0x180FA6140")]
    private GameObject CreateObjectItem(Item item, Func<Item, GameObject> createItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BA6 token=0x6010BA6 RVA=0xFA6140");
    }

    [Token(Token = "0x6010BA7")]
    [Address(RVA = "0xFA66E0", Offset = "0xFA50E0", VA = "0x180FA66E0")]
    public void WeaponHitReaction(Vector3 direction, float strength = 1f, float hands = 1f, float camera = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BA7 token=0x6010BA7 RVA=0xFA66E0");
    }

    [Token(Token = "0x6010BA8")]
    [Address(RVA = "0xFA6740", Offset = "0xFA5140", VA = "0x180FA6740")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BA8 token=0x6010BA8 RVA=0xFA6740");
    }

    [Token(Token = "0x6010BA9")]
    [Address(RVA = "0xFA67A0", Offset = "0xFA51A0", VA = "0x180FA67A0")]
    public void ApplyMovementModel(ObservedPlayerMovementModel nextModel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BA9 token=0x6010BA9 RVA=0xFA67A0");
    }

    [Token(Token = "0x6010BAA")]
    [Address(RVA = "0xFA6960", Offset = "0xFA5360", VA = "0x180FA6960", Slot = "4")]
    public void Execute(ICommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BAA token=0x6010BAA RVA=0xFA6960");
    }

    [Token(Token = "0x6010BAB")]
    [Address(RVA = "0xFA6F70", Offset = "0xFA5970", VA = "0x180FA6F70")]
    public void ExecuteSpectator(ICommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BAB token=0x6010BAB RVA=0xFA6F70");
    }

    [Token(Token = "0x6010BAC")]
    [Address(RVA = "0xFA7000", Offset = "0xFA5A00", VA = "0x180FA7000")]
    [AsyncStateMachine(typeof(_003CAsyncExecute_003Ed__116))]
    private Task AsyncExecute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BAC token=0x6010BAC RVA=0xFA7000");
    }

    [Token(Token = "0x6010BAD")]
    [Address(RVA = "0xFA71B0", Offset = "0xFA5BB0", VA = "0x180FA71B0")]
    [AsyncStateMachine(typeof(_003CQueueExecute_003Ed__117))]
    private void QueueExecute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BAD token=0x6010BAD RVA=0xFA71B0");
    }

    [Token(Token = "0x6010BAE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    [Conditional("UNITY_EDITOR")]
    private static void LogCommandInfo(string text, [Optional] [MetadataOffset(Offset = "0x10F4A2")] LogLevel logLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BAE token=0x6010BAE RVA=0x6C2000");
    }

    [Token(Token = "0x6010BAF")]
    [Address(RVA = "0xFA7380", Offset = "0xFA5D80", VA = "0x180FA7380")]
    private void HackBrokenHands(ICommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BAF token=0x6010BAF RVA=0xFA7380");
    }

    [Token(Token = "0x6010BB0")]
    [Address(RVA = "0xFA7560", Offset = "0xFA5F60", VA = "0x180FA7560")]
    private void ExecuteChangeEquipOnDeadBody(ChangeEquipCommandMessage equipCommand)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BB0 token=0x6010BB0 RVA=0xFA7560");
    }

    [Token(Token = "0x6010BB1")]
    [Address(RVA = "0xFA76A0", Offset = "0xFA60A0", VA = "0x180FA76A0")]
    [AsyncStateMachine(typeof(_003CExecuteCommand_003Ed__121))]
    private Task ExecuteCommand(ICommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BB1 token=0x6010BB1 RVA=0xFA76A0");
    }

    [Token(Token = "0x6010BB2")]
    [Address(RVA = "0xFA78A0", Offset = "0xFA62A0", VA = "0x180FA78A0")]
    private Task SpecificExecute(MedEffectStatusCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BB2 token=0x6010BB2 RVA=0xFA78A0");
    }

    [Token(Token = "0x6010BB3")]
    [Address(RVA = "0xFA7990", Offset = "0xFA6390", VA = "0x180FA7990")]
    [AsyncStateMachine(typeof(_003CSpecificExecute_003Ed__123))]
    private Task SpecificExecute(SetHandsCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BB3 token=0x6010BB3 RVA=0xFA7990");
    }

    [Token(Token = "0x6010BB4")]
    [Address(RVA = "0xFA7B90", Offset = "0xFA6590", VA = "0x180FA7B90")]
    [AsyncStateMachine(typeof(_003CExecuteInside_003Ed__124))]
    private Task ExecuteInside(ICommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BB4 token=0x6010BB4 RVA=0xFA7B90");
    }

    [Token(Token = "0x6010BB5")]
    [Address(RVA = "0xFA7D90", Offset = "0xFA6790", VA = "0x180FA7D90")]
    private void SpecificExecute(ShotFirearmCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BB5 token=0x6010BB5 RVA=0xFA7D90");
    }

    [Token(Token = "0x6010BB6")]
    [Address(RVA = "0xFA8300", Offset = "0xFA6D00", VA = "0x180FA8300")]
    private void SpecificExecute(UnderbarrelShotCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BB6 token=0x6010BB6 RVA=0xFA8300");
    }

    [Token(Token = "0x6010BB7")]
    [Address(RVA = "0xFA8550", Offset = "0xFA6F50", VA = "0x180FA8550")]
    private void SpecificExecute(RocketLauncherShotCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BB7 token=0x6010BB7 RVA=0xFA8550");
    }

    [Token(Token = "0x6010BB8")]
    [Address(RVA = "0xFA8710", Offset = "0xFA7110", VA = "0x180FA8710")]
    private void SpecificExecute(FlareShotFirearmCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BB8 token=0x6010BB8 RVA=0xFA8710");
    }

    [Token(Token = "0x6010BB9")]
    [Address(RVA = "0xFA88D0", Offset = "0xFA72D0", VA = "0x180FA88D0")]
    private void InvokeShotEffects(Ammo ammo, Vector3 shotPosition, Vector3 shotDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BB9 token=0x6010BB9 RVA=0xFA88D0");
    }

    [Token(Token = "0x6010BBA")]
    [Address(RVA = "0xFA8AB0", Offset = "0xFA74B0", VA = "0x180FA8AB0")]
    private void InvokeUnderbarrelShotEffects(Ammo ammo, Vector3 shotPosition, Vector3 shotDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BBA token=0x6010BBA RVA=0xFA8AB0");
    }

    [Token(Token = "0x6010BBB")]
    [Address(RVA = "0xFA8DA0", Offset = "0xFA77A0", VA = "0x180FA8DA0")]
    private void CreateFlareShot(Ammo flareItem, Vector3 shotPosition, Vector3 forward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BBB token=0x6010BBB RVA=0xFA8DA0");
    }

    [Token(Token = "0x6010BBC")]
    [Address(RVA = "0xFA92C0", Offset = "0xFA7CC0", VA = "0x180FA92C0")]
    private void CreateRocketShot(Ammo rocketItem, Vector3 shotPosition, Vector3 forward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BBC token=0x6010BBC RVA=0xFA92C0");
    }

    [Token(Token = "0x6010BBD")]
    [Address(RVA = "0xFA9740", Offset = "0xFA8140", VA = "0x180FA9740")]
    private Task SpecificExecute(AimingCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BBD token=0x6010BBD RVA=0xFA9740");
    }

    [Token(Token = "0x6010BBE")]
    [Address(RVA = "0xFA9800", Offset = "0xFA8200", VA = "0x180FA9800")]
    private Task SpecificExecute(InventoryOpenStatusCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BBE token=0x6010BBE RVA=0xFA9800");
    }

    [Token(Token = "0x6010BBF")]
    [Address(RVA = "0xFA9A30", Offset = "0xFA8430", VA = "0x180FA9A30")]
    private Task SpecificExecute(InteractCommandMessage commandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BBF token=0x6010BBF RVA=0xFA9A30");
    }

    [Token(Token = "0x6010BC0")]
    [Address(RVA = "0xFA9AF0", Offset = "0xFA84F0", VA = "0x180FA9AF0")]
    private Task SpecificExecute(CompassStateCommandMessage commandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BC0 token=0x6010BC0 RVA=0xFA9AF0");
    }

    [Token(Token = "0x6010BC1")]
    [Address(RVA = "0xFA9C80", Offset = "0xFA8680", VA = "0x180FA9C80")]
    private Task SpecificExecute(PickupCommandMessage commandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BC1 token=0x6010BC1 RVA=0xFA9C80");
    }

    [Token(Token = "0x6010BC2")]
    [Address(RVA = "0xFA9DD0", Offset = "0xFA87D0", VA = "0x180FA9DD0")]
    private Task SpecificExecute(ToggleBipodCommandMessage commandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BC2 token=0x6010BC2 RVA=0xFA9DD0");
    }

    [Token(Token = "0x6010BC3")]
    [Address(RVA = "0xFA9EE0", Offset = "0xFA88E0", VA = "0x180FA9EE0")]
    private void ApplyOverlap(float overlap)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BC3 token=0x6010BC3 RVA=0xFA9EE0");
    }

    [Token(Token = "0x6010BC4")]
    [Address(RVA = "0xFAA070", Offset = "0xFA8A70", VA = "0x180FAA070")]
    public void ApplyDeath()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BC4 token=0x6010BC4 RVA=0xFAA070");
    }

    [Token(Token = "0x6010BC5")]
    [Address(RVA = "0xFAA1D0", Offset = "0xFA8BD0", VA = "0x180FAA1D0")]
    public void UpdateHandsForSpectating()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BC5 token=0x6010BC5 RVA=0xFAA1D0");
    }

    [Token(Token = "0x6010BC6")]
    [Address(RVA = "0xFAA330", Offset = "0xFA8D30", VA = "0x180FAA330")]
    [AsyncStateMachine(typeof(_003CSpecificExecute_003Ed__142))]
    private Task SpecificExecute(TacticalModeToggleCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BC6 token=0x6010BC6 RVA=0xFAA330");
    }

    [Token(Token = "0x6010BC7")]
    [Address(RVA = "0xFAA530", Offset = "0xFA8F30", VA = "0x180FAA530")]
    [AsyncStateMachine(typeof(_003CSpecificExecute_003Ed__143))]
    private Task SpecificExecute(ScopeModeToggleCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BC7 token=0x6010BC7 RVA=0xFAA530");
    }

    [Token(Token = "0x6010BC8")]
    [Address(RVA = "0xFAA730", Offset = "0xFA9130", VA = "0x180FAA730")]
    [AsyncStateMachine(typeof(_003CSpecificExecute_003Ed__144))]
    private Task SpecificExecute(ChangeModOnItemCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BC8 token=0x6010BC8 RVA=0xFAA730");
    }

    [Token(Token = "0x6010BC9")]
    [Address(RVA = "0xFAA940", Offset = "0xFA9340", VA = "0x180FAA940")]
    private void SetMaxUniqueAnimationModId(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BC9 token=0x6010BC9 RVA=0xFAA940");
    }

    [Token(Token = "0x6010BCA")]
    [Address(RVA = "0xFAAE20", Offset = "0xFA9820", VA = "0x180FAAE20")]
    private void SetModsParamsInAnimator(IEnumerable<Mod> mods)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BCA token=0x6010BCA RVA=0xFAAE20");
    }

    [Token(Token = "0x6010BCB")]
    [Address(RVA = "0xFABA00", Offset = "0xFAA400", VA = "0x180FABA00")]
    private void ResetAllAnimationModsId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BCB token=0x6010BCB RVA=0xFABA00");
    }

    [Token(Token = "0x6010BCC")]
    [Address(RVA = "0xFAC4A0", Offset = "0xFAAEA0", VA = "0x180FAC4A0")]
    public static void SetupItemInSlot(Slot slot, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BCC token=0x6010BCC RVA=0xFAC4A0");
    }

    [Token(Token = "0x6010BCD")]
    [Address(RVA = "0xFAC520", Offset = "0xFAAF20", VA = "0x180FAC520")]
    public void SetupMod(Slot slot, Item item, IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BCD token=0x6010BCD RVA=0xFAC520");
    }

    [Token(Token = "0x6010BCE")]
    [Address(RVA = "0xFACC10", Offset = "0xFAB610", VA = "0x180FACC10")]
    private void RemoveMode(Slot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BCE token=0x6010BCE RVA=0xFACC10");
    }

    [Token(Token = "0x6010BCF")]
    [Address(RVA = "0xFACC40", Offset = "0xFAB640", VA = "0x180FACC40")]
    public Action RemoveModeScheduled(Slot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BCF token=0x6010BCF RVA=0xFACC40");
    }

    [Token(Token = "0x6010BD0")]
    [Address(RVA = "0xFAD460", Offset = "0xFABE60", VA = "0x180FAD460")]
    public void SetAiming(bool isAiming, int aimIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BD0 token=0x6010BD0 RVA=0xFAD460");
    }

    [Token(Token = "0x6010BD1")]
    [Address(RVA = "0xFAD910", Offset = "0xFAC310", VA = "0x180FAD910")]
    private void FireShotBallistic(Vector3 shotPosition, Vector3 shotDirection, Ammo ammo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BD1 token=0x6010BD1 RVA=0xFAD910");
    }

    [Token(Token = "0x6010BD2")]
    [Address(RVA = "0xFADC80", Offset = "0xFAC680", VA = "0x180FADC80")]
    private void StationaryWeaponFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BD2 token=0x6010BD2 RVA=0xFADC80");
    }

    [Token(Token = "0x6010BD3")]
    [Address(RVA = "0xFADD80", Offset = "0xFAC780", VA = "0x180FADD80")]
    private void FireShotRecoil(Ammo ammo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BD3 token=0x6010BD3 RVA=0xFADD80");
    }

    [Token(Token = "0x6010BD4")]
    [Address(RVA = "0xFADE80", Offset = "0xFAC880", VA = "0x180FADE80")]
    private void FireShotSound(Vector3 shotPosition, Vector3 shotDirection, Ammo ammo, BaseSoundPlayer baseSoundPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BD4 token=0x6010BD4 RVA=0xFADE80");
    }

    [Token(Token = "0x6010BD5")]
    [Address(RVA = "0xFADF60", Offset = "0xFAC960", VA = "0x180FADF60")]
    private void PlayAimingSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BD5 token=0x6010BD5 RVA=0xFADF60");
    }

    [Token(Token = "0x6010BD6")]
    [Address(RVA = "0xFAE010", Offset = "0xFACA10", VA = "0x180FAE010")]
    private void FireAnimationStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BD6 token=0x6010BD6 RVA=0xFAE010");
    }

    [Token(Token = "0x6010BD7")]
    [Address(RVA = "0xFAE2C0", Offset = "0xFACCC0", VA = "0x180FAE2C0")]
    private void UnderbarrelFireAnimationStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BD7 token=0x6010BD7 RVA=0xFAE2C0");
    }

    [Token(Token = "0x6010BD8")]
    [Address(RVA = "0xFAE400", Offset = "0xFACE00", VA = "0x180FAE400")]
    public void SetInteract(bool isInteract, int animationId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BD8 token=0x6010BD8 RVA=0xFAE400");
    }

    [Token(Token = "0x6010BD9")]
    [Address(RVA = "0xFAE4B0", Offset = "0xFACEB0", VA = "0x180FAE4B0")]
    private void SetCompassState(bool isActive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BD9 token=0x6010BD9 RVA=0xFAE4B0");
    }

    [Token(Token = "0x6010BDA")]
    [Address(RVA = "0xFAE400", Offset = "0xFACE00", VA = "0x180FAE400")]
    private void SetPickupState(bool pickup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BDA token=0x6010BDA RVA=0xFAE400");
    }

    [Token(Token = "0x6010BDB")]
    [Address(RVA = "0xFAE5B0", Offset = "0xFACFB0", VA = "0x180FAE5B0")]
    private void SetInventory(bool isOpen)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BDB token=0x6010BDB RVA=0xFAE5B0");
    }

    [Token(Token = "0x6010BDC")]
    [Address(RVA = "0xFAE6B0", Offset = "0xFAD0B0", VA = "0x180FAE6B0")]
    private void UpdateIsWeaponWithSilencer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BDC token=0x6010BDC RVA=0xFAE6B0");
    }

    [Token(Token = "0x6010BDD")]
    [Address(RVA = "0xFAE7F0", Offset = "0xFAD1F0", VA = "0x180FAE7F0", Slot = "6")]
    public void RecalculateErgonomic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BDD token=0x6010BDD RVA=0xFAE7F0");
    }

    [Token(Token = "0x6010BDE")]
    [Address(RVA = "0xFAE850", Offset = "0xFAD250", VA = "0x180FAE850")]
    private float TotalErgonomicsFunc()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BDE token=0x6010BDE RVA=0xFAE850");
    }

    [Token(Token = "0x6010BDF")]
    [Address(RVA = "0xFAE8D0", Offset = "0xFAD2D0", VA = "0x180FAE8D0")]
    private float ErgonomicWeightFunc()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BDF token=0x6010BDF RVA=0xFAE8D0");
    }

    [Token(Token = "0x6010BE0")]
    [Address(RVA = "0xFAE990", Offset = "0xFAD390", VA = "0x180FAE990")]
    private void SetBodyAnimationByWeaponType()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BE0 token=0x6010BE0 RVA=0xFAE990");
    }

    [Token(Token = "0x6010BE1")]
    [Address(RVA = "0xFAE9F0", Offset = "0xFAD3F0", VA = "0x180FAE9F0")]
    private PlayerAnimator.EWeaponAnimationType GetWeaponAnimationType()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BE1 token=0x6010BE1 RVA=0xFAE9F0");
    }

    [Token(Token = "0x6010BE2")]
    [Address(RVA = "0xFAED20", Offset = "0xFAD720", VA = "0x180FAED20")]
    private void InitUnderbarrelSoundAndVisualShotEffects(Weapon weapon, WeaponPrefab weaponPrefab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BE2 token=0x6010BE2 RVA=0xFAED20");
    }

    [Token(Token = "0x6010BE3")]
    [Address(RVA = "0xFAF110", Offset = "0xFADB10", VA = "0x180FAF110")]
    public void BlindFire(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BE3 token=0x6010BE3 RVA=0xFAF110");
    }

    [Token(Token = "0x6010BE4")]
    [Address(RVA = "0xFAF210", Offset = "0xFADC10", VA = "0x180FAF210")]
    private void ResetBlindFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BE4 token=0x6010BE4 RVA=0xFAF210");
    }

    [Token(Token = "0x6010BE5")]
    [Address(RVA = "0xFAF260", Offset = "0xFADC60", VA = "0x180FAF260")]
    public void AfterWeaponOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BE5 token=0x6010BE5 RVA=0xFAF260");
    }

    [Token(Token = "0x6010BE6")]
    [Address(RVA = "0xFAF280", Offset = "0xFADC80", VA = "0x180FAF280")]
    private int GetMaxTimeForOperation(ICommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BE6 token=0x6010BE6 RVA=0xFAF280");
    }

    [Token(Token = "0x6010BE7")]
    [Address(RVA = "0xFAF380", Offset = "0xFADD80", VA = "0x180FAF380")]
    public void SetFlagForInfoInReloadOperation(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BE7 token=0x6010BE7 RVA=0xFAF380");
    }

    [Token(Token = "0x6010BE8")]
    [Address(RVA = "0xFAF390", Offset = "0xFADD90", VA = "0x180FAF390")]
    public void DisableLightsState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BE8 token=0x6010BE8 RVA=0xFAF390");
    }

    [Token(Token = "0x6010BE9")]
    [Address(RVA = "0xFAF3F0", Offset = "0xFADDF0", VA = "0x180FAF3F0")]
    public void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BE9 token=0x6010BE9 RVA=0xFAF3F0");
    }

    [Token(Token = "0x6010BEA")]
    [Address(RVA = "0xFAF490", Offset = "0xFADE90", VA = "0x180FAF490")]
    [CompilerGenerated]
    private bool _003CCreateHandsController_003Eb__101_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BEA token=0x6010BEA RVA=0xFAF490");
    }

    [Token(Token = "0x6010BEB")]
    [Address(RVA = "0xFAF4E0", Offset = "0xFADEE0", VA = "0x180FAF4E0")]
    [CompilerGenerated]
    private bool _003CCreateHandsController_003Eb__101_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010BEB token=0x6010BEB RVA=0xFAF4E0");
    }
}
