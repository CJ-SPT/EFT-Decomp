// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Cinemachine;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x2002688")]
public sealed class HideoutCameraController : UIElement
{
    [Token(Token = "0x400D7C6")]
    public const float TRANSITION_TIME = 0.8f;

    [Token(Token = "0x400D7C7")]
    private const int LOW_PRIORITY = 5;

    [Token(Token = "0x400D7C8")]
    private const int HIGH_PRIORITY = 15;

    [Token(Token = "0x400D7C9")]
    private const int DEFAULT_RAIL_CAMERA_POSITION = 68;

    [Token(Token = "0x400D7CA")]
    [FieldOffset(Offset = "0x70")]
    private readonly Vector3 DEFAULT_FREE_SPACE_CAMERA_POSITION;

    [Token(Token = "0x400D7CB")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private HideoutCamera[] _camerasWithPath;

    [Token(Token = "0x400D7CC")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private CinemachineVirtualCamera _playerCamera;

    [Token(Token = "0x400D7CD")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private ECameraMoveType _cameraMoveType;

    [Token(Token = "0x400D7CE")]
    [FieldOffset(Offset = "0x94")]
    private int _currentCameraIndex;

    [Token(Token = "0x400D7CF")]
    [FieldOffset(Offset = "0x98")]
    private bool _isActive;

    [Token(Token = "0x400D7D0")]
    [FieldOffset(Offset = "0x99")]
    private bool _nightVisionState;

    [Token(Token = "0x400D7D1")]
    [FieldOffset(Offset = "0x9A")]
    private bool _enableFlashLightForce;

    [Token(Token = "0x400D7D2")]
    [FieldOffset(Offset = "0x9B")]
    private bool _interactionEnabled;

    [Token(Token = "0x400D7D3")]
    [FieldOffset(Offset = "0x9C")]
    private bool _selectionState;

    [Token(Token = "0x400D7D4")]
    [FieldOffset(Offset = "0x9D")]
    private bool _surroundingIllumination;

    [Token(Token = "0x17002313")]
    private HideoutCamera CurrentCamera
    {
        [Token(Token = "0x600F186")]
        [Address(RVA = "0xDC96C0", Offset = "0xDC80C0", VA = "0x180DC96C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F186 token=0x600F186 RVA=0xDC96C0"); }
    }

    [Token(Token = "0x17002314")]
    public bool EnableFlashLightForce
    {
        [Token(Token = "0x600F187")]
        [Address(RVA = "0xDC9700", Offset = "0xDC8100", VA = "0x180DC9700")]
        get
        {
            // Reimplemented token=0x0600F187 nativeRVA=0xDC9700.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._enableFlashLightForce;
        }
        [Token(Token = "0x600F188")]
        [Address(RVA = "0xDC9710", Offset = "0xDC8110", VA = "0x180DC9710")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F188 token=0x600F188 RVA=0xDC9710"); }
    }

    [Token(Token = "0x17002315")]
    public bool NightVisionState
    {
        [Token(Token = "0x600F189")]
        [Address(RVA = "0xDC9720", Offset = "0xDC8120", VA = "0x180DC9720")]
        get
        {
            // Reimplemented token=0x0600F189 nativeRVA=0xDC9720.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._nightVisionState;
        }
        [Token(Token = "0x600F18A")]
        [Address(RVA = "0xDC9730", Offset = "0xDC8130", VA = "0x180DC9730")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F18A token=0x600F18A RVA=0xDC9730"); }
    }

    [Token(Token = "0x17002316")]
    public bool CameraIsInThirdPerson
    {
        [Token(Token = "0x600F18B")]
        [Address(RVA = "0xDC9740", Offset = "0xDC8140", VA = "0x180DC9740")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F18B token=0x600F18B RVA=0xDC9740"); }
    }

    [Token(Token = "0x17002317")]
    public bool AreaSelected
    {
        [Token(Token = "0x600F18C")]
        [Address(RVA = "0xDC9A00", Offset = "0xDC8400", VA = "0x180DC9A00")]
        get
        {
            // Reimplemented token=0x0600F18C nativeRVA=0xDC9A00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._selectionState;
        }
        [Token(Token = "0x600F18D")]
        [Address(RVA = "0xDC9A10", Offset = "0xDC8410", VA = "0x180DC9A10")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F18D token=0x600F18D RVA=0xDC9A10"); }
    }

    [Token(Token = "0x17002318")]
    public bool SurroundingIllumination
    {
        [Token(Token = "0x600F18E")]
        [Address(RVA = "0xDC9AB0", Offset = "0xDC84B0", VA = "0x180DC9AB0")]
        get
        {
            // Reimplemented token=0x0600F18E nativeRVA=0xDC9AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._surroundingIllumination;
        }
        [Token(Token = "0x600F18F")]
        [Address(RVA = "0xDC9AC0", Offset = "0xDC84C0", VA = "0x180DC9AC0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F18F token=0x600F18F RVA=0xDC9AC0"); }
    }

    [Token(Token = "0x600F190")]
    [Address(RVA = "0xDC9AD0", Offset = "0xDC84D0", VA = "0x180DC9AD0")]
    public void OnEnterHideoutMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F190 token=0x600F190 RVA=0xDC9AD0");
    }

    [Token(Token = "0x600F191")]
    [Address(RVA = "0xDC9AD0", Offset = "0xDC84D0", VA = "0x180DC9AD0")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F191 token=0x600F191 RVA=0xDC9AD0");
    }

    [Token(Token = "0x600F192")]
    [Address(RVA = "0xDC9B90", Offset = "0xDC8590", VA = "0x180DC9B90")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F192 token=0x600F192 RVA=0xDC9B90");
    }

    [Token(Token = "0x600F193")]
    [Address(RVA = "0xDC9C50", Offset = "0xDC8650", VA = "0x180DC9C50")]
    private void OnFovChangedHandler(float fov)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F193 token=0x600F193 RVA=0xDC9C50");
    }

    [Token(Token = "0x600F194")]
    [Address(RVA = "0xDC9D90", Offset = "0xDC8790", VA = "0x180DC9D90")]
    public void ResetPlayerPosition(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F194 token=0x600F194 RVA=0xDC9D90");
    }

    [Token(Token = "0x600F195")]
    [Address(RVA = "0xDCA040", Offset = "0xDC8A40", VA = "0x180DCA040")]
    public void SetPositionAndRotation(Vector3 position, Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F195 token=0x600F195 RVA=0xDCA040");
    }

    [Token(Token = "0x600F196")]
    [Address(RVA = "0xDCA130", Offset = "0xDC8B30", VA = "0x180DCA130")]
    public void MoveCamera(Vector3 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F196 token=0x600F196 RVA=0xDCA130");
    }

    [Token(Token = "0x600F197")]
    [Address(RVA = "0xDCA280", Offset = "0xDC8C80", VA = "0x180DCA280")]
    public void SwitchCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F197 token=0x600F197 RVA=0xDCA280");
    }

    [Token(Token = "0x600F198")]
    [Address(RVA = "0xDCA2D0", Offset = "0xDC8CD0", VA = "0x180DCA2D0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F198 token=0x600F198 RVA=0xDCA2D0");
    }

    [Token(Token = "0x600F199")]
    [Address(RVA = "0xDCA3E0", Offset = "0xDC8DE0", VA = "0x180DCA3E0")]
    private void SuppressEdgePan()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F199 token=0x600F199 RVA=0xDCA3E0");
    }

    [Token(Token = "0x600F19A")]
    [Address(RVA = "0xDCA450", Offset = "0xDC8E50", VA = "0x180DCA450")]
    private void UpdateFlashlight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F19A token=0x600F19A RVA=0xDCA450");
    }

    [Token(Token = "0x600F19B")]
    [Address(RVA = "0xDCA510", Offset = "0xDC8F10", VA = "0x180DCA510")]
    public void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F19B token=0x600F19B RVA=0xDCA510");
    }

    [Token(Token = "0x600F19C")]
    [Address(RVA = "0xDCA850", Offset = "0xDC9250", VA = "0x180DCA850")]
    public void SetActiveState(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F19C token=0x600F19C RVA=0xDCA850");
    }

    [Token(Token = "0x600F19D")]
    [Address(RVA = "0xDCA890", Offset = "0xDC9290", VA = "0x180DCA890")]
    public void SetCameraPosition(object position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F19D token=0x600F19D RVA=0xDCA890");
    }

    [Token(Token = "0x600F19E")]
    [Address(RVA = "0xDCAA00", Offset = "0xDC9400", VA = "0x180DCAA00")]
    public void Zoom(float? value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F19E token=0x600F19E RVA=0xDCAA00");
    }

    [Token(Token = "0x600F19F")]
    [Address(RVA = "0xDCAD20", Offset = "0xDC9720", VA = "0x180DCAD20")]
    private void SetCurrentCamera(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F19F token=0x600F19F RVA=0xDCAD20");
    }

    [Token(Token = "0x600F1A0")]
    [Address(RVA = "0xDCADE0", Offset = "0xDC97E0", VA = "0x180DCADE0")]
    private void ChangeCameraMover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1A0 token=0x600F1A0 RVA=0xDCADE0");
    }

    [Token(Token = "0x600F1A1")]
    [Address(RVA = "0xDCADF0", Offset = "0xDC97F0", VA = "0x180DCADF0")]
    public void SetInteractable(bool canInteract)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1A1 token=0x600F1A1 RVA=0xDCADF0");
    }

    [Token(Token = "0x600F1A2")]
    [Address(RVA = "0xDCAE00", Offset = "0xDC9800", VA = "0x180DCAE00")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1A2 token=0x600F1A2 RVA=0xDCAE00");
    }

    [Token(Token = "0x600F1A3")]
    [Address(RVA = "0xDCAE10", Offset = "0xDC9810", VA = "0x180DCAE10")]
    public HideoutCameraController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1A3 token=0x600F1A3 RVA=0xDCAE10");
    }
}
