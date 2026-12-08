// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT;

[Token(Token = "0x2001AAD")]
public sealed class StudyItemPlayerOperation : StudyItemBaseOperation, IServerDependentOperation
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001AAE")]
    [CompilerGenerated]
    private struct _003CProcessAudio_003Ed__9 : IAsyncStateMachine
    {
        [Token(Token = "0x4009C0B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4009C0C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4009C0D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public StudyItemPlayerOperation _003C_003E4__this;

        [Token(Token = "0x4009C0E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private float _003Cpercent_003E5__2;

        [Token(Token = "0x4009C0F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TapeItem _003CtapeItem_003E5__3;

        [Token(Token = "0x4009C10")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private float _003CtimeSeconds_003E5__4;

        [Token(Token = "0x4009C11")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private double _003CelapsedTime_003E5__5;

        [Token(Token = "0x4009C12")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private double _003CstartTime_003E5__6;

        [Token(Token = "0x4009C13")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x4009C14")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

        [Token(Token = "0x4009C15")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter _003C_003Eu__3;

        [Token(Token = "0x600AEF3")]
        [Address(RVA = "0x7FBEB0", Offset = "0x7FA8B0", VA = "0x1807FBEB0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEF3 token=0x600AEF3 RVA=0x7FBEB0");
        }

        [Token(Token = "0x600AEF4")]
        [Address(RVA = "0x7FCA80", Offset = "0x7FB480", VA = "0x1807FCA80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEF4 token=0x600AEF4 RVA=0x7FCA80");
        }
    }

    [Token(Token = "0x4009C09")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CanBeNull]
    private readonly RecorderItem _recorder;

    [Token(Token = "0x4009C0A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private bool _terminateImmediate;

    [Token(Token = "0x170019D6")]
    public override bool BlockHands
    {
        [Token(Token = "0x600AEEA")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600AEEA nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170019D7")]
    public TapeItem Tape
    {
        [Token(Token = "0x600AEEB")]
        [Address(RVA = "0x7FB8F0", Offset = "0x7FA2F0", VA = "0x1807FB8F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEEB token=0x600AEEB RVA=0x7FB8F0"); }
    }

    [Token(Token = "0x600AEEC")]
    [Address(RVA = "0x7FB970", Offset = "0x7FA370", VA = "0x1807FB970")]
    public StudyItemPlayerOperation(ushort id, InventoryController controller, CompletableItem item, [CanBeNull] RecorderItem recorder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEEC token=0x600AEEC RVA=0x7FB970");
    }

    [Token(Token = "0x600AEED")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    public override void Pause()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEED token=0x600AEED RVA=0x6C2000");
    }

    [Token(Token = "0x600AEEE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "14")]
    public override void Resume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEEE token=0x600AEEE RVA=0x6C2000");
    }

    [Token(Token = "0x600AEEF")]
    [Address(RVA = "0x7FB9E0", Offset = "0x7FA3E0", VA = "0x1807FB9E0", Slot = "15")]
    [AsyncStateMachine(typeof(_003CProcessAudio_003Ed__9))]
    protected override Task ProcessAudio()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEEF token=0x600AEEF RVA=0x7FB9E0");
    }

    [Token(Token = "0x600AEF0")]
    [Address(RVA = "0x7FBBB0", Offset = "0x7FA5B0", VA = "0x1807FBBB0")]
    public void TerminateImmediate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEF0 token=0x600AEF0 RVA=0x7FBBB0");
    }

    [Token(Token = "0x600AEF1")]
    [Address(RVA = "0x7FBBD0", Offset = "0x7FA5D0", VA = "0x1807FBBD0", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEF1 token=0x600AEF1 RVA=0x7FBBD0");
    }

    [Token(Token = "0x600AEF2")]
    [Address(RVA = "0x7FBE60", Offset = "0x7FA860", VA = "0x1807FBE60", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEF2 token=0x600AEF2 RVA=0x7FBE60");
    }
}
