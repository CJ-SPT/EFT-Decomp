// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.HealthSystem;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT;

[Token(Token = "0x20021BF")]
public class TestEffect : MonoBehaviour
{
    [Token(Token = "0x400C25C")]
    [FieldOffset(Offset = "0x0")]
    public static bool IsOfflineMode;

    [Token(Token = "0x400C25D")]
    [FieldOffset(Offset = "0x20")]
    public ActiveHealthController PlayerHealth;

    [Token(Token = "0x400C25E")]
    [FieldOffset(Offset = "0x28")]
    public Transform AreasParent;

    [Token(Token = "0x400C25F")]
    [FieldOffset(Offset = "0x30")]
    public Transform ButtonParent;

    [Token(Token = "0x400C260")]
    [FieldOffset(Offset = "0x38")]
    public Transform ShootArea;

    [Token(Token = "0x400C261")]
    [FieldOffset(Offset = "0x40")]
    public Transform BloodlossArea;

    [Token(Token = "0x400C262")]
    [FieldOffset(Offset = "0x48")]
    public Transform BreackPartArea;

    [Token(Token = "0x400C263")]
    [FieldOffset(Offset = "0x50")]
    public Transform ContusionArea;

    [Token(Token = "0x400C264")]
    [FieldOffset(Offset = "0x58")]
    public Transform ShootOnArmorArea;

    [Token(Token = "0x400C265")]
    [FieldOffset(Offset = "0x60")]
    public Transform SandInEyeArea;

    [Token(Token = "0x400C266")]
    [FieldOffset(Offset = "0x68")]
    public Transform DisorientArea;

    [Token(Token = "0x400C267")]
    [FieldOffset(Offset = "0x70")]
    public Transform StunArea;

    [Token(Token = "0x400C268")]
    [FieldOffset(Offset = "0x78")]
    public Transform FlashArea;

    [Token(Token = "0x400C269")]
    [FieldOffset(Offset = "0x80")]
    public Transform HydraTionArea;

    [Token(Token = "0x400C26A")]
    [FieldOffset(Offset = "0x88")]
    public Transform EnergyArea;

    [Token(Token = "0x400C26B")]
    [FieldOffset(Offset = "0x90")]
    public Transform HydrationSettings;

    [Token(Token = "0x400C26C")]
    [FieldOffset(Offset = "0x98")]
    public Transform EnergySettings;

    [Token(Token = "0x400C26D")]
    [FieldOffset(Offset = "0xA0")]
    public Transform ToxicationArea;

    [Token(Token = "0x400C26E")]
    [FieldOffset(Offset = "0xA8")]
    public Transform RadiationArea;

    [Token(Token = "0x400C26F")]
    [FieldOffset(Offset = "0xB0")]
    public Transform HealingArea;

    [Token(Token = "0x400C270")]
    [FieldOffset(Offset = "0xB8")]
    public Transform CureBreackPartArea;

    [Token(Token = "0x400C271")]
    [FieldOffset(Offset = "0xC0")]
    public GameObject _currentEffectsText;

    [Token(Token = "0x400C272")]
    [FieldOffset(Offset = "0xC8")]
    public GameObject _destroyebleEffectsText;

    [Token(Token = "0x400C273")]
    [FieldOffset(Offset = "0xD0")]
    public GameObject _innerEffectsText;

    [Token(Token = "0x400C274")]
    [FieldOffset(Offset = "0xD8")]
    public GameObject Hydration;

    [Token(Token = "0x400C275")]
    [FieldOffset(Offset = "0xE0")]
    public GameObject Energy;

    [Token(Token = "0x400C276")]
    [FieldOffset(Offset = "0xE8")]
    public GameObject Head;

    [Token(Token = "0x400C277")]
    [FieldOffset(Offset = "0xF0")]
    public GameObject Breast;

    [Token(Token = "0x400C278")]
    [FieldOffset(Offset = "0xF8")]
    public GameObject Stomatch;

    [Token(Token = "0x400C279")]
    [FieldOffset(Offset = "0x100")]
    public GameObject RightHand;

    [Token(Token = "0x400C27A")]
    [FieldOffset(Offset = "0x108")]
    public GameObject LeftHand;

    [Token(Token = "0x400C27B")]
    [FieldOffset(Offset = "0x110")]
    public GameObject RightLeg;

    [Token(Token = "0x400C27C")]
    [FieldOffset(Offset = "0x118")]
    public GameObject LeftLeg;

    [Token(Token = "0x400C27D")]
    [FieldOffset(Offset = "0x120")]
    public GameObject UseSpeed;

    [Token(Token = "0x400C27E")]
    [FieldOffset(Offset = "0x128")]
    public GameObject LootSpeed;

    [Token(Token = "0x400C27F")]
    [FieldOffset(Offset = "0x130")]
    public GameObject Precision;

    [Token(Token = "0x400C280")]
    [FieldOffset(Offset = "0x138")]
    public GameObject WeaponGetSpeed;

    [Token(Token = "0x400C281")]
    [FieldOffset(Offset = "0x140")]
    public GameObject ReloadSpeed;

    [Token(Token = "0x400C282")]
    [FieldOffset(Offset = "0x148")]
    public GameObject Sense;

    [Token(Token = "0x400C283")]
    [FieldOffset(Offset = "0x150")]
    public GameObject WalkSpeed;

    [Token(Token = "0x400C284")]
    [FieldOffset(Offset = "0x158")]
    public GameObject WorkingState;

    [Token(Token = "0x400C285")]
    [FieldOffset(Offset = "0x160")]
    public Slider _bloodlossHeadSlider;

    [Token(Token = "0x400C286")]
    [FieldOffset(Offset = "0x168")]
    public Slider _dehydrationSlider;

    [Token(Token = "0x400C287")]
    [FieldOffset(Offset = "0x170")]
    public Slider _exhaustionSlider;

    [Token(Token = "0x400C288")]
    [FieldOffset(Offset = "0x178")]
    public Slider _breackPartSlider;

    [Token(Token = "0x400C289")]
    [FieldOffset(Offset = "0x180")]
    [HideInInspector]
    public Dictionary<IHealthEffect, float> _bloodlossEffectsDict;

    [Token(Token = "0x400C28A")]
    [FieldOffset(Offset = "0x188")]
    [HideInInspector]
    public Dictionary<EBodyPart, Slider> _bodyPartSlidersDict;

    [Token(Token = "0x400C28B")]
    [FieldOffset(Offset = "0x190")]
    private Dictionary<EBodyPart, List<IHealthEffect>> _destroyebleEffects;

    [Token(Token = "0x600D9FA")]
    [Address(RVA = "0xBC86F0", Offset = "0xBC70F0", VA = "0x180BC86F0")]
    public float GetBloodlossValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9FA token=0x600D9FA RVA=0xBC86F0");
    }

    [Token(Token = "0x600D9FB")]
    [Address(RVA = "0xBC8720", Offset = "0xBC7120", VA = "0x180BC8720")]
    public float GetDehydrationValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9FB token=0x600D9FB RVA=0xBC8720");
    }

    [Token(Token = "0x600D9FC")]
    [Address(RVA = "0xBC8750", Offset = "0xBC7150", VA = "0x180BC8750")]
    public float GetExhausionValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9FC token=0x600D9FC RVA=0xBC8750");
    }

    [Token(Token = "0x600D9FD")]
    [Address(RVA = "0xBC8780", Offset = "0xBC7180", VA = "0x180BC8780")]
    public float GetBreackPartValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9FD token=0x600D9FD RVA=0xBC8780");
    }

    [Token(Token = "0x600D9FE")]
    [Address(RVA = "0xBC87B0", Offset = "0xBC71B0", VA = "0x180BC87B0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9FE token=0x600D9FE RVA=0xBC87B0");
    }

    [Token(Token = "0x600D9FF")]
    [Address(RVA = "0xBC88C0", Offset = "0xBC72C0", VA = "0x180BC88C0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9FF token=0x600D9FF RVA=0xBC88C0");
    }

    [Token(Token = "0x600DA00")]
    [Address(RVA = "0xBC8BA0", Offset = "0xBC75A0", VA = "0x180BC8BA0")]
    public void CloseAllButThis(Transform trans)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA00 token=0x600DA00 RVA=0xBC8BA0");
    }

    [Token(Token = "0x600DA01")]
    [Address(RVA = "0xBC90D0", Offset = "0xBC7AD0", VA = "0x180BC90D0")]
    public void Shoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA01 token=0x600DA01 RVA=0xBC90D0");
    }

    [Token(Token = "0x600DA02")]
    [Address(RVA = "0xBC99E0", Offset = "0xBC83E0", VA = "0x180BC99E0")]
    public void AddBloodloss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA02 token=0x600DA02 RVA=0xBC99E0");
    }

    [Token(Token = "0x600DA03")]
    [Address(RVA = "0xBC9D00", Offset = "0xBC8700", VA = "0x180BC9D00")]
    public void Fracture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA03 token=0x600DA03 RVA=0xBC9D00");
    }

    [Token(Token = "0x600DA04")]
    [Address(RVA = "0xBCA170", Offset = "0xBC8B70", VA = "0x180BCA170")]
    public void AddContusion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA04 token=0x600DA04 RVA=0xBCA170");
    }

    [Token(Token = "0x600DA05")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void PainOnOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA05 token=0x600DA05 RVA=0x6C2000");
    }

    [Token(Token = "0x600DA06")]
    [Address(RVA = "0xBCA2D0", Offset = "0xBC8CD0", VA = "0x180BCA2D0")]
    public void ShootOnArmor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA06 token=0x600DA06 RVA=0xBCA2D0");
    }

    [Token(Token = "0x600DA07")]
    [Address(RVA = "0xBCA400", Offset = "0xBC8E00", VA = "0x180BCA400")]
    public void SandInEye()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA07 token=0x600DA07 RVA=0xBCA400");
    }

    [Token(Token = "0x600DA08")]
    [Address(RVA = "0xBCA4E0", Offset = "0xBC8EE0", VA = "0x180BCA4E0")]
    public void Disorient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA08 token=0x600DA08 RVA=0xBCA4E0");
    }

    [Token(Token = "0x600DA09")]
    [Address(RVA = "0xBCA5C0", Offset = "0xBC8FC0", VA = "0x180BCA5C0")]
    public void Intoxication()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA09 token=0x600DA09 RVA=0xBCA5C0");
    }

    [Token(Token = "0x600DA0A")]
    [Address(RVA = "0xBCA640", Offset = "0xBC9040", VA = "0x180BCA640")]
    public void Radiation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA0A token=0x600DA0A RVA=0xBCA640");
    }

    [Token(Token = "0x600DA0B")]
    [Address(RVA = "0xBCA6C0", Offset = "0xBC90C0", VA = "0x180BCA6C0")]
    public void SetHydration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA0B token=0x600DA0B RVA=0xBCA6C0");
    }

    [Token(Token = "0x600DA0C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetEnergySettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA0C token=0x600DA0C RVA=0x6C2000");
    }

    [Token(Token = "0x600DA0D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void Healing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA0D token=0x600DA0D RVA=0x6C2000");
    }

    [Token(Token = "0x600DA0E")]
    [Address(RVA = "0xBCA750", Offset = "0xBC9150", VA = "0x180BCA750")]
    public void Load()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA0E token=0x600DA0E RVA=0xBCA750");
    }

    [Token(Token = "0x600DA0F")]
    [Address(RVA = "0xBCA8E0", Offset = "0xBC92E0", VA = "0x180BCA8E0")]
    private bool SetState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA0F token=0x600DA0F RVA=0xBCA8E0");
    }

    [Token(Token = "0x600DA10")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA10 token=0x600DA10 RVA=0x6C2000");
    }

    [Token(Token = "0x600DA11")]
    [Address(RVA = "0xBCACD0", Offset = "0xBC96D0", VA = "0x180BCACD0")]
    public TestEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA11 token=0x600DA11 RVA=0xBCACD0");
    }
}
