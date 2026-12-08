// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Bsg.GameSettings;
using EFT.InputSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Newtonsoft.Json;

namespace EFT.Settings.Control;

[Token(Token = "0x20022C1")]
public sealed class ControlSettingsGroup : SettingsGroup<ControlSettingsGroup>
{
    [Token(Token = "0x20022C2")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400C7D5")]
        [FieldOffset(Offset = "0x0")]
        public static ListGameSetting<AxisGroup>.CopyItem _003C0_003E__CopyItem;

        [Token(Token = "0x400C7D6")]
        [FieldOffset(Offset = "0x8")]
        public static ListGameSetting<AxisGroup>.EqualityCheck _003C1_003E__EqualityCheck;

        [Token(Token = "0x400C7D7")]
        [FieldOffset(Offset = "0x10")]
        public static Func<List<AxisGroup>, List<AxisGroup>> _003C2_003E__AxisBindingsPreProcessor;

        [Token(Token = "0x400C7D8")]
        [FieldOffset(Offset = "0x18")]
        public static ListGameSetting<KeyGroup>.CopyItem _003C3_003E__CopyItem;

        [Token(Token = "0x400C7D9")]
        [FieldOffset(Offset = "0x20")]
        public static ListGameSetting<KeyGroup>.EqualityCheck _003C4_003E__EqualityCheck;

        [Token(Token = "0x400C7DA")]
        [FieldOffset(Offset = "0x28")]
        public static Func<List<KeyGroup>, List<KeyGroup>> _003C5_003E__KeyBindingsPreProcessor;
    }

    [Serializable]
    [Token(Token = "0x20022C3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400C7DB")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400C7DC")]
        [FieldOffset(Offset = "0x8")]
        public static Func<float, float> _003C_003E9__22_0;

        [Token(Token = "0x400C7DD")]
        [FieldOffset(Offset = "0x10")]
        public static Func<float, float> _003C_003E9__22_1;

        [Token(Token = "0x400C7DE")]
        [FieldOffset(Offset = "0x18")]
        public static Func<float, float> _003C_003E9__22_2;

        [Token(Token = "0x400C7DF")]
        [FieldOffset(Offset = "0x20")]
        public static Func<float, float> _003C_003E9__22_3;

        [Token(Token = "0x400C7E0")]
        [FieldOffset(Offset = "0x28")]
        public static Func<InputSource, bool> _003C_003E9__27_0;

        [Token(Token = "0x400C7E1")]
        [FieldOffset(Offset = "0x30")]
        public static Func<InputSource, InputSource> _003C_003E9__32_0;

        [Token(Token = "0x600DEC5")]
        [Address(RVA = "0xC55890", Offset = "0xC54290", VA = "0x180C55890")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEC5 token=0x600DEC5 RVA=0xC55890");
        }

        [Token(Token = "0x600DEC6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEC6 token=0x600DEC6 RVA=0x6C2000");
        }

        [Token(Token = "0x600DEC7")]
        [Address(RVA = "0xC55930", Offset = "0xC54330", VA = "0x180C55930")]
        internal float _003C_002Ector_003Eb__22_0(float value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEC7 token=0x600DEC7 RVA=0xC55930");
        }

        [Token(Token = "0x600DEC8")]
        [Address(RVA = "0xC55930", Offset = "0xC54330", VA = "0x180C55930")]
        internal float _003C_002Ector_003Eb__22_1(float value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEC8 token=0x600DEC8 RVA=0xC55930");
        }

        [Token(Token = "0x600DEC9")]
        [Address(RVA = "0xC55950", Offset = "0xC54350", VA = "0x180C55950")]
        internal float _003C_002Ector_003Eb__22_2(float value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEC9 token=0x600DEC9 RVA=0xC55950");
        }

        [Token(Token = "0x600DECA")]
        [Address(RVA = "0xC55970", Offset = "0xC54370", VA = "0x180C55970")]
        internal float _003C_002Ector_003Eb__22_3(float value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DECA token=0x600DECA RVA=0xC55970");
        }

        [Token(Token = "0x600DECB")]
        [Address(RVA = "0xC55990", Offset = "0xC54390", VA = "0x180C55990")]
        internal bool _003CGetKeyName_003Eb__27_0(InputSource keyVariant)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DECB token=0x600DECB RVA=0xC55990");
        }

        [Token(Token = "0x600DECC")]
        [Address(RVA = "0xC55A00", Offset = "0xC54400", VA = "0x180C55A00")]
        internal InputSource _003CCreateVirtualControl_003Eb__32_0(InputSource x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DECC token=0x600DECC RVA=0xC55A00");
        }
    }

    [Token(Token = "0x400C7C4")]
    public const float MOUSE_SENS_MIN = 0.1f;

    [Token(Token = "0x400C7C5")]
    public const float MOUSE_SENS_MAX = 5f;

    [Token(Token = "0x400C7C6")]
    public const float DOUBLE_CLICK_MIN = 0.3f;

    [Token(Token = "0x400C7C7")]
    public const float DOUBLE_CLICK_MAX = 1f;

    [Token(Token = "0x400C7C8")]
    public const float OPTIC_SENSITIVITY_MIN = 1f;

    [Token(Token = "0x400C7C9")]
    public const float OPTIC_SENSITIVITY_MAX = 5f;

    [Token(Token = "0x400C7CA")]
    [FieldOffset(Offset = "0x0")]
    public static readonly IReadOnlyList<KeyGroup> ReservedKeys;

    [Token(Token = "0x400C7CB")]
    [FieldOffset(Offset = "0x18")]
    public readonly GameSetting<bool> InvertedXAxis;

    [Token(Token = "0x400C7CC")]
    [FieldOffset(Offset = "0x20")]
    public readonly GameSetting<bool> InvertedYAxis;

    [Token(Token = "0x400C7CD")]
    [FieldOffset(Offset = "0x28")]
    public readonly GameSetting<float> MouseSensitivity;

    [Token(Token = "0x400C7CE")]
    [FieldOffset(Offset = "0x30")]
    public readonly GameSetting<float> MouseAimingSensitivity;

    [Token(Token = "0x400C7CF")]
    [FieldOffset(Offset = "0x38")]
    public readonly GameSetting<float> DoubleClickTimeout;

    [Token(Token = "0x400C7D0")]
    [FieldOffset(Offset = "0x40")]
    public readonly GameSetting<float> OpticSensitivity;

    [Token(Token = "0x400C7D1")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("axisBindings")]
    public readonly ListGameSetting<AxisGroup> UserAxisBindings;

    [Token(Token = "0x400C7D2")]
    [FieldOffset(Offset = "0x50")]
    [JsonProperty("keyBindings")]
    public readonly ListGameSetting<KeyGroup> UserKeyBindings;

    [Token(Token = "0x400C7D3")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private string SystemMessageLocale__BackingField;

    [Token(Token = "0x400C7D4")]
    [FieldOffset(Offset = "0x60")]
    private readonly List<KeyGroup> _generatedKeys;

    [Token(Token = "0x17001FD3")]
    [JsonProperty]
    public string SystemMessage
    {
        [Token(Token = "0x600DEB1")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEB1 token=0x600DEB1 RVA=0x722760"); }
    }

    [Token(Token = "0x17001FD4")]
    [JsonIgnore]
    public string SystemMessageLocale
    {
        [Token(Token = "0x600DEB2")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600DEB2 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SystemMessageLocale__BackingField;
        }
        [Token(Token = "0x600DEB3")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEB3 token=0x600DEB3 RVA=0x722760"); }
    }

    [Token(Token = "0x600DEB4")]
    [Address(RVA = "0xC52000", Offset = "0xC50A00", VA = "0x180C52000")]
    public ControlSettingsGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEB4 token=0x600DEB4 RVA=0xC52000");
    }

    [Token(Token = "0x600DEB5")]
    [Address(RVA = "0xC52E40", Offset = "0xC51840", VA = "0x180C52E40")]
    public bool MergeAxisWithDefault(List<AxisGroup> defaultBindings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEB5 token=0x600DEB5 RVA=0xC52E40");
    }

    [Token(Token = "0x600DEB6")]
    [Address(RVA = "0xC53070", Offset = "0xC51A70", VA = "0x180C53070")]
    private static AxisGroup GetAxisGroup(List<AxisGroup> axisBindings, EAxis axisName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEB6 token=0x600DEB6 RVA=0xC53070");
    }

    [Token(Token = "0x600DEB7")]
    [Address(RVA = "0xC531E0", Offset = "0xC51BE0", VA = "0x180C531E0")]
    private static List<AxisGroup> AxisBindingsPreProcessor(List<AxisGroup> axisBindings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEB7 token=0x600DEB7 RVA=0xC531E0");
    }

    [Token(Token = "0x600DEB8")]
    [Address(RVA = "0xC53450", Offset = "0xC51E50", VA = "0x180C53450")]
    [CanBeNull]
    public string GetBoundItemNames(EBoundItem boundItem, bool shortFormat = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEB8 token=0x600DEB8 RVA=0xC53450");
    }

    [Token(Token = "0x600DEB9")]
    [Address(RVA = "0xC53660", Offset = "0xC52060", VA = "0x180C53660")]
    [CanBeNull]
    public string GetKeyName(EGameKey key, bool shortFormat = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEB9 token=0x600DEB9 RVA=0xC53660");
    }

    [Token(Token = "0x600DEBA")]
    [Address(RVA = "0xC53980", Offset = "0xC52380", VA = "0x180C53980")]
    public KeyGroup[] GetAllKeyBindings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEBA token=0x600DEBA RVA=0xC53980");
    }

    [Token(Token = "0x600DEBB")]
    [Address(RVA = "0xC53DE0", Offset = "0xC527E0", VA = "0x180C53DE0")]
    public bool MergeKeysWithDefault(List<KeyGroup> defaultBindings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEBB token=0x600DEBB RVA=0xC53DE0");
    }

    [Token(Token = "0x600DEBC")]
    [Address(RVA = "0xC54260", Offset = "0xC52C60", VA = "0x180C54260")]
    private static KeyGroup GetKeyGroup(IReadOnlyList<KeyGroup> keyBindings, EGameKey keyName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEBC token=0x600DEBC RVA=0xC54260");
    }

    [Token(Token = "0x600DEBD")]
    [Address(RVA = "0xC54310", Offset = "0xC52D10", VA = "0x180C54310")]
    public void CreateMergedControl(EGameKey mergedControl, EGameKey control1, EGameKey control2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEBD token=0x600DEBD RVA=0xC54310");
    }

    [Token(Token = "0x600DEBE")]
    [Address(RVA = "0xC54720", Offset = "0xC53120", VA = "0x180C54720")]
    private void CreateVirtualControl(VirtualControlDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEBE token=0x600DEBE RVA=0xC54720");
    }

    [Token(Token = "0x600DEBF")]
    [Address(RVA = "0xC54C70", Offset = "0xC53670", VA = "0x180C54C70")]
    private void RemoveKeyFromList(EGameKey toRemove)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEBF token=0x600DEBF RVA=0xC54C70");
    }

    [Token(Token = "0x600DEC0")]
    [Address(RVA = "0xC54D70", Offset = "0xC53770", VA = "0x180C54D70")]
    private static List<KeyGroup> KeyBindingsPreProcessor(List<KeyGroup> keyBindings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEC0 token=0x600DEC0 RVA=0xC54D70");
    }

    [Token(Token = "0x600DEC1")]
    [Address(RVA = "0xC54F60", Offset = "0xC53960", VA = "0x180C54F60", Slot = "4")]
    public override ControlSettingsGroup Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEC1 token=0x600DEC1 RVA=0xC54F60");
    }

    [Token(Token = "0x600DEC2")]
    [Address(RVA = "0xC54FF0", Offset = "0xC539F0", VA = "0x180C54FF0")]
    static ControlSettingsGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEC2 token=0x600DEC2 RVA=0xC54FF0");
    }

    [Token(Token = "0x600DEC3")]
    [Address(RVA = "0xC55550", Offset = "0xC53F50", VA = "0x180C55550")]
    [CompilerGenerated]
    internal static bool _003CCreateMergedControl_003Eg__TryMergeVariants_007C31_0(
        KeyGroup group1,
        KeyGroup group2,
        (int v1, int v2) index,
        out InputSource result
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEC3 token=0x600DEC3 RVA=0xC55550");
    }

    [Token(Token = "0x600DEC4")]
    [Address(RVA = "0xC557B0", Offset = "0xC541B0", VA = "0x180C557B0")]
    [CompilerGenerated]
    internal static void _003CCreateMergedControl_003Eg__PushInputSourceValues_007C31_1(InputSource source, InputSource target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEC4 token=0x600DEC4 RVA=0xC557B0");
    }
}
