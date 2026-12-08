// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cutscene;
using EFT.Dialogs;
using EFT.GlobalEvents;
using EFT.Interactive;
using EFT.Trading;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x200209F")]
public class LighthouseKeeperZone : MonoBehaviour
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20020A0")]
    [CompilerGenerated]
    private struct _003CSetCutscenePlayerRotationAfterDelay_003Ed__29 : IAsyncStateMachine
    {
        [Token(Token = "0x400BD09")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BD0A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BD0B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LighthouseKeeperZone _003C_003E4__this;

        [Token(Token = "0x400BD0C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Player myPlayer;

        [Token(Token = "0x400BD0D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D2D6")]
        [Address(RVA = "0xB327A0", Offset = "0xB311A0", VA = "0x180B327A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2D6 token=0x600D2D6 RVA=0xB327A0");
        }

        [Token(Token = "0x600D2D7")]
        [Address(RVA = "0xB32CB0", Offset = "0xB316B0", VA = "0x180B32CB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2D7 token=0x600D2D7 RVA=0xB32CB0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20020A1")]
    [CompilerGenerated]
    private struct _003CTryExit_003Ed__17 : IAsyncStateMachine
    {
        [Token(Token = "0x400BD0E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BD0F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BD10")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LighthouseKeeperZone _003C_003E4__this;

        [Token(Token = "0x400BD11")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D2D8")]
        [Address(RVA = "0xB32D10", Offset = "0xB31710", VA = "0x180B32D10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2D8 token=0x600D2D8 RVA=0xB32D10");
        }

        [Token(Token = "0x600D2D9")]
        [Address(RVA = "0xB331F0", Offset = "0xB31BF0", VA = "0x180B331F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2D9 token=0x600D2D9 RVA=0xB331F0");
        }
    }

    [Token(Token = "0x400BCF9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private NPCObject _npc;

    [Token(Token = "0x400BCFA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private BaseCutsceneTrigger _enterZoneTrigger;

    [Token(Token = "0x400BCFB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private BaseCutsceneTrigger _exitZoneTrigger;

    [Token(Token = "0x400BCFC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private BufferGates _bufferGates;

    [Token(Token = "0x400BCFD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Door _keeperEntranceDoor;

    [Token(Token = "0x400BCFE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [SerializeField]
    private SmoothLookAt _lookAt;

    [Token(Token = "0x400BCFF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Transform _transformForFollowPlayerCam;

    [Token(Token = "0x400BD00")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [SerializeField]
    private float _fovInDialog;

    [Token(Token = "0x400BD01")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [SerializeField]
    private PlayerCameraFovChanger _playerCameraCamFovChanger;

    [Token(Token = "0x400BD02")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [SerializeField]
    private List<Renderer> _rendersOnlyForCutscene;

    [Token(Token = "0x400BD03")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private Action _unsubscribeFromGlobalEvents;

    [Token(Token = "0x400BD04")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private bool _isMyPlayerInsideZone;

    [Token(Token = "0x400BD05")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x79")]
    private bool _isZoneBlocked;

    [Token(Token = "0x400BD06")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private TraderDialogScreen.TraderDialogScreenController _dialogUI;

    [Token(Token = "0x400BD07")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private LightkeeperDialogReaction _keeperDialogReaction;

    [Token(Token = "0x400BD08")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private InteractWithKeeperZoneEvent.EInteractState _state;

    [Token(Token = "0x600D2C3")]
    [Address(RVA = "0xB30150", Offset = "0xB2EB50", VA = "0x180B30150")]
    private TraderDialogScreen.TraderDialogScreenController GetDialogUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2C3 token=0x600D2C3 RVA=0xB30150");
    }

    [Token(Token = "0x600D2C4")]
    [Address(RVA = "0xB30470", Offset = "0xB2EE70", VA = "0x180B30470")]
    private void DialogControllerOnOnActionFinished(DialogAction action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2C4 token=0x600D2C4 RVA=0xB30470");
    }

    [Token(Token = "0x600D2C5")]
    [Address(RVA = "0xB306F0", Offset = "0xB2F0F0", VA = "0x180B306F0")]
    [AsyncStateMachine(typeof(_003CTryExit_003Ed__17))]
    private Task TryExit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2C5 token=0x600D2C5 RVA=0xB306F0");
    }

    [Token(Token = "0x600D2C6")]
    [Address(RVA = "0xB308A0", Offset = "0xB2F2A0", VA = "0x180B308A0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2C6 token=0x600D2C6 RVA=0xB308A0");
    }

    [Token(Token = "0x600D2C7")]
    [Address(RVA = "0xB31120", Offset = "0xB2FB20", VA = "0x180B31120")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2C7 token=0x600D2C7 RVA=0xB31120");
    }

    [Token(Token = "0x600D2C8")]
    [Address(RVA = "0xB31140", Offset = "0xB2FB40", VA = "0x180B31140")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2C8 token=0x600D2C8 RVA=0xB31140");
    }

    [Token(Token = "0x600D2C9")]
    [Address(RVA = "0xB31390", Offset = "0xB2FD90", VA = "0x180B31390")]
    private void OnMyPlayerInBufferZoneStatusChange(MyPlayerInBufferZoneStatusEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2C9 token=0x600D2C9 RVA=0xB31390");
    }

    [Token(Token = "0x600D2CA")]
    [Address(RVA = "0xB31520", Offset = "0xB2FF20", VA = "0x180B31520")]
    public void DropShowCutscene()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2CA token=0x600D2CA RVA=0xB31520");
    }

    [Token(Token = "0x600D2CB")]
    [Address(RVA = "0xB31680", Offset = "0xB30080", VA = "0x180B31680")]
    private void OnBufferZoneStatusChangedForMyPlayer(BufferInnerZoneStatusEvent zoneEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2CB token=0x600D2CB RVA=0xB31680");
    }

    [Token(Token = "0x600D2CC")]
    [Address(RVA = "0xB318D0", Offset = "0xB302D0", VA = "0x180B318D0")]
    private void OnEnteringZone(BaseCutsceneTrigger trigger, Player myPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2CC token=0x600D2CC RVA=0xB318D0");
    }

    [Token(Token = "0x600D2CD")]
    [Address(RVA = "0xB31CA0", Offset = "0xB306A0", VA = "0x180B31CA0")]
    private void OnEnteredZone(Player myPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2CD token=0x600D2CD RVA=0xB31CA0");
    }

    [Token(Token = "0x600D2CE")]
    [Address(RVA = "0xB31F40", Offset = "0xB30940", VA = "0x180B31F40")]
    private void OnExitingZone(BaseCutsceneTrigger trigger, Player myPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2CE token=0x600D2CE RVA=0xB31F40");
    }

    [Token(Token = "0x600D2CF")]
    [Address(RVA = "0xB320D0", Offset = "0xB30AD0", VA = "0x180B320D0")]
    private void OnExitedZone(Player myPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2CF token=0x600D2CF RVA=0xB320D0");
    }

    [Token(Token = "0x600D2D0")]
    [Address(RVA = "0xB32440", Offset = "0xB30E40", VA = "0x180B32440")]
    [AsyncStateMachine(typeof(_003CSetCutscenePlayerRotationAfterDelay_003Ed__29))]
    private Task SetCutscenePlayerRotationAfterDelay(Player myPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2D0 token=0x600D2D0 RVA=0xB32440");
    }

    [Token(Token = "0x600D2D1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnKeeperDoorStateChanged(WorldInteractiveObject obj, EDoorState prevState, EDoorState nextState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2D1 token=0x600D2D1 RVA=0x6C2000");
    }

    [Token(Token = "0x600D2D2")]
    [Address(RVA = "0xB32640", Offset = "0xB31040", VA = "0x180B32640")]
    private void OnBufferGatesStateChanged(WorldInteractiveObject obj, EDoorState prevState, EDoorState nextState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2D2 token=0x600D2D2 RVA=0xB32640");
    }

    [Token(Token = "0x600D2D3")]
    [Address(RVA = "0xB32690", Offset = "0xB31090", VA = "0x180B32690")]
    public LighthouseKeeperZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2D3 token=0x600D2D3 RVA=0xB32690");
    }

    [Token(Token = "0x600D2D4")]
    [Address(RVA = "0xB32790", Offset = "0xB31190", VA = "0x180B32790")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__18_0(BufferInnerZoneStatusEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2D4 token=0x600D2D4 RVA=0xB32790");
    }

    [Token(Token = "0x600D2D5")]
    [Address(RVA = "0xB31390", Offset = "0xB2FD90", VA = "0x180B31390")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__18_1(MyPlayerInBufferZoneStatusEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2D5 token=0x600D2D5 RVA=0xB31390");
    }
}
