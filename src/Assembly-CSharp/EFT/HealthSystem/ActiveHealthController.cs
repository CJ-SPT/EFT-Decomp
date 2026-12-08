// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.Ballistics;
using EFT.InventoryLogic;
using EFT.SeasonalPerks;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

namespace EFT.HealthSystem;

[Token(Token = "0x2002B7A")]
public abstract class ActiveHealthController : BaseHealthController<ActiveHealthController.Effect>
{
    [Token(Token = "0x2002B7B")]
    protected abstract class Effect<TStore> : Effect
        where TStore : struct
    {
        [Token(Token = "0x400F00E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        protected TStore _store;

        [Token(Token = "0x60110B6")]
        public void NetworkSync(out TStore data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110B6 token=0x60110B6 RVA=unavailable");
        }

        [Token(Token = "0x60110B7")]
        protected Effect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110B7 token=0x60110B7 RVA=unavailable");
        }
    }

    [Token(Token = "0x2002B7C")]
    public abstract class Effect : IHealthEffect
    {
        [Token(Token = "0x400F00F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private int Id__BackingField;

        [Token(Token = "0x400F010")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private Type Type__BackingField;

        [Token(Token = "0x400F011")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private EBodyPart BodyPart__BackingField;

        [Token(Token = "0x400F012")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        [CompilerGenerated]
        private EEffectState State__BackingField;

        [Token(Token = "0x400F013")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [CompilerGenerated]
        private float CurrentStrength__BackingField;

        [Token(Token = "0x400F014")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        [CompilerGenerated]
        private float Strength__BackingField;

        [Token(Token = "0x400F015")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [CompilerGenerated]
        private float DelayTime__BackingField;

        [Token(Token = "0x400F016")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        [CompilerGenerated]
        private float BuildUpTime__BackingField;

        [Token(Token = "0x400F017")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [CompilerGenerated]
        private float WorkStateTime__BackingField;

        [Token(Token = "0x400F018")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        [CompilerGenerated]
        private float ResidueStateTime__BackingField;

        [Token(Token = "0x400F019")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        [CompilerGenerated]
        private float WholeTime__BackingField;

        [Token(Token = "0x400F01A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        [CompilerGenerated]
        private bool ForceRemoved__BackingField;

        [Token(Token = "0x400F01B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        [CompilerGenerated]
        private float StateCurrentTime__BackingField;

        [Token(Token = "0x400F01C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
        [CompilerGenerated]
        private bool WasPaused__BackingField;

        [Token(Token = "0x400F01D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        [CompilerGenerated]
        private ActiveHealthController HealthController__BackingField;

        [Token(Token = "0x400F01E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        [CompilerGenerated]
        private int UpdateTime__BackingField;

        [Token(Token = "0x400F01F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private Effect _sideEffect;

        [Token(Token = "0x400F020")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private float _healthRate;

        [Token(Token = "0x400F021")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
        private float _energyRate;

        [Token(Token = "0x400F022")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private float _hydrationRate;

        [Token(Token = "0x400F023")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
        private float _temperatureRate;

        [Token(Token = "0x400F024")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private float _stateTime;

        [Token(Token = "0x400F025")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
        protected float _energyGainedByEffect;

        [Token(Token = "0x400F026")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        protected float _hydrationGainedByEffect;

        [Token(Token = "0x17002974")]
        public int Id
        {
            [Token(Token = "0x60110B8")]
            [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060110B8 nativeRVA=0x804E20.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Id__BackingField;
            }
            [Token(Token = "0x60110B9")]
            [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060110B9 nativeRVA=0x6C2010.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Id__BackingField = value;
            }
        }

        [Token(Token = "0x17002975")]
        public Type Type
        {
            [Token(Token = "0x60110BA")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060110BA nativeRVA=0x765DD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Type__BackingField;
            }
            [Token(Token = "0x60110BB")]
            [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110BB token=0x60110BB RVA=0x759C30"); }
        }

        [Token(Token = "0x17002976")]
        public EBodyPart BodyPart
        {
            [Token(Token = "0x60110BC")]
            [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0", Slot = "5")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060110BC nativeRVA=0x8093C0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.BodyPart__BackingField;
            }
            [Token(Token = "0x60110BD")]
            [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060110BD nativeRVA=0x8093D0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.BodyPart__BackingField = value;
            }
        }

        [Token(Token = "0x17002977")]
        public EEffectState State
        {
            [Token(Token = "0x60110BE")]
            [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0", Slot = "6")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060110BE nativeRVA=0x70EAE0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.State__BackingField;
            }
            [Token(Token = "0x60110BF")]
            [Address(RVA = "0x871A40", Offset = "0x870440", VA = "0x180871A40")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060110BF nativeRVA=0x871A40.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.State__BackingField = value;
            }
        }

        [Token(Token = "0x17002978")]
        public float CurrentStrength
        {
            [Token(Token = "0x60110C0")]
            [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50", Slot = "10")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060110C0 nativeRVA=0x8BCB50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.CurrentStrength__BackingField;
            }
            [Token(Token = "0x60110C1")]
            [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60")]
            [CompilerGenerated]
            protected set
            {
                // Reimplemented token=0x060110C1 nativeRVA=0x8BCB60.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.CurrentStrength__BackingField = value;
            }
        }

        [Token(Token = "0x17002979")]
        public float Strength
        {
            [Token(Token = "0x60110C2")]
            [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200", Slot = "11")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060110C2 nativeRVA=0x8E9200.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Strength__BackingField;
            }
            [Token(Token = "0x60110C3")]
            [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060110C3 nativeRVA=0x8E9210.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Strength__BackingField = value;
            }
        }

        [Token(Token = "0x1700297A")]
        public float TimeLeft
        {
            [Token(Token = "0x60110C4")]
            [Address(RVA = "0x1007140", Offset = "0x1005B40", VA = "0x181007140", Slot = "12")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110C4 token=0x60110C4 RVA=0x1007140"); }
        }

        [Token(Token = "0x1700297B")]
        public virtual EffectDescription[] DisplayableVariations
        {
            [Token(Token = "0x60110C5")]
            [Address(RVA = "0x10071A0", Offset = "0x1005BA0", VA = "0x1810071A0", Slot = "22")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110C5 token=0x60110C5 RVA=0x10071A0"); }
        }

        [Token(Token = "0x1700297C")]
        public virtual float OverallDuration
        {
            [Token(Token = "0x60110C6")]
            [Address(RVA = "0x1007200", Offset = "0x1005C00", VA = "0x181007200", Slot = "23")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110C6 token=0x60110C6 RVA=0x1007200"); }
        }

        [Token(Token = "0x1700297D")]
        public virtual bool Existing
        {
            [Token(Token = "0x60110C7")]
            [Address(RVA = "0x1007260", Offset = "0x1005C60", VA = "0x181007260", Slot = "24")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110C7 token=0x60110C7 RVA=0x1007260"); }
        }

        [Token(Token = "0x1700297E")]
        public virtual bool Active
        {
            [Token(Token = "0x60110C8")]
            [Address(RVA = "0x1007280", Offset = "0x1005C80", VA = "0x181007280", Slot = "25")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110C8 token=0x60110C8 RVA=0x1007280"); }
        }

        [Token(Token = "0x1700297F")]
        public virtual bool Residual
        {
            [Token(Token = "0x60110C9")]
            [Address(RVA = "0x1007290", Offset = "0x1005C90", VA = "0x181007290", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110C9 token=0x60110C9 RVA=0x1007290"); }
        }

        [Token(Token = "0x17002980")]
        public virtual bool Critical
        {
            [Token(Token = "0x60110CA")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "27")]
            get
            {
                // Reimplemented token=0x060110CA nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x17002981")]
        public float CurStateTimeLeft
        {
            [Token(Token = "0x60110CB")]
            [Address(RVA = "0x10072A0", Offset = "0x1005CA0", VA = "0x1810072A0", Slot = "7")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110CB token=0x60110CB RVA=0x10072A0"); }
        }

        [Token(Token = "0x17002982")]
        public float DelayTime
        {
            [Token(Token = "0x60110CC")]
            [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060110CC nativeRVA=0x8AF510.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.DelayTime__BackingField;
            }
            [Token(Token = "0x60110CD")]
            [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060110CD nativeRVA=0x8AF520.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.DelayTime__BackingField = value;
            }
        }

        [Token(Token = "0x17002983")]
        public float BuildUpTime
        {
            [Token(Token = "0x60110CE")]
            [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060110CE nativeRVA=0xCE5970.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.BuildUpTime__BackingField;
            }
            [Token(Token = "0x60110CF")]
            [Address(RVA = "0xE7E640", Offset = "0xE7D040", VA = "0x180E7E640")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060110CF nativeRVA=0xE7E640.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.BuildUpTime__BackingField = value;
            }
        }

        [Token(Token = "0x17002984")]
        public float WorkStateTime
        {
            [Token(Token = "0x60110D0")]
            [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00", Slot = "8")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060110D0 nativeRVA=0x715F00.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.WorkStateTime__BackingField;
            }
            [Token(Token = "0x60110D1")]
            [Address(RVA = "0x715F10", Offset = "0x714910", VA = "0x180715F10")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060110D1 nativeRVA=0x715F10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.WorkStateTime__BackingField = value;
            }
        }

        [Token(Token = "0x17002985")]
        public float ResidueStateTime
        {
            [Token(Token = "0x60110D2")]
            [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060110D2 nativeRVA=0x715F20.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ResidueStateTime__BackingField;
            }
            [Token(Token = "0x60110D3")]
            [Address(RVA = "0x715F30", Offset = "0x714930", VA = "0x180715F30")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060110D3 nativeRVA=0x715F30.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.ResidueStateTime__BackingField = value;
            }
        }

        [Token(Token = "0x17002986")]
        public float WholeTime
        {
            [Token(Token = "0x60110D4")]
            [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40", Slot = "9")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060110D4 nativeRVA=0x715F40.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.WholeTime__BackingField;
            }
            [Token(Token = "0x60110D5")]
            [Address(RVA = "0x715F50", Offset = "0x714950", VA = "0x180715F50")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060110D5 nativeRVA=0x715F50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.WholeTime__BackingField = value;
            }
        }

        [Token(Token = "0x17002987")]
        public bool ForceRemoved
        {
            [Token(Token = "0x60110D6")]
            [Address(RVA = "0x8A8D90", Offset = "0x8A7790", VA = "0x1808A8D90")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060110D6 nativeRVA=0x8A8D90.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ForceRemoved__BackingField;
            }
            [Token(Token = "0x60110D7")]
            [Address(RVA = "0x8A8DA0", Offset = "0x8A77A0", VA = "0x1808A8DA0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060110D7 nativeRVA=0x8A8DA0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.ForceRemoved__BackingField = value;
            }
        }

        [Token(Token = "0x17002988")]
        protected float StateCurrentTime
        {
            [Token(Token = "0x60110D8")]
            [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060110D8 nativeRVA=0xCCD1F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.StateCurrentTime__BackingField;
            }
            [Token(Token = "0x60110D9")]
            [Address(RVA = "0xE16DC0", Offset = "0xE157C0", VA = "0x180E16DC0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060110D9 nativeRVA=0xE16DC0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.StateCurrentTime__BackingField = value;
            }
        }

        [Token(Token = "0x17002989")]
        public bool WasPaused
        {
            [Token(Token = "0x60110DA")]
            [Address(RVA = "0xBE6A60", Offset = "0xBE5460", VA = "0x180BE6A60", Slot = "21")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060110DA nativeRVA=0xBE6A60.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.WasPaused__BackingField;
            }
            [Token(Token = "0x60110DB")]
            [Address(RVA = "0xCA9AB0", Offset = "0xCA84B0", VA = "0x180CA9AB0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060110DB nativeRVA=0xCA9AB0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.WasPaused__BackingField = value;
            }
        }

        [Token(Token = "0x1700298A")]
        public ActiveHealthController HealthController
        {
            [Token(Token = "0x60110DC")]
            [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060110DC nativeRVA=0x7226E0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.HealthController__BackingField;
            }
            [Token(Token = "0x60110DD")]
            [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110DD token=0x60110DD RVA=0x7226F0"); }
        }

        [Token(Token = "0x1700298B")]
        public float StateTime
        {
            [Token(Token = "0x60110DE")]
            [Address(RVA = "0xBE6AE0", Offset = "0xBE54E0", VA = "0x180BE6AE0")]
            get
            {
                // Reimplemented token=0x060110DE nativeRVA=0xBE6AE0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._stateTime;
            }
        }

        [Token(Token = "0x1700298C")]
        protected static EffectsSettings EffectsSettings
        {
            [Token(Token = "0x60110DF")]
            [Address(RVA = "0x10072C0", Offset = "0x1005CC0", VA = "0x1810072C0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110DF token=0x60110DF RVA=0x10072C0"); }
        }

        [Token(Token = "0x1700298D")]
        protected virtual float DefaultDelayTime
        {
            [Token(Token = "0x60110E0")]
            [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "28")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110E0 token=0x60110E0 RVA=0x7D5FC0"); }
        }

        [Token(Token = "0x1700298E")]
        protected virtual float DefaultBuildUpTime
        {
            [Token(Token = "0x60110E1")]
            [Address(RVA = "0x6C37D0", Offset = "0x6C21D0", VA = "0x1806C37D0", Slot = "29")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110E1 token=0x60110E1 RVA=0x6C37D0"); }
        }

        [Token(Token = "0x1700298F")]
        protected virtual float DefaultWorkTime
        {
            [Token(Token = "0x60110E2")]
            [Address(RVA = "0x1007340", Offset = "0x1005D40", VA = "0x181007340", Slot = "30")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110E2 token=0x60110E2 RVA=0x1007340"); }
        }

        [Token(Token = "0x17002990")]
        protected virtual float DefaultResidueTime
        {
            [Token(Token = "0x60110E3")]
            [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "31")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110E3 token=0x60110E3 RVA=0x7D5FC0"); }
        }

        [Token(Token = "0x17002991")]
        public int UpdateTime
        {
            [Token(Token = "0x60110E4")]
            [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060110E4 nativeRVA=0xCB3470.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.UpdateTime__BackingField;
            }
            [Token(Token = "0x60110E5")]
            [Address(RVA = "0xCC40B0", Offset = "0xCC2AB0", VA = "0x180CC40B0")]
            [CompilerGenerated]
            protected set
            {
                // Reimplemented token=0x060110E5 nativeRVA=0xCC40B0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.UpdateTime__BackingField = value;
            }
        }

        [Token(Token = "0x60110E6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "32")]
        protected virtual void Serialize(BinaryWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110E6 token=0x60110E6 RVA=0x6C2000");
        }

        [Token(Token = "0x60110E7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "33")]
        protected virtual void Restored()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110E7 token=0x60110E7 RVA=0x6C2000");
        }

        [Token(Token = "0x60110E8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "34")]
        protected virtual void Added()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110E8 token=0x60110E8 RVA=0x6C2000");
        }

        [Token(Token = "0x60110E9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "35")]
        protected virtual void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110E9 token=0x60110E9 RVA=0x6C2000");
        }

        [Token(Token = "0x60110EA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "36")]
        protected virtual void Residue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110EA token=0x60110EA RVA=0x6C2000");
        }

        [Token(Token = "0x60110EB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "37")]
        protected virtual void RegularUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110EB token=0x60110EB RVA=0x6C2000");
        }

        [Token(Token = "0x60110EC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "38")]
        protected virtual void ResidualUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110EC token=0x60110EC RVA=0x6C2000");
        }

        [Token(Token = "0x60110ED")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "39")]
        protected virtual void Removed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110ED token=0x60110ED RVA=0x6C2000");
        }

        [Token(Token = "0x60110EE")]
        public static TEffect Create<TEffect>(
            ActiveHealthController health,
            EBodyPart bodyPart,
            float? delayTime,
            float? workTime,
            float? residueTime,
            float? strength,
            int? updateTime,
            Action<Effect> initCallback
        )
            where TEffect : Effect, new()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110EE token=0x60110EE RVA=unavailable");
        }

        [Token(Token = "0x60110EF")]
        [Address(RVA = "0x1007350", Offset = "0x1005D50", VA = "0x181007350")]
        public static Effect Create(
            ActiveHealthController health,
            string effectType,
            EBodyPart bodyPart,
            Profile.HealthInfo.EffectInfo restoreInfo
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110EF token=0x60110EF RVA=0x1007350");
        }

        [Token(Token = "0x60110F0")]
        [Address(RVA = "0x1007510", Offset = "0x1005F10", VA = "0x181007510", Slot = "40")]
        protected virtual void Init(
            ActiveHealthController health,
            EBodyPart bodyPart,
            float? delayTime,
            float? workTime,
            float? residueTime,
            float strength,
            int? updateTime
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110F0 token=0x60110F0 RVA=0x1007510");
        }

        [Token(Token = "0x60110F1")]
        [Address(RVA = "0x1007830", Offset = "0x1006230", VA = "0x181007830")]
        public void SetEffectInfo(
            int id,
            IHealthController hController,
            Type type,
            EBodyPart bodyPart,
            float strength,
            float currentStrength,
            float delayTime,
            float stateTime,
            float workStateTime,
            float buildUpTime,
            float residueStateTime,
            int updateTime,
            EEffectState state
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110F1 token=0x60110F1 RVA=0x1007830");
        }

        [Token(Token = "0x60110F2")]
        [Address(RVA = "0x10079E0", Offset = "0x10063E0", VA = "0x1810079E0")]
        public void PauseEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110F2 token=0x60110F2 RVA=0x10079E0");
        }

        [Token(Token = "0x60110F3")]
        [Address(RVA = "0x10079F0", Offset = "0x10063F0", VA = "0x1810079F0")]
        public void ManualUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110F3 token=0x60110F3 RVA=0x10079F0");
        }

        [Token(Token = "0x60110F4")]
        [Address(RVA = "0x1007B50", Offset = "0x1006550", VA = "0x181007B50", Slot = "20")]
        public void Propagate()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110F4 token=0x60110F4 RVA=0x1007B50");
        }

        [Token(Token = "0x60110F5")]
        [Address(RVA = "0x1007B90", Offset = "0x1006590", VA = "0x181007B90", Slot = "41")]
        public virtual void AddWholeTime(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110F5 token=0x60110F5 RVA=0x1007B90");
        }

        [Token(Token = "0x60110F6")]
        [Address(RVA = "0x1007BA0", Offset = "0x10065A0", VA = "0x181007BA0", Slot = "42")]
        public virtual void ForceResidue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110F6 token=0x60110F6 RVA=0x1007BA0");
        }

        [Token(Token = "0x60110F7")]
        [Address(RVA = "0x1007BE0", Offset = "0x10065E0", VA = "0x181007BE0", Slot = "43")]
        public virtual void ForceRemove()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110F7 token=0x60110F7 RVA=0x1007BE0");
        }

        [Token(Token = "0x60110F8")]
        [Address(RVA = "0x1007C20", Offset = "0x1006620", VA = "0x181007C20", Slot = "44")]
        public virtual void UnPauseEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110F8 token=0x60110F8 RVA=0x1007C20");
        }

        [Token(Token = "0x60110F9")]
        [Address(RVA = "0x1007CB0", Offset = "0x10066B0", VA = "0x181007CB0")]
        private void NextState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110F9 token=0x60110F9 RVA=0x1007CB0");
        }

        [Token(Token = "0x60110FA")]
        [Address(RVA = "0x1008100", Offset = "0x1006B00", VA = "0x181008100")]
        public void AddWorkTime(float? time, bool reset)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110FA token=0x60110FA RVA=0x1008100");
        }

        [Token(Token = "0x60110FB")]
        [Address(RVA = "0x1008350", Offset = "0x1006D50", VA = "0x181008350", Slot = "45")]
        public virtual void SetResidueTime(float time)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110FB token=0x60110FB RVA=0x1008350");
        }

        [Token(Token = "0x60110FC")]
        [Address(RVA = "0x1008450", Offset = "0x1006E50", VA = "0x181008450", Slot = "46")]
        public virtual void SetStrength(float strength)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110FC token=0x60110FC RVA=0x1008450");
        }

        [Token(Token = "0x60110FD")]
        protected void AddSideEffect<TEffect>(
            EBodyPart bodyPart,
            [Optional] float? delayTime,
            [Optional] float? workTime,
            [Optional] float? residueTime,
            [Optional] float? strength
        )
            where TEffect : Effect, new()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110FD token=0x60110FD RVA=unavailable");
        }

        [Token(Token = "0x60110FE")]
        [Address(RVA = "0x1008610", Offset = "0x1007010", VA = "0x181008610")]
        private void RemoveSideEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110FE token=0x60110FE RVA=0x1008610");
        }

        [Token(Token = "0x60110FF")]
        [Address(RVA = "0x1008700", Offset = "0x1007100", VA = "0x181008700", Slot = "47")]
        protected virtual void SetHealthRatesPerSecond(float health, float energy, float hydration, float temperature)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110FF token=0x60110FF RVA=0x1008700");
        }

        [Token(Token = "0x6011100")]
        [Address(RVA = "0x1008A20", Offset = "0x1007420", VA = "0x181008A20", Slot = "48")]
        protected virtual void CalculateCurrentStrength(float deltaTime = 0f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011100 token=0x6011100 RVA=0x1008A20");
        }

        [Token(Token = "0x6011101")]
        [Address(RVA = "0x1008BE0", Offset = "0x10075E0", VA = "0x181008BE0", Slot = "49")]
        public virtual Profile.HealthInfo.EffectInfo Store()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011101 token=0x6011101 RVA=0x1008BE0");
        }

        [Token(Token = "0x6011102")]
        [Address(RVA = "0x1008C20", Offset = "0x1007620", VA = "0x181008C20")]
        public void SerializeState(BinaryWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011102 token=0x6011102 RVA=0x1008C20");
        }

        [Token(Token = "0x6011103")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        protected Effect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011103 token=0x6011103 RVA=0x6C2000");
        }

        [Token(Token = "0x6011104")]
        [Address(RVA = "0x1008DB0", Offset = "0x10077B0", VA = "0x181008DB0")]
        [CompilerGenerated]
        private void _003CUnPauseEffect_003Eg__AddedState_007C118_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011104 token=0x6011104 RVA=0x1008DB0");
        }

        [Token(Token = "0x6011105")]
        [Address(RVA = "0x1008E20", Offset = "0x1007820", VA = "0x181008E20")]
        [CompilerGenerated]
        private void _003CUnPauseEffect_003Eg__StartedState_007C118_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011105 token=0x6011105 RVA=0x1008E20");
        }
    }

    [Token(Token = "0x2002B7D")]
    public sealed class ImmunityController
    {
        [Token(Token = "0x400F027")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly ActiveHealthController _healthController;

        [Token(Token = "0x400F028")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private HashSet<string> _immunitySettings;

        [Token(Token = "0x400F029")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private bool _sweepDone;

        [Token(Token = "0x400F02A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private static readonly Dictionary<Type, Type> _suppressedTypeMap;

        [Token(Token = "0x400F02B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        private static readonly HashSet<Type> _residueImmediatelyTypes;

        [Token(Token = "0x6011106")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public ImmunityController(ActiveHealthController healthController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011106 token=0x6011106 RVA=0x700780");
        }

        [Token(Token = "0x6011107")]
        [Address(RVA = "0x1008E90", Offset = "0x1007890", VA = "0x181008E90")]
        private void EnsureImmunitySettingsLoaded()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011107 token=0x6011107 RVA=0x1008E90");
        }

        [Token(Token = "0x6011108")]
        [Address(RVA = "0x1008FF0", Offset = "0x10079F0", VA = "0x181008FF0")]
        private bool IsImmune(Type effectType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011108 token=0x6011108 RVA=0x1008FF0");
        }

        [Token(Token = "0x6011109")]
        [Address(RVA = "0x1009110", Offset = "0x1007B10", VA = "0x181009110")]
        private bool IsImmune(string effectName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011109 token=0x6011109 RVA=0x1009110");
        }

        [Token(Token = "0x601110A")]
        [Address(RVA = "0x1009190", Offset = "0x1007B90", VA = "0x181009190")]
        public Type TryGetSuppressedType(Type effectType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601110A token=0x601110A RVA=0x1009190");
        }

        [Token(Token = "0x601110B")]
        [Address(RVA = "0x1009280", Offset = "0x1007C80", VA = "0x181009280")]
        public string TryMapToSuppressedByName(string effectName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601110B token=0x601110B RVA=0x1009280");
        }

        [Token(Token = "0x601110C")]
        [Address(RVA = "0x10094D0", Offset = "0x1007ED0", VA = "0x1810094D0")]
        public bool HasDestroyLimbSpeedImmunity(EBodyPart bodyPart)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601110C token=0x601110C RVA=0x10094D0");
        }

        [Token(Token = "0x601110D")]
        [Address(RVA = "0x10095A0", Offset = "0x1007FA0", VA = "0x1810095A0")]
        public void TryApplyImmunityPolicy(Effect effectInstance)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601110D token=0x601110D RVA=0x10095A0");
        }

        [Token(Token = "0x601110E")]
        [Address(RVA = "0x1009610", Offset = "0x1008010", VA = "0x181009610")]
        public void TrySweepExistingOnce()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601110E token=0x601110E RVA=0x1009610");
        }

        [Token(Token = "0x601110F")]
        [Address(RVA = "0x10097C0", Offset = "0x10081C0", VA = "0x1810097C0")]
        private void ApplyPolicy(Type effectType, Effect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601110F token=0x601110F RVA=0x10097C0");
        }

        [Token(Token = "0x6011110")]
        [Address(RVA = "0x10098A0", Offset = "0x10082A0", VA = "0x1810098A0")]
        static ImmunityController()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011110 token=0x6011110 RVA=0x10098A0");
        }
    }

    [Token(Token = "0x2002B7E")]
    protected class Berserk : Effect, IBerserk, IHealthEffect, IDesirable
    {
        [Token(Token = "0x17002992")]
        protected override float DefaultDelayTime
        {
            [Token(Token = "0x6011111")]
            [Address(RVA = "0x100A1C0", Offset = "0x1008BC0", VA = "0x18100A1C0", Slot = "28")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011111 token=0x6011111 RVA=0x100A1C0"); }
        }

        [Token(Token = "0x17002993")]
        protected override float DefaultWorkTime
        {
            [Token(Token = "0x6011112")]
            [Address(RVA = "0x100A1F0", Offset = "0x1008BF0", VA = "0x18100A1F0", Slot = "30")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011112 token=0x6011112 RVA=0x100A1F0"); }
        }

        [Token(Token = "0x17002994")]
        protected override float DefaultResidueTime
        {
            [Token(Token = "0x6011113")]
            [Address(RVA = "0x100A220", Offset = "0x1008C20", VA = "0x18100A220", Slot = "31")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011113 token=0x6011113 RVA=0x100A220"); }
        }

        [Token(Token = "0x6011114")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Berserk()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011114 token=0x6011114 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B7F")]
    protected class LightBleeding
        : Bleeding,
            ILightBleeding,
            IBleeding,
            IRestorable,
            IExperienceHealthEffect,
            IHealthEffect,
            IQuickHealHealthEffect
    {
        [Token(Token = "0x17002995")]
        protected override EffectsSettings.BleedingSettings Settings
        {
            [Token(Token = "0x6011115")]
            [Address(RVA = "0x100A250", Offset = "0x1008C50", VA = "0x18100A250", Slot = "50")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011115 token=0x6011115 RVA=0x100A250"); }
        }

        [Token(Token = "0x17002996")]
        protected override DamageInfo DamageInfo
        {
            [Token(Token = "0x6011116")]
            [Address(RVA = "0x100A270", Offset = "0x1008C70", VA = "0x18100A270", Slot = "51")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011116 token=0x6011116 RVA=0x100A270"); }
        }

        [Token(Token = "0x6011117")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public LightBleeding()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011117 token=0x6011117 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B80")]
    protected class HeavyBleeding
        : Bleeding,
            IHeavyBleeding,
            IBleeding,
            IRestorable,
            IExperienceHealthEffect,
            IHealthEffect,
            IQuickHealHealthEffect
    {
        [Token(Token = "0x17002997")]
        protected override EffectsSettings.BleedingSettings Settings
        {
            [Token(Token = "0x6011118")]
            [Address(RVA = "0x100A350", Offset = "0x1008D50", VA = "0x18100A350", Slot = "50")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011118 token=0x6011118 RVA=0x100A350"); }
        }

        [Token(Token = "0x17002998")]
        protected override DamageInfo DamageInfo
        {
            [Token(Token = "0x6011119")]
            [Address(RVA = "0x100A370", Offset = "0x1008D70", VA = "0x18100A370", Slot = "51")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011119 token=0x6011119 RVA=0x100A370"); }
        }

        [Token(Token = "0x601111A")]
        [Address(RVA = "0x100A450", Offset = "0x1008E50", VA = "0x18100A450", Slot = "39")]
        protected override void Removed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601111A token=0x601111A RVA=0x100A450");
        }

        [Token(Token = "0x601111B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public HeavyBleeding()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601111B token=0x601111B RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B81")]
    protected abstract class Bleeding : Effect
    {
        [Token(Token = "0x400F02C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private float _curHealthDamage;

        [Token(Token = "0x400F02D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
        private float _healthLoopTime;

        [Token(Token = "0x400F02E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private float _healthCurLoopTime;

        [Token(Token = "0x400F02F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
        private float _energyCurLoopTime;

        [Token(Token = "0x400F030")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        private float _totalHealthDamage;

        [Token(Token = "0x400F031")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x9C")]
        private float _totalEnergyDamage;

        [Token(Token = "0x17002999")]
        protected abstract EffectsSettings.BleedingSettings Settings
        {
            [Token(Token = "0x601111C")]
            get;
        }

        [Token(Token = "0x1700299A")]
        protected float DamageEnergy
        {
            [Token(Token = "0x601111D")]
            [Address(RVA = "0x100A4C0", Offset = "0x1008EC0", VA = "0x18100A4C0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601111D token=0x601111D RVA=0x100A4C0"); }
        }

        [Token(Token = "0x1700299B")]
        protected float EnergyLoopTime
        {
            [Token(Token = "0x601111E")]
            [Address(RVA = "0x100A4F0", Offset = "0x1008EF0", VA = "0x18100A4F0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601111E token=0x601111E RVA=0x100A4F0"); }
        }

        [Token(Token = "0x1700299C")]
        protected abstract DamageInfo DamageInfo
        {
            [Token(Token = "0x601111F")]
            get;
        }

        [Token(Token = "0x1700299D")]
        protected override float DefaultDelayTime
        {
            [Token(Token = "0x6011120")]
            [Address(RVA = "0x100A520", Offset = "0x1008F20", VA = "0x18100A520", Slot = "28")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011120 token=0x6011120 RVA=0x100A520"); }
        }

        [Token(Token = "0x1700299E")]
        protected override float DefaultResidueTime
        {
            [Token(Token = "0x6011121")]
            [Address(RVA = "0x100A550", Offset = "0x1008F50", VA = "0x18100A550", Slot = "31")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011121 token=0x6011121 RVA=0x100A550"); }
        }

        [Token(Token = "0x1700299F")]
        protected override float DefaultWorkTime
        {
            [Token(Token = "0x6011122")]
            [Address(RVA = "0x100A580", Offset = "0x1008F80", VA = "0x18100A580", Slot = "30")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011122 token=0x6011122 RVA=0x100A580"); }
        }

        [Token(Token = "0x170029A0")]
        public int HealExperience
        {
            [Token(Token = "0x6011123")]
            [Address(RVA = "0x100A670", Offset = "0x1009070", VA = "0x18100A670", Slot = "52")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011123 token=0x6011123 RVA=0x100A670"); }
        }

        [Token(Token = "0x170029A1")]
        public float RemovePrice
        {
            [Token(Token = "0x6011124")]
            [Address(RVA = "0x100A6A0", Offset = "0x10090A0", VA = "0x18100A6A0", Slot = "53")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011124 token=0x6011124 RVA=0x100A6A0"); }
        }

        [Token(Token = "0x6011125")]
        [Address(RVA = "0x100A6D0", Offset = "0x10090D0", VA = "0x18100A6D0", Slot = "54")]
        public virtual void ResetParameters(bool hasDehydration)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011125 token=0x6011125 RVA=0x100A6D0");
        }

        [Token(Token = "0x6011126")]
        [Address(RVA = "0x100AA80", Offset = "0x1009480", VA = "0x18100AA80", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011126 token=0x6011126 RVA=0x100AA80");
        }

        [Token(Token = "0x6011127")]
        [Address(RVA = "0x100AB30", Offset = "0x1009530", VA = "0x18100AB30", Slot = "37")]
        protected override void RegularUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011127 token=0x6011127 RVA=0x100AB30");
        }

        [Token(Token = "0x6011128")]
        [Address(RVA = "0x100AD20", Offset = "0x1009720", VA = "0x18100AD20", Slot = "47")]
        protected override void SetHealthRatesPerSecond(float health, float energy, float hydration, float temperature)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011128 token=0x6011128 RVA=0x100AD20");
        }

        [Token(Token = "0x6011129")]
        [Address(RVA = "0x100AD80", Offset = "0x1009780", VA = "0x18100AD80")]
        private void BleedHealth()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011129 token=0x6011129 RVA=0x100AD80");
        }

        [Token(Token = "0x601112A")]
        [Address(RVA = "0x100B1D0", Offset = "0x1009BD0", VA = "0x18100B1D0")]
        private void BleedEnergy()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601112A token=0x601112A RVA=0x100B1D0");
        }

        [Token(Token = "0x601112B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        protected Bleeding()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601112B token=0x601112B RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B82")]
    protected class LightBleedingSuppressed : Effect, ILightBleedingSuppressed, ISuppressedEffect
    {
        [Token(Token = "0x170029A2")]
        protected override float DefaultDelayTime
        {
            [Token(Token = "0x601112C")]
            [Address(RVA = "0x100B320", Offset = "0x1009D20", VA = "0x18100B320", Slot = "28")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601112C token=0x601112C RVA=0x100B320"); }
        }

        [Token(Token = "0x170029A3")]
        protected override float DefaultResidueTime
        {
            [Token(Token = "0x601112D")]
            [Address(RVA = "0x100B350", Offset = "0x1009D50", VA = "0x18100B350", Slot = "31")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601112D token=0x601112D RVA=0x100B350"); }
        }

        [Token(Token = "0x601112E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public LightBleedingSuppressed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601112E token=0x601112E RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B83")]
    protected class HeavyBleedingSuppressed : Effect, IHeavyBleedingSuppressed, ISuppressedEffect
    {
        [Token(Token = "0x170029A4")]
        protected override float DefaultDelayTime
        {
            [Token(Token = "0x601112F")]
            [Address(RVA = "0x100B380", Offset = "0x1009D80", VA = "0x18100B380", Slot = "28")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601112F token=0x601112F RVA=0x100B380"); }
        }

        [Token(Token = "0x170029A5")]
        protected override float DefaultResidueTime
        {
            [Token(Token = "0x6011130")]
            [Address(RVA = "0x100B3B0", Offset = "0x1009DB0", VA = "0x18100B3B0", Slot = "31")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011130 token=0x6011130 RVA=0x100B3B0"); }
        }

        [Token(Token = "0x6011131")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public HeavyBleedingSuppressed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011131 token=0x6011131 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B84")]
    protected class BodyTemperature : Effect, IBodyTemperature, IHealthEffect, IDesirable
    {
        [Token(Token = "0x400F032")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private float _lastStrength;

        [Token(Token = "0x400F033")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
        private float _currentLoopTime;

        [Token(Token = "0x400F034")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private float _loopTime;

        [Token(Token = "0x170029A6")]
        protected override float DefaultBuildUpTime
        {
            [Token(Token = "0x6011132")]
            [Address(RVA = "0x100B3E0", Offset = "0x1009DE0", VA = "0x18100B3E0", Slot = "29")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011132 token=0x6011132 RVA=0x100B3E0"); }
        }

        [Token(Token = "0x170029A7")]
        protected override float DefaultResidueTime
        {
            [Token(Token = "0x6011133")]
            [Address(RVA = "0x100B410", Offset = "0x1009E10", VA = "0x18100B410", Slot = "31")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011133 token=0x6011133 RVA=0x100B410"); }
        }

        [Token(Token = "0x6011134")]
        [Address(RVA = "0x100B440", Offset = "0x1009E40", VA = "0x18100B440", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011134 token=0x6011134 RVA=0x100B440");
        }

        [Token(Token = "0x6011135")]
        [Address(RVA = "0x100B4D0", Offset = "0x1009ED0", VA = "0x18100B4D0", Slot = "36")]
        protected override void Residue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011135 token=0x6011135 RVA=0x100B4D0");
        }

        [Token(Token = "0x6011136")]
        [Address(RVA = "0x100B540", Offset = "0x1009F40", VA = "0x18100B540", Slot = "39")]
        protected override void Removed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011136 token=0x6011136 RVA=0x100B540");
        }

        [Token(Token = "0x6011137")]
        [Address(RVA = "0x100B5A0", Offset = "0x1009FA0", VA = "0x18100B5A0", Slot = "38")]
        protected override void ResidualUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011137 token=0x6011137 RVA=0x100B5A0");
        }

        [Token(Token = "0x6011138")]
        [Address(RVA = "0x100B5C0", Offset = "0x1009FC0", VA = "0x18100B5C0", Slot = "37")]
        protected override void RegularUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011138 token=0x6011138 RVA=0x100B5C0");
        }

        [Token(Token = "0x6011139")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public BodyTemperature()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011139 token=0x6011139 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B85")]
    protected class ChronicStaminaFatigue : Effect, IChronicStaminaFatigue, IHealthEffect, IEffectTriggersUIPanel
    {
        [Token(Token = "0x400F035")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private float _nextTick;

        [Token(Token = "0x400F036")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private EffectDescription _effectDescription;

        [Token(Token = "0x400F037")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        private List<SimpleBuffDescription> _buffs;

        [Token(Token = "0x170029A8")]
        public override EffectDescription[] DisplayableVariations
        {
            [Token(Token = "0x601113A")]
            [Address(RVA = "0x100B770", Offset = "0x100A170", VA = "0x18100B770", Slot = "22")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601113A token=0x601113A RVA=0x100B770"); }
        }

        [Token(Token = "0x170029A9")]
        private float Rate
        {
            [Token(Token = "0x601113B")]
            [Address(RVA = "0x100B890", Offset = "0x100A290", VA = "0x18100B890")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601113B token=0x601113B RVA=0x100B890"); }
        }

        [Token(Token = "0x601113C")]
        [Address(RVA = "0x100B900", Offset = "0x100A300", VA = "0x18100B900")]
        public EffectDescription[] CustomVariation(IHealthEffect effect, bool exactTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601113C token=0x601113C RVA=0x100B900");
        }

        [Token(Token = "0x601113D")]
        [Address(RVA = "0x100BA30", Offset = "0x100A430", VA = "0x18100BA30")]
        private List<SimpleBuffDescription> GetBuffs()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601113D token=0x601113D RVA=0x100BA30");
        }

        [Token(Token = "0x601113E")]
        [Address(RVA = "0x100BD30", Offset = "0x100A730", VA = "0x18100BD30")]
        private string GetCustomString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601113E token=0x601113E RVA=0x100BD30");
        }

        [Token(Token = "0x601113F")]
        [Address(RVA = "0x100BE80", Offset = "0x100A880", VA = "0x18100BE80", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601113F token=0x601113F RVA=0x100BE80");
        }

        [Token(Token = "0x6011140")]
        [Address(RVA = "0x100BF50", Offset = "0x100A950", VA = "0x18100BF50", Slot = "37")]
        protected override void RegularUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011140 token=0x6011140 RVA=0x100BF50");
        }

        [Token(Token = "0x6011141")]
        [Address(RVA = "0x100C080", Offset = "0x100AA80", VA = "0x18100C080", Slot = "46")]
        public override void SetStrength(float strength)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011141 token=0x6011141 RVA=0x100C080");
        }

        [Token(Token = "0x6011142")]
        [Address(RVA = "0x100C0E0", Offset = "0x100AAE0", VA = "0x18100C0E0")]
        public ChronicStaminaFatigue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011142 token=0x6011142 RVA=0x100C0E0");
        }

        [Token(Token = "0x6011143")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        [CompilerGenerated]
        private float _003CGetBuffs_003Eb__8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011143 token=0x6011143 RVA=0x715F40");
        }
    }

    [Token(Token = "0x2002B86")]
    protected class Contusion : Effect, IContusion, IHealthEffect, IStackable
    {
        [Token(Token = "0x400F038")]
        private const float DEFAULT_FORCE_RESIDUE_TIME = 2f;

        [Token(Token = "0x6011144")]
        [Address(RVA = "0x100C1A0", Offset = "0x100ABA0", VA = "0x18100C1A0", Slot = "42")]
        public override void ForceResidue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011144 token=0x6011144 RVA=0x100C1A0");
        }

        [Token(Token = "0x6011145")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Contusion()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011145 token=0x6011145 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B87")]
    protected sealed class DamageModifier : Effect, IDamageModifier, IHealthEffect
    {
        [Token(Token = "0x170029AA")]
        private float DamageMultiplier
        {
            [Token(Token = "0x6011146")]
            [Address(RVA = "0x100C200", Offset = "0x100AC00", VA = "0x18100C200")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011146 token=0x6011146 RVA=0x100C200"); }
        }

        [Token(Token = "0x6011147")]
        [Address(RVA = "0x100C210", Offset = "0x100AC10", VA = "0x18100C210", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011147 token=0x6011147 RVA=0x100C210");
        }

        [Token(Token = "0x6011148")]
        [Address(RVA = "0x100C290", Offset = "0x100AC90", VA = "0x18100C290", Slot = "36")]
        protected override void Residue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011148 token=0x6011148 RVA=0x100C290");
        }

        [Token(Token = "0x6011149")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public DamageModifier()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011149 token=0x6011149 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B88")]
    protected class Dehydration : Effect, IDehydration, IHealthEffect, IRestorable
    {
        [Token(Token = "0x400F039")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private float _lastDamage;

        [Token(Token = "0x400F03A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
        private float _damageCurLoopTime;

        [Token(Token = "0x170029AB")]
        protected override float DefaultDelayTime
        {
            [Token(Token = "0x601114A")]
            [Address(RVA = "0x100C310", Offset = "0x100AD10", VA = "0x18100C310", Slot = "28")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601114A token=0x601114A RVA=0x100C310"); }
        }

        [Token(Token = "0x170029AC")]
        protected override float DefaultResidueTime
        {
            [Token(Token = "0x601114B")]
            [Address(RVA = "0x100C340", Offset = "0x100AD40", VA = "0x18100C340", Slot = "31")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601114B token=0x601114B RVA=0x100C340"); }
        }

        [Token(Token = "0x170029AD")]
        private float Damage
        {
            [Token(Token = "0x601114C")]
            [Address(RVA = "0x100C370", Offset = "0x100AD70", VA = "0x18100C370")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601114C token=0x601114C RVA=0x100C370"); }
        }

        [Token(Token = "0x601114D")]
        [Address(RVA = "0x100C3D0", Offset = "0x100ADD0", VA = "0x18100C3D0", Slot = "34")]
        protected override void Added()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601114D token=0x601114D RVA=0x100C3D0");
        }

        [Token(Token = "0x601114E")]
        [Address(RVA = "0x100C450", Offset = "0x100AE50", VA = "0x18100C450", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601114E token=0x601114E RVA=0x100C450");
        }

        [Token(Token = "0x601114F")]
        [Address(RVA = "0x100C840", Offset = "0x100B240", VA = "0x18100C840", Slot = "37")]
        protected override void RegularUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601114F token=0x601114F RVA=0x100C840");
        }

        [Token(Token = "0x6011150")]
        [Address(RVA = "0x100CCD0", Offset = "0x100B6D0", VA = "0x18100CCD0", Slot = "36")]
        protected override void Residue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011150 token=0x6011150 RVA=0x100CCD0");
        }

        [Token(Token = "0x6011151")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Dehydration()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011151 token=0x6011151 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B89")]
    protected class Disorientation : Effect, IDisorientation, IHealthEffect
    {
        [Token(Token = "0x6011152")]
        [Address(RVA = "0x100CEE0", Offset = "0x100B8E0", VA = "0x18100CEE0", Slot = "38")]
        protected override void ResidualUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011152 token=0x6011152 RVA=0x100CEE0");
        }

        [Token(Token = "0x6011153")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Disorientation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011153 token=0x6011153 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B8A")]
    protected sealed class Encumbered : Effect, IEncumbered, IHealthEffect, IEffectTriggersUIPanel
    {
        [Token(Token = "0x400F03B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private readonly List<SimpleBuffDescription> _tips;

        [Token(Token = "0x400F03C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private Action _unsub;

        [Token(Token = "0x400F03D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        private EffectDescription _effectDescription;

        [Token(Token = "0x170029AE")]
        public override EffectDescription[] DisplayableVariations
        {
            [Token(Token = "0x6011154")]
            [Address(RVA = "0x100CFB0", Offset = "0x100B9B0", VA = "0x18100CFB0", Slot = "22")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011154 token=0x6011154 RVA=0x100CFB0"); }
        }

        [Token(Token = "0x6011155")]
        [Address(RVA = "0x100CFC0", Offset = "0x100B9C0", VA = "0x18100CFC0")]
        private EffectDescription[] GetDisplayVariations(IHealthEffect effect, bool exactTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011155 token=0x6011155 RVA=0x100CFC0");
        }

        [Token(Token = "0x6011156")]
        [Address(RVA = "0x100D230", Offset = "0x100BC30", VA = "0x18100D230")]
        public void UpdateDebuffs()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011156 token=0x6011156 RVA=0x100D230");
        }

        [Token(Token = "0x6011157")]
        [Address(RVA = "0xDCFC80", Offset = "0xDCE680", VA = "0x180DCFC80", Slot = "39")]
        protected override void Removed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011157 token=0x6011157 RVA=0xDCFC80");
        }

        [Token(Token = "0x6011158")]
        [Address(RVA = "0x100D750", Offset = "0x100C150", VA = "0x18100D750")]
        private void PhysicalOnWeightRelatedValuesUpdated()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011158 token=0x6011158 RVA=0x100D750");
        }

        [Token(Token = "0x6011159")]
        [Address(RVA = "0x100D7A0", Offset = "0x100C1A0", VA = "0x18100D7A0")]
        public Encumbered()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011159 token=0x6011159 RVA=0x100D7A0");
        }

        [Token(Token = "0x601115A")]
        [Address(RVA = "0x100D860", Offset = "0x100C260", VA = "0x18100D860")]
        [CompilerGenerated]
        private void _003CGetDisplayVariations_003Eb__5_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601115A token=0x601115A RVA=0x100D860");
        }
    }

    [Token(Token = "0x2002B8B")]
    protected class Endurance : Effect<EnduranceEffectStore>, IEndurance, IHealthEffect
    {
        [Token(Token = "0x170029AF")]
        public bool Absolute
        {
            [Token(Token = "0x601115B")]
            [Address(RVA = "0x742320", Offset = "0x740D20", VA = "0x180742320", Slot = "50")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601115B token=0x601115B RVA=0x742320"); }
        }

        [Token(Token = "0x601115C")]
        [Address(RVA = "0x742330", Offset = "0x740D30", VA = "0x180742330")]
        public void Init(bool absolute)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601115C token=0x601115C RVA=0x742330");
        }

        [Token(Token = "0x601115D")]
        [Address(RVA = "0x100D970", Offset = "0x100C370", VA = "0x18100D970", Slot = "32")]
        protected override void Serialize(BinaryWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601115D token=0x601115D RVA=0x100D970");
        }

        [Token(Token = "0x601115E")]
        [Address(RVA = "0x100D9B0", Offset = "0x100C3B0", VA = "0x18100D9B0", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601115E token=0x601115E RVA=0x100D9B0");
        }

        [Token(Token = "0x601115F")]
        [Address(RVA = "0x100DA00", Offset = "0x100C400", VA = "0x18100DA00", Slot = "36")]
        protected override void Residue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601115F token=0x601115F RVA=0x100DA00");
        }

        [Token(Token = "0x6011160")]
        [Address(RVA = "0x100DA50", Offset = "0x100C450", VA = "0x18100DA50")]
        public Endurance()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011160 token=0x6011160 RVA=0x100DA50");
        }
    }

    [Token(Token = "0x2002B8C")]
    protected class Exhaustion : Effect, IExhaustion, IHealthEffect, IRestorable
    {
        [Token(Token = "0x400F03E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private float _lastDamage;

        [Token(Token = "0x400F03F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
        private float _damageCurLoopTime;

        [Token(Token = "0x170029B0")]
        protected override float DefaultDelayTime
        {
            [Token(Token = "0x6011161")]
            [Address(RVA = "0x100DA80", Offset = "0x100C480", VA = "0x18100DA80", Slot = "28")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011161 token=0x6011161 RVA=0x100DA80"); }
        }

        [Token(Token = "0x170029B1")]
        protected override float DefaultResidueTime
        {
            [Token(Token = "0x6011162")]
            [Address(RVA = "0x100DAB0", Offset = "0x100C4B0", VA = "0x18100DAB0", Slot = "31")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011162 token=0x6011162 RVA=0x100DAB0"); }
        }

        [Token(Token = "0x170029B2")]
        private float Damage
        {
            [Token(Token = "0x6011163")]
            [Address(RVA = "0x100DAE0", Offset = "0x100C4E0", VA = "0x18100DAE0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011163 token=0x6011163 RVA=0x100DAE0"); }
        }

        [Token(Token = "0x6011164")]
        [Address(RVA = "0x100DB40", Offset = "0x100C540", VA = "0x18100DB40", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011164 token=0x6011164 RVA=0x100DB40");
        }

        [Token(Token = "0x6011165")]
        [Address(RVA = "0x100DCF0", Offset = "0x100C6F0", VA = "0x18100DCF0", Slot = "37")]
        protected override void RegularUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011165 token=0x6011165 RVA=0x100DCF0");
        }

        [Token(Token = "0x6011166")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Exhaustion()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011166 token=0x6011166 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B8D")]
    protected class Existence : Effect, IExistence, IHealthEffect, IDesirable
    {
        [Token(Token = "0x400F040")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private float _energyCurLoopTime;

        [Token(Token = "0x400F041")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
        private float _energyLoopTime;

        [Token(Token = "0x400F042")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private float _hydrationCurLoopTime;

        [Token(Token = "0x400F043")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
        private float _hydrationLoopTime;

        [Token(Token = "0x400F044")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        private bool _destroyedStomach;

        [Token(Token = "0x6011167")]
        [Address(RVA = "0x100E2B0", Offset = "0x100CCB0", VA = "0x18100E2B0", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011167 token=0x6011167 RVA=0x100E2B0");
        }

        [Token(Token = "0x6011168")]
        [Address(RVA = "0x100E440", Offset = "0x100CE40", VA = "0x18100E440", Slot = "37")]
        protected override void RegularUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011168 token=0x6011168 RVA=0x100E440");
        }

        [Token(Token = "0x6011169")]
        [Address(RVA = "0x100E7B0", Offset = "0x100D1B0", VA = "0x18100E7B0")]
        private float GetEnergyDamage()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011169 token=0x6011169 RVA=0x100E7B0");
        }

        [Token(Token = "0x601116A")]
        [Address(RVA = "0x100E830", Offset = "0x100D230", VA = "0x18100E830")]
        private float GetHydrationDamage()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601116A token=0x601116A RVA=0x100E830");
        }

        [Token(Token = "0x601116B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Existence()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601116B token=0x601116B RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B8E")]
    protected class Flash : Effect, IFlash, IHealthEffect, ISyncableEffect
    {
        [Token(Token = "0x400F045")]
        private const float EYE_BURN_MAX_TIME = 100f;

        [Token(Token = "0x400F046")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private Vector3 _position;

        [Token(Token = "0x400F047")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
        private float _distanceStrngth;

        [Token(Token = "0x400F048")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        private float _normalTime;

        [Token(Token = "0x400F049")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        private Action<SyncHealthPacket> _sendPacketAction;

        [Token(Token = "0x400F04A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        private float _absTime;

        [Token(Token = "0x601116C")]
        [Address(RVA = "0x100E8B0", Offset = "0x100D2B0", VA = "0x18100E8B0")]
        public void SetParams(Vector3 position, float distanceStrength, float normalTime, Action<SyncHealthPacket> sendPacketAction)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601116C token=0x601116C RVA=0x100E8B0");
        }

        [Token(Token = "0x601116D")]
        [Address(RVA = "0x100E950", Offset = "0x100D350", VA = "0x18100E950", Slot = "50")]
        public void Sync()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601116D token=0x601116D RVA=0x100E950");
        }

        [Token(Token = "0x601116E")]
        [Address(RVA = "0x100EA10", Offset = "0x100D410", VA = "0x18100EA10", Slot = "51")]
        public void Update(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601116E token=0x601116E RVA=0x100EA10");
        }

        [Token(Token = "0x601116F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Flash()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601116F token=0x601116F RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B8F")]
    protected class Fracture : Effect, IFracture, IRestorable, IExperienceHealthEffect, IHealthEffect, IQuickHealHealthEffect
    {
        [Token(Token = "0x170029B3")]
        protected EffectsSettings.FractureSettings FractureSettings
        {
            [Token(Token = "0x6011170")]
            [Address(RVA = "0x100EA30", Offset = "0x100D430", VA = "0x18100EA30")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011170 token=0x6011170 RVA=0x100EA30"); }
        }

        [Token(Token = "0x170029B4")]
        protected override float DefaultDelayTime
        {
            [Token(Token = "0x6011171")]
            [Address(RVA = "0x100EA50", Offset = "0x100D450", VA = "0x18100EA50", Slot = "28")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011171 token=0x6011171 RVA=0x100EA50"); }
        }

        [Token(Token = "0x170029B5")]
        protected override float DefaultResidueTime
        {
            [Token(Token = "0x6011172")]
            [Address(RVA = "0x100EA80", Offset = "0x100D480", VA = "0x18100EA80", Slot = "31")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011172 token=0x6011172 RVA=0x100EA80"); }
        }

        [Token(Token = "0x170029B6")]
        public int HealExperience
        {
            [Token(Token = "0x6011173")]
            [Address(RVA = "0x100EAB0", Offset = "0x100D4B0", VA = "0x18100EAB0", Slot = "50")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011173 token=0x6011173 RVA=0x100EAB0"); }
        }

        [Token(Token = "0x170029B7")]
        public float RemovePrice
        {
            [Token(Token = "0x6011174")]
            [Address(RVA = "0x100EAE0", Offset = "0x100D4E0", VA = "0x18100EAE0", Slot = "51")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011174 token=0x6011174 RVA=0x100EAE0"); }
        }

        [Token(Token = "0x6011175")]
        [Address(RVA = "0x100EB10", Offset = "0x100D510", VA = "0x18100EB10", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011175 token=0x6011175 RVA=0x100EB10");
        }

        [Token(Token = "0x6011176")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Fracture()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011176 token=0x6011176 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B90")]
    protected class FractureSuppressed : Effect, IFractureSuppressed, ISuppressedEffect
    {
        [Token(Token = "0x170029B8")]
        protected override float DefaultDelayTime
        {
            [Token(Token = "0x6011177")]
            [Address(RVA = "0x100EA50", Offset = "0x100D450", VA = "0x18100EA50", Slot = "28")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011177 token=0x6011177 RVA=0x100EA50"); }
        }

        [Token(Token = "0x170029B9")]
        protected override float DefaultResidueTime
        {
            [Token(Token = "0x6011178")]
            [Address(RVA = "0x100EA80", Offset = "0x100D480", VA = "0x18100EA80", Slot = "31")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011178 token=0x6011178 RVA=0x100EA80"); }
        }

        [Token(Token = "0x6011179")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public FractureSuppressed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011179 token=0x6011179 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B91")]
    protected sealed class Frostbite : Effect, IFrostbite, IHealthEffect, IEffectTriggersUIPanel
    {
        [Token(Token = "0x601117A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Frostbite()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601117A token=0x601117A RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B92")]
    protected class FullHealthRegenerationEffect : Effect, IFullHealthRegenerationEffect, IHealthEffect, IRestorable
    {
        [Token(Token = "0x601117B")]
        [Address(RVA = "0x100EB90", Offset = "0x100D590", VA = "0x18100EB90", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601117B token=0x601117B RVA=0x100EB90");
        }

        [Token(Token = "0x601117C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public FullHealthRegenerationEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601117C token=0x601117C RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B93")]
    protected sealed class HalloweenBuff : Effect, IHalloweenBuff, IHealthEffect
    {
        [Token(Token = "0x601117D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public HalloweenBuff()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601117D token=0x601117D RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B94")]
    protected class HealthBoost : Effect, IHealthBoost, IHealthEffect
    {
        [Token(Token = "0x400F04B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private float _healthRate;

        [Token(Token = "0x400F04C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
        private float _loopTime;

        [Token(Token = "0x400F04D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private float _currentLoopTime;

        [Token(Token = "0x601117E")]
        [Address(RVA = "0x100EC40", Offset = "0x100D640", VA = "0x18100EC40", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601117E token=0x601117E RVA=0x100EC40");
        }

        [Token(Token = "0x601117F")]
        [Address(RVA = "0x100ED60", Offset = "0x100D760", VA = "0x18100ED60", Slot = "37")]
        protected override void RegularUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601117F token=0x601117F RVA=0x100ED60");
        }

        [Token(Token = "0x6011180")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public HealthBoost()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011180 token=0x6011180 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B95")]
    protected sealed class ImmunityPreventedNegativeEffect : Effect, IImmunityPreventedNegativeEffect, IHealthEffect, IEffectTriggersUIPanel
    {
        [Token(Token = "0x170029BA")]
        protected override float DefaultResidueTime
        {
            [Token(Token = "0x6011181")]
            [Address(RVA = "0x100F1F0", Offset = "0x100DBF0", VA = "0x18100F1F0", Slot = "31")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011181 token=0x6011181 RVA=0x100F1F0"); }
        }

        [Token(Token = "0x170029BB")]
        protected override float DefaultWorkTime
        {
            [Token(Token = "0x6011182")]
            [Address(RVA = "0x100F200", Offset = "0x100DC00", VA = "0x18100F200", Slot = "30")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011182 token=0x6011182 RVA=0x100F200"); }
        }

        [Token(Token = "0x6011183")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ImmunityPreventedNegativeEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011183 token=0x6011183 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B96")]
    protected class Intoxication
        : Effect,
            IIntoxication,
            IRestorable,
            IPermanent,
            IExperienceHealthEffect,
            IHealthEffect,
            IQuickHealHealthEffect
    {
        [Token(Token = "0x400F04E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private float _healthDamage;

        [Token(Token = "0x400F04F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
        private float _healthLoopTime;

        [Token(Token = "0x400F050")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private float _healthCurLoopTime;

        [Token(Token = "0x400F051")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
        private float _totalHealthDamage;

        [Token(Token = "0x170029BC")]
        public static EBodyPart DefaultBodyPart
        {
            [Token(Token = "0x6011184")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011184 token=0x6011184 RVA=0x90B070"); }
        }

        [Token(Token = "0x170029BD")]
        protected EffectsSettings.IntoxicationSettings Settings
        {
            [Token(Token = "0x6011185")]
            [Address(RVA = "0x100F210", Offset = "0x100DC10", VA = "0x18100F210")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011185 token=0x6011185 RVA=0x100F210"); }
        }

        [Token(Token = "0x170029BE")]
        protected DamageInfo DamageInfo
        {
            [Token(Token = "0x6011186")]
            [Address(RVA = "0x100F230", Offset = "0x100DC30", VA = "0x18100F230")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011186 token=0x6011186 RVA=0x100F230"); }
        }

        [Token(Token = "0x170029BF")]
        protected override float DefaultDelayTime
        {
            [Token(Token = "0x6011187")]
            [Address(RVA = "0x100F310", Offset = "0x100DD10", VA = "0x18100F310", Slot = "28")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011187 token=0x6011187 RVA=0x100F310"); }
        }

        [Token(Token = "0x170029C0")]
        protected override float DefaultResidueTime
        {
            [Token(Token = "0x6011188")]
            [Address(RVA = "0x100F340", Offset = "0x100DD40", VA = "0x18100F340", Slot = "31")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011188 token=0x6011188 RVA=0x100F340"); }
        }

        [Token(Token = "0x170029C1")]
        protected override float DefaultWorkTime
        {
            [Token(Token = "0x6011189")]
            [Address(RVA = "0x1007340", Offset = "0x1005D40", VA = "0x181007340", Slot = "30")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011189 token=0x6011189 RVA=0x1007340"); }
        }

        [Token(Token = "0x170029C2")]
        public int HealExperience
        {
            [Token(Token = "0x601118A")]
            [Address(RVA = "0x100F370", Offset = "0x100DD70", VA = "0x18100F370", Slot = "50")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601118A token=0x601118A RVA=0x100F370"); }
        }

        [Token(Token = "0x170029C3")]
        public float RemovePrice
        {
            [Token(Token = "0x601118B")]
            [Address(RVA = "0x100F3A0", Offset = "0x100DDA0", VA = "0x18100F3A0", Slot = "51")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601118B token=0x601118B RVA=0x100F3A0"); }
        }

        [Token(Token = "0x601118C")]
        [Address(RVA = "0x100F3D0", Offset = "0x100DDD0", VA = "0x18100F3D0", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601118C token=0x601118C RVA=0x100F3D0");
        }

        [Token(Token = "0x601118D")]
        [Address(RVA = "0x100F5A0", Offset = "0x100DFA0", VA = "0x18100F5A0", Slot = "37")]
        protected override void RegularUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601118D token=0x601118D RVA=0x100F5A0");
        }

        [Token(Token = "0x601118E")]
        [Address(RVA = "0x100F5E0", Offset = "0x100DFE0", VA = "0x18100F5E0", Slot = "47")]
        protected override void SetHealthRatesPerSecond(float health, float energy, float hydration, float temperature)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601118E token=0x601118E RVA=0x100F5E0");
        }

        [Token(Token = "0x601118F")]
        [Address(RVA = "0x100F620", Offset = "0x100E020", VA = "0x18100F620")]
        private void BleedHealth()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601118F token=0x601118F RVA=0x100F620");
        }

        [Token(Token = "0x6011190")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Intoxication()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011190 token=0x6011190 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B97")]
    protected sealed class LethalIntoxication
        : Effect,
            ILethalIntoxication,
            IRestorable,
            IExperienceHealthEffect,
            IHealthEffect,
            IQuickHealHealthEffect,
            IEffectTriggersUIPanel
    {
        [Token(Token = "0x170029C4")]
        public static EBodyPart DefaultBodyPart
        {
            [Token(Token = "0x6011191")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011191 token=0x6011191 RVA=0x90B070"); }
        }

        [Token(Token = "0x170029C5")]
        public override bool Critical
        {
            [Token(Token = "0x6011192")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "27")]
            get
            {
                // Reimplemented token=0x06011192 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x170029C6")]
        private DamageInfo DamageInfo
        {
            [Token(Token = "0x6011193")]
            [Address(RVA = "0x100FA70", Offset = "0x100E470", VA = "0x18100FA70")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011193 token=0x6011193 RVA=0x100FA70"); }
        }

        [Token(Token = "0x170029C7")]
        private EffectsSettings.LethalIntoxicationSettings Settings
        {
            [Token(Token = "0x6011194")]
            [Address(RVA = "0x100FB50", Offset = "0x100E550", VA = "0x18100FB50")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011194 token=0x6011194 RVA=0x100FB50"); }
        }

        [Token(Token = "0x170029C8")]
        protected override float DefaultDelayTime
        {
            [Token(Token = "0x6011195")]
            [Address(RVA = "0x100FB70", Offset = "0x100E570", VA = "0x18100FB70", Slot = "28")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011195 token=0x6011195 RVA=0x100FB70"); }
        }

        [Token(Token = "0x170029C9")]
        protected override float DefaultResidueTime
        {
            [Token(Token = "0x6011196")]
            [Address(RVA = "0x100FBA0", Offset = "0x100E5A0", VA = "0x18100FBA0", Slot = "31")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011196 token=0x6011196 RVA=0x100FBA0"); }
        }

        [Token(Token = "0x170029CA")]
        public int HealExperience
        {
            [Token(Token = "0x6011197")]
            [Address(RVA = "0x100FBD0", Offset = "0x100E5D0", VA = "0x18100FBD0", Slot = "50")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011197 token=0x6011197 RVA=0x100FBD0"); }
        }

        [Token(Token = "0x170029CB")]
        public float RemovePrice
        {
            [Token(Token = "0x6011198")]
            [Address(RVA = "0x100FC00", Offset = "0x100E600", VA = "0x18100FC00", Slot = "51")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011198 token=0x6011198 RVA=0x100FC00"); }
        }

        [Token(Token = "0x6011199")]
        [Address(RVA = "0x100FC30", Offset = "0x100E630", VA = "0x18100FC30", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011199 token=0x6011199 RVA=0x100FC30");
        }

        [Token(Token = "0x601119A")]
        [Address(RVA = "0x100FC60", Offset = "0x100E660", VA = "0x18100FC60", Slot = "39")]
        protected override void Removed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601119A token=0x601119A RVA=0x100FC60");
        }

        [Token(Token = "0x601119B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public LethalIntoxication()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601119B token=0x601119B RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B98")]
    protected class LowEdgeHealth : Effect, ILowEdgeHealth, IHealthEffect
    {
        [Token(Token = "0x170029CC")]
        protected override float DefaultDelayTime
        {
            [Token(Token = "0x601119C")]
            [Address(RVA = "0x100FDD0", Offset = "0x100E7D0", VA = "0x18100FDD0", Slot = "28")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601119C token=0x601119C RVA=0x100FDD0"); }
        }

        [Token(Token = "0x170029CD")]
        protected override float DefaultResidueTime
        {
            [Token(Token = "0x601119D")]
            [Address(RVA = "0x100FE00", Offset = "0x100E800", VA = "0x18100FE00", Slot = "31")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601119D token=0x601119D RVA=0x100FE00"); }
        }

        [Token(Token = "0x601119E")]
        [Address(RVA = "0x100FE30", Offset = "0x100E830", VA = "0x18100FE30", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601119E token=0x601119E RVA=0x100FE30");
        }

        [Token(Token = "0x601119F")]
        [Address(RVA = "0x100FEE0", Offset = "0x100E8E0", VA = "0x18100FEE0", Slot = "37")]
        protected override void RegularUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601119F token=0x601119F RVA=0x100FEE0");
        }

        [Token(Token = "0x60111A0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public LowEdgeHealth()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111A0 token=0x60111A0 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B99")]
    protected class MedEffect : Effect<MedEffectStore>, IMedEffect, IHealthEffect, IInitializable, IStackable, IDesirable
    {
        [Token(Token = "0x2002B9A")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass28_0
        {
            [Token(Token = "0x400F05F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public DamageEffectSpecification damageEffect;

            [Token(Token = "0x400F060")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public MedEffect _003C_003E4__this;

            [Token(Token = "0x60111B5")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass28_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111B5 token=0x60111B5 RVA=0x6C2000");
            }

            [Token(Token = "0x60111B6")]
            [Address(RVA = "0x1012480", Offset = "0x1010E80", VA = "0x181012480")]
            internal void _003CResidue_003Eb__1(PainKiller x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111B6 token=0x60111B6 RVA=0x1012480");
            }
        }

        [Token(Token = "0x400F052")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        [CompilerGenerated]
        private Item MedItem__BackingField;

        [Token(Token = "0x400F053")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        [CompilerGenerated]
        private float Amount__BackingField;

        [Token(Token = "0x400F054")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        private HealthEffectsComponent _healthEffects;

        [Token(Token = "0x400F055")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        private MedKitComponent _medKit;

        [Token(Token = "0x400F056")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
        private FoodDrinkComponent _foodDrink;

        [Token(Token = "0x400F057")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
        private float _healthPoints;

        [Token(Token = "0x400F058")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
        private float _energyPoints;

        [Token(Token = "0x400F059")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
        private float _hydrationPoints;

        [Token(Token = "0x400F05A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xCC")]
        private float _curLoopTime;

        [Token(Token = "0x400F05B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
        private bool _interrupted;

        [Token(Token = "0x400F05C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD1")]
        private bool _wasInterrupted;

        [Token(Token = "0x400F05D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD2")]
        private bool _perkItemUseEffectsApplied;

        [Token(Token = "0x400F05E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD4")]
        private float _itemResourceUsageMultiplier;

        [Token(Token = "0x170029CE")]
        public Item MedItem
        {
            [Token(Token = "0x60111A1")]
            [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40", Slot = "50")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060111A1 nativeRVA=0x702D40.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.MedItem__BackingField;
            }
            [Token(Token = "0x60111A2")]
            [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111A2 token=0x60111A2 RVA=0x722AA0"); }
        }

        [Token(Token = "0x170029CF")]
        public float Amount
        {
            [Token(Token = "0x60111A3")]
            [Address(RVA = "0x87D2B0", Offset = "0x87BCB0", VA = "0x18087D2B0", Slot = "51")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060111A3 nativeRVA=0x87D2B0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Amount__BackingField;
            }
            [Token(Token = "0x60111A4")]
            [Address(RVA = "0xA8CCE0", Offset = "0xA8B6E0", VA = "0x180A8CCE0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060111A4 nativeRVA=0xA8CCE0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Amount__BackingField = value;
            }
        }

        [Token(Token = "0x170029D0")]
        public bool NoMove
        {
            [Token(Token = "0x60111A5")]
            [Address(RVA = "0x100FF80", Offset = "0x100E980", VA = "0x18100FF80", Slot = "52")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111A5 token=0x60111A5 RVA=0x100FF80"); }
        }

        [Token(Token = "0x60111A6")]
        [Address(RVA = "0x10100E0", Offset = "0x100EAE0", VA = "0x1810100E0")]
        public void Init(Item item, float amount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111A6 token=0x60111A6 RVA=0x10100E0");
        }

        [Token(Token = "0x60111A7")]
        [Address(RVA = "0x10101C0", Offset = "0x100EBC0", VA = "0x1810101C0", Slot = "32")]
        protected override void Serialize(BinaryWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111A7 token=0x60111A7 RVA=0x10101C0");
        }

        [Token(Token = "0x60111A8")]
        [Address(RVA = "0x1010230", Offset = "0x100EC30", VA = "0x181010230", Slot = "33")]
        protected override void Restored()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111A8 token=0x60111A8 RVA=0x1010230");
        }

        [Token(Token = "0x60111A9")]
        [Address(RVA = "0x1010360", Offset = "0x100ED60", VA = "0x181010360", Slot = "34")]
        protected override void Added()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111A9 token=0x60111A9 RVA=0x1010360");
        }

        [Token(Token = "0x60111AA")]
        [Address(RVA = "0x1010600", Offset = "0x100F000", VA = "0x181010600", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111AA token=0x60111AA RVA=0x1010600");
        }

        [Token(Token = "0x60111AB")]
        [Address(RVA = "0x10109F0", Offset = "0x100F3F0", VA = "0x1810109F0")]
        private void ActiveEventsHandler(ItemEventArgs eventArgs)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111AB token=0x60111AB RVA=0x10109F0");
        }

        [Token(Token = "0x60111AC")]
        [Address(RVA = "0x1010A70", Offset = "0x100F470", VA = "0x181010A70", Slot = "37")]
        protected override void RegularUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111AC token=0x60111AC RVA=0x1010A70");
        }

        [Token(Token = "0x60111AD")]
        [Address(RVA = "0x10112C0", Offset = "0x100FCC0", VA = "0x1810112C0", Slot = "36")]
        protected override void Residue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111AD token=0x60111AD RVA=0x10112C0");
        }

        [Token(Token = "0x60111AE")]
        [Address(RVA = "0x10121B0", Offset = "0x1010BB0", VA = "0x1810121B0", Slot = "42")]
        public override void ForceResidue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111AE token=0x60111AE RVA=0x10121B0");
        }

        [Token(Token = "0x60111AF")]
        [Address(RVA = "0x10121F0", Offset = "0x1010BF0", VA = "0x1810121F0", Slot = "43")]
        public override void ForceRemove()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111AF token=0x60111AF RVA=0x10121F0");
        }

        [Token(Token = "0x60111B0")]
        [Address(RVA = "0x1012230", Offset = "0x1010C30", VA = "0x181012230")]
        private void ApplyPerkItemUseEffectsOnce()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111B0 token=0x60111B0 RVA=0x1012230");
        }

        [Token(Token = "0x60111B1")]
        [Address(RVA = "0x100FF80", Offset = "0x100E980", VA = "0x18100FF80")]
        private bool IsNoMove()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111B1 token=0x60111B1 RVA=0x100FF80");
        }

        [Token(Token = "0x60111B2")]
        [Address(RVA = "0x1012290", Offset = "0x1010C90", VA = "0x181012290")]
        public MedEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111B2 token=0x60111B2 RVA=0x1012290");
        }

        [Token(Token = "0x60111B3")]
        [Address(RVA = "0x10122C0", Offset = "0x1010CC0", VA = "0x1810122C0")]
        [CompilerGenerated]
        private bool _003CRestored_003Eb__23_0(Item i)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111B3 token=0x60111B3 RVA=0x10122C0");
        }

        [Token(Token = "0x60111B4")]
        [Address(RVA = "0x1012320", Offset = "0x1010D20", VA = "0x181012320")]
        [CompilerGenerated]
        private void _003CResidue_003Eb__28_0(Stimulator e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111B4 token=0x60111B4 RVA=0x1012320");
        }
    }

    [Token(Token = "0x2002B9B")]
    protected class MisfireEffect : Effect, IMisfireEffect, IHealthEffect
    {
        [Token(Token = "0x60111B7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public MisfireEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111B7 token=0x60111B7 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B9C")]
    protected class MildMusclePain : MusclePain, IMildMusclePain, IMusclePain, IRestorable, IHealthEffect, IInsignificant
    {
        [Token(Token = "0x60111B8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public MildMusclePain()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111B8 token=0x60111B8 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B9D")]
    protected class SevereMusclePain : MusclePain, ISevereMusclePain, IMusclePain, IRestorable, IHealthEffect, IInsignificant
    {
        [Token(Token = "0x60111B9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SevereMusclePain()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111B9 token=0x60111B9 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B9E")]
    protected abstract class MusclePain : Effect
    {
        [Token(Token = "0x60111BA")]
        [Address(RVA = "0x10125E0", Offset = "0x1010FE0", VA = "0x1810125E0", Slot = "49")]
        public override Profile.HealthInfo.EffectInfo Store()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111BA token=0x60111BA RVA=0x10125E0");
        }

        [Token(Token = "0x60111BB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        protected MusclePain()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111BB token=0x60111BB RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002B9F")]
    protected class OverEncumbered : Effect, IOverEncumbered, IHealthEffect, IEffectTriggersUIPanel
    {
        [Token(Token = "0x400F061")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private readonly List<SimpleBuffDescription> _tips;

        [Token(Token = "0x400F062")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private EffectDescription _effectDescription;

        [Token(Token = "0x170029D1")]
        public override EffectDescription[] DisplayableVariations
        {
            [Token(Token = "0x60111BC")]
            [Address(RVA = "0x1012690", Offset = "0x1011090", VA = "0x181012690", Slot = "22")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111BC token=0x60111BC RVA=0x1012690"); }
        }

        [Token(Token = "0x60111BD")]
        [Address(RVA = "0x10127C0", Offset = "0x10111C0", VA = "0x1810127C0")]
        public EffectDescription[] GetDisplayVariations(IHealthEffect effect, bool exactTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111BD token=0x60111BD RVA=0x10127C0");
        }

        [Token(Token = "0x60111BE")]
        [Address(RVA = "0x1012900", Offset = "0x1011300", VA = "0x181012900", Slot = "50")]
        public virtual void UpdateDebuffs()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111BE token=0x60111BE RVA=0x1012900");
        }

        [Token(Token = "0x60111BF")]
        [Address(RVA = "0x1012C20", Offset = "0x1011620", VA = "0x181012C20")]
        public OverEncumbered()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111BF token=0x60111BF RVA=0x1012C20");
        }
    }

    [Token(Token = "0x2002BA0")]
    protected class Pain : Effect, IPain, IExperienceHealthEffect, IHealthEffect, IHiddenByAnotherEffectAllOverBody
    {
        [Token(Token = "0x400F063")]
        private const float DEFAULT_FORCE_RESIDUE_TIME = 2f;

        [Token(Token = "0x400F064")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private float? _addTremorTime;

        [Token(Token = "0x170029D2")]
        public static float DefaultResidue
        {
            [Token(Token = "0x60111C0")]
            [Address(RVA = "0x1012CE0", Offset = "0x10116E0", VA = "0x181012CE0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111C0 token=0x60111C0 RVA=0x1012CE0"); }
        }

        [Token(Token = "0x170029D3")]
        protected override float DefaultBuildUpTime
        {
            [Token(Token = "0x60111C1")]
            [Address(RVA = "0x1012CF0", Offset = "0x10116F0", VA = "0x181012CF0", Slot = "29")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111C1 token=0x60111C1 RVA=0x1012CF0"); }
        }

        [Token(Token = "0x170029D4")]
        protected override float DefaultResidueTime
        {
            [Token(Token = "0x60111C2")]
            [Address(RVA = "0x1012CE0", Offset = "0x10116E0", VA = "0x181012CE0", Slot = "31")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111C2 token=0x60111C2 RVA=0x1012CE0"); }
        }

        [Token(Token = "0x170029D5")]
        public int HealExperience
        {
            [Token(Token = "0x60111C3")]
            [Address(RVA = "0x1012D00", Offset = "0x1011700", VA = "0x181012D00", Slot = "50")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111C3 token=0x60111C3 RVA=0x1012D00"); }
        }

        [Token(Token = "0x170029D6")]
        public Type[] HiddenByTypes
        {
            [Token(Token = "0x60111C4")]
            [Address(RVA = "0x1012D30", Offset = "0x1011730", VA = "0x181012D30", Slot = "51")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111C4 token=0x60111C4 RVA=0x1012D30"); }
        }

        [Token(Token = "0x60111C5")]
        [Address(RVA = "0x1012D90", Offset = "0x1011790", VA = "0x181012D90", Slot = "40")]
        protected override void Init(
            ActiveHealthController health,
            EBodyPart bodyPart,
            float? delayTime,
            float? workTime,
            float? residueTime,
            float strength,
            int? updateTime
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111C5 token=0x60111C5 RVA=0x1012D90");
        }

        [Token(Token = "0x60111C6")]
        [Address(RVA = "0x1012F20", Offset = "0x1011920", VA = "0x181012F20", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111C6 token=0x60111C6 RVA=0x1012F20");
        }

        [Token(Token = "0x60111C7")]
        [Address(RVA = "0x1012F80", Offset = "0x1011980", VA = "0x181012F80", Slot = "37")]
        protected override void RegularUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111C7 token=0x60111C7 RVA=0x1012F80");
        }

        [Token(Token = "0x60111C8")]
        [Address(RVA = "0x100C1A0", Offset = "0x100ABA0", VA = "0x18100C1A0", Slot = "42")]
        public override void ForceResidue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111C8 token=0x60111C8 RVA=0x100C1A0");
        }

        [Token(Token = "0x60111C9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Pain()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111C9 token=0x60111C9 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BA1")]
    protected class PainSuppressed : Effect, IPainSuppressed, ISuppressedEffect
    {
        [Token(Token = "0x170029D7")]
        protected override float DefaultBuildUpTime
        {
            [Token(Token = "0x60111CA")]
            [Address(RVA = "0x1012CF0", Offset = "0x10116F0", VA = "0x181012CF0", Slot = "29")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111CA token=0x60111CA RVA=0x1012CF0"); }
        }

        [Token(Token = "0x170029D8")]
        protected override float DefaultResidueTime
        {
            [Token(Token = "0x60111CB")]
            [Address(RVA = "0x1012CE0", Offset = "0x10116E0", VA = "0x181012CE0", Slot = "31")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111CB token=0x60111CB RVA=0x1012CE0"); }
        }

        [Token(Token = "0x60111CC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PainSuppressed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111CC token=0x60111CC RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BA2")]
    protected class PainKiller : Effect, IPainKiller, IHealthEffect, IStackableFromDifferentTemplates, IDesirable, IInitializable
    {
        [Token(Token = "0x400F065")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        [CompilerGenerated]
        private string ItemTemplateId__BackingField;

        [Token(Token = "0x400F066")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        [CompilerGenerated]
        private float MaxDuration__BackingField;

        [Token(Token = "0x170029D9")]
        public string ItemTemplateId
        {
            [Token(Token = "0x60111CD")]
            [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0", Slot = "50")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060111CD nativeRVA=0x7229D0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ItemTemplateId__BackingField;
            }
            [Token(Token = "0x60111CE")]
            [Address(RVA = "0x7229E0", Offset = "0x7213E0", VA = "0x1807229E0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111CE token=0x60111CE RVA=0x7229E0"); }
        }

        [Token(Token = "0x170029DA")]
        public float MaxDuration
        {
            [Token(Token = "0x60111CF")]
            [Address(RVA = "0x87D750", Offset = "0x87C150", VA = "0x18087D750")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060111CF nativeRVA=0x87D750.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.MaxDuration__BackingField;
            }
            [Token(Token = "0x60111D0")]
            [Address(RVA = "0xDA82F0", Offset = "0xDA6CF0", VA = "0x180DA82F0")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x060111D0 nativeRVA=0xDA82F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.MaxDuration__BackingField = value;
            }
        }

        [Token(Token = "0x60111D1")]
        [Address(RVA = "0x10130C0", Offset = "0x1011AC0", VA = "0x1810130C0", Slot = "51")]
        public void UpdateWithSameOne(float strength)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111D1 token=0x60111D1 RVA=0x10130C0");
        }

        [Token(Token = "0x60111D2")]
        [Address(RVA = "0x1013190", Offset = "0x1011B90", VA = "0x181013190")]
        public void StoreValues(string templateId, float duration)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111D2 token=0x60111D2 RVA=0x1013190");
        }

        [Token(Token = "0x60111D3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PainKiller()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111D3 token=0x60111D3 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BA3")]
    protected class PanicEffect : Effect, IPanicEffect, IHealthEffect
    {
        [Token(Token = "0x60111D4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PanicEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111D4 token=0x60111D4 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BA4")]
    protected class PerkTimedRatesEffect : Effect, IPerkTimedRatesEffect, IHealthEffect, IStackable, IInitializable
    {
        [Token(Token = "0x400F067")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private float _healthPerSecond;

        [Token(Token = "0x400F068")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
        private float _energyPerSecond;

        [Token(Token = "0x400F069")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private float _hydrationPerSecond;

        [Token(Token = "0x60111D5")]
        [Address(RVA = "0x1013200", Offset = "0x1011C00", VA = "0x181013200")]
        public void Init(float healthPerSecond, float energyPerSecond, float hydrationPerSecond)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111D5 token=0x60111D5 RVA=0x1013200");
        }

        [Token(Token = "0x60111D6")]
        [Address(RVA = "0x1013220", Offset = "0x1011C20", VA = "0x181013220", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111D6 token=0x60111D6 RVA=0x1013220");
        }

        [Token(Token = "0x60111D7")]
        [Address(RVA = "0x1013270", Offset = "0x1011C70", VA = "0x181013270", Slot = "37")]
        protected override void RegularUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111D7 token=0x60111D7 RVA=0x1013270");
        }

        [Token(Token = "0x60111D8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PerkTimedRatesEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111D8 token=0x60111D8 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BA5")]
    protected sealed class PerkHealthRegenerationEffect : PerkTimedRatesEffect
    {
        [Token(Token = "0x60111D9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PerkHealthRegenerationEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111D9 token=0x60111D9 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BA6")]
    protected sealed class PerkEnergyRecoveryEffect : PerkTimedRatesEffect
    {
        [Token(Token = "0x60111DA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PerkEnergyRecoveryEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111DA token=0x60111DA RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BA7")]
    protected sealed class PerkHydrationRecoveryEffect : PerkTimedRatesEffect
    {
        [Token(Token = "0x60111DB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PerkHydrationRecoveryEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111DB token=0x60111DB RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BA8")]
    protected sealed class PerkPainKillerEffect : PainKiller
    {
        [Token(Token = "0x60111DC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PerkPainKillerEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111DC token=0x60111DC RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BA9")]
    protected class RadExposure : Effect, IRadExposure, IHealthEffect, IRestorable
    {
        [Token(Token = "0x400F06A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private float _damageCurLoopTime;

        [Token(Token = "0x60111DD")]
        [Address(RVA = "0x10133F0", Offset = "0x1011DF0", VA = "0x1810133F0", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111DD token=0x60111DD RVA=0x10133F0");
        }

        [Token(Token = "0x60111DE")]
        [Address(RVA = "0x1013480", Offset = "0x1011E80", VA = "0x181013480", Slot = "37")]
        protected override void RegularUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111DE token=0x60111DE RVA=0x1013480");
        }

        [Token(Token = "0x60111DF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public RadExposure()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111DF token=0x60111DF RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BAA")]
    protected class Regeneration : Effect, IRegeneration, IHealthEffect, IDesirable
    {
        [Token(Token = "0x60111E0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Regeneration()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111E0 token=0x60111E0 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BAB")]
    protected class SandingScreen : Effect, ISandingScreen, IHealthEffect
    {
        [Token(Token = "0x60111E1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SandingScreen()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111E1 token=0x60111E1 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BAC")]
    protected class ScavRegeneration : Effect, IRegeneration, IHealthEffect, IDesirable
    {
        [Token(Token = "0x400F06B")]
        private const float LOOP_TIME_SECONDS = 3f;

        [Token(Token = "0x400F06C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private float _hpPerLoop;

        [Token(Token = "0x400F06D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
        private float _currentLoopTime;

        [Token(Token = "0x400F06E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private IEnumerable<EBodyPart> _bodyParts;

        [Token(Token = "0x60111E2")]
        [Address(RVA = "0x1013820", Offset = "0x1012220", VA = "0x181013820", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111E2 token=0x60111E2 RVA=0x1013820");
        }

        [Token(Token = "0x60111E3")]
        [Address(RVA = "0x10139D0", Offset = "0x10123D0", VA = "0x1810139D0", Slot = "37")]
        protected override void RegularUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111E3 token=0x60111E3 RVA=0x10139D0");
        }

        [Token(Token = "0x60111E4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ScavRegeneration()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111E4 token=0x60111E4 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BAD")]
    protected sealed class StaminaZero : Effect, IStaminaZeroEffect, IHealthEffect, IInitializable
    {
        [Token(Token = "0x60111E5")]
        [Address(RVA = "0x1013DA0", Offset = "0x10127A0", VA = "0x181013DA0", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111E5 token=0x60111E5 RVA=0x1013DA0");
        }

        [Token(Token = "0x60111E6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public StaminaZero()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111E6 token=0x60111E6 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BAE")]
    protected class Stimulator
        : Effect<StimulatorStore>,
            IStimulator,
            IHealthEffect,
            IInitializable,
            IDesirable,
            IStackableFromDifferentTemplates
    {
        [Token(Token = "0x2002BAF")]
        private sealed class Buff : IStimulatorBuff, IStimulatorDebuff
        {
            [Token(Token = "0x400F072")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            [CompilerGenerated]
            private bool Active__BackingField;

            [Token(Token = "0x400F073")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public EffectsSettings.StimulatorSettings.StimulatorBuffSettings OriginalSettings;

            [Token(Token = "0x400F074")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            [CompilerGenerated]
            private EffectsSettings.StimulatorSettings.StimulatorBuffSettings Settings__BackingField;

            [Token(Token = "0x400F075")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            [CompilerGenerated]
            private EBodyPart BodyPart__BackingField;

            [Token(Token = "0x400F076")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
            public bool Processed;

            [Token(Token = "0x400F077")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public object ValueObj;

            [Token(Token = "0x400F078")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            public bool WasApplied;

            [Token(Token = "0x400F079")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
            [CompilerGenerated]
            private float WholeTime__BackingField;

            [Token(Token = "0x170029E0")]
            public bool Active
            {
                [Token(Token = "0x60111FD")]
                [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "4")]
                [CompilerGenerated]
                get
                {
                    // Reimplemented token=0x060111FD nativeRVA=0x805030.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this.Active__BackingField;
                }
                [Token(Token = "0x60111FE")]
                [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
                [CompilerGenerated]
                set
                {
                    // Reimplemented token=0x060111FE nativeRVA=0x805040.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    this.Active__BackingField = value;
                }
            }

            [Token(Token = "0x170029E1")]
            public float Value
            {
                [Token(Token = "0x60111FF")]
                [Address(RVA = "0x1018060", Offset = "0x1016A60", VA = "0x181018060", Slot = "5")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111FF token=0x60111FF RVA=0x1018060"); }
            }

            [Token(Token = "0x170029E2")]
            public EffectsSettings.StimulatorSettings.StimulatorBuffSettings Settings
            {
                [Token(Token = "0x6011200")]
                [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "6")]
                [CompilerGenerated]
                get
                {
                    // Reimplemented token=0x06011200 nativeRVA=0x710A10.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this.Settings__BackingField;
                }
                [Token(Token = "0x6011201")]
                [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
                [CompilerGenerated]
                set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011201 token=0x6011201 RVA=0x710A20"); }
            }

            [Token(Token = "0x170029E3")]
            public EBodyPart BodyPart
            {
                [Token(Token = "0x6011202")]
                [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90", Slot = "7")]
                [CompilerGenerated]
                get
                {
                    // Reimplemented token=0x06011202 nativeRVA=0x75EB90.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this.BodyPart__BackingField;
                }
                [Token(Token = "0x6011203")]
                [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
                [CompilerGenerated]
                set
                {
                    // Reimplemented token=0x06011203 nativeRVA=0x75EBA0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    this.BodyPart__BackingField = value;
                }
            }

            [Token(Token = "0x170029E4")]
            public Type BuffType
            {
                [Token(Token = "0x6011204")]
                [Address(RVA = "0x1018160", Offset = "0x1016B60", VA = "0x181018160", Slot = "8")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011204 token=0x6011204 RVA=0x1018160"); }
            }

            [Token(Token = "0x170029E5")]
            public string BuffName
            {
                [Token(Token = "0x6011205")]
                [Address(RVA = "0x1018170", Offset = "0x1016B70", VA = "0x181018170", Slot = "9")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011205 token=0x6011205 RVA=0x1018170"); }
            }

            [Token(Token = "0x170029E6")]
            public float WholeTime
            {
                [Token(Token = "0x6011206")]
                [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20", Slot = "10")]
                [CompilerGenerated]
                get
                {
                    // Reimplemented token=0x06011206 nativeRVA=0x715F20.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this.WholeTime__BackingField;
                }
                [Token(Token = "0x6011207")]
                [Address(RVA = "0x715F30", Offset = "0x714930", VA = "0x180715F30", Slot = "11")]
                [CompilerGenerated]
                set
                {
                    // Reimplemented token=0x06011207 nativeRVA=0x715F30.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    this.WholeTime__BackingField = value;
                }
            }

            [Token(Token = "0x6011208")]
            [Address(RVA = "0x1018180", Offset = "0x1016B80", VA = "0x181018180", Slot = "12")]
            public void IncreaseBySameBuff(float curStimulatorTime, float strength, SkillManager skillManager)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011208 token=0x6011208 RVA=0x1018180");
            }

            [Token(Token = "0x6011209")]
            [Address(RVA = "0x10183A0", Offset = "0x1016DA0", VA = "0x1810183A0")]
            private float ClampDuration(float duration, bool isBuff, SkillManager skillManager)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011209 token=0x6011209 RVA=0x10183A0");
            }

            [Token(Token = "0x601120A")]
            [Address(RVA = "0x1018410", Offset = "0x1016E10", VA = "0x181018410", Slot = "3")]
            public override string ToString()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601120A token=0x601120A RVA=0x1018410");
            }

            [Token(Token = "0x601120B")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public Buff()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601120B token=0x601120B RVA=0x6C2000");
            }
        }

        [Serializable]
        [Token(Token = "0x2002BB0")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x400F07A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x400F07B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public static Converter<IStimulatorBuff, Buff> _003C_003E9__13_0;

            [Token(Token = "0x400F07C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public static Func<IStimulatorBuff, bool> _003C_003E9__19_0;

            [Token(Token = "0x400F07D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public static Func<Buff, bool> _003C_003E9__22_0;

            [Token(Token = "0x400F07E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public static Func<IStimulatorBuff, bool> _003C_003E9__28_0;

            [Token(Token = "0x400F07F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public static Func<IStimulatorBuff, float> _003C_003E9__28_1;

            [Token(Token = "0x400F080")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public static Func<IStimulatorBuff, bool> _003C_003E9__28_2;

            [Token(Token = "0x400F081")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            public static Func<IStimulatorBuff, float> _003C_003E9__28_3;

            [Token(Token = "0x400F082")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            public static Func<IStimulatorBuff, bool> _003C_003E9__28_4;

            [Token(Token = "0x400F083")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            public static Func<IStimulatorBuff, float> _003C_003E9__28_5;

            [Token(Token = "0x601120C")]
            [Address(RVA = "0x1018780", Offset = "0x1017180", VA = "0x181018780")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601120C token=0x601120C RVA=0x1018780");
            }

            [Token(Token = "0x601120D")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601120D token=0x601120D RVA=0x6C2000");
            }

            [Token(Token = "0x601120E")]
            [Address(RVA = "0x1018820", Offset = "0x1017220", VA = "0x181018820")]
            internal Buff _003Cget__buffs_003Eb__13_0(IStimulatorBuff x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601120E token=0x601120E RVA=0x1018820");
            }

            [Token(Token = "0x601120F")]
            [Address(RVA = "0x1018880", Offset = "0x1017280", VA = "0x181018880")]
            internal bool _003CSerialize_003Eb__19_0(IStimulatorBuff b)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601120F token=0x601120F RVA=0x1018880");
            }

            [Token(Token = "0x6011210")]
            [Address(RVA = "0xD323D0", Offset = "0xD30DD0", VA = "0x180D323D0")]
            internal bool _003CRegularUpdate_003Eb__22_0(Buff b)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011210 token=0x6011210 RVA=0xD323D0");
            }

            [Token(Token = "0x6011211")]
            [Address(RVA = "0x10188D0", Offset = "0x10172D0", VA = "0x1810188D0")]
            internal bool _003CRecalculateHealthRates_003Eb__28_0(IStimulatorBuff b)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011211 token=0x6011211 RVA=0x10188D0");
            }

            [Token(Token = "0x6011212")]
            [Address(RVA = "0x1018940", Offset = "0x1017340", VA = "0x181018940")]
            internal float _003CRecalculateHealthRates_003Eb__28_1(IStimulatorBuff b)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011212 token=0x6011212 RVA=0x1018940");
            }

            [Token(Token = "0x6011213")]
            [Address(RVA = "0x1018990", Offset = "0x1017390", VA = "0x181018990")]
            internal bool _003CRecalculateHealthRates_003Eb__28_2(IStimulatorBuff b)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011213 token=0x6011213 RVA=0x1018990");
            }

            [Token(Token = "0x6011214")]
            [Address(RVA = "0x1018A00", Offset = "0x1017400", VA = "0x181018A00")]
            internal float _003CRecalculateHealthRates_003Eb__28_3(IStimulatorBuff b)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011214 token=0x6011214 RVA=0x1018A00");
            }

            [Token(Token = "0x6011215")]
            [Address(RVA = "0x1018A50", Offset = "0x1017450", VA = "0x181018A50")]
            internal bool _003CRecalculateHealthRates_003Eb__28_4(IStimulatorBuff b)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011215 token=0x6011215 RVA=0x1018A50");
            }

            [Token(Token = "0x6011216")]
            [Address(RVA = "0x1018AC0", Offset = "0x10174C0", VA = "0x181018AC0")]
            internal float _003CRecalculateHealthRates_003Eb__28_5(IStimulatorBuff b)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011216 token=0x6011216 RVA=0x1018AC0");
            }
        }

        [Token(Token = "0x2002BB1")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass25_0
        {
            [Token(Token = "0x400F084")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public Buff buff;

            [Token(Token = "0x400F085")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public Stimulator _003C_003E4__this;

            [Token(Token = "0x400F086")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public Func<Effect, bool> _003C_003E9__1;

            [Token(Token = "0x6011217")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass25_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011217 token=0x6011217 RVA=0x6C2000");
            }

            [Token(Token = "0x6011218")]
            [Address(RVA = "0x1018B10", Offset = "0x1017510", VA = "0x181018B10")]
            internal bool _003CActivateBuff_003Eb__0(Skill s)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011218 token=0x6011218 RVA=0x1018B10");
            }

            [Token(Token = "0x6011219")]
            [Address(RVA = "0x1018BF0", Offset = "0x10175F0", VA = "0x181018BF0")]
            internal bool _003CActivateBuff_003Eb__1(Effect effect)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011219 token=0x6011219 RVA=0x1018BF0");
            }
        }

        [Token(Token = "0x400F06F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        [CompilerGenerated]
        private IStimulatorBuff[] ActiveBuffs__BackingField;

        [Token(Token = "0x400F070")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        private float _curTime;

        [Token(Token = "0x400F071")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
        private float _curLoopTime;

        [Token(Token = "0x170029DB")]
        public override EffectDescription[] DisplayableVariations
        {
            [Token(Token = "0x60111E7")]
            [Address(RVA = "0x1013F00", Offset = "0x1012900", VA = "0x181013F00", Slot = "22")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111E7 token=0x60111E7 RVA=0x1013F00"); }
        }

        [Token(Token = "0x170029DC")]
        public IStimulatorBuff[] ActiveBuffs
        {
            [Token(Token = "0x60111E8")]
            [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50", Slot = "50")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060111E8 nativeRVA=0x702D50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ActiveBuffs__BackingField;
            }
            [Token(Token = "0x60111E9")]
            [Address(RVA = "0x722B00", Offset = "0x721500", VA = "0x180722B00")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111E9 token=0x60111E9 RVA=0x722B00"); }
        }

        [Token(Token = "0x170029DD")]
        public string ItemTemplateId
        {
            [Token(Token = "0x60111EA")]
            [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30", Slot = "51")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111EA token=0x60111EA RVA=0x702D30"); }
        }

        [Token(Token = "0x170029DE")]
        public string Name
        {
            [Token(Token = "0x60111EB")]
            [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111EB token=0x60111EB RVA=0x7229D0"); }
        }

        [Token(Token = "0x170029DF")]
        private Buff[] _buffs
        {
            [Token(Token = "0x60111ED")]
            [Address(RVA = "0x1014010", Offset = "0x1012A10", VA = "0x181014010")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111ED token=0x60111ED RVA=0x1014010"); }
        }

        [Token(Token = "0x60111EC")]
        [Address(RVA = "0x1013F10", Offset = "0x1012910", VA = "0x181013F10")]
        private bool IsAppliedAccordingToSettings(Buff buff)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111EC token=0x60111EC RVA=0x1013F10");
        }

        [Token(Token = "0x60111EE")]
        [Address(RVA = "0x1014180", Offset = "0x1012B80", VA = "0x181014180", Slot = "52")]
        public void UpdateWithSameOne(float strength = 1f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111EE token=0x60111EE RVA=0x1014180");
        }

        [Token(Token = "0x60111EF")]
        [Address(RVA = "0x1014490", Offset = "0x1012E90", VA = "0x181014490")]
        public void RefreshExposureEffects()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111EF token=0x60111EF RVA=0x1014490");
        }

        [Token(Token = "0x60111F0")]
        [Address(RVA = "0x1014530", Offset = "0x1012F30", VA = "0x181014530")]
        public void StoreValues(string buffsName, string templateId, EBodyPart appliedTo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111F0 token=0x60111F0 RVA=0x1014530");
        }

        [Token(Token = "0x60111F1")]
        [Address(RVA = "0x1014600", Offset = "0x1013000", VA = "0x181014600", Slot = "32")]
        protected override void Serialize(BinaryWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111F1 token=0x60111F1 RVA=0x1014600");
        }

        [Token(Token = "0x60111F2")]
        [Address(RVA = "0x10149D0", Offset = "0x10133D0", VA = "0x1810149D0", Slot = "34")]
        protected override void Added()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111F2 token=0x60111F2 RVA=0x10149D0");
        }

        [Token(Token = "0x60111F3")]
        [Address(RVA = "0x1014DA0", Offset = "0x10137A0", VA = "0x181014DA0", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111F3 token=0x60111F3 RVA=0x1014DA0");
        }

        [Token(Token = "0x60111F4")]
        [Address(RVA = "0x1014EC0", Offset = "0x10138C0", VA = "0x181014EC0", Slot = "37")]
        protected override void RegularUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111F4 token=0x60111F4 RVA=0x1014EC0");
        }

        [Token(Token = "0x60111F5")]
        [Address(RVA = "0x1015370", Offset = "0x1013D70", VA = "0x181015370", Slot = "36")]
        protected override void Residue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111F5 token=0x60111F5 RVA=0x1015370");
        }

        [Token(Token = "0x60111F6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "39")]
        protected override void Removed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111F6 token=0x60111F6 RVA=0x6C2000");
        }

        [Token(Token = "0x60111F7")]
        [Address(RVA = "0x1015400", Offset = "0x1013E00", VA = "0x181015400")]
        private void ActivateBuff(Buff buff, bool activate)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111F7 token=0x60111F7 RVA=0x1015400");
        }

        [Token(Token = "0x60111F8")]
        [Address(RVA = "0x10172D0", Offset = "0x1015CD0", VA = "0x1810172D0")]
        private void ProcessBuff(IStimulatorBuff buff, float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111F8 token=0x60111F8 RVA=0x10172D0");
        }

        [Token(Token = "0x60111F9")]
        [Address(RVA = "0x1017680", Offset = "0x1016080", VA = "0x181017680")]
        private static float EvaluateValue(
            EffectsSettings.StimulatorSettings.StimulatorBuffSettings buffSettings,
            float refValue,
            [Optional] Vector2? limits
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111F9 token=0x60111F9 RVA=0x1017680");
        }

        [Token(Token = "0x60111FA")]
        [Address(RVA = "0x1017730", Offset = "0x1016130", VA = "0x181017730")]
        private void RecalculateHealthRates()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111FA token=0x60111FA RVA=0x1017730");
        }

        [Token(Token = "0x60111FB")]
        [Address(RVA = "0x1017EE0", Offset = "0x10168E0", VA = "0x181017EE0", Slot = "41")]
        public override void AddWholeTime(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111FB token=0x60111FB RVA=0x1017EE0");
        }

        [Token(Token = "0x60111FC")]
        [Address(RVA = "0x1018030", Offset = "0x1016A30", VA = "0x181018030")]
        public Stimulator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060111FC token=0x60111FC RVA=0x1018030");
        }
    }

    [Token(Token = "0x2002BB2")]
    protected class Stun : Effect, IStun, IHealthEffect
    {
        [Token(Token = "0x170029E7")]
        public static float StunBuildUpTime
        {
            [Token(Token = "0x601121A")]
            [Address(RVA = "0x1018C60", Offset = "0x1017660", VA = "0x181018C60")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601121A token=0x601121A RVA=0x1018C60"); }
        }

        [Token(Token = "0x170029E8")]
        protected override float DefaultBuildUpTime
        {
            [Token(Token = "0x601121B")]
            [Address(RVA = "0x1018C60", Offset = "0x1017660", VA = "0x181018C60", Slot = "29")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601121B token=0x601121B RVA=0x1018C60"); }
        }

        [Token(Token = "0x170029E9")]
        protected override float DefaultResidueTime
        {
            [Token(Token = "0x601121C")]
            [Address(RVA = "0x100F200", Offset = "0x100DC00", VA = "0x18100F200", Slot = "31")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601121C token=0x601121C RVA=0x100F200"); }
        }

        [Token(Token = "0x601121D")]
        [Address(RVA = "0x1018C70", Offset = "0x1017670", VA = "0x181018C70", Slot = "48")]
        protected override void CalculateCurrentStrength(float deltaTime = 0f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601121D token=0x601121D RVA=0x1018C70");
        }

        [Token(Token = "0x601121E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Stun()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601121E token=0x601121E RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BB3")]
    protected class TearGasWeak : TearGas, ITearGasWeak, ITearGas, IHealthEffect, IEffectTriggersUIPanel
    {
        [Token(Token = "0x170029EA")]
        protected override EffectsSettings.TearGasSettings Settings
        {
            [Token(Token = "0x601121F")]
            [Address(RVA = "0x1018CE0", Offset = "0x10176E0", VA = "0x181018CE0", Slot = "51")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601121F token=0x601121F RVA=0x1018CE0"); }
        }

        [Token(Token = "0x6011220")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TearGasWeak()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011220 token=0x6011220 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BB4")]
    protected class TearGasStrong : TearGas, ITearGasStrong, ITearGas, IHealthEffect, IEffectTriggersUIPanel
    {
        [Token(Token = "0x400F087")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private float _tickTimer;

        [Token(Token = "0x400F088")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
        private float _lastCoughTime;

        [Token(Token = "0x170029EB")]
        protected override EffectsSettings.TearGasSettings Settings
        {
            [Token(Token = "0x6011221")]
            [Address(RVA = "0x1018D10", Offset = "0x1017710", VA = "0x181018D10", Slot = "51")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011221 token=0x6011221 RVA=0x1018D10"); }
        }

        [Token(Token = "0x6011222")]
        [Address(RVA = "0x1018D40", Offset = "0x1017740", VA = "0x181018D40", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011222 token=0x6011222 RVA=0x1018D40");
        }

        [Token(Token = "0x6011223")]
        [Address(RVA = "0x1018EA0", Offset = "0x10178A0", VA = "0x181018EA0", Slot = "37")]
        protected override void RegularUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011223 token=0x6011223 RVA=0x1018EA0");
        }

        [Token(Token = "0x6011224")]
        [Address(RVA = "0x10190D0", Offset = "0x1017AD0", VA = "0x1810190D0", Slot = "52")]
        public bool TryTriggerCough()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011224 token=0x6011224 RVA=0x10190D0");
        }

        [Token(Token = "0x6011225")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TearGasStrong()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011225 token=0x6011225 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BB5")]
    protected abstract class TearGas : Effect, ITearGas, IHealthEffect, IEffectTriggersUIPanel
    {
        [Token(Token = "0x400F089")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private bool _buffsApplied;

        [Token(Token = "0x170029EC")]
        protected abstract EffectsSettings.TearGasSettings Settings
        {
            [Token(Token = "0x6011226")]
            get;
        }

        [Token(Token = "0x170029ED")]
        protected override float DefaultWorkTime
        {
            [Token(Token = "0x6011227")]
            [Address(RVA = "0x1019130", Offset = "0x1017B30", VA = "0x181019130", Slot = "30")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011227 token=0x6011227 RVA=0x1019130"); }
        }

        [Token(Token = "0x6011228")]
        [Address(RVA = "0x10191A0", Offset = "0x1017BA0", VA = "0x1810191A0", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011228 token=0x6011228 RVA=0x10191A0");
        }

        [Token(Token = "0x6011229")]
        [Address(RVA = "0x1019270", Offset = "0x1017C70", VA = "0x181019270", Slot = "50")]
        public void TryApplyBuffs()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011229 token=0x6011229 RVA=0x1019270");
        }

        [Token(Token = "0x601122A")]
        [Address(RVA = "0x10192D0", Offset = "0x1017CD0", VA = "0x1810192D0", Slot = "39")]
        protected override void Removed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601122A token=0x601122A RVA=0x10192D0");
        }

        [Token(Token = "0x601122B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        protected TearGas()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601122B token=0x601122B RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BB6")]
    protected class Tremor : Effect, ITremor, IHealthEffect, IStackable
    {
        [Token(Token = "0x170029EE")]
        protected override float DefaultDelayTime
        {
            [Token(Token = "0x601122C")]
            [Address(RVA = "0x1019330", Offset = "0x1017D30", VA = "0x181019330", Slot = "28")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601122C token=0x601122C RVA=0x1019330"); }
        }

        [Token(Token = "0x170029EF")]
        protected override float DefaultResidueTime
        {
            [Token(Token = "0x601122D")]
            [Address(RVA = "0x1019360", Offset = "0x1017D60", VA = "0x181019360", Slot = "31")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601122D token=0x601122D RVA=0x1019360"); }
        }

        [Token(Token = "0x601122E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Tremor()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601122E token=0x601122E RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BB7")]
    protected class TunnelVision : Effect, ITunnelVision, IHealthEffect
    {
        [Token(Token = "0x170029F0")]
        protected override float DefaultBuildUpTime
        {
            [Token(Token = "0x601122F")]
            [Address(RVA = "0x100F200", Offset = "0x100DC00", VA = "0x18100F200", Slot = "29")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601122F token=0x601122F RVA=0x100F200"); }
        }

        [Token(Token = "0x170029F1")]
        protected override float DefaultResidueTime
        {
            [Token(Token = "0x6011230")]
            [Address(RVA = "0x100F200", Offset = "0x100DC00", VA = "0x18100F200", Slot = "31")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011230 token=0x6011230 RVA=0x100F200"); }
        }

        [Token(Token = "0x6011231")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TunnelVision()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011231 token=0x6011231 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BB8")]
    protected class Wound : Effect, IWound, IHealthEffect
    {
        [Token(Token = "0x400F08A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private float _bleedingThreshold;

        [Token(Token = "0x400F08B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
        private float _currentBuildUp;

        [Token(Token = "0x170029F2")]
        protected override float DefaultWorkTime
        {
            [Token(Token = "0x6011232")]
            [Address(RVA = "0x1019390", Offset = "0x1017D90", VA = "0x181019390", Slot = "30")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011232 token=0x6011232 RVA=0x1019390"); }
        }

        [Token(Token = "0x6011233")]
        [Address(RVA = "0x1019470", Offset = "0x1017E70", VA = "0x181019470", Slot = "34")]
        protected override void Added()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011233 token=0x6011233 RVA=0x1019470");
        }

        [Token(Token = "0x6011234")]
        [Address(RVA = "0x1019480", Offset = "0x1017E80", VA = "0x181019480")]
        public void BuildUp(float value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011234 token=0x6011234 RVA=0x1019480");
        }

        [Token(Token = "0x6011235")]
        [Address(RVA = "0x1019550", Offset = "0x1017F50", VA = "0x181019550")]
        private void ResetRelapseProgress()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011235 token=0x6011235 RVA=0x1019550");
        }

        [Token(Token = "0x6011236")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Wound()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011236 token=0x6011236 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BB9")]
    protected class ZombieInfection : Effect, IZombieInfection, IHealthEffect
    {
        [Token(Token = "0x400F08C")]
        public const string BUFF_NAME = "BuffsZombieInfection";

        [Token(Token = "0x400F08D")]
        private const float LOOP_TIME = 3f;

        [Token(Token = "0x400F08E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private float _curLoopTime;

        [Token(Token = "0x400F08F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
        private float _hydrationDamage;

        [Token(Token = "0x6011237")]
        [Address(RVA = "0x10195D0", Offset = "0x1017FD0", VA = "0x1810195D0", Slot = "35")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011237 token=0x6011237 RVA=0x10195D0");
        }

        [Token(Token = "0x6011238")]
        [Address(RVA = "0x10196A0", Offset = "0x10180A0", VA = "0x1810196A0", Slot = "37")]
        protected override void RegularUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011238 token=0x6011238 RVA=0x10196A0");
        }

        [Token(Token = "0x6011239")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ZombieInfection()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011239 token=0x6011239 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2002BBA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F090")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F091")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Stimulator, string> _003C_003E9__82_0;

        [Token(Token = "0x400F092")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Effect, bool> _003C_003E9__102_0;

        [Token(Token = "0x400F093")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<Effect, bool> _003C_003E9__103_0;

        [Token(Token = "0x400F094")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<Effect, bool> _003C_003E9__104_0;

        [Token(Token = "0x400F095")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<Stimulator, string> _003C_003E9__117_0;

        [Token(Token = "0x601123A")]
        [Address(RVA = "0x1019740", Offset = "0x1018140", VA = "0x181019740")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601123A token=0x601123A RVA=0x1019740");
        }

        [Token(Token = "0x601123B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601123B token=0x601123B RVA=0x6C2000");
        }

        [Token(Token = "0x601123C")]
        [Address(RVA = "0x10197E0", Offset = "0x10181E0", VA = "0x1810197E0")]
        internal string _003CTryDoExternalBuff_003Eb__82_0(Stimulator stimulator)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601123C token=0x601123C RVA=0x10197E0");
        }

        [Token(Token = "0x601123D")]
        [Address(RVA = "0x1019800", Offset = "0x1018200", VA = "0x181019800")]
        internal bool _003CRemoveNegativeEffects_003Eb__102_0(Effect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601123D token=0x601123D RVA=0x1019800");
        }

        [Token(Token = "0x601123E")]
        [Address(RVA = "0x1019880", Offset = "0x1018280", VA = "0x181019880")]
        internal bool _003CRemoveMedEffect_003Eb__103_0(Effect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601123E token=0x601123E RVA=0x1019880");
        }

        [Token(Token = "0x601123F")]
        [Address(RVA = "0x1019900", Offset = "0x1018300", VA = "0x181019900")]
        internal bool _003CRemoveBleedingEffects_003Eb__104_0(Effect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601123F token=0x601123F RVA=0x1019900");
        }

        [Token(Token = "0x6011240")]
        [Address(RVA = "0x10197E0", Offset = "0x10181E0", VA = "0x1810197E0")]
        internal string _003CActiveBuffsNames_003Eb__117_0(Stimulator stimulator)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011240 token=0x6011240 RVA=0x10197E0");
        }
    }

    [Token(Token = "0x2002BBB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass110_0
    {
        [Token(Token = "0x400F096")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SideEffectComponent sideEffect;

        [Token(Token = "0x400F097")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Item weapon;

        [Token(Token = "0x400F098")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EBodyPart bodyPart;

        [Token(Token = "0x6011241")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass110_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011241 token=0x6011241 RVA=0x6C2000");
        }

        [Token(Token = "0x6011242")]
        [Address(RVA = "0x1019980", Offset = "0x1018380", VA = "0x181019980")]
        internal void _003CTryApplySideEffects_003Eb__0(Stimulator e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011242 token=0x6011242 RVA=0x1019980");
        }
    }

    [Token(Token = "0x2002BBC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass115_0
    {
        [Token(Token = "0x400F099")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EStimulatorBuffType buffType;

        [Token(Token = "0x400F09A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Func<IStimulatorBuff, bool> _003C_003E9__1;

        [Token(Token = "0x6011243")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass115_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011243 token=0x6011243 RVA=0x6C2000");
        }

        [Token(Token = "0x6011244")]
        [Address(RVA = "0x1019AE0", Offset = "0x10184E0", VA = "0x181019AE0")]
        internal bool _003CHasStimulatorBuff_003Eb__0(Stimulator s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011244 token=0x6011244 RVA=0x1019AE0");
        }

        [Token(Token = "0x6011245")]
        [Address(RVA = "0x1019BF0", Offset = "0x10185F0", VA = "0x181019BF0")]
        internal bool _003CHasStimulatorBuff_003Eb__1(IStimulatorBuff b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011245 token=0x6011245 RVA=0x1019BF0");
        }
    }

    [Token(Token = "0x2002BBD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass157_0
    {
        [Token(Token = "0x400F09B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Meds _003Cmeds_003E5__2;

        [Token(Token = "0x400F09C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public FoodDrink _003CfoodDrink_003E5__3;

        [Token(Token = "0x400F09D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float actualAmount;

        [Token(Token = "0x6011246")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass157_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011246 token=0x6011246 RVA=0x6C2000");
        }

        [Token(Token = "0x6011247")]
        [Address(RVA = "0x1019C70", Offset = "0x1018670", VA = "0x181019C70")]
        internal void _003CDoMedEffect_003Eb__0(MedEffect e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011247 token=0x6011247 RVA=0x1019C70");
        }

        [Token(Token = "0x6011248")]
        [Address(RVA = "0x1019CA0", Offset = "0x10186A0", VA = "0x181019CA0")]
        internal void _003CDoMedEffect_003Eb__1(MedEffect e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011248 token=0x6011248 RVA=0x1019CA0");
        }
    }

    [Token(Token = "0x2002BBE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass78_0<TEffect>
        where TEffect : Effect, IStackableFromDifferentTemplates, new()
    {
        [Token(Token = "0x400F09E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Item effectSourceItem;

        [Token(Token = "0x6011249")]
        public _003C_003Ec__DisplayClass78_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011249 token=0x6011249 RVA=unavailable");
        }

        [Token(Token = "0x601124A")]
        internal bool _003CAddStackableEffect_003Eb__0(TEffect e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601124A token=0x601124A RVA=unavailable");
        }
    }

    [Token(Token = "0x2002BBF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass79_0<TEffect>
        where TEffect : Effect, new()
    {
        [Token(Token = "0x400F09F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public EBodyPart bodyPart;

        [Token(Token = "0x400F0A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action<TEffect> initCallback;

        [Token(Token = "0x601124B")]
        public _003C_003Ec__DisplayClass79_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601124B token=0x601124B RVA=unavailable");
        }

        [Token(Token = "0x601124C")]
        internal bool _003CAddEffect_003Eb__0(Effect e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601124C token=0x601124C RVA=unavailable");
        }

        [Token(Token = "0x601124D")]
        internal void _003CAddEffect_003Eb__1(Effect e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601124D token=0x601124D RVA=unavailable");
        }
    }

    [Token(Token = "0x2002BC0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass80_0
    {
        [Token(Token = "0x400F0A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public List<Effect> pausedEffects;

        [Token(Token = "0x400F0A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public List<EffectInfoStorage> pausedEffectsInfo;

        [Token(Token = "0x400F0A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ActiveHealthController _003C_003E4__this;

        [Token(Token = "0x601124E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass80_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601124E token=0x601124E RVA=0x6C2000");
        }

        [Token(Token = "0x601124F")]
        [Address(RVA = "0x1019CD0", Offset = "0x10186D0", VA = "0x181019CD0")]
        internal void _003CPauseAllEffects_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601124F token=0x601124F RVA=0x1019CD0");
        }
    }

    [Token(Token = "0x2002BC1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass82_0
    {
        [Token(Token = "0x400F0A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string buffName;

        [Token(Token = "0x6011250")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass82_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011250 token=0x6011250 RVA=0x6C2000");
        }

        [Token(Token = "0x6011251")]
        [Address(RVA = "0x101A6E0", Offset = "0x10190E0", VA = "0x18101A6E0")]
        internal bool _003CTryDoExternalBuff_003Eb__1(string buff)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011251 token=0x6011251 RVA=0x101A6E0");
        }
    }

    [Token(Token = "0x2002BC2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass83_0
    {
        [Token(Token = "0x400F0A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string buffName;

        [Token(Token = "0x6011252")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass83_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011252 token=0x6011252 RVA=0x6C2000");
        }

        [Token(Token = "0x6011253")]
        [Address(RVA = "0x101A740", Offset = "0x1019140", VA = "0x18101A740")]
        internal bool _003CApplyExternalBuff_003Eb__0(Stimulator stimulator)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011253 token=0x6011253 RVA=0x101A740");
        }
    }

    [Token(Token = "0x2002BC3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass84_0
    {
        [Token(Token = "0x400F0A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string buffName;

        [Token(Token = "0x6011254")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass84_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011254 token=0x6011254 RVA=0x6C2000");
        }

        [Token(Token = "0x6011255")]
        [Address(RVA = "0x101A7A0", Offset = "0x10191A0", VA = "0x18101A7A0")]
        internal void _003CDoExternalBuff_003Eb__0(Stimulator e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011255 token=0x6011255 RVA=0x101A7A0");
        }
    }

    [Token(Token = "0x2002BC4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass90_0<TEffect>
        where TEffect : PerkTimedRatesEffect, new()
    {
        [Token(Token = "0x400F0A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public float healthPerSecond;

        [Token(Token = "0x400F0A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public float energyPerSecond;

        [Token(Token = "0x400F0A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public float hydrationPerSecond;

        [Token(Token = "0x6011256")]
        public _003C_003Ec__DisplayClass90_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011256 token=0x6011256 RVA=unavailable");
        }

        [Token(Token = "0x6011257")]
        internal void _003CApplyPerkTimedRates_003Eb__0(TEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011257 token=0x6011257 RVA=unavailable");
        }
    }

    [Token(Token = "0x400EFF2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    protected readonly Player Player;

    [Token(Token = "0x400EFF3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private readonly ImmunityController _immunity;

    [Token(Token = "0x400EFF4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private new Action<IHealthEffect> m_EffectStartedEvent;

    [Token(Token = "0x400EFF5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private new Action<IHealthEffect> m_EffectUpdatedEvent;

    [Token(Token = "0x400EFF6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private new Action<IHealthEffect> m_EffectResidualEvent;

    [Token(Token = "0x400EFF7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private new Action<IHealthEffect> m_EffectRemovedEvent;

    [Token(Token = "0x400EFF8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private new Action<IHealthEffect> m_EffectAddedEvent;

    [Token(Token = "0x400EFF9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    private new Action<IHealthEffect> m_EffectStatusUpdateEvent;

    [Token(Token = "0x400EFFA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [CompilerGenerated]
    private new Action<EBodyPart, float, DamageInfo> m_ApplyDamageEvent;

    [Token(Token = "0x400EFFB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [CompilerGenerated]
    private new Action<EBodyPart, float, DamageInfo> m_HealthChangedEvent;

    [Token(Token = "0x400EFFC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [CompilerGenerated]
    private new Action<float, IHealthEffect> m_EnergyChangedEvent;

    [Token(Token = "0x400EFFD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private new Action<float, IHealthEffect> m_HydrationChangedEvent;

    [Token(Token = "0x400EFFE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [CompilerGenerated]
    private new Action<float> m_TemperatureChangedEvent;

    [Token(Token = "0x400EFFF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [CompilerGenerated]
    private new Action<float> m_PoisonChangedEvent;

    [Token(Token = "0x400F000")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [CompilerGenerated]
    private new Action<EBodyPart, EDamageType> m_BodyPartDestroyedEvent;

    [Token(Token = "0x400F001")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [CompilerGenerated]
    private new Action<EBodyPart, ValueStruct> m_BodyPartRestoredEvent;

    [Token(Token = "0x400F002")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    [CompilerGenerated]
    private new Action<IHealthEffect> m_HealerDoneEvent;

    [Token(Token = "0x400F003")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    [CompilerGenerated]
    private new Action<EDamageType> m_DiedEvent;

    [Token(Token = "0x400F004")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    [CompilerGenerated]
    private new Action<Vector3, float, float> m_BurnEyesEvent;

    [Token(Token = "0x400F005")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    [CompilerGenerated]
    private Action<Player, IPlayer> m_OnApplyDamageByPlayer;

    [Token(Token = "0x400F006")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private Effect _encumberedEffect;

    [Token(Token = "0x400F007")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private Effect _overEncumberedEffect;

    [Token(Token = "0x400F008")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    private float _fallSafeHeight;

    [Token(Token = "0x400F009")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18C")]
    private int _effectIdCounter;

    [Token(Token = "0x400F00A")]
    public const int SMALL_HP_DELTA = 10;

    [Token(Token = "0x400F00B")]
    public const float HEAL_SPEEDUP_MULTIPLIER = 0.2f;

    [Token(Token = "0x400F00C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static readonly Type[] PAIN_HIDDEN_BY;

    [Token(Token = "0x400F00D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly DamageInfo _tearGasDamageInfo;

    [Token(Token = "0x1700296E")]
    protected float EnergyDrainMultiplier
    {
        [Token(Token = "0x601103D")]
        [Address(RVA = "0xFF8CC0", Offset = "0xFF76C0", VA = "0x180FF8CC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601103D token=0x601103D RVA=0xFF8CC0"); }
    }

    [Token(Token = "0x1700296F")]
    protected float HydrationDrainMultiplier
    {
        [Token(Token = "0x601103E")]
        [Address(RVA = "0xFF8D80", Offset = "0xFF7780", VA = "0x180FF8D80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601103E token=0x601103E RVA=0xFF8D80"); }
    }

    [Token(Token = "0x17002970")]
    public float EffectiveEnergyRate
    {
        [Token(Token = "0x601103F")]
        [Address(RVA = "0xFF8E40", Offset = "0xFF7840", VA = "0x180FF8E40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601103F token=0x601103F RVA=0xFF8E40"); }
    }

    [Token(Token = "0x17002971")]
    public float EffectiveHydrationRate
    {
        [Token(Token = "0x6011040")]
        [Address(RVA = "0xFF8EF0", Offset = "0xFF78F0", VA = "0x180FF8EF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011040 token=0x6011040 RVA=0xFF8EF0"); }
    }

    [Token(Token = "0x17002972")]
    public override float FallSafeHeight
    {
        [Token(Token = "0x6011041")]
        [Address(RVA = "0xFF8FA0", Offset = "0xFF79A0", VA = "0x180FF8FA0", Slot = "118")]
        set
        {
            // Reimplemented token=0x06011041 nativeRVA=0xFF8FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._fallSafeHeight = value;
        }
    }

    [Token(Token = "0x17002973")]
    protected virtual bool _sendNetworkSyncPackets
    {
        [Token(Token = "0x601109C")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "141")]
        get
        {
            // Reimplemented token=0x0601109C nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x14000340")]
    public sealed override event Action<IHealthEffect> EffectStartedEvent
    {
        [Token(Token = "0x6011019")]
        [Address(RVA = "0xFF6440", Offset = "0xFF4E40", VA = "0x180FF6440", Slot = "83")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011019 token=0x6011019 RVA=0xFF6440"); }
        [Token(Token = "0x601101A")]
        [Address(RVA = "0xFF6560", Offset = "0xFF4F60", VA = "0x180FF6560", Slot = "84")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601101A token=0x601101A RVA=0xFF6560"); }
    }

    [Token(Token = "0x14000341")]
    public sealed override event Action<IHealthEffect> EffectUpdatedEvent
    {
        [Token(Token = "0x601101B")]
        [Address(RVA = "0xFF6680", Offset = "0xFF5080", VA = "0x180FF6680", Slot = "85")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601101B token=0x601101B RVA=0xFF6680"); }
        [Token(Token = "0x601101C")]
        [Address(RVA = "0xFF67A0", Offset = "0xFF51A0", VA = "0x180FF67A0", Slot = "86")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601101C token=0x601101C RVA=0xFF67A0"); }
    }

    [Token(Token = "0x14000342")]
    public sealed override event Action<IHealthEffect> EffectResidualEvent
    {
        [Token(Token = "0x601101D")]
        [Address(RVA = "0xFF68C0", Offset = "0xFF52C0", VA = "0x180FF68C0", Slot = "87")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601101D token=0x601101D RVA=0xFF68C0"); }
        [Token(Token = "0x601101E")]
        [Address(RVA = "0xFF69E0", Offset = "0xFF53E0", VA = "0x180FF69E0", Slot = "88")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601101E token=0x601101E RVA=0xFF69E0"); }
    }

    [Token(Token = "0x14000343")]
    public sealed override event Action<IHealthEffect> EffectRemovedEvent
    {
        [Token(Token = "0x601101F")]
        [Address(RVA = "0xFF6B00", Offset = "0xFF5500", VA = "0x180FF6B00", Slot = "89")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601101F token=0x601101F RVA=0xFF6B00"); }
        [Token(Token = "0x6011020")]
        [Address(RVA = "0xFF6C20", Offset = "0xFF5620", VA = "0x180FF6C20", Slot = "90")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011020 token=0x6011020 RVA=0xFF6C20"); }
    }

    [Token(Token = "0x14000344")]
    public sealed override event Action<IHealthEffect> EffectAddedEvent
    {
        [Token(Token = "0x6011021")]
        [Address(RVA = "0xFF6D40", Offset = "0xFF5740", VA = "0x180FF6D40", Slot = "91")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011021 token=0x6011021 RVA=0xFF6D40"); }
        [Token(Token = "0x6011022")]
        [Address(RVA = "0xFF6E60", Offset = "0xFF5860", VA = "0x180FF6E60", Slot = "92")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011022 token=0x6011022 RVA=0xFF6E60"); }
    }

    [Token(Token = "0x14000345")]
    public sealed override event Action<IHealthEffect> EffectStatusUpdateEvent
    {
        [Token(Token = "0x6011023")]
        [Address(RVA = "0xFF6F80", Offset = "0xFF5980", VA = "0x180FF6F80", Slot = "93")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011023 token=0x6011023 RVA=0xFF6F80"); }
        [Token(Token = "0x6011024")]
        [Address(RVA = "0xFF70A0", Offset = "0xFF5AA0", VA = "0x180FF70A0", Slot = "94")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011024 token=0x6011024 RVA=0xFF70A0"); }
    }

    [Token(Token = "0x14000346")]
    public sealed override event Action<EBodyPart, float, DamageInfo> ApplyDamageEvent
    {
        [Token(Token = "0x6011025")]
        [Address(RVA = "0xFF71C0", Offset = "0xFF5BC0", VA = "0x180FF71C0", Slot = "95")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011025 token=0x6011025 RVA=0xFF71C0"); }
        [Token(Token = "0x6011026")]
        [Address(RVA = "0xFF72E0", Offset = "0xFF5CE0", VA = "0x180FF72E0", Slot = "96")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011026 token=0x6011026 RVA=0xFF72E0"); }
    }

    [Token(Token = "0x14000347")]
    public sealed override event Action<EBodyPart, float, DamageInfo> HealthChangedEvent
    {
        [Token(Token = "0x6011027")]
        [Address(RVA = "0xFF7400", Offset = "0xFF5E00", VA = "0x180FF7400", Slot = "97")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011027 token=0x6011027 RVA=0xFF7400"); }
        [Token(Token = "0x6011028")]
        [Address(RVA = "0xFF7520", Offset = "0xFF5F20", VA = "0x180FF7520", Slot = "98")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011028 token=0x6011028 RVA=0xFF7520"); }
    }

    [Token(Token = "0x14000348")]
    public sealed override event Action<float, IHealthEffect> EnergyChangedEvent
    {
        [Token(Token = "0x6011029")]
        [Address(RVA = "0xFF7640", Offset = "0xFF6040", VA = "0x180FF7640", Slot = "99")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011029 token=0x6011029 RVA=0xFF7640"); }
        [Token(Token = "0x601102A")]
        [Address(RVA = "0xFF7760", Offset = "0xFF6160", VA = "0x180FF7760", Slot = "100")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601102A token=0x601102A RVA=0xFF7760"); }
    }

    [Token(Token = "0x14000349")]
    public sealed override event Action<float, IHealthEffect> HydrationChangedEvent
    {
        [Token(Token = "0x601102B")]
        [Address(RVA = "0xFF7880", Offset = "0xFF6280", VA = "0x180FF7880", Slot = "101")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601102B token=0x601102B RVA=0xFF7880"); }
        [Token(Token = "0x601102C")]
        [Address(RVA = "0xFF79A0", Offset = "0xFF63A0", VA = "0x180FF79A0", Slot = "102")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601102C token=0x601102C RVA=0xFF79A0"); }
    }

    [Token(Token = "0x1400034A")]
    public sealed override event Action<float> TemperatureChangedEvent
    {
        [Token(Token = "0x601102D")]
        [Address(RVA = "0xFF7AC0", Offset = "0xFF64C0", VA = "0x180FF7AC0", Slot = "103")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601102D token=0x601102D RVA=0xFF7AC0"); }
        [Token(Token = "0x601102E")]
        [Address(RVA = "0xFF7BE0", Offset = "0xFF65E0", VA = "0x180FF7BE0", Slot = "104")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601102E token=0x601102E RVA=0xFF7BE0"); }
    }

    [Token(Token = "0x1400034B")]
    public sealed override event Action<float> PoisonChangedEvent
    {
        [Token(Token = "0x601102F")]
        [Address(RVA = "0xFF7D00", Offset = "0xFF6700", VA = "0x180FF7D00", Slot = "105")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601102F token=0x601102F RVA=0xFF7D00"); }
        [Token(Token = "0x6011030")]
        [Address(RVA = "0xFF7E20", Offset = "0xFF6820", VA = "0x180FF7E20", Slot = "106")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011030 token=0x6011030 RVA=0xFF7E20"); }
    }

    [Token(Token = "0x1400034C")]
    public sealed override event Action<EBodyPart, EDamageType> BodyPartDestroyedEvent
    {
        [Token(Token = "0x6011031")]
        [Address(RVA = "0xFF7F40", Offset = "0xFF6940", VA = "0x180FF7F40", Slot = "107")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011031 token=0x6011031 RVA=0xFF7F40"); }
        [Token(Token = "0x6011032")]
        [Address(RVA = "0xFF8060", Offset = "0xFF6A60", VA = "0x180FF8060", Slot = "108")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011032 token=0x6011032 RVA=0xFF8060"); }
    }

    [Token(Token = "0x1400034D")]
    public sealed override event Action<EBodyPart, ValueStruct> BodyPartRestoredEvent
    {
        [Token(Token = "0x6011033")]
        [Address(RVA = "0xFF8180", Offset = "0xFF6B80", VA = "0x180FF8180", Slot = "109")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011033 token=0x6011033 RVA=0xFF8180"); }
        [Token(Token = "0x6011034")]
        [Address(RVA = "0xFF82A0", Offset = "0xFF6CA0", VA = "0x180FF82A0", Slot = "110")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011034 token=0x6011034 RVA=0xFF82A0"); }
    }

    [Token(Token = "0x1400034E")]
    public sealed override event Action<IHealthEffect> HealerDoneEvent
    {
        [Token(Token = "0x6011035")]
        [Address(RVA = "0xFF83C0", Offset = "0xFF6DC0", VA = "0x180FF83C0", Slot = "111")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011035 token=0x6011035 RVA=0xFF83C0"); }
        [Token(Token = "0x6011036")]
        [Address(RVA = "0xFF84E0", Offset = "0xFF6EE0", VA = "0x180FF84E0", Slot = "112")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011036 token=0x6011036 RVA=0xFF84E0"); }
    }

    [Token(Token = "0x1400034F")]
    public sealed override event Action<EDamageType> DiedEvent
    {
        [Token(Token = "0x6011037")]
        [Address(RVA = "0xFF8600", Offset = "0xFF7000", VA = "0x180FF8600", Slot = "113")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011037 token=0x6011037 RVA=0xFF8600"); }
        [Token(Token = "0x6011038")]
        [Address(RVA = "0xFF8720", Offset = "0xFF7120", VA = "0x180FF8720", Slot = "114")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011038 token=0x6011038 RVA=0xFF8720"); }
    }

    [Token(Token = "0x14000350")]
    public sealed override event Action<Vector3, float, float> BurnEyesEvent
    {
        [Token(Token = "0x6011039")]
        [Address(RVA = "0xFF8840", Offset = "0xFF7240", VA = "0x180FF8840", Slot = "115")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011039 token=0x6011039 RVA=0xFF8840"); }
        [Token(Token = "0x601103A")]
        [Address(RVA = "0xFF8960", Offset = "0xFF7360", VA = "0x180FF8960", Slot = "116")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601103A token=0x601103A RVA=0xFF8960"); }
    }

    [Token(Token = "0x14000351")]
    public event Action<Player, IPlayer> OnApplyDamageByPlayer
    {
        [Token(Token = "0x601103B")]
        [Address(RVA = "0xFF8A80", Offset = "0xFF7480", VA = "0x180FF8A80")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601103B token=0x601103B RVA=0xFF8A80"); }
        [Token(Token = "0x601103C")]
        [Address(RVA = "0xFF8BA0", Offset = "0xFF75A0", VA = "0x180FF8BA0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601103C token=0x601103C RVA=0xFF8BA0"); }
    }

    [Token(Token = "0x6011042")]
    [Address(RVA = "0xFF8FB0", Offset = "0xFF79B0", VA = "0x180FF8FB0")]
    protected ActiveHealthController(Player player, Profile.HealthInfo profileHealth, InventoryController inventory, SkillManager skills)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011042 token=0x6011042 RVA=0xFF8FB0");
    }

    [Token(Token = "0x6011043")]
    [Address(RVA = "0xFF9CC0", Offset = "0xFF86C0", VA = "0x180FF9CC0", Slot = "123")]
    public override void SetEncumbered(bool encumbered)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011043 token=0x6011043 RVA=0xFF9CC0");
    }

    [Token(Token = "0x6011044")]
    [Address(RVA = "0xFF9E40", Offset = "0xFF8840", VA = "0x180FF9E40", Slot = "124")]
    public override void SetOverEncumbered(bool encumbered)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011044 token=0x6011044 RVA=0xFF9E40");
    }

    [Token(Token = "0x6011045")]
    private TEffect AddStackableEffect<TEffect>(
        EBodyPart bodyPart,
        Item effectSourceItem,
        [Optional] float? strength,
        [Optional] float? delay,
        [Optional] float? duration,
        [Optional] float? residueTime,
        [Optional] Action<TEffect> initCallback
    )
        where TEffect : Effect, IStackableFromDifferentTemplates, new()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011045 token=0x6011045 RVA=unavailable");
    }

    [Token(Token = "0x6011046")]
    protected TEffect AddEffect<TEffect>(
        EBodyPart bodyPart,
        [Optional] float? delayTime,
        [Optional] float? workTime,
        [Optional] float? residueTime,
        [Optional] float? strength,
        [Optional] Action<TEffect> initCallback
    )
        where TEffect : Effect, new()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011046 token=0x6011046 RVA=unavailable");
    }

    [Token(Token = "0x6011047")]
    [Address(RVA = "0xFF9FC0", Offset = "0xFF89C0", VA = "0x180FF9FC0")]
    public void PauseAllEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011047 token=0x6011047 RVA=0xFF9FC0");
    }

    [Token(Token = "0x6011048")]
    [Address(RVA = "0xFFA7F0", Offset = "0xFF91F0", VA = "0x180FFA7F0")]
    protected void TryApplyStartupBuff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011048 token=0x6011048 RVA=0xFFA7F0");
    }

    [Token(Token = "0x6011049")]
    [Address(RVA = "0xFFA860", Offset = "0xFF9260", VA = "0x180FFA860")]
    public void TryDoExternalBuff(string buffName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011049 token=0x6011049 RVA=0xFFA860");
    }

    [Token(Token = "0x601104A")]
    [Address(RVA = "0xFFAB20", Offset = "0xFF9520", VA = "0x180FFAB20")]
    public void ApplyExternalBuff(string buffName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601104A token=0x601104A RVA=0xFFAB20");
    }

    [Token(Token = "0x601104B")]
    [Address(RVA = "0xFFAD90", Offset = "0xFF9790", VA = "0x180FFAD90")]
    public void DoExternalBuff(string buffName, float delay = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601104B token=0x601104B RVA=0xFFAD90");
    }

    [Token(Token = "0x601104C")]
    [Address(RVA = "0xFFAFD0", Offset = "0xFF99D0", VA = "0x180FFAFD0")]
    public void DoPainKiller()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601104C token=0x601104C RVA=0xFFAFD0");
    }

    [Token(Token = "0x601104D")]
    [Address(RVA = "0xFFB050", Offset = "0xFF9A50", VA = "0x180FFB050")]
    private bool ApplyPerkPain(float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601104D token=0x601104D RVA=0xFFB050");
    }

    [Token(Token = "0x601104E")]
    [Address(RVA = "0xFFB110", Offset = "0xFF9B10", VA = "0x180FFB110")]
    private bool ApplyPerkTremor(float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601104E token=0x601104E RVA=0xFFB110");
    }

    [Token(Token = "0x601104F")]
    [Address(RVA = "0xFFB1B0", Offset = "0xFF9BB0", VA = "0x180FFB1B0")]
    private bool ApplyPerkTunnelVision(float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601104F token=0x601104F RVA=0xFFB1B0");
    }

    [Token(Token = "0x6011050")]
    [Address(RVA = "0xFFB250", Offset = "0xFF9C50", VA = "0x180FFB250")]
    private bool ApplyPerkPainkiller(float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011050 token=0x6011050 RVA=0xFFB250");
    }

    [Token(Token = "0x6011051")]
    private bool ApplyPerkTimedRates<TEffect>(float healthPerSecond, float energyPerSecond, float hydrationPerSecond, float duration)
        where TEffect : PerkTimedRatesEffect, new()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011051 token=0x6011051 RVA=unavailable");
    }

    [Token(Token = "0x6011052")]
    private TEffect AddOrRefreshPerkEffect<TEffect>(
        EBodyPart bodyPart,
        float duration,
        [Optional] float? strength,
        [Optional] Action<TEffect> initCallback
    )
        where TEffect : Effect, new()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011052 token=0x6011052 RVA=unavailable");
    }

    [Token(Token = "0x6011053")]
    [Address(RVA = "0xFFB2F0", Offset = "0xFF9CF0", VA = "0x180FFB2F0")]
    private void ApplyTimedRatesTick(
        float healthPerSecond,
        float energyPerSecond,
        float hydrationPerSecond,
        float deltaTime,
        DamageInfo damageInfo,
        EDamageType destroyDamageType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011053 token=0x6011053 RVA=0xFFB2F0");
    }

    [Token(Token = "0x6011054")]
    [Address(RVA = "0xFFB4B0", Offset = "0xFF9EB0", VA = "0x180FFB4B0")]
    private void ApplyDistributedHealthRate(float healthPerSecond, float deltaTime, DamageInfo damageInfo, EDamageType destroyDamageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011054 token=0x6011054 RVA=0xFFB4B0");
    }

    [Token(Token = "0x6011055")]
    [Address(RVA = "0xFFB9E0", Offset = "0xFFA3E0", VA = "0x180FFB9E0")]
    public void ApplyPerkItemUseEffects(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011055 token=0x6011055 RVA=0xFFB9E0");
    }

    [Token(Token = "0x6011056")]
    [Address(RVA = "0xFFBED0", Offset = "0xFFA8D0", VA = "0x180FFBED0")]
    private bool ApplyPerkItemUseEffect(AllergyPerkEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011056 token=0x6011056 RVA=0xFFBED0");
    }

    [Token(Token = "0x6011057")]
    [Address(RVA = "0xFFC2B0", Offset = "0xFFACB0", VA = "0x180FFC2B0")]
    private bool ApplyAllergySubEffect(SeasonalPerkSubEffect subEffect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011057 token=0x6011057 RVA=0xFFC2B0");
    }

    [Token(Token = "0x6011058")]
    [Address(RVA = "0xFFC6F0", Offset = "0xFFB0F0", VA = "0x180FFC6F0")]
    public void DoStopBleedingEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011058 token=0x6011058 RVA=0xFFC6F0");
    }

    [Token(Token = "0x6011059")]
    [Address(RVA = "0xFFC720", Offset = "0xFFB120", VA = "0x180FFC720")]
    public void DoScavRegeneration(float regenerationPerMin)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011059 token=0x6011059 RVA=0xFFC720");
    }

    [Token(Token = "0x601105A")]
    [Address(RVA = "0xFFC810", Offset = "0xFFB210", VA = "0x180FFC810")]
    public void RestoreFullHealth()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601105A token=0x601105A RVA=0xFFC810");
    }

    [Token(Token = "0x601105B")]
    private TEffect RemoveEffect<TEffect>(EBodyPart bodyPart)
        where TEffect : Effect
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601105B token=0x601105B RVA=unavailable");
    }

    [Token(Token = "0x601105C")]
    private TEffect ResidueEffect<TEffect>(EBodyPart bodyPart)
        where TEffect : Effect
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601105C token=0x601105C RVA=unavailable");
    }

    [Token(Token = "0x601105D")]
    [Address(RVA = "0xFFC8B0", Offset = "0xFFB2B0", VA = "0x180FFC8B0")]
    public void RemoveNegativeEffects(EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601105D token=0x601105D RVA=0xFFC8B0");
    }

    [Token(Token = "0x601105E")]
    [Address(RVA = "0xFFCA20", Offset = "0xFFB420", VA = "0x180FFCA20")]
    public void RemoveMedEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601105E token=0x601105E RVA=0xFFCA20");
    }

    [Token(Token = "0x601105F")]
    [Address(RVA = "0xFFCB80", Offset = "0xFFB580", VA = "0x180FFCB80")]
    private void RemoveBleedingEffects(EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601105F token=0x601105F RVA=0xFFCB80");
    }

    [Token(Token = "0x6011060")]
    [Address(RVA = "0xFFCCF0", Offset = "0xFFB6F0", VA = "0x180FFCCF0")]
    private void RemoveIntoxication()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011060 token=0x6011060 RVA=0xFFCCF0");
    }

    [Token(Token = "0x6011061")]
    [Address(RVA = "0xFFCD60", Offset = "0xFFB760", VA = "0x180FFCD60")]
    private void ResidueEffectsWhere(EBodyPart bodyPart, Func<Effect, bool> predicate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011061 token=0x6011061 RVA=0xFFCD60");
    }

    [Token(Token = "0x6011062")]
    [Address(RVA = "0xFFCFA0", Offset = "0xFFB9A0", VA = "0x180FFCFA0")]
    public void SetDamageCoeff(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011062 token=0x6011062 RVA=0xFFCFA0");
    }

    [Token(Token = "0x6011063")]
    [Address(RVA = "0xFFD300", Offset = "0xFFBD00", VA = "0x180FFD300")]
    public void SetStaminaCoeff(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011063 token=0x6011063 RVA=0xFFD300");
    }

    [Token(Token = "0x6011064")]
    [Address(RVA = "0xFFD3C0", Offset = "0xFFBDC0", VA = "0x180FFD3C0")]
    private void AddDamageMultiplier(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011064 token=0x6011064 RVA=0xFFD3C0");
    }

    [Token(Token = "0x6011065")]
    [Address(RVA = "0xFFD430", Offset = "0xFFBE30", VA = "0x180FFD430")]
    public bool TryApplySideEffects(DamageInfo damage, EBodyPart bodyPart, out SideEffectComponent sideEffectComponent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011065 token=0x6011065 RVA=0xFFD430");
    }

    [Token(Token = "0x6011066")]
    [Address(RVA = "0xFFD810", Offset = "0xFFC210", VA = "0x180FFD810")]
    public float ApplyDamage(EBodyPart bodyPart, float damage, DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011066 token=0x6011066 RVA=0xFFD810");
    }

    [Token(Token = "0x6011067")]
    [Address(RVA = "0xFFEEF0", Offset = "0xFFD8F0", VA = "0x180FFEEF0", Slot = "137")]
    protected virtual bool IsBodyPartCanBeDamaged(EBodyPart bodyPart, BodyPartState partState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011067 token=0x6011067 RVA=0xFFEEF0");
    }

    [Token(Token = "0x6011068")]
    [Address(RVA = "0xFFEF10", Offset = "0xFFD910", VA = "0x180FFEF10")]
    protected void SpreadOverDamage(float overDamage, EBodyPart bodyPart, DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011068 token=0x6011068 RVA=0xFFEF10");
    }

    [Token(Token = "0x6011069")]
    [Address(RVA = "0xFFF7A0", Offset = "0xFFE1A0", VA = "0x180FFF7A0")]
    private void TryAddZombieInfection(EDamageType damageType, DamageInfo damageInfo, EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011069 token=0x6011069 RVA=0xFFF7A0");
    }

    [Token(Token = "0x601106A")]
    [Address(RVA = "0xFFF990", Offset = "0xFFE390", VA = "0x180FFF990")]
    private bool HasStimulatorBuff(EStimulatorBuffType buffType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601106A token=0x601106A RVA=0xFFF990");
    }

    [Token(Token = "0x601106B")]
    [Address(RVA = "0xFFFA90", Offset = "0xFFE490", VA = "0x180FFFA90")]
    private bool HasBloodLossBlockers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601106B token=0x601106B RVA=0xFFFA90");
    }

    [Token(Token = "0x601106C")]
    [Address(RVA = "0xFFFAA0", Offset = "0xFFE4A0", VA = "0x180FFFAA0", Slot = "134")]
    public override string[] ActiveBuffsNames()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601106C token=0x601106C RVA=0xFFFAA0");
    }

    [Token(Token = "0x601106D")]
    [Address(RVA = "0xFFFCC0", Offset = "0xFFE6C0", VA = "0x180FFFCC0")]
    public void DestroyBodyPart(EBodyPart bodyPart, EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601106D token=0x601106D RVA=0xFFFCC0");
    }

    [Token(Token = "0x601106E")]
    [Address(RVA = "0xFFFD90", Offset = "0xFFE790", VA = "0x180FFFD90")]
    private void TryToKillAfterDestroyPart(EBodyPart bodyPart, EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601106E token=0x601106E RVA=0xFFFD90");
    }

    [Token(Token = "0x601106F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void Heal(EBodyPart bodyPart, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601106F token=0x601106F RVA=0x6C2000");
    }

    [Token(Token = "0x6011070")]
    [Address(RVA = "0xFFFE60", Offset = "0xFFE860", VA = "0x180FFFE60")]
    public bool RestoreBodyPart(EBodyPart bodyPart, float healthPenalty)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011070 token=0x6011070 RVA=0xFFFE60");
    }

    [Token(Token = "0x6011071")]
    [Address(RVA = "0x1000020", Offset = "0xFFEA20", VA = "0x181000020")]
    protected bool FullRestoreBodyPart(EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011071 token=0x6011071 RVA=0x1000020");
    }

    [Token(Token = "0x6011072")]
    [Address(RVA = "0x1000180", Offset = "0xFFEB80", VA = "0x181000180", Slot = "138")]
    public virtual void Kill(EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011072 token=0x6011072 RVA=0x1000180");
    }

    [Token(Token = "0x6011073")]
    [Address(RVA = "0x1000290", Offset = "0xFFEC90", VA = "0x181000290", Slot = "139")]
    public virtual void ChangeHealth(EBodyPart bodyPart, float value, DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011073 token=0x6011073 RVA=0x1000290");
    }

    [Token(Token = "0x6011074")]
    [Address(RVA = "0x1000530", Offset = "0xFFEF30", VA = "0x181000530")]
    public void ChangeEnergy(float value, [Optional] IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011074 token=0x6011074 RVA=0x1000530");
    }

    [Token(Token = "0x6011075")]
    [Address(RVA = "0x10007D0", Offset = "0xFFF1D0", VA = "0x1810007D0")]
    public void ChangeHydration(float value, [Optional] IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011075 token=0x6011075 RVA=0x10007D0");
    }

    [Token(Token = "0x6011076")]
    [Address(RVA = "0x1000A70", Offset = "0xFFF470", VA = "0x181000A70")]
    private void ChangeTemperature(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011076 token=0x6011076 RVA=0x1000A70");
    }

    [Token(Token = "0x6011077")]
    [Address(RVA = "0x1000C30", Offset = "0xFFF630", VA = "0x181000C30")]
    private void ChangePoison(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011077 token=0x6011077 RVA=0x1000C30");
    }

    [Token(Token = "0x6011078")]
    [Address(RVA = "0x1000E00", Offset = "0xFFF800", VA = "0x181000E00")]
    public void DoEventEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011078 token=0x6011078 RVA=0x1000E00");
    }

    [Token(Token = "0x6011079")]
    [Address(RVA = "0x1000EE0", Offset = "0xFFF8E0", VA = "0x181000EE0")]
    public void AddMisfireEffect([Optional] float? workTime, bool reapply = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011079 token=0x6011079 RVA=0x1000EE0");
    }

    [Token(Token = "0x601107A")]
    [Address(RVA = "0x1000FA0", Offset = "0xFFF9A0", VA = "0x181000FA0")]
    public void AddStaminaZeroffect([Optional] float? workTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601107A token=0x601107A RVA=0x1000FA0");
    }

    [Token(Token = "0x601107B")]
    [Address(RVA = "0x1001030", Offset = "0xFFFA30", VA = "0x181001030")]
    public void RemoveMisfireEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601107B token=0x601107B RVA=0x1001030");
    }

    [Token(Token = "0x601107C")]
    [Address(RVA = "0x1001070", Offset = "0xFFFA70", VA = "0x181001070")]
    public void DoPain(EBodyPart bodyPart, float delayTime, float workTime, float residueTime, [Optional] float? strength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601107C token=0x601107C RVA=0x1001070");
    }

    [Token(Token = "0x601107D")]
    [Address(RVA = "0x10011A0", Offset = "0xFFFBA0", VA = "0x1810011A0")]
    public void DoBleed(bool isHeavy, EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601107D token=0x601107D RVA=0x10011A0");
    }

    [Token(Token = "0x601107E")]
    protected void DoBleed<TBleedType>(EBodyPart bodyPart)
        where TBleedType : Bleeding, new()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601107E token=0x601107E RVA=unavailable");
    }

    [Token(Token = "0x601107F")]
    [Address(RVA = "0x1001220", Offset = "0xFFFC20", VA = "0x181001220")]
    private static float ApplyDrainMultiplier(float rate, float multiplier)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601107F token=0x601107F RVA=0x1001220");
    }

    [Token(Token = "0x6011080")]
    [Address(RVA = "0x1001230", Offset = "0xFFFC30", VA = "0x181001230")]
    public Effect DoIntoxication()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011080 token=0x6011080 RVA=0x1001230");
    }

    [Token(Token = "0x6011081")]
    [Address(RVA = "0x1001310", Offset = "0xFFFD10", VA = "0x181001310")]
    public Effect DoLethalIntoxication(float delay, float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011081 token=0x6011081 RVA=0x1001310");
    }

    [Token(Token = "0x6011082")]
    [Address(RVA = "0x1001460", Offset = "0xFFFE60", VA = "0x181001460")]
    public void DoRadExposure()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011082 token=0x6011082 RVA=0x1001460");
    }

    [Token(Token = "0x6011083")]
    [Address(RVA = "0x10014F0", Offset = "0xFFFEF0", VA = "0x1810014F0")]
    public void DoStun(float maxTime, float normalizedStrength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011083 token=0x6011083 RVA=0x10014F0");
    }

    [Token(Token = "0x6011084")]
    [Address(RVA = "0x1001640", Offset = "0x1000040", VA = "0x181001640")]
    public void DoPermanentHealthBoost(float bodyPartHpPerSecond)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011084 token=0x6011084 RVA=0x1001640");
    }

    [Token(Token = "0x6011085")]
    [Address(RVA = "0x10016F0", Offset = "0x10000F0", VA = "0x1810016F0")]
    public void DoFracture(EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011085 token=0x6011085 RVA=0x10016F0");
    }

    [Token(Token = "0x6011086")]
    [Address(RVA = "0x1001800", Offset = "0x1000200", VA = "0x181001800", Slot = "125")]
    public override void AddFatigue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011086 token=0x6011086 RVA=0x1001800");
    }

    [Token(Token = "0x6011087")]
    [Address(RVA = "0x1001960", Offset = "0x1000360", VA = "0x181001960", Slot = "126")]
    public override void AddImmunityNotificationEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011087 token=0x6011087 RVA=0x1001960");
    }

    [Token(Token = "0x6011088")]
    [Address(RVA = "0x10019C0", Offset = "0x10003C0", VA = "0x1810019C0")]
    public void DoSandingScreen(float applyTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011088 token=0x6011088 RVA=0x10019C0");
    }

    [Token(Token = "0x6011089")]
    [Address(RVA = "0x1001A80", Offset = "0x1000480", VA = "0x181001A80")]
    public void DoDisorientation(float applyTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011089 token=0x6011089 RVA=0x1001A80");
    }

    [Token(Token = "0x601108A")]
    [Address(RVA = "0x1001B40", Offset = "0x1000540", VA = "0x181001B40")]
    public void DoContusion(float applyTime, float strength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601108A token=0x601108A RVA=0x1001B40");
    }

    [Token(Token = "0x601108B")]
    [Address(RVA = "0x1001C70", Offset = "0x1000670", VA = "0x181001C70")]
    public void BluntContusion(EBodyPart bodyPartType, float absorbed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601108B token=0x601108B RVA=0x1001C70");
    }

    [Token(Token = "0x601108C")]
    [Address(RVA = "0x1001DB0", Offset = "0x10007B0", VA = "0x181001DB0")]
    public void DoShootOnArmor(float damage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601108C token=0x601108C RVA=0x1001DB0");
    }

    [Token(Token = "0x601108D")]
    [Address(RVA = "0x1001E30", Offset = "0x1000830", VA = "0x181001E30")]
    public void DoWoundRelapse(float relapseValue, EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601108D token=0x601108D RVA=0x1001E30");
    }

    [Token(Token = "0x601108E")]
    [Address(RVA = "0x1002150", Offset = "0x1000B50", VA = "0x181002150")]
    public void DoBurnEyes(Vector3 position, float distanceStrength, float normalTime, float maxTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601108E token=0x601108E RVA=0x1002150");
    }

    [Token(Token = "0x601108F")]
    [Address(RVA = "0x1002550", Offset = "0x1000F50", VA = "0x181002550")]
    public void DoZombieInfection(EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601108F token=0x601108F RVA=0x1002550");
    }

    [Token(Token = "0x6011090")]
    [Address(RVA = "0x1002610", Offset = "0x1001010", VA = "0x181002610")]
    public bool TryAddTearGas([Optional] [MetadataOffset(Offset = "0x10F50A")] EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011090 token=0x6011090 RVA=0x1002610");
    }

    [Token(Token = "0x6011091")]
    [Address(RVA = "0x1002840", Offset = "0x1001240", VA = "0x181002840")]
    public bool TryAddTearGasStrong(EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011091 token=0x6011091 RVA=0x1002840");
    }

    [Token(Token = "0x6011092")]
    [Address(RVA = "0x1002970", Offset = "0x1001370", VA = "0x181002970")]
    public bool TryAddTearGasWeak(EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011092 token=0x6011092 RVA=0x1002970");
    }

    [Token(Token = "0x6011093")]
    [Address(RVA = "0x1002AA0", Offset = "0x10014A0", VA = "0x181002AA0")]
    private bool IsBlockedByInventory(EffectsSettings.TearGasSettings.TearGasBlockingItem[] templateIds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011093 token=0x6011093 RVA=0x1002AA0");
    }

    [Token(Token = "0x6011094")]
    [Address(RVA = "0x1002CD0", Offset = "0x10016D0", VA = "0x181002CD0")]
    public IHealthEffect DoMedEffect(Item item, EBodyPart bodyPart, [Optional] float? amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011094 token=0x6011094 RVA=0x1002CD0");
    }

    [Token(Token = "0x6011095")]
    [Address(RVA = "0x10036D0", Offset = "0x10020D0", VA = "0x1810036D0", Slot = "140")]
    public virtual float HandleFall(float height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011095 token=0x6011095 RVA=0x10036D0");
    }

    [Token(Token = "0x6011096")]
    [Address(RVA = "0x10039C0", Offset = "0x10023C0", VA = "0x1810039C0", Slot = "133")]
    public override Profile.HealthInfo Store([Optional] Profile.HealthInfo health)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011096 token=0x6011096 RVA=0x10039C0");
    }

    [Token(Token = "0x6011097")]
    [Address(RVA = "0x1003DD0", Offset = "0x10027D0", VA = "0x181003DD0")]
    public Profile.HealthInfo Store(TransitGlobalSettings transitSettings, [Optional] Profile.HealthInfo health)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011097 token=0x6011097 RVA=0x1003DD0");
    }

    [Token(Token = "0x6011098")]
    [Address(RVA = "0x1004600", Offset = "0x1003000", VA = "0x181004600", Slot = "132")]
    public override void ManualUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011098 token=0x6011098 RVA=0x1004600");
    }

    [Token(Token = "0x6011099")]
    [Address(RVA = "0x1004670", Offset = "0x1003070", VA = "0x181004670", Slot = "131")]
    protected override void ManualEffectUpdate(Effect effect, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011099 token=0x6011099 RVA=0x1004670");
    }

    [Token(Token = "0x601109A")]
    [Address(RVA = "0x10047E0", Offset = "0x10031E0", VA = "0x1810047E0")]
    public bool HasDestroyLimbSpeedImmunity(EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601109A token=0x601109A RVA=0x10047E0");
    }

    [Token(Token = "0x601109B")]
    [Address(RVA = "0x10048C0", Offset = "0x10032C0", VA = "0x1810048C0")]
    public void UpdateAITearGasImmunity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601109B token=0x601109B RVA=0x10048C0");
    }

    [Token(Token = "0x601109D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "142")]
    protected virtual void SendNetworkSyncPacket(SyncHealthPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601109D token=0x601109D RVA=0x6C2000");
    }

    [Token(Token = "0x601109E")]
    [Address(RVA = "0x10049B0", Offset = "0x10033B0", VA = "0x1810049B0")]
    private void NetworkSyncAddEffect(Effect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601109E token=0x601109E RVA=0x10049B0");
    }

    [Token(Token = "0x601109F")]
    [Address(RVA = "0x1004C70", Offset = "0x1003670", VA = "0x181004C70")]
    private void NetworkSyncRemoveEffect(Effect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601109F token=0x601109F RVA=0x1004C70");
    }

    [Token(Token = "0x60110A0")]
    [Address(RVA = "0x1004D00", Offset = "0x1003700", VA = "0x181004D00")]
    private void NetworkSyncEffectNextState(Effect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110A0 token=0x60110A0 RVA=0x1004D00");
    }

    [Token(Token = "0x60110A1")]
    [Address(RVA = "0x1004DD0", Offset = "0x10037D0", VA = "0x181004DD0")]
    private void NetworkSyncEffectStateTime(Effect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110A1 token=0x60110A1 RVA=0x1004DD0");
    }

    [Token(Token = "0x60110A2")]
    [Address(RVA = "0x1004EA0", Offset = "0x10038A0", VA = "0x181004EA0")]
    private void NetworkSyncEffectStrength(Effect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110A2 token=0x60110A2 RVA=0x1004EA0");
    }

    [Token(Token = "0x60110A3")]
    [Address(RVA = "0x1004F50", Offset = "0x1003950", VA = "0x181004F50")]
    private void NetworkSyncEffectMedResource(Effect effect, float resource)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110A3 token=0x60110A3 RVA=0x1004F50");
    }

    [Token(Token = "0x60110A4")]
    [Address(RVA = "0x1005010", Offset = "0x1003A10", VA = "0x181005010")]
    private void NetworkSyncEffectStimulatorBuff(
        Effect effect,
        int buffIndex,
        bool buffActivate,
        float buffValue,
        float buffDuration,
        float buffDelay
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110A4 token=0x60110A4 RVA=0x1005010");
    }

    [Token(Token = "0x60110A5")]
    [Address(RVA = "0x1005150", Offset = "0x1003B50", VA = "0x181005150")]
    private void NetworkSyncIsAlive(EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110A5 token=0x60110A5 RVA=0x1005150");
    }

    [Token(Token = "0x60110A6")]
    [Address(RVA = "0x1005200", Offset = "0x1003C00", VA = "0x181005200")]
    private void NetworkSyncBodyHealth(EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110A6 token=0x60110A6 RVA=0x1005200");
    }

    [Token(Token = "0x60110A7")]
    [Address(RVA = "0x1005370", Offset = "0x1003D70", VA = "0x181005370")]
    private void NetworkSyncEnergy([Optional] IHealthEffect source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110A7 token=0x60110A7 RVA=0x1005370");
    }

    [Token(Token = "0x60110A8")]
    [Address(RVA = "0x1005490", Offset = "0x1003E90", VA = "0x181005490")]
    private void NetworkSyncHydration([Optional] IHealthEffect source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110A8 token=0x60110A8 RVA=0x1005490");
    }

    [Token(Token = "0x60110A9")]
    [Address(RVA = "0x10055B0", Offset = "0x1003FB0", VA = "0x1810055B0")]
    private void NetworkSyncTemperature()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110A9 token=0x60110A9 RVA=0x10055B0");
    }

    [Token(Token = "0x60110AA")]
    [Address(RVA = "0x1005670", Offset = "0x1004070", VA = "0x181005670")]
    private void NetworkSyncPoison()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110AA token=0x60110AA RVA=0x1005670");
    }

    [Token(Token = "0x60110AB")]
    [Address(RVA = "0x1005730", Offset = "0x1004130", VA = "0x181005730")]
    private void NetworkSyncDamageCoeff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110AB token=0x60110AB RVA=0x1005730");
    }

    [Token(Token = "0x60110AC")]
    [Address(RVA = "0x10057E0", Offset = "0x10041E0", VA = "0x1810057E0")]
    private void NetworkSyncStaminaCoeff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110AC token=0x60110AC RVA=0x10057E0");
    }

    [Token(Token = "0x60110AD")]
    [Address(RVA = "0x1005890", Offset = "0x1004290", VA = "0x181005890")]
    public void SyncAuthoritativeStamina(float stamina)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110AD token=0x60110AD RVA=0x1005890");
    }

    [Token(Token = "0x60110AE")]
    [Address(RVA = "0x1005930", Offset = "0x1004330", VA = "0x181005930")]
    public void SyncPhysicalState(float stamina, float handsStamina, float oxygen)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110AE token=0x60110AE RVA=0x1005930");
    }

    [Token(Token = "0x60110AF")]
    [Address(RVA = "0x1005A20", Offset = "0x1004420", VA = "0x181005A20")]
    private void NetworkSyncApplyDamage(EBodyPart bodyPart, float damage, DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110AF token=0x60110AF RVA=0x1005A20");
    }

    [Token(Token = "0x60110B0")]
    [Address(RVA = "0x1005BA0", Offset = "0x10045A0", VA = "0x181005BA0")]
    private void NetworkSyncDestroyedBodyPart(EBodyPart bodyPart, EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110B0 token=0x60110B0 RVA=0x1005BA0");
    }

    [Token(Token = "0x60110B1")]
    [Address(RVA = "0x1005D20", Offset = "0x1004720", VA = "0x181005D20")]
    private void NetworkSyncHealthRates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110B1 token=0x60110B1 RVA=0x1005D20");
    }

    [Token(Token = "0x60110B2")]
    [Address(RVA = "0x1005ED0", Offset = "0x10048D0", VA = "0x181005ED0")]
    private void NetworkSyncHealerDone(Effect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110B2 token=0x60110B2 RVA=0x1005ED0");
    }

    [Token(Token = "0x60110B3")]
    [Address(RVA = "0x1005F70", Offset = "0x1004970", VA = "0x181005F70")]
    private void NetworkSyncBurnEyes(Vector3 position, float distanceStrength, float normalTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110B3 token=0x60110B3 RVA=0x1005F70");
    }

    [Token(Token = "0x60110B4")]
    [Address(RVA = "0x1006070", Offset = "0x1004A70", VA = "0x181006070")]
    public byte[] SerializeState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110B4 token=0x60110B4 RVA=0x1006070");
    }

    [Token(Token = "0x60110B5")]
    [Address(RVA = "0x1006EC0", Offset = "0x10058C0", VA = "0x181006EC0")]
    static ActiveHealthController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060110B5 token=0x60110B5 RVA=0x1006EC0");
    }
}
