// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.Animations;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000B7D")]
public class TurnAwayEffector : IEffector
{
    [Serializable]
    [Token(Token = "0x2000B7E")]
    public class AnimVal
    {
        [Token(Token = "0x2000B7F")]
        public enum ComponentType
        {
            [Token(Token = "0x4004523")]
            X,

            [Token(Token = "0x4004524")]
            Y,

            [Token(Token = "0x4004525")]
            Z,
        }

        [Token(Token = "0x400451B")]
        [FieldOffset(Offset = "0x10")]
        public float Intensity;

        [Token(Token = "0x400451C")]
        [FieldOffset(Offset = "0x14")]
        public float AltIntensity;

        [Token(Token = "0x400451D")]
        [FieldOffset(Offset = "0x18")]
        public float Intensity1;

        [Token(Token = "0x400451E")]
        [FieldOffset(Offset = "0x1C")]
        public float AltIntensity1;

        [Token(Token = "0x400451F")]
        [FieldOffset(Offset = "0x20")]
        public AnimationCurve Curve;

        [Token(Token = "0x4004520")]
        [FieldOffset(Offset = "0x28")]
        public ComponentType Component;

        [Token(Token = "0x4004521")]
        [FieldOffset(Offset = "0x2C")]
        private int _component;

        [Token(Token = "0x6005193")]
        [Address(RVA = "0x1E952F0", Offset = "0x1E93CF0", VA = "0x181E952F0")]
        public void Initialize()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005193 token=0x6005193 RVA=0x1E952F0");
        }

        [Token(Token = "0x6005194")]
        [Address(RVA = "0x1E95300", Offset = "0x1E93D00", VA = "0x181E95300", Slot = "4")]
        public virtual void Process(ref Vector3 vec, float value, EPointOfView pov, float weight)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005194 token=0x6005194 RVA=0x1E95300");
        }

        [Token(Token = "0x6005195")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public AnimVal()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005195 token=0x6005195 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40044F7")]
    [FieldOffset(Offset = "0x10")]
    public float OverlapValue;

    [Token(Token = "0x40044F8")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private TurnAwayPose _rifleShift;

    [Token(Token = "0x40044F9")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private TurnAwayPose _pistolShift;

    [Token(Token = "0x40044FA")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private TurnAwayPose _proneShift;

    [Token(Token = "0x40044FB")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private TurnAwayPose[] _elbows;

    [Token(Token = "0x40044FC")]
    [FieldOffset(Offset = "0x38")]
    private TurnAwayPose _currentShift;

    [Token(Token = "0x40044FD")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _blendSpeed;

    [Token(Token = "0x40044FE")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private float _turnAwayThreshold;

    [Token(Token = "0x40044FF")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private float _turnAwayLeftStanceThreshold;

    [Token(Token = "0x4004500")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private float _playerOverlapThreshold;

    [Token(Token = "0x4004501")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private float _playerLeftStanceOverlapThreshold;

    [Token(Token = "0x4004502")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    private float _inSmoothTime;

    [Token(Token = "0x4004503")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private float _outSmoothTime;

    [Token(Token = "0x4004504")]
    [FieldOffset(Offset = "0x5C")]
    private EPointOfView _pov;

    [Token(Token = "0x4004505")]
    [FieldOffset(Offset = "0x60")]
    private bool _isPistol;

    [Token(Token = "0x4004506")]
    [FieldOffset(Offset = "0x61")]
    private bool _isInProne;

    [Token(Token = "0x4004507")]
    [FieldOffset(Offset = "0x62")]
    private bool _isLeftStance;

    [Token(Token = "0x4004508")]
    [FieldOffset(Offset = "0x63")]
    private bool _isInMountState;

    [Token(Token = "0x4004509")]
    [FieldOffset(Offset = "0x64")]
    public bool IsDirty;

    [Token(Token = "0x400450A")]
    [FieldOffset(Offset = "0x68")]
    private float _fovInput;

    [Token(Token = "0x400450B")]
    [FieldOffset(Offset = "0x6C")]
    public bool OverlapsWithPlayer;

    [Token(Token = "0x400450C")]
    [FieldOffset(Offset = "0x70")]
    public float OverlapDepth;

    [Token(Token = "0x400450D")]
    [FieldOffset(Offset = "0x74")]
    public float OriginZShift;

    [Token(Token = "0x400450E")]
    [FieldOffset(Offset = "0x78")]
    private float _fovScale;

    [Token(Token = "0x400450F")]
    [FieldOffset(Offset = "0x7C")]
    private float _normalFovScale;

    [Token(Token = "0x4004510")]
    [FieldOffset(Offset = "0x80")]
    public float Overlap;

    [Token(Token = "0x4004511")]
    [FieldOffset(Offset = "0x84")]
    private float _blend;

    [Token(Token = "0x4004512")]
    [FieldOffset(Offset = "0x88")]
    public AnimationCurve CameraShiftCurve;

    [Token(Token = "0x4004513")]
    [FieldOffset(Offset = "0x90")]
    private Vector3 _position;

    [Token(Token = "0x4004514")]
    [FieldOffset(Offset = "0x9C")]
    private Vector3 _rotation;

    [Token(Token = "0x4004515")]
    [FieldOffset(Offset = "0xA8")]
    private Vector3 _cameraShift;

    [Token(Token = "0x4004516")]
    [FieldOffset(Offset = "0xB4")]
    private Vector3 _lElbowShift;

    [Token(Token = "0x4004517")]
    [FieldOffset(Offset = "0xC0")]
    private Vector3 _rElbowShift;

    [Token(Token = "0x4004518")]
    [FieldOffset(Offset = "0xCC")]
    private float _cameraZShift;

    [Token(Token = "0x4004519")]
    [FieldOffset(Offset = "0xD0")]
    private float _maxZShift;

    [Token(Token = "0x400451A")]
    [FieldOffset(Offset = "0xD4")]
    [SerializeField]
    private float _cameraShiftAtMaxOverlap;

    [Token(Token = "0x17000CA1")]
    public bool IsInPronePose
    {
        [Token(Token = "0x6005183")]
        [Address(RVA = "0x1E948D0", Offset = "0x1E932D0", VA = "0x181E948D0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005183 token=0x6005183 RVA=0x1E948D0"); }
    }

    [Token(Token = "0x17000CA2")]
    public bool LeftStance
    {
        [Token(Token = "0x6005184")]
        [Address(RVA = "0x1E948E0", Offset = "0x1E932E0", VA = "0x181E948E0")]
        set
        {
            // Reimplemented token=0x06005184 nativeRVA=0x1E948E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._isLeftStance = value;
        }
    }

    [Token(Token = "0x17000CA3")]
    public bool InMountState
    {
        [Token(Token = "0x6005185")]
        [Address(RVA = "0x1E948F0", Offset = "0x1E932F0", VA = "0x181E948F0")]
        set
        {
            // Reimplemented token=0x06005185 nativeRVA=0x1E948F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._isInMountState = value;
        }
    }

    [Token(Token = "0x17000CA4")]
    public bool IsPistol
    {
        [Token(Token = "0x6005186")]
        [Address(RVA = "0x1E94900", Offset = "0x1E93300", VA = "0x181E94900")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005186 token=0x6005186 RVA=0x1E94900"); }
    }

    [Token(Token = "0x17000CA5")]
    public Vector3 Position
    {
        [Token(Token = "0x6005187")]
        [Address(RVA = "0x1AB2430", Offset = "0x1AB0E30", VA = "0x181AB2430")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005187 token=0x6005187 RVA=0x1AB2430"); }
    }

    [Token(Token = "0x17000CA6")]
    public Vector3 Rotation
    {
        [Token(Token = "0x6005188")]
        [Address(RVA = "0x1E94910", Offset = "0x1E93310", VA = "0x181E94910")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005188 token=0x6005188 RVA=0x1E94910"); }
    }

    [Token(Token = "0x17000CA7")]
    public float FovScale
    {
        [Token(Token = "0x6005189")]
        [Address(RVA = "0x1E94930", Offset = "0x1E93330", VA = "0x181E94930")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005189 token=0x6005189 RVA=0x1E94930"); }
    }

    [Token(Token = "0x17000CA8")]
    public EPointOfView PointOfView
    {
        [Token(Token = "0x600518A")]
        [Address(RVA = "0x1E94980", Offset = "0x1E93380", VA = "0x181E94980")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600518A token=0x600518A RVA=0x1E94980"); }
    }

    [Token(Token = "0x17000CA9")]
    public Vector3 CameraShift
    {
        [Token(Token = "0x600518B")]
        [Address(RVA = "0x1B141A0", Offset = "0x1B12BA0", VA = "0x181B141A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600518B token=0x600518B RVA=0x1B141A0"); }
    }

    [Token(Token = "0x17000CAA")]
    public Vector3 LElbowShift
    {
        [Token(Token = "0x600518C")]
        [Address(RVA = "0xFCDA70", Offset = "0xFCC470", VA = "0x180FCDA70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600518C token=0x600518C RVA=0xFCDA70"); }
    }

    [Token(Token = "0x17000CAB")]
    public Vector3 RElbowShift
    {
        [Token(Token = "0x600518D")]
        [Address(RVA = "0xFCDA90", Offset = "0xFCC490", VA = "0x180FCDA90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600518D token=0x600518D RVA=0xFCDA90"); }
    }

    [Token(Token = "0x600518E")]
    [Address(RVA = "0x1E949D0", Offset = "0x1E933D0", VA = "0x181E949D0", Slot = "4")]
    public void Initialize(PlayerSpring playerSpring)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600518E token=0x600518E RVA=0x1E949D0");
    }

    [Token(Token = "0x600518F")]
    [Address(RVA = "0x1E94C30", Offset = "0x1E93630", VA = "0x181E94C30")]
    public void UpdatePreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600518F token=0x600518F RVA=0x1E94C30");
    }

    [Token(Token = "0x6005190")]
    [Address(RVA = "0x1E94D10", Offset = "0x1E93710", VA = "0x181E94D10", Slot = "5")]
    public void Process(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005190 token=0x6005190 RVA=0x1E94D10");
    }

    [Token(Token = "0x6005191")]
    [Address(RVA = "0x1E95250", Offset = "0x1E93C50", VA = "0x181E95250", Slot = "6")]
    public string DebugOutput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005191 token=0x6005191 RVA=0x1E95250");
    }

    [Token(Token = "0x6005192")]
    [Address(RVA = "0x1E95290", Offset = "0x1E93C90", VA = "0x181E95290")]
    public TurnAwayEffector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005192 token=0x6005192 RVA=0x1E95290");
    }
}
