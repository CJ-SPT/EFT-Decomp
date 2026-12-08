// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E41")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class StuckFPS : MonoBehaviour
{
    [Token(Token = "0x4005715")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private int _minFramerate;

    [Token(Token = "0x4005716")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    private int _maxFramerate;

    [Token(Token = "0x4005717")]
    [FieldOffset(Offset = "0x28")]
    private RenderTexture _lastFrame;

    [Token(Token = "0x4005718")]
    [FieldOffset(Offset = "0x30")]
    private float _lastTimeOfCapturedFrame;

    [Token(Token = "0x60060F1")]
    [Address(RVA = "0x2025330", Offset = "0x2023D30", VA = "0x182025330")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060F1 token=0x60060F1 RVA=0x2025330");
    }

    [Token(Token = "0x60060F2")]
    [Address(RVA = "0x2025680", Offset = "0x2024080", VA = "0x182025680")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060F2 token=0x60060F2 RVA=0x2025680");
    }

    [Token(Token = "0x60060F3")]
    [Address(RVA = "0x2025710", Offset = "0x2024110", VA = "0x182025710")]
    public StuckFPS()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060F3 token=0x60060F3 RVA=0x2025710");
    }
}
