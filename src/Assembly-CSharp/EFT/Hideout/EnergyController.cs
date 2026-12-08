// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x20024D7")]
public sealed class EnergyController : IUpdate, IHideoutStart
{
    [Serializable]
    [Token(Token = "0x20024D8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400CFEC")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400CFED")]
        [FieldOffset(Offset = "0x8")]
        public static Func<IGenerator, bool> _003C_003E9__14_0;

        [Token(Token = "0x400CFEE")]
        [FieldOffset(Offset = "0x10")]
        public static Func<IGenerator, bool> _003C_003E9__15_0;

        [Token(Token = "0x600E7DE")]
        [Address(RVA = "0xCE8280", Offset = "0xCE6C80", VA = "0x180CE8280")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7DE token=0x600E7DE RVA=0xCE8280");
        }

        [Token(Token = "0x600E7DF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7DF token=0x600E7DF RVA=0x6C2000");
        }

        [Token(Token = "0x600E7E0")]
        [Address(RVA = "0xCE8320", Offset = "0xCE6D20", VA = "0x180CE8320")]
        internal bool _003CAddGenerator_003Eb__14_0(IGenerator registeredGenerator)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7E0 token=0x600E7E0 RVA=0xCE8320");
        }

        [Token(Token = "0x600E7E1")]
        [Address(RVA = "0xCE8370", Offset = "0xCE6D70", VA = "0x180CE8370")]
        internal bool _003COnWorkingStateChangedHandler_003Eb__15_0(IGenerator registeredGenerator)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7E1 token=0x600E7E1 RVA=0xCE8370");
        }
    }

    [Token(Token = "0x400CFE6")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<IGenerator> _generators;

    [Token(Token = "0x400CFE7")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<bool> m_OnEnergyGenerationChanged;

    [Token(Token = "0x400CFE8")]
    [FieldOffset(Offset = "0x20")]
    private bool _switchedOn;

    [Token(Token = "0x400CFE9")]
    [FieldOffset(Offset = "0x21")]
    private bool _hasFuel;

    [Token(Token = "0x400CFEA")]
    [FieldOffset(Offset = "0x22")]
    private bool _isGenerationOn;

    [Token(Token = "0x400CFEB")]
    [FieldOffset(Offset = "0x23")]
    [CompilerGenerated]
    private bool IsInfinityGeneration__BackingField;

    [Token(Token = "0x1700217E")]
    public bool IsInfinityGeneration
    {
        [Token(Token = "0x600E7D1")]
        [Address(RVA = "0x6C37B0", Offset = "0x6C21B0", VA = "0x1806C37B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E7D1 nativeRVA=0x6C37B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInfinityGeneration__BackingField;
        }
        [Token(Token = "0x600E7D2")]
        [Address(RVA = "0x6C37C0", Offset = "0x6C21C0", VA = "0x1806C37C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600E7D2 nativeRVA=0x6C37C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInfinityGeneration__BackingField = value;
        }
    }

    [Token(Token = "0x1700217F")]
    public bool IsEnergyGenerationOn
    {
        [Token(Token = "0x600E7D3")]
        [Address(RVA = "0x6C3790", Offset = "0x6C2190", VA = "0x1806C3790")]
        get
        {
            // Reimplemented token=0x0600E7D3 nativeRVA=0x6C3790.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isGenerationOn;
        }
        [Token(Token = "0x600E7D4")]
        [Address(RVA = "0xCE7320", Offset = "0xCE5D20", VA = "0x180CE7320")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7D4 token=0x600E7D4 RVA=0xCE7320"); }
    }

    [Token(Token = "0x140002AB")]
    public event Action<bool> OnEnergyGenerationChanged
    {
        [Token(Token = "0x600E7CF")]
        [Address(RVA = "0xCE7100", Offset = "0xCE5B00", VA = "0x180CE7100")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7CF token=0x600E7CF RVA=0xCE7100"); }
        [Token(Token = "0x600E7D0")]
        [Address(RVA = "0xCE7210", Offset = "0xCE5C10", VA = "0x180CE7210")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7D0 token=0x600E7D0 RVA=0xCE7210"); }
    }

    [Token(Token = "0x600E7D5")]
    [Address(RVA = "0xCE7350", Offset = "0xCE5D50", VA = "0x180CE7350")]
    public void AddGenerator(IGenerator generator, bool switchedOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7D5 token=0x600E7D5 RVA=0xCE7350");
    }

    [Token(Token = "0x600E7D6")]
    [Address(RVA = "0xCE7640", Offset = "0xCE6040", VA = "0x180CE7640")]
    private void OnWorkingStateChangedHandler(IGenerator generator, bool isWorking)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7D6 token=0x600E7D6 RVA=0xCE7640");
    }

    [Token(Token = "0x600E7D7")]
    [Address(RVA = "0xCE7800", Offset = "0xCE6200", VA = "0x180CE7800", Slot = "5")]
    public void Start(float profileDecayTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7D7 token=0x600E7D7 RVA=0xCE7800");
    }

    [Token(Token = "0x600E7D8")]
    [Address(RVA = "0xCE7980", Offset = "0xCE6380", VA = "0x180CE7980", Slot = "4")]
    public void Update(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7D8 token=0x600E7D8 RVA=0xCE7980");
    }

    [Token(Token = "0x600E7D9")]
    [Address(RVA = "0xCE7C30", Offset = "0xCE6630", VA = "0x180CE7C30")]
    public void SetSwitchedStatus(bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7D9 token=0x600E7D9 RVA=0xCE7C30");
    }

    [Token(Token = "0x600E7DA")]
    [Address(RVA = "0xCE7E80", Offset = "0xCE6880", VA = "0x180CE7E80")]
    private void CheckEnergyGeneration(bool hasFuel, bool switchedOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7DA token=0x600E7DA RVA=0xCE7E80");
    }

    [Token(Token = "0x600E7DB")]
    [Address(RVA = "0xCE7EC0", Offset = "0xCE68C0", VA = "0x180CE7EC0")]
    public void SetInfinityGeneration(bool isInfinity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7DB token=0x600E7DB RVA=0xCE7EC0");
    }

    [Token(Token = "0x600E7DC")]
    [Address(RVA = "0xCE7F20", Offset = "0xCE6920", VA = "0x180CE7F20")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7DC token=0x600E7DC RVA=0xCE7F20");
    }

    [Token(Token = "0x600E7DD")]
    [Address(RVA = "0xCE81C0", Offset = "0xCE6BC0", VA = "0x180CE81C0")]
    public EnergyController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7DD token=0x600E7DD RVA=0xCE81C0");
    }
}
