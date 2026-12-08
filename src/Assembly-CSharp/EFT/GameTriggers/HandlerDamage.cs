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

[Token(Token = "0x2003312")]
public class HandlerDamage : MonoBehaviour, ITriggerEntity
{
    [Token(Token = "0x2003313")]
    [CompilerGenerated]
    private sealed class _003CDamageCoroutine_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40106CF")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40106D0")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40106D1")]
        [FieldOffset(Offset = "0x20")]
        public HandlerDamage _003C_003E4__this;

        [Token(Token = "0x40106D2")]
        [FieldOffset(Offset = "0x28")]
        public TriggersModule triggersModule;

        [Token(Token = "0x40106D3")]
        [FieldOffset(Offset = "0x30")]
        public TriggerEvent triggerEvent;

        [Token(Token = "0x40106D4")]
        [FieldOffset(Offset = "0x38")]
        private int _003CdamageCount_003E5__2;

        [Token(Token = "0x40106D5")]
        [FieldOffset(Offset = "0x3C")]
        private int _003Ci_003E5__3;

        [Token(Token = "0x17003202")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60135E9")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135E9 token=0x60135E9 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003203")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60135EB")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135EB token=0x60135EB RVA=0x765DD0"); }
        }

        [Token(Token = "0x60135E6")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CDamageCoroutine_003Ed__23(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135E6 token=0x60135E6 RVA=0x6C2010");
        }

        [Token(Token = "0x60135E7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135E7 token=0x60135E7 RVA=0x6C2000");
        }

        [Token(Token = "0x60135E8")]
        [Address(RVA = "0x1230AB0", Offset = "0x122F4B0", VA = "0x181230AB0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135E8 token=0x60135E8 RVA=0x1230AB0");
        }

        [Token(Token = "0x60135EA")]
        [Address(RVA = "0x1230BE0", Offset = "0x122F5E0", VA = "0x181230BE0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135EA token=0x60135EA RVA=0x1230BE0");
        }
    }

    [Token(Token = "0x2003314")]
    [CompilerGenerated]
    private sealed class _003Cget_InputTriggerIds_003Ed__11
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x40106D6")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40106D7")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x40106D8")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x40106D9")]
        [FieldOffset(Offset = "0x28")]
        public HandlerDamage _003C_003E4__this;

        [Token(Token = "0x17003204")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x60135EF")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135EF token=0x60135EF RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003205")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60135F1")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135F1 token=0x60135F1 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60135EC")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_InputTriggerIds_003Ed__11(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135EC token=0x60135EC RVA=0x76B320");
        }

        [Token(Token = "0x60135ED")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135ED token=0x60135ED RVA=0x6C2000");
        }

        [Token(Token = "0x60135EE")]
        [Address(RVA = "0x1230C20", Offset = "0x122F620", VA = "0x181230C20", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135EE token=0x60135EE RVA=0x1230C20");
        }

        [Token(Token = "0x60135F0")]
        [Address(RVA = "0x1230D40", Offset = "0x122F740", VA = "0x181230D40", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135F0 token=0x60135F0 RVA=0x1230D40");
        }

        [Token(Token = "0x60135F2")]
        [Address(RVA = "0x1230D80", Offset = "0x122F780", VA = "0x181230D80", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135F2 token=0x60135F2 RVA=0x1230D80");
        }

        [Token(Token = "0x60135F3")]
        [Address(RVA = "0x1230D80", Offset = "0x122F780", VA = "0x181230D80", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135F3 token=0x60135F3 RVA=0x1230D80");
        }
    }

    [Token(Token = "0x2003315")]
    [CompilerGenerated]
    private sealed class _003Cget_OutputTriggerIds_003Ed__14
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x40106DA")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40106DB")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x40106DC")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x17003206")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x60135F7")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135F7 token=0x60135F7 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003207")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60135F9")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135F9 token=0x60135F9 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60135F4")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_OutputTriggerIds_003Ed__14(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135F4 token=0x60135F4 RVA=0x76B320");
        }

        [Token(Token = "0x60135F5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135F5 token=0x60135F5 RVA=0x6C2000");
        }

        [Token(Token = "0x60135F6")]
        [Address(RVA = "0x117AC60", Offset = "0x1179660", VA = "0x18117AC60", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135F6 token=0x60135F6 RVA=0x117AC60");
        }

        [Token(Token = "0x60135F8")]
        [Address(RVA = "0x1230E50", Offset = "0x122F850", VA = "0x181230E50", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135F8 token=0x60135F8 RVA=0x1230E50");
        }

        [Token(Token = "0x60135FA")]
        [Address(RVA = "0x1230E90", Offset = "0x122F890", VA = "0x181230E90", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135FA token=0x60135FA RVA=0x1230E90");
        }

        [Token(Token = "0x60135FB")]
        [Address(RVA = "0x1230E90", Offset = "0x122F890", VA = "0x181230E90", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135FB token=0x60135FB RVA=0x1230E90");
        }
    }

    [Token(Token = "0x40106C9")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    protected string _triggerIdStartDamage;

    [Token(Token = "0x40106CA")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    protected string _triggerIdFinishDamage;

    [Token(Token = "0x40106CB")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private DamageData[] _damage;

    [Token(Token = "0x40106CC")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private int _damageCount;

    [Token(Token = "0x40106CD")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _damageSecondsInterval;

    [Token(Token = "0x40106CE")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private string _configurationId;

    [Token(Token = "0x170031FC")]
    public string ConfigurationId
    {
        [Token(Token = "0x60135D9")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x060135D9 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._configurationId;
        }
    }

    [Token(Token = "0x170031FD")]
    public DamageData[] DamageData
    {
        [Token(Token = "0x60135DA")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060135DA nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._damage;
        }
    }

    [Token(Token = "0x170031FE")]
    public IEnumerable<string> InputTriggerIds
    {
        [Token(Token = "0x60135DB")]
        [Address(RVA = "0x1230160", Offset = "0x122EB60", VA = "0x181230160", Slot = "4")]
        [IteratorStateMachine(typeof(_003Cget_InputTriggerIds_003Ed__11))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135DB token=0x60135DB RVA=0x1230160"); }
    }

    [Token(Token = "0x170031FF")]
    public IEnumerable<string> OutputTriggerIds
    {
        [Token(Token = "0x60135DD")]
        [Address(RVA = "0x1230310", Offset = "0x122ED10", VA = "0x181230310", Slot = "5")]
        [IteratorStateMachine(typeof(_003Cget_OutputTriggerIds_003Ed__14))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135DD token=0x60135DD RVA=0x1230310"); }
    }

    [Token(Token = "0x17003200")]
    public bool IsClientAuthority
    {
        [Token(Token = "0x60135DE")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get
        {
            // Reimplemented token=0x060135DE nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17003201")]
    public GameObject GameObject
    {
        [Token(Token = "0x60135DF")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135DF token=0x60135DF RVA=0x1229920"); }
    }

    [Token(Token = "0x60135DC")]
    [Address(RVA = "0x1230210", Offset = "0x122EC10", VA = "0x181230210", Slot = "6")]
    public bool TryRenameId(string oldId, string newId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135DC token=0x60135DC RVA=0x1230210");
    }

    [Token(Token = "0x60135E0")]
    [Address(RVA = "0x1230360", Offset = "0x122ED60", VA = "0x181230360")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135E0 token=0x60135E0 RVA=0x1230360");
    }

    [Token(Token = "0x60135E1")]
    [Address(RVA = "0x12304E0", Offset = "0x122EEE0", VA = "0x1812304E0")]
    public static bool TryOverrideDamage(string configurationId, out DamageData[] damage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135E1 token=0x60135E1 RVA=0x12304E0");
    }

    [Token(Token = "0x60135E2")]
    [Address(RVA = "0x1230690", Offset = "0x122F090", VA = "0x181230690")]
    private void OnTriggerStartDamage(TriggerEvent triggerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135E2 token=0x60135E2 RVA=0x1230690");
    }

    [Token(Token = "0x60135E3")]
    [Address(RVA = "0xE86D40", Offset = "0xE85740", VA = "0x180E86D40")]
    private void OnTriggerFinishDamage(TriggerEvent triggerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135E3 token=0x60135E3 RVA=0xE86D40");
    }

    [Token(Token = "0x60135E4")]
    [Address(RVA = "0x1230900", Offset = "0x122F300", VA = "0x181230900")]
    [IteratorStateMachine(typeof(_003CDamageCoroutine_003Ed__23))]
    private IEnumerator DamageCoroutine(TriggersModule triggersModule, TriggerEvent triggerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135E4 token=0x60135E4 RVA=0x1230900");
    }

    [Token(Token = "0x60135E5")]
    [Address(RVA = "0x1230A60", Offset = "0x122F460", VA = "0x181230A60")]
    public HandlerDamage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135E5 token=0x60135E5 RVA=0x1230A60");
    }
}
