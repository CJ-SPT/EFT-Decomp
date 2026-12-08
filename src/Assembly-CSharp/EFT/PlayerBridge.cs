// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using EFT.Character;
using Il2CppDummyDll;
using RootMotion.FinalIK;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001737")]
public class PlayerBridge : IObserverToPlayerBridge
{
    [Token(Token = "0x4008AD3")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly IMovementContextAdapter MovementContextAdapter__BackingField;

    [Token(Token = "0x4008AD4")]
    [FieldOffset(Offset = "0x18")]
    private Player _player;

    [Token(Token = "0x170016D0")]
    public IPlayer iPlayer
    {
        [Token(Token = "0x60097A4")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097A4 token=0x60097A4 RVA=0x765DD0"); }
    }

    [Token(Token = "0x170016D1")]
    public IAIData AIData
    {
        [Token(Token = "0x60097A5")]
        [Address(RVA = "0x2517610", Offset = "0x2516010", VA = "0x182517610", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097A5 token=0x60097A5 RVA=0x2517610"); }
    }

    [Token(Token = "0x170016D2")]
    public Vector3 Velocity
    {
        [Token(Token = "0x60097A6")]
        [Address(RVA = "0x2517630", Offset = "0x2516030", VA = "0x182517630", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097A6 token=0x60097A6 RVA=0x2517630"); }
    }

    [Token(Token = "0x170016D3")]
    public float AverageRotationSpeed
    {
        [Token(Token = "0x60097A7")]
        [Address(RVA = "0x25176B0", Offset = "0x25160B0", VA = "0x1825176B0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097A7 token=0x60097A7 RVA=0x25176B0"); }
    }

    [Token(Token = "0x170016D4")]
    public float SoundRadius
    {
        [Token(Token = "0x60097A8")]
        [Address(RVA = "0x25176F0", Offset = "0x25160F0", VA = "0x1825176F0", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097A8 token=0x60097A8 RVA=0x25176F0"); }
    }

    [Token(Token = "0x170016D5")]
    public float BotSoundCoef
    {
        [Token(Token = "0x60097A9")]
        [Address(RVA = "0x2517720", Offset = "0x2516120", VA = "0x182517720", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097A9 token=0x60097A9 RVA=0x2517720"); }
    }

    [Token(Token = "0x170016D6")]
    public float BushNoiseMultiplier
    {
        [Token(Token = "0x60097AA")]
        [Address(RVA = "0x2517770", Offset = "0x2516170", VA = "0x182517770", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097AA token=0x60097AA RVA=0x2517770"); }
    }

    [Token(Token = "0x170016D7")]
    public bool IsAI
    {
        [Token(Token = "0x60097AB")]
        [Address(RVA = "0x2517830", Offset = "0x2516230", VA = "0x182517830", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097AB token=0x60097AB RVA=0x2517830"); }
    }

    [Token(Token = "0x170016D8")]
    public bool IsZombie
    {
        [Token(Token = "0x60097AD")]
        [Address(RVA = "0x25178C0", Offset = "0x25162C0", VA = "0x1825178C0", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097AD token=0x60097AD RVA=0x25178C0"); }
    }

    [Token(Token = "0x170016D9")]
    public ICharacterController CharacterController
    {
        [Token(Token = "0x60097AE")]
        [Address(RVA = "0x2517940", Offset = "0x2516340", VA = "0x182517940", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097AE token=0x60097AE RVA=0x2517940"); }
    }

    [Token(Token = "0x170016DA")]
    public EPlayerState CurrentStataName
    {
        [Token(Token = "0x60097AF")]
        [Address(RVA = "0x2517960", Offset = "0x2516360", VA = "0x182517960", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097AF token=0x60097AF RVA=0x2517960"); }
    }

    [Token(Token = "0x170016DB")]
    public float CharacterSpeed
    {
        [Token(Token = "0x60097B1")]
        [Address(RVA = "0x25179F0", Offset = "0x25163F0", VA = "0x1825179F0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097B1 token=0x60097B1 RVA=0x25179F0"); }
    }

    [Token(Token = "0x170016DC")]
    public WeaponSoundPlayer WeaponSoundPlayer
    {
        [Token(Token = "0x60097B2")]
        [Address(RVA = "0x2517A30", Offset = "0x2516430", VA = "0x182517A30", Slot = "21")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097B2 token=0x60097B2 RVA=0x2517A30"); }
    }

    [Token(Token = "0x170016DD")]
    public HitReaction HitReaction
    {
        [Token(Token = "0x60097B3")]
        [Address(RVA = "0x2517AD0", Offset = "0x25164D0", VA = "0x182517AD0", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097B3 token=0x60097B3 RVA=0x2517AD0"); }
    }

    [Token(Token = "0x170016DE")]
    public IMovementContextAdapter MovementContextAdapter
    {
        [Token(Token = "0x60097B4")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "18")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060097B4 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MovementContextAdapter__BackingField;
        }
    }

    [Token(Token = "0x170016DF")]
    public EPointOfView PointOfView
    {
        [Token(Token = "0x60097B5")]
        [Address(RVA = "0x2517AF0", Offset = "0x25164F0", VA = "0x182517AF0", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097B5 token=0x60097B5 RVA=0x2517AF0"); }
    }

    [Token(Token = "0x170016E0")]
    public string ItemInHandTemplateID
    {
        [Token(Token = "0x60097B6")]
        [Address(RVA = "0x2517B20", Offset = "0x2516520", VA = "0x182517B20", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097B6 token=0x60097B6 RVA=0x2517B20"); }
    }

    [Token(Token = "0x170016E1")]
    public string Nickname
    {
        [Token(Token = "0x60097B7")]
        [Address(RVA = "0x2517CF0", Offset = "0x25166F0", VA = "0x182517CF0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097B7 token=0x60097B7 RVA=0x2517CF0"); }
    }

    [Token(Token = "0x60097AC")]
    [Address(RVA = "0x25178A0", Offset = "0x25162A0", VA = "0x1825178A0", Slot = "13")]
    public bool HasBodyPartCollider(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097AC token=0x60097AC RVA=0x25178A0");
    }

    [Token(Token = "0x60097B0")]
    [Address(RVA = "0x25179A0", Offset = "0x25163A0", VA = "0x1825179A0", Slot = "25")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097B0 token=0x60097B0 RVA=0x25179A0");
    }

    [Token(Token = "0x60097B8")]
    [Address(RVA = "0x2517D30", Offset = "0x2516730", VA = "0x182517D30", Slot = "24")]
    public void ShotReactions(DamageInfo shot, EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097B8 token=0x60097B8 RVA=0x2517D30");
    }

    [Token(Token = "0x60097B9")]
    [Address(RVA = "0x2517DF0", Offset = "0x25167F0", VA = "0x182517DF0", Slot = "22")]
    public PlayerHitInfo ApplyShot(
        DamageInfo damageInfo,
        EBodyPart bodyPartType,
        EBodyPartColliderType colliderType,
        EArmorPlateCollider armorPlateCollider,
        ShotId shotId
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097B9 token=0x60097B9 RVA=0x2517DF0");
    }

    [Token(Token = "0x60097BA")]
    [Address(RVA = "0x2517ED0", Offset = "0x25168D0", VA = "0x182517ED0")]
    public PlayerBridge(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097BA token=0x60097BA RVA=0x2517ED0");
    }
}
