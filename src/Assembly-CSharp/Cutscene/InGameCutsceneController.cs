// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using EFT.CameraControl;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

namespace Cutscene;

[Token(Token = "0x200104E")]
public class InGameCutsceneController
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200104F")]
    [CompilerGenerated]
    private struct _003CStartMyPlayerCutsceneTask_003Ed__27 : IAsyncStateMachine
    {
        [Token(Token = "0x400654D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400654E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400654F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Player player;

        [Token(Token = "0x4006550")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public InGameCutsceneController _003C_003E4__this;

        [Token(Token = "0x4006551")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public BaseCutsceneTrigger causedTrigger;

        [Token(Token = "0x4006552")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public CancellationToken cToken;

        [Token(Token = "0x4006553")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private bool _003CwaitForSetPose_003E5__2;

        [Token(Token = "0x4006554")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private ApproachState _003CapproachState_003E5__3;

        [Token(Token = "0x4006555")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x4006556")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

        [Token(Token = "0x6006CE0")]
        [Address(RVA = "0x218D370", Offset = "0x218BD70", VA = "0x18218D370", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CE0 token=0x6006CE0 RVA=0x218D370");
        }

        [Token(Token = "0x6006CE1")]
        [Address(RVA = "0x218EB80", Offset = "0x218D580", VA = "0x18218EB80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CE1 token=0x6006CE1 RVA=0x218EB80");
        }
    }

    [Token(Token = "0x4006543")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static InGameCutsceneController _instance;

    [Token(Token = "0x4006544")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public Dictionary<int, BaseCutsceneTrigger> cutscenesTriggers;

    [Token(Token = "0x4006545")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private CancellationTokenSource _cancelCutsceneToken;

    [Token(Token = "0x4006546")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private PlayerCameraController _playerCameraController;

    [Token(Token = "0x4006547")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Player _currentPlayerActor;

    [Token(Token = "0x4006548")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private PlayableDirector _myPlayerDirector;

    [Token(Token = "0x4006549")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private BaseCutsceneTrigger _currentCutsceneTrigger;

    [Token(Token = "0x400654A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private Scene _cameraOriginalScene;

    [Token(Token = "0x400654B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private bool _suppressEndCutsceneCallback;

    [Token(Token = "0x400654C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public Action showCutsceneAbortAction;

    [Token(Token = "0x17001096")]
    public static InGameCutsceneController Instance
    {
        [Token(Token = "0x6006CCF")]
        [Address(RVA = "0x218A4C0", Offset = "0x2188EC0", VA = "0x18218A4C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CCF token=0x6006CCF RVA=0x218A4C0"); }
    }

    [Token(Token = "0x17001097")]
    public static bool HasInstance
    {
        [Token(Token = "0x6006CD0")]
        [Address(RVA = "0x218A520", Offset = "0x2188F20", VA = "0x18218A520")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CD0 token=0x6006CD0 RVA=0x218A520"); }
    }

    [Token(Token = "0x6006CCE")]
    [Address(RVA = "0x218A360", Offset = "0x2188D60", VA = "0x18218A360")]
    public InGameCutsceneController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CCE token=0x6006CCE RVA=0x218A360");
    }

    [Token(Token = "0x6006CD1")]
    [Address(RVA = "0x218A560", Offset = "0x2188F60", VA = "0x18218A560")]
    private static void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CD1 token=0x6006CD1 RVA=0x218A560");
    }

    [Token(Token = "0x6006CD2")]
    [Address(RVA = "0x218AB50", Offset = "0x2189550", VA = "0x18218AB50")]
    private void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CD2 token=0x6006CD2 RVA=0x218AB50");
    }

    [Token(Token = "0x6006CD3")]
    [Address(RVA = "0x218AE90", Offset = "0x2189890", VA = "0x18218AE90")]
    public static void AbortActiveCutscene()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CD3 token=0x6006CD3 RVA=0x218AE90");
    }

    [Token(Token = "0x6006CD4")]
    [Address(RVA = "0x218AEE0", Offset = "0x21898E0", VA = "0x18218AEE0")]
    public void AbortCutscene()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CD4 token=0x6006CD4 RVA=0x218AEE0");
    }

    [Token(Token = "0x6006CD5")]
    [Address(RVA = "0x218B030", Offset = "0x2189A30", VA = "0x18218B030")]
    private void RestoreAfterAbort()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CD5 token=0x6006CD5 RVA=0x218B030");
    }

    [Token(Token = "0x6006CD6")]
    [Address(RVA = "0x218B770", Offset = "0x218A170", VA = "0x18218B770")]
    private void DetachCameraFromPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CD6 token=0x6006CD6 RVA=0x218B770");
    }

    [Token(Token = "0x6006CD7")]
    [Address(RVA = "0x218BB90", Offset = "0x218A590", VA = "0x18218BB90")]
    private void OnPlayerUnspawnUnparentCamera(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CD7 token=0x6006CD7 RVA=0x218BB90");
    }

    [Token(Token = "0x6006CD8")]
    [Address(RVA = "0x218BE80", Offset = "0x218A880", VA = "0x18218BE80")]
    private static void EnsureCameraActive()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CD8 token=0x6006CD8 RVA=0x218BE80");
    }

    [Token(Token = "0x6006CD9")]
    [Address(RVA = "0x218C030", Offset = "0x218AA30", VA = "0x18218C030")]
    private void OnPlayerCameraControllerCreated(PlayerCameraController playerCameraController, Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CD9 token=0x6006CD9 RVA=0x218C030");
    }

    [Token(Token = "0x6006CDA")]
    [Address(RVA = "0x218C110", Offset = "0x218AB10", VA = "0x18218C110")]
    public void AddActiveCutsceneTrigger(BaseCutsceneTrigger trigger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CDA token=0x6006CDA RVA=0x218C110");
    }

    [Token(Token = "0x6006CDB")]
    [Address(RVA = "0x218C1F0", Offset = "0x218ABF0", VA = "0x18218C1F0")]
    private void StartCutscene(BaseCutsceneTrigger causedTrigger, Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CDB token=0x6006CDB RVA=0x218C1F0");
    }

    [Token(Token = "0x6006CDC")]
    [Address(RVA = "0x218C370", Offset = "0x218AD70", VA = "0x18218C370")]
    public bool IsPlaying()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CDC token=0x6006CDC RVA=0x218C370");
    }

    [Token(Token = "0x6006CDD")]
    [Address(RVA = "0x218C470", Offset = "0x218AE70", VA = "0x18218C470")]
    [AsyncStateMachine(typeof(_003CStartMyPlayerCutsceneTask_003Ed__27))]
    private Task StartMyPlayerCutsceneTask(BaseCutsceneTrigger causedTrigger, Player player, CancellationToken cToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CDD token=0x6006CDD RVA=0x218C470");
    }

    [Token(Token = "0x6006CDE")]
    [Address(RVA = "0x218C750", Offset = "0x218B150", VA = "0x18218C750")]
    private void StopMyPlayerCutscene(PlayableDirector director)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CDE token=0x6006CDE RVA=0x218C750");
    }

    [Token(Token = "0x6006CDF")]
    [Address(RVA = "0x218D120", Offset = "0x218BB20", VA = "0x18218D120")]
    public static CutsceneTriggerStartInfoSO.StartPlayerValues CalculateMyPlayerInfoOnStartCutscene(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CDF token=0x6006CDF RVA=0x218D120");
    }
}
