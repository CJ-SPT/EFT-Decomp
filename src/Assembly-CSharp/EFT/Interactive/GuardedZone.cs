// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using EFT.GameTriggers;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x200354A")]
public sealed class GuardedZone : MonoBehaviour, IPhysicsTrigger, ITriggerEntity
{
    [Token(Token = "0x200354B")]
    [CompilerGenerated]
    private sealed class _003Cget_OutputTriggerIds_003Ed__18
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x40110D1")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40110D2")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x40110D3")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x40110D4")]
        [FieldOffset(Offset = "0x28")]
        public GuardedZone _003C_003E4__this;

        [Token(Token = "0x1700355A")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x60146ED")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146ED token=0x60146ED RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700355B")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60146EF")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146EF token=0x60146EF RVA=0x765DD0"); }
        }

        [Token(Token = "0x60146EA")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_OutputTriggerIds_003Ed__18(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146EA token=0x60146EA RVA=0x76B320");
        }

        [Token(Token = "0x60146EB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146EB token=0x60146EB RVA=0x6C2000");
        }

        [Token(Token = "0x60146EC")]
        [Address(RVA = "0x122D110", Offset = "0x122BB10", VA = "0x18122D110", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146EC token=0x60146EC RVA=0x122D110");
        }

        [Token(Token = "0x60146EE")]
        [Address(RVA = "0x137F410", Offset = "0x137DE10", VA = "0x18137F410", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146EE token=0x60146EE RVA=0x137F410");
        }

        [Token(Token = "0x60146F0")]
        [Address(RVA = "0x137F450", Offset = "0x137DE50", VA = "0x18137F450", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146F0 token=0x60146F0 RVA=0x137F450");
        }

        [Token(Token = "0x60146F1")]
        [Address(RVA = "0x137F450", Offset = "0x137DE50", VA = "0x18137F450", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146F1 token=0x60146F1 RVA=0x137F450");
        }
    }

    [Token(Token = "0x40110CC")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private SniperFireTargetManager _targetManager;

    [Token(Token = "0x40110CD")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private string _onGuardedPlayerHitTriggerId;

    [Token(Token = "0x40110CE")]
    [FieldOffset(Offset = "0x30")]
    private readonly HashSet<string> _guardedPlayerIds;

    [Token(Token = "0x40110CF")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private int Id__BackingField;

    [Token(Token = "0x40110D0")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly IEnumerable<string> InputTriggerIds__BackingField;

    [Token(Token = "0x17003554")]
    public int Id
    {
        [Token(Token = "0x60146DA")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060146DA nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id__BackingField;
        }
        [Token(Token = "0x60146DB")]
        [Address(RVA = "0x7C4DB0", Offset = "0x7C37B0", VA = "0x1807C4DB0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060146DB nativeRVA=0x7C4DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Id__BackingField = value;
        }
    }

    [Token(Token = "0x17003555")]
    public string Description
    {
        [Token(Token = "0x60146DC")]
        [Address(RVA = "0x137E970", Offset = "0x137D370", VA = "0x18137E970", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146DC token=0x60146DC RVA=0x137E970"); }
    }

    [Token(Token = "0x17003556")]
    public IEnumerable<string> InputTriggerIds
    {
        [Token(Token = "0x60146E2")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060146E2 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InputTriggerIds__BackingField;
        }
    }

    [Token(Token = "0x17003557")]
    public IEnumerable<string> OutputTriggerIds
    {
        [Token(Token = "0x60146E3")]
        [Address(RVA = "0x137F260", Offset = "0x137DC60", VA = "0x18137F260", Slot = "10")]
        [IteratorStateMachine(typeof(_003Cget_OutputTriggerIds_003Ed__18))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146E3 token=0x60146E3 RVA=0x137F260"); }
    }

    [Token(Token = "0x17003558")]
    public bool IsClientAuthority
    {
        [Token(Token = "0x60146E5")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "12")]
        get
        {
            // Reimplemented token=0x060146E5 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17003559")]
    public GameObject GameObject
    {
        [Token(Token = "0x60146E6")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146E6 token=0x60146E6 RVA=0x1229920"); }
    }

    [Token(Token = "0x60146DD")]
    [Address(RVA = "0x137E9B0", Offset = "0x137D3B0", VA = "0x18137E9B0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146DD token=0x60146DD RVA=0x137E9B0");
    }

    [Token(Token = "0x60146DE")]
    [Address(RVA = "0x137EAD0", Offset = "0x137D4D0", VA = "0x18137EAD0", Slot = "4")]
    public void OnTriggerEnter(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146DE token=0x60146DE RVA=0x137EAD0");
    }

    [Token(Token = "0x60146DF")]
    [Address(RVA = "0x137EC40", Offset = "0x137D640", VA = "0x18137EC40", Slot = "5")]
    public void OnTriggerExit(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146DF token=0x60146DF RVA=0x137EC40");
    }

    [Token(Token = "0x60146E0")]
    [Address(RVA = "0x137EDA0", Offset = "0x137D7A0", VA = "0x18137EDA0")]
    private void OnAnyPlayerHit(DamageInfo damageInfo, Player victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146E0 token=0x60146E0 RVA=0x137EDA0");
    }

    [Token(Token = "0x60146E1")]
    [Address(RVA = "0x137F140", Offset = "0x137DB40", VA = "0x18137F140")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146E1 token=0x60146E1 RVA=0x137F140");
    }

    [Token(Token = "0x60146E4")]
    [Address(RVA = "0x126AAC0", Offset = "0x12694C0", VA = "0x18126AAC0", Slot = "11")]
    public bool TryRenameId(string oldId, string newId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146E4 token=0x60146E4 RVA=0x126AAC0");
    }

    [Token(Token = "0x60146E7")]
    [Address(RVA = "0x137F310", Offset = "0x137DD10", VA = "0x18137F310")]
    public GuardedZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146E7 token=0x60146E7 RVA=0x137F310");
    }

    [Token(Token = "0x60146E8")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "6")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146E8 token=0x60146E8 RVA=0x8209B0");
    }

    [Token(Token = "0x60146E9")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "7")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146E9 token=0x60146E9 RVA=0x820A50");
    }
}
