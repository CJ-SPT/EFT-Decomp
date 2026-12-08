// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DG.Tweening;
using EFT.Utilities;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Serializable]
[Token(Token = "0x2003C71")]
public class PlayerProfilePreview : UIElement
{
    [Token(Token = "0x2003C72")]
    public enum ECameraViewType
    {
        [Token(Token = "0x4013891")]
        FullBody,

        [Token(Token = "0x4013892")]
        Head,

        [Token(Token = "0x4013893")]
        HalfBody,
    }

    [Serializable]
    [Token(Token = "0x2003C73")]
    public class PlayerProfilePreviewPosition
    {
        [Token(Token = "0x4013894")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ECameraViewType CameraType;

        [Token(Token = "0x4013895")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Transform CameraPosition;

        [Token(Token = "0x4013896")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RectTransform ViewportPosition;

        [Token(Token = "0x6016FC9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PlayerProfilePreviewPosition()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FC9 token=0x6016FC9 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2003C74")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013897")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013898")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__31_0;

        [Token(Token = "0x6016FCA")]
        [Address(RVA = "0x174D840", Offset = "0x174C240", VA = "0x18174D840")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FCA token=0x6016FCA RVA=0x174D840");
        }

        [Token(Token = "0x6016FCB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FCB token=0x6016FCB RVA=0x6C2000");
        }

        [Token(Token = "0x6016FCC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CShow_003Eb__31_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FCC token=0x6016FCC RVA=0x6C2000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003C75")]
    [CompilerGenerated]
    private struct _003CChangeCameraPosition_003Ed__34 : IAsyncStateMachine
    {
        [Token(Token = "0x4013899")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401389A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401389B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float duration;

        [Token(Token = "0x401389C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public PlayerProfilePreview _003C_003E4__this;

        [Token(Token = "0x401389D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ECameraViewType viewType;

        [Token(Token = "0x401389E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<Tween> _003C_003Eu__1;

        [Token(Token = "0x6016FCD")]
        [Address(RVA = "0x174D8E0", Offset = "0x174C2E0", VA = "0x18174D8E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FCD token=0x6016FCD RVA=0x174D8E0");
        }

        [Token(Token = "0x6016FCE")]
        [Address(RVA = "0x174DEF0", Offset = "0x174C8F0", VA = "0x18174DEF0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FCE token=0x6016FCE RVA=0x174DEF0");
        }
    }

    [Token(Token = "0x4013880")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private PlayerModelView _playerModelView;

    [Token(Token = "0x4013881")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private RectTransform _transform;

    [Token(Token = "0x4013882")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private XCoordRotation _rotator;

    [Token(Token = "0x4013883")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private DragTrigger _dragTrigger;

    [Token(Token = "0x4013884")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private SideSelectionToggle _hoverTrigger;

    [Token(Token = "0x4013885")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private EPlayerSide _side;

    [Token(Token = "0x4013886")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Transform _cameraContainer;

    [Token(Token = "0x4013887")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Camera _camera;

    [Token(Token = "0x4013888")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private CanvasGroup _godLight;

    [Token(Token = "0x4013889")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private List<GameObject> _lights;

    [Token(Token = "0x401388A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x401388B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private List<PlayerProfilePreviewPosition> _viewPorts;

    [Token(Token = "0x401388C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private GameObject[] _hoverLights;

    [Token(Token = "0x401388D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private bool _allowGodLight;

    [Token(Token = "0x401388E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD9")]
    private bool _selected;

    [Token(Token = "0x401388F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private Profile Profile__BackingField;

    [Token(Token = "0x17003A6B")]
    public PlayerModelView PlayerModelView
    {
        [Token(Token = "0x6016FB3")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x06016FB3 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._playerModelView;
        }
    }

    [Token(Token = "0x17003A6C")]
    public XCoordRotation Rotator
    {
        [Token(Token = "0x6016FB4")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        get
        {
            // Reimplemented token=0x06016FB4 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._rotator;
        }
    }

    [Token(Token = "0x17003A6D")]
    public DragTrigger DragTrigger
    {
        [Token(Token = "0x6016FB5")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        get
        {
            // Reimplemented token=0x06016FB5 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._dragTrigger;
        }
    }

    [Token(Token = "0x17003A6E")]
    public SideSelectionToggle HoverTrigger
    {
        [Token(Token = "0x6016FB6")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        get
        {
            // Reimplemented token=0x06016FB6 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._hoverTrigger;
        }
    }

    [Token(Token = "0x17003A6F")]
    public EPlayerSide Side
    {
        [Token(Token = "0x6016FB7")]
        [Address(RVA = "0xA3E400", Offset = "0xA3CE00", VA = "0x180A3E400")]
        get
        {
            // Reimplemented token=0x06016FB7 nativeRVA=0xA3E400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._side;
        }
    }

    [Token(Token = "0x17003A70")]
    public Profile Profile
    {
        [Token(Token = "0x6016FB8")]
        [Address(RVA = "0x722E50", Offset = "0x721850", VA = "0x180722E50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016FB8 nativeRVA=0x722E50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
        [Token(Token = "0x6016FB9")]
        [Address(RVA = "0x722E60", Offset = "0x721860", VA = "0x180722E60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FB9 token=0x6016FB9 RVA=0x722E60"); }
    }

    [Token(Token = "0x17003A71")]
    public bool RotationEnabled
    {
        [Token(Token = "0x6016FC0")]
        [Address(RVA = "0x174CD50", Offset = "0x174B750", VA = "0x18174CD50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FC0 token=0x6016FC0 RVA=0x174CD50"); }
        [Token(Token = "0x6016FC1")]
        [Address(RVA = "0x174CDF0", Offset = "0x174B7F0", VA = "0x18174CDF0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FC1 token=0x6016FC1 RVA=0x174CDF0"); }
    }

    [Token(Token = "0x17003A72")]
    public bool Selectable
    {
        [Token(Token = "0x6016FC2")]
        [Address(RVA = "0x174D010", Offset = "0x174BA10", VA = "0x18174D010")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FC2 token=0x6016FC2 RVA=0x174D010"); }
        [Token(Token = "0x6016FC3")]
        [Address(RVA = "0x174D110", Offset = "0x174BB10", VA = "0x18174D110")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FC3 token=0x6016FC3 RVA=0x174D110"); }
    }

    [Token(Token = "0x6016FBA")]
    [Address(RVA = "0x174BD60", Offset = "0x174A760", VA = "0x18174BD60")]
    public Task Show(Profile profile, float update = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FBA token=0x6016FBA RVA=0x174BD60");
    }

    [Token(Token = "0x6016FBB")]
    [Address(RVA = "0xA3E410", Offset = "0xA3CE10", VA = "0x180A3E410")]
    public void SetSide(EPlayerSide side)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FBB token=0x6016FBB RVA=0xA3E410");
    }

    [Token(Token = "0x6016FBC")]
    [Address(RVA = "0x174C210", Offset = "0x174AC10", VA = "0x18174C210")]
    private PlayerProfilePreviewPosition GetPositionNode(ECameraViewType viewType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FBC token=0x6016FBC RVA=0x174C210");
    }

    [Token(Token = "0x6016FBD")]
    [Address(RVA = "0x174C390", Offset = "0x174AD90", VA = "0x18174C390")]
    [AsyncStateMachine(typeof(_003CChangeCameraPosition_003Ed__34))]
    public Task ChangeCameraPosition(ECameraViewType viewType, float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FBD token=0x6016FBD RVA=0x174C390");
    }

    [Token(Token = "0x6016FBE")]
    [Address(RVA = "0x174C570", Offset = "0x174AF70", VA = "0x18174C570")]
    public void ChangeCameraPosition(ECameraViewType viewType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FBE token=0x6016FBE RVA=0x174C570");
    }

    [Token(Token = "0x6016FBF")]
    [Address(RVA = "0x174CBE0", Offset = "0x174B5E0", VA = "0x18174CBE0")]
    public void SetVisibility(bool visible, float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FBF token=0x6016FBF RVA=0x174CBE0");
    }

    [Token(Token = "0x6016FC4")]
    [Address(RVA = "0x174D340", Offset = "0x174BD40", VA = "0x18174D340")]
    public void SetLightStatus(bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FC4 token=0x6016FC4 RVA=0x174D340");
    }

    [Token(Token = "0x6016FC5")]
    [Address(RVA = "0x174D550", Offset = "0x174BF50", VA = "0x18174D550")]
    public void SetGodLightStatus(bool active, float duration = 0.5f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FC5 token=0x6016FC5 RVA=0x174D550");
    }

    [Token(Token = "0x6016FC6")]
    [Address(RVA = "0x174D6E0", Offset = "0x174C0E0", VA = "0x18174D6E0")]
    private void HoverHandler(bool isUnderCursor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FC6 token=0x6016FC6 RVA=0x174D6E0");
    }

    [Token(Token = "0x6016FC7")]
    [Address(RVA = "0xD7C950", Offset = "0xD7B350", VA = "0x180D7C950", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FC7 token=0x6016FC7 RVA=0xD7C950");
    }

    [Token(Token = "0x6016FC8")]
    [Address(RVA = "0x174D830", Offset = "0x174C230", VA = "0x18174D830")]
    public PlayerProfilePreview()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FC8 token=0x6016FC8 RVA=0x174D830");
    }
}
