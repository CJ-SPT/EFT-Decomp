// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.SynchronizableObjects;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20017E3")]
public static class InGameBundles
{
    [Token(Token = "0x4008F04")]
    public const string DEFAULT_BALLISTIC_COLLIDER = "assets/content/commonprefabs/defaultballisticcollider.bundle";

    [Token(Token = "0x4008F05")]
    public const string EFFECTS_BUNDLE_NAME = "assets/systems/effects/particlesystems/effects.bundle";

    [Token(Token = "0x4008F06")]
    public const string PLAYER_SPRING_BUNDLE_NAME = "assets/commonassets/player/playerspring.bundle";

    [Token(Token = "0x4008F07")]
    public const string PLAYER_SIMPLE_BUNDLE_NAME = "assets/content/commonprefabs/playersimple.bundle";

    [Token(Token = "0x4008F08")]
    public const string ZOMBIE_SIMPLE_BUNDLE_NAME = "assets/content/commonprefabs/playerzombie_simple.bundle";

    [Token(Token = "0x4008F09")]
    [FieldOffset(Offset = "0x0")]
    private static readonly ResourceKey _PLAYER_BUNDLE_NAME;

    [Token(Token = "0x4008F0A")]
    [FieldOffset(Offset = "0x8")]
    private static readonly ResourceKey AIRDROP_BUNDLE_NAME;

    [Token(Token = "0x4008F0B")]
    [FieldOffset(Offset = "0x10")]
    private static readonly ResourceKey AIRPLANE_BUNDLE_NAME;

    [Token(Token = "0x4008F0C")]
    [FieldOffset(Offset = "0x18")]
    private static readonly ResourceKey TRIPWIRE_BUNDLE_NAME;

    [Token(Token = "0x4008F0D")]
    [FieldOffset(Offset = "0x20")]
    private static readonly ResourceKey _ZOMBIE_BUNDLE_NAME;

    [Token(Token = "0x4008F0E")]
    [FieldOffset(Offset = "0x28")]
    public static Dictionary<SynchronizableObjectType, ResourceKey> SynchronizableObjectPath;

    [Token(Token = "0x4008F0F")]
    [FieldOffset(Offset = "0x30")]
    public static readonly ResourceKey PLAYER_SPIRIT_RESOURCE_KEY;

    [Token(Token = "0x4008F10")]
    [FieldOffset(Offset = "0x38")]
    public static readonly ResourceKey ZOMBIE_SPIRIT_RESOURCE_KEY;

    [Token(Token = "0x4008F11")]
    public const string PlayerAnimControllerBundle =
        "assets/content/characters/controllers/animationcontrollers/playeranimcontroller.bundle";

    [Token(Token = "0x4008F12")]
    public const string BaseBotAnimControllerBundle =
        "assets/content/characters/controllers/animationcontrollers/basebotanimcontroller.bundle";

    [Token(Token = "0x4008F13")]
    public const string TagillaBotAnimControllerBundle =
        "assets/content/characters/controllers/animationcontrollers/tagillabotanimcontroller.bundle";

    [Token(Token = "0x4008F14")]
    public const string BoarBotAnimControllerBundle =
        "assets/content/characters/controllers/animationcontrollers/boarbotanimcontroller.bundle";

    [Token(Token = "0x4008F15")]
    public const string PlayerFastControllerBundle =
        "assets/content/characters/controllers/animationcontrollers/playeranimcontroller.animatorcontrollerdata.bundle";

    [Token(Token = "0x4008F16")]
    public const string PlayerRootMotionBundle = "assets/content/characters/rootmotiontable/playerrootmotiontable.bundle";

    [Token(Token = "0x4008F17")]
    public const string TagillaBotFastControllersBundle =
        "assets/content/characters/controllers/animationcontrollers/tagillabotanimcontroller.animatorcontrollerdata.bundle";

    [Token(Token = "0x4008F18")]
    public const string TagillaRootMotionBundle = "assets/content/characters/rootmotiontable/tagillabotrootmotiontable.bundle";

    [Token(Token = "0x4008F19")]
    public const string BoarBotFastControllersBundle =
        "assets/content/characters/controllers/animationcontrollers/boarbotanimcontroller.animatorcontrollerdata.bundle";

    [Token(Token = "0x4008F1A")]
    public const string BoarRootMotionBundle = "assets/content/characters/rootmotiontable/boarbotrootmotiontable.bundle";

    [Token(Token = "0x4008F1B")]
    public const string BaseBotFastControllersBundle =
        "assets/content/characters/controllers/animationcontrollers/basebotanimcontroller.animatorcontrollerdata.bundle";

    [Token(Token = "0x4008F1C")]
    public const string BaseBotRootMotionBundle = "assets/content/characters/rootmotiontable/basebotrootmotiontable.bundle";

    [Token(Token = "0x4008F1D")]
    public const string ControllersBundle = "assets/content/characters/controllers/player_anim_controller.bundle";

    [Token(Token = "0x4008F1E")]
    public const string CivilianRootMotionBundle = "assets/content/characters/rootmotiontable/civilianrootmotiontable.bundle";

    [Token(Token = "0x4008F1F")]
    public const string CharacterAnimationsBundle = "assets/content/characters/animations/character_animations.bundle";

    [Token(Token = "0x4008F20")]
    public const string SimpleCharacterAnimationsBundle = "assets/content/characters/animations/simple_character_animations.bundle";

    [Token(Token = "0x4008F21")]
    public const string SpiritCharacterAnimationsBundle = "assets/content/characters/animations/spirit_character_animations.bundle";

    [Token(Token = "0x4008F22")]
    public const string WeaponAnimationsBundle = "/client_assets.bundle";

    [Token(Token = "0x4008F23")]
    public const string SimpleWeaponAnimationsBundle = "assets/content/weapons/animations/simple_animations.bundle";

    [Token(Token = "0x4008F24")]
    public const string SpiritWeaponAnimationsBundle = "assets/content/weapons/animations/spirit_animations.bundle";

    [Token(Token = "0x4008F25")]
    public const string ZombieSimpleControllersBundle =
        "assets/content/characters/controllers/zombies/zombie_anim_controller_clean_simple.generated.bundle";

    [Token(Token = "0x4008F26")]
    public const string ZombieSpiritControllersBundle =
        "assets/content/characters/controllers/zombies/zombie_anim_controller_clean_spirit.generated.bundle";

    [Token(Token = "0x4008F27")]
    public const string ZombieControllersBundle = "assets/content/characters/controllers/zombies/zombie_anim_controller_clean.bundle";

    [Token(Token = "0x4008F28")]
    public const string ZombieRootMotionBundle = "assets/content/characters/rootmotiontable/zombierootmotiontable.bundle";

    [Token(Token = "0x4008F29")]
    public const string ZombieFastControllersBundle =
        "assets/content/characters/controllers/zombies/zombie_anim_controller_clean.animatorcontrollerdata.bundle";

    [Token(Token = "0x4008F2A")]
    public const string CivilianFastControllersBundle =
        "assets/content/characters/controllers/civilian_anim_controller.animatorcontrollerdata.bundle";

    [Token(Token = "0x4008F2B")]
    public const string CivilianControllerBundle =
        "assets/content/characters/controllers/civilian_anim_controller/civilian_anim_controller.bundle";

    [Token(Token = "0x4008F2C")]
    [FieldOffset(Offset = "0x40")]
    private static readonly ResourceKey CLIENT_PLAYER_ANIMATOR_CONTROLLER;

    [Token(Token = "0x4008F2D")]
    [FieldOffset(Offset = "0x48")]
    private static readonly ResourceKey CLIENT_BASE_BOT_ANIMATOR_CONTROLLER;

    [Token(Token = "0x4008F2E")]
    [FieldOffset(Offset = "0x50")]
    public static readonly ResourceKey BASE_BOT_ANIMATOR_CONTROLLER_SPIRIT;

    [Token(Token = "0x4008F2F")]
    [FieldOffset(Offset = "0x58")]
    private static readonly ResourceKey CLIENT_TAGILLA_BOT_ANIMATOR_CONTROLLER;

    [Token(Token = "0x4008F30")]
    [FieldOffset(Offset = "0x60")]
    private static readonly ResourceKey CLIENT_BOAR_BOT_ANIMATOR_CONTROLLER;

    [Token(Token = "0x4008F31")]
    [FieldOffset(Offset = "0x68")]
    public static readonly ResourceKey PLAYER_FAST_ANIMATOR_CONTROLLER;

    [Token(Token = "0x4008F32")]
    [FieldOffset(Offset = "0x70")]
    public static readonly ResourceKey PLAYER_ROOTMOTION_TABLE;

    [Token(Token = "0x4008F33")]
    [FieldOffset(Offset = "0x78")]
    private static readonly ResourceKey _ZOMBIE_DEFAULT_ANIMATOR_CONTROLLER;

    [Token(Token = "0x4008F34")]
    [FieldOffset(Offset = "0x80")]
    private static readonly ResourceKey _CIVILLIAN_ANIMATOR_CONTROLLER;

    [Token(Token = "0x4008F35")]
    [FieldOffset(Offset = "0x88")]
    public static readonly ResourceKey TAGILLA_BOT_FAST_ANIMATOR_CONTROLLER;

    [Token(Token = "0x4008F36")]
    [FieldOffset(Offset = "0x90")]
    public static readonly ResourceKey BOAR_BOT_FAST_ANIMATOR_CONTROLLER;

    [Token(Token = "0x4008F37")]
    [FieldOffset(Offset = "0x98")]
    public static readonly ResourceKey BASE_BOT_FAST_ANIMATOR_CONTROLLER;

    [Token(Token = "0x4008F38")]
    [FieldOffset(Offset = "0xA0")]
    public static readonly ResourceKey TAGILLA_BOT_ROOTMOTION_TABLE;

    [Token(Token = "0x4008F39")]
    [FieldOffset(Offset = "0xA8")]
    public static readonly ResourceKey BOAR_BOT_ROOTMOTION_TABLE;

    [Token(Token = "0x4008F3A")]
    [FieldOffset(Offset = "0xB0")]
    public static readonly ResourceKey BASE_BOT_ROOTMOTION_TABLE;

    [Token(Token = "0x4008F3B")]
    [FieldOffset(Offset = "0xB8")]
    public static readonly ResourceKey TAGILLA_BOT_ANIMATOR_CONTROLLER_SPIRIT;

    [Token(Token = "0x4008F3C")]
    [FieldOffset(Offset = "0xC0")]
    public static readonly ResourceKey BOAR_BOT_ANIMATOR_CONTROLLER_SPIRIT;

    [Token(Token = "0x4008F3D")]
    [FieldOffset(Offset = "0xC8")]
    public static readonly ResourceKey ZOMBIE_FAST_ANIMATOR_CONTROLLER;

    [Token(Token = "0x4008F3E")]
    [FieldOffset(Offset = "0xD0")]
    public static readonly ResourceKey CIVILIAN_FAST_ANIMATOR_CONTROLLER;

    [Token(Token = "0x4008F3F")]
    [FieldOffset(Offset = "0xD8")]
    public static readonly ResourceKey PLAYER_DEFAULT_ANIMATOR_CONTROLLER_SPIRIT;

    [Token(Token = "0x4008F40")]
    [FieldOffset(Offset = "0xE0")]
    public static readonly ResourceKey ZOMBIE_ANIMATOR_CONTROLLER_SPIRIT;

    [Token(Token = "0x4008F41")]
    [FieldOffset(Offset = "0xE8")]
    public static readonly ResourceKey PLAYER_ANIMATION_CLIPS_KEEPER;

    [Token(Token = "0x4008F42")]
    [FieldOffset(Offset = "0xF0")]
    public static readonly ResourceKey ZOMBIE_ANIMATION_CLIPS_KEEPER;

    [Token(Token = "0x4008F43")]
    [FieldOffset(Offset = "0xF8")]
    public static readonly ResourceKey CIVILIAN_ROOTMOTION_TABLE;

    [Token(Token = "0x4008F44")]
    [FieldOffset(Offset = "0x100")]
    public static readonly ResourceKey ZOMBIE_ROOTMOTION_TABLE;

    [Token(Token = "0x4008F45")]
    [FieldOffset(Offset = "0x108")]
    public static readonly ResourceKey CIVILIAN_ANIMATOR_CONTROLLER_SPIRIT;

    [Token(Token = "0x4008F46")]
    public const string CAMERA_CONTAINER_BUNDLE_NAME = "assets/commonassets/player/cameracontainer.bundle";

    [Token(Token = "0x4008F47")]
    public const string USEC_HEAD_BUNDLE_NAME = "assets/content/characters/character/prefabs/usec_head.bundle";

    [Token(Token = "0x4008F48")]
    public const string USEC_HEAD_1_BUNDLE_NAME = "assets/content/characters/character/prefabs/usec_head_1.bundle";

    [Token(Token = "0x4008F49")]
    public const string USEC_BODY_BUNDLE_NAME = "assets/content/characters/character/prefabs/usec_body.bundle";

    [Token(Token = "0x4008F4A")]
    public const string USEC_BODY_FEET_NAME = "assets/content/characters/character/prefabs/usec_feet.bundle";

    [Token(Token = "0x4008F4B")]
    public const string USEC_HANDS_BUNDLE_NAME = "assets/content/hands/usec/usec_hands_skin.bundle";

    [Token(Token = "0x4008F4C")]
    public const string BEAR_HEAD_0_BUNDLE_NAME = "assets/content/characters/character/prefabs/bear_head.bundle";

    [Token(Token = "0x4008F4D")]
    public const string BEAR_HEAD_1_BUNDLE_NAME = "assets/content/characters/character/prefabs/bear_head_1.bundle";

    [Token(Token = "0x4008F4E")]
    public const string BEAR_BODY_BUNDLE_NAME = "assets/content/characters/character/prefabs/bear_body.bundle";

    [Token(Token = "0x4008F4F")]
    public const string BEAR_FEET_BUNDLE_NAME = "assets/content/characters/character/prefabs/bear_feet.bundle";

    [Token(Token = "0x4008F50")]
    public const string BEAR_HANDS_BUNDLE_NAME = "assets/content/hands/bear/bear_hands_skin.bundle";

    [Token(Token = "0x4008F51")]
    public const string WILD_HEAD_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_head.bundle";

    [Token(Token = "0x4008F52")]
    public const string WILD_BODY_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_body.bundle";

    [Token(Token = "0x4008F53")]
    public const string WILD_FEET_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_feet.bundle";

    [Token(Token = "0x4008F54")]
    public const string WILD1_HEAD_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_head_1.bundle";

    [Token(Token = "0x4008F55")]
    public const string WILD1_BODY_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_body_1.bundle";

    [Token(Token = "0x4008F56")]
    public const string WILD1_FEET_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_feet_1.bundle";

    [Token(Token = "0x4008F57")]
    public const string WILD2_HEAD_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_head_2.bundle";

    [Token(Token = "0x4008F58")]
    public const string WILD2_BODY_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_body_2.bundle";

    [Token(Token = "0x4008F59")]
    public const string WILD2_FEET_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_feet_2.bundle";

    [Token(Token = "0x4008F5A")]
    public const string WILD_DEALMAKER_HEAD = "assets/content/characters/character/prefabs/wild_dealmaker_head.bundle";

    [Token(Token = "0x4008F5B")]
    public const string WILD_DEALMAKER_BODY = "assets/content/characters/character/prefabs/wild_dealmaker_body.bundle";

    [Token(Token = "0x4008F5C")]
    public const string WILD_DEALMAKER_FEET = "assets/content/characters/character/prefabs/wild_dealmaker_feet.bundle";

    [Token(Token = "0x4008F5D")]
    public const string BEAR_TSHIRT_BLACK_HANDS = "assets/content/hands/hands_tshirt_bear_black/hands_tshirt_bear_black.skin.bundle";

    [Token(Token = "0x4008F5E")]
    public const string BEAR_BLACK_LYNX_HANDS = "assets/content/hands/hand_bear_blacklynx/hand_bear_blacklynx.skin.bundle";

    [Token(Token = "0x4008F5F")]
    public const string BEAR_GHOSTMARKSMAN_HANDS = "assets/content/hands/hands_bear_ghostmarksman/hands_bear_ghostmarksman.skin.bundle";

    [Token(Token = "0x4008F60")]
    public const string BEAR_POLEVOI_HANDS = "assets/content/hands/hands_bear_polevoi/hands_bear_polevoi.skin.bundle";

    [Token(Token = "0x4008F61")]
    public const string BEAR_FSB_FAST_RESPONSE_HANDS =
        "assets/content/hands/hands_bear_fsbfastresponse/hands_bear_fsbfastresponse.skin.bundle";

    [Token(Token = "0x4008F62")]
    public const string USEC_AGRESSOR_PARKA_HANDS =
        "assets/content/hands/hands_usec_aggressor_parka/hands_usec_aggressor_parka.skin.bundle";

    [Token(Token = "0x4008F63")]
    public const string USEC_COMBATSHIRT_HANDS = "assets/content/hands/hands_usec_combatshirt/hands_usec_combatshirt.skin.bundle";

    [Token(Token = "0x4008F64")]
    public const string USEC_ORC_PCU_HANDS = "assets/content/hands/hands_usec_orc_pcu/hands_usec_orc_pcu.skin.bundle";

    [Token(Token = "0x4008F65")]
    public const string USEC_SOFTSHELL_HANDS = "assets/content/hands/hands_usec_softshell/hands_usec_softshell.skin.bundle";

    [Token(Token = "0x4008F66")]
    public const string USEC_COMMANDO_HANDS = "assets/content/hands/hands_usec_commando/hands_usec_commando.skin.bundle";

    [Token(Token = "0x4008F67")]
    public const string BOSS_KILLA_FEET = "assets/content/characters/character/prefabs/pant_boss_killa.bundle";

    [Token(Token = "0x4008F68")]
    public const string BOSS_KILLA_BODY = "assets/content/characters/character/prefabs/top_boss_killa.bundle";

    [Token(Token = "0x4008F69")]
    public const string BOSS_KILLA_HEAD = "assets/content/characters/character/prefabs/head_boss_killa.bundle";

    [Token(Token = "0x4008F6A")]
    public const string SCAV_ELITE_FEET = "assets/content/characters/character/prefabs/pants_wild_scavelite.bundle";

    [Token(Token = "0x4008F6B")]
    public const string SCAV_ELITE_BODY = "assets/content/characters/character/prefabs/top_wild_scavelite.bundle";

    [Token(Token = "0x4008F6C")]
    public const string WILD3_BODY_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_body_3.bundle";

    [Token(Token = "0x4008F6D")]
    public const string WILD3_HEAD_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_head_3.bundle";

    [Token(Token = "0x4008F6E")]
    public const string WILD_SECURITY1_BODY_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_security_body_1.bundle";

    [Token(Token = "0x4008F6F")]
    public const string WILD_SECURITY_FEET_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_security_feet_1.bundle";

    [Token(Token = "0x4008F70")]
    public const string WILD_SECURITY2_BODY_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_security_body_2.bundle";

    [Token(Token = "0x4008F71")]
    public const string WILD_BODY_FIRSTHANDS_BUNDLE_NAME = "assets/content/hands/wild/wild_body_firsthands.bundle";

    [Token(Token = "0x4008F72")]
    public const string WILD_BODY_FIRSTHANDS_1_BUNDLE_NAME = "assets/content/hands/wild/wild_body_1_firsthands.bundle";

    [Token(Token = "0x4008F73")]
    public const string WILD_BODY_FIRSTHANDS_2_BUNDLE_NAME = "assets/content/hands/wild/wild_body_2_firsthands.bundle";

    [Token(Token = "0x4008F74")]
    public const string WILD_BODY_FIRSTHANDS_3_BUNDLE_NAME = "assets/content/hands/wild/wild_body_3_firsthands.bundle";

    [Token(Token = "0x4008F75")]
    public const string WEAPON_EMPTY_HANDS_BUNDLE_NAME = "assets/content/weapons/empty hands/weapon_empty_hands_container.bundle";

    [Token(Token = "0x4008F76")]
    public const string AUDIO_SHOT_BUNDLE_NAME = "assets/content/audio/audioshot.bundle";

    [Token(Token = "0x4008F77")]
    public const string PLAYER_MOVEMENT_SOUNDS_BUNDLE = "assets/content/audio/prefabs/movement/sounds.bundle";

    [Token(Token = "0x4008F78")]
    public const string FIRST_PERSON_PLAYER_HEARING_SETTINGS =
        "assets/content/audio/prefabs/character/firstpersonplayerhearingsettings.bundle";

    [Token(Token = "0x4008F79")]
    public const string PLAYER_WEAPON_SOUNDS_BUNDLE = "assets/content/audio/prefabs/shells/weaponsounds.bundle";

    [Token(Token = "0x4008F7A")]
    public const string ITEM_DROP_SOUNDS_BUNDLE = "assets/content/audio/prefabs/items/itemdropsounds.bundle";

    [Token(Token = "0x4008F7B")]
    public const string AIRDROP_LANDING_SOUNDS_BUNDLE = "assets/content/audio/prefabs/airdrop/airdropsounds.bundle";

    [Token(Token = "0x4008F7C")]
    public const string item_equipment_backpack = "assets/content/items/equipment/backpack/item_equipment_backpack.bundle";

    [Token(Token = "0x4008F7D")]
    public const string item_equipment_usec_vest = "assets/content/items/equipment/usec_vest/item_equipment_usec_vest.bundle";

    [Token(Token = "0x4008F7E")]
    public const string weapon_colt_m4a1_556x45_container = "assets/content/weapons/m4a1/weapon_colt_m4a1_556x45_container.bundle";

    [Token(Token = "0x4008F7F")]
    public const string PATRON_RSP_GREEN = "assets/content/items/ammo/patrons/patron_rsp_green.bundle";

    [Token(Token = "0x4008F80")]
    public const string PATRON_RSP_RED = "assets/content/items/ammo/patrons/patron_rsp_red.bundle";

    [Token(Token = "0x4008F81")]
    public const string PATRON_RSP_YELLOW = "assets/content/items/ammo/patrons/patron_rsp_yellow.bundle";

    [Token(Token = "0x4008F82")]
    public const string PATRON_RSP_WHITE = "assets/content/items/ammo/patrons/patron_rsp_white.bundle";

    [Token(Token = "0x4008F83")]
    public const string PATRON_RSP_BLUE = "assets/content/items/ammo/patrons/patron_26x75_blue.bundle";

    [Token(Token = "0x4008F84")]
    public const string PATRON_RSP_NY = "assets/content/items/ammo/patrons/patron_rsp_newyear.bundle";

    [Token(Token = "0x4008F85")]
    public const string PHRASES = "assets/content/audio/phrases/allphrases.bundle";

    [Token(Token = "0x4008F86")]
    public const string ITEM_SOUNDS = "assets/content/audio/itemsounds/itemsounds.bundle";

    [Token(Token = "0x4008F87")]
    public const string BEAR_1 = "assets/content/audio/phrases/bear_1_voice.bundle";

    [Token(Token = "0x4008F88")]
    public const string BEAR_1_ENG = "assets/content/audio/phrases/bear_1_eng_voice.bundle";

    [Token(Token = "0x4008F89")]
    public const string BEAR_2 = "assets/content/audio/phrases/bear_2_voice.bundle";

    [Token(Token = "0x4008F8A")]
    public const string BEAR_2_ENG = "assets/content/audio/phrases/bear_2_eng_voice.bundle";

    [Token(Token = "0x4008F8B")]
    public const string BEAR_3 = "assets/content/audio/phrases/bear_3_voice.bundle";

    [Token(Token = "0x4008F8C")]
    public const string BEAR_4 = "assets/content/audio/phrases/bear_vitaly_voice.bundle";

    [Token(Token = "0x4008F8D")]
    public const string USEC_1 = "assets/content/audio/phrases/usec_1_voice.bundle";

    [Token(Token = "0x4008F8E")]
    public const string USEC_2 = "assets/content/audio/phrases/usec_2_voice.bundle";

    [Token(Token = "0x4008F8F")]
    public const string USEC_3 = "assets/content/audio/phrases/usec_3_voice.bundle";

    [Token(Token = "0x4008F90")]
    public const string USEC_4 = "assets/content/audio/phrases/usec_4_voice.bundle";

    [Token(Token = "0x4008F91")]
    public const string USEC_5 = "assets/content/audio/phrases/usec_5_voice.bundle";

    [Token(Token = "0x4008F92")]
    public const string USEC_6 = "assets/content/audio/phrases/usec_6_voice.bundle";

    [Token(Token = "0x4008F93")]
    public const string USEC_7 = "assets/content/audio/phrases/usec_rob_voice.bundle";

    [Token(Token = "0x4008F94")]
    public const string SCAV_1 = "assets/content/audio/phrases/scav_1_voice.bundle";

    [Token(Token = "0x4008F95")]
    public const string SCAV_2 = "assets/content/audio/phrases/scav_2_voice.bundle";

    [Token(Token = "0x4008F96")]
    public const string SCAV_3 = "assets/content/audio/phrases/scav_3_voice.bundle";

    [Token(Token = "0x4008F97")]
    public const string SCAV_4 = "assets/content/audio/phrases/scav_4_voice.bundle";

    [Token(Token = "0x4008F98")]
    public const string SCAV_5 = "assets/content/audio/phrases/scav_5_voice.bundle";

    [Token(Token = "0x4008F99")]
    public const string SCAV_6 = "assets/content/audio/phrases/scav_6_voice.bundle";

    [Token(Token = "0x4008F9A")]
    public const string BOSSSANITAR = "assets/content/audio/phrases/bosssanitar_voice.bundle";

    [Token(Token = "0x4008F9B")]
    public const string BOSSBULLY = "assets/content/audio/phrases/bossbully_voice.bundle";

    [Token(Token = "0x4008F9C")]
    public const string BOSSGLUHAR = "assets/content/audio/phrases/bossgluhar_voice.bundle";

    [Token(Token = "0x4008F9D")]
    public const string BOSSPRIEST = "assets/content/audio/phrases/sectantpriest.bundle";

    [Token(Token = "0x4008F9E")]
    public const string BOSSWARRIOR = "assets/content/audio/phrases/sectantwarrior_voice.bundle";

    [Token(Token = "0x4008F9F")]
    public const string BOSS_BIG_PIPE = "assets/content/audio/phrases/bossbigpipe_voice.bundle";

    [Token(Token = "0x4008FA0")]
    public const string BOSS_BIRD_EYE = "assets/content/audio/phrases/bossbirdeye_voice.bundle";

    [Token(Token = "0x4008FA1")]
    public const string BOSS_KNIGHT = "assets/content/audio/phrases/bossknight_voice.bundle";

    [Token(Token = "0x4008FA2")]
    public const string BOSS_KILLA = "assets/content/audio/phrases/bosskilla_voice.bundle";

    [Token(Token = "0x4008FA3")]
    public const string BOSS_TAGILLA = "assets/content/audio/phrases/bosstagilla_voice.bundle";

    [Token(Token = "0x4008FA4")]
    public const string ARENA_GUARD_1 = "assets/content/audio/phrases/arena_guard_1_voice.bundle";

    [Token(Token = "0x4008FA5")]
    public const string ARENA_GUARD_2 = "assets/content/audio/phrases/arena_guard_2_voice.bundle";

    [Token(Token = "0x4008FA6")]
    public const string BOSS_KABAN = "assets/content/audio/phrases/boss_kaban_voice.bundle";

    [Token(Token = "0x4008FA7")]
    public const string BOSS_KOLLONTAY = "assets/content/audio/phrases/boss_kollontay_voice.bundle";

    [Token(Token = "0x4008FA8")]
    public const string BOSS_STURMAN = "assets/content/audio/phrases/boss_sturman_voice.bundle";

    [Token(Token = "0x4008FA9")]
    public const string BOSS_PARTIZAN = "assets/content/audio/phrases/boss_partizan_voice.bundle";

    [Token(Token = "0x4008FAA")]
    public const string BOSS_WEDGE = "assets/content/audio/phrases/boss_wedge_voice.bundle";

    [Token(Token = "0x4008FAB")]
    public const string ZOMBIE_GENERIC = "assets/content/audio/phrases/zombie_generic.bundle";

    [Token(Token = "0x4008FAC")]
    public const string ZOMBIE_FAST = "assets/content/audio/phrases/zombie_fast.bundle";

    [Token(Token = "0x4008FAD")]
    public const string ZOMBIE_MEDIUM = "assets/content/audio/phrases/zombie_medium.bundle";

    [Token(Token = "0x4008FAE")]
    public const string BOSS_ZOMBIE_TAGILLA = "assets/content/audio/phrases/bosszombietagilla_voice.bundle";

    [Token(Token = "0x4008FAF")]
    public const string BOSS_AGRO_TAGILLA = "assets/content/audio/phrases/bossagrotagilla_voice.bundle";

    [Token(Token = "0x4008FB0")]
    public const string BLACK_DIVISION_1 = "assets/content/audio/phrases/black_division_1_voice.bundle";

    [Token(Token = "0x4008FB1")]
    public const string BLACK_DIVISION_2 = "assets/content/audio/phrases/black_division_2_voice.bundle";

    [Token(Token = "0x4008FB2")]
    public const string VSRF_01 = "assets/content/audio/phrases/vsrf_01_voice.bundle";

    [Token(Token = "0x4008FB3")]
    public const string VSRF_02 = "assets/content/audio/phrases/vsrf_02_voice.bundle";

    [Token(Token = "0x4008FB4")]
    public const string CIVILIAN_01 = "assets/content/audio/phrases/civilian_01_voice.bundle";

    [Token(Token = "0x4008FB5")]
    public const string CIVILIAN_02 = "assets/content/audio/phrases/civilian_02_voice.bundle";

    [Token(Token = "0x4008FB6")]
    public const string CIVILIAN_03 = "assets/content/audio/phrases/civilian_03_voice.bundle";

    [Token(Token = "0x4008FB7")]
    public const string CIVILIAN_04 = "assets/content/audio/phrases/civilian_04_voice.bundle";

    [Token(Token = "0x4008FB8")]
    public const string USEC_08_NIKITA = "assets/content/audio/phrases/usec_08_nikita_voice.bundle";

    [Token(Token = "0x4008FB9")]
    public const string BEAR_05__NIKITA = "assets/content/audio/phrases/bear_05_nikita_voice.bundle";

    [Token(Token = "0x4008FBA")]
    public const string USEC_09_TONY = "assets/content/audio/phrases/usec_09_tony_voice.bundle";

    [Token(Token = "0x4008FBB")]
    public const string USEC_10_GARRETT = "assets/content/audio/phrases/usec_10_garrett_voice.bundle";

    [Token(Token = "0x4008FBC")]
    public const string BEAR_06_ANTON = "assets/content/audio/phrases/bear_06_anton_voice.bundle";

    [Token(Token = "0x4008FBD")]
    public const string BEAR_07_DEN = "assets/content/audio/phrases/bear_07_den_voice.bundle";

    [Token(Token = "0x4008FBE")]
    public const string BOSS_SCOURGE = "assets/content/audio/phrases/bossscourge_voice.bundle";

    [Token(Token = "0x4008FBF")]
    public const string PRECIPITATION_SOUND_STORAGE_SO_BUNDLE =
        "assets/content/audio/data/soundcontainers/precipitationsoundstorageso.bundle";

    [Token(Token = "0x4008FC0")]
    public const string TRIPWIRE_SOUND_STORAGE_SO_BUNDLE = "assets/content/audio/data/soundcontainers/tripwiresoundstorage.bundle";

    [Token(Token = "0x4008FC1")]
    public const string ARTILLERY_SHELLING_SOUNDS_SO_BUNDLE = "assets/content/audio/data/soundcontainers/artilleryshellingsounds.bundle";

    [Token(Token = "0x4008FC2")]
    public const string DIALOG_TRADER_LIPSYNC_SO_BUNDLE = "assets/scripts/dialogsystem/traderlipsyncscriptableobject.bundle";

    [Token(Token = "0x4008FC3")]
    public const string DETAIL_TRAUMA_MESH_CATALOG_BUNDLE = "assets/scripts/player/detailtrauma/detailtraumameshcatalog.bundle";

    [Token(Token = "0x4008FC4")]
    public const string PLAYER_INTRO_ANIM_SOUNDS = "assets/content/audio/startmission/introanim/introanimsoundlibrary.bundle";

    [Token(Token = "0x4008FC5")]
    public const string INTRO_VIDEO_SOUND_RU = "assets/content/audio/intro/introsoundlibrary_ru.bundle";

    [Token(Token = "0x4008FC6")]
    public const string INTRO_VIDEO_SOUND_EN = "assets/content/audio/intro/introsoundlibrary_en.bundle";

    [Token(Token = "0x4008FC7")]
    [FieldOffset(Offset = "0x110")]
    private static readonly Dictionary<string, string> _phrasesPaths;

    [Token(Token = "0x4008FC8")]
    [FieldOffset(Offset = "0x118")]
    public static readonly string[] ADDITIONAL_BUNDLES_TO_PRELOAD;

    [Token(Token = "0x4008FC9")]
    [FieldOffset(Offset = "0x120")]
    public static readonly string[] BUNDLES_TO_PRELOAD;

    [Token(Token = "0x1700175F")]
    public static ResourceKey PLAYER_BUNDLE_NAME
    {
        [Token(Token = "0x6009974")]
        [Address(RVA = "0x252D8A0", Offset = "0x252C2A0", VA = "0x18252D8A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009974 token=0x6009974 RVA=0x252D8A0"); }
    }

    [Token(Token = "0x17001760")]
    public static ResourceKey ZOMBIE_BUNDLE_NAME
    {
        [Token(Token = "0x6009975")]
        [Address(RVA = "0x252D900", Offset = "0x252C300", VA = "0x18252D900")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009975 token=0x6009975 RVA=0x252D900"); }
    }

    [Token(Token = "0x17001761")]
    public static ResourceKey PLAYER_ANIMATOR_CONTROLLER
    {
        [Token(Token = "0x6009976")]
        [Address(RVA = "0x252D960", Offset = "0x252C360", VA = "0x18252D960")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009976 token=0x6009976 RVA=0x252D960"); }
    }

    [Token(Token = "0x17001762")]
    public static ResourceKey BASE_BOT_ANIMATOR_CONTROLLER
    {
        [Token(Token = "0x6009977")]
        [Address(RVA = "0x252D9C0", Offset = "0x252C3C0", VA = "0x18252D9C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009977 token=0x6009977 RVA=0x252D9C0"); }
    }

    [Token(Token = "0x17001763")]
    public static ResourceKey TAGILLA_BOT_ANIMATOR_CONTROLLER
    {
        [Token(Token = "0x6009978")]
        [Address(RVA = "0x252DA20", Offset = "0x252C420", VA = "0x18252DA20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009978 token=0x6009978 RVA=0x252DA20"); }
    }

    [Token(Token = "0x17001764")]
    public static ResourceKey BOAR_BOT_ANIMATOR_CONTROLLER
    {
        [Token(Token = "0x6009979")]
        [Address(RVA = "0x252DA80", Offset = "0x252C480", VA = "0x18252DA80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009979 token=0x6009979 RVA=0x252DA80"); }
    }

    [Token(Token = "0x17001765")]
    public static ResourceKey ZOMBIE_ANIMATOR_CONTROLLER
    {
        [Token(Token = "0x600997A")]
        [Address(RVA = "0x252DAE0", Offset = "0x252C4E0", VA = "0x18252DAE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600997A token=0x600997A RVA=0x252DAE0"); }
    }

    [Token(Token = "0x17001766")]
    public static ResourceKey CIVILIAN_ANIMATOR_CONTROLLER
    {
        [Token(Token = "0x600997B")]
        [Address(RVA = "0x252DB40", Offset = "0x252C540", VA = "0x18252DB40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600997B token=0x600997B RVA=0x252DB40"); }
    }

    [Token(Token = "0x17001767")]
    public static ICollection<string> AvailableVoices
    {
        [Token(Token = "0x600997D")]
        [Address(RVA = "0x252DF70", Offset = "0x252C970", VA = "0x18252DF70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600997D token=0x600997D RVA=0x252DF70"); }
    }

    [Token(Token = "0x600997C")]
    [Address(RVA = "0x252DBA0", Offset = "0x252C5A0", VA = "0x18252DBA0")]
    public static (ResourceKey, ResourceKey, ResourceKey, ResourceKey) GetPlayerAnimatorResources(
        WildSpawnType role,
        EPlayerSide side,
        bool isBot,
        bool useSimpleAnimator
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600997C token=0x600997C RVA=0x252DBA0");
    }

    [Token(Token = "0x600997E")]
    [Address(RVA = "0x252DFF0", Offset = "0x252C9F0", VA = "0x18252DFF0")]
    public static string TakePhrasePath(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600997E token=0x600997E RVA=0x252DFF0");
    }

    [Token(Token = "0x600997F")]
    [Address(RVA = "0x252E100", Offset = "0x252CB00", VA = "0x18252E100")]
    static InGameBundles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600997F token=0x600997F RVA=0x252E100");
    }
}
