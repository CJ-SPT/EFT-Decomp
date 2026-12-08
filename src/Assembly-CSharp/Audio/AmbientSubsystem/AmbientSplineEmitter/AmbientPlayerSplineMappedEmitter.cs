// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem.AmbientSplineEmitter;

[Token(Token = "0x20012C5")]
public sealed class AmbientPlayerSplineMappedEmitter : AbstractSplineMappedEmitter
{
    [Token(Token = "0x40071D4")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private BaseAmbientSoundPlayer _soundPlayer;

    [Token(Token = "0x40071D5")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Vector2 _spreadRange;

    [Token(Token = "0x40071D6")]
    [FieldOffset(Offset = "0x30")]
    private Transform _cachedTransform;

    [Token(Token = "0x40071D7")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Vector3 EmitterPosition__BackingField;

    [Token(Token = "0x40071D8")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private new Action m_StartEmit;

    [Token(Token = "0x40071D9")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private new Action m_Emitted;

    [Token(Token = "0x40071DA")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private new Action m_Stopped;

    [Token(Token = "0x17001272")]
    public override Vector3 EmitterPosition
    {
        [Token(Token = "0x6007A34")]
        [Address(RVA = "0xEDC850", Offset = "0xEDB250", VA = "0x180EDC850", Slot = "12")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A34 token=0x6007A34 RVA=0xEDC850"); }
        [Token(Token = "0x6007A35")]
        [Address(RVA = "0x1AC3EC0", Offset = "0x1AC28C0", VA = "0x181AC3EC0", Slot = "13")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A35 token=0x6007A35 RVA=0x1AC3EC0"); }
    }

    [Token(Token = "0x1400014D")]
    public override event Action StartEmit
    {
        [Token(Token = "0x6007A3A")]
        [Address(RVA = "0x2265B50", Offset = "0x2264550", VA = "0x182265B50", Slot = "6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A3A token=0x6007A3A RVA=0x2265B50"); }
        [Token(Token = "0x6007A3B")]
        [Address(RVA = "0x2265C40", Offset = "0x2264640", VA = "0x182265C40", Slot = "7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A3B token=0x6007A3B RVA=0x2265C40"); }
    }

    [Token(Token = "0x1400014E")]
    public override event Action Emitted
    {
        [Token(Token = "0x6007A3C")]
        [Address(RVA = "0x2265D30", Offset = "0x2264730", VA = "0x182265D30", Slot = "8")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A3C token=0x6007A3C RVA=0x2265D30"); }
        [Token(Token = "0x6007A3D")]
        [Address(RVA = "0x2265E20", Offset = "0x2264820", VA = "0x182265E20", Slot = "9")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A3D token=0x6007A3D RVA=0x2265E20"); }
    }

    [Token(Token = "0x1400014F")]
    public override event Action Stopped
    {
        [Token(Token = "0x6007A3E")]
        [Address(RVA = "0x2265F10", Offset = "0x2264910", VA = "0x182265F10", Slot = "10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A3E token=0x6007A3E RVA=0x2265F10"); }
        [Token(Token = "0x6007A3F")]
        [Address(RVA = "0x2266000", Offset = "0x2264A00", VA = "0x182266000", Slot = "11")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A3F token=0x6007A3F RVA=0x2266000"); }
    }

    [Token(Token = "0x6007A36")]
    [Address(RVA = "0x22659B0", Offset = "0x22643B0", VA = "0x1822659B0", Slot = "5")]
    protected override void OnAwake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A36 token=0x6007A36 RVA=0x22659B0");
    }

    [Token(Token = "0x6007A37")]
    [Address(RVA = "0x1036810", Offset = "0x1035210", VA = "0x181036810")]
    private void PlayedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A37 token=0x6007A37 RVA=0x1036810");
    }

    [Token(Token = "0x6007A38")]
    [Address(RVA = "0x1609C00", Offset = "0x1608600", VA = "0x181609C00")]
    private void StoppedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A38 token=0x6007A38 RVA=0x1609C00");
    }

    [Token(Token = "0x6007A39")]
    [Address(RVA = "0x1D5E410", Offset = "0x1D5CE10", VA = "0x181D5E410")]
    private void StartPlayHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A39 token=0x6007A39 RVA=0x1D5E410");
    }

    [Token(Token = "0x6007A40")]
    [Address(RVA = "0x22660F0", Offset = "0x2264AF0", VA = "0x1822660F0", Slot = "14")]
    public override void Translate(Vector3 newPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A40 token=0x6007A40 RVA=0x22660F0");
    }

    [Token(Token = "0x6007A41")]
    [Address(RVA = "0xEBD8D0", Offset = "0xEBC2D0", VA = "0x180EBD8D0", Slot = "15")]
    public override void SetSpreadRange(Vector2 spreadRange)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A41 token=0x6007A41 RVA=0xEBD8D0");
    }

    [Token(Token = "0x6007A42")]
    [Address(RVA = "0x22661E0", Offset = "0x2264BE0", VA = "0x1822661E0", Slot = "16")]
    public override void UpdateSpread(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A42 token=0x6007A42 RVA=0x22661E0");
    }

    [Token(Token = "0x6007A43")]
    [Address(RVA = "0x2266230", Offset = "0x2264C30", VA = "0x182266230", Slot = "17")]
    public override void UpdateSpatialBlend(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A43 token=0x6007A43 RVA=0x2266230");
    }

    [Token(Token = "0x6007A44")]
    [Address(RVA = "0x2266260", Offset = "0x2264C60", VA = "0x182266260", Slot = "18")]
    public override void ScaleMaxDistance(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A44 token=0x6007A44 RVA=0x2266260");
    }

    [Token(Token = "0x6007A45")]
    [Address(RVA = "0x22662D0", Offset = "0x2264CD0", VA = "0x1822662D0", Slot = "19")]
    public override void FadeOut(float fadeOutSec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A45 token=0x6007A45 RVA=0x22662D0");
    }

    [Token(Token = "0x6007A46")]
    [Address(RVA = "0x22662F0", Offset = "0x2264CF0", VA = "0x1822662F0", Slot = "20")]
    public override void FadeIn(float fadeInSec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A46 token=0x6007A46 RVA=0x22662F0");
    }

    [Token(Token = "0x6007A47")]
    [Address(RVA = "0x2266310", Offset = "0x2264D10", VA = "0x182266310", Slot = "21")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A47 token=0x6007A47 RVA=0x2266310");
    }

    [Token(Token = "0x6007A48")]
    [Address(RVA = "0x22664F0", Offset = "0x2264EF0", VA = "0x1822664F0")]
    public AmbientPlayerSplineMappedEmitter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A48 token=0x6007A48 RVA=0x22664F0");
    }
}
