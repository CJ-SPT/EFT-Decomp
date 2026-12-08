// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Koenigz.PerfectCulling.EFT;
using ObjectCulling;
using UnityEngine;

[Token(Token = "0x2000ED0")]
[ExecuteInEditMode]
[ScriptOrder(20000)]
public class CullingObject : CullingObjectBase, IPreProcessHandler, IAutocullVisibilityTarget
{
    [Token(Token = "0x4005BF8")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    protected float CullDistance;

    [Token(Token = "0x4005BF9")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    protected float _radius;

    [Token(Token = "0x4005BFA")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    protected Vector3 _shift;

    [Token(Token = "0x4005BFB")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private bool _drawSphere;

    [Token(Token = "0x4005BFC")]
    [FieldOffset(Offset = "0x35")]
    [SerializeField]
    private bool _cullByDistanceOnly;

    [Token(Token = "0x4005BFD")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    protected List<Component> _componentsToTurnOff;

    [Token(Token = "0x4005BFE")]
    [FieldOffset(Offset = "0x40")]
    [HideInInspector]
    [SerializeField]
    private List<DisablerCullingObject.ComponentState> _componentsToTurnOffDefaultState;

    [Token(Token = "0x4005BFF")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private List<GameObject> _gameObjectsToTurnOff;

    [Token(Token = "0x4005C00")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Transform _transform;

    [Token(Token = "0x4005C01")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private bool _isDynamic;

    [Token(Token = "0x4005C02")]
    [FieldOffset(Offset = "0x59")]
    protected bool _isVisible;

    [Token(Token = "0x4005C03")]
    [FieldOffset(Offset = "0x5A")]
    [CompilerGenerated]
    private bool IsAutocullVisible__BackingField;

    [Token(Token = "0x4005C04")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    private int _componentsSwitchPerFrameOnEnable;

    [Token(Token = "0x4005C05")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private int _objectsSwitchPerFrameOnEnable;

    [Token(Token = "0x4005C06")]
    [FieldOffset(Offset = "0x64")]
    [SerializeField]
    private int _componentsSwitchPerFrameOnDisable;

    [Token(Token = "0x4005C07")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private int _objectsSwitchPerFrameOnDisable;

    [Token(Token = "0x4005C08")]
    [FieldOffset(Offset = "0x70")]
    private Stopwatch _stopwatch;

    [Token(Token = "0x4005C09")]
    [FieldOffset(Offset = "0x78")]
    private IEnumerator _setComponentsEnabledWorker;

    [Token(Token = "0x17000F83")]
    public override float CullDistanceSqr
    {
        [Token(Token = "0x6006499")]
        [Address(RVA = "0x2057570", Offset = "0x2055F70", VA = "0x182057570", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006499 token=0x6006499 RVA=0x2057570"); }
    }

    [Token(Token = "0x17000F84")]
    public override bool CullByDistanceOnly
    {
        [Token(Token = "0x600649A")]
        [Address(RVA = "0x1D71E00", Offset = "0x1D70800", VA = "0x181D71E00", Slot = "16")]
        get
        {
            // Reimplemented token=0x0600649A nativeRVA=0x1D71E00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._cullByDistanceOnly;
        }
        [Token(Token = "0x600649B")]
        [Address(RVA = "0x1D71E10", Offset = "0x1D70810", VA = "0x181D71E10", Slot = "17")]
        set
        {
            // Reimplemented token=0x0600649B nativeRVA=0x1D71E10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._cullByDistanceOnly = value;
        }
    }

    [Token(Token = "0x17000F85")]
    public override float Radius
    {
        [Token(Token = "0x600649C")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0", Slot = "13")]
        get
        {
            // Reimplemented token=0x0600649C nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._radius;
        }
        [Token(Token = "0x600649D")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380", Slot = "14")]
        set
        {
            // Reimplemented token=0x0600649D nativeRVA=0x8CD380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._radius = value;
        }
    }

    [Token(Token = "0x17000F86")]
    public Vector3 Shift
    {
        [Token(Token = "0x600649E")]
        [Address(RVA = "0xDC7230", Offset = "0xDC5C30", VA = "0x180DC7230")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600649E token=0x600649E RVA=0xDC7230"); }
        [Token(Token = "0x600649F")]
        [Address(RVA = "0x1221C70", Offset = "0x1220670", VA = "0x181221C70")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600649F token=0x600649F RVA=0x1221C70"); }
    }

    [Token(Token = "0x17000F87")]
    public override Vector3 Position
    {
        [Token(Token = "0x60064A0")]
        [Address(RVA = "0x2084DE0", Offset = "0x20837E0", VA = "0x182084DE0", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064A0 token=0x60064A0 RVA=0x2084DE0"); }
    }

    [Token(Token = "0x17000F88")]
    public Vector3 ClearTransformPosition
    {
        [Token(Token = "0x60064A1")]
        [Address(RVA = "0x2084F00", Offset = "0x2083900", VA = "0x182084F00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064A1 token=0x60064A1 RVA=0x2084F00"); }
    }

    [Token(Token = "0x17000F89")]
    public bool IsVisible
    {
        [Token(Token = "0x60064A2")]
        [Address(RVA = "0xBFC750", Offset = "0xBFB150", VA = "0x180BFC750")]
        get
        {
            // Reimplemented token=0x060064A2 nativeRVA=0xBFC750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isVisible;
        }
        [Token(Token = "0x60064A3")]
        [Address(RVA = "0xC20930", Offset = "0xC1F330", VA = "0x180C20930")]
        private set
        {
            // Reimplemented token=0x060064A3 nativeRVA=0xC20930.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._isVisible = value;
        }
    }

    [Token(Token = "0x17000F8A")]
    public override bool IsAutocullVisible
    {
        [Token(Token = "0x60064AA")]
        [Address(RVA = "0x1B586A0", Offset = "0x1B570A0", VA = "0x181B586A0", Slot = "18")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060064AA nativeRVA=0x1B586A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsAutocullVisible__BackingField;
        }
        [Token(Token = "0x60064AB")]
        [Address(RVA = "0x1C29300", Offset = "0x1C27D00", VA = "0x181C29300", Slot = "19")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060064AB nativeRVA=0x1C29300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsAutocullVisible__BackingField = value;
        }
    }

    [Token(Token = "0x17000F8B")]
    public override bool IsDynamic
    {
        [Token(Token = "0x60064AC")]
        [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910", Slot = "20")]
        get
        {
            // Reimplemented token=0x060064AC nativeRVA=0xC20910.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isDynamic;
        }
    }

    [Token(Token = "0x60064A4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "25")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064A4 token=0x60064A4 RVA=0x6C2000");
    }

    [Token(Token = "0x60064A5")]
    [Address(RVA = "0x2084FF0", Offset = "0x20839F0", VA = "0x182084FF0", Slot = "26")]
    protected virtual void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064A5 token=0x60064A5 RVA=0x2084FF0");
    }

    [Token(Token = "0x60064A6")]
    [Address(RVA = "0x2084FF0", Offset = "0x20839F0", VA = "0x182084FF0", Slot = "23")]
    public void OnPreProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064A6 token=0x60064A6 RVA=0x2084FF0");
    }

    [Token(Token = "0x60064A7")]
    [Address(RVA = "0x2085170", Offset = "0x2083B70", VA = "0x182085170")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064A7 token=0x60064A7 RVA=0x2085170");
    }

    [Token(Token = "0x60064A8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    public override void CustomUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064A8 token=0x60064A8 RVA=0x6C2000");
    }

    [Token(Token = "0x60064A9")]
    [Address(RVA = "0x2085230", Offset = "0x2083C30", VA = "0x182085230", Slot = "24")]
    public void SetAutocullVisibility(bool flag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064A9 token=0x60064A9 RVA=0x2085230");
    }

    [Token(Token = "0x60064AD")]
    [Address(RVA = "0x20852C0", Offset = "0x2083CC0", VA = "0x1820852C0", Slot = "21")]
    public override void SetVisibility(bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064AD token=0x60064AD RVA=0x20852C0");
    }

    [Token(Token = "0x60064AE")]
    [Address(RVA = "0x20852E0", Offset = "0x2083CE0", VA = "0x1820852E0")]
    private void SetComponentsEnabled(bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064AE token=0x60064AE RVA=0x20852E0");
    }

    [Token(Token = "0x60064AF")]
    [Address(RVA = "0x2085350", Offset = "0x2083D50", VA = "0x182085350", Slot = "27")]
    protected virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064AF token=0x60064AF RVA=0x2085350");
    }

    [Token(Token = "0x60064B0")]
    [Address(RVA = "0x20853C0", Offset = "0x2083DC0", VA = "0x1820853C0")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064B0 token=0x60064B0 RVA=0x20853C0");
    }

    [Token(Token = "0x60064B1")]
    [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "28")]
    protected virtual Transform GetTransform()
    {
        // Reimplemented token=0x060064B1 nativeRVA=0x7226E0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._transform;
    }

    [Token(Token = "0x60064B2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SortComponentsToTurnOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064B2 token=0x60064B2 RVA=0x6C2000");
    }

    [Token(Token = "0x60064B3")]
    [Address(RVA = "0x20854C0", Offset = "0x2083EC0", VA = "0x1820854C0")]
    public CullingObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064B3 token=0x60064B3 RVA=0x20854C0");
    }
}
