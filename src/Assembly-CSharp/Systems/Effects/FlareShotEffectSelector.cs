// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Airdrop;
using EFT.PrefabSettings;
using Il2CppDummyDll;
using UnityEngine;

namespace Systems.Effects;

[Token(Token = "0x2000F8C")]
public class FlareShotEffectSelector : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000F8D")]
    private struct FlareParameters
    {
        [Token(Token = "0x4006119")]
        [FieldOffset(Offset = "0x0")]
        public Color32 Color;

        [Token(Token = "0x400611A")]
        [FieldOffset(Offset = "0x4")]
        public float LightIntensity;

        [Token(Token = "0x400611B")]
        [FieldOffset(Offset = "0x8")]
        public float LightRange;

        [Token(Token = "0x400611C")]
        [FieldOffset(Offset = "0xC")]
        public bool CastShadows;
    }

    [Token(Token = "0x400610E")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private FlareParameters _lightFlareParameters;

    [Token(Token = "0x400610F")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private FlareParameters _redAirdropFlareParameters;

    [Token(Token = "0x4006110")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private FlareParameters _greenExitActivateFlareParameters;

    [Token(Token = "0x4006111")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private FlareParameters _yellowQuestFlareParameters;

    [Token(Token = "0x4006112")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private FlareParameters _acidGreenFlareParameters;

    [Token(Token = "0x4006113")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private FlareParameters _blueFlareParameters;

    [Token(Token = "0x4006114")]
    [FieldOffset(Offset = "0x80")]
    [Space(10f)]
    [SerializeField]
    private ParticleSystem _flareParticleSystem;

    [Token(Token = "0x4006115")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private ParticleSystem _smokeParticleSystem;

    [Token(Token = "0x4006116")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Light _flareLight;

    [Token(Token = "0x4006117")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private FlareShotEffectAnimator _flareAnimator;

    [Token(Token = "0x4006118")]
    [FieldOffset(Offset = "0xA0")]
    [Space(10f)]
    [SerializeField]
    protected FlarePatronSound _flarePatronSound;

    [Token(Token = "0x6006955")]
    [Address(RVA = "0x211D500", Offset = "0x211BF00", VA = "0x18211D500", Slot = "4")]
    public virtual void SetFlareEffect(FlareColorType flareColorType, float lifetime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006955 token=0x6006955 RVA=0x211D500");
    }

    [Token(Token = "0x6006956")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public FlareShotEffectSelector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006956 token=0x6006956 RVA=0x6C3700");
    }
}
