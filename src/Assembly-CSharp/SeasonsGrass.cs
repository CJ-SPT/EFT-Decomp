// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.Resources;
using EFT;
using GPUInstancer;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000C2C")]
[CreateAssetMenu(menuName = "Seasons/SeasonsGrass")]
[Obfuscation(Exclude = true)]
public sealed class SeasonsGrass : ScriptableObject
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000C2D")]
    [CompilerGenerated]
    private struct _003CLoad_003Ed__25 : IAsyncStateMachine
    {
        [Token(Token = "0x40048E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40048E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Texture2D> _003C_003Et__builder;

        [Token(Token = "0x40048E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ResourceKey resourceKey;

        [Token(Token = "0x40048E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private IEasyAssets _003Cassets_003E5__2;

        [Token(Token = "0x40048E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60055A9")]
        [Address(RVA = "0x1EEF2D0", Offset = "0x1EEDCD0", VA = "0x181EEF2D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060055A9 token=0x60055A9 RVA=0x1EEF2D0");
        }

        [Token(Token = "0x60055AA")]
        [Address(RVA = "0x1EEF800", Offset = "0x1EEE200", VA = "0x181EEF800", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060055AA token=0x60055AA RVA=0x1EEF800");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000C2E")]
    [CompilerGenerated]
    private struct _003CLoadAsync_003Ed__24 : IAsyncStateMachine
    {
        [Token(Token = "0x40048E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40048E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40048E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SeasonsGrass _003C_003E4__this;

        [Token(Token = "0x40048EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SeasonGrass seasonGrass;

        [Token(Token = "0x40048EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private Task<Texture2D> _003CbumpTask_003E5__2;

        [Token(Token = "0x40048EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private TaskAwaiter<Texture2D> _003C_003Eu__1;

        [Token(Token = "0x60055AB")]
        [Address(RVA = "0x1EEF870", Offset = "0x1EEE270", VA = "0x181EEF870", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060055AB token=0x60055AB RVA=0x1EEF870");
        }

        [Token(Token = "0x60055AC")]
        [Address(RVA = "0x1EEFEB0", Offset = "0x1EEE8B0", VA = "0x181EEFEB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060055AC token=0x60055AC RVA=0x1EEFEB0");
        }
    }

    [Token(Token = "0x40048D5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [SerializeField]
    private SeasonGrass SummerGrass;

    [Token(Token = "0x40048D6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [SerializeField]
    private SeasonGrass AutumnGrass;

    [Token(Token = "0x40048D7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private SeasonGrass AutumnLateGrass;

    [Token(Token = "0x40048D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private SeasonGrass SpringGrass;

    [Token(Token = "0x40048D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [SerializeField]
    private SeasonGrass SpringEarlyGrass;

    [Token(Token = "0x40048DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    [SerializeField]
    private SeasonGrass WinterGrass;

    [Token(Token = "0x40048DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    private bool _loaded;

    [Token(Token = "0x40048DC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x199")]
    private ESeason _season;

    [Token(Token = "0x40048DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    private Texture2D _texture;

    [Token(Token = "0x40048DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    private Texture2D _bump;

    [Token(Token = "0x40048DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    private Color _detailHealthyColor;

    [Token(Token = "0x40048E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    private Color _detailDryColor;

    [Token(Token = "0x40048E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    private Color _windWaveTintColor;

    [Token(Token = "0x17000D26")]
    private static AbstractLogger Logger
    {
        [Token(Token = "0x600559C")]
        [Address(RVA = "0x1225A30", Offset = "0x1224430", VA = "0x181225A30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600559C token=0x600559C RVA=0x1225A30"); }
    }

    [Token(Token = "0x600559D")]
    [Address(RVA = "0x1EEE7F0", Offset = "0x1EED1F0", VA = "0x181EEE7F0")]
    public void Fix(GPUInstancerDetailPrototype prototype)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600559D token=0x600559D RVA=0x1EEE7F0");
    }

    [Token(Token = "0x600559E")]
    [Address(RVA = "0x1EEECE0", Offset = "0x1EED6E0", VA = "0x181EEECE0")]
    public Task LoadSummer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600559E token=0x600559E RVA=0x1EEECE0");
    }

    [Token(Token = "0x600559F")]
    [Address(RVA = "0x1EEED00", Offset = "0x1EED700", VA = "0x181EEED00")]
    public Task LoadWinter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600559F token=0x600559F RVA=0x1EEED00");
    }

    [Token(Token = "0x60055A0")]
    [Address(RVA = "0x1EEED20", Offset = "0x1EED720", VA = "0x181EEED20")]
    public Task LoadSpring()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060055A0 token=0x60055A0 RVA=0x1EEED20");
    }

    [Token(Token = "0x60055A1")]
    [Address(RVA = "0x1EEED40", Offset = "0x1EED740", VA = "0x181EEED40")]
    public Task LoadSpringEarly()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060055A1 token=0x60055A1 RVA=0x1EEED40");
    }

    [Token(Token = "0x60055A2")]
    [Address(RVA = "0x1EEED60", Offset = "0x1EED760", VA = "0x181EEED60")]
    public Task LoadAutumn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060055A2 token=0x60055A2 RVA=0x1EEED60");
    }

    [Token(Token = "0x60055A3")]
    [Address(RVA = "0x1EEED80", Offset = "0x1EED780", VA = "0x181EEED80")]
    public Task LoadAutumnLate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060055A3 token=0x60055A3 RVA=0x1EEED80");
    }

    [Token(Token = "0x60055A4")]
    [Address(RVA = "0x1EEEDA0", Offset = "0x1EED7A0", VA = "0x181EEEDA0")]
    public void Unload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060055A4 token=0x60055A4 RVA=0x1EEEDA0");
    }

    [Token(Token = "0x60055A5")]
    [Address(RVA = "0x1EEEE60", Offset = "0x1EED860", VA = "0x181EEEE60")]
    private Task Load(in SeasonGrass seasonGrass)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060055A5 token=0x60055A5 RVA=0x1EEEE60");
    }

    [Token(Token = "0x60055A6")]
    [Address(RVA = "0x1EEEF10", Offset = "0x1EED910", VA = "0x181EEEF10")]
    [AsyncStateMachine(typeof(_003CLoadAsync_003Ed__24))]
    private Task LoadAsync(SeasonGrass seasonGrass)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060055A6 token=0x60055A6 RVA=0x1EEEF10");
    }

    [Token(Token = "0x60055A7")]
    [Address(RVA = "0x1EEF150", Offset = "0x1EEDB50", VA = "0x181EEF150")]
    [AsyncStateMachine(typeof(_003CLoad_003Ed__25))]
    [ItemCanBeNull]
    private Task<Texture2D> Load(ResourceKey resourceKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060055A7 token=0x60055A7 RVA=0x1EEF150");
    }

    [Token(Token = "0x60055A8")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public SeasonsGrass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060055A8 token=0x60055A8 RVA=0x9624C0");
    }
}
