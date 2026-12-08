// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using EFT.GlobalEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GameTriggers;

[Token(Token = "0x2003393")]
public class TriggerRallyZone : MonoBehaviour, ITriggerEntity, IPhysicsTrigger
{
    [Token(Token = "0x2003394")]
    [CompilerGenerated]
    private sealed class _003Cget_InputTriggerIds_003Ed__24
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x40108B7")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40108B8")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x40108B9")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x170032CE")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x60138F8")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138F8 token=0x60138F8 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170032CF")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60138FA")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138FA token=0x60138FA RVA=0x765DD0"); }
        }

        [Token(Token = "0x60138F5")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_InputTriggerIds_003Ed__24(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138F5 token=0x60138F5 RVA=0x76B320");
        }

        [Token(Token = "0x60138F6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138F6 token=0x60138F6 RVA=0x6C2000");
        }

        [Token(Token = "0x60138F7")]
        [Address(RVA = "0x117AC60", Offset = "0x1179660", VA = "0x18117AC60", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138F7 token=0x60138F7 RVA=0x117AC60");
        }

        [Token(Token = "0x60138F9")]
        [Address(RVA = "0x1268950", Offset = "0x1267350", VA = "0x181268950", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138F9 token=0x60138F9 RVA=0x1268950");
        }

        [Token(Token = "0x60138FB")]
        [Address(RVA = "0x1268990", Offset = "0x1267390", VA = "0x181268990", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138FB token=0x60138FB RVA=0x1268990");
        }

        [Token(Token = "0x60138FC")]
        [Address(RVA = "0x1268990", Offset = "0x1267390", VA = "0x181268990", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138FC token=0x60138FC RVA=0x1268990");
        }
    }

    [Token(Token = "0x2003395")]
    [CompilerGenerated]
    private sealed class _003Cget_OutputTriggerIds_003Ed__26
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x40108BA")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40108BB")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x40108BC")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x40108BD")]
        [FieldOffset(Offset = "0x28")]
        public TriggerRallyZone _003C_003E4__this;

        [Token(Token = "0x170032D0")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x6013900")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013900 token=0x6013900 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170032D1")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6013902")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013902 token=0x6013902 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60138FD")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_OutputTriggerIds_003Ed__26(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138FD token=0x60138FD RVA=0x76B320");
        }

        [Token(Token = "0x60138FE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138FE token=0x60138FE RVA=0x6C2000");
        }

        [Token(Token = "0x60138FF")]
        [Address(RVA = "0x1229930", Offset = "0x1228330", VA = "0x181229930", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138FF token=0x60138FF RVA=0x1229930");
        }

        [Token(Token = "0x6013901")]
        [Address(RVA = "0x1268A20", Offset = "0x1267420", VA = "0x181268A20", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013901 token=0x6013901 RVA=0x1268A20");
        }

        [Token(Token = "0x6013903")]
        [Address(RVA = "0x1268A60", Offset = "0x1267460", VA = "0x181268A60", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013903 token=0x6013903 RVA=0x1268A60");
        }

        [Token(Token = "0x6013904")]
        [Address(RVA = "0x1268A60", Offset = "0x1267460", VA = "0x181268A60", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013904 token=0x6013904 RVA=0x1268A60");
        }
    }

    [Token(Token = "0x40108AF")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private string _triggerId;

    [Token(Token = "0x40108B0")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private string _objectivePanelText;

    [Token(Token = "0x40108B1")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<int, int> _playerInCollidersCount;

    [Token(Token = "0x40108B2")]
    [FieldOffset(Offset = "0x38")]
    private readonly HashSet<int> _playersInside;

    [Token(Token = "0x40108B3")]
    [FieldOffset(Offset = "0x40")]
    private bool _wasTriggered;

    [Token(Token = "0x40108B4")]
    [FieldOffset(Offset = "0x44")]
    private int _zoneIdHash;

    [Token(Token = "0x40108B5")]
    [FieldOffset(Offset = "0x48")]
    private bool _localPlayerInZone;

    [Token(Token = "0x40108B6")]
    [FieldOffset(Offset = "0x50")]
    private Action _eventUnsubscribe;

    [Token(Token = "0x170032C9")]
    public string Description
    {
        [Token(Token = "0x60138EC")]
        [Address(RVA = "0x1268530", Offset = "0x1266F30", VA = "0x181268530", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138EC token=0x60138EC RVA=0x1268530"); }
    }

    [Token(Token = "0x170032CA")]
    public IEnumerable<string> InputTriggerIds
    {
        [Token(Token = "0x60138ED")]
        [Address(RVA = "0x1268560", Offset = "0x1266F60", VA = "0x181268560", Slot = "4")]
        [IteratorStateMachine(typeof(_003Cget_InputTriggerIds_003Ed__24))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138ED token=0x60138ED RVA=0x1268560"); }
    }

    [Token(Token = "0x170032CB")]
    public IEnumerable<string> OutputTriggerIds
    {
        [Token(Token = "0x60138EE")]
        [Address(RVA = "0x12685B0", Offset = "0x1266FB0", VA = "0x1812685B0", Slot = "5")]
        [IteratorStateMachine(typeof(_003Cget_OutputTriggerIds_003Ed__26))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138EE token=0x60138EE RVA=0x12685B0"); }
    }

    [Token(Token = "0x170032CC")]
    public bool IsClientAuthority
    {
        [Token(Token = "0x60138F0")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get
        {
            // Reimplemented token=0x060138F0 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170032CD")]
    public GameObject GameObject
    {
        [Token(Token = "0x60138F1")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138F1 token=0x60138F1 RVA=0x1229920"); }
    }

    [Token(Token = "0x60138DF")]
    [Address(RVA = "0x12670D0", Offset = "0x1265AD0", VA = "0x1812670D0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138DF token=0x60138DF RVA=0x12670D0");
    }

    [Token(Token = "0x60138E0")]
    [Address(RVA = "0x12672A0", Offset = "0x1265CA0", VA = "0x1812672A0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138E0 token=0x60138E0 RVA=0x12672A0");
    }

    [Token(Token = "0x60138E1")]
    [Address(RVA = "0x1267360", Offset = "0x1265D60", VA = "0x181267360", Slot = "9")]
    public void OnTriggerEnter(Collider other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138E1 token=0x60138E1 RVA=0x1267360");
    }

    [Token(Token = "0x60138E2")]
    [Address(RVA = "0x12676C0", Offset = "0x12660C0", VA = "0x1812676C0", Slot = "10")]
    public void OnTriggerExit(Collider other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138E2 token=0x60138E2 RVA=0x12676C0");
    }

    [Token(Token = "0x60138E3")]
    [Address(RVA = "0x1267A40", Offset = "0x1266440", VA = "0x181267A40")]
    private void OnEnterAuthority(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138E3 token=0x60138E3 RVA=0x1267A40");
    }

    [Token(Token = "0x60138E4")]
    [Address(RVA = "0x1267BC0", Offset = "0x12665C0", VA = "0x181267BC0")]
    private void OnExitAuthority(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138E4 token=0x60138E4 RVA=0x1267BC0");
    }

    [Token(Token = "0x60138E5")]
    [Address(RVA = "0x1267D20", Offset = "0x1266720", VA = "0x181267D20")]
    private void OnPlayerDead(Player deadPlayer, IPlayer aggressor, DamageInfo damageInfo, EBodyPart part)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138E5 token=0x60138E5 RVA=0x1267D20");
    }

    [Token(Token = "0x60138E6")]
    [Address(RVA = "0x1267F00", Offset = "0x1266900", VA = "0x181267F00")]
    private bool HasAuthority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138E6 token=0x60138E6 RVA=0x1267F00");
    }

    [Token(Token = "0x60138E7")]
    [Address(RVA = "0x1267FC0", Offset = "0x12669C0", VA = "0x181267FC0")]
    private int GetAliveHumanPlayerCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138E7 token=0x60138E7 RVA=0x1267FC0");
    }

    [Token(Token = "0x60138E8")]
    [Address(RVA = "0x1268170", Offset = "0x1266B70", VA = "0x181268170")]
    private void EmitZoneUpdateEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138E8 token=0x60138E8 RVA=0x1268170");
    }

    [Token(Token = "0x60138E9")]
    [Address(RVA = "0x1268230", Offset = "0x1266C30", VA = "0x181268230")]
    private void CheckAllPlayersInZone(int originPlayerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138E9 token=0x60138E9 RVA=0x1268230");
    }

    [Token(Token = "0x60138EA")]
    [Address(RVA = "0x1268340", Offset = "0x1266D40", VA = "0x181268340")]
    private void OnZoneUpdate(RallyZoneUpdateEvent data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138EA token=0x60138EA RVA=0x1268340");
    }

    [Token(Token = "0x60138EB")]
    [Address(RVA = "0x1268480", Offset = "0x1266E80", VA = "0x181268480")]
    private void EmitTrigger(int originPlayerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138EB token=0x60138EB RVA=0x1268480");
    }

    [Token(Token = "0x60138EF")]
    [Address(RVA = "0x1268660", Offset = "0x1267060", VA = "0x181268660", Slot = "6")]
    public bool TryRenameId(string oldId, string newId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138EF token=0x60138EF RVA=0x1268660");
    }

    [Token(Token = "0x60138F2")]
    [Address(RVA = "0x1268750", Offset = "0x1267150", VA = "0x181268750")]
    public TriggerRallyZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138F2 token=0x60138F2 RVA=0x1268750");
    }

    [Token(Token = "0x60138F3")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "11")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138F3 token=0x60138F3 RVA=0x8209B0");
    }

    [Token(Token = "0x60138F4")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "12")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138F4 token=0x60138F4 RVA=0x820A50");
    }
}
