// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace GPUInstancer;

[Token(Token = "0x200135A")]
public class GPUInstancerHiZOcclusionGenerator : MonoBehaviour
{
    [Token(Token = "0x200135B")]
    public readonly struct EditorHandler : IDisposable
    {
        [Token(Token = "0x4007700")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly GPUInstancerHiZOcclusionGenerator _generator;

        [Token(Token = "0x4007701")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public readonly bool IsReady;

        [Token(Token = "0x6007DA6")]
        [Address(RVA = "0x22F1240", Offset = "0x22EFC40", VA = "0x1822F1240")]
        public EditorHandler(GPUInstancerHiZOcclusionGenerator generator, Camera camera)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DA6 token=0x6007DA6 RVA=0x22F1240");
        }

        [Token(Token = "0x6007DA7")]
        [Address(RVA = "0x22F1610", Offset = "0x22F0010", VA = "0x1822F1610", Slot = "4")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DA7 token=0x6007DA7 RVA=0x22F1610");
        }
    }

    [Token(Token = "0x40076EB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public bool debuggerEnabled;

    [Token(Token = "0x40076EC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x21")]
    public bool debuggerGUIOnTop;

    [Token(Token = "0x40076ED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    [Range(0f, 0.1f)]
    public float debuggerOverlay;

    [Token(Token = "0x40076EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [Range(0f, 16f)]
    public int debuggerMipLevel;

    [Token(Token = "0x40076EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [Header("For info only, don't change:")]
    public RenderTexture hiZDepthTexture;

    [Token(Token = "0x40076F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public Texture unityDepthTexture;

    [Token(Token = "0x40076F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public Vector2 hiZTextureSize;

    [Token(Token = "0x40076F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [HideInInspector]
    public bool isVREnabled;

    [Token(Token = "0x40076F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private Camera _mainCamera;

    [Token(Token = "0x40076F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private SSAA _ssaa;

    [Token(Token = "0x40076F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private int _previousScreenSizeX;

    [Token(Token = "0x40076F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    private int _previousScreenSizeY;

    [Token(Token = "0x40076F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private bool _isInvalid;

    [Token(Token = "0x40076F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
    private GPUIOcclusionCullingType occlusionCullingType;

    [Token(Token = "0x40076F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private Material _depthBlitMaterial;

    [Token(Token = "0x40076FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private int _hiZMipLevels;

    [Token(Token = "0x40076FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private RenderTexture[] _hiZMipLevelTextures;

    [Token(Token = "0x40076FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private RawImage _hiZDebugDepthTextureGUIImage;

    [Token(Token = "0x40076FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private GameObject _hiZOcclusionDebuggerGUI;

    [Token(Token = "0x40076FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private bool _debuggerGUIOnTopCached;

    [Token(Token = "0x40076FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x9C")]
    private float _debuggerOverlayCached;

    [Token(Token = "0x170012B9")]
    public int MipCount
    {
        [Token(Token = "0x6007D95")]
        [Address(RVA = "0x927290", Offset = "0x925C90", VA = "0x180927290")]
        get
        {
            // Reimplemented token=0x06007D95 nativeRVA=0x927290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._hiZMipLevels;
        }
    }

    [Token(Token = "0x6007D96")]
    [Address(RVA = "0x22EDDA0", Offset = "0x22EC7A0", VA = "0x1822EDDA0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D96 token=0x6007D96 RVA=0x22EDDA0");
    }

    [Token(Token = "0x6007D97")]
    [Address(RVA = "0x22EDE60", Offset = "0x22EC860", VA = "0x1822EDE60")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D97 token=0x6007D97 RVA=0x22EDE60");
    }

    [Token(Token = "0x6007D98")]
    [Address(RVA = "0x22EE2C0", Offset = "0x22ECCC0", VA = "0x1822EE2C0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D98 token=0x6007D98 RVA=0x22EE2C0");
    }

    [Token(Token = "0x6007D99")]
    [Address(RVA = "0x22EE6A0", Offset = "0x22ED0A0", VA = "0x1822EE6A0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D99 token=0x6007D99 RVA=0x22EE6A0");
    }

    [Token(Token = "0x6007D9A")]
    [Address(RVA = "0x22EEA00", Offset = "0x22ED400", VA = "0x1822EEA00")]
    public void Initialize([Optional] Camera occlusionCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D9A token=0x6007D9A RVA=0x22EEA00");
    }

    [Token(Token = "0x6007D9B")]
    [Address(RVA = "0x22EF0F0", Offset = "0x22EDAF0", VA = "0x1822EF0F0")]
    private int GetPixelWidth()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D9B token=0x6007D9B RVA=0x22EF0F0");
    }

    [Token(Token = "0x6007D9C")]
    [Address(RVA = "0x22EF350", Offset = "0x22EDD50", VA = "0x1822EF350")]
    private int GetPixelHeight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D9C token=0x6007D9C RVA=0x22EF350");
    }

    [Token(Token = "0x6007D9D")]
    [Address(RVA = "0x22EF5B0", Offset = "0x22EDFB0", VA = "0x1822EF5B0")]
    private void OnEndCameraRenderingSRP(ScriptableRenderContext context, Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D9D token=0x6007D9D RVA=0x22EF5B0");
    }

    [Token(Token = "0x6007D9E")]
    [Address(RVA = "0x22EF5C0", Offset = "0x22EDFC0", VA = "0x1822EF5C0")]
    private void OnEndCameraRendering(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D9E token=0x6007D9E RVA=0x22EF5C0");
    }

    [Token(Token = "0x6007D9F")]
    [Address(RVA = "0x22EFB10", Offset = "0x22EE510", VA = "0x1822EFB10")]
    private void UpdateTextureWithComputeShader(int offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D9F token=0x6007D9F RVA=0x22EFB10");
    }

    [Token(Token = "0x6007DA0")]
    [Address(RVA = "0x22EFC90", Offset = "0x22EE690", VA = "0x1822EFC90")]
    private void OnEndCameraRenderingBlit(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DA0 token=0x6007DA0 RVA=0x22EFC90");
    }

    [Token(Token = "0x6007DA1")]
    [Address(RVA = "0x22F0050", Offset = "0x22EEA50", VA = "0x1822F0050")]
    private void CreateHiZDepthTexture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DA1 token=0x6007DA1 RVA=0x22F0050");
    }

    [Token(Token = "0x6007DA2")]
    [Address(RVA = "0x22F0A40", Offset = "0x22EF440", VA = "0x1822F0A40")]
    private void HandleScreenSizeChange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DA2 token=0x6007DA2 RVA=0x22F0A40");
    }

    [Token(Token = "0x6007DA3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void HandleHiZDebugger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DA3 token=0x6007DA3 RVA=0x6C2000");
    }

    [Token(Token = "0x6007DA4")]
    [Address(RVA = "0x22F0C10", Offset = "0x22EF610", VA = "0x1822F0C10")]
    private void CreateHiZDebuggerCanvas()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DA4 token=0x6007DA4 RVA=0x22F0C10");
    }

    [Token(Token = "0x6007DA5")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public GPUInstancerHiZOcclusionGenerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DA5 token=0x6007DA5 RVA=0x6C3700");
    }
}
