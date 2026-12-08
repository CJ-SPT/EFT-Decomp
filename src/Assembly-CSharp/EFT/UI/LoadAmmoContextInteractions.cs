// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20038BB")]
public abstract class LoadAmmoContextInteractions : ContextInteractions<LoadAmmoContextInteractions.EInteraction>
{
    [Token(Token = "0x20038BC")]
    public enum EInteraction
    {
        [Token(Token = "0x4012406")]
        NoCompatibleAmmo,
    }

    [Token(Token = "0x20038BD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass4_0
    {
        [Token(Token = "0x4012407")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string ammoType;

        [Token(Token = "0x4012408")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public LoadAmmoContextInteractions _003C_003E4__this;

        [Token(Token = "0x6015B84")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B84 token=0x6015B84 RVA=0x6C2000");
        }

        [Token(Token = "0x6015B85")]
        [Address(RVA = "0x153B740", Offset = "0x153A140", VA = "0x18153B740")]
        internal void _003C_002Ector_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B85 token=0x6015B85 RVA=0x153B740");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20038BE")]
    [CompilerGenerated]
    private struct _003CLoadAmmo_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x4012409")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401240A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401240B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LoadAmmoContextInteractions _003C_003E4__this;

        [Token(Token = "0x401240C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string ammoTemplateId;

        [Token(Token = "0x401240D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015B86")]
        [Address(RVA = "0x153B800", Offset = "0x153A200", VA = "0x18153B800", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B86 token=0x6015B86 RVA=0x153B800");
        }

        [Token(Token = "0x6015B87")]
        [Address(RVA = "0x153BB40", Offset = "0x153A540", VA = "0x18153BB40", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B87 token=0x6015B87 RVA=0x153BB40");
        }
    }

    [Token(Token = "0x4012404")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly bool _hasCompatibleAmmo;

    [Token(Token = "0x1700386A")]
    public override bool HasIcons
    {
        [Token(Token = "0x6015B7C")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "8")]
        get
        {
            // Reimplemented token=0x06015B7C nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6015B7D")]
    [Address(RVA = "0x153AB30", Offset = "0x1539530", VA = "0x18153AB30")]
    protected LoadAmmoContextInteractions(Dictionary<string, int> compatibleAmmo, ItemUiContext uiContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B7D token=0x6015B7D RVA=0x153AB30");
    }

    [Token(Token = "0x6015B7E")]
    protected abstract Task Load(string ammoTemplateId);

    [Token(Token = "0x6015B7F")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "18")]
    protected virtual bool ShouldRedraw(string ammoTemplateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B7F token=0x6015B7F RVA=0x746A10");
    }

    [Token(Token = "0x6015B80")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    protected override void ExecuteInteractionInternal(EInteraction interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B80 token=0x6015B80 RVA=0x6C2000");
    }

    [Token(Token = "0x6015B81")]
    [Address(RVA = "0x153B470", Offset = "0x1539E70", VA = "0x18153B470", Slot = "11")]
    public override bool IsActive(EInteraction button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B81 token=0x6015B81 RVA=0x153B470");
    }

    [Token(Token = "0x6015B82")]
    [Address(RVA = "0x153B480", Offset = "0x1539E80", VA = "0x18153B480", Slot = "12")]
    public override IResult IsInteractive(EInteraction button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B82 token=0x6015B82 RVA=0x153B480");
    }

    [Token(Token = "0x6015B83")]
    [Address(RVA = "0x153B540", Offset = "0x1539F40", VA = "0x18153B540")]
    [AsyncStateMachine(typeof(_003CLoadAmmo_003Ed__10))]
    private Task LoadAmmo(string ammoTemplateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B83 token=0x6015B83 RVA=0x153B540");
    }
}
