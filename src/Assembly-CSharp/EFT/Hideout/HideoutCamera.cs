// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Cinemachine;
using DG.Tweening;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x2002686")]
public sealed class HideoutCamera : MonoBehaviour, IDisposable
{
    [Token(Token = "0x400D7B7")]
    private const int TP_CAMERA_PRIORITY = 10;

    [Token(Token = "0x400D7B8")]
    private const float ZOOM_TIME = 0.5f;

    [Token(Token = "0x400D7B9")]
    private const float MAX_ZOOM = 10f;

    [Token(Token = "0x400D7BA")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private CinemachineVirtualCamera _virtualCamera;

    [Token(Token = "0x400D7BB")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private RailCameraMoveSettings _railCameraMoveSettings;

    [Token(Token = "0x400D7BC")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private FreeSpaceCameraMoveSettings _freeSpaceCameraMoveSettings;

    [Token(Token = "0x400D7BD")]
    [FieldOffset(Offset = "0x38")]
    private float _defaultFOV;

    [Token(Token = "0x400D7BE")]
    [FieldOffset(Offset = "0x3C")]
    private float _currentFOV;

    [Token(Token = "0x400D7BF")]
    [FieldOffset(Offset = "0x40")]
    private Tweener _zoomTween;

    [Token(Token = "0x400D7C0")]
    [FieldOffset(Offset = "0x48")]
    private ECameraMoveType _cameraMoveType;

    [Token(Token = "0x400D7C1")]
    [FieldOffset(Offset = "0x50")]
    private ICameraMover _cameraMover;

    [Token(Token = "0x400D7C2")]
    [FieldOffset(Offset = "0x0")]
    public static bool NegativeDirection;

    [Token(Token = "0x17002311")]
    public Transform Transform
    {
        [Token(Token = "0x600F177")]
        [Address(RVA = "0xDC8C10", Offset = "0xDC7610", VA = "0x180DC8C10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F177 token=0x600F177 RVA=0xDC8C10"); }
    }

    [Token(Token = "0x17002312")]
    private float FieldOfView
    {
        [Token(Token = "0x600F178")]
        [Address(RVA = "0xDC8C30", Offset = "0xDC7630", VA = "0x180DC8C30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F178 token=0x600F178 RVA=0xDC8C30"); }
        [Token(Token = "0x600F179")]
        [Address(RVA = "0xDC8C50", Offset = "0xDC7650", VA = "0x180DC8C50")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F179 token=0x600F179 RVA=0xDC8C50"); }
    }

    [Token(Token = "0x600F17A")]
    [Address(RVA = "0xDC8CB0", Offset = "0xDC76B0", VA = "0x180DC8CB0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F17A token=0x600F17A RVA=0xDC8CB0");
    }

    [Token(Token = "0x600F17B")]
    [Address(RVA = "0xDC8CE0", Offset = "0xDC76E0", VA = "0x180DC8CE0")]
    public void Show(ECameraMoveType cameraMoveType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F17B token=0x600F17B RVA=0xDC8CE0");
    }

    [Token(Token = "0x600F17C")]
    [Address(RVA = "0xDC9030", Offset = "0xDC7A30", VA = "0x180DC9030")]
    public void Zoom(float? zoom)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F17C token=0x600F17C RVA=0xDC9030");
    }

    [Token(Token = "0x600F17D")]
    [Address(RVA = "0xDC92B0", Offset = "0xDC7CB0", VA = "0x180DC92B0")]
    public void Tick(bool panByScreenEdge)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F17D token=0x600F17D RVA=0xDC92B0");
    }

    [Token(Token = "0x600F17E")]
    [Address(RVA = "0xDC9330", Offset = "0xDC7D30", VA = "0x180DC9330")]
    public void SuppressEdgePan()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F17E token=0x600F17E RVA=0xDC9330");
    }

    [Token(Token = "0x600F17F")]
    [Address(RVA = "0xDC9380", Offset = "0xDC7D80", VA = "0x180DC9380")]
    public void SetPosition(object position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F17F token=0x600F17F RVA=0xDC9380");
    }

    [Token(Token = "0x600F180")]
    [Address(RVA = "0xDC9490", Offset = "0xDC7E90", VA = "0x180DC9490")]
    public void SetCameraActive(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F180 token=0x600F180 RVA=0xDC9490");
    }

    [Token(Token = "0x600F181")]
    [Address(RVA = "0xDC94C0", Offset = "0xDC7EC0", VA = "0x180DC94C0")]
    public void Move(Vector3 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F181 token=0x600F181 RVA=0xDC94C0");
    }

    [Token(Token = "0x600F182")]
    [Address(RVA = "0xDC9590", Offset = "0xDC7F90", VA = "0x180DC9590", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F182 token=0x600F182 RVA=0xDC9590");
    }

    [Token(Token = "0x600F183")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public HideoutCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F183 token=0x600F183 RVA=0x6C3700");
    }

    [Token(Token = "0x600F184")]
    [Address(RVA = "0xDC8C30", Offset = "0xDC7630", VA = "0x180DC8C30")]
    [CompilerGenerated]
    private float _003CZoom_003Eb__19_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F184 token=0x600F184 RVA=0xDC8C30");
    }

    [Token(Token = "0x600F185")]
    [Address(RVA = "0xDC8C50", Offset = "0xDC7650", VA = "0x180DC8C50")]
    [CompilerGenerated]
    private void _003CZoom_003Eb__19_1(float x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F185 token=0x600F185 RVA=0xDC8C50");
    }
}
