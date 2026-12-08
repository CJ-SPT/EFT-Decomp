// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using BSG.CameraEffects;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.CameraControl;

[Token(Token = "0x20034C0")]
public class OpticCameraManager : IDisposable, IOpticCameraManager
{
    [Token(Token = "0x20034C1")]
    [CompilerGenerated]
    private sealed class _003CIE_PreWarm_003Ed__56 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4010DE7")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010DE8")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4010DE9")]
        [FieldOffset(Offset = "0x20")]
        public OpticCameraManager _003C_003E4__this;

        [Token(Token = "0x170034B5")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60140F9")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140F9 token=0x60140F9 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170034B6")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60140FB")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140FB token=0x60140FB RVA=0x765DD0"); }
        }

        [Token(Token = "0x60140F6")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CIE_PreWarm_003Ed__56(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140F6 token=0x60140F6 RVA=0x6C2010");
        }

        [Token(Token = "0x60140F7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140F7 token=0x60140F7 RVA=0x6C2000");
        }

        [Token(Token = "0x60140F8")]
        [Address(RVA = "0x12E6BF0", Offset = "0x12E55F0", VA = "0x1812E6BF0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140F8 token=0x60140F8 RVA=0x12E6BF0");
        }

        [Token(Token = "0x60140FA")]
        [Address(RVA = "0x12E6D60", Offset = "0x12E5760", VA = "0x1812E6D60", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140FA token=0x60140FA RVA=0x12E6D60");
        }
    }

    [Token(Token = "0x4010DD6")]
    [FieldOffset(Offset = "0x10")]
    public int OpticFinalResolution;

    [Token(Token = "0x4010DD7")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly IScopeOverlayController ScopeOverlayController__BackingField;

    [Token(Token = "0x4010DD8")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly ICrosshairOpticController CrosshairOpticController__BackingField;

    [Token(Token = "0x4010DD9")]
    [FieldOffset(Offset = "0x28")]
    private OpticComponentUpdater _opticUpdater;

    [Token(Token = "0x4010DDA")]
    [FieldOffset(Offset = "0x30")]
    private StreamingController _streamingController;

    [Token(Token = "0x4010DDB")]
    [FieldOffset(Offset = "0x38")]
    private ThermalVision _thermalVision;

    [Token(Token = "0x4010DDC")]
    [FieldOffset(Offset = "0x40")]
    private Coroutine _warmUpRoutine;

    [Token(Token = "0x4010DDD")]
    [FieldOffset(Offset = "0x48")]
    private RenderTexture _renderTexture;

    [Token(Token = "0x4010DDE")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action m_OnOpticEnabled;

    [Token(Token = "0x4010DDF")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action m_OnOpticDisabled;

    [Token(Token = "0x4010DE0")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Action m_OnOpticChanged;

    [Token(Token = "0x4010DE1")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Camera Camera__BackingField;

    [Token(Token = "0x4010DE2")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private OpticSight CurrentOpticSight__BackingField;

    [Token(Token = "0x4010DE3")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private INightVision NightVision__BackingField;

    [Token(Token = "0x4010DE4")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private readonly IThermalVision ThermalVision__BackingField;

    [Token(Token = "0x4010DE5")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private Action m_OnOpticManagerInitialized;

    [Token(Token = "0x4010DE6")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _camTexId;

    [Token(Token = "0x170034AA")]
    public int OpticRenderResolution
    {
        [Token(Token = "0x60140D5")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20", Slot = "7")]
        get
        {
            // Reimplemented token=0x060140D5 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OpticFinalResolution;
        }
    }

    [Token(Token = "0x170034AB")]
    public int OpticNextRenderResolution
    {
        [Token(Token = "0x60140D6")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get
        {
            // Reimplemented token=0x060140D6 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OpticFinalResolution;
        }
    }

    [Token(Token = "0x170034AC")]
    public OpticComponentUpdater Updater
    {
        [Token(Token = "0x60140D7")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "8")]
        get
        {
            // Reimplemented token=0x060140D7 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._opticUpdater;
        }
    }

    [Token(Token = "0x170034AD")]
    public IScopeOverlayController ScopeOverlayController
    {
        [Token(Token = "0x60140D8")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060140D8 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ScopeOverlayController__BackingField;
        }
    }

    [Token(Token = "0x170034AE")]
    public ICrosshairOpticController CrosshairOpticController
    {
        [Token(Token = "0x60140D9")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060140D9 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CrosshairOpticController__BackingField;
        }
    }

    [Token(Token = "0x170034AF")]
    public Camera Camera
    {
        [Token(Token = "0x60140E0")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060140E0 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Camera__BackingField;
        }
        [Token(Token = "0x60140E1")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140E1 token=0x60140E1 RVA=0x722840"); }
    }

    [Token(Token = "0x170034B0")]
    private bool IsAnyOpticCameraRendering
    {
        [Token(Token = "0x60140E2")]
        [Address(RVA = "0x12E5250", Offset = "0x12E3C50", VA = "0x1812E5250")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140E2 token=0x60140E2 RVA=0x12E5250"); }
    }

    [Token(Token = "0x170034B1")]
    public OpticSight CurrentOpticSight
    {
        [Token(Token = "0x60140E3")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060140E3 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentOpticSight__BackingField;
        }
        [Token(Token = "0x60140E4")]
        [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140E4 token=0x60140E4 RVA=0x7228A0"); }
    }

    [Token(Token = "0x170034B2")]
    public INightVision NightVision
    {
        [Token(Token = "0x60140E5")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "11")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060140E5 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NightVision__BackingField;
        }
        [Token(Token = "0x60140E6")]
        [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140E6 token=0x60140E6 RVA=0x722910"); }
    }

    [Token(Token = "0x170034B3")]
    public IThermalVision ThermalVision
    {
        [Token(Token = "0x60140E7")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "12")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060140E7 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ThermalVision__BackingField;
        }
    }

    [Token(Token = "0x170034B4")]
    public RenderTexture RenderTarget
    {
        [Token(Token = "0x60140E8")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "13")]
        get
        {
            // Reimplemented token=0x060140E8 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._renderTexture;
        }
    }

    [Token(Token = "0x1400040E")]
    public event Action OnOpticEnabled
    {
        [Token(Token = "0x60140DA")]
        [Address(RVA = "0x12E4CB0", Offset = "0x12E36B0", VA = "0x1812E4CB0", Slot = "18")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140DA token=0x60140DA RVA=0x12E4CB0"); }
        [Token(Token = "0x60140DB")]
        [Address(RVA = "0x12E4DA0", Offset = "0x12E37A0", VA = "0x1812E4DA0", Slot = "19")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140DB token=0x60140DB RVA=0x12E4DA0"); }
    }

    [Token(Token = "0x1400040F")]
    public event Action OnOpticDisabled
    {
        [Token(Token = "0x60140DC")]
        [Address(RVA = "0x12E4E90", Offset = "0x12E3890", VA = "0x1812E4E90", Slot = "16")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140DC token=0x60140DC RVA=0x12E4E90"); }
        [Token(Token = "0x60140DD")]
        [Address(RVA = "0x12E4F80", Offset = "0x12E3980", VA = "0x1812E4F80", Slot = "17")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140DD token=0x60140DD RVA=0x12E4F80"); }
    }

    [Token(Token = "0x14000410")]
    public event Action OnOpticChanged
    {
        [Token(Token = "0x60140DE")]
        [Address(RVA = "0x12E5070", Offset = "0x12E3A70", VA = "0x1812E5070")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140DE token=0x60140DE RVA=0x12E5070"); }
        [Token(Token = "0x60140DF")]
        [Address(RVA = "0x12E5160", Offset = "0x12E3B60", VA = "0x1812E5160")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140DF token=0x60140DF RVA=0x12E5160"); }
    }

    [Token(Token = "0x14000411")]
    public event Action OnOpticManagerInitialized
    {
        [Token(Token = "0x60140E9")]
        [Address(RVA = "0x12E5320", Offset = "0x12E3D20", VA = "0x1812E5320", Slot = "14")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140E9 token=0x60140E9 RVA=0x12E5320"); }
        [Token(Token = "0x60140EA")]
        [Address(RVA = "0x12E5420", Offset = "0x12E3E20", VA = "0x1812E5420", Slot = "15")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140EA token=0x60140EA RVA=0x12E5420"); }
    }

    [Token(Token = "0x60140EB")]
    [Address(RVA = "0x12E5520", Offset = "0x12E3F20", VA = "0x1812E5520")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140EB token=0x60140EB RVA=0x12E5520");
    }

    [Token(Token = "0x60140EC")]
    [Address(RVA = "0x12E5DC0", Offset = "0x12E47C0", VA = "0x1812E5DC0")]
    public void SetResolution(int resolution)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140EC token=0x60140EC RVA=0x12E5DC0");
    }

    [Token(Token = "0x60140ED")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetSSR(bool ssrEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140ED token=0x60140ED RVA=0x6C2000");
    }

    [Token(Token = "0x60140EE")]
    [Address(RVA = "0x12E61C0", Offset = "0x12E4BC0", VA = "0x1812E61C0")]
    public void SetOpticSight(OpticSight opticSight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140EE token=0x60140EE RVA=0x12E61C0");
    }

    [Token(Token = "0x60140EF")]
    [Address(RVA = "0x12E62D0", Offset = "0x12E4CD0", VA = "0x1812E62D0")]
    private void EnableCurrentOpticSight(OpticSight opticSight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140EF token=0x60140EF RVA=0x12E62D0");
    }

    [Token(Token = "0x60140F0")]
    [Address(RVA = "0x12E6590", Offset = "0x12E4F90", VA = "0x1812E6590")]
    private void DisableCurrentOpticSight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140F0 token=0x60140F0 RVA=0x12E6590");
    }

    [Token(Token = "0x60140F1")]
    [Address(RVA = "0x12E6760", Offset = "0x12E5160", VA = "0x1812E6760")]
    [IteratorStateMachine(typeof(_003CIE_PreWarm_003Ed__56))]
    private IEnumerator IE_PreWarm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140F1 token=0x60140F1 RVA=0x12E6760");
    }

    [Token(Token = "0x60140F2")]
    [Address(RVA = "0x12E6800", Offset = "0x12E5200", VA = "0x1812E6800", Slot = "20")]
    public void AttachToCamera(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140F2 token=0x60140F2 RVA=0x12E6800");
    }

    [Token(Token = "0x60140F3")]
    [Address(RVA = "0x12E6970", Offset = "0x12E5370", VA = "0x1812E6970", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140F3 token=0x60140F3 RVA=0x12E6970");
    }

    [Token(Token = "0x60140F4")]
    [Address(RVA = "0x12E6B80", Offset = "0x12E5580", VA = "0x1812E6B80")]
    public OpticCameraManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140F4 token=0x60140F4 RVA=0x12E6B80");
    }

    [Token(Token = "0x60140F5")]
    [Address(RVA = "0x12E6B90", Offset = "0x12E5590", VA = "0x1812E6B90")]
    static OpticCameraManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140F5 token=0x60140F5 RVA=0x12E6B90");
    }
}
