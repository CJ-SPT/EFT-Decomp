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

namespace EFT.Interactive;

[Token(Token = "0x200352C")]
public abstract class BorderZone : MonoBehaviour, IPhysicsTrigger
{
    [Token(Token = "0x200352D")]
    [CompilerGenerated]
    private sealed class _003CFireCoroutine_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011024")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011025")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x17003529")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60145EA")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145EA token=0x60145EA RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700352A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60145EC")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145EC token=0x60145EC RVA=0x765DD0"); }
        }

        [Token(Token = "0x60145E7")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CFireCoroutine_003Ed__20(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145E7 token=0x60145E7 RVA=0x6C2010");
        }

        [Token(Token = "0x60145E8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145E8 token=0x60145E8 RVA=0x6C2000");
        }

        [Token(Token = "0x60145E9")]
        [Address(RVA = "0x117AC60", Offset = "0x1179660", VA = "0x18117AC60", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145E9 token=0x60145E9 RVA=0x117AC60");
        }

        [Token(Token = "0x60145EB")]
        [Address(RVA = "0x136AF00", Offset = "0x1369900", VA = "0x18136AF00", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145EB token=0x60145EB RVA=0x136AF00");
        }
    }

    [Token(Token = "0x401101A")]
    protected const float DEEPENING_UPDATE_FREQUENCY = 1f;

    [Token(Token = "0x401101B")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private BoxCollider Collider;

    [Token(Token = "0x401101C")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    protected Vector3 _extents;

    [Token(Token = "0x401101D")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    protected Vector4 _triggerZoneSettings;

    [Token(Token = "0x401101E")]
    [FieldOffset(Offset = "0x44")]
    private float _nextDeepeningUpdate;

    [Token(Token = "0x401101F")]
    [FieldOffset(Offset = "0x48")]
    protected List<IPlayer> TargetedPlayers;

    [Token(Token = "0x4011020")]
    [FieldOffset(Offset = "0x50")]
    protected List<IPlayer> NotTargetedPlayers;

    [Token(Token = "0x4011021")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private int Id__BackingField;

    [Token(Token = "0x4011022")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x4011023")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Action<IObserverToPlayerBridge, BorderZone, float, bool> m_PlayerShotEvent;

    [Token(Token = "0x17003525")]
    public int Id
    {
        [Token(Token = "0x60145D2")]
        [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060145D2 nativeRVA=0xCB3470.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id__BackingField;
        }
        [Token(Token = "0x60145D3")]
        [Address(RVA = "0xCC40B0", Offset = "0xCC2AB0", VA = "0x180CC40B0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060145D3 nativeRVA=0xCC40B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Id__BackingField = value;
        }
    }

    [Token(Token = "0x17003526")]
    public virtual float Delay
    {
        [Token(Token = "0x60145D4")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145D4 token=0x60145D4 RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x17003527")]
    public string Description
    {
        [Token(Token = "0x60145D5")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060145D5 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x17003528")]
    public IPlayer[] GetAllPlayersInArea
    {
        [Token(Token = "0x60145E3")]
        [Address(RVA = "0x136AC20", Offset = "0x1369620", VA = "0x18136AC20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145E3 token=0x60145E3 RVA=0x136AC20"); }
    }

    [Token(Token = "0x1400041B")]
    public event Action<IObserverToPlayerBridge, BorderZone, float, bool> PlayerShotEvent
    {
        [Token(Token = "0x60145D6")]
        [Address(RVA = "0x1369E90", Offset = "0x1368890", VA = "0x181369E90")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145D6 token=0x60145D6 RVA=0x1369E90"); }
        [Token(Token = "0x60145D7")]
        [Address(RVA = "0x1369FA0", Offset = "0x13689A0", VA = "0x181369FA0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145D7 token=0x60145D7 RVA=0x1369FA0"); }
    }

    [Token(Token = "0x60145D8")]
    [Address(RVA = "0x136A0B0", Offset = "0x1368AB0", VA = "0x18136A0B0", Slot = "10")]
    public virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145D8 token=0x60145D8 RVA=0x136A0B0");
    }

    [Token(Token = "0x60145D9")]
    [Address(RVA = "0x136A380", Offset = "0x1368D80", VA = "0x18136A380", Slot = "11")]
    [IteratorStateMachine(typeof(_003CFireCoroutine_003Ed__20))]
    protected virtual IEnumerator FireCoroutine(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145D9 token=0x60145D9 RVA=0x136A380");
    }

    [Token(Token = "0x60145DA")]
    [Address(RVA = "0x860160", Offset = "0x85EB60", VA = "0x180860160")]
    public void RemoveAuthority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145DA token=0x60145DA RVA=0x860160");
    }

    [Token(Token = "0x60145DB")]
    [Address(RVA = "0x136A3C0", Offset = "0x1368DC0", VA = "0x18136A3C0", Slot = "12")]
    public virtual void ProcessIncomingPacket(IObserverToPlayerBridge player, bool willHit = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145DB token=0x60145DB RVA=0x136A3C0");
    }

    [Token(Token = "0x60145DC")]
    [Address(RVA = "0x136A440", Offset = "0x1368E40", VA = "0x18136A440", Slot = "4")]
    public void OnTriggerEnter(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145DC token=0x60145DC RVA=0x136A440");
    }

    [Token(Token = "0x60145DD")]
    [Address(RVA = "0x136A5F0", Offset = "0x1368FF0", VA = "0x18136A5F0")]
    private void RemoveFromLists(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145DD token=0x60145DD RVA=0x136A5F0");
    }

    [Token(Token = "0x60145DE")]
    [Address(RVA = "0x136A600", Offset = "0x1369000", VA = "0x18136A600")]
    private void RemoveFromListsInner(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145DE token=0x60145DE RVA=0x136A600");
    }

    [Token(Token = "0x60145DF")]
    [Address(RVA = "0x136A6E0", Offset = "0x13690E0", VA = "0x18136A6E0", Slot = "5")]
    public void OnTriggerExit(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145DF token=0x60145DF RVA=0x136A6E0");
    }

    [Token(Token = "0x60145E0")]
    [Address(RVA = "0x136A820", Offset = "0x1369220", VA = "0x18136A820")]
    protected void InvokePlayerShotEvent(IObserverToPlayerBridge player, float delay, bool willHit = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145E0 token=0x60145E0 RVA=0x136A820");
    }

    [Token(Token = "0x60145E1")]
    [Address(RVA = "0x136A860", Offset = "0x1369260", VA = "0x18136A860")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145E1 token=0x60145E1 RVA=0x136A860");
    }

    [Token(Token = "0x60145E2")]
    [Address(RVA = "0x136AA10", Offset = "0x1369410", VA = "0x18136AA10", Slot = "13")]
    protected virtual bool IsInTriggerZone(Vector3 global)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145E2 token=0x60145E2 RVA=0x136AA10");
    }

    [Token(Token = "0x60145E4")]
    [Address(RVA = "0x136AD00", Offset = "0x1369700", VA = "0x18136AD00")]
    protected BorderZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145E4 token=0x60145E4 RVA=0x136AD00");
    }

    [Token(Token = "0x60145E5")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "6")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145E5 token=0x60145E5 RVA=0x8209B0");
    }

    [Token(Token = "0x60145E6")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "7")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145E6 token=0x60145E6 RVA=0x820A50");
    }
}
