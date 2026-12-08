// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Bsg.GameSettings;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.Settings.Control;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000BD6")]
public class ScopeZoomHandler : MonoBehaviour
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000BD7")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass62_0
    {
        [Token(Token = "0x4004717")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public GameSetting<bool> inverseAxis;

        [Token(Token = "0x4004718")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public float scroll;

        [Token(Token = "0x4004719")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ControlSettingsGroup settings;
    }

    [Token(Token = "0x40046FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<ESmoothScopeState> m_OnSmoothScopeStateChanged;

    [Token(Token = "0x40046FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<float> m_OnSmoothSensetivityChange;

    [Token(Token = "0x40046FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action<SightComponent, float> m_OnSmoothScopeZoomValueChanged;

    [Token(Token = "0x40046FD")]
    private const float EPSILON = 0.0001f;

    [Token(Token = "0x40046FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public Transform ScopeSwitcher;

    [Token(Token = "0x40046FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public Transform StartPivot;

    [Token(Token = "0x4004700")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public Transform EndPivot;

    [Token(Token = "0x4004701")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [Space]
    public bool InverseRotation;

    [Token(Token = "0x4004702")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private ScopePrefabCache ScopeCache__BackingField;

    [Token(Token = "0x4004703")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private OpticSettings _settings;

    [Token(Token = "0x4004704")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private float _currentFieldOfView;

    [Token(Token = "0x4004705")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
    private float _targetFieldOfView;

    [Token(Token = "0x4004706")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private float _speed;

    [Token(Token = "0x4004707")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
    private float _zoomAmount;

    [Token(Token = "0x4004708")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private float _normalizedZoom;

    [Token(Token = "0x4004709")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    private float _delta;

    [Token(Token = "0x400470A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private float _previousScroll;

    [Token(Token = "0x400470B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x84")]
    private bool _isFieldOfViewEquals;

    [Token(Token = "0x400470C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x85")]
    private bool _isUpdateEnable;

    [Token(Token = "0x400470D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x86")]
    private bool _isOpticCameraManagerInitialized;

    [Token(Token = "0x400470E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private ESmoothScopeState _currentSmoothScopeState;

    [Token(Token = "0x400470F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
    private ESmoothScopeState _lastEdgeSmoothScopeState;

    [Token(Token = "0x4004710")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private IAdjustableOpticData _adjustableOpticData;

    [Token(Token = "0x4004711")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private float _scroll;

    [Token(Token = "0x4004712")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private SightComponent _sightComponent;

    [Token(Token = "0x4004713")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private bool _isInited;

    [Token(Token = "0x4004714")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private CompositeDisposable _unsubscribe;

    [Token(Token = "0x4004715")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private KeyGroup _zoomInControl;

    [Token(Token = "0x4004716")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private KeyGroup _zoomOutControl;

    [Token(Token = "0x17000CFA")]
    public ScopePrefabCache ScopeCache
    {
        [Token(Token = "0x6005416")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005416 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ScopeCache__BackingField;
        }
        [Token(Token = "0x6005417")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005417 token=0x6005417 RVA=0x722760"); }
    }

    [Token(Token = "0x17000CFB")]
    public float FiledOfView
    {
        [Token(Token = "0x6005418")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
        get
        {
            // Reimplemented token=0x06005418 nativeRVA=0xBE6AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentFieldOfView;
        }
    }

    [Token(Token = "0x17000CFC")]
    public float BlendFactor
    {
        [Token(Token = "0x6005419")]
        [Address(RVA = "0x1EC4770", Offset = "0x1EC3170", VA = "0x181EC4770")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005419 token=0x6005419 RVA=0x1EC4770"); }
    }

    [Token(Token = "0x17000CFD")]
    private float MinFov
    {
        [Token(Token = "0x600541A")]
        [Address(RVA = "0x1EC4820", Offset = "0x1EC3220", VA = "0x181EC4820")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600541A token=0x600541A RVA=0x1EC4820"); }
    }

    [Token(Token = "0x17000CFE")]
    private float MaxFov
    {
        [Token(Token = "0x600541B")]
        [Address(RVA = "0x1EC4880", Offset = "0x1EC3280", VA = "0x181EC4880")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600541B token=0x600541B RVA=0x1EC4880"); }
    }

    [Token(Token = "0x17000CFF")]
    private float FovSpeed
    {
        [Token(Token = "0x600541C")]
        [Address(RVA = "0x1EC48E0", Offset = "0x1EC32E0", VA = "0x181EC48E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600541C token=0x600541C RVA=0x1EC48E0"); }
    }

    [Token(Token = "0x1400010A")]
    public event Action<ESmoothScopeState> OnSmoothScopeStateChanged
    {
        [Token(Token = "0x6005410")]
        [Address(RVA = "0x1EC4110", Offset = "0x1EC2B10", VA = "0x181EC4110")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005410 token=0x6005410 RVA=0x1EC4110"); }
        [Token(Token = "0x6005411")]
        [Address(RVA = "0x1EC4220", Offset = "0x1EC2C20", VA = "0x181EC4220")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005411 token=0x6005411 RVA=0x1EC4220"); }
    }

    [Token(Token = "0x1400010B")]
    public event Action<float> OnSmoothSensetivityChange
    {
        [Token(Token = "0x6005412")]
        [Address(RVA = "0x1EC4330", Offset = "0x1EC2D30", VA = "0x181EC4330")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005412 token=0x6005412 RVA=0x1EC4330"); }
        [Token(Token = "0x6005413")]
        [Address(RVA = "0x1EC4440", Offset = "0x1EC2E40", VA = "0x181EC4440")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005413 token=0x6005413 RVA=0x1EC4440"); }
    }

    [Token(Token = "0x1400010C")]
    public event Action<SightComponent, float> OnSmoothScopeZoomValueChanged
    {
        [Token(Token = "0x6005414")]
        [Address(RVA = "0x1EC4550", Offset = "0x1EC2F50", VA = "0x181EC4550")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005414 token=0x6005414 RVA=0x1EC4550"); }
        [Token(Token = "0x6005415")]
        [Address(RVA = "0x1EC4660", Offset = "0x1EC3060", VA = "0x181EC4660")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005415 token=0x6005415 RVA=0x1EC4660"); }
    }

    [Token(Token = "0x600541D")]
    [Address(RVA = "0x1EC4940", Offset = "0x1EC3340", VA = "0x181EC4940")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600541D token=0x600541D RVA=0x1EC4940");
    }

    [Token(Token = "0x600541E")]
    [Address(RVA = "0x1EC4BA0", Offset = "0x1EC35A0", VA = "0x181EC4BA0")]
    private void OnOpticManagerInitialized()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600541E token=0x600541E RVA=0x1EC4BA0");
    }

    [Token(Token = "0x600541F")]
    [Address(RVA = "0x1EC4C90", Offset = "0x1EC3690", VA = "0x181EC4C90")]
    public void Init(SightComponent sightComponent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600541F token=0x600541F RVA=0x1EC4C90");
    }

    [Token(Token = "0x6005420")]
    [Address(RVA = "0x1EC50C0", Offset = "0x1EC3AC0", VA = "0x181EC50C0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005420 token=0x6005420 RVA=0x1EC50C0");
    }

    [Token(Token = "0x6005421")]
    [Address(RVA = "0x1EC51F0", Offset = "0x1EC3BF0", VA = "0x181EC51F0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005421 token=0x6005421 RVA=0x1EC51F0");
    }

    [Token(Token = "0x6005422")]
    [Address(RVA = "0x1EC51F0", Offset = "0x1EC3BF0", VA = "0x181EC51F0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005422 token=0x6005422 RVA=0x1EC51F0");
    }

    [Token(Token = "0x6005423")]
    [Address(RVA = "0x1EC5220", Offset = "0x1EC3C20", VA = "0x181EC5220")]
    private void ValidateControlSettings(List<KeyGroup> userKeyBindings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005423 token=0x6005423 RVA=0x1EC5220");
    }

    [Token(Token = "0x6005424")]
    [Address(RVA = "0x1EC53B0", Offset = "0x1EC3DB0", VA = "0x181EC53B0")]
    public void SetUpdateEnable(bool updateEnable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005424 token=0x6005424 RVA=0x1EC53B0");
    }

    [Token(Token = "0x6005425")]
    [Address(RVA = "0x1EC53C0", Offset = "0x1EC3DC0", VA = "0x181EC53C0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005425 token=0x6005425 RVA=0x1EC53C0");
    }

    [Token(Token = "0x6005426")]
    [Address(RVA = "0x1EC5410", Offset = "0x1EC3E10", VA = "0x181EC5410")]
    public void UpdateScope()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005426 token=0x6005426 RVA=0x1EC5410");
    }

    [Token(Token = "0x6005427")]
    [Address(RVA = "0x1EC5460", Offset = "0x1EC3E60", VA = "0x181EC5460")]
    public void SetSpectatorZoomValue(float zoomValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005427 token=0x6005427 RVA=0x1EC5460");
    }

    [Token(Token = "0x6005428")]
    [Address(RVA = "0x1EC5580", Offset = "0x1EC3F80", VA = "0x181EC5580")]
    private void UpdateSpectatorCrosshair()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005428 token=0x6005428 RVA=0x1EC5580");
    }

    [Token(Token = "0x6005429")]
    [Address(RVA = "0x1EC5770", Offset = "0x1EC4170", VA = "0x181EC5770")]
    private void UpdateCrosshair()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005429 token=0x6005429 RVA=0x1EC5770");
    }

    [Token(Token = "0x600542A")]
    [Address(RVA = "0x1EC5A80", Offset = "0x1EC4480", VA = "0x181EC5A80")]
    private void UpdateSensitivity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600542A token=0x600542A RVA=0x1EC5A80");
    }

    [Token(Token = "0x600542B")]
    [Address(RVA = "0x1EC5B60", Offset = "0x1EC4560", VA = "0x181EC5B60")]
    private float GetZoomInput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600542B token=0x600542B RVA=0x1EC5B60");
    }

    [Token(Token = "0x600542C")]
    [Address(RVA = "0x1EC5E10", Offset = "0x1EC4810", VA = "0x181EC5E10")]
    private void UpdateFieldOfView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600542C token=0x600542C RVA=0x1EC5E10");
    }

    [Token(Token = "0x600542D")]
    [Address(RVA = "0x1EC6480", Offset = "0x1EC4E80", VA = "0x181EC6480")]
    private void AccumulateZoom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600542D token=0x600542D RVA=0x1EC6480");
    }

    [Token(Token = "0x600542E")]
    [Address(RVA = "0x1EC64E0", Offset = "0x1EC4EE0", VA = "0x181EC64E0")]
    private void InterruptZoom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600542E token=0x600542E RVA=0x1EC64E0");
    }

    [Token(Token = "0x600542F")]
    [Address(RVA = "0x1EC64F0", Offset = "0x1EC4EF0", VA = "0x181EC64F0")]
    private void UpdateAccumulateZoom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600542F token=0x600542F RVA=0x1EC64F0");
    }

    [Token(Token = "0x6005430")]
    [Address(RVA = "0x1EC6580", Offset = "0x1EC4F80", VA = "0x181EC6580")]
    private void ResetProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005430 token=0x6005430 RVA=0x1EC6580");
    }

    [Token(Token = "0x6005431")]
    [Address(RVA = "0x1EC65A0", Offset = "0x1EC4FA0", VA = "0x181EC65A0")]
    public void ForceChangeScopeState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005431 token=0x6005431 RVA=0x1EC65A0");
    }

    [Token(Token = "0x6005432")]
    [Address(RVA = "0x1EC66C0", Offset = "0x1EC50C0", VA = "0x181EC66C0")]
    private void ValidateCurrentSmoothScopeState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005432 token=0x6005432 RVA=0x1EC66C0");
    }

    [Token(Token = "0x6005433")]
    [Address(RVA = "0x1EC6870", Offset = "0x1EC5270", VA = "0x181EC6870")]
    private void UpdateSwitchRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005433 token=0x6005433 RVA=0x1EC6870");
    }

    [Token(Token = "0x6005434")]
    [Address(RVA = "0x1EC6890", Offset = "0x1EC5290", VA = "0x181EC6890")]
    private void SetSwitchRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005434 token=0x6005434 RVA=0x1EC6890");
    }

    [Token(Token = "0x6005435")]
    [Address(RVA = "0x1EC6BC0", Offset = "0x1EC55C0", VA = "0x181EC6BC0")]
    private float ZoomFactor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005435 token=0x6005435 RVA=0x1EC6BC0");
    }

    [Token(Token = "0x6005436")]
    [Address(RVA = "0x1EC4770", Offset = "0x1EC3170", VA = "0x181EC4770")]
    private float ZoomBlendFactor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005436 token=0x6005436 RVA=0x1EC4770");
    }

    [Token(Token = "0x6005437")]
    [Address(RVA = "0x1EC6CB0", Offset = "0x1EC56B0", VA = "0x181EC6CB0")]
    private Quaternion Slerp(Quaternion p, Quaternion q, float t, bool shortWay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005437 token=0x6005437 RVA=0x1EC6CB0");
    }

    [Token(Token = "0x6005438")]
    [Address(RVA = "0x1EC6F50", Offset = "0x1EC5950", VA = "0x181EC6F50")]
    private Quaternion ScalarMultiply(Quaternion input, float scalar)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005438 token=0x6005438 RVA=0x1EC6F50");
    }

    [Token(Token = "0x6005439")]
    [Address(RVA = "0x1EC6F70", Offset = "0x1EC5970", VA = "0x181EC6F70")]
    private Quaternion Add(Quaternion p, Quaternion q)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005439 token=0x6005439 RVA=0x1EC6F70");
    }

    [Token(Token = "0x600543A")]
    [Address(RVA = "0x1EC6FC0", Offset = "0x1EC59C0", VA = "0x181EC6FC0")]
    public ScopeZoomHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600543A token=0x600543A RVA=0x1EC6FC0");
    }

    [Token(Token = "0x600543B")]
    [Address(RVA = "0x1EC7100", Offset = "0x1EC5B00", VA = "0x181EC7100")]
    [CompilerGenerated]
    private static bool _003CGetZoomInput_003Eg__IsScrollInputsPressed_007C62_0(
        KeyGroup keyGroup,
        bool positive,
        out float value,
        ref _003C_003Ec__DisplayClass62_0 P_3
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600543B token=0x600543B RVA=0x1EC7100");
    }

    [Token(Token = "0x600543C")]
    [Address(RVA = "0x1EC7590", Offset = "0x1EC5F90", VA = "0x181EC7590")]
    [CompilerGenerated]
    internal static bool _003CGetZoomInput_003Eg__IsAllKeysInVariantPressed_007C62_1(InputSource variant)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600543C token=0x600543C RVA=0x1EC7590");
    }
}
