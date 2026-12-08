// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D37")]
[Obsolete]
public sealed class BloodOnScreenOld : Posteffect
{
    [Serializable]
    [Token(Token = "0x2000D38")]
    public struct BloodData
    {
        [Token(Token = "0x4004E7D")]
        [FieldOffset(Offset = "0x0")]
        public Texture DuDv;

        [Token(Token = "0x4004E7E")]
        [FieldOffset(Offset = "0x8")]
        public Texture Blood;
    }

    [Token(Token = "0x4004E57")]
    [FieldOffset(Offset = "0x40")]
    [Header("Blood")]
    [SerializeField]
    private BloodData[] _bloodData;

    [Token(Token = "0x4004E58")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private string _dudvPropertyName;

    [Token(Token = "0x4004E59")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private string _bloodPropertyName;

    [Token(Token = "0x4004E5A")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private string _bloodAmountPropertyName;

    [Token(Token = "0x4004E5B")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private string _cutoutPropertyName;

    [Token(Token = "0x4004E5C")]
    [FieldOffset(Offset = "0x68")]
    [Range(0f, 1f)]
    [SerializeField]
    private float _cutout;

    [Token(Token = "0x4004E5D")]
    [FieldOffset(Offset = "0x6C")]
    [Range(0f, 1f)]
    [SerializeField]
    private float _bloodTextureAmount;

    [Token(Token = "0x4004E5E")]
    [FieldOffset(Offset = "0x70")]
    [Header("Refraction")]
    [Range(0f, 1f)]
    [SerializeField]
    private float _refraction;

    [Token(Token = "0x4004E5F")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private string _refractionPropertyName;

    [Token(Token = "0x4004E60")]
    [FieldOffset(Offset = "0x80")]
    [Header("Downsampling")]
    [Range(0f, 4f)]
    [SerializeField]
    private int _downsampling;

    [Token(Token = "0x4004E61")]
    [FieldOffset(Offset = "0x84")]
    [Header("Color corection")]
    [HideInInspector]
    [SerializeField]
    public int Mode;

    [Token(Token = "0x4004E62")]
    [FieldOffset(Offset = "0x88")]
    [HideInInspector]
    [SerializeField]
    public float InputMinL;

    [Token(Token = "0x4004E63")]
    [FieldOffset(Offset = "0x8C")]
    [HideInInspector]
    [SerializeField]
    public float InputMaxL;

    [Token(Token = "0x4004E64")]
    [FieldOffset(Offset = "0x90")]
    [HideInInspector]
    [SerializeField]
    public float InputGammaL;

    [Token(Token = "0x4004E65")]
    [FieldOffset(Offset = "0x94")]
    [HideInInspector]
    [SerializeField]
    public float InputMinR;

    [Token(Token = "0x4004E66")]
    [FieldOffset(Offset = "0x98")]
    [HideInInspector]
    [SerializeField]
    public float InputMaxR;

    [Token(Token = "0x4004E67")]
    [FieldOffset(Offset = "0x9C")]
    [HideInInspector]
    [SerializeField]
    public float InputGammaR;

    [Token(Token = "0x4004E68")]
    [FieldOffset(Offset = "0xA0")]
    [HideInInspector]
    [SerializeField]
    public float InputMinG;

    [Token(Token = "0x4004E69")]
    [FieldOffset(Offset = "0xA4")]
    [HideInInspector]
    [SerializeField]
    public float InputMaxG;

    [Token(Token = "0x4004E6A")]
    [FieldOffset(Offset = "0xA8")]
    [HideInInspector]
    [SerializeField]
    public float InputGammaG;

    [Token(Token = "0x4004E6B")]
    [FieldOffset(Offset = "0xAC")]
    [HideInInspector]
    [SerializeField]
    public float InputMinB;

    [Token(Token = "0x4004E6C")]
    [FieldOffset(Offset = "0xB0")]
    [HideInInspector]
    [SerializeField]
    public float InputMaxB;

    [Token(Token = "0x4004E6D")]
    [FieldOffset(Offset = "0xB4")]
    [HideInInspector]
    [SerializeField]
    public float InputGammaB;

    [Token(Token = "0x4004E6E")]
    [FieldOffset(Offset = "0xB8")]
    [HideInInspector]
    [SerializeField]
    public float OutputMinL;

    [Token(Token = "0x4004E6F")]
    [FieldOffset(Offset = "0xBC")]
    [HideInInspector]
    [SerializeField]
    public float OutputMaxL;

    [Token(Token = "0x4004E70")]
    [FieldOffset(Offset = "0xC0")]
    [HideInInspector]
    [SerializeField]
    public float OutputMinR;

    [Token(Token = "0x4004E71")]
    [FieldOffset(Offset = "0xC4")]
    [HideInInspector]
    [SerializeField]
    public float OutputMaxR;

    [Token(Token = "0x4004E72")]
    [FieldOffset(Offset = "0xC8")]
    [HideInInspector]
    [SerializeField]
    public float OutputMinG;

    [Token(Token = "0x4004E73")]
    [FieldOffset(Offset = "0xCC")]
    [HideInInspector]
    [SerializeField]
    public float OutputMaxG;

    [Token(Token = "0x4004E74")]
    [FieldOffset(Offset = "0xD0")]
    [HideInInspector]
    [SerializeField]
    public float OutputMinB;

    [Token(Token = "0x4004E75")]
    [FieldOffset(Offset = "0xD4")]
    [HideInInspector]
    [SerializeField]
    public float OutputMaxB;

    [Token(Token = "0x4004E76")]
    [FieldOffset(Offset = "0xD8")]
    private Dictionary<int, BloodData> _blood;

    [Token(Token = "0x4004E77")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _inputMin;

    [Token(Token = "0x4004E78")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _inputMax;

    [Token(Token = "0x4004E79")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _inputGamma;

    [Token(Token = "0x4004E7A")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _outputMin;

    [Token(Token = "0x4004E7B")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _outputMax;

    [Token(Token = "0x4004E7C")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _blured;

    [Token(Token = "0x17000D99")]
    public float Cutout
    {
        [Token(Token = "0x6005A54")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
        get
        {
            // Reimplemented token=0x06005A54 nativeRVA=0xBE6AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._cutout;
        }
        [Token(Token = "0x6005A55")]
        [Address(RVA = "0x1F56460", Offset = "0x1F54E60", VA = "0x181F56460")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A55 token=0x6005A55 RVA=0x1F56460"); }
    }

    [Token(Token = "0x17000D9A")]
    public int TextureSetsAmount
    {
        [Token(Token = "0x6005A56")]
        [Address(RVA = "0xC6F610", Offset = "0xC6E010", VA = "0x180C6F610")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A56 token=0x6005A56 RVA=0xC6F610"); }
    }

    [Token(Token = "0x6005A57")]
    [Address(RVA = "0x1F56480", Offset = "0x1F54E80", VA = "0x181F56480", Slot = "4")]
    protected override void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A57 token=0x6005A57 RVA=0x1F56480");
    }

    [Token(Token = "0x6005A58")]
    [Address(RVA = "0x1F56620", Offset = "0x1F55020", VA = "0x181F56620")]
    public void SetTexture(int setNumber)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A58 token=0x6005A58 RVA=0x1F56620");
    }

    [Token(Token = "0x6005A59")]
    [Address(RVA = "0x1F568A0", Offset = "0x1F552A0", VA = "0x181F568A0", Slot = "5")]
    protected override void OnRenderImage(RenderTexture source, RenderTexture destanation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A59 token=0x6005A59 RVA=0x1F568A0");
    }

    [Token(Token = "0x6005A5A")]
    [Address(RVA = "0x1F570D0", Offset = "0x1F55AD0", VA = "0x181F570D0")]
    public BloodOnScreenOld()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A5A token=0x6005A5A RVA=0x1F570D0");
    }

    [Token(Token = "0x6005A5B")]
    [Address(RVA = "0x1F573B0", Offset = "0x1F55DB0", VA = "0x181F573B0")]
    static BloodOnScreenOld()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A5B token=0x6005A5B RVA=0x1F573B0");
    }
}
