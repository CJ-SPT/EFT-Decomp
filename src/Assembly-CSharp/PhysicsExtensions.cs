// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Internal;
using UnityEngine.SceneManagement;

[Token(Token = "0x20008BF")]
public static class PhysicsExtensions
{
    [Token(Token = "0x20008C0")]
    public class ColliderSync : MonoBehaviour
    {
        [Token(Token = "0x40032CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private OverlapBoxSearcher _boxSearcher;

        [Token(Token = "0x40032CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private BoxCollider _collider;

        [Token(Token = "0x40032CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private int? _triggerId;

        [Token(Token = "0x6003D99")]
        [Address(RVA = "0x1D01A60", Offset = "0x1D00460", VA = "0x181D01A60")]
        public void Assign(OverlapBoxSearcher searcher, BoxCollider collider)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D99 token=0x6003D99 RVA=0x1D01A60");
        }

        [Token(Token = "0x6003D9A")]
        [Address(RVA = "0x1D01BE0", Offset = "0x1D005E0", VA = "0x181D01BE0")]
        public void Sync()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D9A token=0x6003D9A RVA=0x1D01BE0");
        }

        [Token(Token = "0x6003D9B")]
        [Address(RVA = "0x1D01D80", Offset = "0x1D00780", VA = "0x181D01D80")]
        private void OnEnable()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D9B token=0x6003D9B RVA=0x1D01D80");
        }

        [Token(Token = "0x6003D9C")]
        [Address(RVA = "0x1D01DC0", Offset = "0x1D007C0", VA = "0x181D01DC0")]
        private void OnDisable()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D9C token=0x6003D9C RVA=0x1D01DC0");
        }

        [Token(Token = "0x6003D9D")]
        [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
        public ColliderSync()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D9D token=0x6003D9D RVA=0x6C3700");
        }
    }

    [Token(Token = "0x20008C1")]
    private static class Overseer
    {
        [Token(Token = "0x40032CE")]
        private const long _alertTime = 30000L;

        [Token(Token = "0x40032CF")]
        private const float _alertDelay = 5f;

        [Token(Token = "0x40032D0")]
        private const int _countForDetectStatus = 100;

        [Token(Token = "0x40032D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private static Stopwatch _stopwatch;

        [Token(Token = "0x40032D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        private static long _beginTime;

        [Token(Token = "0x40032D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private static float _lastAlertTime;

        [Token(Token = "0x40032D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        private static int _detectionCount;

        [Token(Token = "0x40032D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private static bool RebuildingStaticCollidersDetected__BackingField;

        [Token(Token = "0x170009E5")]
        public static bool RebuildingStaticCollidersDetected
        {
            [Token(Token = "0x6003D9E")]
            [Address(RVA = "0x1D01DF0", Offset = "0x1D007F0", VA = "0x181D01DF0")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D9E token=0x6003D9E RVA=0x1D01DF0"); }
            [Token(Token = "0x6003D9F")]
            [Address(RVA = "0x1D01E50", Offset = "0x1D00850", VA = "0x181D01E50")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D9F token=0x6003D9F RVA=0x1D01E50");
            }
        }

        [Token(Token = "0x6003DA0")]
        [Address(RVA = "0x1D01EB0", Offset = "0x1D008B0", VA = "0x181D01EB0")]
        static Overseer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DA0 token=0x6003DA0 RVA=0x1D01EB0");
        }

        [Token(Token = "0x6003DA1")]
        [Address(RVA = "0x1D01FC0", Offset = "0x1D009C0", VA = "0x181D01FC0")]
        public static void BeginOperation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DA1 token=0x6003DA1 RVA=0x1D01FC0");
        }

        [Token(Token = "0x6003DA2")]
        [Address(RVA = "0x1D02040", Offset = "0x1D00A40", VA = "0x181D02040")]
        public static void EndOperation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DA2 token=0x6003DA2 RVA=0x1D02040");
        }

        [Token(Token = "0x6003DA3")]
        [Address(RVA = "0x1D02160", Offset = "0x1D00B60", VA = "0x181D02160")]
        private static void Alert(long passed)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DA3 token=0x6003DA3 RVA=0x1D02160");
        }
    }

    [Token(Token = "0x20008C2")]
    public static class Simulation
    {
        [Token(Token = "0x20008C3")]
        public enum UpdateModeType
        {
            [Token(Token = "0x40032DC")]
            FixedUpdate,

            [Token(Token = "0x40032DD")]
            Update,

            [Token(Token = "0x40032DE")]
            QualityControl,

            [Token(Token = "0x40032DF")]
            SmoothSimulate,
        }

        [Token(Token = "0x40032D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private static bool _updateEnabled;

        [Token(Token = "0x40032D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public static UpdateModeType UpdateMode;

        [Token(Token = "0x40032D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        private static float _quality;

        [Token(Token = "0x40032D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
        private static int _smoothSimulationSamplesCount;

        [Token(Token = "0x40032DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private static MovingAverage _simulationDeltaTimes;

        [Token(Token = "0x170009E6")]
        public static bool UpdateControlledByUnity
        {
            [Token(Token = "0x6003DA4")]
            [Address(RVA = "0x1D02340", Offset = "0x1D00D40", VA = "0x181D02340")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DA4 token=0x6003DA4 RVA=0x1D02340"); }
            [Token(Token = "0x6003DA5")]
            [Address(RVA = "0x1D023D0", Offset = "0x1D00DD0", VA = "0x181D023D0")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DA5 token=0x6003DA5 RVA=0x1D023D0"); }
        }

        [Token(Token = "0x170009E7")]
        public static bool UpdateEnabled
        {
            [Token(Token = "0x6003DA6")]
            [Address(RVA = "0x1D02460", Offset = "0x1D00E60", VA = "0x181D02460")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DA6 token=0x6003DA6 RVA=0x1D02460"); }
            [Token(Token = "0x6003DA7")]
            [Address(RVA = "0x1D024C0", Offset = "0x1D00EC0", VA = "0x181D024C0")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DA7 token=0x6003DA7 RVA=0x1D024C0"); }
        }

        [Token(Token = "0x170009E8")]
        public static float Quality
        {
            [Token(Token = "0x6003DA8")]
            [Address(RVA = "0x1D02520", Offset = "0x1D00F20", VA = "0x181D02520")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DA8 token=0x6003DA8 RVA=0x1D02520"); }
            [Token(Token = "0x6003DA9")]
            [Address(RVA = "0x1D02580", Offset = "0x1D00F80", VA = "0x181D02580")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DA9 token=0x6003DA9 RVA=0x1D02580"); }
        }

        [Token(Token = "0x170009E9")]
        public static int SmoothSimulationSamplesCount
        {
            [Token(Token = "0x6003DAA")]
            [Address(RVA = "0x1D025F0", Offset = "0x1D00FF0", VA = "0x181D025F0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DAA token=0x6003DAA RVA=0x1D025F0"); }
            [Token(Token = "0x6003DAB")]
            [Address(RVA = "0x1D02650", Offset = "0x1D01050", VA = "0x181D02650")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DAB token=0x6003DAB RVA=0x1D02650"); }
        }

        [Token(Token = "0x170009EA")]
        public static double SimulationAVGDeltaTime
        {
            [Token(Token = "0x6003DAC")]
            [Address(RVA = "0x1D02760", Offset = "0x1D01160", VA = "0x181D02760")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DAC token=0x6003DAC RVA=0x1D02760"); }
        }

        [Token(Token = "0x170009EB")]
        private static bool CanRunSimulate
        {
            [Token(Token = "0x6003DAD")]
            [Address(RVA = "0x1D027D0", Offset = "0x1D011D0", VA = "0x181D027D0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DAD token=0x6003DAD RVA=0x1D027D0"); }
        }

        [Token(Token = "0x6003DAE")]
        [Address(RVA = "0x1D028A0", Offset = "0x1D012A0", VA = "0x181D028A0")]
        private static void Simulate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DAE token=0x6003DAE RVA=0x1D028A0");
        }

        [Token(Token = "0x6003DAF")]
        [Address(RVA = "0x1D02930", Offset = "0x1D01330", VA = "0x181D02930")]
        private static void SmoothSimulate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DAF token=0x6003DAF RVA=0x1D02930");
        }

        [Token(Token = "0x6003DB0")]
        [Address(RVA = "0x1D02A50", Offset = "0x1D01450", VA = "0x181D02A50")]
        public static void FixedUpdate()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DB0 token=0x6003DB0 RVA=0x1D02A50");
        }

        [Token(Token = "0x6003DB1")]
        [Address(RVA = "0x1D02B10", Offset = "0x1D01510", VA = "0x181D02B10")]
        public static void Update()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DB1 token=0x6003DB1 RVA=0x1D02B10");
        }

        [Token(Token = "0x6003DB2")]
        [Address(RVA = "0x1D02F20", Offset = "0x1D01920", VA = "0x181D02F20")]
        public static void SyncTransforms()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DB2 token=0x6003DB2 RVA=0x1D02F20");
        }

        [Token(Token = "0x6003DB3")]
        [Address(RVA = "0x1D02FE0", Offset = "0x1D019E0", VA = "0x181D02FE0")]
        public static void ForceSyncTransforms()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DB3 token=0x6003DB3 RVA=0x1D02FE0");
        }

        [Token(Token = "0x6003DB4")]
        [Address(RVA = "0x1D03060", Offset = "0x1D01A60", VA = "0x181D03060")]
        public static void SetAVGSimulationDeltaTime(float time)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DB4 token=0x6003DB4 RVA=0x1D03060");
        }

        [Token(Token = "0x6003DB5")]
        [Address(RVA = "0x1D03150", Offset = "0x1D01B50", VA = "0x181D03150")]
        private static void QualityControlUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DB5 token=0x6003DB5 RVA=0x1D03150");
        }

        [Token(Token = "0x6003DB6")]
        [Address(RVA = "0x1D032D0", Offset = "0x1D01CD0", VA = "0x181D032D0")]
        static Simulation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DB6 token=0x6003DB6 RVA=0x1D032D0");
        }
    }

    [Token(Token = "0x20008C4")]
    public static class UpdateController
    {
        [Token(Token = "0x20008C5")]
        public static class Quality
        {
            [Token(Token = "0x40032E3")]
            public const float Low = 0f;

            [Token(Token = "0x40032E4")]
            public const float High = 1f;
        }

        [Token(Token = "0x20008C6")]
        public struct RigidbodyData
        {
            [Token(Token = "0x40032E5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public Rigidbody rigidbody;

            [Token(Token = "0x40032E6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public ObjectVisibility visibilityChecker;
        }

        [Token(Token = "0x40032E0")]
        private const float _defaultQuality = 1f;

        [Token(Token = "0x40032E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private static List<RigidbodyData> _rigidbodies;

        [Token(Token = "0x40032E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        private static bool _enabled;

        [Token(Token = "0x170009EC")]
        public static bool Enabled
        {
            [Token(Token = "0x6003DB7")]
            [Address(RVA = "0x1D033D0", Offset = "0x1D01DD0", VA = "0x181D033D0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DB7 token=0x6003DB7 RVA=0x1D033D0"); }
            [Token(Token = "0x6003DB8")]
            [Address(RVA = "0x1D03430", Offset = "0x1D01E30", VA = "0x181D03430")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DB8 token=0x6003DB8 RVA=0x1D03430"); }
        }

        [Token(Token = "0x6003DB9")]
        [Address(RVA = "0x1D03570", Offset = "0x1D01F70", VA = "0x181D03570")]
        public static void SupportRigidbody(
            Rigidbody rigidbody,
            [Optional] [DefaultParameterValue(1f)] float quality,
            [Optional] ObjectVisibility visibilityChecker
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DB9 token=0x6003DB9 RVA=0x1D03570");
        }

        [Token(Token = "0x6003DBA")]
        [Address(RVA = "0x1D03790", Offset = "0x1D02190", VA = "0x181D03790")]
        public static void UnsupportRigidbody(Rigidbody rigidbody)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DBA token=0x6003DBA RVA=0x1D03790");
        }

        [Token(Token = "0x6003DBB")]
        [Address(RVA = "0x1D03A30", Offset = "0x1D02430", VA = "0x181D03A30")]
        private static void CheckRigidbodiesDone()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DBB token=0x6003DBB RVA=0x1D03A30");
        }

        [Token(Token = "0x6003DBC")]
        [Address(RVA = "0x1D03DA0", Offset = "0x1D027A0", VA = "0x181D03DA0")]
        private static void SimulationEnabled(bool enabled)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DBC token=0x6003DBC RVA=0x1D03DA0");
        }

        [Token(Token = "0x6003DBD")]
        [Address(RVA = "0x1D03E50", Offset = "0x1D02850", VA = "0x181D03E50")]
        public static void Update()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DBD token=0x6003DBD RVA=0x1D03E50");
        }

        [Token(Token = "0x6003DBE")]
        [Address(RVA = "0x1D03EC0", Offset = "0x1D028C0", VA = "0x181D03EC0")]
        static UpdateController()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DBE token=0x6003DBE RVA=0x1D03EC0");
        }
    }

    [Token(Token = "0x20008C7")]
    public static class Worlds
    {
        [Token(Token = "0x20008C8")]
        public class DefaultWorld : World
        {
            [Token(Token = "0x6003DC7")]
            [Address(RVA = "0x1D05140", Offset = "0x1D03B40", VA = "0x181D05140")]
            public DefaultWorld()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DC7 token=0x6003DC7 RVA=0x1D05140");
            }

            [Token(Token = "0x6003DC8")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
            public override void Create()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DC8 token=0x6003DC8 RVA=0x6C2000");
            }

            [Token(Token = "0x6003DC9")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "4")]
            public override bool IsSupportingMask(int mask)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DC9 token=0x6003DC9 RVA=0x746A10");
            }

            [Token(Token = "0x6003DCA")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
            protected override void ExtractGameObjectsToPhysicsScene()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DCA token=0x6003DCA RVA=0x6C2000");
            }
        }

        [Token(Token = "0x20008C9")]
        public class DisablerCullingObjectTriggersWorld : World
        {
            [Token(Token = "0x6003DCB")]
            [Address(RVA = "0x1D051B0", Offset = "0x1D03BB0", VA = "0x181D051B0")]
            public DisablerCullingObjectTriggersWorld()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DCB token=0x6003DCB RVA=0x1D051B0");
            }

            [Token(Token = "0x6003DCC")]
            [Address(RVA = "0x1D051C0", Offset = "0x1D03BC0", VA = "0x181D051C0", Slot = "4")]
            public override bool IsSupportingMask(int mask)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DCC token=0x6003DCC RVA=0x1D051C0");
            }

            [Token(Token = "0x6003DCD")]
            [Address(RVA = "0x1D05220", Offset = "0x1D03C20", VA = "0x181D05220", Slot = "6")]
            protected override void ExtractGameObjectsToPhysicsScene()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DCD token=0x6003DCD RVA=0x1D05220");
            }
        }

        [Token(Token = "0x20008CA")]
        public class VolumePropagationAndEnvironmentSwitcherTriggersWorld : World
        {
            [Token(Token = "0x6003DCE")]
            [Address(RVA = "0x1D05590", Offset = "0x1D03F90", VA = "0x181D05590")]
            public VolumePropagationAndEnvironmentSwitcherTriggersWorld()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DCE token=0x6003DCE RVA=0x1D05590");
            }

            [Token(Token = "0x6003DCF")]
            [Address(RVA = "0x1D055A0", Offset = "0x1D03FA0", VA = "0x181D055A0", Slot = "4")]
            public override bool IsSupportingMask(int mask)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DCF token=0x6003DCF RVA=0x1D055A0");
            }

            [Token(Token = "0x6003DD0")]
            [Address(RVA = "0x1D05600", Offset = "0x1D04000", VA = "0x181D05600", Slot = "6")]
            protected override void ExtractGameObjectsToPhysicsScene()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DD0 token=0x6003DD0 RVA=0x1D05600");
            }

            [Token(Token = "0x6003DD1")]
            [Address(RVA = "0x1D057D0", Offset = "0x1D041D0", VA = "0x181D057D0")]
            [CompilerGenerated]
            private void _003CExtractGameObjectsToPhysicsScene_003Eg__MoveObjectsToAdditionalPhysScene_007C2_0(
                IEnumerable<Component> betterPropagationVolumes1,
                bool moveWithChild = false
            )
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DD1 token=0x6003DD1 RVA=0x1D057D0");
            }
        }

        [Token(Token = "0x20008CB")]
        public abstract class World
        {
            [Token(Token = "0x40032EB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            protected Scene _scene;

            [Token(Token = "0x40032EC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            protected PhysicsScene _physicsScene;

            [Token(Token = "0x40032ED")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            protected List<OverlapBoxSearcher> _customOverlapsBoxSearchers;

            [Token(Token = "0x40032EE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private int _freeOverlapSearcherIndex;

            [Token(Token = "0x40032EF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
            [CompilerGenerated]
            private bool IsCreated__BackingField;

            [Token(Token = "0x40032F0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            [CompilerGenerated]
            private EWorldType WorldType__BackingField;

            [Token(Token = "0x40032F1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            [CompilerGenerated]
            private string Name__BackingField;

            [Token(Token = "0x170009ED")]
            public bool IsCreated
            {
                [Token(Token = "0x6003DD2")]
                [Address(RVA = "0xDACED0", Offset = "0xDAB8D0", VA = "0x180DACED0")]
                [CompilerGenerated]
                get
                {
                    // Reimplemented token=0x06003DD2 nativeRVA=0xDACED0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this.IsCreated__BackingField;
                }
                [Token(Token = "0x6003DD3")]
                [Address(RVA = "0xE2FEF0", Offset = "0xE2E8F0", VA = "0x180E2FEF0")]
                [CompilerGenerated]
                protected set
                {
                    // Reimplemented token=0x06003DD3 nativeRVA=0xE2FEF0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    this.IsCreated__BackingField = value;
                }
            }

            [Token(Token = "0x170009EE")]
            public EWorldType WorldType
            {
                [Token(Token = "0x6003DD4")]
                [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
                [CompilerGenerated]
                get
                {
                    // Reimplemented token=0x06003DD4 nativeRVA=0x7C63F0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this.WorldType__BackingField;
                }
                [Token(Token = "0x6003DD5")]
                [Address(RVA = "0x7C6400", Offset = "0x7C4E00", VA = "0x1807C6400")]
                [CompilerGenerated]
                private set
                {
                    // Reimplemented token=0x06003DD5 nativeRVA=0x7C6400.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    this.WorldType__BackingField = value;
                }
            }

            [Token(Token = "0x170009EF")]
            public string Name
            {
                [Token(Token = "0x6003DD6")]
                [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
                [CompilerGenerated]
                get
                {
                    // Reimplemented token=0x06003DD6 nativeRVA=0x72C150.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this.Name__BackingField;
                }
                [Token(Token = "0x6003DD7")]
                [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
                [CompilerGenerated]
                private set
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DD7 token=0x6003DD7 RVA=0x72C160");
                }
            }

            [Token(Token = "0x6003DD8")]
            [Address(RVA = "0x1D05A80", Offset = "0x1D04480", VA = "0x181D05A80")]
            public World(EWorldType worldType)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DD8 token=0x6003DD8 RVA=0x1D05A80");
            }

            [Token(Token = "0x6003DD9")]
            public abstract bool IsSupportingMask(int mask);

            [Token(Token = "0x6003DDA")]
            [Address(RVA = "0x1D05BE0", Offset = "0x1D045E0", VA = "0x181D05BE0")]
            public bool CanBeUsed(EWorldType worldTypeMask, int castMask)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DDA token=0x6003DDA RVA=0x1D05BE0");
            }

            [Token(Token = "0x6003DDB")]
            [Address(RVA = "0x1D05C10", Offset = "0x1D04610", VA = "0x181D05C10", Slot = "5")]
            public virtual void Create()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DDB token=0x6003DDB RVA=0x1D05C10");
            }

            [Token(Token = "0x6003DDC")]
            [Address(RVA = "0x1D05DA0", Offset = "0x1D047A0", VA = "0x181D05DA0")]
            private void OnSceneUnloaded(Scene scene)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DDC token=0x6003DDC RVA=0x1D05DA0");
            }

            [Token(Token = "0x6003DDD")]
            protected abstract void ExtractGameObjectsToPhysicsScene();

            [Token(Token = "0x6003DDE")]
            [Address(RVA = "0x1D06010", Offset = "0x1D04A10", VA = "0x181D06010")]
            protected void MoveToScene(GameObject target, bool moveWithChild = false)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DDE token=0x6003DDE RVA=0x1D06010");
            }

            [Token(Token = "0x6003DDF")]
            [Address(RVA = "0x1D07220", Offset = "0x1D05C20", VA = "0x181D07220")]
            public int OverlapBoxNonAlloc(
                Vector3 center,
                Vector3 halfExtents,
                Collider[] results,
                Quaternion orientation,
                int mask,
                QueryTriggerInteraction queryTriggerInteraction
            )
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DDF token=0x6003DDF RVA=0x1D07220");
            }

            [Token(Token = "0x6003DE0")]
            [Address(RVA = "0x1D07410", Offset = "0x1D05E10", VA = "0x181D07410")]
            public void OverlapBoxNonAllocAsync(
                int index,
                Vector3 center,
                Vector3 halfExtents,
                Collider[] results,
                Quaternion orientation,
                int mask,
                QueryTriggerInteraction queryTriggerInteraction,
                AwaitMultiWorldsOverlapBoxAsyncData asyncData
            )
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DE0 token=0x6003DE0 RVA=0x1D07410");
            }

            [Token(Token = "0x6003DE1")]
            [Address(RVA = "0x1D07800", Offset = "0x1D06200", VA = "0x181D07800")]
            public int OverlapSphereNonAlloc(
                Vector3 position,
                float radius,
                Collider[] results,
                int layerMask,
                QueryTriggerInteraction queryTriggerInteraction
            )
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DE1 token=0x6003DE1 RVA=0x1D07800");
            }

            [Token(Token = "0x6003DE2")]
            [Address(RVA = "0x1D079C0", Offset = "0x1D063C0", VA = "0x181D079C0")]
            public int RaycastNonAlloc(
                Ray ray,
                RaycastHit[] results,
                [DefaultValue("Mathf.Infinity")] float maxDistance,
                [DefaultValue("DefaultRaycastLayers")] int layerMask,
                [DefaultValue("QueryTriggerInteraction.UseGlobal")] QueryTriggerInteraction queryTriggerInteraction
            )
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DE2 token=0x6003DE2 RVA=0x1D079C0");
            }
        }

        [Token(Token = "0x20008CC")]
        [Flags]
        public enum EWorldType
        {
            [Token(Token = "0x40032F3")]
            Default = 2,

            [Token(Token = "0x40032F4")]
            VolumePropagationAndEnvironmentSwitcherTriggers = 4,

            [Token(Token = "0x40032F5")]
            DisablerCullingObjectTriggers = 8,
        }

        [Token(Token = "0x20008CD")]
        public sealed class AwaitMultiWorldsOverlapBoxAsyncData
        {
            [Token(Token = "0x40032F6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static readonly AwaitMultiWorldsOverlapBoxAsyncData EmptyComplete;

            [Token(Token = "0x40032F7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public Collider[] Results;

            [Token(Token = "0x40032F8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public Collider[][] Buffers;

            [Token(Token = "0x40032F9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public bool IsComplete;

            [Token(Token = "0x40032FA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
            public int TotalWorldsCount;

            [Token(Token = "0x40032FB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public int Count;

            [Token(Token = "0x40032FC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
            private int _completeWorldsCount;

            [Token(Token = "0x6003DE3")]
            [Address(RVA = "0x1D07A30", Offset = "0x1D06430", VA = "0x181D07A30")]
            public void OneWorldCompleteCallback(int index, int count)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DE3 token=0x6003DE3 RVA=0x1D07A30");
            }

            [Token(Token = "0x6003DE4")]
            [Address(RVA = "0x1D07AB0", Offset = "0x1D064B0", VA = "0x181D07AB0")]
            public void Reset()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DE4 token=0x6003DE4 RVA=0x1D07AB0");
            }

            [Token(Token = "0x6003DE5")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public AwaitMultiWorldsOverlapBoxAsyncData()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DE5 token=0x6003DE5 RVA=0x6C2000");
            }

            [Token(Token = "0x6003DE6")]
            [Address(RVA = "0x1D07AC0", Offset = "0x1D064C0", VA = "0x181D07AC0")]
            static AwaitMultiWorldsOverlapBoxAsyncData()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DE6 token=0x6003DE6 RVA=0x1D07AC0");
            }
        }

        [Token(Token = "0x40032E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static DefaultWorld Default;

        [Token(Token = "0x40032E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static VolumePropagationAndEnvironmentSwitcherTriggersWorld VolumePropagationAndEnvironmentSwitcherTriggers;

        [Token(Token = "0x40032E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static DisablerCullingObjectTriggersWorld DisablerCullingObjectTriggers;

        [Token(Token = "0x40032EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private static List<World> _worlds;

        [Token(Token = "0x6003DBF")]
        [Address(RVA = "0x1D04000", Offset = "0x1D02A00", VA = "0x181D04000")]
        private static int OverlapBoxNonAlloc(
            PhysicsScene physicsScene,
            Vector3 center,
            Vector3 halfExtents,
            Collider[] results,
            Quaternion orientation,
            int mask,
            QueryTriggerInteraction queryTriggerInteraction
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DBF token=0x6003DBF RVA=0x1D04000");
        }

        [Token(Token = "0x6003DC0")]
        [Address(RVA = "0x1D040D0", Offset = "0x1D02AD0", VA = "0x181D040D0")]
        private static int OverlapSphereNonAlloc(
            PhysicsScene physicsScene,
            Vector3 position,
            float radius,
            Collider[] results,
            int layerMask,
            QueryTriggerInteraction queryTriggerInteraction
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DC0 token=0x6003DC0 RVA=0x1D040D0");
        }

        [Token(Token = "0x6003DC1")]
        [Address(RVA = "0x1D04170", Offset = "0x1D02B70", VA = "0x181D04170")]
        private static (Scene, PhysicsScene) CreatePhysicsScene(string sceneName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DC1 token=0x6003DC1 RVA=0x1D04170");
        }

        [Token(Token = "0x6003DC2")]
        [Address(RVA = "0x1D043A0", Offset = "0x1D02DA0", VA = "0x181D043A0")]
        public static void Create()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DC2 token=0x6003DC2 RVA=0x1D043A0");
        }

        [Token(Token = "0x6003DC3")]
        [Address(RVA = "0x1D04540", Offset = "0x1D02F40", VA = "0x181D04540")]
        public static AwaitMultiWorldsOverlapBoxAsyncData OverlapBoxAsync(
            EWorldType worldTypeMask,
            Vector3 center,
            Vector3 halfExtents,
            Collider[][] buffers,
            Quaternion orientation,
            int mask,
            QueryTriggerInteraction queryTriggerInteraction,
            AwaitMultiWorldsOverlapBoxAsyncData complete
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DC3 token=0x6003DC3 RVA=0x1D04540");
        }

        [Token(Token = "0x6003DC4")]
        [Address(RVA = "0x1D04830", Offset = "0x1D03230", VA = "0x181D04830")]
        public static int OverlapBoxNonAlloc(
            EWorldType worldTypeMask,
            Vector3 center,
            Vector3 halfExtents,
            Collider[] results,
            Collider[] tempBuffer,
            Quaternion orientation,
            int mask,
            QueryTriggerInteraction queryTriggerInteraction
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DC4 token=0x6003DC4 RVA=0x1D04830");
        }

        [Token(Token = "0x6003DC5")]
        [Address(RVA = "0x1D04B10", Offset = "0x1D03510", VA = "0x181D04B10")]
        public static int OverlapSphereNonAlloc(
            EWorldType worldTypeMask,
            Vector3 position,
            float radius,
            Collider[] results,
            Collider[] tempBuffer,
            int layerMask,
            QueryTriggerInteraction queryTriggerInteraction
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DC5 token=0x6003DC5 RVA=0x1D04B10");
        }

        [Token(Token = "0x6003DC6")]
        [Address(RVA = "0x1D04DC0", Offset = "0x1D037C0", VA = "0x181D04DC0")]
        static Worlds()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DC6 token=0x6003DC6 RVA=0x1D04DC0");
        }
    }

    [Token(Token = "0x40032C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static Dictionary<Collider, HashSet<Collider>> _ignoreCollisionMatrix;

    [Token(Token = "0x40032C9")]
    private const int _linecastPreciseMaxIterations = 8;

    [Token(Token = "0x40032CA")]
    private const float _linecastPreciseExtend = 0.001f;

    [Token(Token = "0x170009E4")]
    public static bool RebuildingStaticCollidersDetected
    {
        [Token(Token = "0x6003D90")]
        [Address(RVA = "0x1D009A0", Offset = "0x1CFF3A0", VA = "0x181D009A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D90 token=0x6003D90 RVA=0x1D009A0"); }
    }

    [Token(Token = "0x6003D88")]
    [Address(RVA = "0x1D00070", Offset = "0x1CFEA70", VA = "0x181D00070")]
    public static void IgnoreCollision(Collider collider1, Collider collider2, bool ignore = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D88 token=0x6003D88 RVA=0x1D00070");
    }

    [Token(Token = "0x6003D89")]
    [Address(RVA = "0x1D00130", Offset = "0x1CFEB30", VA = "0x181D00130")]
    private static void WriteIgnoreCollisionMatrix(Collider collider1, Collider collider2, bool ignore)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D89 token=0x6003D89 RVA=0x1D00130");
    }

    [Token(Token = "0x6003D8A")]
    [Address(RVA = "0x1D00390", Offset = "0x1CFED90", VA = "0x181D00390")]
    public static bool GetIgnoreCollision(Collider collider1, Collider collider2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D8A token=0x6003D8A RVA=0x1D00390");
    }

    [Token(Token = "0x6003D8B")]
    [Address(RVA = "0x1D00470", Offset = "0x1CFEE70", VA = "0x181D00470")]
    public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D8B token=0x6003D8B RVA=0x1D00470");
    }

    [Token(Token = "0x6003D8C")]
    [Address(RVA = "0x1D00550", Offset = "0x1CFEF50", VA = "0x181D00550")]
    public static bool RaycastNonAlloc(Ray ray, ref RaycastHit[] hitInfos, float maxDistance, int layerMask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D8C token=0x6003D8C RVA=0x1D00550");
    }

    [Token(Token = "0x6003D8D")]
    [Address(RVA = "0x1D00600", Offset = "0x1CFF000", VA = "0x181D00600")]
    public static bool SphereCast(Ray ray, float radius, out RaycastHit hitInfo, float maxDistance, int layerMask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D8D token=0x6003D8D RVA=0x1D00600");
    }

    [Token(Token = "0x6003D8E")]
    [Address(RVA = "0x1D00720", Offset = "0x1CFF120", VA = "0x181D00720")]
    public static int OverlapSphereNonAlloc(
        Vector3 position,
        float radius,
        Collider[] results,
        [DefaultValue("AllLayers")] int layerMask,
        [DefaultValue("QueryTriggerInteraction.UseGlobal")] QueryTriggerInteraction queryTriggerInteraction
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D8E token=0x6003D8E RVA=0x1D00720");
    }

    [Token(Token = "0x6003D8F")]
    [Address(RVA = "0x1D00800", Offset = "0x1CFF200", VA = "0x181D00800")]
    public static int OverlapBoxNonAlloc(
        Vector3 center,
        Vector3 halfExtents,
        Collider[] results,
        [DefaultValue("Quaternion.identity")] Quaternion orientation,
        [DefaultValue("AllLayers")] int layerMask,
        [DefaultValue("QueryTriggerInteraction.UseGlobal")] QueryTriggerInteraction queryTriggerInteraction
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D8F token=0x6003D8F RVA=0x1D00800");
    }

    [Token(Token = "0x6003D91")]
    [Address(RVA = "0x1D00A40", Offset = "0x1CFF440", VA = "0x181D00A40")]
    public static void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D91 token=0x6003D91 RVA=0x1D00A40");
    }

    [Token(Token = "0x6003D92")]
    [Address(RVA = "0x1D00B40", Offset = "0x1CFF540", VA = "0x181D00B40")]
    public static void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D92 token=0x6003D92 RVA=0x1D00B40");
    }

    [Token(Token = "0x6003D93")]
    [Address(RVA = "0x1D00C20", Offset = "0x1CFF620", VA = "0x181D00C20")]
    public static bool LinecastInBothSides(
        Vector3 start,
        Vector3 end,
        out RaycastHit bestHit,
        out bool isForwardHit,
        LayerMask forwardLayerMask,
        LayerMask backwardLayerMask,
        RaycastHit[] raycastHits,
        Func<RaycastHit, bool> isHitIgnoredTest
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D93 token=0x6003D93 RVA=0x1D00C20");
    }

    [Token(Token = "0x6003D94")]
    [Address(RVA = "0x1D00F80", Offset = "0x1CFF980", VA = "0x181D00F80")]
    public static bool LinecastPrecise(
        Vector3 start,
        Vector3 end,
        out RaycastHit bestHit,
        LayerMask layerMask,
        bool reverseCheck,
        RaycastHit[] raycastHits,
        Func<RaycastHit, bool> isHitIgnoredTest
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D94 token=0x6003D94 RVA=0x1D00F80");
    }

    [Token(Token = "0x6003D95")]
    [Address(RVA = "0x1D013B0", Offset = "0x1CFFDB0", VA = "0x181D013B0")]
    public static bool Linecast(
        Vector3 start,
        Vector3 end,
        out RaycastHit bestHit,
        LayerMask layerMask,
        bool reverseCheck,
        RaycastHit[] raycastHits,
        Func<RaycastHit, bool> isHitIgnoredTest
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D95 token=0x6003D95 RVA=0x1D013B0");
    }

    [Token(Token = "0x6003D96")]
    [Address(RVA = "0x1D016C0", Offset = "0x1D000C0", VA = "0x181D016C0")]
    public static bool Linecast(
        Vector3 start,
        Vector3 end,
        LayerMask layerMask,
        QueryTriggerInteraction queryTriggerInteraction,
        out RaycastHit hit
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D96 token=0x6003D96 RVA=0x1D016C0");
    }

    [Token(Token = "0x6003D97")]
    [Address(RVA = "0x1D01930", Offset = "0x1D00330", VA = "0x181D01930")]
    public static void SyncTransforms()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D97 token=0x6003D97 RVA=0x1D01930");
    }

    [Token(Token = "0x6003D98")]
    [Address(RVA = "0x1D01980", Offset = "0x1D00380", VA = "0x181D01980")]
    static PhysicsExtensions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D98 token=0x6003D98 RVA=0x1D01980");
    }
}
