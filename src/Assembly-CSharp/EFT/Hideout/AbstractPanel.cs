// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x20025D6")]
public abstract class AbstractPanel<T> : UIElement, IAreaRelatedPanel, IUIView, IDisposable
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20025D7")]
    [CompilerGenerated]
    private struct _003CShow_003Ed__28 : IAsyncStateMachine
    {
        [Token(Token = "0x400D482")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D483")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D484")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AbstractPanel<T> _003C_003E4__this;

        [Token(Token = "0x400D485")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public RelatedData relatedData;

        [Token(Token = "0x400D486")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Stage stage;

        [Token(Token = "0x400D487")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ELevelType levelType;

        [Token(Token = "0x400D488")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AreaData areaData;

        [Token(Token = "0x400D489")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public InventoryController inventoryController;

        [Token(Token = "0x400D48A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IEftSession session;

        [Token(Token = "0x400D48B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600EE12")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE12 token=0x600EE12 RVA=unavailable");
        }

        [Token(Token = "0x600EE13")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE13 token=0x600EE13 RVA=unavailable");
        }
    }

    [Token(Token = "0x400D47B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private T Info__BackingField;

    [Token(Token = "0x400D47C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private ELevelType LevelType__BackingField;

    [Token(Token = "0x400D47D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Stage Stage__BackingField;

    [Token(Token = "0x400D47E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private RelatedData RelatedData__BackingField;

    [Token(Token = "0x400D47F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private AreaData AreaData__BackingField;

    [Token(Token = "0x400D480")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private InventoryController InventoryController__BackingField;

    [Token(Token = "0x400D481")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private IEftSession Session__BackingField;

    [Token(Token = "0x17002282")]
    protected T Info
    {
        [Token(Token = "0x600EDFF")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDFF token=0x600EDFF RVA=unavailable"); }
        [Token(Token = "0x600EE00")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE00 token=0x600EE00 RVA=unavailable"); }
    }

    [Token(Token = "0x17002283")]
    protected ELevelType LevelType
    {
        [Token(Token = "0x600EE01")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE01 token=0x600EE01 RVA=unavailable"); }
        [Token(Token = "0x600EE02")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE02 token=0x600EE02 RVA=unavailable"); }
    }

    [Token(Token = "0x17002284")]
    protected Stage Stage
    {
        [Token(Token = "0x600EE03")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE03 token=0x600EE03 RVA=unavailable"); }
        [Token(Token = "0x600EE04")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE04 token=0x600EE04 RVA=unavailable"); }
    }

    [Token(Token = "0x17002285")]
    protected RelatedData RelatedData
    {
        [Token(Token = "0x600EE05")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE05 token=0x600EE05 RVA=unavailable"); }
        [Token(Token = "0x600EE06")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE06 token=0x600EE06 RVA=unavailable"); }
    }

    [Token(Token = "0x17002286")]
    protected AreaData AreaData
    {
        [Token(Token = "0x600EE07")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE07 token=0x600EE07 RVA=unavailable"); }
        [Token(Token = "0x600EE08")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE08 token=0x600EE08 RVA=unavailable"); }
    }

    [Token(Token = "0x17002287")]
    protected InventoryController InventoryController
    {
        [Token(Token = "0x600EE09")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE09 token=0x600EE09 RVA=unavailable"); }
        [Token(Token = "0x600EE0A")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE0A token=0x600EE0A RVA=unavailable"); }
    }

    [Token(Token = "0x17002288")]
    protected IEftSession Session
    {
        [Token(Token = "0x600EE0B")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE0B token=0x600EE0B RVA=unavailable"); }
        [Token(Token = "0x600EE0C")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE0C token=0x600EE0C RVA=unavailable"); }
    }

    [Token(Token = "0x600EE0D")]
    [AsyncStateMachine(typeof(AbstractPanel<>._003CShow_003Ed__28))]
    public virtual Task Show(
        RelatedData relatedData,
        Stage stage,
        ELevelType levelType,
        AreaData areaData,
        InventoryController inventoryController,
        IEftSession session
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE0D token=0x600EE0D RVA=unavailable");
    }

    [Token(Token = "0x600EE0E")]
    public abstract Task ShowContents();

    [Token(Token = "0x600EE0F")]
    public abstract void SetInfo();

    [Token(Token = "0x600EE10")]
    protected AbstractPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE10 token=0x600EE10 RVA=unavailable");
    }

    [Token(Token = "0x600EE11")]
    [CompilerGenerated]
    private void _003CShow_003Eb__28_0(bool silent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE11 token=0x600EE11 RVA=unavailable");
    }
}
