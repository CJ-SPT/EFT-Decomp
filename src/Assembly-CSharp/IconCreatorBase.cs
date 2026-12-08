// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000BE9")]
public abstract class IconCreatorBase<TItem, TIcon> : IDisposable
    where TIcon : IResourceIcon
{
    [Token(Token = "0x2000BEA")]
    protected delegate Task<Sprite> SpriteFactory(GameObject model, PreviewPivot pivot);

    [Token(Token = "0x2000BEB")]
    protected struct RenderModelResult
    {
        [Token(Token = "0x4004760")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Sprite sprite;

        [Token(Token = "0x4004761")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool zeroMipWasLoaded;
    }

    [Token(Token = "0x2000BEC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass22_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2000BED")]
        private struct _003C_003CGetItemSpriteAsync_003Eb__0_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x4004764")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4004765")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public AsyncTaskMethodBuilder<Sprite> _003C_003Et__builder;

            [Token(Token = "0x4004766")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public _003C_003Ec__DisplayClass22_0 _003C_003E4__this;

            [Token(Token = "0x4004767")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public GameObject model;

            [Token(Token = "0x4004768")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public PreviewPivot pivot;

            [Token(Token = "0x4004769")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x60054B6")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054B6 token=0x60054B6 RVA=unavailable");
            }

            [Token(Token = "0x60054B7")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054B7 token=0x60054B7 RVA=unavailable");
            }
        }

        [Token(Token = "0x4004762")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IconCreatorBase<TItem, TIcon> _003C_003E4__this;

        [Token(Token = "0x4004763")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IntVec2 size;

        [Token(Token = "0x60054B4")]
        public _003C_003Ec__DisplayClass22_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054B4 token=0x60054B4 RVA=unavailable");
        }

        [Token(Token = "0x60054B5")]
        [AsyncStateMachine(typeof(IconCreatorBase<,>._003C_003Ec__DisplayClass22_0._003C_003CGetItemSpriteAsync_003Eb__0_003Ed))]
        internal Task<Sprite> _003CGetItemSpriteAsync_003Eb__0(GameObject model, PreviewPivot pivot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054B5 token=0x60054B5 RVA=unavailable");
        }
    }

    [Token(Token = "0x2000BEE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass23_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2000BEF")]
        private struct _003C_003CFillIconWithNewSpriteAsync_003Eg__CreateIcon_007C0_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x400476C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400476D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public AsyncTaskMethodBuilder<Sprite> _003C_003Et__builder;

            [Token(Token = "0x400476E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public _003C_003Ec__DisplayClass23_0 _003C_003E4__this;

            [Token(Token = "0x400476F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public GameObject model;

            [Token(Token = "0x4004770")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public PreviewPivot pivot;

            [Token(Token = "0x4004771")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x4004772")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private object _003C_003Eu__2;

            [Token(Token = "0x4004773")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private Sprite _003Cresult_003E5__2;

            [Token(Token = "0x60054BA")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054BA token=0x60054BA RVA=unavailable");
            }

            [Token(Token = "0x60054BB")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054BB token=0x60054BB RVA=unavailable");
            }
        }

        [Token(Token = "0x400476A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IconCreatorBase<TItem, TIcon> _003C_003E4__this;

        [Token(Token = "0x400476B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IntVec2 size;

        [Token(Token = "0x60054B8")]
        public _003C_003Ec__DisplayClass23_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054B8 token=0x60054B8 RVA=unavailable");
        }

        [Token(Token = "0x60054B9")]
        [AsyncStateMachine(
            typeof(IconCreatorBase<,>._003C_003Ec__DisplayClass23_0._003C_003CFillIconWithNewSpriteAsync_003Eg__CreateIcon_007C0_003Ed)
        )]
        internal Task<Sprite> _003CFillIconWithNewSpriteAsync_003Eg__CreateIcon_007C0(GameObject model, PreviewPivot pivot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054B9 token=0x60054B9 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000BF0")]
    [CompilerGenerated]
    private struct _003CFillIconWithNewSpriteAsync_003Ed__23 : IAsyncStateMachine
    {
        [Token(Token = "0x4004774")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4004775")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4004776")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IconCreatorBase<TItem, TIcon> _003C_003E4__this;

        [Token(Token = "0x4004777")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IntVec2 size;

        [Token(Token = "0x4004778")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TIcon icon;

        [Token(Token = "0x4004779")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TItem item;

        [Token(Token = "0x400477A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool requireZeroMip;

        [Token(Token = "0x400477B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool saveToFile;

        [Token(Token = "0x400477C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<RenderModelResult> _003C_003Eu__1;

        [Token(Token = "0x400477D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x60054BC")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054BC token=0x60054BC RVA=unavailable");
        }

        [Token(Token = "0x60054BD")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054BD token=0x60054BD RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000BF1")]
    [CompilerGenerated]
    private struct _003CGetItemSpriteAsync_003Ed__22 : IAsyncStateMachine
    {
        [Token(Token = "0x400477E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400477F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<Sprite> _003C_003Et__builder;

        [Token(Token = "0x4004780")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IconCreatorBase<TItem, TIcon> _003C_003E4__this;

        [Token(Token = "0x4004781")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IntVec2 size;

        [Token(Token = "0x4004782")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TItem item;

        [Token(Token = "0x4004783")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<RenderModelResult> _003C_003Eu__1;

        [Token(Token = "0x60054BE")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054BE token=0x60054BE RVA=unavailable");
        }

        [Token(Token = "0x60054BF")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054BF token=0x60054BF RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000BF2")]
    [CompilerGenerated]
    private struct _003CInit_003Ed__19 : IAsyncStateMachine
    {
        [Token(Token = "0x4004784")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4004785")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4004786")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IconCreatorBase<TItem, TIcon> _003C_003E4__this;

        [Token(Token = "0x4004787")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private StreamReader _003Creader_003E5__2;

        [Token(Token = "0x4004788")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<string> _003C_003Eu__1;

        [Token(Token = "0x60054C0")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054C0 token=0x60054C0 RVA=unavailable");
        }

        [Token(Token = "0x60054C1")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054C1 token=0x60054C1 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000BF3")]
    [CompilerGenerated]
    private struct _003CLoadFromUserCacheAsync_003Ed__28 : IAsyncStateMachine
    {
        [Token(Token = "0x4004789")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400478A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400478B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IconCreatorBase<TItem, TIcon> _003C_003E4__this;

        [Token(Token = "0x400478C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TIcon icon;

        [Token(Token = "0x400478D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IntVec2 size;

        [Token(Token = "0x400478E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string iconPath;

        [Token(Token = "0x400478F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private Texture2D _003Ctexture_003E5__2;

        [Token(Token = "0x4004790")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private FileStream _003Creader_003E5__3;

        [Token(Token = "0x4004791")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private byte[] _003Cbuffer_003E5__4;

        [Token(Token = "0x4004792")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<int> _003C_003Eu__1;

        [Token(Token = "0x60054C2")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054C2 token=0x60054C2 RVA=unavailable");
        }

        [Token(Token = "0x60054C3")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054C3 token=0x60054C3 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000BF4")]
    [CompilerGenerated]
    private struct _003CPrepareCameraAsync_003Ed__21 : IAsyncStateMachine
    {
        [Token(Token = "0x4004793")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4004794")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4004795")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IconCreatorBase<TItem, TIcon> _003C_003E4__this;

        [Token(Token = "0x4004796")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private ResourceRequest _003CloadOperation_003E5__2;

        [Token(Token = "0x4004797")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private object _003C_003Eu__1;

        [Token(Token = "0x4004798")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x60054C4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054C4 token=0x60054C4 RVA=unavailable");
        }

        [Token(Token = "0x60054C5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054C5 token=0x60054C5 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000BF5")]
    [CompilerGenerated]
    private struct _003CSaveIconAsync_003Ed__27 : IAsyncStateMachine
    {
        [Token(Token = "0x4004799")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400479A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400479B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IconCreatorBase<TItem, TIcon> _003C_003E4__this;

        [Token(Token = "0x400479C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TIcon icon;

        [Token(Token = "0x400479D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private FileStream _003Cwriter_003E5__2;

        [Token(Token = "0x400479E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60054C6")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054C6 token=0x60054C6 RVA=unavailable");
        }

        [Token(Token = "0x60054C7")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054C7 token=0x60054C7 RVA=unavailable");
        }
    }

    [Token(Token = "0x4004755")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly Dictionary<int, TIcon> _memoryCacheIndex;

    [Token(Token = "0x4004756")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly Dictionary<int, int> _fileCacheIndex;

    [Token(Token = "0x4004757")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly string _cachePath;

    [Token(Token = "0x4004758")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly string _indexPath;

    [Token(Token = "0x4004759")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private int? _prevTextureLimit;

    [Token(Token = "0x400475A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _isIconCreating;

    [Token(Token = "0x400475B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private int _queueCount;

    [Token(Token = "0x400475C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private int _maxFileId;

    [Token(Token = "0x400475D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private IconCamera _renderCamera;

    [Token(Token = "0x400475E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _isCameraLoading;

    [Token(Token = "0x400475F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected IconCreatorGraphicsSettings _graphicsSettings;

    [Token(Token = "0x17000D0E")]
    protected abstract string Folder
    {
        [Token(Token = "0x6005497")]
        get;
    }

    [Token(Token = "0x17000D0F")]
    protected virtual string IconCameraName
    {
        [Token(Token = "0x6005498")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005498 token=0x6005498 RVA=unavailable"); }
    }

    [Token(Token = "0x17000D10")]
    protected Camera RenderCamera
    {
        [Token(Token = "0x6005499")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005499 token=0x6005499 RVA=unavailable"); }
    }

    [Token(Token = "0x600549A")]
    protected IconCreatorBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600549A token=0x600549A RVA=unavailable");
    }

    [Token(Token = "0x600549B")]
    [AsyncStateMachine(typeof(IconCreatorBase<,>._003CInit_003Ed__19))]
    public Task Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600549B token=0x600549B RVA=unavailable");
    }

    [Token(Token = "0x600549C")]
    public void ClearMemoryCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600549C token=0x600549C RVA=unavailable");
    }

    [Token(Token = "0x600549D")]
    [AsyncStateMachine(typeof(IconCreatorBase<,>._003CPrepareCameraAsync_003Ed__21))]
    private Task PrepareCameraAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600549D token=0x600549D RVA=unavailable");
    }

    [Token(Token = "0x600549E")]
    [AsyncStateMachine(typeof(IconCreatorBase<,>._003CGetItemSpriteAsync_003Ed__22))]
    public Task<Sprite> GetItemSpriteAsync(TItem item, IntVec2 size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600549E token=0x600549E RVA=unavailable");
    }

    [Token(Token = "0x600549F")]
    [AsyncStateMachine(typeof(IconCreatorBase<,>._003CFillIconWithNewSpriteAsync_003Ed__23))]
    protected Task FillIconWithNewSpriteAsync(TIcon icon, TItem item, IntVec2 size, bool saveToFile, bool requireZeroMip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600549F token=0x600549F RVA=unavailable");
    }

    [Token(Token = "0x60054A0")]
    private void SetupScene(GameObject model, in IntVec2 textureSize, PreviewPivot previewPivot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054A0 token=0x60054A0 RVA=unavailable");
    }

    [Token(Token = "0x60054A1")]
    private static Texture2D GetTexture(int width, int height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054A1 token=0x60054A1 RVA=unavailable");
    }

    [Token(Token = "0x60054A2")]
    private Sprite CaptureSpriteOfModel(GameObject model, in IntVec2 size, PreviewPivot previewPivot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054A2 token=0x60054A2 RVA=unavailable");
    }

    [Token(Token = "0x60054A3")]
    [AsyncStateMachine(typeof(IconCreatorBase<,>._003CSaveIconAsync_003Ed__27))]
    private Task SaveIconAsync(TIcon icon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054A3 token=0x60054A3 RVA=unavailable");
    }

    [Token(Token = "0x60054A4")]
    [AsyncStateMachine(typeof(IconCreatorBase<,>._003CLoadFromUserCacheAsync_003Ed__28))]
    protected Task LoadFromUserCacheAsync(TIcon icon, string iconPath, IntVec2 size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054A4 token=0x60054A4 RVA=unavailable");
    }

    [Token(Token = "0x60054A5")]
    protected bool TryGetCachedIcon(int hash, out TIcon icon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054A5 token=0x60054A5 RVA=unavailable");
    }

    [Token(Token = "0x60054A6")]
    protected bool TryGetIconPath(int hash, out string path)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054A6 token=0x60054A6 RVA=unavailable");
    }

    [Token(Token = "0x60054A7")]
    private string GetPngPath(int fileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054A7 token=0x60054A7 RVA=unavailable");
    }

    [Token(Token = "0x60054A8")]
    protected abstract Task<RenderModelResult> RenderModel(TItem item, SpriteFactory spriteFactory);

    [Token(Token = "0x60054A9")]
    protected abstract void PoseModelByPivot(GameObject model, Camera camera, float cameraAspect, PreviewPivot.IconSettings settings);

    [Token(Token = "0x60054AA")]
    protected abstract void PoseModelByBounds(GameObject model, Camera camera, in Bounds bounds);

    [Token(Token = "0x60054AB")]
    protected virtual Bounds GetBounds(GameObject model)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054AB token=0x60054AB RVA=unavailable");
    }

    [Token(Token = "0x60054AC")]
    private static void CleanIcon(TIcon icon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054AC token=0x60054AC RVA=unavailable");
    }

    [Token(Token = "0x60054AD")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054AD token=0x60054AD RVA=unavailable");
    }

    [Token(Token = "0x60054AE")]
    private static Sprite CreateSprite(Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054AE token=0x60054AE RVA=unavailable");
    }

    [Token(Token = "0x60054AF")]
    private void CheckCacheFolder()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054AF token=0x60054AF RVA=unavailable");
    }
}
