// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonAssets.Scripts.Cutscenes;
using EFT.CameraControl;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.SceneManagement;

[Token(Token = "0x200079C")]
public class CutsceneActionCameraToTimelineRoot : CutsceneBaseAction
{
    [Token(Token = "0x200079D")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4002CEF")]
        [FieldOffset(Offset = "0x0")]
        public static Action<PlayerCameraController, Camera> _003C0_003E__OnPlayerCameraControllerCreated;
    }

    [Token(Token = "0x4002CE9")]
    [FieldOffset(Offset = "0x40")]
    public string targetRootName;

    [Token(Token = "0x4002CEA")]
    [FieldOffset(Offset = "0x48")]
    [HideInInspector]
    public Scene originalScene;

    [Token(Token = "0x4002CEB")]
    [FieldOffset(Offset = "0x50")]
    [HideInInspector]
    public Transform originalParent;

    [Token(Token = "0x4002CEC")]
    [FieldOffset(Offset = "0x58")]
    private Transform _rootObject;

    [Token(Token = "0x4002CED")]
    [FieldOffset(Offset = "0x0")]
    public static List<CutsceneActionCameraToTimelineRoot> CutsceneActionCameraToTimelineRoots;

    [Token(Token = "0x4002CEE")]
    [FieldOffset(Offset = "0x8")]
    private static PlayerCameraController _playerCameraController;

    [Token(Token = "0x6003676")]
    [Address(RVA = "0x1C4B340", Offset = "0x1C49D40", VA = "0x181C4B340")]
    private static void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003676 token=0x6003676 RVA=0x1C4B340");
    }

    [Token(Token = "0x6003677")]
    [Address(RVA = "0x1C4B440", Offset = "0x1C49E40", VA = "0x181C4B440")]
    private static void OnPlayerCameraControllerCreated(PlayerCameraController playerCameraController, Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003677 token=0x6003677 RVA=0x1C4B440");
    }

    [Token(Token = "0x6003678")]
    [Address(RVA = "0x1C4B600", Offset = "0x1C4A000", VA = "0x181C4B600", Slot = "6")]
    public override void OnStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003678 token=0x6003678 RVA=0x1C4B600");
    }

    [Token(Token = "0x6003679")]
    [Address(RVA = "0x1C4B730", Offset = "0x1C4A130", VA = "0x181C4B730")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003679 token=0x6003679 RVA=0x1C4B730");
    }

    [Token(Token = "0x600367A")]
    [Address(RVA = "0x1C4B7F0", Offset = "0x1C4A1F0", VA = "0x181C4B7F0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600367A token=0x600367A RVA=0x1C4B7F0");
    }

    [Token(Token = "0x600367B")]
    [Address(RVA = "0x1C4B880", Offset = "0x1C4A280", VA = "0x181C4B880", Slot = "4")]
    public override void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600367B token=0x600367B RVA=0x1C4B880");
    }

    [Token(Token = "0x600367C")]
    [Address(RVA = "0x1C4C0C0", Offset = "0x1C4AAC0", VA = "0x181C4C0C0")]
    public CutsceneActionCameraToTimelineRoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600367C token=0x600367C RVA=0x1C4C0C0");
    }

    [Token(Token = "0x600367D")]
    [Address(RVA = "0x1C4C0D0", Offset = "0x1C4AAD0", VA = "0x181C4C0D0")]
    static CutsceneActionCameraToTimelineRoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600367D token=0x600367D RVA=0x1C4C0D0");
    }
}
