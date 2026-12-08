// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Customization;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20017FE")]
public static class CustomizationLoadOperation
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20017FF")]
    [CompilerGenerated]
    private struct _003CCreateCustomizationSolver_003Ed__2 : IAsyncStateMachine
    {
        [Token(Token = "0x400906F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4009070")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4009071")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IBackendSession session;

        [Token(Token = "0x4009072")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<Dictionary<MongoID, BaseCustomizationItem>> _003C_003Eu__1;

        [Token(Token = "0x60099EB")]
        [Address(RVA = "0x2538900", Offset = "0x2537300", VA = "0x182538900", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099EB token=0x60099EB RVA=0x2538900");
        }

        [Token(Token = "0x60099EC")]
        [Address(RVA = "0x2538BE0", Offset = "0x25375E0", VA = "0x182538BE0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099EC token=0x60099EC RVA=0x2538BE0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001800")]
    [CompilerGenerated]
    private struct _003CLoadCustomization_003Ed__0 : IAsyncStateMachine
    {
        [Token(Token = "0x4009073")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4009074")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4009075")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IClientSession session;

        [Token(Token = "0x4009076")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap1;

        [Token(Token = "0x4009077")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x4009078")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<AvailableCustomizationsResponse> _003C_003Eu__2;

        [Token(Token = "0x60099ED")]
        [Address(RVA = "0x2538C40", Offset = "0x2537640", VA = "0x182538C40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099ED token=0x60099ED RVA=0x2538C40");
        }

        [Token(Token = "0x60099EE")]
        [Address(RVA = "0x2539470", Offset = "0x2537E70", VA = "0x182539470", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099EE token=0x60099EE RVA=0x2539470");
        }
    }

    [Token(Token = "0x60099E7")]
    [Address(RVA = "0x25382F0", Offset = "0x2536CF0", VA = "0x1825382F0")]
    [AsyncStateMachine(typeof(_003CLoadCustomization_003Ed__0))]
    public static Task LoadCustomization(this IClientSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099E7 token=0x60099E7 RVA=0x25382F0");
    }

    [Token(Token = "0x60099E8")]
    [Address(RVA = "0x25384A0", Offset = "0x2536EA0", VA = "0x1825384A0")]
    public static void LoadCustomization(
        Dictionary<MongoID, BaseCustomizationItem> customizationTemplates,
        AvailableCustomizationsResponse availableSuites
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099E8 token=0x60099E8 RVA=0x25384A0");
    }

    [Token(Token = "0x60099E9")]
    [Address(RVA = "0x2538620", Offset = "0x2537020", VA = "0x182538620")]
    [AsyncStateMachine(typeof(_003CCreateCustomizationSolver_003Ed__2))]
    private static Task CreateCustomizationSolver(IBackendSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099E9 token=0x60099E9 RVA=0x2538620");
    }

    [Token(Token = "0x60099EA")]
    [Address(RVA = "0x25387D0", Offset = "0x25371D0", VA = "0x1825387D0")]
    public static void SetCustomizations(Dictionary<MongoID, BaseCustomizationItem> customizationTemplates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099EA token=0x60099EA RVA=0x25387D0");
    }
}
