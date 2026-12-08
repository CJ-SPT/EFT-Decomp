// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E93")]
public class RippleController : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000E94")]
    public sealed class Cycle
    {
        [Token(Token = "0x4005A2B")]
        [FieldOffset(Offset = "0x10")]
        public float CucleSpeed;

        [Token(Token = "0x4005A2C")]
        [FieldOffset(Offset = "0x14")]
        [MinMaxVec2(0.0001f, 1f, -1f)]
        public Vector2 CucleLengthRelationMinMax;

        [Token(Token = "0x4005A2D")]
        [FieldOffset(Offset = "0x1C")]
        [MinMaxVec2(0f, 1f, -1f)]
        public Vector2 IntensityMinMax;

        [Token(Token = "0x4005A2E")]
        [FieldOffset(Offset = "0x24")]
        private float _time;

        [Token(Token = "0x4005A2F")]
        [FieldOffset(Offset = "0x28")]
        private float _lastCucleLengthRelation;

        [Token(Token = "0x6006327")]
        [Address(RVA = "0x205FD70", Offset = "0x205E770", VA = "0x18205FD70")]
        public Vector4 Update(float dt, float intensity)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006327 token=0x6006327 RVA=0x205FD70");
        }

        [Token(Token = "0x6006328")]
        [Address(RVA = "0x205FE20", Offset = "0x205E820", VA = "0x18205FE20")]
        private static float CalcNewTime(float currentTime, float lastCucleLengthRelation, float newCucleLengthRelation)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006328 token=0x6006328 RVA=0x205FE20");
        }

        [Token(Token = "0x6006329")]
        [Address(RVA = "0x205FE30", Offset = "0x205E830", VA = "0x18205FE30")]
        public Cycle()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006329 token=0x6006329 RVA=0x205FE30");
        }
    }

    [Token(Token = "0x4005A12")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _waterRippleCycleHash;

    [Token(Token = "0x4005A13")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _waterRippleConfigHash;

    [Token(Token = "0x4005A14")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _environmentRippleCycleHash;

    [Token(Token = "0x4005A15")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _rippleTextureHash;

    [Token(Token = "0x4005A16")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _wetDropSpecularHash;

    [Token(Token = "0x4005A17")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _wetDropGlossnessHash;

    [Token(Token = "0x4005A18")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _wetDropAlbedoHash;

    [Token(Token = "0x4005A19")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _wetDropNormalHash;

    [Token(Token = "0x4005A1A")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _rippleFakeLightIntensityHash;

    [Token(Token = "0x4005A1B")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int _rainIntensityRippleScaleHash;

    [Token(Token = "0x4005A1C")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int _sunDirectionHash;

    [Token(Token = "0x4005A1D")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float Intensity__BackingField;

    [Token(Token = "0x4005A1E")]
    [FieldOffset(Offset = "0x28")]
    public Texture2D RippleTexture;

    [Token(Token = "0x4005A1F")]
    [FieldOffset(Offset = "0x30")]
    [Header("Water Ripples")]
    public Cycle WaterCucle;

    [Token(Token = "0x4005A20")]
    [FieldOffset(Offset = "0x38")]
    public int RippleWaveCount;

    [Token(Token = "0x4005A21")]
    [FieldOffset(Offset = "0x3C")]
    public float RippleWaveFreq;

    [Token(Token = "0x4005A22")]
    [FieldOffset(Offset = "0x40")]
    [Header("Environment Ripples")]
    public Cycle EnvironmentCucle;

    [Token(Token = "0x4005A23")]
    [FieldOffset(Offset = "0x48")]
    [Range(0f, 1f)]
    public float WetDropsSpecular;

    [Token(Token = "0x4005A24")]
    [FieldOffset(Offset = "0x4C")]
    [Range(0f, 1f)]
    public float WetDropsGlossness;

    [Token(Token = "0x4005A25")]
    [FieldOffset(Offset = "0x50")]
    [Range(0f, 1f)]
    public float WetDropsAlbedo;

    [Token(Token = "0x4005A26")]
    [FieldOffset(Offset = "0x54")]
    [Range(0f, 1f)]
    public float WetDropsNormal;

    [Token(Token = "0x4005A27")]
    [FieldOffset(Offset = "0x58")]
    [Range(0f, 3f)]
    public float RippleFakeLightIntensity;

    [Token(Token = "0x4005A28")]
    [FieldOffset(Offset = "0x5C")]
    [Range(0f, 5f)]
    public float RainIntensityRippleScale;

    [Token(Token = "0x4005A29")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private bool _forceTriplanar;

    [Token(Token = "0x4005A2A")]
    [FieldOffset(Offset = "0x61")]
    [SerializeField]
    private bool _useFakeRippleLight;

    [Token(Token = "0x17000F52")]
    public float Intensity
    {
        [Token(Token = "0x600631F")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600631F nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Intensity__BackingField;
        }
        [Token(Token = "0x6006320")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06006320 nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Intensity__BackingField = value;
        }
    }

    [Token(Token = "0x6006321")]
    [Address(RVA = "0x205F110", Offset = "0x205DB10", VA = "0x18205F110")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006321 token=0x6006321 RVA=0x205F110");
    }

    [Token(Token = "0x6006322")]
    [Address(RVA = "0x205F190", Offset = "0x205DB90", VA = "0x18205F190")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006322 token=0x6006322 RVA=0x205F190");
    }

    [Token(Token = "0x6006323")]
    [Address(RVA = "0x205F1F0", Offset = "0x205DBF0", VA = "0x18205F1F0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006323 token=0x6006323 RVA=0x205F1F0");
    }

    [Token(Token = "0x6006324")]
    [Address(RVA = "0x205F4E0", Offset = "0x205DEE0", VA = "0x18205F4E0")]
    private void SetShaderValues(Vector4 waterCycle, Vector4 environmentCycle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006324 token=0x6006324 RVA=0x205F4E0");
    }

    [Token(Token = "0x6006325")]
    [Address(RVA = "0x205FAA0", Offset = "0x205E4A0", VA = "0x18205FAA0")]
    public RippleController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006325 token=0x6006325 RVA=0x205FAA0");
    }

    [Token(Token = "0x6006326")]
    [Address(RVA = "0x205FB30", Offset = "0x205E530", VA = "0x18205FB30")]
    static RippleController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006326 token=0x6006326 RVA=0x205FB30");
    }
}
