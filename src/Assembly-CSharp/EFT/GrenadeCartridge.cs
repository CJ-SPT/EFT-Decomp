// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001B81")]
public class GrenadeCartridge : Throwable
{
    [Token(Token = "0x2001B82")]
    public delegate void GrenadeCartridgeBlowUp(
        Player player,
        Ammo grenade,
        Item weapon,
        Vector3 position,
        GrenadeCartridge grenadeCartridge
    );

    [Token(Token = "0x400A014")]
    [FieldOffset(Offset = "0x80")]
    private Player _player;

    [Token(Token = "0x400A015")]
    [FieldOffset(Offset = "0x88")]
    private Ammo _grenadeAmmo;

    [Token(Token = "0x400A016")]
    [FieldOffset(Offset = "0x90")]
    private Item _weapon;

    [Token(Token = "0x400A017")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private GrenadeCartridgeBlowUp m_BlowUpEvent;

    [Token(Token = "0x400A018")]
    [FieldOffset(Offset = "0xA0")]
    private bool _canBlowUp;

    [Token(Token = "0x400A019")]
    [FieldOffset(Offset = "0xA8")]
    private WeaponSounds _soundsPrefab;

    [Token(Token = "0x400A01A")]
    private const float INITIAL_SPEED = 76f;

    [Token(Token = "0x17001AE1")]
    public override int Id
    {
        [Token(Token = "0x600B40F")]
        [Address(RVA = "0x85EEE0", Offset = "0x85D8E0", VA = "0x18085EEE0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B40F token=0x600B40F RVA=0x85EEE0"); }
    }

    [Token(Token = "0x17001AE2")]
    public override bool HasNetData
    {
        [Token(Token = "0x600B410")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "5")]
        get
        {
            // Reimplemented token=0x0600B410 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x140001DE")]
    public event GrenadeCartridgeBlowUp BlowUpEvent
    {
        [Token(Token = "0x600B40D")]
        [Address(RVA = "0x85ECE0", Offset = "0x85D6E0", VA = "0x18085ECE0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B40D token=0x600B40D RVA=0x85ECE0"); }
        [Token(Token = "0x600B40E")]
        [Address(RVA = "0x85EDE0", Offset = "0x85D7E0", VA = "0x18085EDE0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B40E token=0x600B40E RVA=0x85EDE0"); }
    }

    [Token(Token = "0x600B411")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B411 token=0x600B411 RVA=0x6C2000");
    }

    [Token(Token = "0x600B412")]
    [Address(RVA = "0x85EF50", Offset = "0x85D950", VA = "0x18085EF50")]
    public void Init(Player player, Ammo grenadeCartridgeAmmo, Item weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B412 token=0x600B412 RVA=0x85EF50");
    }

    [Token(Token = "0x600B413")]
    [Address(RVA = "0x85F5F0", Offset = "0x85DFF0", VA = "0x18085F5F0")]
    public void Launch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B413 token=0x600B413 RVA=0x85F5F0");
    }

    [Token(Token = "0x600B414")]
    [Address(RVA = "0x85F700", Offset = "0x85E100", VA = "0x18085F700")]
    private void BlowUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B414 token=0x600B414 RVA=0x85F700");
    }

    [Token(Token = "0x600B415")]
    [Address(RVA = "0x85FBF0", Offset = "0x85E5F0", VA = "0x18085FBF0")]
    private void OnCollisionEnter(Collision collision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B415 token=0x600B415 RVA=0x85FBF0");
    }

    [Token(Token = "0x600B416")]
    [Address(RVA = "0x85FCA0", Offset = "0x85E6A0", VA = "0x18085FCA0")]
    private new void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B416 token=0x600B416 RVA=0x85FCA0");
    }

    [Token(Token = "0x600B417")]
    [Address(RVA = "0x85FCD0", Offset = "0x85E6D0", VA = "0x18085FCD0")]
    public GrenadeCartridge()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B417 token=0x600B417 RVA=0x85FCD0");
    }
}
