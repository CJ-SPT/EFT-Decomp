// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using AmplifyMotion;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x200006A")]
[AddComponentMenu("")]
[RequireComponent(typeof(Camera))]
public class AmplifyMotionCamera : MonoBehaviour
{
    [Token(Token = "0x4000151")]
    [FieldOffset(Offset = "0x20")]
    internal AmplifyMotionEffectBase Instance;

    [Token(Token = "0x4000152")]
    [FieldOffset(Offset = "0x28")]
    internal Matrix4x4 PrevViewProjMatrix;

    [Token(Token = "0x4000153")]
    [FieldOffset(Offset = "0x68")]
    internal Matrix4x4 ViewProjMatrix;

    [Token(Token = "0x4000154")]
    [FieldOffset(Offset = "0xA8")]
    internal Matrix4x4 InvViewProjMatrix;

    [Token(Token = "0x4000155")]
    [FieldOffset(Offset = "0xE8")]
    internal Matrix4x4 PrevViewProjMatrixRT;

    [Token(Token = "0x4000156")]
    [FieldOffset(Offset = "0x128")]
    internal Matrix4x4 ViewProjMatrixRT;

    [Token(Token = "0x4000157")]
    [FieldOffset(Offset = "0x168")]
    internal Transform Transform;

    [Token(Token = "0x4000158")]
    [FieldOffset(Offset = "0x170")]
    private bool m_linked;

    [Token(Token = "0x4000159")]
    [FieldOffset(Offset = "0x171")]
    private bool m_initialized;

    [Token(Token = "0x400015A")]
    [FieldOffset(Offset = "0x172")]
    private bool m_starting;

    [Token(Token = "0x400015B")]
    [FieldOffset(Offset = "0x173")]
    private bool m_autoStep;

    [Token(Token = "0x400015C")]
    [FieldOffset(Offset = "0x174")]
    private bool m_step;

    [Token(Token = "0x400015D")]
    [FieldOffset(Offset = "0x175")]
    private bool m_overlay;

    [Token(Token = "0x400015E")]
    [FieldOffset(Offset = "0x178")]
    private Camera m_camera;

    [Token(Token = "0x400015F")]
    [FieldOffset(Offset = "0x180")]
    private int m_prevFrameCount;

    [Token(Token = "0x4000160")]
    [FieldOffset(Offset = "0x188")]
    private HashSet<AmplifyMotionObjectBase> m_affectedObjectsTable;

    [Token(Token = "0x4000161")]
    [FieldOffset(Offset = "0x190")]
    private AmplifyMotionObjectBase[] m_affectedObjects;

    [Token(Token = "0x4000162")]
    [FieldOffset(Offset = "0x198")]
    private bool m_affectedObjectsChanged;

    [Token(Token = "0x4000163")]
    [MetadataOffset(Offset = "0x10383A")]
    private const CameraEvent m_renderCBEvent = default(CameraEvent);

    [Token(Token = "0x4000164")]
    [FieldOffset(Offset = "0x1A0")]
    private CommandBuffer m_renderCB;

    [Token(Token = "0x1700011D")]
    public bool Initialized
    {
        [Token(Token = "0x60002E3")]
        [Address(RVA = "0x70C270", Offset = "0x70AC70", VA = "0x18070C270")]
        get
        {
            // Reimplemented token=0x060002E3 nativeRVA=0x70C270.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_initialized;
        }
    }

    [Token(Token = "0x1700011E")]
    public bool AutoStep
    {
        [Token(Token = "0x60002E4")]
        [Address(RVA = "0x70C280", Offset = "0x70AC80", VA = "0x18070C280")]
        get
        {
            // Reimplemented token=0x060002E4 nativeRVA=0x70C280.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_autoStep;
        }
    }

    [Token(Token = "0x1700011F")]
    public bool Overlay
    {
        [Token(Token = "0x60002E5")]
        [Address(RVA = "0x70C290", Offset = "0x70AC90", VA = "0x18070C290")]
        get
        {
            // Reimplemented token=0x060002E5 nativeRVA=0x70C290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_overlay;
        }
    }

    [Token(Token = "0x17000120")]
    public Camera Camera
    {
        [Token(Token = "0x60002E6")]
        [Address(RVA = "0x70C2A0", Offset = "0x70ACA0", VA = "0x18070C2A0")]
        get
        {
            // Reimplemented token=0x060002E6 nativeRVA=0x70C2A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_camera;
        }
    }

    [Token(Token = "0x60002E7")]
    [Address(RVA = "0x70C2B0", Offset = "0x70ACB0", VA = "0x18070C2B0")]
    public void RegisterObject(AmplifyMotionObjectBase obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002E7 token=0x60002E7 RVA=0x70C2B0");
    }

    [Token(Token = "0x60002E8")]
    [Address(RVA = "0x70C330", Offset = "0x70AD30", VA = "0x18070C330")]
    public void UnregisterObject(AmplifyMotionObjectBase obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002E8 token=0x60002E8 RVA=0x70C330");
    }

    [Token(Token = "0x60002E9")]
    [Address(RVA = "0x70C3A0", Offset = "0x70ADA0", VA = "0x18070C3A0")]
    private void UpdateAffectedObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002E9 token=0x60002E9 RVA=0x70C3A0");
    }

    [Token(Token = "0x60002EA")]
    [Address(RVA = "0x70C4E0", Offset = "0x70AEE0", VA = "0x18070C4E0")]
    public void LinkTo(AmplifyMotionEffectBase instance, bool overlay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002EA token=0x60002EA RVA=0x70C4E0");
    }

    [Token(Token = "0x60002EB")]
    [Address(RVA = "0x70C7D0", Offset = "0x70B1D0", VA = "0x18070C7D0")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002EB token=0x60002EB RVA=0x70C7D0");
    }

    [Token(Token = "0x60002EC")]
    [Address(RVA = "0x70C800", Offset = "0x70B200", VA = "0x18070C800")]
    private void InitializeCommandBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002EC token=0x60002EC RVA=0x70C800");
    }

    [Token(Token = "0x60002ED")]
    [Address(RVA = "0x70C940", Offset = "0x70B340", VA = "0x18070C940")]
    private void ShutdownCommandBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002ED token=0x60002ED RVA=0x70C940");
    }

    [Token(Token = "0x60002EE")]
    [Address(RVA = "0x70C9F0", Offset = "0x70B3F0", VA = "0x18070C9F0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002EE token=0x60002EE RVA=0x70C9F0");
    }

    [Token(Token = "0x60002EF")]
    [Address(RVA = "0x70CA60", Offset = "0x70B460", VA = "0x18070CA60")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002EF token=0x60002EF RVA=0x70CA60");
    }

    [Token(Token = "0x60002F0")]
    [Address(RVA = "0x70CAB0", Offset = "0x70B4B0", VA = "0x18070CAB0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F0 token=0x60002F0 RVA=0x70CAB0");
    }

    [Token(Token = "0x60002F1")]
    [Address(RVA = "0x70CB10", Offset = "0x70B510", VA = "0x18070CB10")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F1 token=0x60002F1 RVA=0x70CB10");
    }

    [Token(Token = "0x60002F2")]
    [Address(RVA = "0x70CC30", Offset = "0x70B630", VA = "0x18070CC30")]
    public void StopAutoStep()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F2 token=0x60002F2 RVA=0x70CC30");
    }

    [Token(Token = "0x60002F3")]
    [Address(RVA = "0x70CC50", Offset = "0x70B650", VA = "0x18070CC50")]
    public void StartAutoStep()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F3 token=0x60002F3 RVA=0x70CC50");
    }

    [Token(Token = "0x60002F4")]
    [Address(RVA = "0x70CC60", Offset = "0x70B660", VA = "0x18070CC60")]
    public void Step()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F4 token=0x60002F4 RVA=0x70CC60");
    }

    [Token(Token = "0x60002F5")]
    [Address(RVA = "0x70CC70", Offset = "0x70B670", VA = "0x18070CC70")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F5 token=0x60002F5 RVA=0x70CC70");
    }

    [Token(Token = "0x60002F6")]
    [Address(RVA = "0x70CD10", Offset = "0x70B710", VA = "0x18070CD10")]
    private void UpdateMatrices()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F6 token=0x60002F6 RVA=0x70CD10");
    }

    [Token(Token = "0x60002F7")]
    [Address(RVA = "0x70D2B0", Offset = "0x70BCB0", VA = "0x18070D2B0")]
    public void FixedUpdateTransform(AmplifyMotionEffectBase inst, CommandBuffer updateCB)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F7 token=0x60002F7 RVA=0x70D2B0");
    }

    [Token(Token = "0x60002F8")]
    [Address(RVA = "0x70D3B0", Offset = "0x70BDB0", VA = "0x18070D3B0")]
    public void UpdateTransform(AmplifyMotionEffectBase inst, CommandBuffer updateCB)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F8 token=0x60002F8 RVA=0x70D3B0");
    }

    [Token(Token = "0x60002F9")]
    [Address(RVA = "0x70D570", Offset = "0x70BF70", VA = "0x18070D570")]
    public void RenderReprojectionVectors(RenderTexture destination, float scale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F9 token=0x60002F9 RVA=0x70D570");
    }

    [Token(Token = "0x60002FA")]
    [Address(RVA = "0x70D8B0", Offset = "0x70C2B0", VA = "0x18070D8B0")]
    public void PreRenderVectors(RenderTexture motionRT, bool clearColor, float rcpDepthThreshold)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002FA token=0x60002FA RVA=0x70D8B0");
    }

    [Token(Token = "0x60002FB")]
    [Address(RVA = "0x70DDE0", Offset = "0x70C7E0", VA = "0x18070DDE0")]
    public void RenderVectors(float scale, float fixedScale, Quality quality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002FB token=0x60002FB RVA=0x70DDE0");
    }

    [Token(Token = "0x60002FC")]
    [Address(RVA = "0x70E440", Offset = "0x70CE40", VA = "0x18070E440")]
    public AmplifyMotionCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002FC token=0x60002FC RVA=0x70E440");
    }
}
