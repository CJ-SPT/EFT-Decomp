// REVIEWED RENDERER SUPPORT. Original identities retained; enclosing partial/abstract contracts stay explicit.
// Evidence: evidence/renderstack-camera-renderer-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.Data;

[Token(Token = "0x2000399")]
public class CameraInfo
{
    [Token(Token = "0x400186A")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly IPresenter Presenter__BackingField;

    [Token(Token = "0x400186B")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly Camera Camera__BackingField;

    [Token(Token = "0x400186C")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly CameraType CameraType__BackingField;

    [Token(Token = "0x170008F8")]
    public IPresenter Presenter
    {
        [Token(Token = "0x600184E")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600184E nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Presenter__BackingField;
        }
    }

    [Token(Token = "0x170008F9")]
    public Camera Camera
    {
        [Token(Token = "0x600184F")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600184F nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Camera__BackingField;
        }
    }

    [Token(Token = "0x170008FA")]
    public CameraType CameraType
    {
        [Token(Token = "0x6001850")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001850 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.CameraType__BackingField;
        }
    }

    [Token(Token = "0x6001851")]
    [Address(RVA = "0x4A75B10", Offset = "0x4A74510", VA = "0x184A75B10")]
    public CameraInfo(Camera camera, CameraType cameraType, IPresenter presenter)
    {
        // Reimplemented token=0x06001851 nativeRVA=0x4A75B10.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        Camera__BackingField = camera;
        CameraType__BackingField = cameraType;
        Presenter__BackingField = presenter;
    }
}
