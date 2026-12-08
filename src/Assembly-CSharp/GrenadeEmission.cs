// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E07")]
public class GrenadeEmission : MonoBehaviour
{
    [Token(Token = "0x2000E08")]
    private class PSMaterial
    {
        [Token(Token = "0x4005583")]
        [FieldOffset(Offset = "0x10")]
        public ParticleSystem ParticleSystem;

        [Token(Token = "0x4005584")]
        [FieldOffset(Offset = "0x18")]
        public Material Material;

        [Token(Token = "0x6005F9C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PSMaterial()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F9C token=0x6005F9C RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2000E09")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4005585")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4005586")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ParticleSystem, bool> _003C_003E9__55_0;

        [Token(Token = "0x6005F9D")]
        [Address(RVA = "0x20031F0", Offset = "0x2001BF0", VA = "0x1820031F0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F9D token=0x6005F9D RVA=0x20031F0");
        }

        [Token(Token = "0x6005F9E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F9E token=0x6005F9E RVA=0x6C2000");
        }

        [Token(Token = "0x6005F9F")]
        [Address(RVA = "0x2003290", Offset = "0x2001C90", VA = "0x182003290")]
        internal bool _003CRemoval_003Eb__55_0(ParticleSystem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F9F token=0x6005F9F RVA=0x2003290");
        }
    }

    [Token(Token = "0x2000E0A")]
    [CompilerGenerated]
    private sealed class _003CEmitFillSystem_003Ed__49 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4005587")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4005588")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4005589")]
        [FieldOffset(Offset = "0x20")]
        public GrenadeEmission _003C_003E4__this;

        [Token(Token = "0x400558A")]
        [FieldOffset(Offset = "0x28")]
        private float _003CgroundDepenetration_003E5__2;

        [Token(Token = "0x400558B")]
        [FieldOffset(Offset = "0x30")]
        private Vector3[] _003C_003E7__wrap2;

        [Token(Token = "0x400558C")]
        [FieldOffset(Offset = "0x38")]
        private int _003C_003E7__wrap3;

        [Token(Token = "0x17000ED0")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6005FA3")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FA3 token=0x6005FA3 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000ED1")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6005FA5")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FA5 token=0x6005FA5 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6005FA0")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CEmitFillSystem_003Ed__49(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FA0 token=0x6005FA0 RVA=0x6C2010");
        }

        [Token(Token = "0x6005FA1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FA1 token=0x6005FA1 RVA=0x6C2000");
        }

        [Token(Token = "0x6005FA2")]
        [Address(RVA = "0x2003330", Offset = "0x2001D30", VA = "0x182003330", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FA2 token=0x6005FA2 RVA=0x2003330");
        }

        [Token(Token = "0x6005FA4")]
        [Address(RVA = "0x2004420", Offset = "0x2002E20", VA = "0x182004420", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FA4 token=0x6005FA4 RVA=0x2004420");
        }
    }

    [Token(Token = "0x2000E0B")]
    [CompilerGenerated]
    private sealed class _003CRemoval_003Ed__55 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400558D")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400558E")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400558F")]
        [FieldOffset(Offset = "0x20")]
        public float delay;

        [Token(Token = "0x4005590")]
        [FieldOffset(Offset = "0x24")]
        public float refreshRate;

        [Token(Token = "0x4005591")]
        [FieldOffset(Offset = "0x28")]
        public GrenadeEmission _003C_003E4__this;

        [Token(Token = "0x17000ED2")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6005FA9")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FA9 token=0x6005FA9 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000ED3")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6005FAB")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FAB token=0x6005FAB RVA=0x765DD0"); }
        }

        [Token(Token = "0x6005FA6")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CRemoval_003Ed__55(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FA6 token=0x6005FA6 RVA=0x6C2010");
        }

        [Token(Token = "0x6005FA7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FA7 token=0x6005FA7 RVA=0x6C2000");
        }

        [Token(Token = "0x6005FA8")]
        [Address(RVA = "0x2004460", Offset = "0x2002E60", VA = "0x182004460", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FA8 token=0x6005FA8 RVA=0x2004460");
        }

        [Token(Token = "0x6005FAA")]
        [Address(RVA = "0x20048A0", Offset = "0x20032A0", VA = "0x1820048A0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FAA token=0x6005FAA RVA=0x20048A0");
        }
    }

    [Token(Token = "0x2000E0C")]
    [CompilerGenerated]
    private sealed class _003CStopFill_003Ed__50 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4005592")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4005593")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4005594")]
        [FieldOffset(Offset = "0x20")]
        public int time;

        [Token(Token = "0x4005595")]
        [FieldOffset(Offset = "0x28")]
        public GrenadeEmission _003C_003E4__this;

        [Token(Token = "0x17000ED4")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6005FAF")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FAF token=0x6005FAF RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000ED5")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6005FB1")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FB1 token=0x6005FB1 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6005FAC")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CStopFill_003Ed__50(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FAC token=0x6005FAC RVA=0x6C2010");
        }

        [Token(Token = "0x6005FAD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FAD token=0x6005FAD RVA=0x6C2000");
        }

        [Token(Token = "0x6005FAE")]
        [Address(RVA = "0x20048E0", Offset = "0x20032E0", VA = "0x1820048E0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FAE token=0x6005FAE RVA=0x20048E0");
        }

        [Token(Token = "0x6005FB0")]
        [Address(RVA = "0x20049D0", Offset = "0x20033D0", VA = "0x1820049D0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FB0 token=0x6005FB0 RVA=0x20049D0");
        }
    }

    [Token(Token = "0x4005560")]
    private const float START_FADE_OUT_SEC = 0.05f;

    [Token(Token = "0x4005561")]
    private const float LOOP_FADE_OUT_SEC = 1f;

    [Token(Token = "0x4005562")]
    [FieldOffset(Offset = "0x20")]
    private Transform _parent;

    [Token(Token = "0x4005563")]
    [FieldOffset(Offset = "0x28")]
    private Vector3 _offset;

    [Token(Token = "0x4005564")]
    [FieldOffset(Offset = "0x38")]
    private string _poolName;

    [Token(Token = "0x4005565")]
    [FieldOffset(Offset = "0x0")]
    public static bool EnableMBOITEmission;

    [Token(Token = "0x4005566")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private ParticleSystem _particleSystem;

    [Token(Token = "0x4005567")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private ParticleSystem[] _crucialSystems;

    [Token(Token = "0x4005568")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private ParticleSystem _fillSystem;

    [Token(Token = "0x4005569")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private List<ParticleSystem> _otherParticlesSystem;

    [Token(Token = "0x400556A")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private ParticleSystemRenderer[] _particleSystemRenderers;

    [Token(Token = "0x400556B")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private float _defaultStartFillDelay;

    [Token(Token = "0x400556C")]
    [FieldOffset(Offset = "0x6C")]
    [SerializeField]
    private float _startFillSize;

    [Token(Token = "0x400556D")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private float _startFillDistance;

    [Token(Token = "0x400556E")]
    [FieldOffset(Offset = "0x74")]
    private float _startFillDelay;

    [Token(Token = "0x400556F")]
    [FieldOffset(Offset = "0x78")]
    private float _startFillLifeTime;

    [Token(Token = "0x4005570")]
    [FieldOffset(Offset = "0x7C")]
    private bool _isIndoors;

    [Token(Token = "0x4005571")]
    [FieldOffset(Offset = "0x80")]
    [Space]
    [Header("Sound Settings")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _emissionSoundVolume;

    [Token(Token = "0x4005572")]
    [FieldOffset(Offset = "0x84")]
    [SerializeField]
    private float _emissionSoundRolloff;

    [Token(Token = "0x4005573")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private AnimationCurve _spreadCurve;

    [Token(Token = "0x4005574")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private AudioClip _startAudioClip;

    [Token(Token = "0x4005575")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private AudioClip _audioClip;

    [Token(Token = "0x4005576")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private AudioClip _endAudioClip;

    [Token(Token = "0x4005577")]
    [FieldOffset(Offset = "0xA8")]
    [Space]
    [SerializeField]
    private float _removalDelay;

    [Token(Token = "0x4005578")]
    [FieldOffset(Offset = "0xAC")]
    private Vector3 _lastCachedPosition;

    [Token(Token = "0x4005579")]
    [FieldOffset(Offset = "0xB8")]
    private SpatialAudioSequencePlayer _audio;

    [Token(Token = "0x400557A")]
    [FieldOffset(Offset = "0xC0")]
    private List<PSMaterial> _particleSystemsMaterials;

    [Token(Token = "0x400557B")]
    [FieldOffset(Offset = "0xC8")]
    private float _smokeIndoorCoef;

    [Token(Token = "0x400557C")]
    [FieldOffset(Offset = "0xCC")]
    private float _startTime;

    [Token(Token = "0x400557D")]
    [FieldOffset(Offset = "0xD0")]
    [Header("Auto-fill parameters")]
    [SerializeField]
    private ColliderExtrusion _extrusion;

    [Token(Token = "0x400557E")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Vector2[] _startSpeed;

    [Token(Token = "0x400557F")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _indoor;

    [Token(Token = "0x4005580")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _grenadeWorldPositionId;

    [Token(Token = "0x4005581")]
    [FieldOffset(Offset = "0xC")]
    private static readonly Vector3 EmissionOcclusionWorldOffset;

    [Token(Token = "0x4005582")]
    [FieldOffset(Offset = "0xE0")]
    public Action OnRemove;

    [Token(Token = "0x17000ECF")]
    public string PoolName
    {
        [Token(Token = "0x6005F80")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06005F80 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._poolName;
        }
        [Token(Token = "0x6005F81")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F81 token=0x6005F81 RVA=0x72C160"); }
    }

    [Token(Token = "0x6005F82")]
    [Address(RVA = "0x1FFF290", Offset = "0x1FFDC90", VA = "0x181FFF290")]
    public void AttachTo(Transform t, Vector3 offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F82 token=0x6005F82 RVA=0x1FFF290");
    }

    [Token(Token = "0x6005F83")]
    [Address(RVA = "0x1FFF820", Offset = "0x1FFE220", VA = "0x181FFF820")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F83 token=0x6005F83 RVA=0x1FFF820");
    }

    [Token(Token = "0x6005F84")]
    [Address(RVA = "0x1FFFD40", Offset = "0x1FFE740", VA = "0x181FFFD40")]
    private void AddToMBOITOtherParticlesSources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F84 token=0x6005F84 RVA=0x1FFFD40");
    }

    [Token(Token = "0x6005F85")]
    [Address(RVA = "0x1FFFF40", Offset = "0x1FFE940", VA = "0x181FFFF40")]
    public void StartEmission(float prewarm)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F85 token=0x6005F85 RVA=0x1FFFF40");
    }

    [Token(Token = "0x6005F86")]
    [Address(RVA = "0x2000210", Offset = "0x1FFEC10", VA = "0x182000210")]
    public void SetFillParams(float timePastSinceStart, float lifetimeLeft)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F86 token=0x6005F86 RVA=0x2000210");
    }

    [Token(Token = "0x6005F87")]
    [Address(RVA = "0x2000240", Offset = "0x1FFEC40", VA = "0x182000240")]
    public void UpdateExternalForces(bool indoor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F87 token=0x6005F87 RVA=0x2000240");
    }

    [Token(Token = "0x6005F88")]
    [Address(RVA = "0x2000360", Offset = "0x1FFED60", VA = "0x182000360")]
    private void UpdateSmokeCoef(bool indoor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F88 token=0x6005F88 RVA=0x2000360");
    }

    [Token(Token = "0x6005F89")]
    [Address(RVA = "0x20005D0", Offset = "0x1FFEFD0", VA = "0x1820005D0")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F89 token=0x6005F89 RVA=0x20005D0");
    }

    [Token(Token = "0x6005F8A")]
    [Address(RVA = "0x2000E20", Offset = "0x1FFF820", VA = "0x182000E20")]
    private void SetSystemPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F8A token=0x6005F8A RVA=0x2000E20");
    }

    [Token(Token = "0x6005F8B")]
    [Address(RVA = "0x2001200", Offset = "0x1FFFC00", VA = "0x182001200")]
    [ContextMenu("Start Fill")]
    public void StartFill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F8B token=0x6005F8B RVA=0x2001200");
    }

    [Token(Token = "0x6005F8C")]
    [Address(RVA = "0x20013B0", Offset = "0x1FFFDB0", VA = "0x1820013B0")]
    [IteratorStateMachine(typeof(_003CEmitFillSystem_003Ed__49))]
    private IEnumerator EmitFillSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F8C token=0x6005F8C RVA=0x20013B0");
    }

    [Token(Token = "0x6005F8D")]
    [Address(RVA = "0x2001450", Offset = "0x1FFFE50", VA = "0x182001450")]
    [IteratorStateMachine(typeof(_003CStopFill_003Ed__50))]
    private IEnumerator StopFill(int time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F8D token=0x6005F8D RVA=0x2001450");
    }

    [Token(Token = "0x6005F8E")]
    [Address(RVA = "0x2001500", Offset = "0x1FFFF00", VA = "0x182001500")]
    private void AddMaterials()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F8E token=0x6005F8E RVA=0x2001500");
    }

    [Token(Token = "0x6005F8F")]
    [Address(RVA = "0x20017F0", Offset = "0x20001F0", VA = "0x1820017F0")]
    private void Prewarm(float prewarmTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F8F token=0x6005F8F RVA=0x20017F0");
    }

    [Token(Token = "0x6005F90")]
    [Address(RVA = "0x2001880", Offset = "0x2000280", VA = "0x182001880")]
    private void StartAudioSequence()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F90 token=0x6005F90 RVA=0x2001880");
    }

    [Token(Token = "0x6005F91")]
    [Address(RVA = "0x2001C70", Offset = "0x2000670", VA = "0x182001C70")]
    public void StopEmission(Grenade grenade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F91 token=0x6005F91 RVA=0x2001C70");
    }

    [Token(Token = "0x6005F92")]
    [Address(RVA = "0x2001D70", Offset = "0x2000770", VA = "0x182001D70")]
    [IteratorStateMachine(typeof(_003CRemoval_003Ed__55))]
    private IEnumerator Removal(float delay, float refreshRate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F92 token=0x6005F92 RVA=0x2001D70");
    }

    [Token(Token = "0x6005F93")]
    [Address(RVA = "0x2001E30", Offset = "0x2000830", VA = "0x182001E30")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F93 token=0x6005F93 RVA=0x2001E30");
    }

    [Token(Token = "0x6005F94")]
    [Address(RVA = "0x2001E70", Offset = "0x2000870", VA = "0x182001E70")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F94 token=0x6005F94 RVA=0x2001E70");
    }

    [Token(Token = "0x6005F95")]
    [Address(RVA = "0x2002310", Offset = "0x2000D10", VA = "0x182002310")]
    private void TryRemoveParticleSystem(ParticleSystem system, MBOITParticlesManager manager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F95 token=0x6005F95 RVA=0x2002310");
    }

    [Token(Token = "0x6005F96")]
    [Address(RVA = "0x2002460", Offset = "0x2000E60", VA = "0x182002460")]
    public void Stall(Throwable obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F96 token=0x6005F96 RVA=0x2002460");
    }

    [Token(Token = "0x6005F97")]
    [Address(RVA = "0x2002470", Offset = "0x2000E70", VA = "0x182002470")]
    public void Precaution()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F97 token=0x6005F97 RVA=0x2002470");
    }

    [Token(Token = "0x6005F98")]
    [Address(RVA = "0x2002B40", Offset = "0x2001540", VA = "0x182002B40")]
    public void TryAddParticleSystemToMBOIT(ParticleSystem system)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F98 token=0x6005F98 RVA=0x2002B40");
    }

    [Token(Token = "0x6005F99")]
    [Address(RVA = "0x2002D10", Offset = "0x2001710", VA = "0x182002D10")]
    public void EnableRenderers(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F99 token=0x6005F99 RVA=0x2002D10");
    }

    [Token(Token = "0x6005F9A")]
    [Address(RVA = "0x2002E10", Offset = "0x2001810", VA = "0x182002E10")]
    public GrenadeEmission()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F9A token=0x6005F9A RVA=0x2002E10");
    }

    [Token(Token = "0x6005F9B")]
    [Address(RVA = "0x2003120", Offset = "0x2001B20", VA = "0x182003120")]
    static GrenadeEmission()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F9B token=0x6005F9B RVA=0x2003120");
    }
}
