// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.ScopeMaskRenderingStructure;
using UnityEngine;

namespace EFT.CameraControl;

[Token(Token = "0x20034D2")]
[ExecuteAlways]
public class OpticSight : MonoBehaviour, IOpticSight
{
    [Token(Token = "0x20034D3")]
    [CompilerGenerated]
    private sealed class _003CFadeDecorLensRoutine_003Ed__51 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4010E6C")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010E6D")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4010E6E")]
        [FieldOffset(Offset = "0x20")]
        public OpticSight _003C_003E4__this;

        [Token(Token = "0x4010E6F")]
        [FieldOffset(Offset = "0x28")]
        public float targetOpacity;

        [Token(Token = "0x4010E70")]
        [FieldOffset(Offset = "0x2C")]
        private float _003CstartTime_003E5__2;

        [Token(Token = "0x4010E71")]
        [FieldOffset(Offset = "0x30")]
        private float _003CstartOpacity_003E5__3;

        [Token(Token = "0x170034E8")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60141A0")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141A0 token=0x60141A0 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170034E9")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60141A2")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141A2 token=0x60141A2 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601419D")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CFadeDecorLensRoutine_003Ed__51(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601419D token=0x601419D RVA=0x6C2010");
        }

        [Token(Token = "0x601419E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601419E token=0x601419E RVA=0x6C2000");
        }

        [Token(Token = "0x601419F")]
        [Address(RVA = "0x12F1780", Offset = "0x12F0180", VA = "0x1812F1780", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601419F token=0x601419F RVA=0x12F1780");
        }

        [Token(Token = "0x60141A1")]
        [Address(RVA = "0x12F1AB0", Offset = "0x12F04B0", VA = "0x1812F1AB0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141A1 token=0x60141A1 RVA=0x12F1AB0");
        }
    }

    [Token(Token = "0x4010E55")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _switchToSightId;

    [Token(Token = "0x4010E56")]
    private const float DEFAULT_DEPTH_BIAS = 0.15f;

    [Token(Token = "0x4010E57")]
    private const float LENS_OFF_SWITCH = 1f;

    [Token(Token = "0x4010E58")]
    [FieldOffset(Offset = "0x20")]
    private float _decorLensOpacity;

    [Token(Token = "0x4010E59")]
    [FieldOffset(Offset = "0x28")]
    private Coroutine _fadeRoutine;

    [Token(Token = "0x4010E5A")]
    [FieldOffset(Offset = "0x30")]
    private bool _forceLensFade;

    [Token(Token = "0x4010E5B")]
    [FieldOffset(Offset = "0x31")]
    private bool _isLensHidden;

    [Token(Token = "0x4010E5C")]
    [FieldOffset(Offset = "0x32")]
    private bool _hasCameraFeed;

    [Token(Token = "0x4010E5D")]
    [FieldOffset(Offset = "0x38")]
    private MaterialPropertyBlock _lensPropertyBlock;

    [Token(Token = "0x4010E5E")]
    [FieldOffset(Offset = "0x40")]
    private MaterialPropertyBlock _decorLensPropertyBlock;

    [Token(Token = "0x4010E5F")]
    [FieldOffset(Offset = "0x48")]
    public Renderer LensRenderer;

    [Token(Token = "0x4010E60")]
    [FieldOffset(Offset = "0x50")]
    public Renderer DecorLensRenderer;

    [Token(Token = "0x4010E61")]
    [FieldOffset(Offset = "0x58")]
    public Transform ScopeTransform;

    [Token(Token = "0x4010E62")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    public float DistanceToCamera;

    [Token(Token = "0x4010E63")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private OpticSettings _opticSettings;

    [Token(Token = "0x4010E64")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    public float DecorLensFadeDuration;

    [Token(Token = "0x4010E65")]
    [FieldOffset(Offset = "0x74")]
    [SerializeField]
    public float DecorLensFadeMin;

    [Token(Token = "0x4010E66")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    public float DecorLensFadeMax;

    [Token(Token = "0x4010E67")]
    [FieldOffset(Offset = "0x7C")]
    [Tooltip("ALARM! Consumes a lot of CPU!")]
    [SerializeField]
    public bool IsThermalSightAvailableAt45Degrees;

    [Token(Token = "0x4010E68")]
    [FieldOffset(Offset = "0x80")]
    [Space]
    [SerializeField]
    private Vector2 _sightParams;

    [Token(Token = "0x4010E69")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private Renderer Renderer__BackingField;

    [Token(Token = "0x4010E6A")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private Mesh Mesh__BackingField;

    [Token(Token = "0x4010E6B")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private Material Material__BackingField;

    [Token(Token = "0x170034E0")]
    public bool IsEnabled
    {
        [Token(Token = "0x6014183")]
        [Address(RVA = "0x819770", Offset = "0x818170", VA = "0x180819770", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014183 token=0x6014183 RVA=0x819770"); }
    }

    [Token(Token = "0x170034E1")]
    public OpticSettings OpticSettings
    {
        [Token(Token = "0x6014184")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x06014184 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._opticSettings;
        }
    }

    [Token(Token = "0x170034E2")]
    public EScopeType ScopeType
    {
        [Token(Token = "0x6014185")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014185 token=0x6014185 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x170034E3")]
    public bool IsAdjustable
    {
        [Token(Token = "0x6014186")]
        [Address(RVA = "0x12EF970", Offset = "0x12EE370", VA = "0x1812EF970", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014186 token=0x6014186 RVA=0x12EF970"); }
    }

    [Token(Token = "0x170034E4")]
    public Renderer Renderer
    {
        [Token(Token = "0x6014187")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014187 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Renderer__BackingField;
        }
        [Token(Token = "0x6014188")]
        [Address(RVA = "0x7229E0", Offset = "0x7213E0", VA = "0x1807229E0", Slot = "8")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014188 token=0x6014188 RVA=0x7229E0"); }
    }

    [Token(Token = "0x170034E5")]
    public Mesh Mesh
    {
        [Token(Token = "0x6014189")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014189 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Mesh__BackingField;
        }
        [Token(Token = "0x601418A")]
        [Address(RVA = "0x722A40", Offset = "0x721440", VA = "0x180722A40", Slot = "10")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601418A token=0x601418A RVA=0x722A40"); }
    }

    [Token(Token = "0x170034E6")]
    public Material Material
    {
        [Token(Token = "0x601418B")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40", Slot = "11")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601418B nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Material__BackingField;
        }
        [Token(Token = "0x601418C")]
        [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0", Slot = "12")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601418C token=0x601418C RVA=0x722AA0"); }
    }

    [Token(Token = "0x170034E7")]
    public float DepthBias
    {
        [Token(Token = "0x601418D")]
        [Address(RVA = "0x12EFB20", Offset = "0x12EE520", VA = "0x1812EFB20", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601418D token=0x601418D RVA=0x12EFB20"); }
    }

    [Token(Token = "0x601418E")]
    [Address(RVA = "0x12EFC20", Offset = "0x12EE620", VA = "0x1812EFC20")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601418E token=0x601418E RVA=0x12EFC20");
    }

    [Token(Token = "0x601418F")]
    [Address(RVA = "0x12F02D0", Offset = "0x12EECD0", VA = "0x1812F02D0")]
    public void LensFade(bool isHide = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601418F token=0x601418F RVA=0x12F02D0");
    }

    [Token(Token = "0x6014190")]
    [Address(RVA = "0x12F02E0", Offset = "0x12EECE0", VA = "0x1812F02E0")]
    public void SetCameraFeed(bool hasFeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014190 token=0x6014190 RVA=0x12F02E0");
    }

    [Token(Token = "0x6014191")]
    [Address(RVA = "0x12F02F0", Offset = "0x12EECF0", VA = "0x1812F02F0")]
    public void ForceLensFade(bool hidden)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014191 token=0x6014191 RVA=0x12F02F0");
    }

    [Token(Token = "0x6014192")]
    [Address(RVA = "0x12F0350", Offset = "0x12EED50", VA = "0x1812F0350")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014192 token=0x6014192 RVA=0x12F0350");
    }

    [Token(Token = "0x6014193")]
    [Address(RVA = "0x12F0390", Offset = "0x12EED90", VA = "0x1812F0390")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014193 token=0x6014193 RVA=0x12F0390");
    }

    [Token(Token = "0x6014194")]
    [Address(RVA = "0x12F0480", Offset = "0x12EEE80", VA = "0x1812F0480")]
    private void ApplyLensSwitch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014194 token=0x6014194 RVA=0x12F0480");
    }

    [Token(Token = "0x6014195")]
    [Address(RVA = "0x12F0700", Offset = "0x12EF100", VA = "0x1812F0700")]
    private void SetDecorLensSwitch(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014195 token=0x6014195 RVA=0x12F0700");
    }

    [Token(Token = "0x6014196")]
    [Address(RVA = "0x12F0A10", Offset = "0x12EF410", VA = "0x1812F0A10")]
    private void FadeDecorLens(float targetOpacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014196 token=0x6014196 RVA=0x12F0A10");
    }

    [Token(Token = "0x6014197")]
    [Address(RVA = "0x12F0C10", Offset = "0x12EF610", VA = "0x1812F0C10")]
    [IteratorStateMachine(typeof(_003CFadeDecorLensRoutine_003Ed__51))]
    private IEnumerator FadeDecorLensRoutine(float targetOpacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014197 token=0x6014197 RVA=0x12F0C10");
    }

    [Token(Token = "0x6014198")]
    [Address(RVA = "0x12F0CD0", Offset = "0x12EF6D0", VA = "0x1812F0CD0")]
    private void EnsureDecorLensPropertyBlock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014198 token=0x6014198 RVA=0x12F0CD0");
    }

    [Token(Token = "0x6014199")]
    [Address(RVA = "0x12F0DC0", Offset = "0x12EF7C0", VA = "0x1812F0DC0")]
    [ContextMenu("Calc Distance")]
    public void CalcDistance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014199 token=0x6014199 RVA=0x12F0DC0");
    }

    [Token(Token = "0x601419A")]
    [Address(RVA = "0x12F13A0", Offset = "0x12EFDA0", VA = "0x1812F13A0")]
    public void LookAt(Vector3 point, Vector3 worldUp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601419A token=0x601419A RVA=0x12F13A0");
    }

    [Token(Token = "0x601419B")]
    [Address(RVA = "0x12F16B0", Offset = "0x12F00B0", VA = "0x1812F16B0")]
    public OpticSight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601419B token=0x601419B RVA=0x12F16B0");
    }

    [Token(Token = "0x601419C")]
    [Address(RVA = "0x12F1720", Offset = "0x12F0120", VA = "0x1812F1720")]
    static OpticSight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601419C token=0x601419C RVA=0x12F1720");
    }
}
