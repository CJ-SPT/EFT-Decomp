// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.CameraControl;

[Token(Token = "0x20034C8")]
public class PlayerCameraController : MonoBehaviour
{
    [Token(Token = "0x20034C9")]
    private delegate CameraState CameraStateFactoryDelegate(PlayerCameraController playerCameraController);

    [Serializable]
    [Token(Token = "0x20034CA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4010E28")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4010E29")]
        [FieldOffset(Offset = "0x8")]
        public static CameraStateFactoryDelegate _003C_003E9__47_0;

        [Token(Token = "0x4010E2A")]
        [FieldOffset(Offset = "0x10")]
        public static CameraStateFactoryDelegate _003C_003E9__47_1;

        [Token(Token = "0x4010E2B")]
        [FieldOffset(Offset = "0x18")]
        public static CameraStateFactoryDelegate _003C_003E9__47_2;

        [Token(Token = "0x6014143")]
        [Address(RVA = "0x12EDB80", Offset = "0x12EC580", VA = "0x1812EDB80")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014143 token=0x6014143 RVA=0x12EDB80");
        }

        [Token(Token = "0x6014144")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014144 token=0x6014144 RVA=0x6C2000");
        }

        [Token(Token = "0x6014145")]
        [Address(RVA = "0x12EDC20", Offset = "0x12EC620", VA = "0x1812EDC20")]
        internal CameraState _003CGetOperationFactoryDelegates_003Eb__47_0(PlayerCameraController playerCamera)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014145 token=0x6014145 RVA=0x12EDC20");
        }

        [Token(Token = "0x6014146")]
        [Address(RVA = "0x12EDC80", Offset = "0x12EC680", VA = "0x1812EDC80")]
        internal CameraState _003CGetOperationFactoryDelegates_003Eb__47_1(PlayerCameraController playerCamera)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014146 token=0x6014146 RVA=0x12EDC80");
        }

        [Token(Token = "0x6014147")]
        [Address(RVA = "0x12EDD70", Offset = "0x12EC770", VA = "0x1812EDD70")]
        internal CameraState _003CGetOperationFactoryDelegates_003Eb__47_2(PlayerCameraController playerCamera)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014147 token=0x6014147 RVA=0x12EDD70");
        }
    }

    [Token(Token = "0x4010E16")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private EUpdateQueue _playerUpdateQueue;

    [Token(Token = "0x4010E17")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static Action<PlayerCameraController, Camera> m_OnPlayerCameraControllerCreated;

    [Token(Token = "0x4010E18")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private static Action m_OnPlayerCameraControllerDestroyed;

    [Token(Token = "0x4010E19")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Player Player__BackingField;

    [Token(Token = "0x4010E1A")]
    [FieldOffset(Offset = "0x30")]
    public bool ExternalControl;

    [Token(Token = "0x4010E1B")]
    [FieldOffset(Offset = "0x31")]
    [CompilerGenerated]
    private bool IsInSpectatorCamera__BackingField;

    [Token(Token = "0x4010E1C")]
    [FieldOffset(Offset = "0x38")]
    private CameraState _currentCameraState;

    [Token(Token = "0x4010E1D")]
    [FieldOffset(Offset = "0x40")]
    private readonly Dictionary<Type, CameraState> _internalState;

    [Token(Token = "0x4010E1E")]
    [FieldOffset(Offset = "0x48")]
    private Dictionary<Type, CameraStateFactoryDelegate> _operationFactory;

    [Token(Token = "0x4010E1F")]
    [FieldOffset(Offset = "0x50")]
    private IVisorEffect _visorsEffect;

    [Token(Token = "0x4010E20")]
    [FieldOffset(Offset = "0x58")]
    private Action _pointOfViewUnsubscribe;

    [Token(Token = "0x4010E21")]
    [FieldOffset(Offset = "0x60")]
    private bool _onFaceShieldChangedIsLive;

    [Token(Token = "0x4010E22")]
    [FieldOffset(Offset = "0x68")]
    private Action _nightVisionSubscription;

    [Token(Token = "0x4010E23")]
    [FieldOffset(Offset = "0x70")]
    private Action _thermalVisionSubscription;

    [Token(Token = "0x4010E24")]
    [FieldOffset(Offset = "0x78")]
    private Action _faceShieldSubscription;

    [Token(Token = "0x4010E25")]
    [FieldOffset(Offset = "0x80")]
    private Action _faceCoverShieldSubscription;

    [Token(Token = "0x4010E26")]
    [FieldOffset(Offset = "0x88")]
    private Action _faceCoverMaskSubscription;

    [Token(Token = "0x4010E27")]
    [FieldOffset(Offset = "0x90")]
    private IHysteresisFilter _visorsSwitcher;

    [Token(Token = "0x170034B9")]
    public Camera Camera
    {
        [Token(Token = "0x6014125")]
        [Address(RVA = "0x12EAFA0", Offset = "0x12E99A0", VA = "0x1812EAFA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014125 token=0x6014125 RVA=0x12EAFA0"); }
    }

    [Token(Token = "0x170034BA")]
    public Player Player
    {
        [Token(Token = "0x6014126")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014126 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Player__BackingField;
        }
        [Token(Token = "0x6014127")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014127 token=0x6014127 RVA=0x7246B0"); }
    }

    [Token(Token = "0x170034BB")]
    public bool IsInSpectatorCamera
    {
        [Token(Token = "0x6014128")]
        [Address(RVA = "0xC814D0", Offset = "0xC7FED0", VA = "0x180C814D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014128 nativeRVA=0xC814D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInSpectatorCamera__BackingField;
        }
        [Token(Token = "0x6014129")]
        [Address(RVA = "0xC814E0", Offset = "0xC7FEE0", VA = "0x180C814E0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06014129 nativeRVA=0xC814E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInSpectatorCamera__BackingField = value;
        }
    }

    [Token(Token = "0x170034BC")]
    private ICameraManager CameraManager
    {
        [Token(Token = "0x601412A")]
        [Address(RVA = "0xC61D70", Offset = "0xC60770", VA = "0x180C61D70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601412A token=0x601412A RVA=0xC61D70"); }
    }

    [Token(Token = "0x170034BD")]
    private bool IsSpectatorCameraActive
    {
        [Token(Token = "0x601412E")]
        [Address(RVA = "0x12EBE20", Offset = "0x12EA820", VA = "0x1812EBE20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601412E token=0x601412E RVA=0x12EBE20"); }
    }

    [Token(Token = "0x14000412")]
    public static event Action<PlayerCameraController, Camera> OnPlayerCameraControllerCreated
    {
        [Token(Token = "0x6014121")]
        [Address(RVA = "0x12EAB20", Offset = "0x12E9520", VA = "0x1812EAB20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014121 token=0x6014121 RVA=0x12EAB20"); }
        [Token(Token = "0x6014122")]
        [Address(RVA = "0x12EAC50", Offset = "0x12E9650", VA = "0x1812EAC50")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014122 token=0x6014122 RVA=0x12EAC50"); }
    }

    [Token(Token = "0x14000413")]
    public static event Action OnPlayerCameraControllerDestroyed
    {
        [Token(Token = "0x6014123")]
        [Address(RVA = "0x12EAD80", Offset = "0x12E9780", VA = "0x1812EAD80")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014123 token=0x6014123 RVA=0x12EAD80"); }
        [Token(Token = "0x6014124")]
        [Address(RVA = "0x12EAE90", Offset = "0x12E9890", VA = "0x1812EAE90")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014124 token=0x6014124 RVA=0x12EAE90"); }
    }

    [Token(Token = "0x601412B")]
    [Address(RVA = "0x12EAFF0", Offset = "0x12E99F0", VA = "0x1812EAFF0")]
    public static PlayerCameraController Create(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601412B token=0x601412B RVA=0x12EAFF0");
    }

    [Token(Token = "0x601412C")]
    [Address(RVA = "0x12EB230", Offset = "0x12E9C30", VA = "0x1812EB230")]
    public static void Destroy(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601412C token=0x601412C RVA=0x12EB230");
    }

    [Token(Token = "0x601412D")]
    [Address(RVA = "0x12EB4C0", Offset = "0x12E9EC0", VA = "0x1812EB4C0")]
    private PlayerCameraController Construct(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601412D token=0x601412D RVA=0x12EB4C0");
    }

    [Token(Token = "0x601412F")]
    [Address(RVA = "0x12EBEA0", Offset = "0x12EA8A0", VA = "0x1812EBEA0")]
    private void OnFaceShieldChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601412F token=0x601412F RVA=0x12EBEA0");
    }

    [Token(Token = "0x6014130")]
    [Address(RVA = "0x12EBF40", Offset = "0x12EA940", VA = "0x1812EBF40")]
    private void OnFaceCoverShieldChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014130 token=0x6014130 RVA=0x12EBF40");
    }

    [Token(Token = "0x6014131")]
    [Address(RVA = "0x12EBFE0", Offset = "0x12EA9E0", VA = "0x1812EBFE0")]
    private void OnFaceCoverMaskChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014131 token=0x6014131 RVA=0x12EBFE0");
    }

    [Token(Token = "0x6014132")]
    [Address(RVA = "0x12EC1C0", Offset = "0x12EABC0", VA = "0x1812EC1C0")]
    private void OnFaceShieldComponentChanged(FaceShieldComponent faceShield)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014132 token=0x6014132 RVA=0x12EC1C0");
    }

    [Token(Token = "0x6014133")]
    [Address(RVA = "0x12EC3B0", Offset = "0x12EADB0", VA = "0x1812EC3B0")]
    private void OnNightVisionChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014133 token=0x6014133 RVA=0x12EC3B0");
    }

    [Token(Token = "0x6014134")]
    [Address(RVA = "0x12EC5F0", Offset = "0x12EAFF0", VA = "0x1812EC5F0")]
    private void OnThermalVisionChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014134 token=0x6014134 RVA=0x12EC5F0");
    }

    [Token(Token = "0x6014135")]
    [Address(RVA = "0x12EC830", Offset = "0x12EB230", VA = "0x1812EC830")]
    public void EnterSpectatorMode(ObservedPlayerView target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014135 token=0x6014135 RVA=0x12EC830");
    }

    [Token(Token = "0x6014136")]
    [Address(RVA = "0x12EC890", Offset = "0x12EB290", VA = "0x1812EC890")]
    public void SetSpectatingTarget(ObservedPlayerView target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014136 token=0x6014136 RVA=0x12EC890");
    }

    [Token(Token = "0x6014137")]
    public void InitiateOperation<TCreateOperation>()
        where TCreateOperation : CameraState
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014137 token=0x6014137 RVA=unavailable");
    }

    [Token(Token = "0x6014138")]
    [Address(RVA = "0x12EC910", Offset = "0x12EB310", VA = "0x1812EC910")]
    private Dictionary<Type, CameraStateFactoryDelegate> GetOperationFactoryDelegates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014138 token=0x6014138 RVA=0x12EC910");
    }

    [Token(Token = "0x6014139")]
    [Address(RVA = "0x12ECE50", Offset = "0x12EB850", VA = "0x1812ECE50")]
    public void UpdatePointOfView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014139 token=0x6014139 RVA=0x12ECE50");
    }

    [Token(Token = "0x601413A")]
    [Address(RVA = "0x12ECEB0", Offset = "0x12EB8B0", VA = "0x1812ECEB0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601413A token=0x601413A RVA=0x12ECEB0");
    }

    [Token(Token = "0x601413B")]
    [Address(RVA = "0x12ECF30", Offset = "0x12EB930", VA = "0x1812ECF30")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601413B token=0x601413B RVA=0x12ECF30");
    }

    [Token(Token = "0x601413C")]
    [Address(RVA = "0x12ECFC0", Offset = "0x12EB9C0", VA = "0x1812ECFC0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601413C token=0x601413C RVA=0x12ECFC0");
    }

    [Token(Token = "0x601413D")]
    [Address(RVA = "0x12ED5F0", Offset = "0x12EBFF0", VA = "0x1812ED5F0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601413D token=0x601413D RVA=0x12ED5F0");
    }

    [Token(Token = "0x601413E")]
    [Address(RVA = "0x12ED860", Offset = "0x12EC260", VA = "0x1812ED860")]
    public PlayerCameraController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601413E token=0x601413E RVA=0x12ED860");
    }
}
