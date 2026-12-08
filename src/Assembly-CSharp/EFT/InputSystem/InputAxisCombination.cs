// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InputSystem;

[Token(Token = "0x200231D")]
public class InputAxisCombination : InputCombination
{
    [Token(Token = "0x200231E")]
    [Flags]
    private enum EUseSide
    {
        [Token(Token = "0x400CA40")]
        None = 0,

        [Token(Token = "0x400CA41")]
        Positive = 1,

        [Token(Token = "0x400CA42")]
        Negative = 2,
    }

    [Token(Token = "0x200231F")]
    private enum EAxisState
    {
        [Token(Token = "0x400CA44")]
        JustAxis,

        [Token(Token = "0x400CA45")]
        WithKeysIdling,

        [Token(Token = "0x400CA46")]
        WithKeysPressed,
    }

    [Token(Token = "0x2002320")]
    private abstract class AxisCombinationState
    {
        [Token(Token = "0x400CA47")]
        private const float START_CALCULATION_VALUE = 1000f;

        [Token(Token = "0x400CA48")]
        [FieldOffset(Offset = "0x10")]
        public readonly InputAxisCombination AxisCombination;

        [Token(Token = "0x400CA49")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private float Value__BackingField;

        [Token(Token = "0x17001FFA")]
        public float Value
        {
            [Token(Token = "0x600E086")]
            [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600E086 nativeRVA=0x8B9A90.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Value__BackingField;
            }
            [Token(Token = "0x600E087")]
            [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0")]
            [CompilerGenerated]
            protected set
            {
                // Reimplemented token=0x0600E087 nativeRVA=0x8B9AA0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Value__BackingField = value;
            }
        }

        [Token(Token = "0x600E085")]
        public abstract void Update();

        [Token(Token = "0x600E088")]
        [Address(RVA = "0xC6CD20", Offset = "0xC6B720", VA = "0x180C6CD20", Slot = "5")]
        protected virtual EUseSide GetKeysStatus(out EKeyPress keysStatus)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E088 token=0x600E088 RVA=0xC6CD20");
        }

        [Token(Token = "0x600E089")]
        [Address(RVA = "0xC6D110", Offset = "0xC6BB10", VA = "0x180C6D110")]
        protected float CalculateCurrentValue(EUseSide side)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E089 token=0x600E089 RVA=0xC6D110");
        }

        [Token(Token = "0x600E08A")]
        [Address(RVA = "0xC6D220", Offset = "0xC6BC20", VA = "0x180C6D220")]
        private void СalculateForSingleAxisGroup(IGameKey[] axisGroup, ref float calculationValue)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E08A token=0x600E08A RVA=0xC6D220");
        }

        [Token(Token = "0x600E08B")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public AxisCombinationState(InputAxisCombination axisCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E08B token=0x600E08B RVA=0x700780");
        }
    }

    [Token(Token = "0x2002321")]
    private class JustAxisState : AxisCombinationState
    {
        [Token(Token = "0x600E08C")]
        [Address(RVA = "0xC6D370", Offset = "0xC6BD70", VA = "0x180C6D370", Slot = "4")]
        public override void Update()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E08C token=0x600E08C RVA=0xC6D370");
        }

        [Token(Token = "0x600E08D")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public JustAxisState(InputAxisCombination axisCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E08D token=0x600E08D RVA=0x700780");
        }
    }

    [Token(Token = "0x2002322")]
    private abstract class AxisWithKeysState : AxisCombinationState
    {
        [Token(Token = "0x600E08E")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public AxisWithKeysState(InputAxisCombination axisCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E08E token=0x600E08E RVA=0x700780");
        }

        [Token(Token = "0x600E08F")]
        [Address(RVA = "0xC6D3D0", Offset = "0xC6BDD0", VA = "0x180C6D3D0", Slot = "5")]
        protected override EUseSide GetKeysStatus(out EKeyPress keysStatus)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E08F token=0x600E08F RVA=0xC6D3D0");
        }

        [Token(Token = "0x600E090")]
        [Address(RVA = "0xC6D780", Offset = "0xC6C180", VA = "0x180C6D780")]
        protected void HandleKeys(EUseSide useSide)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E090 token=0x600E090 RVA=0xC6D780");
        }

        [Token(Token = "0x600E091")]
        [Address(RVA = "0xC6DA30", Offset = "0xC6C430", VA = "0x180C6DA30")]
        protected void UnhandleKeys()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E091 token=0x600E091 RVA=0xC6DA30");
        }
    }

    [Token(Token = "0x2002323")]
    private class IdlingState : AxisWithKeysState
    {
        [Token(Token = "0x600E092")]
        [Address(RVA = "0xC6DCD0", Offset = "0xC6C6D0", VA = "0x180C6DCD0", Slot = "4")]
        public override void Update()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E092 token=0x600E092 RVA=0xC6DCD0");
        }

        [Token(Token = "0x600E093")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public IdlingState(InputAxisCombination axisCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E093 token=0x600E093 RVA=0x700780");
        }
    }

    [Token(Token = "0x2002324")]
    private class KeysPressedState : AxisWithKeysState
    {
        [Token(Token = "0x600E094")]
        [Address(RVA = "0xC6DD50", Offset = "0xC6C750", VA = "0x180C6DD50", Slot = "4")]
        public override void Update()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E094 token=0x600E094 RVA=0xC6DD50");
        }

        [Token(Token = "0x600E095")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public KeysPressedState(InputAxisCombination axisCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E095 token=0x600E095 RVA=0x700780");
        }
    }

    [Token(Token = "0x400CA36")]
    [FieldOffset(Offset = "0x20")]
    private readonly AxisCombinationState[] _states;

    [Token(Token = "0x400CA37")]
    [FieldOffset(Offset = "0x28")]
    private AxisCombinationState _state;

    [Token(Token = "0x400CA38")]
    [FieldOffset(Offset = "0x30")]
    public readonly EAxis GameAxis;

    [Token(Token = "0x400CA39")]
    [FieldOffset(Offset = "0x34")]
    public readonly int IntAxis;

    [Token(Token = "0x400CA3A")]
    [FieldOffset(Offset = "0x38")]
    public readonly EGameKey Modificator;

    [Token(Token = "0x400CA3B")]
    [FieldOffset(Offset = "0x40")]
    private IGameKey[] modificatorKeys;

    [Token(Token = "0x400CA3C")]
    [FieldOffset(Offset = "0x48")]
    private IGameKey[] commonKeys;

    [Token(Token = "0x400CA3D")]
    [FieldOffset(Offset = "0x50")]
    private int positiveIndex;

    [Token(Token = "0x400CA3E")]
    [FieldOffset(Offset = "0x58")]
    private KeyValuePair<EUseSide, IGameKey[]>[] axises;

    [Token(Token = "0x600E07C")]
    [Address(RVA = "0xC6C0E0", Offset = "0xC6AAE0", VA = "0x180C6C0E0")]
    private void ChangeState(EAxisState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E07C token=0x600E07C RVA=0xC6C0E0");
    }

    [Token(Token = "0x600E07D")]
    [Address(RVA = "0xC6C170", Offset = "0xC6AB70", VA = "0x180C6C170")]
    public void UpdateInput(IGameKey[] positiveAxis, IGameKey[] negativeAxis, List<IGameKey> keys, List<IGameKey> modificator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E07D token=0x600E07D RVA=0xC6C170");
    }

    [Token(Token = "0x600E07E")]
    [Address(RVA = "0xC6C500", Offset = "0xC6AF00", VA = "0x180C6C500", Slot = "4")]
    public override int GetInputCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E07E token=0x600E07E RVA=0xC6C500");
    }

    [Token(Token = "0x600E07F")]
    [Address(RVA = "0xC6C530", Offset = "0xC6AF30", VA = "0x180C6C530", Slot = "5")]
    public override ECommand UpdateCommand(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E07F token=0x600E07F RVA=0xC6C530");
    }

    [Token(Token = "0x600E080")]
    [Address(RVA = "0xC6C560", Offset = "0xC6AF60", VA = "0x180C6C560", Slot = "6")]
    public override bool IsLowerPriority(InputCombination combination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E080 token=0x600E080 RVA=0xC6C560");
    }

    [Token(Token = "0x600E081")]
    [Address(RVA = "0xC6C650", Offset = "0xC6B050", VA = "0x180C6C650")]
    public float GetValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E081 token=0x600E081 RVA=0xC6C650");
    }

    [Token(Token = "0x600E082")]
    [Address(RVA = "0xC6C670", Offset = "0xC6B070", VA = "0x180C6C670")]
    public InputAxisCombination Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E082 token=0x600E082 RVA=0xC6C670");
    }

    [Token(Token = "0x600E083")]
    [Address(RVA = "0xC6C6E0", Offset = "0xC6B0E0", VA = "0x180C6C6E0")]
    public InputAxisCombination(EAxis gameAxis)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E083 token=0x600E083 RVA=0xC6C6E0");
    }

    [Token(Token = "0x600E084")]
    [Address(RVA = "0xC6CCF0", Offset = "0xC6B6F0", VA = "0x180C6CCF0")]
    public InputAxisCombination(EAxis gameAxis, EGameKey modificator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E084 token=0x600E084 RVA=0xC6CCF0");
    }
}
