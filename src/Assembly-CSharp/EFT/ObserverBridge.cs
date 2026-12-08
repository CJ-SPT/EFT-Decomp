// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using EFT.Character;
using EFT.NextObservedPlayer;
using Il2CppDummyDll;
using RootMotion.FinalIK;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001738")]
public class ObserverBridge : IObserverToPlayerBridge
{
    [Token(Token = "0x4008AD5")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly IMovementContextAdapter MovementContextAdapter__BackingField;

    [Token(Token = "0x4008AD6")]
    [FieldOffset(Offset = "0x18")]
    private ObservedPlayerView _observedPlayer;

    [Token(Token = "0x170016E2")]
    public float SoundRadius
    {
        [Token(Token = "0x60097BC")]
        [Address(RVA = "0x2518090", Offset = "0x2516A90", VA = "0x182518090", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097BC token=0x60097BC RVA=0x2518090"); }
    }

    [Token(Token = "0x170016E3")]
    public IPlayer iPlayer
    {
        [Token(Token = "0x60097BD")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097BD token=0x60097BD RVA=0x765DD0"); }
    }

    [Token(Token = "0x170016E4")]
    public IAIData AIData
    {
        [Token(Token = "0x60097BF")]
        [Address(RVA = "0x2518120", Offset = "0x2516B20", VA = "0x182518120", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097BF token=0x60097BF RVA=0x2518120"); }
    }

    [Token(Token = "0x170016E5")]
    public bool IsZombie
    {
        [Token(Token = "0x60097C0")]
        [Address(RVA = "0x2518140", Offset = "0x2516B40", VA = "0x182518140", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097C0 token=0x60097C0 RVA=0x2518140"); }
    }

    [Token(Token = "0x170016E6")]
    public float BotSoundCoef
    {
        [Token(Token = "0x60097C1")]
        [Address(RVA = "0x25181C0", Offset = "0x2516BC0", VA = "0x1825181C0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097C1 token=0x60097C1 RVA=0x25181C0"); }
    }

    [Token(Token = "0x170016E7")]
    public float BushNoiseMultiplier
    {
        [Token(Token = "0x60097C2")]
        [Address(RVA = "0x2518200", Offset = "0x2516C00", VA = "0x182518200", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097C2 token=0x60097C2 RVA=0x2518200"); }
    }

    [Token(Token = "0x170016E8")]
    public Vector3 Velocity
    {
        [Token(Token = "0x60097C3")]
        [Address(RVA = "0x2518240", Offset = "0x2516C40", VA = "0x182518240", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097C3 token=0x60097C3 RVA=0x2518240"); }
    }

    [Token(Token = "0x170016E9")]
    public bool IsAI
    {
        [Token(Token = "0x60097C4")]
        [Address(RVA = "0x25182A0", Offset = "0x2516CA0", VA = "0x1825182A0", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097C4 token=0x60097C4 RVA=0x25182A0"); }
    }

    [Token(Token = "0x170016EA")]
    public string Nickname
    {
        [Token(Token = "0x60097C5")]
        [Address(RVA = "0x25182C0", Offset = "0x2516CC0", VA = "0x1825182C0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097C5 token=0x60097C5 RVA=0x25182C0"); }
    }

    [Token(Token = "0x170016EB")]
    public WeaponSoundPlayer WeaponSoundPlayer
    {
        [Token(Token = "0x60097C6")]
        [Address(RVA = "0x2518300", Offset = "0x2516D00", VA = "0x182518300", Slot = "21")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097C6 token=0x60097C6 RVA=0x2518300"); }
    }

    [Token(Token = "0x170016EC")]
    public ICharacterController CharacterController
    {
        [Token(Token = "0x60097C7")]
        [Address(RVA = "0x2518340", Offset = "0x2516D40", VA = "0x182518340", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097C7 token=0x60097C7 RVA=0x2518340"); }
    }

    [Token(Token = "0x170016ED")]
    public EPlayerState CurrentStataName
    {
        [Token(Token = "0x60097C8")]
        [Address(RVA = "0x2518360", Offset = "0x2516D60", VA = "0x182518360", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097C8 token=0x60097C8 RVA=0x2518360"); }
    }

    [Token(Token = "0x170016EE")]
    public float AverageRotationSpeed
    {
        [Token(Token = "0x60097C9")]
        [Address(RVA = "0x25183A0", Offset = "0x2516DA0", VA = "0x1825183A0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097C9 token=0x60097C9 RVA=0x25183A0"); }
    }

    [Token(Token = "0x170016EF")]
    public EPointOfView PointOfView
    {
        [Token(Token = "0x60097CB")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097CB token=0x60097CB RVA=0xB5B000"); }
    }

    [Token(Token = "0x170016F0")]
    public float CharacterSpeed
    {
        [Token(Token = "0x60097CC")]
        [Address(RVA = "0x25188A0", Offset = "0x25172A0", VA = "0x1825188A0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097CC token=0x60097CC RVA=0x25188A0"); }
    }

    [Token(Token = "0x170016F1")]
    public string ItemInHandTemplateID
    {
        [Token(Token = "0x60097CD")]
        [Address(RVA = "0x25188F0", Offset = "0x25172F0", VA = "0x1825188F0", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097CD token=0x60097CD RVA=0x25188F0"); }
    }

    [Token(Token = "0x170016F2")]
    public IMovementContextAdapter MovementContextAdapter
    {
        [Token(Token = "0x60097CE")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "18")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060097CE nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MovementContextAdapter__BackingField;
        }
    }

    [Token(Token = "0x170016F3")]
    public HitReaction HitReaction
    {
        [Token(Token = "0x60097D0")]
        [Address(RVA = "0x2517AD0", Offset = "0x25164D0", VA = "0x182517AD0", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097D0 token=0x60097D0 RVA=0x2517AD0"); }
    }

    [Token(Token = "0x170016F4")]
    private IEnumerable<ObservedPlayerArmorInfo> ObservedPlayerArmorInfo
    {
        [Token(Token = "0x60097D2")]
        [Address(RVA = "0x2518CE0", Offset = "0x25176E0", VA = "0x182518CE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097D2 token=0x60097D2 RVA=0x2518CE0"); }
    }

    [Token(Token = "0x60097BB")]
    [Address(RVA = "0x2518010", Offset = "0x2516A10", VA = "0x182518010", Slot = "13")]
    public bool HasBodyPartCollider(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097BB token=0x60097BB RVA=0x2518010");
    }

    [Token(Token = "0x60097BE")]
    [Address(RVA = "0x25180D0", Offset = "0x2516AD0", VA = "0x1825180D0", Slot = "25")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097BE token=0x60097BE RVA=0x25180D0");
    }

    [Token(Token = "0x60097CA")]
    [Address(RVA = "0x25183F0", Offset = "0x2516DF0", VA = "0x1825183F0", Slot = "22")]
    public PlayerHitInfo ApplyShot(
        DamageInfo damageInfo,
        EBodyPart bodyPartType,
        EBodyPartColliderType colliderType,
        EArmorPlateCollider armorPlateCollider,
        ShotId shotId
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097CA token=0x60097CA RVA=0x25183F0");
    }

    [Token(Token = "0x60097CF")]
    [Address(RVA = "0x2518AC0", Offset = "0x25174C0", VA = "0x182518AC0", Slot = "24")]
    public void ShotReactions(DamageInfo shot, EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097CF token=0x60097CF RVA=0x2518AC0");
    }

    [Token(Token = "0x60097D1")]
    [Address(RVA = "0x2518B70", Offset = "0x2517570", VA = "0x182518B70")]
    public ObserverBridge(ObservedPlayerView player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097D1 token=0x60097D1 RVA=0x2518B70");
    }
}
