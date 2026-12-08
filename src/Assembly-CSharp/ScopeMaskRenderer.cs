// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.CameraControl;
using Il2CppDummyDll;
using Systems.Tools;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000E39")]
[ExecuteInEditMode]
public class ScopeMaskRenderer : MonoBehaviour
{
    [Token(Token = "0x40056C3")]
    [FieldOffset(Offset = "0x20")]
    private CommandBufferManager _commandBufferManager;

    [Token(Token = "0x40056C4")]
    [FieldOffset(Offset = "0x28")]
    private SSAACameraManager _ssaaCameraManager;

    [Token(Token = "0x40056C5")]
    [FieldOffset(Offset = "0x30")]
    private Shader _scopeMaskShader;

    [Token(Token = "0x40056C6")]
    [FieldOffset(Offset = "0x38")]
    private Material _opticMaskMeterial;

    [Token(Token = "0x40056C7")]
    [FieldOffset(Offset = "0x40")]
    private Material _collimatorMaskMeterial;

    [Token(Token = "0x40056C8")]
    [FieldOffset(Offset = "0x48")]
    private Shader _activeCollimatorMaskShader;

    [Token(Token = "0x40056C9")]
    [FieldOffset(Offset = "0x50")]
    private Material _activeCollimatorMaskMeterial;

    [Token(Token = "0x40056CA")]
    [FieldOffset(Offset = "0x58")]
    private RenderTexture _maskTexture;

    [Token(Token = "0x40056CB")]
    [FieldOffset(Offset = "0x60")]
    private CollimatorSight _activeCollimatorSight;

    [Token(Token = "0x40056CC")]
    [FieldOffset(Offset = "0x68")]
    private HashSet<CollimatorSight> _collimatorSights;

    [Token(Token = "0x40056CD")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Color _opticColor;

    [Token(Token = "0x40056CE")]
    [FieldOffset(Offset = "0x10")]
    private static readonly Color _сollimatorColor;

    [Token(Token = "0x40056CF")]
    [FieldOffset(Offset = "0x20")]
    private static readonly Color _activeCollimatorColor;

    [Token(Token = "0x40056D0")]
    [FieldOffset(Offset = "0x30")]
    private static readonly float _maxCollimatorSqrMagnitude;

    [Token(Token = "0x40056D1")]
    [FieldOffset(Offset = "0x34")]
    private static readonly int _scopeMask;

    [Token(Token = "0x40056D2")]
    [FieldOffset(Offset = "0x38")]
    private static readonly int _color;

    [Token(Token = "0x17000EF4")]
    private OpticSight CurrentOpticSight
    {
        [Token(Token = "0x60060C2")]
        [Address(RVA = "0x201E810", Offset = "0x201D210", VA = "0x18201E810")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060C2 token=0x60060C2 RVA=0x201E810"); }
    }

    [Token(Token = "0x60060C3")]
    [Address(RVA = "0x201E880", Offset = "0x201D280", VA = "0x18201E880")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060C3 token=0x60060C3 RVA=0x201E880");
    }

    [Token(Token = "0x60060C4")]
    [Address(RVA = "0x201ECD0", Offset = "0x201D6D0", VA = "0x18201ECD0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060C4 token=0x60060C4 RVA=0x201ECD0");
    }

    [Token(Token = "0x60060C5")]
    [Address(RVA = "0x201F090", Offset = "0x201DA90", VA = "0x18201F090")]
    private void OnCollimatorEnabled(CollimatorSight collimatorSight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060C5 token=0x60060C5 RVA=0x201F090");
    }

    [Token(Token = "0x60060C6")]
    [Address(RVA = "0x201F100", Offset = "0x201DB00", VA = "0x18201F100")]
    private void OnCollimatorDisabled(CollimatorSight collimatorSight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060C6 token=0x60060C6 RVA=0x201F100");
    }

    [Token(Token = "0x60060C7")]
    [Address(RVA = "0x201F160", Offset = "0x201DB60", VA = "0x18201F160")]
    private void OnCollimatorUpdated(CollimatorSight collimatorSight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060C7 token=0x60060C7 RVA=0x201F160");
    }

    [Token(Token = "0x60060C8")]
    [Address(RVA = "0x201F260", Offset = "0x201DC60", VA = "0x18201F260")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060C8 token=0x60060C8 RVA=0x201F260");
    }

    [Token(Token = "0x60060C9")]
    [Address(RVA = "0x201FB50", Offset = "0x201E550", VA = "0x18201FB50")]
    private void CameraRender(Camera currentCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060C9 token=0x60060C9 RVA=0x201FB50");
    }

    [Token(Token = "0x60060CA")]
    [Address(RVA = "0x201FE20", Offset = "0x201E820", VA = "0x18201FE20")]
    private void RenderBuffer(CommandBuffer buffer, Camera currentCamera, SSAA ssaa)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060CA token=0x60060CA RVA=0x201FE20");
    }

    [Token(Token = "0x60060CB")]
    [Address(RVA = "0x2020130", Offset = "0x201EB30", VA = "0x182020130")]
    private void CheckMaskTexture(Camera currentCamera, SSAA ssaa)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060CB token=0x60060CB RVA=0x2020130");
    }

    [Token(Token = "0x60060CC")]
    [Address(RVA = "0x2020500", Offset = "0x201EF00", VA = "0x182020500")]
    private void CleraAndSetBuffer(CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060CC token=0x60060CC RVA=0x2020500");
    }

    [Token(Token = "0x60060CD")]
    [Address(RVA = "0x20206C0", Offset = "0x201F0C0", VA = "0x1820206C0")]
    private void DrawOptic(CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060CD token=0x60060CD RVA=0x20206C0");
    }

    [Token(Token = "0x60060CE")]
    [Address(RVA = "0x2020940", Offset = "0x201F340", VA = "0x182020940")]
    private void DrawCollimators(CommandBuffer buffer, Camera currentCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060CE token=0x60060CE RVA=0x2020940");
    }

    [Token(Token = "0x60060CF")]
    [Address(RVA = "0x2020EB0", Offset = "0x201F8B0", VA = "0x182020EB0")]
    private void DrawActiveCollimator(CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060CF token=0x60060CF RVA=0x2020EB0");
    }

    [Token(Token = "0x60060D0")]
    [Address(RVA = "0x2021100", Offset = "0x201FB00", VA = "0x182021100")]
    private void CreateMaskTexture(Camera currentCamera, int width, int height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060D0 token=0x60060D0 RVA=0x2021100");
    }

    [Token(Token = "0x60060D1")]
    [Address(RVA = "0x2021230", Offset = "0x201FC30", VA = "0x182021230")]
    public ScopeMaskRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060D1 token=0x60060D1 RVA=0x2021230");
    }

    [Token(Token = "0x60060D2")]
    [Address(RVA = "0x2021330", Offset = "0x201FD30", VA = "0x182021330")]
    static ScopeMaskRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060D2 token=0x60060D2 RVA=0x2021330");
    }
}
