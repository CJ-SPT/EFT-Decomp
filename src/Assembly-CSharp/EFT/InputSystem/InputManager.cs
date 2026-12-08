// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.GlobalEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.InputSystem;

[Token(Token = "0x2002341")]
public sealed class InputManager : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2002342")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400CA89")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400CA8A")]
        [FieldOffset(Offset = "0x8")]
        public static Action<InputKeyCombination, IEnumerable<InputKeyCombination>> _003C_003E9__18_2;

        [Token(Token = "0x600E10D")]
        [Address(RVA = "0xC75EA0", Offset = "0xC748A0", VA = "0x180C75EA0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E10D token=0x600E10D RVA=0xC75EA0");
        }

        [Token(Token = "0x600E10E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E10E token=0x600E10E RVA=0x6C2000");
        }

        [Token(Token = "0x600E10F")]
        [Address(RVA = "0xC75F40", Offset = "0xC74940", VA = "0x180C75F40")]
        internal void _003CInit_003Eb__18_2(InputKeyCombination current, IEnumerable<InputKeyCombination> allCombinations)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E10F token=0x600E10F RVA=0xC75F40");
        }
    }

    [Token(Token = "0x2002343")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [Token(Token = "0x400CA8B")]
        [FieldOffset(Offset = "0x10")]
        public InputKeyCombination current;

        [Token(Token = "0x600E110")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E110 token=0x600E110 RVA=0x6C2000");
        }

        [Token(Token = "0x600E111")]
        [Address(RVA = "0xC76210", Offset = "0xC74C10", VA = "0x180C76210")]
        internal bool _003CInit_003Eb__3(InputKeyCombination groupCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E111 token=0x600E111 RVA=0xC76210");
        }
    }

    [Token(Token = "0x400CA7A")]
    [FieldOffset(Offset = "0x0")]
    public static readonly EKeyPress[,] UpdateInputMatrix;

    [Token(Token = "0x400CA7B")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    public bool SuperSmooth;

    [Token(Token = "0x400CA7C")]
    [FieldOffset(Offset = "0x21")]
    [SerializeField]
    public bool DeliverInputOnUpdates;

    [Token(Token = "0x400CA7D")]
    [FieldOffset(Offset = "0x28")]
    public Action<bool> CursorVisibilityChanged;

    [Token(Token = "0x400CA7E")]
    [FieldOffset(Offset = "0x8")]
    private static GameObject _mainGameObject;

    [Token(Token = "0x400CA7F")]
    [FieldOffset(Offset = "0x30")]
    private bool _isMain;

    [Token(Token = "0x400CA80")]
    [FieldOffset(Offset = "0x10")]
    private static InputPreset _currentPreset;

    [Token(Token = "0x400CA81")]
    [FieldOffset(Offset = "0x31")]
    private bool _haveNewInput;

    [Token(Token = "0x400CA82")]
    [FieldOffset(Offset = "0x38")]
    private readonly List<ECommand> _commandsList;

    [Token(Token = "0x400CA83")]
    [FieldOffset(Offset = "0x40")]
    private readonly List<ECommand> _emptyCommandsList;

    [Token(Token = "0x400CA84")]
    [FieldOffset(Offset = "0x48")]
    private readonly float[] _axesList;

    [Token(Token = "0x400CA85")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private TranslateDelegate TranslateDelegate__BackingField;

    [Token(Token = "0x400CA86")]
    [FieldOffset(Offset = "0x58")]
    private ECursorResult _shouldLockCursor;

    [Token(Token = "0x400CA87")]
    [FieldOffset(Offset = "0x5C")]
    private bool _forceShowCursor;

    [Token(Token = "0x400CA88")]
    [FieldOffset(Offset = "0x60")]
    private Action _unsubscribeOnToggleCursor;

    [Token(Token = "0x17002006")]
    public TranslateDelegate TranslateDelegate
    {
        [Token(Token = "0x600E0FA")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E0FA nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TranslateDelegate__BackingField;
        }
        [Token(Token = "0x600E0FB")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0FB token=0x600E0FB RVA=0x7226F0"); }
    }

    [Token(Token = "0x600E0FC")]
    [Address(RVA = "0xC712A0", Offset = "0xC6FCA0", VA = "0x180C712A0")]
    public static InputManager Create(
        KeyGroup[] keyGroups,
        AxisGroup[] settingsAxisGroups,
        float doubleClickTime,
        bool deliverInputOnUpdates
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0FC token=0x600E0FC RVA=0xC712A0");
    }

    [Token(Token = "0x600E0FD")]
    [Address(RVA = "0xC71410", Offset = "0xC6FE10", VA = "0x180C71410")]
    private static InputManager Create(
        GameObject gameObject,
        KeyGroup[] keyGroups,
        AxisGroup[] settingsAxisGroups,
        float doubleClickTime,
        bool deliverInputOnUpdates
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0FD token=0x600E0FD RVA=0xC71410");
    }

    [Token(Token = "0x600E0FE")]
    [Address(RVA = "0xC714B0", Offset = "0xC6FEB0", VA = "0x180C714B0")]
    public static void UpdateBindings(KeyGroup[] keyGroups, AxisGroup[] settingsAxisGroups, float doubleClickTimeout)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0FE token=0x600E0FE RVA=0xC714B0");
    }

    [Token(Token = "0x600E0FF")]
    [Address(RVA = "0xC71540", Offset = "0xC6FF40", VA = "0x180C71540")]
    private void Init(KeyGroup[] keyGroups, AxisGroup[] settingsAxisGroups, float doubleClickTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0FF token=0x600E0FF RVA=0xC71540");
    }

    [Token(Token = "0x600E100")]
    [Address(RVA = "0xC750D0", Offset = "0xC73AD0", VA = "0x180C750D0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E100 token=0x600E100 RVA=0xC750D0");
    }

    [Token(Token = "0x600E101")]
    [Address(RVA = "0xC75440", Offset = "0xC73E40", VA = "0x180C75440")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E101 token=0x600E101 RVA=0xC75440");
    }

    [Token(Token = "0x600E102")]
    [Address(RVA = "0xC756C0", Offset = "0xC740C0", VA = "0x180C756C0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E102 token=0x600E102 RVA=0xC756C0");
    }

    [Token(Token = "0x600E103")]
    [Address(RVA = "0xC758F0", Offset = "0xC742F0", VA = "0x180C758F0")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E103 token=0x600E103 RVA=0xC758F0");
    }

    [Token(Token = "0x600E104")]
    [Address(RVA = "0xC75900", Offset = "0xC74300", VA = "0x180C75900")]
    private void OnToggleCursorEventRaised(ToggleShowInGameCursorEvent calledEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E104 token=0x600E104 RVA=0xC75900");
    }

    [Token(Token = "0x600E105")]
    [Address(RVA = "0xC75920", Offset = "0xC74320", VA = "0x180C75920")]
    private void DeliverInput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E105 token=0x600E105 RVA=0xC75920");
    }

    [Token(Token = "0x600E106")]
    [Address(RVA = "0xC759C0", Offset = "0xC743C0", VA = "0x180C759C0")]
    private void DispatchInput(List<ECommand> commandsList, float[] axesList)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E106 token=0x600E106 RVA=0xC759C0");
    }

    [Token(Token = "0x600E107")]
    [Address(RVA = "0xC75A10", Offset = "0xC74410", VA = "0x180C75A10")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E107 token=0x600E107 RVA=0xC75A10");
    }

    [Token(Token = "0x600E108")]
    [Address(RVA = "0xC75AF0", Offset = "0xC744F0", VA = "0x180C75AF0")]
    public InputManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E108 token=0x600E108 RVA=0xC75AF0");
    }

    [Token(Token = "0x600E109")]
    [Address(RVA = "0xC75D70", Offset = "0xC74770", VA = "0x180C75D70")]
    static InputManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E109 token=0x600E109 RVA=0xC75D70");
    }

    [Token(Token = "0x600E10A")]
    [Address(RVA = "0xC75E60", Offset = "0xC74860", VA = "0x180C75E60")]
    [CompilerGenerated]
    internal static void _003CInit_003Eg__PrioritizeContinuous_007C18_0(
        InputKeyCombination combination,
        IEnumerable<InputKeyCombination> allCombinations
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E10A token=0x600E10A RVA=0xC75E60");
    }

    [Token(Token = "0x600E10B")]
    [Address(RVA = "0xC75E80", Offset = "0xC74880", VA = "0x180C75E80")]
    [CompilerGenerated]
    internal static void _003CInit_003Eg__ReleaseTacticalValidation_007C18_1(
        InputKeyCombination combination,
        IEnumerable<InputKeyCombination> allCombinations
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E10B token=0x600E10B RVA=0xC75E80");
    }

    [Token(Token = "0x600E10C")]
    [Address(RVA = "0xC75900", Offset = "0xC74300", VA = "0x180C75900")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__22_0(ToggleShowInGameCursorEvent raisedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E10C token=0x600E10C RVA=0xC75900");
    }
}
