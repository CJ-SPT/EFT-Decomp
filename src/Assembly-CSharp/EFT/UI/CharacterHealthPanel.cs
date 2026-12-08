// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.Binding;
using EFT.HealthSystem;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x200370B")]
[RequireComponent(typeof(BattleUIComponentAnimation))]
public sealed class CharacterHealthPanel : UIElement
{
    [Token(Token = "0x200370C")]
    private sealed class MergedEffectIconData
    {
        [Token(Token = "0x4011A0E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EffectDescription Description;

        [Token(Token = "0x4011A0F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int StackCount;

        [Token(Token = "0x6015189")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public MergedEffectIconData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015189 token=0x6015189 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x200370D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4011A10")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4011A11")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<IHealthEffect, bool> _003C_003E9__19_0;

        [Token(Token = "0x4011A12")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<EffectDescription, bool> _003C_003E9__22_1;

        [Token(Token = "0x4011A13")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Action<MergedEffectIconData, StackedEffectIcon> _003C_003E9__22_0;

        [Token(Token = "0x4011A14")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<IHealthEffect, IEnumerable<EffectDescription>> _003C_003E9__28_0;

        [Token(Token = "0x4011A15")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<IHealthEffect, bool> _003C_003E9__30_0;

        [Token(Token = "0x601518A")]
        [Address(RVA = "0x146C830", Offset = "0x146B230", VA = "0x18146C830")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601518A token=0x601518A RVA=0x146C830");
        }

        [Token(Token = "0x601518B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601518B token=0x601518B RVA=0x6C2000");
        }

        [Token(Token = "0x601518C")]
        [Address(RVA = "0x146C8D0", Offset = "0x146B2D0", VA = "0x18146C8D0")]
        internal bool _003Cget_AnyCriticalEffects_003Eb__19_0(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601518C token=0x601518C RVA=0x146C8D0");
        }

        [Token(Token = "0x601518D")]
        [Address(RVA = "0x146C920", Offset = "0x146B320", VA = "0x18146C920")]
        internal void _003CShow_003Eb__22_0(MergedEffectIconData data, StackedEffectIcon icon)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601518D token=0x601518D RVA=0x146C920");
        }

        [Token(Token = "0x601518E")]
        [Address(RVA = "0x146CB80", Offset = "0x146B580", VA = "0x18146CB80")]
        internal bool _003CShow_003Eb__22_1(EffectDescription e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601518E token=0x601518E RVA=0x146CB80");
        }

        [Token(Token = "0x601518F")]
        [Address(RVA = "0x146CBB0", Offset = "0x146B5B0", VA = "0x18146CBB0")]
        internal IEnumerable<EffectDescription> _003CUpdateActiveEffects_003Eb__28_0(IHealthEffect x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601518F token=0x601518F RVA=0x146CBB0");
        }

        [Token(Token = "0x6015190")]
        [Address(RVA = "0x146CC00", Offset = "0x146B600", VA = "0x18146CC00")]
        internal bool _003CGetEffects_003Eb__30_0(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015190 token=0x6015190 RVA=0x146CC00");
        }
    }

    [Token(Token = "0x200370E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass28_0
    {
        [Token(Token = "0x4011A16")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EffectDescription effectDescription;

        [Token(Token = "0x6015191")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass28_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015191 token=0x6015191 RVA=0x6C2000");
        }

        [Token(Token = "0x6015192")]
        [Address(RVA = "0x146CC90", Offset = "0x146B690", VA = "0x18146CC90")]
        internal bool _003CUpdateActiveEffects_003Eb__1(EffectDescription b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015192 token=0x6015192 RVA=0x146CC90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200370F")]
    [CompilerGenerated]
    private struct _003CAnimatedShowAsync_003Ed__24 : IAsyncStateMachine
    {
        [Token(Token = "0x4011A17")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011A18")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011A19")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CharacterHealthPanel _003C_003E4__this;

        [Token(Token = "0x4011A1A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool autohide;

        [Token(Token = "0x4011A1B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015193")]
        [Address(RVA = "0x146CCE0", Offset = "0x146B6E0", VA = "0x18146CCE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015193 token=0x6015193 RVA=0x146CCE0");
        }

        [Token(Token = "0x6015194")]
        [Address(RVA = "0x146D200", Offset = "0x146BC00", VA = "0x18146D200", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015194 token=0x6015194 RVA=0x146D200");
        }
    }

    [Token(Token = "0x40119FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x4011A00")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private BodyPartImage _headImage;

    [Token(Token = "0x4011A01")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private BodyPartImage _chestImage;

    [Token(Token = "0x4011A02")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private BodyPartImage _stomachImage;

    [Token(Token = "0x4011A03")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private BodyPartImage _leftHandImage;

    [Token(Token = "0x4011A04")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private BodyPartImage _rightHandImage;

    [Token(Token = "0x4011A05")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private BodyPartImage _leftLegImage;

    [Token(Token = "0x4011A06")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private BodyPartImage _rightLegImage;

    [Token(Token = "0x4011A07")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private GameObject _effectsPanel;

    [Token(Token = "0x4011A08")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private StackedEffectIcon _effectIconTemplate;

    [Token(Token = "0x4011A09")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private BattleUIComponentAnimation _animation;

    [Token(Token = "0x4011A0A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private IHealthController _healthController;

    [Token(Token = "0x4011A0B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private BindableList<MergedEffectIconData> _bindableEffects;

    [Token(Token = "0x4011A0C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private bool _updateRequired;

    [Token(Token = "0x4011A0D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD9")]
    [CompilerGenerated]
    private bool AutoHide__BackingField;

    [Token(Token = "0x1700373F")]
    public bool AutoHide
    {
        [Token(Token = "0x6015176")]
        [Address(RVA = "0xAF52C0", Offset = "0xAF3CC0", VA = "0x180AF52C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06015176 nativeRVA=0xAF52C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AutoHide__BackingField;
        }
        [Token(Token = "0x6015177")]
        [Address(RVA = "0xAF52D0", Offset = "0xAF3CD0", VA = "0x180AF52D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06015177 nativeRVA=0xAF52D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AutoHide__BackingField = value;
        }
    }

    [Token(Token = "0x17003740")]
    public bool AnyCriticalEffects
    {
        [Token(Token = "0x6015178")]
        [Address(RVA = "0x1469C40", Offset = "0x1468640", VA = "0x181469C40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015178 token=0x6015178 RVA=0x1469C40"); }
    }

    [Token(Token = "0x6015179")]
    [Address(RVA = "0x1469DC0", Offset = "0x14687C0", VA = "0x181469DC0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015179 token=0x6015179 RVA=0x1469DC0");
    }

    [Token(Token = "0x601517A")]
    [Address(RVA = "0x1469DE0", Offset = "0x14687E0", VA = "0x181469DE0")]
    public void Show(IHealthController healthController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601517A token=0x601517A RVA=0x1469DE0");
    }

    [Token(Token = "0x601517B")]
    [Address(RVA = "0x146A880", Offset = "0x1469280", VA = "0x18146A880")]
    public void AnimatedShow(bool autohide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601517B token=0x601517B RVA=0x146A880");
    }

    [Token(Token = "0x601517C")]
    [Address(RVA = "0x146AAE0", Offset = "0x14694E0", VA = "0x18146AAE0")]
    [AsyncStateMachine(typeof(_003CAnimatedShowAsync_003Ed__24))]
    private Task AnimatedShowAsync(bool autohide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601517C token=0x601517C RVA=0x146AAE0");
    }

    [Token(Token = "0x601517D")]
    [Address(RVA = "0x146ACA0", Offset = "0x14696A0", VA = "0x18146ACA0")]
    public void AnimatedHide(float delaySeconds = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601517D token=0x601517D RVA=0x146ACA0");
    }

    [Token(Token = "0x601517E")]
    [Address(RVA = "0x146AEE0", Offset = "0x14698E0", VA = "0x18146AEE0")]
    private void SetBodyPartPolling(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601517E token=0x601517E RVA=0x146AEE0");
    }

    [Token(Token = "0x601517F")]
    [Address(RVA = "0x146B0D0", Offset = "0x1469AD0", VA = "0x18146B0D0")]
    private void CleanUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601517F token=0x601517F RVA=0x146B0D0");
    }

    [Token(Token = "0x6015180")]
    [Address(RVA = "0x146B4B0", Offset = "0x1469EB0", VA = "0x18146B4B0")]
    private void UpdateActiveEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015180 token=0x6015180 RVA=0x146B4B0");
    }

    [Token(Token = "0x6015181")]
    [Address(RVA = "0x146C190", Offset = "0x146AB90", VA = "0x18146C190")]
    private static void MergeEffectDescriptionBuffs(EffectDescription target, EffectDescription source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015181 token=0x6015181 RVA=0x146C190");
    }

    [Token(Token = "0x6015182")]
    [Address(RVA = "0x146C4A0", Offset = "0x146AEA0", VA = "0x18146C4A0")]
    private IEnumerable<IHealthEffect> GetEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015182 token=0x6015182 RVA=0x146C4A0");
    }

    [Token(Token = "0x6015183")]
    [Address(RVA = "0x146C650", Offset = "0x146B050", VA = "0x18146C650")]
    private void HealthEffectStartedHandler(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015183 token=0x6015183 RVA=0x146C650");
    }

    [Token(Token = "0x6015184")]
    [Address(RVA = "0x146C650", Offset = "0x146B050", VA = "0x18146C650")]
    private void HealthEffectUpdatedHandler(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015184 token=0x6015184 RVA=0x146C650");
    }

    [Token(Token = "0x6015185")]
    [Address(RVA = "0x146C650", Offset = "0x146B050", VA = "0x18146C650")]
    private void HealthEffectResiduedHandler(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015185 token=0x6015185 RVA=0x146C650");
    }

    [Token(Token = "0x6015186")]
    [Address(RVA = "0x146C650", Offset = "0x146B050", VA = "0x18146C650")]
    private void HealthEffectRemovedHandler(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015186 token=0x6015186 RVA=0x146C650");
    }

    [Token(Token = "0x6015187")]
    [Address(RVA = "0x146C650", Offset = "0x146B050", VA = "0x18146C650")]
    private void StimulatorBuffEventHandler(IStimulatorBuff buff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015187 token=0x6015187 RVA=0x146C650");
    }

    [Token(Token = "0x6015188")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public CharacterHealthPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015188 token=0x6015188 RVA=0xBD6320");
    }
}
