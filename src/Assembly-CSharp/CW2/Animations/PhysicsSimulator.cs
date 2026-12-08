// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace CW2.Animations;

[Token(Token = "0x2001025")]
public class PhysicsSimulator : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2001026")]
    public class RandomDevice
    {
        [Token(Token = "0x4006487")]
        [FieldOffset(Offset = "0x10")]
        public float Frequency;

        [Token(Token = "0x4006488")]
        [FieldOffset(Offset = "0x14")]
        public float Intensity;

        [Token(Token = "0x4006489")]
        [FieldOffset(Offset = "0x18")]
        public float IntensityShift;

        [Token(Token = "0x400648A")]
        [FieldOffset(Offset = "0x1C")]
        public float TimeShift;

        [Token(Token = "0x400648B")]
        [FieldOffset(Offset = "0x20")]
        public bool RandomTimeShift;

        [Token(Token = "0x400648C")]
        [FieldOffset(Offset = "0x21")]
        public bool SmoothStart;

        [Token(Token = "0x400648D")]
        [FieldOffset(Offset = "0x28")]
        public Val ValueConfiguration;

        [Token(Token = "0x400648E")]
        [FieldOffset(Offset = "0x30")]
        private float _rndSeed;

        [Token(Token = "0x400648F")]
        [FieldOffset(Offset = "0x34")]
        private float _startT;

        [Token(Token = "0x6006C15")]
        [Address(RVA = "0x217F270", Offset = "0x217DC70", VA = "0x18217F270")]
        public void Initialize()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C15 token=0x6006C15 RVA=0x217F270");
        }

        [Token(Token = "0x6006C16")]
        [Address(RVA = "0x217F330", Offset = "0x217DD30", VA = "0x18217F330")]
        public void Process(PhysicsSimulator physicsSimulator)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C16 token=0x6006C16 RVA=0x217F330");
        }

        [Token(Token = "0x6006C17")]
        [Address(RVA = "0x1E40730", Offset = "0x1E3F130", VA = "0x181E40730")]
        public RandomDevice()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C17 token=0x6006C17 RVA=0x1E40730");
        }
    }

    [Serializable]
    [Token(Token = "0x2001027")]
    public class CurveDevice
    {
        [Token(Token = "0x4006490")]
        [FieldOffset(Offset = "0x10")]
        public AnimationCurve Curve;

        [Token(Token = "0x4006491")]
        [FieldOffset(Offset = "0x18")]
        public float Frequency;

        [Token(Token = "0x4006492")]
        [FieldOffset(Offset = "0x1C")]
        public float Intensity;

        [Token(Token = "0x4006493")]
        [FieldOffset(Offset = "0x20")]
        public float TimeShift;

        [Token(Token = "0x4006494")]
        [FieldOffset(Offset = "0x24")]
        public float IntensityShift;

        [Token(Token = "0x4006495")]
        [FieldOffset(Offset = "0x28")]
        public Val ValueConfiguration;

        [Token(Token = "0x6006C18")]
        [Address(RVA = "0x217F4B0", Offset = "0x217DEB0", VA = "0x18217F4B0")]
        public void Initialize()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C18 token=0x6006C18 RVA=0x217F4B0");
        }

        [Token(Token = "0x6006C19")]
        [Address(RVA = "0x217F4D0", Offset = "0x217DED0", VA = "0x18217F4D0")]
        public void Process(PhysicsSimulator physicsSimulator)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C19 token=0x6006C19 RVA=0x217F4D0");
        }

        [Token(Token = "0x6006C1A")]
        [Address(RVA = "0x1E2D660", Offset = "0x1E2C060", VA = "0x181E2D660")]
        public CurveDevice()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C1A token=0x6006C1A RVA=0x1E2D660");
        }
    }

    [Serializable]
    [Token(Token = "0x2001028")]
    public class InputDevice
    {
        [Token(Token = "0x4006496")]
        [FieldOffset(Offset = "0x10")]
        public string AxisName;

        [Token(Token = "0x4006497")]
        [FieldOffset(Offset = "0x18")]
        public float Intensity;

        [Token(Token = "0x4006498")]
        [FieldOffset(Offset = "0x1C")]
        public float IntensityShift;

        [Token(Token = "0x4006499")]
        [FieldOffset(Offset = "0x20")]
        public Val ValueConfiguration;

        [Token(Token = "0x6006C1B")]
        [Address(RVA = "0x217F600", Offset = "0x217E000", VA = "0x18217F600")]
        public void Initialize()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C1B token=0x6006C1B RVA=0x217F600");
        }

        [Token(Token = "0x6006C1C")]
        [Address(RVA = "0x217F620", Offset = "0x217E020", VA = "0x18217F620")]
        public void Process(PhysicsSimulator physicsSimulator)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C1C token=0x6006C1C RVA=0x217F620");
        }

        [Token(Token = "0x6006C1D")]
        [Address(RVA = "0x926580", Offset = "0x924F80", VA = "0x180926580")]
        public InputDevice()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C1D token=0x6006C1D RVA=0x926580");
        }
    }

    [Serializable]
    [Token(Token = "0x2001029")]
    public class ScriptValueDevice
    {
        [Token(Token = "0x400649A")]
        [FieldOffset(Offset = "0x10")]
        public string ValueName;

        [Token(Token = "0x400649B")]
        [FieldOffset(Offset = "0x18")]
        public float Intensity;

        [Token(Token = "0x400649C")]
        [FieldOffset(Offset = "0x1C")]
        public float IntensityShift;

        [Token(Token = "0x400649D")]
        [FieldOffset(Offset = "0x20")]
        public Val ValueConfiguration;

        [Token(Token = "0x6006C1E")]
        [Address(RVA = "0x217F600", Offset = "0x217E000", VA = "0x18217F600")]
        public void Initialize()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C1E token=0x6006C1E RVA=0x217F600");
        }

        [Token(Token = "0x6006C1F")]
        [Address(RVA = "0x217F680", Offset = "0x217E080", VA = "0x18217F680")]
        public void Add(PhysicsSimulator physicsSimulator, float value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C1F token=0x6006C1F RVA=0x217F680");
        }

        [Token(Token = "0x6006C20")]
        [Address(RVA = "0x926580", Offset = "0x924F80", VA = "0x180926580")]
        public ScriptValueDevice()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C20 token=0x6006C20 RVA=0x926580");
        }
    }

    [Serializable]
    [Token(Token = "0x200102A")]
    public class UnityValueDevice
    {
        [Token(Token = "0x200102B")]
        public enum Values
        {
            [Token(Token = "0x40064A4")]
            MousePosX,

            [Token(Token = "0x40064A5")]
            MousePosY,
        }

        [Serializable]
        [Token(Token = "0x200102C")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x40064A6")]
            [FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x6006C25")]
            [Address(RVA = "0x217F960", Offset = "0x217E360", VA = "0x18217F960")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C25 token=0x6006C25 RVA=0x217F960");
            }

            [Token(Token = "0x6006C26")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C26 token=0x6006C26 RVA=0x6C2000");
            }

            [Token(Token = "0x6006C27")]
            [Address(RVA = "0x217FA00", Offset = "0x217E400", VA = "0x18217FA00")]
            internal float _003C_002Ecctor_003Eb__6_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C27 token=0x6006C27 RVA=0x217FA00");
            }

            [Token(Token = "0x6006C28")]
            [Address(RVA = "0x217FAD0", Offset = "0x217E4D0", VA = "0x18217FAD0")]
            internal float _003C_002Ecctor_003Eb__6_1()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C28 token=0x6006C28 RVA=0x217FAD0");
            }
        }

        [Token(Token = "0x400649E")]
        [FieldOffset(Offset = "0x10")]
        public Values ValueType;

        [Token(Token = "0x400649F")]
        [FieldOffset(Offset = "0x14")]
        public float Intensity;

        [Token(Token = "0x40064A0")]
        [FieldOffset(Offset = "0x18")]
        public float IntensityShift;

        [Token(Token = "0x40064A1")]
        [FieldOffset(Offset = "0x20")]
        public Val ValueConfiguration;

        [Token(Token = "0x40064A2")]
        [FieldOffset(Offset = "0x0")]
        private static Func<float>[] _values;

        [Token(Token = "0x6006C21")]
        [Address(RVA = "0x217F600", Offset = "0x217E000", VA = "0x18217F600")]
        public void Initialize()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C21 token=0x6006C21 RVA=0x217F600");
        }

        [Token(Token = "0x6006C22")]
        [Address(RVA = "0x217F6B0", Offset = "0x217E0B0", VA = "0x18217F6B0")]
        static UnityValueDevice()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C22 token=0x6006C22 RVA=0x217F6B0");
        }

        [Token(Token = "0x6006C23")]
        [Address(RVA = "0x217F890", Offset = "0x217E290", VA = "0x18217F890")]
        public void Process(PhysicsSimulator physicsSimulator)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C23 token=0x6006C23 RVA=0x217F890");
        }

        [Token(Token = "0x6006C24")]
        [Address(RVA = "0xEDE9F0", Offset = "0xEDD3F0", VA = "0x180EDE9F0")]
        public UnityValueDevice()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C24 token=0x6006C24 RVA=0xEDE9F0");
        }
    }

    [Serializable]
    [Token(Token = "0x200102D")]
    public class Spring
    {
        [Token(Token = "0x40064A7")]
        [FieldOffset(Offset = "0x10")]
        [HideInInspector]
        public Vector3 Zero;

        [Token(Token = "0x40064A8")]
        [FieldOffset(Offset = "0x1C")]
        public float ReturnSpeed;

        [Token(Token = "0x40064A9")]
        [FieldOffset(Offset = "0x20")]
        public float Damping;

        [Token(Token = "0x40064AA")]
        [FieldOffset(Offset = "0x24")]
        public Vector3 Min;

        [Token(Token = "0x40064AB")]
        [FieldOffset(Offset = "0x30")]
        public Vector3 Max;

        [Token(Token = "0x40064AC")]
        [FieldOffset(Offset = "0x3C")]
        public float VelocityMax;

        [Token(Token = "0x6006C29")]
        [Address(RVA = "0x217FBA0", Offset = "0x217E5A0", VA = "0x18217FBA0")]
        public void FixedUpdate(ref Vector3 velocity, ref Vector3 current)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C29 token=0x6006C29 RVA=0x217FBA0");
        }

        [Token(Token = "0x6006C2A")]
        [Address(RVA = "0x217FD40", Offset = "0x217E740", VA = "0x18217FD40")]
        private static Vector3 Limit(Vector3 vec, float limit)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C2A token=0x6006C2A RVA=0x217FD40");
        }

        [Token(Token = "0x6006C2B")]
        [Address(RVA = "0x217FDD0", Offset = "0x217E7D0", VA = "0x18217FDD0")]
        public Spring()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C2B token=0x6006C2B RVA=0x217FDD0");
        }
    }

    [Serializable]
    [Token(Token = "0x200102E")]
    public class Val
    {
        [Token(Token = "0x200102F")]
        public enum TargetType
        {
            [Token(Token = "0x40064B8")]
            Position,

            [Token(Token = "0x40064B9")]
            PositionVelocity,

            [Token(Token = "0x40064BA")]
            Rotation,

            [Token(Token = "0x40064BB")]
            RotationVelocity,
        }

        [Token(Token = "0x2001030")]
        public enum ComponentType
        {
            [Token(Token = "0x40064BD")]
            X,

            [Token(Token = "0x40064BE")]
            Y,

            [Token(Token = "0x40064BF")]
            Z,
        }

        [Token(Token = "0x2001031")]
        public enum OperationType
        {
            [Token(Token = "0x40064C1")]
            Set,

            [Token(Token = "0x40064C2")]
            Add,

            [Token(Token = "0x40064C3")]
            Mult,

            [Token(Token = "0x40064C4")]
            Clamp,

            [Token(Token = "0x40064C5")]
            Min,

            [Token(Token = "0x40064C6")]
            Max,
        }

        [Serializable]
        [Token(Token = "0x2001032")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x40064C7")]
            [FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x6006C30")]
            [Address(RVA = "0x2180A10", Offset = "0x217F410", VA = "0x182180A10")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C30 token=0x6006C30 RVA=0x2180A10");
            }

            [Token(Token = "0x6006C31")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C31 token=0x6006C31 RVA=0x6C2000");
            }

            [Token(Token = "0x6006C32")]
            [Address(RVA = "0x1DD19B0", Offset = "0x1DD03B0", VA = "0x181DD19B0")]
            internal float _003C_002Ecctor_003Eb__10_0(float f, float f1)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C32 token=0x6006C32 RVA=0x1DD19B0");
            }

            [Token(Token = "0x6006C33")]
            [Address(RVA = "0x1D96310", Offset = "0x1D94D10", VA = "0x181D96310")]
            internal float _003C_002Ecctor_003Eb__10_1(float f, float f1)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C33 token=0x6006C33 RVA=0x1D96310");
            }

            [Token(Token = "0x6006C34")]
            [Address(RVA = "0x2180AB0", Offset = "0x217F4B0", VA = "0x182180AB0")]
            internal float _003C_002Ecctor_003Eb__10_2(float f, float f1)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C34 token=0x6006C34 RVA=0x2180AB0");
            }

            [Token(Token = "0x6006C35")]
            [Address(RVA = "0x2180AC0", Offset = "0x217F4C0", VA = "0x182180AC0")]
            internal float _003C_002Ecctor_003Eb__10_3(float f, float f1)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C35 token=0x6006C35 RVA=0x2180AC0");
            }

            [Token(Token = "0x6006C36")]
            [Address(RVA = "0x2180AE0", Offset = "0x217F4E0", VA = "0x182180AE0")]
            internal Vector3 _003C_002Ecctor_003Eb__10_4(PhysicsSimulator s)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C36 token=0x6006C36 RVA=0x2180AE0");
            }

            [Token(Token = "0x6006C37")]
            [Address(RVA = "0x2180B10", Offset = "0x217F510", VA = "0x182180B10")]
            internal Vector3 _003C_002Ecctor_003Eb__10_5(PhysicsSimulator s)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C37 token=0x6006C37 RVA=0x2180B10");
            }

            [Token(Token = "0x6006C38")]
            [Address(RVA = "0x2180B40", Offset = "0x217F540", VA = "0x182180B40")]
            internal Vector3 _003C_002Ecctor_003Eb__10_6(PhysicsSimulator s)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C38 token=0x6006C38 RVA=0x2180B40");
            }

            [Token(Token = "0x6006C39")]
            [Address(RVA = "0x2180B70", Offset = "0x217F570", VA = "0x182180B70")]
            internal Vector3 _003C_002Ecctor_003Eb__10_7(PhysicsSimulator s)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C39 token=0x6006C39 RVA=0x2180B70");
            }

            [Token(Token = "0x6006C3A")]
            [Address(RVA = "0x2180BA0", Offset = "0x217F5A0", VA = "0x182180BA0")]
            internal void _003C_002Ecctor_003Eb__10_8(PhysicsSimulator s, Vector3 v)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C3A token=0x6006C3A RVA=0x2180BA0");
            }

            [Token(Token = "0x6006C3B")]
            [Address(RVA = "0x2180BD0", Offset = "0x217F5D0", VA = "0x182180BD0")]
            internal void _003C_002Ecctor_003Eb__10_9(PhysicsSimulator s, Vector3 v)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C3B token=0x6006C3B RVA=0x2180BD0");
            }

            [Token(Token = "0x6006C3C")]
            [Address(RVA = "0x2180C00", Offset = "0x217F600", VA = "0x182180C00")]
            internal void _003C_002Ecctor_003Eb__10_10(PhysicsSimulator s, Vector3 v)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C3C token=0x6006C3C RVA=0x2180C00");
            }

            [Token(Token = "0x6006C3D")]
            [Address(RVA = "0x2180C30", Offset = "0x217F630", VA = "0x182180C30")]
            internal void _003C_002Ecctor_003Eb__10_11(PhysicsSimulator s, Vector3 v)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C3D token=0x6006C3D RVA=0x2180C30");
            }
        }

        [Token(Token = "0x40064AD")]
        [FieldOffset(Offset = "0x10")]
        public TargetType Target;

        [Token(Token = "0x40064AE")]
        [FieldOffset(Offset = "0x14")]
        public OperationType Operation;

        [Token(Token = "0x40064AF")]
        [FieldOffset(Offset = "0x18")]
        public ComponentType Component;

        [Token(Token = "0x40064B0")]
        [FieldOffset(Offset = "0x20")]
        private Func<float, float, float> _operation;

        [Token(Token = "0x40064B1")]
        [FieldOffset(Offset = "0x28")]
        private Func<PhysicsSimulator, Vector3> _targetGet;

        [Token(Token = "0x40064B2")]
        [FieldOffset(Offset = "0x30")]
        private Action<PhysicsSimulator, Vector3> _targetSet;

        [Token(Token = "0x40064B3")]
        [FieldOffset(Offset = "0x38")]
        private int _component;

        [Token(Token = "0x40064B4")]
        [FieldOffset(Offset = "0x0")]
        private static Func<float, float, float>[] _operations;

        [Token(Token = "0x40064B5")]
        [FieldOffset(Offset = "0x8")]
        private static Func<PhysicsSimulator, Vector3>[] _targetGets;

        [Token(Token = "0x40064B6")]
        [FieldOffset(Offset = "0x10")]
        private static Action<PhysicsSimulator, Vector3>[] _targetSets;

        [Token(Token = "0x6006C2C")]
        [Address(RVA = "0x217FE20", Offset = "0x217E820", VA = "0x18217FE20")]
        static Val()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C2C token=0x6006C2C RVA=0x217FE20");
        }

        [Token(Token = "0x6006C2D")]
        [Address(RVA = "0x2180680", Offset = "0x217F080", VA = "0x182180680")]
        public void Initialize()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C2D token=0x6006C2D RVA=0x2180680");
        }

        [Token(Token = "0x6006C2E")]
        [Address(RVA = "0x2180850", Offset = "0x217F250", VA = "0x182180850")]
        public void Process(PhysicsSimulator physicsSimulator, float val)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C2E token=0x6006C2E RVA=0x2180850");
        }

        [Token(Token = "0x6006C2F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Val()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C2F token=0x6006C2F RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400647A")]
    [FieldOffset(Offset = "0x20")]
    public Vector3 Pivot;

    [Token(Token = "0x400647B")]
    [FieldOffset(Offset = "0x30")]
    public Spring PositionSpring;

    [Token(Token = "0x400647C")]
    [FieldOffset(Offset = "0x38")]
    public Spring RotationSpring;

    [Token(Token = "0x400647D")]
    [FieldOffset(Offset = "0x40")]
    public RandomDevice[] RandomDevices;

    [Token(Token = "0x400647E")]
    [FieldOffset(Offset = "0x48")]
    public CurveDevice[] CurveDevices;

    [Token(Token = "0x400647F")]
    [FieldOffset(Offset = "0x50")]
    public InputDevice[] InputDevices;

    [Token(Token = "0x4006480")]
    [FieldOffset(Offset = "0x58")]
    public ScriptValueDevice[] ScriptValueDevices;

    [Token(Token = "0x4006481")]
    [FieldOffset(Offset = "0x60")]
    public UnityValueDevice[] UnityValueDevices;

    [Token(Token = "0x4006482")]
    [FieldOffset(Offset = "0x68")]
    [HideInInspector]
    public Vector3 Position;

    [Token(Token = "0x4006483")]
    [FieldOffset(Offset = "0x74")]
    [HideInInspector]
    public Vector3 PositionVelocity;

    [Token(Token = "0x4006484")]
    [FieldOffset(Offset = "0x80")]
    [HideInInspector]
    public Vector3 Rotation;

    [Token(Token = "0x4006485")]
    [FieldOffset(Offset = "0x8C")]
    [HideInInspector]
    public Vector3 RotationVelocity;

    [Token(Token = "0x4006486")]
    [FieldOffset(Offset = "0x98")]
    private Dictionary<string, ScriptValueDevice> _valueDevices;

    [Token(Token = "0x6006C11")]
    [Address(RVA = "0x217DF10", Offset = "0x217C910", VA = "0x18217DF10")]
    [ContextMenu("Awake")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C11 token=0x6006C11 RVA=0x217DF10");
    }

    [Token(Token = "0x6006C12")]
    [Address(RVA = "0x217E720", Offset = "0x217D120", VA = "0x18217E720")]
    public void Add(string name, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C12 token=0x6006C12 RVA=0x217E720");
    }

    [Token(Token = "0x6006C13")]
    [Address(RVA = "0x217E7D0", Offset = "0x217D1D0", VA = "0x18217E7D0")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C13 token=0x6006C13 RVA=0x217E7D0");
    }

    [Token(Token = "0x6006C14")]
    [Address(RVA = "0x217F170", Offset = "0x217DB70", VA = "0x18217F170")]
    public PhysicsSimulator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C14 token=0x6006C14 RVA=0x217F170");
    }
}
