// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x2002550")]
public sealed class ImprovementPanel : AbstractPanel<bool>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002551")]
    [CompilerGenerated]
    private struct _003CShowContents_003Ed__4 : IAsyncStateMachine
    {
        [Token(Token = "0x400D219")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D21A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D21B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ImprovementPanel _003C_003E4__this;

        [Token(Token = "0x400D21C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600EA2C")]
        [Address(RVA = "0xD222F0", Offset = "0xD20CF0", VA = "0x180D222F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA2C token=0x600EA2C RVA=0xD222F0");
        }

        [Token(Token = "0x600EA2D")]
        [Address(RVA = "0xD227D0", Offset = "0xD211D0", VA = "0x180D227D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA2D token=0x600EA2D RVA=0xD227D0");
        }
    }

    [Token(Token = "0x400D215")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private ImprovementView _improvementViewTemplate;

    [Token(Token = "0x400D216")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private RectTransform _container;

    [Token(Token = "0x400D217")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private Dictionary<BaseHideoutScheme, IProduceView> _views;

    [Token(Token = "0x400D218")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private AsyncViewList<ProductionScheme, ProduceView> _viewList;

    [Token(Token = "0x600EA26")]
    [Address(RVA = "0xD22040", Offset = "0xD20A40", VA = "0x180D22040", Slot = "21")]
    [AsyncStateMachine(typeof(_003CShowContents_003Ed__4))]
    public override Task ShowContents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA26 token=0x600EA26 RVA=0xD22040");
    }

    [Token(Token = "0x600EA27")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    public override void SetInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA27 token=0x600EA27 RVA=0x6C2000");
    }

    [Token(Token = "0x600EA28")]
    [Address(RVA = "0xD221F0", Offset = "0xD20BF0", VA = "0x180D221F0")]
    public ImprovementPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA28 token=0x600EA28 RVA=0xD221F0");
    }

    [Token(Token = "0x600EA29")]
    [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
    [CompilerGenerated]
    private ImprovementView _003CShowContents_003Eb__4_0(Improvement arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA29 token=0x600EA29 RVA=0x702D50");
    }

    [Token(Token = "0x600EA2A")]
    [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
    [CompilerGenerated]
    private Transform _003CShowContents_003Eb__4_1(Improvement arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA2A token=0x600EA2A RVA=0x702D20");
    }

    [Token(Token = "0x600EA2B")]
    [Address(RVA = "0xD22230", Offset = "0xD20C30", VA = "0x180D22230")]
    [CompilerGenerated]
    private void _003CShowContents_003Eb__4_2(Improvement improvement, ImprovementView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA2B token=0x600EA2B RVA=0xD22230");
    }
}
