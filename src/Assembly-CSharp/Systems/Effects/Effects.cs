// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using DeferredDecals;
using EFT;
using EFT.Ballistics;
using EFT.Particles;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Systems.Effects;

[Token(Token = "0x2000F80")]
public class Effects : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000F81")]
    public struct MuzzleEffectContainer
    {
        [Token(Token = "0x40060BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SimpleSparksRenderer Spark;

        [Token(Token = "0x40060BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public ParticleSystem Fume;

        [Token(Token = "0x40060BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ParticleSystem Heat;

        [Token(Token = "0x40060BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ParticleSystem HeatHaze;

        [Token(Token = "0x40060C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MuzzleParticleContainer[] CommonSystems;
    }

    [Serializable]
    [Token(Token = "0x2000F82")]
    public class EmissionEffect
    {
        [Token(Token = "0x40060C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string Key;

        [Token(Token = "0x40060C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public GrenadeEmission Instance;

        [Token(Token = "0x40060C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private List<GrenadeEmission> _cache;

        [Token(Token = "0x600692E")]
        [Address(RVA = "0x2118390", Offset = "0x2116D90", VA = "0x182118390")]
        public GrenadeEmission GetEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600692E token=0x600692E RVA=0x2118390");
        }

        [Token(Token = "0x600692F")]
        [Address(RVA = "0x2118530", Offset = "0x2116F30", VA = "0x182118530")]
        public void Dispose(GrenadeEmission e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600692F token=0x600692F RVA=0x2118530");
        }

        [Token(Token = "0x6006930")]
        [Address(RVA = "0x21185B0", Offset = "0x2116FB0", VA = "0x1821185B0")]
        public void InstantiateNewEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006930 token=0x6006930 RVA=0x21185B0");
        }

        [Token(Token = "0x6006931")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public EmissionEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006931 token=0x6006931 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000F83")]
    public struct EffectEmitDescription
    {
        [Token(Token = "0x40060C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Effect Effect;

        [Token(Token = "0x40060C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public Vector3 Position;

        [Token(Token = "0x40060C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public Vector3 Normal;

        [Token(Token = "0x40060C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Vector3 HitDirection;

        [Token(Token = "0x40060C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public BallisticCollider HitCollider;

        [Token(Token = "0x40060C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public bool WithDecal;

        [Token(Token = "0x40060CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        public float Volume;

        [Token(Token = "0x40060CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public bool IsKnife;

        [Token(Token = "0x40060CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x41")]
        public bool IsHitPointVisible;

        [Token(Token = "0x40060CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x42")]
        public bool IsGrenade;

        [Token(Token = "0x40060CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        public EPointOfView Pov;
    }

    [Serializable]
    [Token(Token = "0x2000F84")]
    public class Effect
    {
        [Serializable]
        [Token(Token = "0x2000F85")]
        public class ParticleSys
        {
            [Token(Token = "0x2000F86")]
            public enum Type
            {
                [Token(Token = "0x40060F6")]
                Forward,

                [Token(Token = "0x40060F7")]
                Cone,

                [Token(Token = "0x40060F8")]
                Hemisphere,

                [Token(Token = "0x40060F9")]
                Circle,

                [Token(Token = "0x40060FA")]
                ConeNormalized,

                [Token(Token = "0x40060FB")]
                Cone60,
            }

            [Token(Token = "0x40060EE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public Emitter Particle;

            [Token(Token = "0x40060EF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public Vector2 Distance;

            [Token(Token = "0x40060F0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public Type RandomType;

            [Token(Token = "0x40060F1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
            public int MinCount;

            [Token(Token = "0x40060F2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public int RandomCountRange;

            [Token(Token = "0x40060F3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
            public bool UseRandomScale;

            [Token(Token = "0x40060F4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public Vector3 RandomScale;

            [Token(Token = "0x6006937")]
            [Address(RVA = "0x2119AF0", Offset = "0x21184F0", VA = "0x182119AF0")]
            public void Emit(Vector3 position, Vector3 normal, float distance)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006937 token=0x6006937 RVA=0x2119AF0");
            }

            [Token(Token = "0x6006938")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public ParticleSys()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006938 token=0x6006938 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x40060CF")]
        private const float SOUND_OFFSET_DISTANCE = 0.1f;

        [Token(Token = "0x40060D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string Name;

        [Token(Token = "0x40060D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MaterialType[] MaterialTypes;

        [Token(Token = "0x40060D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BasicParticleSystemMediator BasicParticleSystemMediator;

        [Token(Token = "0x40060D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ParticleSys[] Particles;

        [Token(Token = "0x40060D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public SoundBank Sound;

        [Token(Token = "0x40060D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public SoundBank SoundFP;

        [Token(Token = "0x40060D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public DecalSystem Decal;

        [Token(Token = "0x40060D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public bool Flash;

        [Token(Token = "0x40060D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
        public int FlareID;

        [Token(Token = "0x40060D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public float FlashMaxDist;

        [Token(Token = "0x40060DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
        public float FlashTime;

        [Token(Token = "0x40060DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public bool Light;

        [Token(Token = "0x40060DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
        public Color LightColor;

        [Token(Token = "0x40060DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
        public float LightMaxDist;

        [Token(Token = "0x40060DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public float LightRange;

        [Token(Token = "0x40060DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
        public float LightIntensity;

        [Token(Token = "0x40060E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public float LightTime;

        [Token(Token = "0x40060E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
        public float ParticlesShift;

        [Token(Token = "0x40060E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public bool WithShadows;

        [Token(Token = "0x40060E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x81")]
        public bool Wind;

        [Token(Token = "0x40060E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x84")]
        public float WindIntensity;

        [Token(Token = "0x40060E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public float WindRadius;

        [Token(Token = "0x40060E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
        public float WindTime;

        [Token(Token = "0x40060E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public float WindMaxDist;

        [Token(Token = "0x40060E8")]
        public const string CHOKE_IMPACT_KEY = "Impact";

        [Token(Token = "0x40060E9")]
        public const string CHOKE_GRENADE_KEY = "Grenade";

        [Token(Token = "0x40060EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
        public bool UseDeferredDecals;

        [Token(Token = "0x40060EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        [HideInInspector]
        public DeferredDecalRenderer DeferredDecals;

        [Token(Token = "0x40060EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        public LightPool LightPool;

        [Token(Token = "0x40060ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        private Vector2 _impactsGagRadius;

        [Token(Token = "0x6006932")]
        [Address(RVA = "0x2118890", Offset = "0x2117290", VA = "0x182118890")]
        public void Emit(
            Vector3 position,
            Vector3 normal,
            Vector3 hitDirection,
            BallisticCollider hitCollider,
            [Optional] [DefaultParameterValue(true)] bool withDecal,
            [Optional] [DefaultParameterValue(1f)] float volume,
            [Optional] [DefaultParameterValue(false)] bool isKnife,
            [Optional] [DefaultParameterValue(true)] bool isHitPointVisible,
            [Optional] [DefaultParameterValue(false)] bool isGrenade,
            [Optional] [MetadataOffset(Offset = "0x106960")] EPointOfView pov
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006932 token=0x6006932 RVA=0x2118890");
        }

        [Token(Token = "0x6006933")]
        [Address(RVA = "0x2119150", Offset = "0x2117B50", VA = "0x182119150")]
        private Vector3 ComputeSoundPositionWithOffset(Vector3 hitPosition, Vector3 hitDirection, Vector3 hitNormal)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006933 token=0x6006933 RVA=0x2119150");
        }

        [Token(Token = "0x6006934")]
        [Address(RVA = "0x2119250", Offset = "0x2117C50", VA = "0x182119250")]
        private void PlaySound(
            Vector3 position,
            float distance,
            float volume,
            bool isFirstPerson,
            bool isVisible,
            bool isMeleeWeapon = false
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006934 token=0x6006934 RVA=0x2119250");
        }

        [Token(Token = "0x6006935")]
        [Address(RVA = "0x21199B0", Offset = "0x21183B0", VA = "0x1821199B0")]
        public void Clear()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006935 token=0x6006935 RVA=0x21199B0");
        }

        [Token(Token = "0x6006936")]
        [Address(RVA = "0x21199F0", Offset = "0x21183F0", VA = "0x1821199F0")]
        public Effect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006936 token=0x6006936 RVA=0x21199F0");
        }
    }

    [Token(Token = "0x2000F87")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass34_0
    {
        [Token(Token = "0x40060FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string key;

        [Token(Token = "0x6006939")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass34_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006939 token=0x6006939 RVA=0x6C2000");
        }

        [Token(Token = "0x600693A")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CGetEmissionEffect_003Eb__0(EmissionEffect x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600693A token=0x600693A RVA=0x966AF0");
        }
    }

    [Token(Token = "0x2000F88")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass36_0
    {
        [Token(Token = "0x40060FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public GrenadeEmission emission;

        [Token(Token = "0x600693B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass36_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600693B token=0x600693B RVA=0x6C2000");
        }

        [Token(Token = "0x600693C")]
        [Address(RVA = "0x211A5C0", Offset = "0x2118FC0", VA = "0x18211A5C0")]
        internal bool _003CDisposeEmissionEffect_003Eb__0(EmissionEffect x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600693C token=0x600693C RVA=0x211A5C0");
        }
    }

    [Token(Token = "0x40060AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly int _indoorParamId;

    [Token(Token = "0x40060AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
    private static readonly int MAX_EFFECTS_PER_FRAME;

    [Token(Token = "0x40060AC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public DeferredDecalRenderer DeferredDecals;

    [Token(Token = "0x40060AD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public bool UseDecalPainter;

    [Token(Token = "0x40060AE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public TextureDecalsPainter TexDecals;

    [Token(Token = "0x40060AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public MuzzleEffectContainer MuzzleEffect;

    [Token(Token = "0x40060B0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public SoundBank[] AdditionalSoundEffects;

    [Token(Token = "0x40060B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public Effect[] EffectsArray;

    [Token(Token = "0x40060B2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public EmissionEffect[] EmissionEffects;

    [Token(Token = "0x40060B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private EffectsCommutator _effectsCommutator;

    [Token(Token = "0x40060B4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private LightPool _lightPool;

    [Token(Token = "0x40060B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private float _indoorParam;

    [Token(Token = "0x40060B6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private Dictionary<MaterialType, Effect> _dict;

    [Token(Token = "0x40060B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private Dictionary<string, Effect> _names;

    [Token(Token = "0x40060B8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private List<EffectEmitDescription> _effectEmitDescriptions;

    [Token(Token = "0x40060B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private HashSet<GrenadeEmission> _grenadesOnDuty;

    [Token(Token = "0x40060BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private HashSet<GrenadeEmission> _buffer;

    [Token(Token = "0x40060BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private int _mboitIndoorAttenuationFrame;

    [Token(Token = "0x17001034")]
    public EffectsCommutator EffectsCommutator
    {
        [Token(Token = "0x6006911")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get
        {
            // Reimplemented token=0x06006911 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._effectsCommutator;
        }
    }

    [Token(Token = "0x6006912")]
    [Address(RVA = "0x2114980", Offset = "0x2113380", VA = "0x182114980")]
    public void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006912 token=0x6006912 RVA=0x2114980");
    }

    [Token(Token = "0x6006913")]
    [Address(RVA = "0x2114A20", Offset = "0x2113420", VA = "0x182114A20")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006913 token=0x6006913 RVA=0x2114A20");
    }

    [Token(Token = "0x6006914")]
    [Address(RVA = "0x2114F10", Offset = "0x2113910", VA = "0x182114F10")]
    private void InitDictionaryAndNames()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006914 token=0x6006914 RVA=0x2114F10");
    }

    [Token(Token = "0x6006915")]
    [Address(RVA = "0x2115350", Offset = "0x2113D50", VA = "0x182115350")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006915 token=0x6006915 RVA=0x2115350");
    }

    [Token(Token = "0x6006916")]
    [Address(RVA = "0x2115380", Offset = "0x2113D80", VA = "0x182115380")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006916 token=0x6006916 RVA=0x2115380");
    }

    [Token(Token = "0x6006917")]
    [Address(RVA = "0x2115680", Offset = "0x2114080", VA = "0x182115680")]
    private void AddEffectEmit(
        Effect effect,
        Vector3 position,
        Vector3 normal,
        Vector3 hitDirection,
        BallisticCollider hitCollider,
        [Optional] [DefaultParameterValue(true)] bool withDecal,
        [Optional] [DefaultParameterValue(1f)] float volume,
        [Optional] [DefaultParameterValue(false)] bool isKnife,
        [Optional] [DefaultParameterValue(true)] bool isHitPointVisible,
        [Optional] [DefaultParameterValue(false)] bool isGrenade,
        [Optional] [MetadataOffset(Offset = "0x106941")] EPointOfView pov
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006917 token=0x6006917 RVA=0x2115680");
    }

    [Token(Token = "0x6006918")]
    [Address(RVA = "0x21158B0", Offset = "0x21142B0", VA = "0x1821158B0")]
    public void PlayerMeshesHit(List<BodyRenderer> renderers, Vector3 point, Vector3 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006918 token=0x6006918 RVA=0x21158B0");
    }

    [Token(Token = "0x6006919")]
    [Address(RVA = "0x2115A00", Offset = "0x2114400", VA = "0x182115A00")]
    public void EmitBloodOnEnvironment(Vector3 position, Vector3 normal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006919 token=0x6006919 RVA=0x2115A00");
    }

    [Token(Token = "0x600691A")]
    [Address(RVA = "0x2115B30", Offset = "0x2114530", VA = "0x182115B30")]
    public void EmitBleeding(Vector3 position, Vector3 normal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600691A token=0x600691A RVA=0x2115B30");
    }

    [Token(Token = "0x600691B")]
    [Address(RVA = "0x2115C60", Offset = "0x2114660", VA = "0x182115C60")]
    public void Emit(
        MaterialType material,
        BallisticCollider hitCollider,
        Vector3 position,
        Vector3 normal,
        Vector3 hitDirection,
        [Optional] [DefaultParameterValue(1f)] float volume,
        [Optional] [DefaultParameterValue(false)] bool isKnife,
        [Optional] [DefaultParameterValue(true)] bool isHitPointVisible,
        [Optional] [MetadataOffset(Offset = "0x106948")] EPointOfView pov
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600691B token=0x600691B RVA=0x2115C60");
    }

    [Token(Token = "0x600691C")]
    [Address(RVA = "0x2115DC0", Offset = "0x21147C0", VA = "0x182115DC0")]
    public void PrewarmEmit(
        MaterialType material,
        BallisticCollider hitCollider,
        Vector3 position,
        Vector3 normal,
        Vector3 hitDirection,
        [Optional] [DefaultParameterValue(1f)] float volume,
        [Optional] [DefaultParameterValue(false)] bool isKnife,
        [Optional] [DefaultParameterValue(true)] bool isHitPointVisible,
        [Optional] [MetadataOffset(Offset = "0x10694F")] EPointOfView pov
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600691C token=0x600691C RVA=0x2115DC0");
    }

    [Token(Token = "0x600691D")]
    [Address(RVA = "0x2115F20", Offset = "0x2114920", VA = "0x182115F20")]
    public void TestEmit(int id, Vector3 position, Vector3 normal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600691D token=0x600691D RVA=0x2115F20");
    }

    [Token(Token = "0x600691E")]
    [Address(RVA = "0x2116040", Offset = "0x2114A40", VA = "0x182116040")]
    public void Emit(string ename, Vector3 position, Vector3 normal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600691E token=0x600691E RVA=0x2116040");
    }

    [Token(Token = "0x600691F")]
    [Address(RVA = "0x21161E0", Offset = "0x2114BE0", VA = "0x1821161E0")]
    public GrenadeEmission GetEmissionEffect(string key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600691F token=0x600691F RVA=0x21161E0");
    }

    [Token(Token = "0x6006920")]
    [Address(RVA = "0x2116400", Offset = "0x2114E00", VA = "0x182116400")]
    public IEnumerable<GrenadeEmission> GetActiveGrenadeEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006920 token=0x6006920 RVA=0x2116400");
    }

    [Token(Token = "0x6006921")]
    [Address(RVA = "0x21166C0", Offset = "0x21150C0", VA = "0x1821166C0")]
    public void DisposeEmissionEffect(GrenadeEmission emission)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006921 token=0x6006921 RVA=0x21166C0");
    }

    [Token(Token = "0x6006922")]
    [Address(RVA = "0x2116900", Offset = "0x2115300", VA = "0x182116900")]
    public void EmitPlayerSoundOnly(
        MaterialType material,
        IPlayer player,
        [Optional] [DefaultParameterValue(1f)] float volumeMult,
        [Optional] AudioMixerGroup mixerGroup
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006922 token=0x6006922 RVA=0x2116900");
    }

    [Token(Token = "0x6006923")]
    [Address(RVA = "0x2116F90", Offset = "0x2115990", VA = "0x182116F90")]
    public void EmitGrenade(string ename, Vector3 position, Vector3 normal, float volume = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006923 token=0x6006923 RVA=0x2116F90");
    }

    [Token(Token = "0x6006924")]
    [Address(RVA = "0x2117130", Offset = "0x2115B30", VA = "0x182117130")]
    public void ClearEffects(MaterialType materialType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006924 token=0x6006924 RVA=0x2117130");
    }

    [Token(Token = "0x6006925")]
    [Address(RVA = "0x21171D0", Offset = "0x2115BD0", VA = "0x1821171D0")]
    public Effect Get(MaterialType id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006925 token=0x6006925 RVA=0x21171D0");
    }

    [Token(Token = "0x6006926")]
    [Address(RVA = "0x2117250", Offset = "0x2115C50", VA = "0x182117250")]
    public void ClearDecal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006926 token=0x6006926 RVA=0x2117250");
    }

    [Token(Token = "0x6006927")]
    [Address(RVA = "0x2117510", Offset = "0x2115F10", VA = "0x182117510")]
    public void CacheEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006927 token=0x6006927 RVA=0x2117510");
    }

    [Token(Token = "0x6006928")]
    [Address(RVA = "0x2117830", Offset = "0x2116230", VA = "0x182117830")]
    public void TryAddToMBOITParticleManager(MuzzleParticleContainer[] containers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006928 token=0x6006928 RVA=0x2117830");
    }

    [Token(Token = "0x6006929")]
    [Address(RVA = "0x21179F0", Offset = "0x21163F0", VA = "0x1821179F0")]
    public void TryRemoveFromMBOITParticleManager(MuzzleParticleContainer[] containers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006929 token=0x6006929 RVA=0x21179F0");
    }

    [Token(Token = "0x600692A")]
    [Address(RVA = "0x2117BB0", Offset = "0x21165B0", VA = "0x182117BB0")]
    public void UpdateMBOITIndoorAttenuation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600692A token=0x600692A RVA=0x2117BB0");
    }

    [Token(Token = "0x600692B")]
    [Address(RVA = "0x2117EB0", Offset = "0x21168B0", VA = "0x182117EB0")]
    private void UpdateMBOITIndoorAttenuation(bool indoor, MuzzleParticleContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600692B token=0x600692B RVA=0x2117EB0");
    }

    [Token(Token = "0x600692C")]
    [Address(RVA = "0x21180D0", Offset = "0x2116AD0", VA = "0x1821180D0")]
    public Effects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600692C token=0x600692C RVA=0x21180D0");
    }

    [Token(Token = "0x600692D")]
    [Address(RVA = "0x2118320", Offset = "0x2116D20", VA = "0x182118320")]
    static Effects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600692D token=0x600692D RVA=0x2118320");
    }
}
