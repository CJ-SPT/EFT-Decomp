// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002ACF")]
public sealed class ObservedPlayerGrenadeHandsController : BaseObservedPlayerHandsController
{
    [Token(Token = "0x2002AD0")]
    private enum EThrowState
    {
        [Token(Token = "0x400EC97")]
        None,

        [Token(Token = "0x400EC98")]
        Idling,

        [Token(Token = "0x400EC99")]
        Throwing,

        [Token(Token = "0x400EC9A")]
        Threw,
    }

    [Token(Token = "0x2002AD1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x400EC9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public PlayerBones playerBones;

        [Token(Token = "0x6010B6E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B6E token=0x6010B6E RVA=0x6C2000");
        }

        [Token(Token = "0x6010B6F")]
        [Address(RVA = "0xFA1650", Offset = "0xFA0050", VA = "0x180FA1650")]
        internal Transform _003C_002Ector_003Eb__0(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B6F token=0x6010B6F RVA=0xFA1650");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002AD2")]
    [CompilerGenerated]
    private struct _003CExecute_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x400EC9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400EC9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400EC9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ICommandMessage command;

        [Token(Token = "0x400EC9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ObservedPlayerGrenadeHandsController _003C_003E4__this;

        [Token(Token = "0x400ECA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6010B70")]
        [Address(RVA = "0xFA1690", Offset = "0xFA0090", VA = "0x180FA1690", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B70 token=0x6010B70 RVA=0xFA1690");
        }

        [Token(Token = "0x6010B71")]
        [Address(RVA = "0xFA1C00", Offset = "0xFA0600", VA = "0x180FA1C00", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B71 token=0x6010B71 RVA=0xFA1C00");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002AD3")]
    [CompilerGenerated]
    private struct _003CSpecificExecute_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x400ECA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400ECA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400ECA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ObservedPlayerGrenadeHandsController _003C_003E4__this;

        [Token(Token = "0x400ECA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ChangeFireModeCommandMessage commandMessage;

        [Token(Token = "0x400ECA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6010B72")]
        [Address(RVA = "0xFA1C60", Offset = "0xFA0660", VA = "0x180FA1C60", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B72 token=0x6010B72 RVA=0xFA1C60");
        }

        [Token(Token = "0x6010B73")]
        [Address(RVA = "0xFA1FE0", Offset = "0xFA09E0", VA = "0x180FA1FE0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B73 token=0x6010B73 RVA=0xFA1FE0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002AD4")]
    [CompilerGenerated]
    private struct _003CSpecificExecute_003Ed__13 : IAsyncStateMachine
    {
        [Token(Token = "0x400ECA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400ECA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400ECA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ObservedPlayerGrenadeHandsController _003C_003E4__this;

        [Token(Token = "0x400ECA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ThrowGrenadeCommandMessage commandMessage;

        [Token(Token = "0x400ECAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6010B74")]
        [Address(RVA = "0xFA2040", Offset = "0xFA0A40", VA = "0x180FA2040", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B74 token=0x6010B74 RVA=0xFA2040");
        }

        [Token(Token = "0x6010B75")]
        [Address(RVA = "0xFA2490", Offset = "0xFA0E90", VA = "0x180FA2490", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B75 token=0x6010B75 RVA=0xFA2490");
        }
    }

    [Token(Token = "0x400EC8E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private EThrowState _throwState;

    [Token(Token = "0x400EC8F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private Transform[] _throwingObjectsForDisable;

    [Token(Token = "0x400EC90")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private bool _grenadeDropped;

    [Token(Token = "0x400EC91")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly GrenadeAnimationHandsController _specificHandsAnimationController;

    [Token(Token = "0x400EC92")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly ObservedPlayerHandsController _handsController;

    [Token(Token = "0x400EC93")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly IPlayer _player;

    [Token(Token = "0x400EC94")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private readonly PlayerBones _playerBones;

    [Token(Token = "0x400EC95")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private GrenadeEmission _grenadeEmission;

    [Token(Token = "0x6010B66")]
    [Address(RVA = "0xFA0520", Offset = "0xF9EF20", VA = "0x180FA0520")]
    public static ObservedPlayerGrenadeHandsController CreateInstance(
        GameObject gameObject,
        IPlayer player,
        PlayerBones playerBones,
        ObservedPlayerHandsController handsController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B66 token=0x6010B66 RVA=0xFA0520");
    }

    [Token(Token = "0x6010B67")]
    [Address(RVA = "0xFA05F0", Offset = "0xF9EFF0", VA = "0x180FA05F0")]
    public ObservedPlayerGrenadeHandsController(
        GrenadeAnimationHandsController handsAnimationController,
        IPlayer player,
        PlayerBones playerBones,
        ObservedPlayerHandsController handsController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B67 token=0x6010B67 RVA=0xFA05F0");
    }

    [Token(Token = "0x6010B68")]
    [Address(RVA = "0xFA0B40", Offset = "0xF9F540", VA = "0x180FA0B40", Slot = "7")]
    [AsyncStateMachine(typeof(_003CExecute_003Ed__10))]
    public override Task Execute(ICommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B68 token=0x6010B68 RVA=0xFA0B40");
    }

    [Token(Token = "0x6010B69")]
    [Address(RVA = "0xFA0D40", Offset = "0xF9F740", VA = "0x180FA0D40")]
    [AsyncStateMachine(typeof(_003CSpecificExecute_003Ed__11))]
    private Task SpecificExecute(ChangeFireModeCommandMessage commandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B69 token=0x6010B69 RVA=0xFA0D40");
    }

    [Token(Token = "0x6010B6A")]
    [Address(RVA = "0xFA0F40", Offset = "0xF9F940", VA = "0x180FA0F40")]
    private Task SpecificExecute(SwingGrenadeCommandMessage commandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B6A token=0x6010B6A RVA=0xFA0F40");
    }

    [Token(Token = "0x6010B6B")]
    [Address(RVA = "0xFA1110", Offset = "0xF9FB10", VA = "0x180FA1110")]
    [AsyncStateMachine(typeof(_003CSpecificExecute_003Ed__13))]
    private Task SpecificExecute(ThrowGrenadeCommandMessage commandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B6B token=0x6010B6B RVA=0xFA1110");
    }

    [Token(Token = "0x6010B6C")]
    [Address(RVA = "0xFA1310", Offset = "0xF9FD10", VA = "0x180FA1310")]
    private void HandleDrop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B6C token=0x6010B6C RVA=0xFA1310");
    }

    [Token(Token = "0x6010B6D")]
    [Address(RVA = "0xFA1590", Offset = "0xF9FF90", VA = "0x180FA1590")]
    private void HandleCook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010B6D token=0x6010B6D RVA=0xFA1590");
    }
}
