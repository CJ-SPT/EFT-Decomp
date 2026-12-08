// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.Volumes;

[Token(Token = "0x2000250")]
internal sealed class VolumePropertyState : IDisposable
{
    [Token(Token = "0x2000251")]
    public delegate void Resolver<T>(VolumePropertyState state, ref T value);

    [Token(Token = "0x2000252")]
    private interface IBinding
    {
        [Token(Token = "0x6001032")]
        void SetEnabled(bool enabled);

        [Token(Token = "0x6001033")]
        void Bind(RenderStack stack);

        [Token(Token = "0x6001034")]
        void Refresh(RenderStack stack);

        [Token(Token = "0x6001035")]
        void Stage();

        [Token(Token = "0x6001036")]
        void Evaluate(VolumePropertyState state);

        [Token(Token = "0x6001037")]
        void Apply();

        [Token(Token = "0x6001038")]
        void Dispose();
    }

    [Token(Token = "0x2000253")]
    private sealed class Binding<T> : IBinding
        where T : struct, IEquatable<T>
    {
        [Token(Token = "0x4000FE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly VolumePropertyState _owner;

        [Token(Token = "0x4000FE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly Resolver<T> _resolve;

        [Token(Token = "0x4000FE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly Action<RenderStack, List<VolumeValue<T>>> _collect;

        [Token(Token = "0x4000FE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly Func<RenderStack, VolumeValue<T>> _select;

        [Token(Token = "0x4000FEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly List<VolumeValue<T>> _values;

        [Token(Token = "0x4000FEB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private VolumeValue<T>[] _entries;

        [Token(Token = "0x6001039")]
        public Binding(
            VolumePropertyState owner,
            Resolver<T> resolve,
            [Optional] Action<RenderStack, List<VolumeValue<T>>> collect,
            [Optional] Func<RenderStack, VolumeValue<T>> select
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001039 token=0x6001039 RVA=unavailable");
        }

        [Token(Token = "0x600103A")]
        private void RenderStackStructure_002EVolumes_002EVolumePropertyState_002EIBinding_002ESetEnabled(bool enabled)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600103A token=0x600103A RVA=unavailable");
        }

        [Token(Token = "0x600103B")]
        public void SetSource(VolumeValue<T> value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600103B token=0x600103B RVA=unavailable");
        }

        [Token(Token = "0x600103C")]
        private void RenderStackStructure_002EVolumes_002EVolumePropertyState_002EIBinding_002EBind(RenderStack stack)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600103C token=0x600103C RVA=unavailable");
        }

        [Token(Token = "0x600103D")]
        private void RenderStackStructure_002EVolumes_002EVolumePropertyState_002EIBinding_002ERefresh(RenderStack stack)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600103D token=0x600103D RVA=unavailable");
        }

        [Token(Token = "0x600103E")]
        private void RenderStackStructure_002EVolumes_002EVolumePropertyState_002EIBinding_002EStage()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600103E token=0x600103E RVA=unavailable");
        }

        [Token(Token = "0x600103F")]
        private void RenderStackStructure_002EVolumes_002EVolumePropertyState_002EIBinding_002EEvaluate(VolumePropertyState state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600103F token=0x600103F RVA=unavailable");
        }

        [Token(Token = "0x6001040")]
        private void RenderStackStructure_002EVolumes_002EVolumePropertyState_002EIBinding_002EApply()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001040 token=0x6001040 RVA=unavailable");
        }

        [Token(Token = "0x6001041")]
        private void RenderStackStructure_002EVolumes_002EVolumePropertyState_002EIBinding_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001041 token=0x6001041 RVA=unavailable");
        }

        [Token(Token = "0x6001042")]
        private void BindValues()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001042 token=0x6001042 RVA=unavailable");
        }

        [Token(Token = "0x6001043")]
        private void Unbind(VolumeValue<T> value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001043 token=0x6001043 RVA=unavailable");
        }
    }

    [Token(Token = "0x4000FDD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly VolumeParameter.State[] _parameters;

    [Token(Token = "0x4000FDE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly List<IBinding> _bindings;

    [Token(Token = "0x4000FDF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly bool _applyWithoutOverrides;

    [Token(Token = "0x4000FE0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private RenderStack _stack;

    [Token(Token = "0x4000FE1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private uint _mask;

    [Token(Token = "0x4000FE2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    private uint _appliedMask;

    [Token(Token = "0x4000FE3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private bool _baselineDirty;

    [Token(Token = "0x4000FE4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x39")]
    private bool _applyBaseline;

    [Token(Token = "0x4000FE5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3A")]
    private bool _enabled;

    [Token(Token = "0x1700067E")]
    public VolumeParameter.State this[VolumeParameter parameter]
    {
        [Token(Token = "0x600101B")]
        [Address(RVA = "0x4B512D0", Offset = "0x4B4FCD0", VA = "0x184B512D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600101B token=0x600101B RVA=0x4B512D0"); }
    }

    [Token(Token = "0x1700067F")]
    public bool Enabled
    {
        [Token(Token = "0x600101C")]
        [Address(RVA = "0x1AAF410", Offset = "0x1AADE10", VA = "0x181AAF410")]
        get
        {
            // Reimplemented token=0x0600101C nativeRVA=0x1AAF410.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
        [Token(Token = "0x600101D")]
        [Address(RVA = "0x4B51310", Offset = "0x4B4FD10", VA = "0x184B51310")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600101D token=0x600101D RVA=0x4B51310"); }
    }

    [Token(Token = "0x600101E")]
    [Address(RVA = "0x4B51550", Offset = "0x4B4FF50", VA = "0x184B51550")]
    public VolumePropertyState(RenderStackVolumeProperty property, bool applyWithoutOverrides = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600101E token=0x600101E RVA=0x4B51550");
    }

    [Token(Token = "0x600101F")]
    public void Add<T>(VolumeValue<T> value, Resolver<T> resolve)
        where T : struct, IEquatable<T>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600101F token=0x600101F RVA=unavailable");
    }

    [Token(Token = "0x6001020")]
    public void Add<T>(Resolver<T> resolve, Action<RenderStack, List<VolumeValue<T>>> collect)
        where T : struct, IEquatable<T>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001020 token=0x6001020 RVA=unavailable");
    }

    [Token(Token = "0x6001021")]
    public void Add<T>(Func<RenderStack, VolumeValue<T>> select, Resolver<T> resolve)
        where T : struct, IEquatable<T>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001021 token=0x6001021 RVA=unavailable");
    }

    [Token(Token = "0x6001022")]
    public T Resolve<T>(VolumeParameter<T> parameter, T baseline)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001022 token=0x6001022 RVA=unavailable");
    }

    [Token(Token = "0x6001023")]
    [Address(RVA = "0x4B517F0", Offset = "0x4B501F0", VA = "0x184B517F0")]
    public bool IsActive(VolumeParameter parameter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001023 token=0x6001023 RVA=0x4B517F0");
    }

    [Token(Token = "0x6001024")]
    [Address(RVA = "0x4B51830", Offset = "0x4B50230", VA = "0x184B51830")]
    public float Scale(VolumeParameter parameter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001024 token=0x6001024 RVA=0x4B51830");
    }

    [Token(Token = "0x6001025")]
    [Address(RVA = "0x4B51880", Offset = "0x4B50280", VA = "0x184B51880")]
    public void Bind(RenderStack renderStack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001025 token=0x6001025 RVA=0x4B51880");
    }

    [Token(Token = "0x6001026")]
    [Address(RVA = "0x4B51B00", Offset = "0x4B50500", VA = "0x184B51B00")]
    public bool BaselineChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001026 token=0x6001026 RVA=0x4B51B00");
    }

    [Token(Token = "0x6001027")]
    [Address(RVA = "0x4B51D20", Offset = "0x4B50720", VA = "0x184B51D20")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001027 token=0x6001027 RVA=0x4B51D20");
    }

    [Token(Token = "0x6001028")]
    [Address(RVA = "0x4B51D90", Offset = "0x4B50790", VA = "0x184B51D90")]
    public void Blend(RenderStackVolumeProperty property, uint setMask, uint addMask, float opacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001028 token=0x6001028 RVA=0x4B51D90");
    }

    [Token(Token = "0x6001029")]
    [Address(RVA = "0x4B51EE0", Offset = "0x4B508E0", VA = "0x184B51EE0")]
    public void Stage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001029 token=0x6001029 RVA=0x4B51EE0");
    }

    [Token(Token = "0x600102A")]
    [Address(RVA = "0x4B520D0", Offset = "0x4B50AD0", VA = "0x184B520D0")]
    public void Evaluate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600102A token=0x600102A RVA=0x4B520D0");
    }

    [Token(Token = "0x600102B")]
    [Address(RVA = "0x4B522F0", Offset = "0x4B50CF0", VA = "0x184B522F0")]
    public void Apply()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600102B token=0x600102B RVA=0x4B522F0");
    }

    [Token(Token = "0x600102C")]
    [Address(RVA = "0x4B52530", Offset = "0x4B50F30", VA = "0x184B52530", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600102C token=0x600102C RVA=0x4B52530");
    }

    [Token(Token = "0x600102D")]
    [Address(RVA = "0x2300BD0", Offset = "0x22FF5D0", VA = "0x182300BD0")]
    private void OnBaselineChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600102D token=0x600102D RVA=0x2300BD0");
    }
}
