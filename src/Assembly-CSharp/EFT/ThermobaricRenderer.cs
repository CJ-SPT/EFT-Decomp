// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20021C0")]
public class ThermobaricRenderer : MonoBehaviour
{
    [Token(Token = "0x20021C1")]
    public struct ParticleData
    {
        [Token(Token = "0x400C299")]
        [FieldOffset(Offset = "0x0")]
        public ParticleSystem System;

        [Token(Token = "0x400C29A")]
        [FieldOffset(Offset = "0x8")]
        public ParticleSystemRenderer Renderer;

        [Token(Token = "0x400C29B")]
        [FieldOffset(Offset = "0x10")]
        public Material Material;
    }

    [Serializable]
    [Token(Token = "0x20021C2")]
    private struct ParticlesConfig
    {
        [Token(Token = "0x400C29C")]
        [FieldOffset(Offset = "0x0")]
        public ParticleSystem ParticleSystem;

        [Token(Token = "0x400C29D")]
        [FieldOffset(Offset = "0x8")]
        public float InitialDelay;

        [Token(Token = "0x400C29E")]
        [FieldOffset(Offset = "0xC")]
        public bool UseEase;

        [Token(Token = "0x400C29F")]
        [FieldOffset(Offset = "0x10")]
        public float ExpandDuration;
    }

    [Serializable]
    [Token(Token = "0x20021C3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400C2A0")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400C2A1")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Thermobaric.Cell, int> _003C_003E9__32_0;

        [Token(Token = "0x600DA25")]
        [Address(RVA = "0xBCDF60", Offset = "0xBCC960", VA = "0x180BCDF60")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA25 token=0x600DA25 RVA=0xBCDF60");
        }

        [Token(Token = "0x600DA26")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA26 token=0x600DA26 RVA=0x6C2000");
        }

        [Token(Token = "0x600DA27")]
        [Address(RVA = "0xBCE000", Offset = "0xBCCA00", VA = "0x180BCE000")]
        internal int _003CProceedStepByStep_003Eb__32_0(Thermobaric.Cell cell)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA27 token=0x600DA27 RVA=0xBCE000");
        }
    }

    [Token(Token = "0x20021C4")]
    [CompilerGenerated]
    private sealed class _003CProceedParticles_003Ed__31 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400C2A2")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400C2A3")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400C2A4")]
        [FieldOffset(Offset = "0x20")]
        public ParticlesConfig config;

        [Token(Token = "0x400C2A5")]
        [FieldOffset(Offset = "0x38")]
        public HashSet<Thermobaric.Cell> explosionNodes;

        [Token(Token = "0x400C2A6")]
        [FieldOffset(Offset = "0x40")]
        public ParticleSystem ps;

        [Token(Token = "0x400C2A7")]
        [FieldOffset(Offset = "0x48")]
        public ParticleSystem.Particle[] buffer;

        [Token(Token = "0x400C2A8")]
        [FieldOffset(Offset = "0x50")]
        public Vector3 origin;

        [Token(Token = "0x400C2A9")]
        [FieldOffset(Offset = "0x60")]
        public ThermobaricRenderer _003C_003E4__this;

        [Token(Token = "0x400C2AA")]
        [FieldOffset(Offset = "0x68")]
        private float _003CstartTime_003E5__2;

        [Token(Token = "0x400C2AB")]
        [FieldOffset(Offset = "0x6C")]
        private float _003CdeltaTime_003E5__3;

        [Token(Token = "0x17001F0D")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600DA2B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA2B token=0x600DA2B RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001F0E")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600DA2D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA2D token=0x600DA2D RVA=0x765DD0"); }
        }

        [Token(Token = "0x600DA28")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CProceedParticles_003Ed__31(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA28 token=0x600DA28 RVA=0x6C2010");
        }

        [Token(Token = "0x600DA29")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA29 token=0x600DA29 RVA=0x6C2000");
        }

        [Token(Token = "0x600DA2A")]
        [Address(RVA = "0xBCE010", Offset = "0xBCCA10", VA = "0x180BCE010", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA2A token=0x600DA2A RVA=0xBCE010");
        }

        [Token(Token = "0x600DA2C")]
        [Address(RVA = "0xBCE690", Offset = "0xBCD090", VA = "0x180BCE690", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA2C token=0x600DA2C RVA=0xBCE690");
        }
    }

    [Token(Token = "0x20021C5")]
    [CompilerGenerated]
    private sealed class _003CProceedStepByStep_003Ed__32 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400C2AC")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400C2AD")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400C2AE")]
        [FieldOffset(Offset = "0x20")]
        public HashSet<Thermobaric.Cell> nodes;

        [Token(Token = "0x400C2AF")]
        [FieldOffset(Offset = "0x28")]
        public ParticleSystem ps;

        [Token(Token = "0x400C2B0")]
        [FieldOffset(Offset = "0x30")]
        public ParticleSystem.Particle[] buffer;

        [Token(Token = "0x400C2B1")]
        [FieldOffset(Offset = "0x38")]
        public ThermobaricRenderer _003C_003E4__this;

        [Token(Token = "0x400C2B2")]
        [FieldOffset(Offset = "0x40")]
        private HashSet<Thermobaric.Cell> _003CcurrentSet_003E5__2;

        [Token(Token = "0x400C2B3")]
        [FieldOffset(Offset = "0x48")]
        private IEnumerator<IGrouping<int, Thermobaric.Cell>> _003C_003E7__wrap2;

        [Token(Token = "0x400C2B4")]
        [FieldOffset(Offset = "0x50")]
        private int _003Ccount_003E5__4;

        [Token(Token = "0x17001F0F")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600DA32")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA32 token=0x600DA32 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001F10")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600DA34")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA34 token=0x600DA34 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600DA2E")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CProceedStepByStep_003Ed__32(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA2E token=0x600DA2E RVA=0x6C2010");
        }

        [Token(Token = "0x600DA2F")]
        [Address(RVA = "0xBCE6D0", Offset = "0xBCD0D0", VA = "0x180BCE6D0", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA2F token=0x600DA2F RVA=0xBCE6D0");
        }

        [Token(Token = "0x600DA30")]
        [Address(RVA = "0xBCE7A0", Offset = "0xBCD1A0", VA = "0x180BCE7A0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA30 token=0x600DA30 RVA=0xBCE7A0");
        }

        [Token(Token = "0x600DA31")]
        [Address(RVA = "0xBCF3D0", Offset = "0xBCDDD0", VA = "0x180BCF3D0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA31 token=0x600DA31 RVA=0xBCF3D0");
        }

        [Token(Token = "0x600DA33")]
        [Address(RVA = "0xBCF430", Offset = "0xBCDE30", VA = "0x180BCF430", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA33 token=0x600DA33 RVA=0xBCF430");
        }
    }

    [Token(Token = "0x20021C6")]
    [CompilerGenerated]
    private sealed class _003CTargetParticleSystems_003Ed__19
        : IEnumerable<ParticleSystem>,
            IEnumerable,
            IEnumerator<ParticleSystem>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400C2B5")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400C2B6")]
        [FieldOffset(Offset = "0x18")]
        private ParticleSystem _003C_003E2__current;

        [Token(Token = "0x400C2B7")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400C2B8")]
        [FieldOffset(Offset = "0x28")]
        public ThermobaricRenderer _003C_003E4__this;

        [Token(Token = "0x400C2B9")]
        [FieldOffset(Offset = "0x30")]
        private ParticlesConfig[] _003C_003E7__wrap1;

        [Token(Token = "0x400C2BA")]
        [FieldOffset(Offset = "0x38")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x17001F11")]
        private ParticleSystem System_002ECollections_002EGeneric_002EIEnumerator_003CUnityEngine_002EParticleSystem_003E_002ECurrent
        {
            [Token(Token = "0x600DA38")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA38 token=0x600DA38 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001F12")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600DA3A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA3A token=0x600DA3A RVA=0x765DD0"); }
        }

        [Token(Token = "0x600DA35")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CTargetParticleSystems_003Ed__19(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA35 token=0x600DA35 RVA=0x76B320");
        }

        [Token(Token = "0x600DA36")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA36 token=0x600DA36 RVA=0x6C2000");
        }

        [Token(Token = "0x600DA37")]
        [Address(RVA = "0xBCF470", Offset = "0xBCDE70", VA = "0x180BCF470", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA37 token=0x600DA37 RVA=0xBCF470");
        }

        [Token(Token = "0x600DA39")]
        [Address(RVA = "0xBCF610", Offset = "0xBCE010", VA = "0x180BCF610", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA39 token=0x600DA39 RVA=0xBCF610");
        }

        [Token(Token = "0x600DA3B")]
        [Address(RVA = "0xBCF650", Offset = "0xBCE050", VA = "0x180BCF650", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<ParticleSystem> System_002ECollections_002EGeneric_002EIEnumerable_003CUnityEngine_002EParticleSystem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA3B token=0x600DA3B RVA=0xBCF650");
        }

        [Token(Token = "0x600DA3C")]
        [Address(RVA = "0xBCF650", Offset = "0xBCE050", VA = "0x180BCF650", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA3C token=0x600DA3C RVA=0xBCF650");
        }
    }

    [Token(Token = "0x400C28C")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _indoorParamId;

    [Token(Token = "0x400C28D")]
    [FieldOffset(Offset = "0x20")]
    private float _indoorParam;

    [Token(Token = "0x400C28E")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private ParticlesConfig[] _controlledSystems;

    [Token(Token = "0x400C28F")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private ParticleSystem _debugPS;

    [Token(Token = "0x400C290")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private ParticleSystem[] _explosionCenters;

    [Token(Token = "0x400C291")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private bool _debug;

    [Token(Token = "0x400C292")]
    [FieldOffset(Offset = "0x41")]
    [SerializeField]
    private bool _debugStepByStep;

    [Token(Token = "0x400C293")]
    [FieldOffset(Offset = "0x48")]
    private HashSet<Thermobaric.Cell> _cellsBuffer;

    [Token(Token = "0x400C294")]
    [FieldOffset(Offset = "0x50")]
    private Dictionary<ParticleSystem, ParticleSystem.Particle[]> _buffers;

    [Token(Token = "0x400C295")]
    [FieldOffset(Offset = "0x58")]
    private Dictionary<ParticleSystem, ParticlesConfig> _particlesConfigs;

    [Token(Token = "0x400C296")]
    [FieldOffset(Offset = "0x60")]
    private ParticleData[] _particleData;

    [Token(Token = "0x400C297")]
    [FieldOffset(Offset = "0x8")]
    public static ThermobaricRenderer Instance;

    [Token(Token = "0x400C298")]
    [FieldOffset(Offset = "0x68")]
    private Vector3 _position;

    [Token(Token = "0x17001F0C")]
    public bool IsDebug
    {
        [Token(Token = "0x600DA12")]
        [Address(RVA = "0xBCAE70", Offset = "0xBC9870", VA = "0x180BCAE70")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA12 token=0x600DA12 RVA=0xBCAE70"); }
    }

    [Token(Token = "0x600DA13")]
    [Address(RVA = "0xBCAE80", Offset = "0xBC9880", VA = "0x180BCAE80")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA13 token=0x600DA13 RVA=0xBCAE80");
    }

    [Token(Token = "0x600DA14")]
    [Address(RVA = "0xBCAF70", Offset = "0xBC9970", VA = "0x180BCAF70")]
    private void InitializeParticleData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA14 token=0x600DA14 RVA=0xBCAF70");
    }

    [Token(Token = "0x600DA15")]
    [Address(RVA = "0xBCB390", Offset = "0xBC9D90", VA = "0x180BCB390")]
    [IteratorStateMachine(typeof(_003CTargetParticleSystems_003Ed__19))]
    private IEnumerable<ParticleSystem> TargetParticleSystems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA15 token=0x600DA15 RVA=0xBCB390");
    }

    [Token(Token = "0x600DA16")]
    [Address(RVA = "0xBCB440", Offset = "0xBC9E40", VA = "0x180BCB440")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA16 token=0x600DA16 RVA=0xBCB440");
    }

    [Token(Token = "0x600DA17")]
    [Address(RVA = "0xBCB8B0", Offset = "0xBCA2B0", VA = "0x180BCB8B0")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA17 token=0x600DA17 RVA=0xBCB8B0");
    }

    [Token(Token = "0x600DA18")]
    [Address(RVA = "0xBCBAA0", Offset = "0xBCA4A0", VA = "0x180BCBAA0")]
    [ContextMenu("TestPush")]
    private void TestPush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA18 token=0x600DA18 RVA=0xBCBAA0");
    }

    [Token(Token = "0x600DA19")]
    [Address(RVA = "0xBCBF40", Offset = "0xBCA940", VA = "0x180BCBF40")]
    public void Push(IEnumerable<Vector3> explosionPositions, Vector3 explosionCenter, Vector3 forward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA19 token=0x600DA19 RVA=0xBCBF40");
    }

    [Token(Token = "0x600DA1A")]
    [Address(RVA = "0xBCC310", Offset = "0xBCAD10", VA = "0x180BCC310")]
    public void Push(HashSet<Thermobaric.Cell> explosionNodes, Vector3 explosionCenter, Vector3 forward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA1A token=0x600DA1A RVA=0xBCC310");
    }

    [Token(Token = "0x600DA1B")]
    [Address(RVA = "0xBCD0A0", Offset = "0xBCBAA0", VA = "0x180BCD0A0")]
    public void UpdateIndoorAttenuation(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA1B token=0x600DA1B RVA=0xBCD0A0");
    }

    [Token(Token = "0x600DA1C")]
    [Address(RVA = "0xBCD220", Offset = "0xBCBC20", VA = "0x180BCD220")]
    private void UpdateIndoorAttenuation(ParticleData[] particleData, bool indoor, bool instant = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA1C token=0x600DA1C RVA=0xBCD220");
    }

    [Token(Token = "0x600DA1D")]
    [Address(RVA = "0xBCD450", Offset = "0xBCBE50", VA = "0x180BCD450")]
    public void TryAddToMBOITParticleManager(ParticleData[] containers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA1D token=0x600DA1D RVA=0xBCD450");
    }

    [Token(Token = "0x600DA1E")]
    [Address(RVA = "0xBCD590", Offset = "0xBCBF90", VA = "0x180BCD590")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA1E token=0x600DA1E RVA=0xBCD590");
    }

    [Token(Token = "0x600DA1F")]
    [Address(RVA = "0xBCD6E0", Offset = "0xBCC0E0", VA = "0x180BCD6E0")]
    private void TryRemoveFromMBOITParticleManager(ParticleData[] containers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA1F token=0x600DA1F RVA=0xBCD6E0");
    }

    [Token(Token = "0x600DA20")]
    [Address(RVA = "0xBCD820", Offset = "0xBCC220", VA = "0x180BCD820")]
    private static float EaseOutExpo(float start, float end, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA20 token=0x600DA20 RVA=0xBCD820");
    }

    [Token(Token = "0x600DA21")]
    [Address(RVA = "0xBCD880", Offset = "0xBCC280", VA = "0x180BCD880")]
    [IteratorStateMachine(typeof(_003CProceedParticles_003Ed__31))]
    private IEnumerator ProceedParticles(
        Vector3 origin,
        HashSet<Thermobaric.Cell> explosionNodes,
        ParticleSystem ps,
        ParticleSystem.Particle[] buffer,
        ParticlesConfig config
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA21 token=0x600DA21 RVA=0xBCD880");
    }

    [Token(Token = "0x600DA22")]
    [Address(RVA = "0xBCDAB0", Offset = "0xBCC4B0", VA = "0x180BCDAB0")]
    [IteratorStateMachine(typeof(_003CProceedStepByStep_003Ed__32))]
    private IEnumerator ProceedStepByStep(HashSet<Thermobaric.Cell> nodes, ParticleSystem ps, ParticleSystem.Particle[] buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA22 token=0x600DA22 RVA=0xBCDAB0");
    }

    [Token(Token = "0x600DA23")]
    [Address(RVA = "0xBCDC70", Offset = "0xBCC670", VA = "0x180BCDC70")]
    public ThermobaricRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA23 token=0x600DA23 RVA=0xBCDC70");
    }

    [Token(Token = "0x600DA24")]
    [Address(RVA = "0xBCDF00", Offset = "0xBCC900", VA = "0x180BCDF00")]
    static ThermobaricRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA24 token=0x600DA24 RVA=0xBCDF00");
    }
}
