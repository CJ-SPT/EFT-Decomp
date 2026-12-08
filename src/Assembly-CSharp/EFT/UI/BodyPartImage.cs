// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using EFT.HealthSystem;
using EFT.UI.Settings;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003700")]
public sealed class BodyPartImage : UIElement
{
    [Token(Token = "0x40119C6")]
    private const float BODY_PART_SATURATION = 0.5f;

    [Token(Token = "0x40119C7")]
    private const float HEALTH_CHANGE_THRESHOLD = 0.001f;

    [Token(Token = "0x40119C8")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _bodyPartImage;

    [Token(Token = "0x40119C9")]
    [FieldOffset(Offset = "0x78")]
    private IHealthController _healthController;

    [Token(Token = "0x40119CA")]
    [FieldOffset(Offset = "0x80")]
    private EBodyPart _bodyPart;

    [Token(Token = "0x40119CB")]
    [FieldOffset(Offset = "0x84")]
    private float _healthPercent;

    [Token(Token = "0x40119CC")]
    [FieldOffset(Offset = "0x88")]
    private bool _isBroken;

    [Token(Token = "0x40119CD")]
    [FieldOffset(Offset = "0x8C")]
    private EHealthColorScheme _colorScheme;

    [Token(Token = "0x601511E")]
    [Address(RVA = "0x1465540", Offset = "0x1463F40", VA = "0x181465540")]
    public void Show(IHealthController healthController, EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601511E token=0x601511E RVA=0x1465540");
    }

    [Token(Token = "0x601511F")]
    [Address(RVA = "0x14658B0", Offset = "0x14642B0", VA = "0x1814658B0")]
    public void SetPollingEnabled(bool pollingEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601511F token=0x601511F RVA=0x14658B0");
    }

    [Token(Token = "0x6015120")]
    [Address(RVA = "0x14658F0", Offset = "0x14642F0", VA = "0x1814658F0")]
    private void OnHealthChanged(EBodyPart bodyPart, float diff, DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015120 token=0x6015120 RVA=0x14658F0");
    }

    [Token(Token = "0x6015121")]
    [Address(RVA = "0x14658F0", Offset = "0x14642F0", VA = "0x1814658F0")]
    private void OnBodyPartDestroyed(EBodyPart bodyPart, EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015121 token=0x6015121 RVA=0x14658F0");
    }

    [Token(Token = "0x6015122")]
    [Address(RVA = "0x14658F0", Offset = "0x14642F0", VA = "0x1814658F0")]
    private void OnBodyPartRestored(EBodyPart bodyPart, ValueStruct valueStruct)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015122 token=0x6015122 RVA=0x14658F0");
    }

    [Token(Token = "0x6015123")]
    [Address(RVA = "0x1465910", Offset = "0x1464310", VA = "0x181465910")]
    private void UpdateVisual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015123 token=0x6015123 RVA=0x1465910");
    }

    [Token(Token = "0x6015124")]
    [Address(RVA = "0x1465920", Offset = "0x1464320", VA = "0x181465920")]
    private void ApplyColor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015124 token=0x6015124 RVA=0x1465920");
    }

    [Token(Token = "0x6015125")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public BodyPartImage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015125 token=0x6015125 RVA=0xBD6320");
    }

    [Token(Token = "0x6015126")]
    [Address(RVA = "0x1465B00", Offset = "0x1464500", VA = "0x181465B00")]
    [CompilerGenerated]
    private void _003CShow_003Eb__8_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015126 token=0x6015126 RVA=0x1465B00");
    }
}
