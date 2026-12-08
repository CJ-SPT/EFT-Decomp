// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D84")]
[RequireComponent(typeof(Camera))]
public class GrenadeFlashScreenEffect : MonoBehaviour
{
    [Token(Token = "0x40051ED")]
    private const string BLINDNESSCOEF = "_BlindnessCoef";

    [Token(Token = "0x40051EE")]
    [FieldOffset(Offset = "0x20")]
    public PrismEffects PrismEffects;

    [Token(Token = "0x40051EF")]
    [FieldOffset(Offset = "0x28")]
    public AnimationCurve WhiteBlack;

    [Token(Token = "0x40051F0")]
    [FieldOffset(Offset = "0x30")]
    public Material FlashMaterial;

    [Token(Token = "0x40051F1")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private float EffectStrength__BackingField;

    [Token(Token = "0x40051F2")]
    [FieldOffset(Offset = "0x3C")]
    private Vector3 _toneValues;

    [Token(Token = "0x40051F3")]
    [FieldOffset(Offset = "0x48")]
    private float _explosionTime;

    [Token(Token = "0x40051F4")]
    [FieldOffset(Offset = "0x4C")]
    private float _flashStrength;

    [Token(Token = "0x40051F5")]
    [FieldOffset(Offset = "0x50")]
    private float _flashTime;

    [Token(Token = "0x40051F6")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _coef;

    [Token(Token = "0x40051F7")]
    [FieldOffset(Offset = "0x58")]
    private SSAAPropagator _ssaaPropagator;

    [Token(Token = "0x17000DFA")]
    public float EffectStrength
    {
        [Token(Token = "0x6005CD4")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005CD4 nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EffectStrength__BackingField;
        }
        [Token(Token = "0x6005CD5")]
        [Address(RVA = "0x715F10", Offset = "0x714910", VA = "0x180715F10")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06005CD5 nativeRVA=0x715F10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EffectStrength__BackingField = value;
        }
    }

    [Token(Token = "0x6005CD6")]
    [Address(RVA = "0x1FA23A0", Offset = "0x1FA0DA0", VA = "0x181FA23A0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CD6 token=0x6005CD6 RVA=0x1FA23A0");
    }

    [Token(Token = "0x6005CD7")]
    [Address(RVA = "0x1FA23A0", Offset = "0x1FA0DA0", VA = "0x181FA23A0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CD7 token=0x6005CD7 RVA=0x1FA23A0");
    }

    [Token(Token = "0x6005CD8")]
    [Address(RVA = "0x1FA24C0", Offset = "0x1FA0EC0", VA = "0x181FA24C0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CD8 token=0x6005CD8 RVA=0x1FA24C0");
    }

    [Token(Token = "0x6005CD9")]
    [Address(RVA = "0x1FA24F0", Offset = "0x1FA0EF0", VA = "0x181FA24F0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CD9 token=0x6005CD9 RVA=0x1FA24F0");
    }

    [Token(Token = "0x6005CDA")]
    [Address(RVA = "0x1FA25D0", Offset = "0x1FA0FD0", VA = "0x181FA25D0")]
    private void OnRenderImage(RenderTexture src, RenderTexture dest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CDA token=0x6005CDA RVA=0x1FA25D0");
    }

    [Token(Token = "0x6005CDB")]
    [Address(RVA = "0x1FA2910", Offset = "0x1FA1310", VA = "0x181FA2910")]
    public void Explode(float flashStrength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CDB token=0x6005CDB RVA=0x1FA2910");
    }

    [Token(Token = "0x6005CDC")]
    [Address(RVA = "0x1FA29A0", Offset = "0x1FA13A0", VA = "0x181FA29A0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CDC token=0x6005CDC RVA=0x1FA29A0");
    }

    [Token(Token = "0x6005CDD")]
    [Address(RVA = "0x1FA2A20", Offset = "0x1FA1420", VA = "0x181FA2A20")]
    public GrenadeFlashScreenEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CDD token=0x6005CDD RVA=0x1FA2A20");
    }

    [Token(Token = "0x6005CDE")]
    [Address(RVA = "0x1FA2A90", Offset = "0x1FA1490", VA = "0x181FA2A90")]
    static GrenadeFlashScreenEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CDE token=0x6005CDE RVA=0x1FA2A90");
    }
}
