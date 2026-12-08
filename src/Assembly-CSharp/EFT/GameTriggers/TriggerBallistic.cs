// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GameTriggers;

[Token(Token = "0x2003387")]
public class TriggerBallistic : MonoBehaviour, ITriggerEntity
{
    [Token(Token = "0x2003388")]
    [Flags]
    protected enum ETriggerCause
    {
        [Token(Token = "0x401088D")]
        BallisticHit = 1,

        [Token(Token = "0x401088E")]
        Explosion = 2,
    }

    [Token(Token = "0x2003389")]
    [CompilerGenerated]
    private sealed class _003Cget_InputTriggerIds_003Ed__18
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x401088F")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010890")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x4010891")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x170032B5")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x601389E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601389E token=0x601389E RVA=0x765DD0"); }
        }

        [Token(Token = "0x170032B6")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60138A0")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138A0 token=0x60138A0 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601389B")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_InputTriggerIds_003Ed__18(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601389B token=0x601389B RVA=0x76B320");
        }

        [Token(Token = "0x601389C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601389C token=0x601389C RVA=0x6C2000");
        }

        [Token(Token = "0x601389D")]
        [Address(RVA = "0x117AC60", Offset = "0x1179660", VA = "0x18117AC60", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601389D token=0x601389D RVA=0x117AC60");
        }

        [Token(Token = "0x601389F")]
        [Address(RVA = "0x1265DE0", Offset = "0x12647E0", VA = "0x181265DE0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601389F token=0x601389F RVA=0x1265DE0");
        }

        [Token(Token = "0x60138A1")]
        [Address(RVA = "0x1265E20", Offset = "0x1264820", VA = "0x181265E20", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138A1 token=0x60138A1 RVA=0x1265E20");
        }

        [Token(Token = "0x60138A2")]
        [Address(RVA = "0x1265E20", Offset = "0x1264820", VA = "0x181265E20", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138A2 token=0x60138A2 RVA=0x1265E20");
        }
    }

    [Token(Token = "0x200338A")]
    [CompilerGenerated]
    private sealed class _003Cget_OutputTriggerIds_003Ed__20
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4010892")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010893")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x4010894")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4010895")]
        [FieldOffset(Offset = "0x28")]
        public TriggerBallistic _003C_003E4__this;

        [Token(Token = "0x170032B7")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x60138A6")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138A6 token=0x60138A6 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170032B8")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60138A8")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138A8 token=0x60138A8 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60138A3")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_OutputTriggerIds_003Ed__20(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138A3 token=0x60138A3 RVA=0x76B320");
        }

        [Token(Token = "0x60138A4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138A4 token=0x60138A4 RVA=0x6C2000");
        }

        [Token(Token = "0x60138A5")]
        [Address(RVA = "0x1229930", Offset = "0x1228330", VA = "0x181229930", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138A5 token=0x60138A5 RVA=0x1229930");
        }

        [Token(Token = "0x60138A7")]
        [Address(RVA = "0x1265EB0", Offset = "0x12648B0", VA = "0x181265EB0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138A7 token=0x60138A7 RVA=0x1265EB0");
        }

        [Token(Token = "0x60138A9")]
        [Address(RVA = "0x1265EF0", Offset = "0x12648F0", VA = "0x181265EF0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138A9 token=0x60138A9 RVA=0x1265EF0");
        }

        [Token(Token = "0x60138AA")]
        [Address(RVA = "0x1265EF0", Offset = "0x12648F0", VA = "0x181265EF0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138AA token=0x60138AA RVA=0x1265EF0");
        }
    }

    [Token(Token = "0x4010885")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private string _triggerId;

    [Token(Token = "0x4010886")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    protected BallisticCollider _targetCollider;

    [Token(Token = "0x4010887")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private bool _once;

    [Token(Token = "0x4010888")]
    [FieldOffset(Offset = "0x31")]
    [SerializeField]
    private bool _canBreakByKnife;

    [Token(Token = "0x4010889")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _damageThreshold;

    [Token(Token = "0x401088A")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private ETriggerCause _triggerCause;

    [Token(Token = "0x401088B")]
    [FieldOffset(Offset = "0x3C")]
    private bool _isDone;

    [Token(Token = "0x170032B1")]
    public IEnumerable<string> InputTriggerIds
    {
        [Token(Token = "0x6013895")]
        [Address(RVA = "0x1265BF0", Offset = "0x12645F0", VA = "0x181265BF0", Slot = "4")]
        [IteratorStateMachine(typeof(_003Cget_InputTriggerIds_003Ed__18))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013895 token=0x6013895 RVA=0x1265BF0"); }
    }

    [Token(Token = "0x170032B2")]
    public IEnumerable<string> OutputTriggerIds
    {
        [Token(Token = "0x6013896")]
        [Address(RVA = "0x1265C40", Offset = "0x1264640", VA = "0x181265C40", Slot = "5")]
        [IteratorStateMachine(typeof(_003Cget_OutputTriggerIds_003Ed__20))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013896 token=0x6013896 RVA=0x1265C40"); }
    }

    [Token(Token = "0x170032B3")]
    public GameObject GameObject
    {
        [Token(Token = "0x6013898")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013898 token=0x6013898 RVA=0x1229920"); }
    }

    [Token(Token = "0x170032B4")]
    public bool IsClientAuthority
    {
        [Token(Token = "0x6013899")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
        get
        {
            // Reimplemented token=0x06013899 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x601388C")]
    [Address(RVA = "0x1264AB0", Offset = "0x12634B0", VA = "0x181264AB0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601388C token=0x601388C RVA=0x1264AB0");
    }

    [Token(Token = "0x601388D")]
    [Address(RVA = "0x1264DC0", Offset = "0x12637C0", VA = "0x181264DC0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601388D token=0x601388D RVA=0x1264DC0");
    }

    [Token(Token = "0x601388E")]
    [Address(RVA = "0x12650A0", Offset = "0x1263AA0", VA = "0x1812650A0")]
    protected bool HasCause(ETriggerCause cause)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601388E token=0x601388E RVA=0x12650A0");
    }

    [Token(Token = "0x601388F")]
    [Address(RVA = "0x12650B0", Offset = "0x1263AB0", VA = "0x1812650B0", Slot = "9")]
    protected virtual bool CanProceed(Vector3 hitPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601388F token=0x601388F RVA=0x12650B0");
    }

    [Token(Token = "0x6013890")]
    [Address(RVA = "0x12651B0", Offset = "0x1263BB0", VA = "0x1812651B0", Slot = "10")]
    protected virtual void OnExplosion(Vector3 explosionPos, float maxDist, int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013890 token=0x6013890 RVA=0x12651B0");
    }

    [Token(Token = "0x6013891")]
    [Address(RVA = "0x12656A0", Offset = "0x12640A0", VA = "0x1812656A0")]
    private void OnBallisticHit(DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013891 token=0x6013891 RVA=0x12656A0");
    }

    [Token(Token = "0x6013892")]
    [Address(RVA = "0x1265950", Offset = "0x1264350", VA = "0x181265950")]
    protected bool IsCausedByMainPlayer(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013892 token=0x6013892 RVA=0x1265950");
    }

    [Token(Token = "0x6013893")]
    [Address(RVA = "0x1265A40", Offset = "0x1264440", VA = "0x181265A40")]
    private bool IsCausedByMainPlayer(IObserverToPlayerBridge player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013893 token=0x6013893 RVA=0x1265A40");
    }

    [Token(Token = "0x6013894")]
    [Address(RVA = "0x1265AC0", Offset = "0x12644C0", VA = "0x181265AC0")]
    protected void EmitTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013894 token=0x6013894 RVA=0x1265AC0");
    }

    [Token(Token = "0x6013897")]
    [Address(RVA = "0x1265CF0", Offset = "0x12646F0", VA = "0x181265CF0", Slot = "6")]
    public bool TryRenameId(string oldId, string newId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013897 token=0x6013897 RVA=0x1265CF0");
    }

    [Token(Token = "0x601389A")]
    [Address(RVA = "0x1265D80", Offset = "0x1264780", VA = "0x181265D80")]
    public TriggerBallistic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601389A token=0x601389A RVA=0x1265D80");
    }
}
