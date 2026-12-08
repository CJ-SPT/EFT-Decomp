// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001B24")]
public struct MovementInfoPacket
{
    [Token(Token = "0x4009E1A")]
    private const int MAX_PLAYER_STATE_VALUE = 31;

    [Token(Token = "0x4009E1B")]
    private const int MAX_ANIMATOR_STATE_INDEX_VALUE = 70;

    [Token(Token = "0x4009E1C")]
    private const int MAX_MOVEMENT_DIR_VALUE = 8;

    [Token(Token = "0x4009E1D")]
    private const float LOW_POSITION_DELTA_LIMIT = 6f;

    [Token(Token = "0x4009E1E")]
    public const float USUAL_POSITION_X_RESOLUTION = 2f / 1024f;

    [Token(Token = "0x4009E1F")]
    public const float USUAL_POSITION_Y_RESOLUTION = 1f / 1024f;

    [Token(Token = "0x4009E20")]
    public const float USUAL_POSITION_Z_RESOLUTION = 2f / 1024f;

    [Token(Token = "0x4009E21")]
    public const float PRECISE_POSITION_RESOLUTION_MULTIPLIER = 0.1f;

    [Token(Token = "0x4009E22")]
    public const float MOVEMENT_DIRECTION_RESOLUTION = 1f / 64f;

    [Token(Token = "0x4009E23")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Vector3Quantizer USUAL_DELTA_POSITION_QUANTIZER;

    [Token(Token = "0x4009E24")]
    [FieldOffset(Offset = "0x8")]
    private static readonly Vector3Quantizer PRECISE_DELTA_POSITION_QUANTIZER;

    [Token(Token = "0x4009E25")]
    [FieldOffset(Offset = "0x10")]
    private static readonly Vector3Quantizer PRECISE_NORMAL_QUANTIZER;

    [Token(Token = "0x4009E26")]
    private const float POSITION_CHANCHED_SQR = 1f / 1048576f;

    [Token(Token = "0x4009E27")]
    private const int DISCRETE_DIRECTION_MAX_VALUE = 8;

    [Token(Token = "0x4009E28")]
    [FieldOffset(Offset = "0x18")]
    private static readonly Vector2Quantizer ROTATION_QUANTIZER;

    [Token(Token = "0x4009E29")]
    [FieldOffset(Offset = "0x20")]
    private static readonly LimitedFloatSerializationSettings _poseLevelSettings;

    [Token(Token = "0x4009E2A")]
    [FieldOffset(Offset = "0x30")]
    private static readonly LimitedFloatSerializationSettings _speedSettings;

    [Token(Token = "0x4009E2B")]
    [FieldOffset(Offset = "0x40")]
    private static readonly LimitedFloatSerializationSettings _tiltSettings;

    [Token(Token = "0x4009E2C")]
    [FieldOffset(Offset = "0x50")]
    public static Vector2Quantizer MOVEMENT_DIRECTION_QUANTIZER;

    [Token(Token = "0x4009E2D")]
    [FieldOffset(Offset = "0x0")]
    public bool SyncPositionApplied;

    [Token(Token = "0x4009E2E")]
    [FieldOffset(Offset = "0x1")]
    public EPlayerState EPlayerState;

    [Token(Token = "0x4009E2F")]
    [FieldOffset(Offset = "0x4")]
    public int AnimatorStateIndex;

    [Token(Token = "0x4009E30")]
    [FieldOffset(Offset = "0x8")]
    public int DiscreteDirection;

    [Token(Token = "0x4009E31")]
    [FieldOffset(Offset = "0xC")]
    public float PoseLevel;

    [Token(Token = "0x4009E32")]
    [FieldOffset(Offset = "0x10")]
    public float CharacterMovementSpeed;

    [Token(Token = "0x4009E33")]
    [FieldOffset(Offset = "0x14")]
    public float Tilt;

    [Token(Token = "0x4009E34")]
    [FieldOffset(Offset = "0x18")]
    public int Step;

    [Token(Token = "0x4009E35")]
    [FieldOffset(Offset = "0x1C")]
    public int BlindFire;

    [Token(Token = "0x4009E36")]
    [FieldOffset(Offset = "0x20")]
    public bool SoftSurface;

    [Token(Token = "0x4009E37")]
    [FieldOffset(Offset = "0x21")]
    public bool LeftStance;

    [Token(Token = "0x4009E38")]
    [FieldOffset(Offset = "0x22")]
    public bool IsInPronePose;

    [Token(Token = "0x4009E39")]
    [FieldOffset(Offset = "0x23")]
    public PhysicalBase.StaminaStruct Stamina;

    [Token(Token = "0x4009E3A")]
    [FieldOffset(Offset = "0x28")]
    public InteractWithDoorPacket InteractWithDoorPacket;

    [Token(Token = "0x4009E3B")]
    [FieldOffset(Offset = "0x48")]
    public InteractWithBtrPacket InteractWithBtrPacket;

    [Token(Token = "0x4009E3C")]
    [FieldOffset(Offset = "0x54")]
    public InteractWithTripwirePacket InteractWithTripwirePacket;

    [Token(Token = "0x4009E3D")]
    [FieldOffset(Offset = "0x60")]
    public InteractWithTransitPacket InteractWithTransitPacket;

    [Token(Token = "0x4009E3E")]
    [FieldOffset(Offset = "0x78")]
    public InteractWithEventObjectPacket InteractWithEventObjectPacket;

    [Token(Token = "0x4009E3F")]
    [FieldOffset(Offset = "0x88")]
    public LootInteractionPacket LootInteractionPacket;

    [Token(Token = "0x4009E40")]
    [FieldOffset(Offset = "0xA0")]
    public StationaryWeaponPacket StationaryWeaponPacket;

    [Token(Token = "0x4009E41")]
    [FieldOffset(Offset = "0xB8")]
    public PlantItemPacket PlantItemPacket;

    [Token(Token = "0x4009E42")]
    [FieldOffset(Offset = "0xD0")]
    public Vector3 HeadRotation;

    [Token(Token = "0x4009E43")]
    [FieldOffset(Offset = "0xDC")]
    public bool IsGrounded;

    [Token(Token = "0x4009E44")]
    [FieldOffset(Offset = "0xE0")]
    public Vector3 WeaponPosition;

    [Token(Token = "0x4009E45")]
    [FieldOffset(Offset = "0xEC")]
    public Vector3 WeaponRotation;

    [Token(Token = "0x4009E46")]
    [FieldOffset(Offset = "0xF8")]
    public Vector3 SurfaceNormal;

    [Token(Token = "0x4009E47")]
    [FieldOffset(Offset = "0x104")]
    public Vector3 PlayerSurfaceUpAlignNormal;

    [Token(Token = "0x4009E48")]
    [FieldOffset(Offset = "0x110")]
    public bool FullPositionSync;

    [Token(Token = "0x4009E49")]
    [FieldOffset(Offset = "0x114")]
    public VaultingPacket VaultingPacket;

    [Token(Token = "0x4009E4A")]
    [FieldOffset(Offset = "0x13C")]
    public InteractionPacket InteractionPacket;

    [Token(Token = "0x4009E4B")]
    [FieldOffset(Offset = "0x13F")]
    public InventoryInteractionPacket InventoryInteractionPacket;

    [Token(Token = "0x4009E4C")]
    [FieldOffset(Offset = "0x144")]
    public MountingPacket MountingPacket;

    [Token(Token = "0x4009E4D")]
    [FieldOffset(Offset = "0x160")]
    public LeftHandPacket LeftHandPacket;

    [Token(Token = "0x17001ABB")]
    public static Vector3Quantizer USUAL_POSITION_QUANTIZER
    {
        [Token(Token = "0x600B1F2")]
        [Address(RVA = "0x825640", Offset = "0x824040", VA = "0x180825640")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1F2 token=0x600B1F2 RVA=0x825640"); }
    }

    [Token(Token = "0x17001ABC")]
    public static Vector3Quantizer PRECISE_POSITION_QUANTIZER
    {
        [Token(Token = "0x600B1F3")]
        [Address(RVA = "0x825680", Offset = "0x824080", VA = "0x180825680")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1F3 token=0x600B1F3 RVA=0x825680"); }
    }

    [Token(Token = "0x17001ABD")]
    public bool HasImportantData
    {
        [Token(Token = "0x600B1F4")]
        [Address(RVA = "0x8256C0", Offset = "0x8240C0", VA = "0x1808256C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1F4 token=0x600B1F4 RVA=0x8256C0"); }
    }

    [Token(Token = "0x600B1F5")]
    [Address(RVA = "0x825730", Offset = "0x824130", VA = "0x180825730")]
    public void ClearCommandRelatedData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1F5 token=0x600B1F5 RVA=0x825730");
    }

    [Token(Token = "0x600B1F6")]
    [Address(RVA = "0x825790", Offset = "0x824190", VA = "0x180825790", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1F6 token=0x600B1F6 RVA=0x825790");
    }

    [Token(Token = "0x600B1F7")]
    [Address(RVA = "0x8259A0", Offset = "0x8243A0", VA = "0x1808259A0")]
    public MovementInfoPacket(
        EPlayerState ePlayerState,
        int animatorStateIndex,
        float poseLevel,
        float characterMovementSpeed,
        float tilt,
        int step,
        int blindFire,
        InteractWithDoorPacket interactWithDoorPacket,
        InteractWithBtrPacket interactWithBtrPacket,
        InteractWithTripwirePacket interactWithTripwirePacket,
        InteractWithTransitPacket interactWithTransitPacket,
        InteractWithEventObjectPacket interactWithEventObjectPacket,
        LootInteractionPacket lootInteractionPacket,
        StationaryWeaponPacket stationaryWeaponPacket,
        PlantItemPacket plantItemPacket,
        bool softSurface,
        bool leftStance,
        Vector3 headRotation,
        PhysicalBase.StaminaStruct stamina,
        bool syncPositionApplied,
        int discreteMovementDirection,
        bool isGrounded,
        Vector3 weaponPosition,
        Vector3 weaponRotation,
        Vector3 surfaceNormal,
        Vector3 playerSurfaceUpAlignNormal,
        bool autoVaultingSettingEnable,
        VaultingPacket vaultingPacket,
        InteractionPacket interactionPacket,
        InventoryInteractionPacket inventoryInteractionPacket,
        MountingPacket mountingPacket,
        LeftHandPacket leftHandPacket
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1F7 token=0x600B1F7 RVA=0x8259A0");
    }

    [Token(Token = "0x600B1F8")]
    [Address(RVA = "0x825E50", Offset = "0x824850", VA = "0x180825E50")]
    public static void SerializeDiffUsing(
        IBitWriterStream writer,
        ref MovementInfoPacket current,
        MovementInfoPacket prevFrame,
        bool isExtraPrecisionMovement = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1F8 token=0x600B1F8 RVA=0x825E50");
    }

    [Token(Token = "0x600B1F9")]
    [Address(RVA = "0x827410", Offset = "0x825E10", VA = "0x180827410")]
    private static void SerializeVaultingInfo(IBitWriterStream writer, ref MovementInfoPacket current)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1F9 token=0x600B1F9 RVA=0x827410");
    }

    [Token(Token = "0x600B1FA")]
    [Address(RVA = "0x827490", Offset = "0x825E90", VA = "0x180827490")]
    private static void SerializeInteractionInfo(IBitWriterStream writer, ref MovementInfoPacket current)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1FA token=0x600B1FA RVA=0x827490");
    }

    [Token(Token = "0x600B1FB")]
    [Address(RVA = "0x827570", Offset = "0x825F70", VA = "0x180827570")]
    private static void SerializeInventoryInteractionInfo(IBitWriterStream writer, ref MovementInfoPacket current)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1FB token=0x600B1FB RVA=0x827570");
    }

    [Token(Token = "0x600B1FC")]
    [Address(RVA = "0x827640", Offset = "0x826040", VA = "0x180827640")]
    private static void SerializeMountingInfo(IBitWriterStream writer, ref MovementInfoPacket current)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1FC token=0x600B1FC RVA=0x827640");
    }

    [Token(Token = "0x600B1FD")]
    [Address(RVA = "0x8276C0", Offset = "0x8260C0", VA = "0x1808276C0")]
    private static void SerializeLeftHandInfo(IBitWriterStream writer, ref MovementInfoPacket current)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1FD token=0x600B1FD RVA=0x8276C0");
    }

    [Token(Token = "0x600B1FE")]
    [Address(RVA = "0x8277B0", Offset = "0x8261B0", VA = "0x1808277B0")]
    private static void SerializeRotation(IBitWriterStream writer, Vector2 currentRotation, Vector2 prevFrameRotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1FE token=0x600B1FE RVA=0x8277B0");
    }

    [Token(Token = "0x600B1FF")]
    [Address(RVA = "0x8278F0", Offset = "0x8262F0", VA = "0x1808278F0")]
    private static Vector2 DeserializeRotation(IBitReaderStream reader, Vector2 prevFrameRotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1FF token=0x600B1FF RVA=0x8278F0");
    }

    [Token(Token = "0x600B200")]
    [Address(RVA = "0x8279C0", Offset = "0x8263C0", VA = "0x1808279C0")]
    private static Vector3 SerializePosition(
        IBitWriterStream writer,
        Vector3 currentPosition,
        Vector3 prevFramePosition,
        bool isExtraPrecisionMovement,
        bool forceSyncPosition
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B200 token=0x600B200 RVA=0x8279C0");
    }

    [Token(Token = "0x600B201")]
    [Address(RVA = "0x827CE0", Offset = "0x8266E0", VA = "0x180827CE0")]
    private static Vector3 DeserializePosition(IBitReaderStream reader, Vector3 prevPosition, bool isExtraPrecisionMovement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B201 token=0x600B201 RVA=0x827CE0");
    }

    [Token(Token = "0x600B202")]
    [Address(RVA = "0x827EC0", Offset = "0x8268C0", VA = "0x180827EC0")]
    public static void DeserializeDiffUsing(
        IBitReaderStream reader,
        ref MovementInfoPacket movementInfoPacket,
        MovementInfoPacket prevFrame,
        bool isExtraPrecisionMovement = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B202 token=0x600B202 RVA=0x827EC0");
    }

    [Token(Token = "0x600B203")]
    [Address(RVA = "0x828CC0", Offset = "0x8276C0", VA = "0x180828CC0")]
    static MovementInfoPacket()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B203 token=0x600B203 RVA=0x828CC0");
    }
}
