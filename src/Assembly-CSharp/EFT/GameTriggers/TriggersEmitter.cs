// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.GameTriggers;

[Token(Token = "0x20033A2")]
public abstract class TriggersEmitter : IDisposable
{
    [Token(Token = "0x20033A3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x40108F4")]
        [FieldOffset(Offset = "0x10")]
        public Action onTriggerEvent;

        [Token(Token = "0x601395F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601395F token=0x601395F RVA=0x6C2000");
        }

        [Token(Token = "0x6013960")]
        [Address(RVA = "0x8F63A0", Offset = "0x8F4DA0", VA = "0x1808F63A0")]
        internal void _003CSubscribe_003Eb__0(TriggerEvent _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013960 token=0x6013960 RVA=0x8F63A0");
        }
    }

    [Token(Token = "0x40108F0")]
    [FieldOffset(Offset = "0x10")]
    protected List<Action> _unsub;

    [Token(Token = "0x40108F1")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<int, List<Action<TriggerEvent>>> _actionsMap;

    [Token(Token = "0x40108F2")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<Action<TriggerEvent>> _allTimeSubscribers;

    [Token(Token = "0x40108F3")]
    [FieldOffset(Offset = "0x28")]
    protected HashSet<string> _ignoreTriggers;

    [Token(Token = "0x170032EA")]
    public static TriggersEmitter Instance
    {
        [Token(Token = "0x6013955")]
        [Address(RVA = "0x126B5F0", Offset = "0x1269FF0", VA = "0x18126B5F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013955 token=0x6013955 RVA=0x126B5F0"); }
    }

    [Token(Token = "0x6013956")]
    [Address(RVA = "0x126B660", Offset = "0x126A060", VA = "0x18126B660")]
    protected TriggersEmitter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013956 token=0x6013956 RVA=0x126B660");
    }

    [Token(Token = "0x6013957")]
    [Address(RVA = "0x126B990", Offset = "0x126A390", VA = "0x18126B990")]
    private void OnTriggerEvent(TriggerEvent triggerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013957 token=0x6013957 RVA=0x126B990");
    }

    [Token(Token = "0x6013958")]
    public abstract void Emit(string triggerId, int originPlayerRaidId);

    [Token(Token = "0x6013959")]
    [Address(RVA = "0x126BC90", Offset = "0x126A690", VA = "0x18126BC90", Slot = "6")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013959 token=0x6013959 RVA=0x126BC90");
    }

    [Token(Token = "0x601395A")]
    [Address(RVA = "0x126BE10", Offset = "0x126A810", VA = "0x18126BE10")]
    public void Subscribe(string triggerId, Action onTriggerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601395A token=0x601395A RVA=0x126BE10");
    }

    [Token(Token = "0x601395B")]
    [Address(RVA = "0x126BF20", Offset = "0x126A920", VA = "0x18126BF20")]
    public void Subscribe(string triggerId, Action<TriggerEvent> onTriggerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601395B token=0x601395B RVA=0x126BF20");
    }

    [Token(Token = "0x601395C")]
    [Address(RVA = "0x126C0B0", Offset = "0x126AAB0", VA = "0x18126C0B0")]
    public void SetTriggerState(string triggerId, bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601395C token=0x601395C RVA=0x126C0B0");
    }

    [Token(Token = "0x601395D")]
    [Address(RVA = "0x126C160", Offset = "0x126AB60", VA = "0x18126C160")]
    public void Subscribe(Action<TriggerEvent> onTriggerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601395D token=0x601395D RVA=0x126C160");
    }

    [Token(Token = "0x601395E")]
    [Address(RVA = "0x126C1C0", Offset = "0x126ABC0", VA = "0x18126C1C0")]
    public void Subscribe(IEnumerable<string> triggerIds, Action<TriggerEvent> onTriggerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601395E token=0x601395E RVA=0x126C1C0");
    }
}
