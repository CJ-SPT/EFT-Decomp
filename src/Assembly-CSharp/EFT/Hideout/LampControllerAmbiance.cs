// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Interactive;
using EFT.Utilities;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x20024B9")]
public sealed class LampControllerAmbiance : InteractiveAmbianceObject<LampControllerAmbiance.LampControllerPattern>
{
    [Serializable]
    [Token(Token = "0x20024BA")]
    public sealed class LampControllerPattern
    {
        [Token(Token = "0x400CF77")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public bool Active;

        [Token(Token = "0x400CF78")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public RandomBetweenFloats Flickering;

        [Token(Token = "0x400CF79")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [Range(0f, 100f)]
        public float FlickeringChance;

        [Token(Token = "0x600E734")]
        [Address(RVA = "0x93BD00", Offset = "0x93A700", VA = "0x18093BD00")]
        public LampControllerPattern()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E734 token=0x600E734 RVA=0x93BD00");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024BB")]
    [CompilerGenerated]
    private struct _003CPerformInteraction_003Ed__2 : IAsyncStateMachine
    {
        [Token(Token = "0x400CF7A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CF7B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400CF7C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LampControllerAmbiance _003C_003E4__this;

        [Token(Token = "0x400CF7D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ELightStatus status;

        [Token(Token = "0x400CF7E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600E735")]
        [Address(RVA = "0xCDF4C0", Offset = "0xCDDEC0", VA = "0x180CDF4C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E735 token=0x600E735 RVA=0xCDF4C0");
        }

        [Token(Token = "0x600E736")]
        [Address(RVA = "0xCDF9F0", Offset = "0xCDE3F0", VA = "0x180CDF9F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E736 token=0x600E736 RVA=0xCDF9F0");
        }
    }

    [Token(Token = "0x400CF76")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public LampController AffectedObject;

    [Token(Token = "0x600E731")]
    [Address(RVA = "0xCDF280", Offset = "0xCDDC80", VA = "0x180CDF280", Slot = "14")]
    [AsyncStateMachine(typeof(_003CPerformInteraction_003Ed__2))]
    public override Task<bool> PerformInteraction(ELightStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E731 token=0x600E731 RVA=0xCDF280");
    }

    [Token(Token = "0x600E732")]
    [Address(RVA = "0xCDF410", Offset = "0xCDDE10", VA = "0x180CDF410")]
    public LampControllerAmbiance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E732 token=0x600E732 RVA=0xCDF410");
    }

    [Token(Token = "0x600E733")]
    [Address(RVA = "0xCDF470", Offset = "0xCDDE70", VA = "0x180CDF470")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task<bool> _003C_003En__0(ELightStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E733 token=0x600E733 RVA=0xCDF470");
    }
}
