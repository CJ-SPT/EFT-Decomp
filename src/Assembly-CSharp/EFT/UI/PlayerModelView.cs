// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003761")]
public sealed class PlayerModelView : UIElement
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003762")]
    [CompilerGenerated]
    private struct _003CShow_003Ed__18 : IAsyncStateMachine
    {
        [Token(Token = "0x4011C65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011C66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011C67")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PlayerModelView _003C_003E4__this;

        [Token(Token = "0x4011C68")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Profile profile;

        [Token(Token = "0x4011C69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public InventoryController inventoryController;

        [Token(Token = "0x4011C6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Action onCreated;

        [Token(Token = "0x4011C6B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public float update;

        [Token(Token = "0x4011C6C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        public Vector3? position;

        [Token(Token = "0x4011C6D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
        public bool animateWeapon;

        [Token(Token = "0x4011C6E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60153A5")]
        [Address(RVA = "0x1496FD0", Offset = "0x14959D0", VA = "0x181496FD0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153A5 token=0x60153A5 RVA=0x1496FD0");
        }

        [Token(Token = "0x60153A6")]
        [Address(RVA = "0x1497320", Offset = "0x1495D20", VA = "0x181497320", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153A6 token=0x60153A6 RVA=0x1497320");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003763")]
    [CompilerGenerated]
    private struct _003CShow_003Ed__19 : IAsyncStateMachine
    {
        [Token(Token = "0x4011C6F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011C70")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011C71")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PlayerModelView _003C_003E4__this;

        [Token(Token = "0x4011C72")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Vector3? position;

        [Token(Token = "0x4011C73")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public bool animateWeapon;

        [Token(Token = "0x4011C74")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public PlayerVisualRepresentation playerVisual;

        [Token(Token = "0x4011C75")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public InventoryController inventoryController;

        [Token(Token = "0x4011C76")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public float update;

        [Token(Token = "0x4011C77")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public Action onCreated;

        [Token(Token = "0x4011C78")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private CancellationTokenSource _003CcancellationTokenSource_003E5__2;

        [Token(Token = "0x4011C79")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private CancellationTokenRegistration _003CpoolsRegistration_003E5__3;

        [Token(Token = "0x4011C7A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60153A7")]
        [Address(RVA = "0x1497380", Offset = "0x1495D80", VA = "0x181497380", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153A7 token=0x60153A7 RVA=0x1497380");
        }

        [Token(Token = "0x60153A8")]
        [Address(RVA = "0x1497E80", Offset = "0x1496880", VA = "0x181497E80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153A8 token=0x60153A8 RVA=0x1497E80");
        }
    }

    [Token(Token = "0x4011C5D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private ProgressSpinner _progressSpinner;

    [Token(Token = "0x4011C5E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private readonly PlayerModelLoader _playerModelLoader;

    [Token(Token = "0x4011C5F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private CancellationTokenSource _loadingCancellation;

    [Token(Token = "0x4011C60")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private Vector3 _position;

    [Token(Token = "0x4011C61")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
    private bool _animateWeapon;

    [Token(Token = "0x4011C62")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private Vector3 _lastLossyScale;

    [Token(Token = "0x4011C63")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
    [CompilerGenerated]
    private bool LoadingComplete__BackingField;

    [Token(Token = "0x4011C64")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private Action m_LoadingCompletedEvent;

    [Token(Token = "0x17003776")]
    public MenuPlayerPoser ModelPlayerPoser
    {
        [Token(Token = "0x6015394")]
        [Address(RVA = "0x1495E30", Offset = "0x1494830", VA = "0x181495E30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015394 token=0x6015394 RVA=0x1495E30"); }
    }

    [Token(Token = "0x17003777")]
    public PlayerBody PlayerBody
    {
        [Token(Token = "0x6015395")]
        [Address(RVA = "0x1495E50", Offset = "0x1494850", VA = "0x181495E50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015395 token=0x6015395 RVA=0x1495E50"); }
    }

    [Token(Token = "0x17003778")]
    public bool LoadingComplete
    {
        [Token(Token = "0x6015396")]
        [Address(RVA = "0xA8CCF0", Offset = "0xA8B6F0", VA = "0x180A8CCF0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06015396 nativeRVA=0xA8CCF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LoadingComplete__BackingField;
        }
        [Token(Token = "0x6015397")]
        [Address(RVA = "0xA8CD00", Offset = "0xA8B700", VA = "0x180A8CD00")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06015397 nativeRVA=0xA8CD00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LoadingComplete__BackingField = value;
        }
    }

    [Token(Token = "0x1400042F")]
    public event Action LoadingCompletedEvent
    {
        [Token(Token = "0x6015398")]
        [Address(RVA = "0x1495E70", Offset = "0x1494870", VA = "0x181495E70")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015398 token=0x6015398 RVA=0x1495E70"); }
        [Token(Token = "0x6015399")]
        [Address(RVA = "0x1495F70", Offset = "0x1494970", VA = "0x181495F70")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015399 token=0x6015399 RVA=0x1495F70"); }
    }

    [Token(Token = "0x601539A")]
    [Address(RVA = "0x1496070", Offset = "0x1494A70", VA = "0x181496070")]
    public void SetWeaponPatrol(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601539A token=0x601539A RVA=0x1496070");
    }

    [Token(Token = "0x601539B")]
    [Address(RVA = "0x14960A0", Offset = "0x1494AA0", VA = "0x1814960A0")]
    [AsyncStateMachine(typeof(_003CShow_003Ed__18))]
    public Task Show(
        Profile profile,
        [Optional] InventoryController inventoryController,
        [Optional] Action onCreated,
        [Optional] [DefaultParameterValue(0f)] float update,
        [Optional] Vector3? position,
        bool animateWeapon = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601539B token=0x601539B RVA=0x14960A0");
    }

    [Token(Token = "0x601539C")]
    [Address(RVA = "0x1496390", Offset = "0x1494D90", VA = "0x181496390")]
    [AsyncStateMachine(typeof(_003CShow_003Ed__19))]
    public Task Show(
        PlayerVisualRepresentation playerVisual,
        [Optional] InventoryController inventoryController,
        [Optional] Action onCreated,
        [Optional] [DefaultParameterValue(0f)] float update,
        [Optional] Vector3? position,
        bool animateWeapon = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601539C token=0x601539C RVA=0x1496390");
    }

    [Token(Token = "0x601539D")]
    [Address(RVA = "0x1496690", Offset = "0x1495090", VA = "0x181496690")]
    private void OnLoadingCompleted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601539D token=0x601539D RVA=0x1496690");
    }

    [Token(Token = "0x601539E")]
    [Address(RVA = "0x14966F0", Offset = "0x14950F0", VA = "0x1814966F0")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601539E token=0x601539E RVA=0x14966F0");
    }

    [Token(Token = "0x601539F")]
    [Address(RVA = "0x1496A20", Offset = "0x1495420", VA = "0x181496A20")]
    private void ResetScaleCompensation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601539F token=0x601539F RVA=0x1496A20");
    }

    [Token(Token = "0x60153A0")]
    [Address(RVA = "0x1496B50", Offset = "0x1495550", VA = "0x181496B50")]
    private void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153A0 token=0x60153A0 RVA=0x1496B50");
    }

    [Token(Token = "0x60153A1")]
    [Address(RVA = "0x1496D70", Offset = "0x1495770", VA = "0x181496D70", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153A1 token=0x60153A1 RVA=0x1496D70");
    }

    [Token(Token = "0x60153A2")]
    [Address(RVA = "0x1496DC0", Offset = "0x14957C0", VA = "0x181496DC0")]
    public PlayerModelView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153A2 token=0x60153A2 RVA=0x1496DC0");
    }

    [Token(Token = "0x60153A3")]
    [Address(RVA = "0x1496E50", Offset = "0x1495850", VA = "0x181496E50")]
    [CompilerGenerated]
    private void _003CShow_003Eb__19_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153A3 token=0x60153A3 RVA=0x1496E50");
    }

    [Token(Token = "0x60153A4")]
    [Address(RVA = "0x1496E70", Offset = "0x1495870", VA = "0x181496E70")]
    [CompilerGenerated]
    private void _003CShow_003Eb__19_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153A4 token=0x60153A4 RVA=0x1496E70");
    }
}
