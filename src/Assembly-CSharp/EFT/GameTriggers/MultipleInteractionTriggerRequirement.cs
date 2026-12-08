// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GameTriggers;

[Serializable]
[Token(Token = "0x2003376")]
public struct MultipleInteractionTriggerRequirement : ITriggerRequirement, IDisposable
{
    [Serializable]
    [Token(Token = "0x2003377")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4010853")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4010854")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<string, bool> _003C_003E9__7_0;

        [Token(Token = "0x4010855")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<string, int> _003C_003E9__7_1;

        [Token(Token = "0x6013827")]
        [Address(RVA = "0x1261DC0", Offset = "0x12607C0", VA = "0x181261DC0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013827 token=0x6013827 RVA=0x1261DC0");
        }

        [Token(Token = "0x6013828")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013828 token=0x6013828 RVA=0x6C2000");
        }

        [Token(Token = "0x6013829")]
        [Address(RVA = "0xD8F200", Offset = "0xD8DC00", VA = "0x180D8F200")]
        internal bool _003CStart_003Eb__7_0(string elem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013829 token=0x6013829 RVA=0xD8F200");
        }

        [Token(Token = "0x601382A")]
        [Address(RVA = "0x1261E60", Offset = "0x1260860", VA = "0x181261E60")]
        internal int _003CStart_003Eb__7_1(string element)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601382A token=0x601382A RVA=0x1261E60");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003378")]
    [CompilerGenerated]
    private struct _003COnEventTrigger_003Ed__8 : IAsyncStateMachine
    {
        [Token(Token = "0x4010856")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010857")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010858")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MultipleInteractionTriggerRequirement _003C_003E4__this;

        [Token(Token = "0x4010859")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public TriggerEvent triggerEvent;

        [Token(Token = "0x401085A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601382B")]
        [Address(RVA = "0x1261EC0", Offset = "0x12608C0", VA = "0x181261EC0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601382B token=0x601382B RVA=0x1261EC0");
        }

        [Token(Token = "0x601382C")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601382C token=0x601382C RVA=0x9C8840");
        }
    }

    [Token(Token = "0x401084C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private string _triggerId;

    [Token(Token = "0x401084D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    [SerializeField]
    private string[] _requirementInteractionIds;

    [Token(Token = "0x401084E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [SerializeField]
    private bool _isAutoTurnOff;

    [Token(Token = "0x401084F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
    [SerializeField]
    private int _secondsTurnOffDelay;

    [Token(Token = "0x4010850")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private List<int> _satisfiedInteractionIds;

    [Token(Token = "0x4010851")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private List<Action> _unsub;

    [Token(Token = "0x4010852")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private int[] _requirementInteractionIdsHashes;

    [Token(Token = "0x6013820")]
    [Address(RVA = "0x12611F0", Offset = "0x125FBF0", VA = "0x1812611F0", Slot = "4")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013820 token=0x6013820 RVA=0x12611F0");
    }

    [Token(Token = "0x6013821")]
    [Address(RVA = "0x12616D0", Offset = "0x12600D0", VA = "0x1812616D0")]
    [AsyncStateMachine(typeof(_003COnEventTrigger_003Ed__8))]
    private void OnEventTrigger(TriggerEvent triggerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013821 token=0x6013821 RVA=0x12616D0");
    }

    [Token(Token = "0x6013822")]
    [Address(RVA = "0x1261910", Offset = "0x1260310", VA = "0x181261910")]
    private bool IsSatisfied(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013822 token=0x6013822 RVA=0x1261910");
    }

    [Token(Token = "0x6013823")]
    [Address(RVA = "0x1261B80", Offset = "0x1260580", VA = "0x181261B80", Slot = "5")]
    public bool Check(InventoryController inventoryController, SkillManager skillManager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013823 token=0x6013823 RVA=0x1261B80");
    }

    [Token(Token = "0x6013824")]
    [Address(RVA = "0x1261B90", Offset = "0x1260590", VA = "0x181261B90")]
    private bool Check()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013824 token=0x6013824 RVA=0x1261B90");
    }

    [Token(Token = "0x6013825")]
    [Address(RVA = "0x1261B80", Offset = "0x1260580", VA = "0x181261B80", Slot = "6")]
    public bool TryRedeem(InventoryController inventoryController, SkillManager skillManager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013825 token=0x6013825 RVA=0x1261B80");
    }

    [Token(Token = "0x6013826")]
    [Address(RVA = "0x1261C10", Offset = "0x1260610", VA = "0x181261C10", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013826 token=0x6013826 RVA=0x1261C10");
    }
}
