// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Water;

[Token(Token = "0x200223C")]
[ScriptOrder(19000)]
public class WaterRenderer : MonoBehaviour
{
    [Token(Token = "0x400C4EF")]
    private const float DYNAMIC_UPDATE_AFTER_RAID_START = 7f;

    [Token(Token = "0x400C4F0")]
    private const float TIMER_DISABLED = -1f;

    [Token(Token = "0x400C4F1")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static WaterRenderer Instance__BackingField;

    [Token(Token = "0x400C4F2")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private static bool SnowMaskState__BackingField;

    [Token(Token = "0x400C4F3")]
    [FieldOffset(Offset = "0x20")]
    private readonly CommandBufferManager _cmdReflections;

    [Token(Token = "0x400C4F4")]
    [FieldOffset(Offset = "0x28")]
    private readonly CommandBufferManager _cmdForwardAlpha;

    [Token(Token = "0x400C4F5")]
    [FieldOffset(Offset = "0x30")]
    private readonly List<WaterDrawingResults> _drawingResults;

    [Token(Token = "0x400C4F6")]
    [FieldOffset(Offset = "0x38")]
    private readonly List<WaterContainer> _containers;

    [Token(Token = "0x400C4F7")]
    [FieldOffset(Offset = "0x40")]
    private readonly Dictionary<Camera, int> _cameraVersions;

    [Token(Token = "0x400C4F8")]
    [FieldOffset(Offset = "0x48")]
    private readonly WaterHashTracker _hashTracker;

    [Token(Token = "0x400C4F9")]
    [FieldOffset(Offset = "0x50")]
    private WaterDrawer _waterDrawer;

    [Token(Token = "0x400C4FA")]
    [FieldOffset(Offset = "0x58")]
    private bool _dynamicUpdate;

    [Token(Token = "0x400C4FB")]
    [FieldOffset(Offset = "0x59")]
    private bool _isInitialized;

    [Token(Token = "0x400C4FC")]
    [FieldOffset(Offset = "0x5A")]
    private bool _skipNextPreRender;

    [Token(Token = "0x400C4FD")]
    [FieldOffset(Offset = "0x5B")]
    private bool _drawingResultsDirty;

    [Token(Token = "0x400C4FE")]
    [FieldOffset(Offset = "0x5C")]
    private float _timer;

    [Token(Token = "0x400C4FF")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private WaterProperties _waterProperties;

    [Token(Token = "0x17001F9D")]
    public static WaterRenderer Instance
    {
        [Token(Token = "0x600DC55")]
        [Address(RVA = "0xBFC5E0", Offset = "0xBFAFE0", VA = "0x180BFC5E0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC55 token=0x600DC55 RVA=0xBFC5E0"); }
        [Token(Token = "0x600DC56")]
        [Address(RVA = "0xBFC620", Offset = "0xBFB020", VA = "0x180BFC620")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC56 token=0x600DC56 RVA=0xBFC620"); }
    }

    [Token(Token = "0x17001F9E")]
    public static bool SnowMaskState
    {
        [Token(Token = "0x600DC57")]
        [Address(RVA = "0xBFC6C0", Offset = "0xBFB0C0", VA = "0x180BFC6C0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC57 token=0x600DC57 RVA=0xBFC6C0"); }
        [Token(Token = "0x600DC58")]
        [Address(RVA = "0xBFC700", Offset = "0xBFB100", VA = "0x180BFC700")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC58 token=0x600DC58 RVA=0xBFC700"); }
    }

    [Token(Token = "0x17001F9F")]
    public bool IsInitialized
    {
        [Token(Token = "0x600DC59")]
        [Address(RVA = "0xBFC750", Offset = "0xBFB150", VA = "0x180BFC750")]
        get
        {
            // Reimplemented token=0x0600DC59 nativeRVA=0xBFC750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isInitialized;
        }
    }

    [Token(Token = "0x17001FA0")]
    public List<WaterContainer> Containers
    {
        [Token(Token = "0x600DC5A")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x0600DC5A nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._containers;
        }
    }

    [Token(Token = "0x17001FA1")]
    public WaterDrawer WaterDrawer
    {
        [Token(Token = "0x600DC5B")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x0600DC5B nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._waterDrawer;
        }
    }

    [Token(Token = "0x17001FA2")]
    public WaterHashTracker HashTracker
    {
        [Token(Token = "0x600DC5C")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x0600DC5C nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._hashTracker;
        }
    }

    [Token(Token = "0x17001FA3")]
    public WaterProperties Properties
    {
        [Token(Token = "0x600DC5D")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x0600DC5D nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._waterProperties;
        }
    }

    [Token(Token = "0x600DC5E")]
    [Address(RVA = "0xBFC760", Offset = "0xBFB160", VA = "0x180BFC760")]
    public static void DisableSnowMask(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC5E token=0x600DC5E RVA=0xBFC760");
    }

    [Token(Token = "0x600DC5F")]
    [Address(RVA = "0xBFC7B0", Offset = "0xBFB1B0", VA = "0x180BFC7B0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC5F token=0x600DC5F RVA=0xBFC7B0");
    }

    [Token(Token = "0x600DC60")]
    [Address(RVA = "0xBFC7C0", Offset = "0xBFB1C0", VA = "0x180BFC7C0")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC60 token=0x600DC60 RVA=0xBFC7C0");
    }

    [Token(Token = "0x600DC61")]
    [Address(RVA = "0xBFC870", Offset = "0xBFB270", VA = "0x180BFC870")]
    public void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC61 token=0x600DC61 RVA=0xBFC870");
    }

    [Token(Token = "0x600DC62")]
    [Address(RVA = "0xBFCF60", Offset = "0xBFB960", VA = "0x180BFCF60")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC62 token=0x600DC62 RVA=0xBFCF60");
    }

    [Token(Token = "0x600DC63")]
    [Address(RVA = "0xBFD680", Offset = "0xBFC080", VA = "0x180BFD680")]
    public void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC63 token=0x600DC63 RVA=0xBFD680");
    }

    [Token(Token = "0x600DC64")]
    [Address(RVA = "0xBFD840", Offset = "0xBFC240", VA = "0x180BFD840")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC64 token=0x600DC64 RVA=0xBFD840");
    }

    [Token(Token = "0x600DC65")]
    [Address(RVA = "0xBFDBB0", Offset = "0xBFC5B0", VA = "0x180BFDBB0")]
    private void Add(WaterContainer water)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC65 token=0x600DC65 RVA=0xBFDBB0");
    }

    [Token(Token = "0x600DC66")]
    [Address(RVA = "0xBFDD70", Offset = "0xBFC770", VA = "0x180BFDD70")]
    private void Remove(WaterContainer water)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC66 token=0x600DC66 RVA=0xBFDD70");
    }

    [Token(Token = "0x600DC67")]
    [Address(RVA = "0xBFDE80", Offset = "0xBFC880", VA = "0x180BFDE80")]
    private bool ShouldProcessCamera(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC67 token=0x600DC67 RVA=0xBFDE80");
    }

    [Token(Token = "0x600DC68")]
    [Address(RVA = "0xBFE090", Offset = "0xBFCA90", VA = "0x180BFE090")]
    private bool CanBeRender(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC68 token=0x600DC68 RVA=0xBFE090");
    }

    [Token(Token = "0x600DC69")]
    [Address(RVA = "0xBFE1C0", Offset = "0xBFCBC0", VA = "0x180BFE1C0")]
    private bool ShouldRender(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC69 token=0x600DC69 RVA=0xBFE1C0");
    }

    [Token(Token = "0x600DC6A")]
    [Address(RVA = "0xBFE320", Offset = "0xBFCD20", VA = "0x180BFE320")]
    private void TickDynamicUpdateTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC6A token=0x600DC6A RVA=0xBFE320");
    }

    [Token(Token = "0x600DC6B")]
    [Address(RVA = "0xBFE320", Offset = "0xBFCD20", VA = "0x180BFE320")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC6B token=0x600DC6B RVA=0xBFE320");
    }

    [Token(Token = "0x600DC6C")]
    [Address(RVA = "0xBFE3B0", Offset = "0xBFCDB0", VA = "0x180BFE3B0")]
    public void OnPreRenderCamera(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC6C token=0x600DC6C RVA=0xBFE3B0");
    }

    [Token(Token = "0x600DC6D")]
    [Address(RVA = "0xBFE6C0", Offset = "0xBFD0C0", VA = "0x180BFE6C0")]
    public void Render(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC6D token=0x600DC6D RVA=0xBFE6C0");
    }

    [Token(Token = "0x600DC6E")]
    [Address(RVA = "0xBFE850", Offset = "0xBFD250", VA = "0x180BFE850")]
    public void EnsureDrawingResults()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC6E token=0x600DC6E RVA=0xBFE850");
    }

    [Token(Token = "0x600DC6F")]
    [Address(RVA = "0xBFED70", Offset = "0xBFD770", VA = "0x180BFED70")]
    public void SetDynamicState(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC6F token=0x600DC6F RVA=0xBFED70");
    }

    [Token(Token = "0x600DC70")]
    [Address(RVA = "0xBFED80", Offset = "0xBFD780", VA = "0x180BFED80")]
    private void MarkDrawingResultsDirty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC70 token=0x600DC70 RVA=0xBFED80");
    }

    [Token(Token = "0x600DC71")]
    [Address(RVA = "0xBFEDA0", Offset = "0xBFD7A0", VA = "0x180BFEDA0")]
    private void OnAfterRaidStarted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC71 token=0x600DC71 RVA=0xBFEDA0");
    }

    [Token(Token = "0x600DC72")]
    [Address(RVA = "0xBFEDA0", Offset = "0xBFD7A0", VA = "0x180BFEDA0")]
    private void StartDynamicUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC72 token=0x600DC72 RVA=0xBFEDA0");
    }

    [Token(Token = "0x600DC73")]
    [Address(RVA = "0xBFEDB0", Offset = "0xBFD7B0", VA = "0x180BFEDB0")]
    private void StopDynamicUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC73 token=0x600DC73 RVA=0xBFEDB0");
    }

    [Token(Token = "0x600DC74")]
    [Address(RVA = "0xBFEDC0", Offset = "0xBFD7C0", VA = "0x180BFEDC0")]
    private void OnGraphicsSettingsChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC74 token=0x600DC74 RVA=0xBFEDC0");
    }

    [Token(Token = "0x600DC75")]
    [Address(RVA = "0xBFEDE0", Offset = "0xBFD7E0", VA = "0x180BFEDE0")]
    private void OnOpticChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC75 token=0x600DC75 RVA=0xBFEDE0");
    }

    [Token(Token = "0x600DC76")]
    [Address(RVA = "0xBFEE00", Offset = "0xBFD800", VA = "0x180BFEE00")]
    public WaterRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC76 token=0x600DC76 RVA=0xBFEE00");
    }
}
