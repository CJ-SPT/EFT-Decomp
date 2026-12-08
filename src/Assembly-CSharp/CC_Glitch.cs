// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200007E")]
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Glitch")]
public class CC_Glitch : CC_Base
{
    [Token(Token = "0x200007F")]
    public enum Mode
    {
        [Token(Token = "0x40001F3")]
        Interferences,

        [Token(Token = "0x40001F4")]
        Tearing,

        [Token(Token = "0x40001F5")]
        Complete,
    }

    [Serializable]
    [Token(Token = "0x2000080")]
    public class InterferenceSettings
    {
        [Token(Token = "0x40001F6")]
        [FieldOffset(Offset = "0x10")]
        public float speed;

        [Token(Token = "0x40001F7")]
        [FieldOffset(Offset = "0x14")]
        public float density;

        [Token(Token = "0x40001F8")]
        [FieldOffset(Offset = "0x18")]
        public float maxDisplacement;

        [Token(Token = "0x6000352")]
        [Address(RVA = "0x715240", Offset = "0x713C40", VA = "0x180715240")]
        public InterferenceSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000352 token=0x6000352 RVA=0x715240");
        }
    }

    [Serializable]
    [Token(Token = "0x2000081")]
    public class TearingSettings
    {
        [Token(Token = "0x40001F9")]
        [FieldOffset(Offset = "0x10")]
        public float speed;

        [Token(Token = "0x40001FA")]
        [FieldOffset(Offset = "0x14")]
        [Range(0f, 1f)]
        public float intensity;

        [Token(Token = "0x40001FB")]
        [FieldOffset(Offset = "0x18")]
        [Range(0f, 0.5f)]
        public float maxDisplacement;

        [Token(Token = "0x40001FC")]
        [FieldOffset(Offset = "0x1C")]
        public bool allowFlipping;

        [Token(Token = "0x40001FD")]
        [FieldOffset(Offset = "0x1D")]
        public bool yuvColorBleeding;

        [Token(Token = "0x40001FE")]
        [FieldOffset(Offset = "0x20")]
        [Range(-2f, 2f)]
        public float yuvOffset;

        [Token(Token = "0x6000353")]
        [Address(RVA = "0x715260", Offset = "0x713C60", VA = "0x180715260")]
        public TearingSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000353 token=0x6000353 RVA=0x715260");
        }
    }

    [Token(Token = "0x40001E5")]
    [FieldOffset(Offset = "0x38")]
    public bool randomActivation;

    [Token(Token = "0x40001E6")]
    [FieldOffset(Offset = "0x3C")]
    public Vector2 randomEvery;

    [Token(Token = "0x40001E7")]
    [FieldOffset(Offset = "0x44")]
    public Vector2 randomDuration;

    [Token(Token = "0x40001E8")]
    [FieldOffset(Offset = "0x4C")]
    public Mode mode;

    [Token(Token = "0x40001E9")]
    [FieldOffset(Offset = "0x50")]
    public InterferenceSettings interferencesSettings;

    [Token(Token = "0x40001EA")]
    [FieldOffset(Offset = "0x58")]
    public TearingSettings tearingSettings;

    [Token(Token = "0x40001EB")]
    [FieldOffset(Offset = "0x60")]
    protected Camera m_Camera;

    [Token(Token = "0x40001EC")]
    [FieldOffset(Offset = "0x68")]
    protected bool m_Activated;

    [Token(Token = "0x40001ED")]
    [FieldOffset(Offset = "0x6C")]
    protected float m_EveryTimer;

    [Token(Token = "0x40001EE")]
    [FieldOffset(Offset = "0x70")]
    protected float m_EveryTimerEnd;

    [Token(Token = "0x40001EF")]
    [FieldOffset(Offset = "0x74")]
    protected float m_DurationTimer;

    [Token(Token = "0x40001F0")]
    [FieldOffset(Offset = "0x78")]
    protected float m_DurationTimerEnd;

    [Token(Token = "0x40001F1")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _params;

    [Token(Token = "0x17000128")]
    public bool IsActive
    {
        [Token(Token = "0x6000349")]
        [Address(RVA = "0x714AA0", Offset = "0x7134A0", VA = "0x180714AA0")]
        get
        {
            // Reimplemented token=0x06000349 nativeRVA=0x714AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_Activated;
        }
    }

    [Token(Token = "0x600034A")]
    [Address(RVA = "0x714AB0", Offset = "0x7134B0", VA = "0x180714AB0", Slot = "7")]
    protected virtual void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600034A token=0x600034A RVA=0x714AB0");
    }

    [Token(Token = "0x600034B")]
    [Address(RVA = "0x714B40", Offset = "0x713540", VA = "0x180714B40", Slot = "5")]
    protected override void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600034B token=0x600034B RVA=0x714B40");
    }

    [Token(Token = "0x600034C")]
    [Address(RVA = "0x714B70", Offset = "0x713570", VA = "0x180714B70", Slot = "8")]
    protected virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600034C token=0x600034C RVA=0x714B70");
    }

    [Token(Token = "0x600034D")]
    [Address(RVA = "0x714C90", Offset = "0x713690", VA = "0x180714C90", Slot = "9")]
    protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600034D token=0x600034D RVA=0x714C90");
    }

    [Token(Token = "0x600034E")]
    [Address(RVA = "0x714F10", Offset = "0x713910", VA = "0x180714F10", Slot = "10")]
    protected virtual void DoInterferences(RenderTexture source, RenderTexture destination, InterferenceSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600034E token=0x600034E RVA=0x714F10");
    }

    [Token(Token = "0x600034F")]
    [Address(RVA = "0x715030", Offset = "0x713A30", VA = "0x180715030", Slot = "11")]
    protected virtual void DoTearing(RenderTexture source, RenderTexture destination, TearingSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600034F token=0x600034F RVA=0x715030");
    }

    [Token(Token = "0x6000350")]
    [Address(RVA = "0x715170", Offset = "0x713B70", VA = "0x180715170")]
    public CC_Glitch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000350 token=0x6000350 RVA=0x715170");
    }

    [Token(Token = "0x6000351")]
    [Address(RVA = "0x7151E0", Offset = "0x713BE0", VA = "0x1807151E0")]
    static CC_Glitch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000351 token=0x6000351 RVA=0x7151E0");
    }
}
