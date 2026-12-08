// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GameTriggers;

[Token(Token = "0x2003396")]
public sealed class TriggerTakeWeaponInHandsZone : MonoBehaviour, ITriggerEntity, IPhysicsTrigger
{
    [Token(Token = "0x2003397")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x40108C1")]
        [FieldOffset(Offset = "0x10")]
        public TriggerTakeWeaponInHandsZone _003C_003E4__this;

        [Token(Token = "0x40108C2")]
        [FieldOffset(Offset = "0x18")]
        public Player player;

        [Token(Token = "0x6013915")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013915 token=0x6013915 RVA=0x6C2000");
        }

        [Token(Token = "0x6013916")]
        [Address(RVA = "0x1269790", Offset = "0x1268190", VA = "0x181269790")]
        internal void _003COnTriggerEnterAuthority_003Eb__0(Player.AbstractHandsController oldCtrl, Player.AbstractHandsController newCtrl)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013916 token=0x6013916 RVA=0x1269790");
        }
    }

    [Token(Token = "0x2003398")]
    [CompilerGenerated]
    private sealed class _003Cget_InputTriggerIds_003Ed__13
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x40108C3")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40108C4")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x40108C5")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x170032D7")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x601391A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601391A token=0x601391A RVA=0x765DD0"); }
        }

        [Token(Token = "0x170032D8")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601391C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601391C token=0x601391C RVA=0x765DD0"); }
        }

        [Token(Token = "0x6013917")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_InputTriggerIds_003Ed__13(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013917 token=0x6013917 RVA=0x76B320");
        }

        [Token(Token = "0x6013918")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013918 token=0x6013918 RVA=0x6C2000");
        }

        [Token(Token = "0x6013919")]
        [Address(RVA = "0x117AC60", Offset = "0x1179660", VA = "0x18117AC60", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013919 token=0x6013919 RVA=0x117AC60");
        }

        [Token(Token = "0x601391B")]
        [Address(RVA = "0x12698C0", Offset = "0x12682C0", VA = "0x1812698C0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601391B token=0x601391B RVA=0x12698C0");
        }

        [Token(Token = "0x601391D")]
        [Address(RVA = "0x1269900", Offset = "0x1268300", VA = "0x181269900", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601391D token=0x601391D RVA=0x1269900");
        }

        [Token(Token = "0x601391E")]
        [Address(RVA = "0x1269900", Offset = "0x1268300", VA = "0x181269900", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601391E token=0x601391E RVA=0x1269900");
        }
    }

    [Token(Token = "0x2003399")]
    [CompilerGenerated]
    private sealed class _003Cget_OutputTriggerIds_003Ed__15
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x40108C6")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40108C7")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x40108C8")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x40108C9")]
        [FieldOffset(Offset = "0x28")]
        public TriggerTakeWeaponInHandsZone _003C_003E4__this;

        [Token(Token = "0x170032D9")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x6013922")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013922 token=0x6013922 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170032DA")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6013924")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013924 token=0x6013924 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601391F")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_OutputTriggerIds_003Ed__15(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601391F token=0x601391F RVA=0x76B320");
        }

        [Token(Token = "0x6013920")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013920 token=0x6013920 RVA=0x6C2000");
        }

        [Token(Token = "0x6013921")]
        [Address(RVA = "0x1229930", Offset = "0x1228330", VA = "0x181229930", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013921 token=0x6013921 RVA=0x1229930");
        }

        [Token(Token = "0x6013923")]
        [Address(RVA = "0x1269990", Offset = "0x1268390", VA = "0x181269990", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013923 token=0x6013923 RVA=0x1269990");
        }

        [Token(Token = "0x6013925")]
        [Address(RVA = "0x12699D0", Offset = "0x12683D0", VA = "0x1812699D0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013925 token=0x6013925 RVA=0x12699D0");
        }

        [Token(Token = "0x6013926")]
        [Address(RVA = "0x12699D0", Offset = "0x12683D0", VA = "0x1812699D0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013926 token=0x6013926 RVA=0x12699D0");
        }
    }

    [Token(Token = "0x40108BE")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private string _triggerId;

    [Token(Token = "0x40108BF")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private TriggerZone.EBotPolitic _botPolitic;

    [Token(Token = "0x40108C0")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<Player, Action<Player.AbstractHandsController, Player.AbstractHandsController>> _handlers;

    [Token(Token = "0x170032D2")]
    public string Description
    {
        [Token(Token = "0x601390C")]
        [Address(RVA = "0x1268530", Offset = "0x1266F30", VA = "0x181268530", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601390C token=0x601390C RVA=0x1268530"); }
    }

    [Token(Token = "0x170032D3")]
    public IEnumerable<string> InputTriggerIds
    {
        [Token(Token = "0x601390D")]
        [Address(RVA = "0x1269590", Offset = "0x1267F90", VA = "0x181269590", Slot = "4")]
        [IteratorStateMachine(typeof(_003Cget_InputTriggerIds_003Ed__13))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601390D token=0x601390D RVA=0x1269590"); }
    }

    [Token(Token = "0x170032D4")]
    public IEnumerable<string> OutputTriggerIds
    {
        [Token(Token = "0x601390E")]
        [Address(RVA = "0x12695E0", Offset = "0x1267FE0", VA = "0x1812695E0", Slot = "5")]
        [IteratorStateMachine(typeof(_003Cget_OutputTriggerIds_003Ed__15))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601390E token=0x601390E RVA=0x12695E0"); }
    }

    [Token(Token = "0x170032D5")]
    public bool IsClientAuthority
    {
        [Token(Token = "0x6013910")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get
        {
            // Reimplemented token=0x06013910 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170032D6")]
    public GameObject GameObject
    {
        [Token(Token = "0x6013911")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013911 token=0x6013911 RVA=0x1229920"); }
    }

    [Token(Token = "0x6013905")]
    [Address(RVA = "0x1268B30", Offset = "0x1267530", VA = "0x181268B30", Slot = "9")]
    public void OnTriggerEnter(Collider other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013905 token=0x6013905 RVA=0x1268B30");
    }

    [Token(Token = "0x6013906")]
    [Address(RVA = "0x1268CE0", Offset = "0x12676E0", VA = "0x181268CE0", Slot = "10")]
    public void OnTriggerExit(Collider other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013906 token=0x6013906 RVA=0x1268CE0");
    }

    [Token(Token = "0x6013907")]
    [Address(RVA = "0x1268F20", Offset = "0x1267920", VA = "0x181268F20")]
    private bool ShouldIgnorePlayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013907 token=0x6013907 RVA=0x1268F20");
    }

    [Token(Token = "0x6013908")]
    [Address(RVA = "0x12690E0", Offset = "0x1267AE0", VA = "0x1812690E0")]
    private void OnTriggerEnterAuthority(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013908 token=0x6013908 RVA=0x12690E0");
    }

    [Token(Token = "0x6013909")]
    [Address(RVA = "0x1269300", Offset = "0x1267D00", VA = "0x181269300")]
    private void OnTriggerExitAuthority(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013909 token=0x6013909 RVA=0x1269300");
    }

    [Token(Token = "0x601390A")]
    [Address(RVA = "0x12693B0", Offset = "0x1267DB0", VA = "0x1812693B0")]
    private void PlayerOnOnHandsControllerChanged(Player player, Player.AbstractHandsController _, Player.AbstractHandsController newCtrl)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601390A token=0x601390A RVA=0x12693B0");
    }

    [Token(Token = "0x601390B")]
    [Address(RVA = "0x12694D0", Offset = "0x1267ED0", VA = "0x1812694D0")]
    private void EmitEvent(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601390B token=0x601390B RVA=0x12694D0");
    }

    [Token(Token = "0x601390F")]
    [Address(RVA = "0x1265CF0", Offset = "0x12646F0", VA = "0x181265CF0", Slot = "6")]
    public bool TryRenameId(string oldId, string newId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601390F token=0x601390F RVA=0x1265CF0");
    }

    [Token(Token = "0x6013912")]
    [Address(RVA = "0x1269690", Offset = "0x1268090", VA = "0x181269690")]
    public TriggerTakeWeaponInHandsZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013912 token=0x6013912 RVA=0x1269690");
    }

    [Token(Token = "0x6013913")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "11")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013913 token=0x6013913 RVA=0x8209B0");
    }

    [Token(Token = "0x6013914")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "12")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013914 token=0x6013914 RVA=0x820A50");
    }
}
