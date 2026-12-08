// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000DD0")]
public class MuzzleManager : BaseSystemComponent<MuzzleManager>, IMuzzleParticlePivot, ISparksEmitter, IFumeEmitter, IHeatHazeEmitter
{
    [Serializable]
    [Token(Token = "0x2000DD1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4005462")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4005463")]
        [FieldOffset(Offset = "0x8")]
        public static Func<MuzzleFume, GameObject> _003C_003E9__49_0;

        [Token(Token = "0x4005464")]
        [FieldOffset(Offset = "0x10")]
        public static Func<MuzzleEffect, GameObject> _003C_003E9__49_2;

        [Token(Token = "0x4005465")]
        [FieldOffset(Offset = "0x18")]
        public static Func<MuzzleJet, float> _003C_003E9__49_3;

        [Token(Token = "0x6005E3B")]
        [Address(RVA = "0x1FD9710", Offset = "0x1FD8110", VA = "0x181FD9710")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E3B token=0x6005E3B RVA=0x1FD9710");
        }

        [Token(Token = "0x6005E3C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E3C token=0x6005E3C RVA=0x6C2000");
        }

        [Token(Token = "0x6005E3D")]
        [Address(RVA = "0xCD9D50", Offset = "0xCD8750", VA = "0x180CD9D50")]
        internal GameObject _003CUpdateJetsAndFumes_003Eb__49_0(MuzzleFume f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E3D token=0x6005E3D RVA=0xCD9D50");
        }

        [Token(Token = "0x6005E3E")]
        [Address(RVA = "0xCD9D50", Offset = "0xCD8750", VA = "0x180CD9D50")]
        internal GameObject _003CUpdateJetsAndFumes_003Eb__49_2(MuzzleEffect x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E3E token=0x6005E3E RVA=0xCD9D50");
        }

        [Token(Token = "0x6005E3F")]
        [Address(RVA = "0x1E922F0", Offset = "0x1E90CF0", VA = "0x181E922F0")]
        internal float _003CUpdateJetsAndFumes_003Eb__49_3(MuzzleJet x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E3F token=0x6005E3F RVA=0x1E922F0");
        }
    }

    [Token(Token = "0x2000DD2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass45_0
    {
        [Token(Token = "0x4005466")]
        [FieldOffset(Offset = "0x10")]
        public EMuzzleParticlePivot pivot;

        [Token(Token = "0x6005E40")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass45_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E40 token=0x6005E40 RVA=0x6C2000");
        }

        [Token(Token = "0x6005E41")]
        [Address(RVA = "0x1FD97B0", Offset = "0x1FD81B0", VA = "0x181FD97B0")]
        internal bool _003CIMuzzleParticlePivot_002EPlay_003Eb__0(MuzzleParticleContainer container)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E41 token=0x6005E41 RVA=0x1FD97B0");
        }
    }

    [Token(Token = "0x2000DD3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass49_0
    {
        [Token(Token = "0x4005467")]
        [FieldOffset(Offset = "0x10")]
        public GameObject[] launcherGo;

        [Token(Token = "0x6005E42")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass49_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E42 token=0x6005E42 RVA=0x6C2000");
        }

        [Token(Token = "0x6005E43")]
        [Address(RVA = "0x1FD97D0", Offset = "0x1FD81D0", VA = "0x181FD97D0")]
        internal bool _003CUpdateJetsAndFumes_003Eb__1(MuzzleEffect x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E43 token=0x6005E43 RVA=0x1FD97D0");
        }
    }

    [Token(Token = "0x4005441")]
    private const string OBJECT_NAME = "Muzzle Light";

    [Token(Token = "0x4005442")]
    [FieldOffset(Offset = "0x20")]
    public Material JetMaterial;

    [Token(Token = "0x4005443")]
    [FieldOffset(Offset = "0x28")]
    public int AtlasXCount;

    [Token(Token = "0x4005444")]
    [FieldOffset(Offset = "0x2C")]
    public int AtlasYCount;

    [Token(Token = "0x4005445")]
    [FieldOffset(Offset = "0x30")]
    public AnimationCurve MoveCurve;

    [Token(Token = "0x4005446")]
    [FieldOffset(Offset = "0x38")]
    public AnimationCurve JetLightCurve;

    [Token(Token = "0x4005447")]
    [FieldOffset(Offset = "0x40")]
    public float ShotLength;

    [Token(Token = "0x4005448")]
    [FieldOffset(Offset = "0x44")]
    public bool TestPlay;

    [Token(Token = "0x4005449")]
    [FieldOffset(Offset = "0x45")]
    public bool TestShoot;

    [Token(Token = "0x400544A")]
    [FieldOffset(Offset = "0x46")]
    public bool TestHold;

    [Token(Token = "0x400544B")]
    [FieldOffset(Offset = "0x48")]
    public float TestDebugPosition;

    [Token(Token = "0x400544C")]
    [FieldOffset(Offset = "0x4C")]
    public float TestDelay;

    [Token(Token = "0x400544D")]
    [FieldOffset(Offset = "0x50")]
    public MuzzleLight Light;

    [Token(Token = "0x400544E")]
    [FieldOffset(Offset = "0x58")]
    public string MeshParentName;

    [Token(Token = "0x400544F")]
    [FieldOffset(Offset = "0x60")]
    private MuzzleJet[] _muzzleJets;

    [Token(Token = "0x4005450")]
    [FieldOffset(Offset = "0x68")]
    private MuzzleSparks[] _muzzleSparks;

    [Token(Token = "0x4005451")]
    [FieldOffset(Offset = "0x70")]
    private MuzzleFume[] _muzzleFumes;

    [Token(Token = "0x4005452")]
    [FieldOffset(Offset = "0x78")]
    private MuzzleFume[] _launcherFumes;

    [Token(Token = "0x4005453")]
    [FieldOffset(Offset = "0x80")]
    private MuzzleSmoke[] _muzzleSmokes;

    [Token(Token = "0x4005454")]
    [FieldOffset(Offset = "0x88")]
    private MuzzleParticlePivot[] _muzzleParticlePlayers;

    [Token(Token = "0x4005455")]
    [FieldOffset(Offset = "0x90")]
    private HeatEmitter[] _heatEmitters;

    [Token(Token = "0x4005456")]
    [FieldOffset(Offset = "0x98")]
    private HeatHazeEmitter[] _heatHazeEmitters;

    [Token(Token = "0x4005457")]
    [FieldOffset(Offset = "0xA0")]
    private Vector2 _cellSize;

    [Token(Token = "0x4005458")]
    [FieldOffset(Offset = "0xA8")]
    private float _nextTime;

    [Token(Token = "0x4005459")]
    [FieldOffset(Offset = "0xB0")]
    public Transform Hierarchy;

    [Token(Token = "0x400545A")]
    [FieldOffset(Offset = "0xB8")]
    private float _summaryJetsProbability;

    [Token(Token = "0x400545B")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _shotVals;

    [Token(Token = "0x400545C")]
    [FieldOffset(Offset = "0xBC")]
    private float _tMaxAllowedValue;

    [Token(Token = "0x400545D")]
    [FieldOffset(Offset = "0xC0")]
    private float _tLightMaxAllowedValue;

    [Token(Token = "0x400545E")]
    [FieldOffset(Offset = "0xC4")]
    private bool _tAfterEnd;

    [Token(Token = "0x400545F")]
    [FieldOffset(Offset = "0xC5")]
    private bool _tLightAfterEnd;

    [Token(Token = "0x4005460")]
    [FieldOffset(Offset = "0xC6")]
    private bool _isMuzzleActive;

    [Token(Token = "0x4005461")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private GameObject[] MuzzleJets__BackingField;

    [Token(Token = "0x17000E15")]
    public GameObject[] MuzzleJets
    {
        [Token(Token = "0x6005E23")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005E23 nativeRVA=0x722D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MuzzleJets__BackingField;
        }
        [Token(Token = "0x6005E24")]
        [Address(RVA = "0x722D20", Offset = "0x721720", VA = "0x180722D20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E24 token=0x6005E24 RVA=0x722D20"); }
    }

    [Token(Token = "0x6005E25")]
    [Address(RVA = "0x1FD53E0", Offset = "0x1FD3DE0", VA = "0x181FD53E0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E25 token=0x6005E25 RVA=0x1FD53E0");
    }

    [Token(Token = "0x6005E26")]
    [Address(RVA = "0x1FD56C0", Offset = "0x1FD40C0", VA = "0x181FD56C0")]
    public void SetMuzzleActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E26 token=0x6005E26 RVA=0x1FD56C0");
    }

    [Token(Token = "0x6005E27")]
    [Address(RVA = "0x1FD56D0", Offset = "0x1FD40D0", VA = "0x181FD56D0")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E27 token=0x6005E27 RVA=0x1FD56D0");
    }

    [Token(Token = "0x6005E28")]
    [Address(RVA = "0x1FD57A0", Offset = "0x1FD41A0", VA = "0x181FD57A0")]
    public void ManualLateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E28 token=0x6005E28 RVA=0x1FD57A0");
    }

    [Token(Token = "0x6005E29")]
    [Address(RVA = "0x1FD5960", Offset = "0x1FD4360", VA = "0x181FD5960", Slot = "5")]
    protected override void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E29 token=0x6005E29 RVA=0x1FD5960");
    }

    [Token(Token = "0x6005E2A")]
    [Address(RVA = "0x1FD5B80", Offset = "0x1FD4580", VA = "0x181FD5B80")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E2A token=0x6005E2A RVA=0x1FD5B80");
    }

    [Token(Token = "0x6005E2B")]
    [Address(RVA = "0x1FD5E30", Offset = "0x1FD4830", VA = "0x181FD5E30")]
    public void SetT(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E2B token=0x6005E2B RVA=0x1FD5E30");
    }

    [Token(Token = "0x6005E2C")]
    [Address(RVA = "0x1FD6090", Offset = "0x1FD4A90", VA = "0x181FD6090")]
    public void LauncherShot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E2C token=0x6005E2C RVA=0x1FD6090");
    }

    [Token(Token = "0x6005E2D")]
    [Address(RVA = "0x1FD6110", Offset = "0x1FD4B10", VA = "0x181FD6110")]
    public void Shot(bool isVisible = true, float sqrCameraDistance = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E2D token=0x6005E2D RVA=0x1FD6110");
    }

    [Token(Token = "0x6005E2E")]
    [Address(RVA = "0x1FD6A20", Offset = "0x1FD5420", VA = "0x181FD6A20", Slot = "6")]
    private void IMuzzleParticlePivot_002EPlay(EMuzzleParticlePivot pivot, Transform pTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E2E token=0x6005E2E RVA=0x1FD6A20");
    }

    [Token(Token = "0x6005E2F")]
    [Address(RVA = "0x1FD6FB0", Offset = "0x1FD59B0", VA = "0x181FD6FB0", Slot = "7")]
    private void ISparksEmitter_002EEmit(
        Vector3 position,
        Vector3 velocity,
        float time,
        float gravity,
        float drag,
        float lifeTime,
        byte emission,
        byte size,
        byte turbulence,
        byte frequency
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E2F token=0x6005E2F RVA=0x1FD6FB0");
    }

    [Token(Token = "0x6005E30")]
    [Address(RVA = "0x1FD70F0", Offset = "0x1FD5AF0", VA = "0x181FD70F0", Slot = "8")]
    private void IFumeEmitter_002EEmit(Vector3 position, Vector3 velocity, float size, float lifetime, Color32 color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E30 token=0x6005E30 RVA=0x1FD70F0");
    }

    [Token(Token = "0x6005E31")]
    [Address(RVA = "0x1FD7360", Offset = "0x1FD5D60", VA = "0x181FD7360", Slot = "9")]
    private void IHeatHazeEmitter_002EEmit(Vector3 position, float rotation, Vector3 velocity, float size, float lifetime, Color32 color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E31 token=0x6005E31 RVA=0x1FD7360");
    }

    [Token(Token = "0x6005E32")]
    [Address(RVA = "0x1FD7590", Offset = "0x1FD5F90", VA = "0x181FD7590")]
    public void UpdateJetsAndFumes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E32 token=0x6005E32 RVA=0x1FD7590");
    }

    [Token(Token = "0x6005E33")]
    private T[] FindEffects<T>()
        where T : MonoBehaviour
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E33 token=0x6005E33 RVA=unavailable");
    }

    [Token(Token = "0x6005E34")]
    [Address(RVA = "0x1FD8570", Offset = "0x1FD6F70", VA = "0x181FD8570")]
    private void UpdateMuzzleEffectsValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E34 token=0x6005E34 RVA=0x1FD8570");
    }

    [Token(Token = "0x6005E35")]
    [Address(RVA = "0x1FD8780", Offset = "0x1FD7180", VA = "0x181FD8780")]
    public void LateUpdateMuzzleEffectsValues(Camera cam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E35 token=0x6005E35 RVA=0x1FD8780");
    }

    [Token(Token = "0x6005E36")]
    [Address(RVA = "0x1FD8970", Offset = "0x1FD7370", VA = "0x181FD8970")]
    private void LateUpdateLights(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E36 token=0x6005E36 RVA=0x1FD8970");
    }

    [Token(Token = "0x6005E37")]
    [Address(RVA = "0x1FD8AA0", Offset = "0x1FD74A0", VA = "0x181FD8AA0")]
    private void MuzzleEffectsClear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E37 token=0x6005E37 RVA=0x1FD8AA0");
    }

    [Token(Token = "0x6005E38")]
    [Address(RVA = "0x1FD8C00", Offset = "0x1FD7600", VA = "0x181FD8C00")]
    internal void UpdateLights()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E38 token=0x6005E38 RVA=0x1FD8C00");
    }

    [Token(Token = "0x6005E39")]
    [Address(RVA = "0x1FD94D0", Offset = "0x1FD7ED0", VA = "0x181FD94D0")]
    public MuzzleManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E39 token=0x6005E39 RVA=0x1FD94D0");
    }

    [Token(Token = "0x6005E3A")]
    [Address(RVA = "0x1FD96B0", Offset = "0x1FD80B0", VA = "0x181FD96B0")]
    static MuzzleManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E3A token=0x6005E3A RVA=0x1FD96B0");
    }
}
