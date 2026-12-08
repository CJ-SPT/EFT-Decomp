// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI.Health;

[Token(Token = "0x2003F89")]
public class HealthParametersPanel : UIElement
{
    [Token(Token = "0x40149A4")]
    private const float UPDATE_INTERVAL = 1f;

    [Token(Token = "0x40149A5")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private BuffableHealthParameterPanel _overallHealth;

    [Token(Token = "0x40149A6")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private HealthParameterPanel _poisoning;

    [Token(Token = "0x40149A7")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private HealthParameterPanel _radiation;

    [Token(Token = "0x40149A8")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private HealthParameterPanel _bloodPressure;

    [Token(Token = "0x40149A9")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private BuffableHealthParameterPanel _energy;

    [Token(Token = "0x40149AA")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private BuffableHealthParameterPanel _hydration;

    [Token(Token = "0x40149AB")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private BuffableHealthParameterPanel _temperature;

    [Token(Token = "0x40149AC")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private HealthParameterPanel _weight;

    [Token(Token = "0x40149AD")]
    [FieldOffset(Offset = "0xB0")]
    private IBaseHealthController _baseHealth;

    [Token(Token = "0x40149AE")]
    [FieldOffset(Offset = "0xB8")]
    [CanBeNull]
    private IHealthController _health;

    [Token(Token = "0x40149AF")]
    [FieldOffset(Offset = "0xC0")]
    private Inventory _inventory;

    [Token(Token = "0x40149B0")]
    [FieldOffset(Offset = "0xC8")]
    private SkillManager _skills;

    [Token(Token = "0x40149B1")]
    [FieldOffset(Offset = "0xD0")]
    private DateTime _lastUpdateTime;

    [Token(Token = "0x60183AF")]
    [Address(RVA = "0x18D8C60", Offset = "0x18D7660", VA = "0x1818D8C60")]
    public void Show(IBaseHealthController baseHealthController, Inventory inventory, SkillManager skills)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183AF token=0x60183AF RVA=0x18D8C60");
    }

    [Token(Token = "0x60183B0")]
    [Address(RVA = "0x18D9120", Offset = "0x18D7B20", VA = "0x1818D9120")]
    public void ShowSecondaryParameters(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183B0 token=0x60183B0 RVA=0x18D9120");
    }

    [Token(Token = "0x60183B1")]
    [Address(RVA = "0x18D96C0", Offset = "0x18D80C0", VA = "0x1818D96C0")]
    private void UpdateMainHealthAndStats()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183B1 token=0x60183B1 RVA=0x18D96C0");
    }

    [Token(Token = "0x60183B2")]
    [Address(RVA = "0x18DA110", Offset = "0x18D8B10", VA = "0x1818DA110")]
    private float GetEnergyRate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183B2 token=0x60183B2 RVA=0x18DA110");
    }

    [Token(Token = "0x60183B3")]
    [Address(RVA = "0x18DA1D0", Offset = "0x18D8BD0", VA = "0x1818DA1D0")]
    private float GetHydrationRate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183B3 token=0x60183B3 RVA=0x18DA1D0");
    }

    [Token(Token = "0x60183B4")]
    [Address(RVA = "0x18DA290", Offset = "0x18D8C90", VA = "0x1818DA290")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183B4 token=0x60183B4 RVA=0x18DA290");
    }

    [Token(Token = "0x60183B5")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public HealthParametersPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183B5 token=0x60183B5 RVA=0xBD6320");
    }

    [Token(Token = "0x60183B6")]
    [Address(RVA = "0x18DA3A0", Offset = "0x18D8DA0", VA = "0x1818DA3A0")]
    [CompilerGenerated]
    private void _003CShow_003Eg__WeightUpdateHandler_007C14_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183B6 token=0x60183B6 RVA=0x18DA3A0");
    }

    [Token(Token = "0x60183B7")]
    [Address(RVA = "0x18DA700", Offset = "0x18D9100", VA = "0x1818DA700")]
    [CompilerGenerated]
    private void _003CShow_003Eg__HealthEffectChangeHandler_007C14_1(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183B7 token=0x60183B7 RVA=0x18DA700");
    }

    [Token(Token = "0x60183B8")]
    [Address(RVA = "0x18DA760", Offset = "0x18D9160", VA = "0x1818DA760")]
    [CompilerGenerated]
    private void _003CShow_003Eb__14_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183B8 token=0x60183B8 RVA=0x18DA760");
    }

    [Token(Token = "0x60183B9")]
    [Address(RVA = "0x18DA810", Offset = "0x18D9210", VA = "0x1818DA810")]
    [CompilerGenerated]
    private void _003CShow_003Eb__14_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183B9 token=0x60183B9 RVA=0x18DA810");
    }
}
