// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Koenigz.PerfectCulling.EFT;
using UnityEngine;

[Token(Token = "0x2000EE4")]
public class ObservedCullingObject : IDisposable, IAutocullAutomated
{
    [Token(Token = "0x4005C68")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<bool> m_OnVisibilityChanged;

    [Token(Token = "0x4005C69")]
    [FieldOffset(Offset = "0x18")]
    private Transform _object;

    [Token(Token = "0x4005C6A")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly float Radius__BackingField;

    [Token(Token = "0x4005C6B")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private Vector3 Position__BackingField;

    [Token(Token = "0x4005C6C")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private int Index__BackingField;

    [Token(Token = "0x4005C6D")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private readonly float CullDistanceSqr__BackingField;

    [Token(Token = "0x4005C6E")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private bool CullByDistanceOnly__BackingField;

    [Token(Token = "0x4005C6F")]
    [FieldOffset(Offset = "0x3C")]
    [CompilerGenerated]
    private float SqrCameraDistance__BackingField;

    [Token(Token = "0x4005C70")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool IsVisible__BackingField;

    [Token(Token = "0x4005C71")]
    [FieldOffset(Offset = "0x41")]
    [CompilerGenerated]
    private bool IsVisibleByCamera__BackingField;

    [Token(Token = "0x4005C72")]
    [FieldOffset(Offset = "0x42")]
    private bool _lastVisibilityValue;

    [Token(Token = "0x4005C73")]
    [FieldOffset(Offset = "0x43")]
    private bool _isVisibleByJob;

    [Token(Token = "0x4005C74")]
    [FieldOffset(Offset = "0x44")]
    private bool _isAutocullVisible;

    [Token(Token = "0x4005C75")]
    [FieldOffset(Offset = "0x45")]
    private bool _autocullingIsWorking;

    [Token(Token = "0x17000FA0")]
    public float Radius
    {
        [Token(Token = "0x600654A")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600654A nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Radius__BackingField;
        }
    }

    [Token(Token = "0x17000FA1")]
    public Vector3 Position
    {
        [Token(Token = "0x600654B")]
        [Address(RVA = "0x75CC30", Offset = "0x75B630", VA = "0x18075CC30")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600654B token=0x600654B RVA=0x75CC30"); }
        [Token(Token = "0x600654C")]
        [Address(RVA = "0x75CC50", Offset = "0x75B650", VA = "0x18075CC50")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600654C token=0x600654C RVA=0x75CC50"); }
    }

    [Token(Token = "0x17000FA2")]
    public int Index
    {
        [Token(Token = "0x600654D")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600654D nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Index__BackingField;
        }
        [Token(Token = "0x600654E")]
        [Address(RVA = "0x7C6400", Offset = "0x7C4E00", VA = "0x1807C6400")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600654E nativeRVA=0x7C6400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Index__BackingField = value;
        }
    }

    [Token(Token = "0x17000FA3")]
    public float CullDistanceSqr
    {
        [Token(Token = "0x600654F")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600654F nativeRVA=0xCE5970.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CullDistanceSqr__BackingField;
        }
    }

    [Token(Token = "0x17000FA4")]
    public bool CullByDistanceOnly
    {
        [Token(Token = "0x6006550")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006550 nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CullByDistanceOnly__BackingField;
        }
        [Token(Token = "0x6006551")]
        [Address(RVA = "0x73CB80", Offset = "0x73B580", VA = "0x18073CB80")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06006551 nativeRVA=0x73CB80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CullByDistanceOnly__BackingField = value;
        }
    }

    [Token(Token = "0x17000FA5")]
    public float SqrCameraDistance
    {
        [Token(Token = "0x6006552")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006552 nativeRVA=0x715F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SqrCameraDistance__BackingField;
        }
        [Token(Token = "0x6006553")]
        [Address(RVA = "0x715F30", Offset = "0x714930", VA = "0x180715F30")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06006553 nativeRVA=0x715F30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SqrCameraDistance__BackingField = value;
        }
    }

    [Token(Token = "0x17000FA6")]
    public bool IsVisible
    {
        [Token(Token = "0x6006554")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006554 nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsVisible__BackingField;
        }
        [Token(Token = "0x6006555")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06006555 nativeRVA=0x756840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsVisible__BackingField = value;
        }
    }

    [Token(Token = "0x17000FA7")]
    public bool IsVisibleByCamera
    {
        [Token(Token = "0x6006556")]
        [Address(RVA = "0x8AB140", Offset = "0x8A9B40", VA = "0x1808AB140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006556 nativeRVA=0x8AB140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsVisibleByCamera__BackingField;
        }
        [Token(Token = "0x6006557")]
        [Address(RVA = "0x8AB150", Offset = "0x8A9B50", VA = "0x1808AB150")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06006557 nativeRVA=0x8AB150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsVisibleByCamera__BackingField = value;
        }
    }

    [Token(Token = "0x17000FA8")]
    public Vector3 ClearTransformPosition
    {
        [Token(Token = "0x6006558")]
        [Address(RVA = "0x75CC30", Offset = "0x75B630", VA = "0x18075CC30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006558 token=0x6006558 RVA=0x75CC30"); }
    }

    [Token(Token = "0x17000FA9")]
    public Vector3 SafeMultithreadedPosition
    {
        [Token(Token = "0x6006559")]
        [Address(RVA = "0x75CC30", Offset = "0x75B630", VA = "0x18075CC30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006559 token=0x6006559 RVA=0x75CC30"); }
    }

    [Token(Token = "0x17000FAA")]
    public bool IsAutocullVisible
    {
        [Token(Token = "0x600655A")]
        [Address(RVA = "0x8A8D90", Offset = "0x8A7790", VA = "0x1808A8D90", Slot = "5")]
        get
        {
            // Reimplemented token=0x0600655A nativeRVA=0x8A8D90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isAutocullVisible;
        }
        [Token(Token = "0x600655B")]
        [Address(RVA = "0x208F6A0", Offset = "0x208E0A0", VA = "0x18208F6A0", Slot = "6")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600655B token=0x600655B RVA=0x208F6A0"); }
    }

    [Token(Token = "0x17000FAB")]
    public Bounds AutocullObjectBounds
    {
        [Token(Token = "0x600655C")]
        [Address(RVA = "0x208F710", Offset = "0x208E110", VA = "0x18208F710", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600655C token=0x600655C RVA=0x208F710"); }
    }

    [Token(Token = "0x17000FAC")]
    public bool IsDynamicCullingObject
    {
        [Token(Token = "0x600655D")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "8")]
        get
        {
            // Reimplemented token=0x0600655D nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x1400011D")]
    public event Action<bool> OnVisibilityChanged
    {
        [Token(Token = "0x6006548")]
        [Address(RVA = "0x208F480", Offset = "0x208DE80", VA = "0x18208F480")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006548 token=0x6006548 RVA=0x208F480"); }
        [Token(Token = "0x6006549")]
        [Address(RVA = "0x208F590", Offset = "0x208DF90", VA = "0x18208F590")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006549 token=0x6006549 RVA=0x208F590"); }
    }

    [Token(Token = "0x600655E")]
    [Address(RVA = "0x208F7E0", Offset = "0x208E1E0", VA = "0x18208F7E0")]
    public ObservedCullingObject(Transform o, float radius, float cullingDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600655E token=0x600655E RVA=0x208F7E0");
    }

    [Token(Token = "0x600655F")]
    [Address(RVA = "0x8A8DC0", Offset = "0x8A77C0", VA = "0x1808A8DC0")]
    public void SetAutocullingWorkingStatus(bool isWorking)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600655F token=0x600655F RVA=0x8A8DC0");
    }

    [Token(Token = "0x6006560")]
    [Address(RVA = "0x208F850", Offset = "0x208E250", VA = "0x18208F850")]
    public void CustomUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006560 token=0x6006560 RVA=0x208F850");
    }

    [Token(Token = "0x6006561")]
    [Address(RVA = "0x208FAF0", Offset = "0x208E4F0", VA = "0x18208FAF0")]
    public void Register()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006561 token=0x6006561 RVA=0x208FAF0");
    }

    [Token(Token = "0x6006562")]
    [Address(RVA = "0x208FF20", Offset = "0x208E920", VA = "0x18208FF20")]
    private void CheckVisibility()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006562 token=0x6006562 RVA=0x208FF20");
    }

    [Token(Token = "0x6006563")]
    [Address(RVA = "0x208FF80", Offset = "0x208E980", VA = "0x18208FF80")]
    public void SetVisibility(bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006563 token=0x6006563 RVA=0x208FF80");
    }

    [Token(Token = "0x6006564")]
    [Address(RVA = "0x208FFE0", Offset = "0x208E9E0", VA = "0x18208FFE0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006564 token=0x6006564 RVA=0x208FFE0");
    }
}
