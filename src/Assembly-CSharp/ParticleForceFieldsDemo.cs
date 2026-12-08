// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using MirzaBeig.Scripting.Effects;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000A22")]
public class ParticleForceFieldsDemo : MonoBehaviour
{
    [Token(Token = "0x4003C81")]
    [FieldOffset(Offset = "0x20")]
    [Header("Overview")]
    public CustomTextMeshProUGUI FPSText;

    [Token(Token = "0x4003C82")]
    [FieldOffset(Offset = "0x28")]
    public CustomTextMeshProUGUI particleCountText;

    [Token(Token = "0x4003C83")]
    [FieldOffset(Offset = "0x30")]
    public Toggle postProcessingToggle;

    [Token(Token = "0x4003C84")]
    [FieldOffset(Offset = "0x38")]
    public MonoBehaviour postProcessing;

    [Token(Token = "0x4003C85")]
    [FieldOffset(Offset = "0x40")]
    [Header("Particle System Settings")]
    public ParticleSystem particleSystem;

    [Token(Token = "0x4003C86")]
    [FieldOffset(Offset = "0x48")]
    private ParticleSystem.MainModule particleSystemMainModule;

    [Token(Token = "0x4003C87")]
    [FieldOffset(Offset = "0x50")]
    private ParticleSystem.EmissionModule particleSystemEmissionModule;

    [Token(Token = "0x4003C88")]
    [FieldOffset(Offset = "0x58")]
    public CustomTextMeshProUGUI maxParticlesText;

    [Token(Token = "0x4003C89")]
    [FieldOffset(Offset = "0x60")]
    public CustomTextMeshProUGUI particlesPerSecondText;

    [Token(Token = "0x4003C8A")]
    [FieldOffset(Offset = "0x68")]
    public Slider maxParticlesSlider;

    [Token(Token = "0x4003C8B")]
    [FieldOffset(Offset = "0x70")]
    public Slider particlesPerSecondSlider;

    [Token(Token = "0x4003C8C")]
    [FieldOffset(Offset = "0x78")]
    [Header("Attraction Particle Force Field Settings")]
    public AttractionParticleForceField attractionParticleForceField;

    [Token(Token = "0x4003C8D")]
    [FieldOffset(Offset = "0x80")]
    public CustomTextMeshProUGUI attractionParticleForceFieldRadiusText;

    [Token(Token = "0x4003C8E")]
    [FieldOffset(Offset = "0x88")]
    public CustomTextMeshProUGUI attractionParticleForceFieldMaxForceText;

    [Token(Token = "0x4003C8F")]
    [FieldOffset(Offset = "0x90")]
    public CustomTextMeshProUGUI attractionParticleForceFieldArrivalRadiusText;

    [Token(Token = "0x4003C90")]
    [FieldOffset(Offset = "0x98")]
    public CustomTextMeshProUGUI attractionParticleForceFieldArrivedRadiusText;

    [Token(Token = "0x4003C91")]
    [FieldOffset(Offset = "0xA0")]
    public CustomTextMeshProUGUI attractionParticleForceFieldPositionTextX;

    [Token(Token = "0x4003C92")]
    [FieldOffset(Offset = "0xA8")]
    public CustomTextMeshProUGUI attractionParticleForceFieldPositionTextY;

    [Token(Token = "0x4003C93")]
    [FieldOffset(Offset = "0xB0")]
    public CustomTextMeshProUGUI attractionParticleForceFieldPositionTextZ;

    [Token(Token = "0x4003C94")]
    [FieldOffset(Offset = "0xB8")]
    public Slider attractionParticleForceFieldRadiusSlider;

    [Token(Token = "0x4003C95")]
    [FieldOffset(Offset = "0xC0")]
    public Slider attractionParticleForceFieldMaxForceSlider;

    [Token(Token = "0x4003C96")]
    [FieldOffset(Offset = "0xC8")]
    public Slider attractionParticleForceFieldArrivalRadiusSlider;

    [Token(Token = "0x4003C97")]
    [FieldOffset(Offset = "0xD0")]
    public Slider attractionParticleForceFieldArrivedRadiusSlider;

    [Token(Token = "0x4003C98")]
    [FieldOffset(Offset = "0xD8")]
    public Slider attractionParticleForceFieldPositionSliderX;

    [Token(Token = "0x4003C99")]
    [FieldOffset(Offset = "0xE0")]
    public Slider attractionParticleForceFieldPositionSliderY;

    [Token(Token = "0x4003C9A")]
    [FieldOffset(Offset = "0xE8")]
    public Slider attractionParticleForceFieldPositionSliderZ;

    [Token(Token = "0x4003C9B")]
    [FieldOffset(Offset = "0xF0")]
    [Header("Vortex Particle Force Field Settings")]
    public VortexParticleForceField vortexParticleForceField;

    [Token(Token = "0x4003C9C")]
    [FieldOffset(Offset = "0xF8")]
    public CustomTextMeshProUGUI vortexParticleForceFieldRadiusText;

    [Token(Token = "0x4003C9D")]
    [FieldOffset(Offset = "0x100")]
    public CustomTextMeshProUGUI vortexParticleForceFieldMaxForceText;

    [Token(Token = "0x4003C9E")]
    [FieldOffset(Offset = "0x108")]
    public CustomTextMeshProUGUI vortexParticleForceFieldRotationTextX;

    [Token(Token = "0x4003C9F")]
    [FieldOffset(Offset = "0x110")]
    public CustomTextMeshProUGUI vortexParticleForceFieldRotationTextY;

    [Token(Token = "0x4003CA0")]
    [FieldOffset(Offset = "0x118")]
    public CustomTextMeshProUGUI vortexParticleForceFieldRotationTextZ;

    [Token(Token = "0x4003CA1")]
    [FieldOffset(Offset = "0x120")]
    public CustomTextMeshProUGUI vortexParticleForceFieldPositionTextX;

    [Token(Token = "0x4003CA2")]
    [FieldOffset(Offset = "0x128")]
    public CustomTextMeshProUGUI vortexParticleForceFieldPositionTextY;

    [Token(Token = "0x4003CA3")]
    [FieldOffset(Offset = "0x130")]
    public CustomTextMeshProUGUI vortexParticleForceFieldPositionTextZ;

    [Token(Token = "0x4003CA4")]
    [FieldOffset(Offset = "0x138")]
    public Slider vortexParticleForceFieldRadiusSlider;

    [Token(Token = "0x4003CA5")]
    [FieldOffset(Offset = "0x140")]
    public Slider vortexParticleForceFieldMaxForceSlider;

    [Token(Token = "0x4003CA6")]
    [FieldOffset(Offset = "0x148")]
    public Slider vortexParticleForceFieldRotationSliderX;

    [Token(Token = "0x4003CA7")]
    [FieldOffset(Offset = "0x150")]
    public Slider vortexParticleForceFieldRotationSliderY;

    [Token(Token = "0x4003CA8")]
    [FieldOffset(Offset = "0x158")]
    public Slider vortexParticleForceFieldRotationSliderZ;

    [Token(Token = "0x4003CA9")]
    [FieldOffset(Offset = "0x160")]
    public Slider vortexParticleForceFieldPositionSliderX;

    [Token(Token = "0x4003CAA")]
    [FieldOffset(Offset = "0x168")]
    public Slider vortexParticleForceFieldPositionSliderY;

    [Token(Token = "0x4003CAB")]
    [FieldOffset(Offset = "0x170")]
    public Slider vortexParticleForceFieldPositionSliderZ;

    [Token(Token = "0x6004835")]
    [Address(RVA = "0x1DCD210", Offset = "0x1DCBC10", VA = "0x181DCD210")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004835 token=0x6004835 RVA=0x1DCD210");
    }

    [Token(Token = "0x6004836")]
    [Address(RVA = "0x1DCE6A0", Offset = "0x1DCD0A0", VA = "0x181DCE6A0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004836 token=0x6004836 RVA=0x1DCE6A0");
    }

    [Token(Token = "0x6004837")]
    [Address(RVA = "0x1DCE920", Offset = "0x1DCD320", VA = "0x181DCE920")]
    public void ReloadScene()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004837 token=0x6004837 RVA=0x1DCE920");
    }

    [Token(Token = "0x6004838")]
    [Address(RVA = "0x1DCEAA0", Offset = "0x1DCD4A0", VA = "0x181DCEAA0")]
    public void SetMaxParticles(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004838 token=0x6004838 RVA=0x1DCEAA0");
    }

    [Token(Token = "0x6004839")]
    [Address(RVA = "0x1DCEBC0", Offset = "0x1DCD5C0", VA = "0x181DCEBC0")]
    public void SetParticleEmissionPerSecond(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004839 token=0x6004839 RVA=0x1DCEBC0");
    }

    [Token(Token = "0x600483A")]
    [Address(RVA = "0x1DCECE0", Offset = "0x1DCD6E0", VA = "0x181DCECE0")]
    public void SetAttractionParticleForceFieldRadius(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600483A token=0x600483A RVA=0x1DCECE0");
    }

    [Token(Token = "0x600483B")]
    [Address(RVA = "0x1DCEDD0", Offset = "0x1DCD7D0", VA = "0x181DCEDD0")]
    public void SetAttractionParticleForceFieldMaxForce(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600483B token=0x600483B RVA=0x1DCEDD0");
    }

    [Token(Token = "0x600483C")]
    [Address(RVA = "0x1DCEEC0", Offset = "0x1DCD8C0", VA = "0x181DCEEC0")]
    public void SetAttractionParticleForceFieldArrivalRadius(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600483C token=0x600483C RVA=0x1DCEEC0");
    }

    [Token(Token = "0x600483D")]
    [Address(RVA = "0x1DCEFB0", Offset = "0x1DCD9B0", VA = "0x181DCEFB0")]
    public void SetAttractionParticleForceFieldArrivedRadius(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600483D token=0x600483D RVA=0x1DCEFB0");
    }

    [Token(Token = "0x600483E")]
    [Address(RVA = "0x1DCF0A0", Offset = "0x1DCDAA0", VA = "0x181DCF0A0")]
    public void SetAttractionParticleForceFieldPositionX(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600483E token=0x600483E RVA=0x1DCF0A0");
    }

    [Token(Token = "0x600483F")]
    [Address(RVA = "0x1DCF300", Offset = "0x1DCDD00", VA = "0x181DCF300")]
    public void SetAttractionParticleForceFieldPositionY(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600483F token=0x600483F RVA=0x1DCF300");
    }

    [Token(Token = "0x6004840")]
    [Address(RVA = "0x1DCF560", Offset = "0x1DCDF60", VA = "0x181DCF560")]
    public void SetAttractionParticleForceFieldPositionZ(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004840 token=0x6004840 RVA=0x1DCF560");
    }

    [Token(Token = "0x6004841")]
    [Address(RVA = "0x1DCF7C0", Offset = "0x1DCE1C0", VA = "0x181DCF7C0")]
    public void SetVortexParticleForceFieldRadius(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004841 token=0x6004841 RVA=0x1DCF7C0");
    }

    [Token(Token = "0x6004842")]
    [Address(RVA = "0x1DCF8B0", Offset = "0x1DCE2B0", VA = "0x181DCF8B0")]
    public void SetVortexParticleForceFieldMaxForce(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004842 token=0x6004842 RVA=0x1DCF8B0");
    }

    [Token(Token = "0x6004843")]
    [Address(RVA = "0x1DCF9A0", Offset = "0x1DCE3A0", VA = "0x181DCF9A0")]
    public void SetVortexParticleForceFieldRotationX(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004843 token=0x6004843 RVA=0x1DCF9A0");
    }

    [Token(Token = "0x6004844")]
    [Address(RVA = "0x1DCFB00", Offset = "0x1DCE500", VA = "0x181DCFB00")]
    public void SetVortexParticleForceFieldRotationY(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004844 token=0x6004844 RVA=0x1DCFB00");
    }

    [Token(Token = "0x6004845")]
    [Address(RVA = "0x1DCFC60", Offset = "0x1DCE660", VA = "0x181DCFC60")]
    public void SetVortexParticleForceFieldRotationZ(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004845 token=0x6004845 RVA=0x1DCFC60");
    }

    [Token(Token = "0x6004846")]
    [Address(RVA = "0x1DCFDC0", Offset = "0x1DCE7C0", VA = "0x181DCFDC0")]
    public void SetVortexParticleForceFieldPositionX(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004846 token=0x6004846 RVA=0x1DCFDC0");
    }

    [Token(Token = "0x6004847")]
    [Address(RVA = "0x1DD0020", Offset = "0x1DCEA20", VA = "0x181DD0020")]
    public void SetVortexParticleForceFieldPositionY(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004847 token=0x6004847 RVA=0x1DD0020");
    }

    [Token(Token = "0x6004848")]
    [Address(RVA = "0x1DD0280", Offset = "0x1DCEC80", VA = "0x181DD0280")]
    public void SetVortexParticleForceFieldPositionZ(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004848 token=0x6004848 RVA=0x1DD0280");
    }

    [Token(Token = "0x6004849")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ParticleForceFieldsDemo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004849 token=0x6004849 RVA=0x6C3700");
    }
}
