// REIMPLEMENTED GAME SOURCE. Native-backed lifecycle and forwarding behavior.
// Evidence: evidence/renderstack-lifecycle-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003C3")]
public class RenderStackBehavior : RenderStackSetup
{
    [Token(Token = "0x40018D2")]
    [FieldOffset(Offset = "0x28")]
    private RenderStack _renderStack;

    [Token(Token = "0x40018D3")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Camera _camera;

    [Token(Token = "0x40018D4")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private RenderStackStructure.Data.CameraType _cameraType;

    [Token(Token = "0x6001948")]
    public T GetImageEffect<T>()
        where T : class, IImageEffect
    {
        // Reimplemented token=0x06001948; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        return _renderStack?.GetImageEffect<T>(_cameraType);
    }

    [Token(Token = "0x6001949")]
    public T GetFeature<T>()
        where T : class, IFeature
    {
        // Reimplemented token=0x06001949; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        return _renderStack?.GetFeature<T>();
    }

    [Token(Token = "0x600194A")]
    [Address(RVA = "0x4A81970", Offset = "0x4A80370", VA = "0x184A81970")]
    private void Awake()
    {
        // Reimplemented token=0x0600194A; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        Initialize();
        Camera camera = _camera;
        RenderStackStructure.Data.CameraType cameraType = _cameraType;
        EmptyPresenter presenter = new EmptyPresenter(camera);
        _renderStack.RegisterCamera(new CameraInfo(camera, cameraType, presenter));
    }

    [Token(Token = "0x600194B")]
    [Address(RVA = "0xD30740", Offset = "0xD2F140", VA = "0x180D30740")]
    private void OnDestroy()
    {
        // Reimplemented token=0x0600194B; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        Deinitialize();
    }

    [Token(Token = "0x600194C")]
    [Address(RVA = "0x4A81AA0", Offset = "0x4A804A0", VA = "0x184A81AA0")]
    private void Update()
    {
        // Reimplemented token=0x0600194C; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        _renderStack?.EarlyUpdate();
    }

    [Token(Token = "0x600194D")]
    [Address(RVA = "0x4A81AC0", Offset = "0x4A804C0", VA = "0x184A81AC0")]
    private void LateUpdate()
    {
        // Reimplemented token=0x0600194D; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        _renderStack?.LateUpdate();
    }

    [Token(Token = "0x600194E")]
    [Address(RVA = "0x4A81AE0", Offset = "0x4A804E0", VA = "0x184A81AE0", Slot = "4")]
    public override void Initialize()
    {
        // Reimplemented token=0x0600194E; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        if (_renderStack != null)
        {
            throw new InvalidOperationException("RenderStackBehavior is already initialized");
        }
        _renderStack = new RenderStack(Profile, null);
    }

    [Token(Token = "0x600194F")]
    [Address(RVA = "0x4A81BF0", Offset = "0x4A805F0", VA = "0x184A81BF0", Slot = "5")]
    public override void Deinitialize()
    {
        // Reimplemented token=0x0600194F; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        RenderStack current = _renderStack;
        _renderStack = null;
        current?.Dispose();
    }

    [Token(Token = "0x6001950")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public RenderStackBehavior()
    {
        // Reimplemented token=0x06001950; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
    }
}
