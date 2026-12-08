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

[Token(Token = "0x200339A")]
public class TriggerZone : MonoBehaviour, ITriggerEntity, IPhysicsTrigger
{
    [Token(Token = "0x200339B")]
    public enum ETriggerTag
    {
        [Token(Token = "0x40108D6")]
        None,

        [Token(Token = "0x40108D7")]
        Trap,
    }

    [Token(Token = "0x200339C")]
    private enum ETriggerZoneMode
    {
        [Token(Token = "0x40108D9")]
        Enter,

        [Token(Token = "0x40108DA")]
        Exit,

        [Token(Token = "0x40108DB")]
        FirstEnter,

        [Token(Token = "0x40108DC")]
        LastExit,

        [Token(Token = "0x40108DD")]
        OnceEnter,

        [Token(Token = "0x40108DE")]
        MoveInside,
    }

    [Token(Token = "0x200339D")]
    public enum EBotPolitic
    {
        [Token(Token = "0x40108E0")]
        Default,

        [Token(Token = "0x40108E1")]
        Ignore,

        [Token(Token = "0x40108E2")]
        OnlyBots,
    }

    [Token(Token = "0x200339E")]
    [CompilerGenerated]
    private sealed class _003CMoveInsideRoutine_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40108E3")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40108E4")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40108E5")]
        [FieldOffset(Offset = "0x20")]
        public Player player;

        [Token(Token = "0x40108E6")]
        [FieldOffset(Offset = "0x28")]
        public TriggerZone _003C_003E4__this;

        [Token(Token = "0x40108E7")]
        [FieldOffset(Offset = "0x30")]
        private Vector3 _003CstartPos_003E5__2;

        [Token(Token = "0x170032E1")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x601393D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601393D token=0x601393D RVA=0x765DD0"); }
        }

        [Token(Token = "0x170032E2")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601393F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601393F token=0x601393F RVA=0x765DD0"); }
        }

        [Token(Token = "0x601393A")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CMoveInsideRoutine_003Ed__23(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601393A token=0x601393A RVA=0x6C2010");
        }

        [Token(Token = "0x601393B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601393B token=0x601393B RVA=0x6C2000");
        }

        [Token(Token = "0x601393C")]
        [Address(RVA = "0x126AEB0", Offset = "0x12698B0", VA = "0x18126AEB0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601393C token=0x601393C RVA=0x126AEB0");
        }

        [Token(Token = "0x601393E")]
        [Address(RVA = "0x126B1B0", Offset = "0x1269BB0", VA = "0x18126B1B0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601393E token=0x601393E RVA=0x126B1B0");
        }
    }

    [Token(Token = "0x200339F")]
    [CompilerGenerated]
    private sealed class _003Cget_InputTriggerIds_003Ed__28
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x40108E8")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40108E9")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x40108EA")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x170032E3")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x6013943")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013943 token=0x6013943 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170032E4")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6013945")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013945 token=0x6013945 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6013940")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_InputTriggerIds_003Ed__28(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013940 token=0x6013940 RVA=0x76B320");
        }

        [Token(Token = "0x6013941")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013941 token=0x6013941 RVA=0x6C2000");
        }

        [Token(Token = "0x6013942")]
        [Address(RVA = "0x117AC60", Offset = "0x1179660", VA = "0x18117AC60", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013942 token=0x6013942 RVA=0x117AC60");
        }

        [Token(Token = "0x6013944")]
        [Address(RVA = "0x126B1F0", Offset = "0x1269BF0", VA = "0x18126B1F0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013944 token=0x6013944 RVA=0x126B1F0");
        }

        [Token(Token = "0x6013946")]
        [Address(RVA = "0x126B230", Offset = "0x1269C30", VA = "0x18126B230", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013946 token=0x6013946 RVA=0x126B230");
        }

        [Token(Token = "0x6013947")]
        [Address(RVA = "0x126B230", Offset = "0x1269C30", VA = "0x18126B230", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013947 token=0x6013947 RVA=0x126B230");
        }
    }

    [Token(Token = "0x20033A0")]
    [CompilerGenerated]
    private sealed class _003Cget_OutputTriggerIds_003Ed__30
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x40108EB")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40108EC")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x40108ED")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x40108EE")]
        [FieldOffset(Offset = "0x28")]
        public TriggerZone _003C_003E4__this;

        [Token(Token = "0x170032E5")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x601394B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601394B token=0x601394B RVA=0x765DD0"); }
        }

        [Token(Token = "0x170032E6")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601394D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601394D token=0x601394D RVA=0x765DD0"); }
        }

        [Token(Token = "0x6013948")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_OutputTriggerIds_003Ed__30(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013948 token=0x6013948 RVA=0x76B320");
        }

        [Token(Token = "0x6013949")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013949 token=0x6013949 RVA=0x6C2000");
        }

        [Token(Token = "0x601394A")]
        [Address(RVA = "0x122D110", Offset = "0x122BB10", VA = "0x18122D110", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601394A token=0x601394A RVA=0x122D110");
        }

        [Token(Token = "0x601394C")]
        [Address(RVA = "0x126B2C0", Offset = "0x1269CC0", VA = "0x18126B2C0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601394C token=0x601394C RVA=0x126B2C0");
        }

        [Token(Token = "0x601394E")]
        [Address(RVA = "0x126B300", Offset = "0x1269D00", VA = "0x18126B300", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601394E token=0x601394E RVA=0x126B300");
        }

        [Token(Token = "0x601394F")]
        [Address(RVA = "0x126B300", Offset = "0x1269D00", VA = "0x18126B300", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601394F token=0x601394F RVA=0x126B300");
        }
    }

    [Token(Token = "0x40108CA")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip(
        "Режимы:\nEnter - любой вход в зону.\nEnter - любой выход из зоны.\nFirstEnter - первый игрок вошел в зону (сбрасывается после выхода последнего).\nLastExit - последний игрок вышел из зоны."
    )]
    [SerializeField]
    private ETriggerZoneMode _mode;

    [Token(Token = "0x40108CB")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private string _triggerId;

    [Token(Token = "0x40108CC")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private ETriggerTag _triggerTag;

    [Token(Token = "0x40108CD")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private EBotPolitic _botPolitic;

    [Token(Token = "0x40108CE")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private WildSpawnTypeSet _specificBots;

    [Token(Token = "0x40108CF")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _moveDistanceToTrigger;

    [Token(Token = "0x40108D0")]
    [FieldOffset(Offset = "0x44")]
    private float _sqrMoveDistanceToTrigger;

    [Token(Token = "0x40108D1")]
    [FieldOffset(Offset = "0x48")]
    private Dictionary<int, int> _playerInCollidersCount;

    [Token(Token = "0x40108D2")]
    [FieldOffset(Offset = "0x50")]
    private Dictionary<int, Coroutine> _playerMoveInsideCoroutines;

    [Token(Token = "0x40108D3")]
    [FieldOffset(Offset = "0x58")]
    private HashSet<int> _playersInside;

    [Token(Token = "0x40108D4")]
    [FieldOffset(Offset = "0x60")]
    private bool _wasTriggered;

    [Token(Token = "0x170032DB")]
    public ETriggerTag TriggerTag
    {
        [Token(Token = "0x6013927")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        get
        {
            // Reimplemented token=0x06013927 nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._triggerTag;
        }
    }

    [Token(Token = "0x170032DC")]
    public string Description
    {
        [Token(Token = "0x6013931")]
        [Address(RVA = "0x1268530", Offset = "0x1266F30", VA = "0x181268530", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013931 token=0x6013931 RVA=0x1268530"); }
    }

    [Token(Token = "0x170032DD")]
    public IEnumerable<string> InputTriggerIds
    {
        [Token(Token = "0x6013932")]
        [Address(RVA = "0x126A9C0", Offset = "0x12693C0", VA = "0x18126A9C0", Slot = "4")]
        [IteratorStateMachine(typeof(_003Cget_InputTriggerIds_003Ed__28))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013932 token=0x6013932 RVA=0x126A9C0"); }
    }

    [Token(Token = "0x170032DE")]
    public IEnumerable<string> OutputTriggerIds
    {
        [Token(Token = "0x6013933")]
        [Address(RVA = "0x126AA10", Offset = "0x1269410", VA = "0x18126AA10", Slot = "5")]
        [IteratorStateMachine(typeof(_003Cget_OutputTriggerIds_003Ed__30))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013933 token=0x6013933 RVA=0x126AA10"); }
    }

    [Token(Token = "0x170032DF")]
    public bool IsClientAuthority
    {
        [Token(Token = "0x6013935")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get
        {
            // Reimplemented token=0x06013935 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170032E0")]
    public GameObject GameObject
    {
        [Token(Token = "0x6013936")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013936 token=0x6013936 RVA=0x1229920"); }
    }

    [Token(Token = "0x6013928")]
    [Address(RVA = "0x1269AA0", Offset = "0x12684A0", VA = "0x181269AA0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013928 token=0x6013928 RVA=0x1269AA0");
    }

    [Token(Token = "0x6013929")]
    [Address(RVA = "0x1269AB0", Offset = "0x12684B0", VA = "0x181269AB0", Slot = "9")]
    public void OnTriggerEnter(Collider other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013929 token=0x6013929 RVA=0x1269AB0");
    }

    [Token(Token = "0x601392A")]
    [Address(RVA = "0x1269CB0", Offset = "0x12686B0", VA = "0x181269CB0", Slot = "10")]
    public void OnTriggerExit(Collider other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601392A token=0x601392A RVA=0x1269CB0");
    }

    [Token(Token = "0x601392B")]
    [Address(RVA = "0x1269E90", Offset = "0x1268890", VA = "0x181269E90")]
    private bool ShouldIgnorePlayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601392B token=0x601392B RVA=0x1269E90");
    }

    [Token(Token = "0x601392C")]
    [Address(RVA = "0x1269FB0", Offset = "0x12689B0", VA = "0x181269FB0")]
    private void OnTriggerEnterAuthority(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601392C token=0x601392C RVA=0x1269FB0");
    }

    [Token(Token = "0x601392D")]
    [Address(RVA = "0x126A410", Offset = "0x1268E10", VA = "0x18126A410")]
    private void OnTriggerExitAuthority(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601392D token=0x601392D RVA=0x126A410");
    }

    [Token(Token = "0x601392E")]
    [Address(RVA = "0x126A6D0", Offset = "0x12690D0", VA = "0x18126A6D0")]
    private bool IgnorePlayerByBotPolitic(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601392E token=0x601392E RVA=0x126A6D0");
    }

    [Token(Token = "0x601392F")]
    [Address(RVA = "0x126A800", Offset = "0x1269200", VA = "0x18126A800")]
    [IteratorStateMachine(typeof(_003CMoveInsideRoutine_003Ed__23))]
    private IEnumerator MoveInsideRoutine(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601392F token=0x601392F RVA=0x126A800");
    }

    [Token(Token = "0x6013930")]
    [Address(RVA = "0x126A900", Offset = "0x1269300", VA = "0x18126A900")]
    private void EmitEvent(Player player, string trigger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013930 token=0x6013930 RVA=0x126A900");
    }

    [Token(Token = "0x6013934")]
    [Address(RVA = "0x126AAC0", Offset = "0x12694C0", VA = "0x18126AAC0", Slot = "6")]
    public bool TryRenameId(string oldId, string newId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013934 token=0x6013934 RVA=0x126AAC0");
    }

    [Token(Token = "0x6013937")]
    [Address(RVA = "0x126AB50", Offset = "0x1269550", VA = "0x18126AB50")]
    public TriggerZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013937 token=0x6013937 RVA=0x126AB50");
    }

    [Token(Token = "0x6013938")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "11")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013938 token=0x6013938 RVA=0x8209B0");
    }

    [Token(Token = "0x6013939")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "12")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013939 token=0x6013939 RVA=0x820A50");
    }
}
