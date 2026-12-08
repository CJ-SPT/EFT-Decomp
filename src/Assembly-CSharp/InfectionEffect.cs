// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000DBA")]
public sealed class InfectionEffect : MonoBehaviour
{
    [Token(Token = "0x40053C1")]
    [FieldOffset(Offset = "0x0")]
    private static int MASK_AREA_ID;

    [Token(Token = "0x40053C2")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Material _effectMaterial;

    [Token(Token = "0x40053C3")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AnimationCurve _refractCurve;

    [Token(Token = "0x40053C4")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private AnimationCurve _infectCurve;

    [Token(Token = "0x40053C5")]
    [FieldOffset(Offset = "0x38")]
    private SSAAPropagator _ssaaPropagator;

    [Token(Token = "0x40053C6")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _effectValue;

    [Token(Token = "0x40053C7")]
    [FieldOffset(Offset = "0x44")]
    private Vector4 _maskArea;

    [Token(Token = "0x17000E14")]
    public float EffectValue
    {
        [Token(Token = "0x6005DCC")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x06005DCC nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._effectValue;
        }
        [Token(Token = "0x6005DCD")]
        [Address(RVA = "0x715F50", Offset = "0x714950", VA = "0x180715F50")]
        set
        {
            // Reimplemented token=0x06005DCD nativeRVA=0x715F50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._effectValue = value;
        }
    }

    [Token(Token = "0x6005DCE")]
    [Address(RVA = "0x1FC8790", Offset = "0x1FC7190", VA = "0x181FC8790")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DCE token=0x6005DCE RVA=0x1FC8790");
    }

    [Token(Token = "0x6005DCF")]
    [Address(RVA = "0x1FC8890", Offset = "0x1FC7290", VA = "0x181FC8890")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DCF token=0x6005DCF RVA=0x1FC8890");
    }

    [Token(Token = "0x6005DD0")]
    [Address(RVA = "0x1FC8A60", Offset = "0x1FC7460", VA = "0x181FC8A60")]
    private void InternalInfectImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DD0 token=0x6005DD0 RVA=0x1FC8A60");
    }

    [Token(Token = "0x6005DD1")]
    [Address(RVA = "0x1FC8C80", Offset = "0x1FC7680", VA = "0x181FC8C80")]
    public InfectionEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DD1 token=0x6005DD1 RVA=0x1FC8C80");
    }

    [Token(Token = "0x6005DD2")]
    [Address(RVA = "0x1FC8DD0", Offset = "0x1FC77D0", VA = "0x181FC8DD0")]
    static InfectionEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DD2 token=0x6005DD2 RVA=0x1FC8DD0");
    }
}
