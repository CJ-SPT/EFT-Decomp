// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20020BC")]
[DefaultExecutionOrder(2)]
public class NPCEyeLookBlendshapes : MonoBehaviour
{
    [Token(Token = "0x20020BD")]
    public enum ForwardAxis
    {
        [Token(Token = "0x400BDA1")]
        PositiveX,

        [Token(Token = "0x400BDA2")]
        NegativeX,

        [Token(Token = "0x400BDA3")]
        PositiveY,

        [Token(Token = "0x400BDA4")]
        NegativeY,

        [Token(Token = "0x400BDA5")]
        PositiveZ,

        [Token(Token = "0x400BDA6")]
        NegativeZ,
    }

    [Token(Token = "0x400BD70")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Animator _animator;

    [Token(Token = "0x400BD71")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private string _curveName;

    [Token(Token = "0x400BD72")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private SkinnedMeshRenderer _faceMeshRenderer;

    [Token(Token = "0x400BD73")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Transform _headBone;

    [Token(Token = "0x400BD74")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Transform _targetTransform;

    [Token(Token = "0x400BD75")]
    [FieldOffset(Offset = "0x48")]
    [Header("Left Eye Blendshapes")]
    [SerializeField]
    private string _leftEyeLookInName;

    [Token(Token = "0x400BD76")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private string _leftEyeLookOutName;

    [Token(Token = "0x400BD77")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private string _leftEyeLookUpName;

    [Token(Token = "0x400BD78")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private string _leftEyeLookDownName;

    [Token(Token = "0x400BD79")]
    [FieldOffset(Offset = "0x68")]
    [Header("Right Eye Blendshapes")]
    [SerializeField]
    private string _rightEyeLookInName;

    [Token(Token = "0x400BD7A")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private string _rightEyeLookOutName;

    [Token(Token = "0x400BD7B")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private string _rightEyeLookUpName;

    [Token(Token = "0x400BD7C")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private string _rightEyeLookDownName;

    [Token(Token = "0x400BD7D")]
    [FieldOffset(Offset = "0x88")]
    [Header("Eye Settings")]
    [SerializeField]
    private ForwardAxis _forwardAxis;

    [Token(Token = "0x400BD7E")]
    [FieldOffset(Offset = "0x8C")]
    [SerializeField]
    [Range(10f, 90f)]
    private float _maxHorizontalAngle;

    [Token(Token = "0x400BD7F")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    [Range(0f, 100f)]
    private float _maxHorizontalBlendshapeWeight;

    [Token(Token = "0x400BD80")]
    [FieldOffset(Offset = "0x94")]
    [SerializeField]
    [Range(10f, 90f)]
    private float _maxVerticalAngle;

    [Token(Token = "0x400BD81")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    [Range(0f, 100f)]
    private float _maxVerticalBlendshapeWeight;

    [Token(Token = "0x400BD82")]
    [FieldOffset(Offset = "0x9C")]
    [SerializeField]
    [Range(0f, 100f)]
    private float _blendshapeMultiplier;

    [Token(Token = "0x400BD83")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private float _smoothSpeed;

    [Token(Token = "0x400BD84")]
    [FieldOffset(Offset = "0xA4")]
    [Header("Idle Eye Movement")]
    [SerializeField]
    private bool _enableIdleMovement;

    [Token(Token = "0x400BD85")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _idleHorizontalRange;

    [Token(Token = "0x400BD86")]
    [FieldOffset(Offset = "0xAC")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _idleVerticalRange;

    [Token(Token = "0x400BD87")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    [Range(0.1f, 5f)]
    private float _idleMovementSpeed;

    [Token(Token = "0x400BD88")]
    [FieldOffset(Offset = "0xB4")]
    [SerializeField]
    [Range(0f, 10f)]
    private float _idleChangeInterval;

    [Token(Token = "0x400BD89")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    [Range(0f, 5f)]
    private float _idleChangeVariation;

    [Token(Token = "0x400BD8A")]
    [FieldOffset(Offset = "0xBC")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _idleStrengthDuringTracking;

    [Token(Token = "0x400BD8B")]
    [FieldOffset(Offset = "0xC0")]
    [Header("Debug")]
    [SerializeField]
    private bool _enableGizmos;

    [Token(Token = "0x400BD8C")]
    [FieldOffset(Offset = "0xC1")]
    [SerializeField]
    private bool _debugMode;

    [Token(Token = "0x400BD8D")]
    [FieldOffset(Offset = "0xC4")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _debugCurveValue;

    [Token(Token = "0x400BD8E")]
    [FieldOffset(Offset = "0xC8")]
    private int _curveHash;

    [Token(Token = "0x400BD8F")]
    [FieldOffset(Offset = "0xCC")]
    private int _leftEyeLookInIndex;

    [Token(Token = "0x400BD90")]
    [FieldOffset(Offset = "0xD0")]
    private int _leftEyeLookOutIndex;

    [Token(Token = "0x400BD91")]
    [FieldOffset(Offset = "0xD4")]
    private int _leftEyeLookUpIndex;

    [Token(Token = "0x400BD92")]
    [FieldOffset(Offset = "0xD8")]
    private int _leftEyeLookDownIndex;

    [Token(Token = "0x400BD93")]
    [FieldOffset(Offset = "0xDC")]
    private int _rightEyeLookInIndex;

    [Token(Token = "0x400BD94")]
    [FieldOffset(Offset = "0xE0")]
    private int _rightEyeLookOutIndex;

    [Token(Token = "0x400BD95")]
    [FieldOffset(Offset = "0xE4")]
    private int _rightEyeLookUpIndex;

    [Token(Token = "0x400BD96")]
    [FieldOffset(Offset = "0xE8")]
    private int _rightEyeLookDownIndex;

    [Token(Token = "0x400BD97")]
    [FieldOffset(Offset = "0xEC")]
    private float _currentLeftHorizontal;

    [Token(Token = "0x400BD98")]
    [FieldOffset(Offset = "0xF0")]
    private float _currentLeftVertical;

    [Token(Token = "0x400BD99")]
    [FieldOffset(Offset = "0xF4")]
    private float _currentRightHorizontal;

    [Token(Token = "0x400BD9A")]
    [FieldOffset(Offset = "0xF8")]
    private float _currentRightVertical;

    [Token(Token = "0x400BD9B")]
    [FieldOffset(Offset = "0xFC")]
    private float _idleHorizontalTarget;

    [Token(Token = "0x400BD9C")]
    [FieldOffset(Offset = "0x100")]
    private float _idleVerticalTarget;

    [Token(Token = "0x400BD9D")]
    [FieldOffset(Offset = "0x104")]
    private float _nextIdleChangeTime;

    [Token(Token = "0x400BD9E")]
    [FieldOffset(Offset = "0x108")]
    private float _noiseOffsetX;

    [Token(Token = "0x400BD9F")]
    [FieldOffset(Offset = "0x10C")]
    private float _noiseOffsetY;

    [Token(Token = "0x600D343")]
    [Address(RVA = "0xB3BF50", Offset = "0xB3A950", VA = "0x180B3BF50")]
    public void OnEnter(EftGamePlayerOwner owner, Transform cameraTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D343 token=0x600D343 RVA=0xB3BF50");
    }

    [Token(Token = "0x600D344")]
    [Address(RVA = "0xB3BFB0", Offset = "0xB3A9B0", VA = "0x180B3BFB0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D344 token=0x600D344 RVA=0xB3BFB0");
    }

    [Token(Token = "0x600D345")]
    [Address(RVA = "0xB3C330", Offset = "0xB3AD30", VA = "0x180B3C330")]
    private void InitializeBlendshapeIndices()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D345 token=0x600D345 RVA=0xB3C330");
    }

    [Token(Token = "0x600D346")]
    [Address(RVA = "0xB3C3F0", Offset = "0xB3ADF0", VA = "0x180B3C3F0")]
    private int GetBlendshapeIndex(string blendshapeName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D346 token=0x600D346 RVA=0xB3C3F0");
    }

    [Token(Token = "0x600D347")]
    [Address(RVA = "0xB3C4D0", Offset = "0xB3AED0", VA = "0x180B3C4D0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D347 token=0x600D347 RVA=0xB3C4D0");
    }

    [Token(Token = "0x600D348")]
    [Address(RVA = "0xB3CBE0", Offset = "0xB3B5E0", VA = "0x180B3CBE0")]
    private void UpdateIdleMovement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D348 token=0x600D348 RVA=0xB3CBE0");
    }

    [Token(Token = "0x600D349")]
    [Address(RVA = "0xB3CE10", Offset = "0xB3B810", VA = "0x180B3CE10")]
    private Vector3 GetLocalDirectionForAxis(Vector3 worldDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D349 token=0x600D349 RVA=0xB3CE10");
    }

    [Token(Token = "0x600D34A")]
    [Address(RVA = "0xB3D030", Offset = "0xB3BA30", VA = "0x180B3D030")]
    private void ApplyEyeBlendshapes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D34A token=0x600D34A RVA=0xB3D030");
    }

    [Token(Token = "0x600D34B")]
    [Address(RVA = "0xB3D220", Offset = "0xB3BC20", VA = "0x180B3D220")]
    private void SetBlendshapeWeight(int index, float weight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D34B token=0x600D34B RVA=0xB3D220");
    }

    [Token(Token = "0x600D34C")]
    [Address(RVA = "0xB3D2A0", Offset = "0xB3BCA0", VA = "0x180B3D2A0")]
    public void ResetEyes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D34C token=0x600D34C RVA=0xB3D2A0");
    }

    [Token(Token = "0x600D34D")]
    [Address(RVA = "0xB3D2C0", Offset = "0xB3BCC0", VA = "0x180B3D2C0")]
    public NPCEyeLookBlendshapes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D34D token=0x600D34D RVA=0xB3D2C0");
    }
}
