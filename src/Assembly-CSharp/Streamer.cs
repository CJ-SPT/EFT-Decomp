// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.SceneManagement;

[Token(Token = "0x2000EE8")]
public class Streamer : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000EE9")]
    public class Scene
    {
        [Token(Token = "0x4005C8A")]
        [FieldOffset(Offset = "0x10")]
        public string Name;

        [Token(Token = "0x4005C8B")]
        [FieldOffset(Offset = "0x18")]
        public string Path;

        [Token(Token = "0x4005C8C")]
        [FieldOffset(Offset = "0x20")]
        public Chunk[] Chunks;

        [Token(Token = "0x4005C8D")]
        public const float DefaultDistance = 150f;

        [Token(Token = "0x4005C8E")]
        [FieldOffset(Offset = "0x28")]
        public float Distance;

        [Token(Token = "0x4005C8F")]
        [FieldOffset(Offset = "0x30")]
        public GameObject[] LODs;

        [Token(Token = "0x4005C90")]
        [FieldOffset(Offset = "0x38")]
        [HideInInspector]
        public Bounds Bounds;

        [Token(Token = "0x4005C91")]
        [FieldOffset(Offset = "0x50")]
        [HideInInspector]
        public LoadingState State;

        [Token(Token = "0x4005C92")]
        [FieldOffset(Offset = "0x58")]
        [HideInInspector]
        public GameObject[] LODsInstances;

        [Token(Token = "0x4005C93")]
        [FieldOffset(Offset = "0x60")]
        [CompilerGenerated]
        private Vector2 Distances__BackingField;

        [Token(Token = "0x17000FAF")]
        public Vector2 Distances
        {
            [Token(Token = "0x6006578")]
            [Address(RVA = "0xE17240", Offset = "0xE15C40", VA = "0x180E17240")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006578 token=0x6006578 RVA=0xE17240"); }
            [Token(Token = "0x6006579")]
            [Address(RVA = "0xEE4000", Offset = "0xEE2A00", VA = "0x180EE4000")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006579 token=0x6006579 RVA=0xEE4000"); }
        }

        [Token(Token = "0x600657A")]
        [Address(RVA = "0x20920E0", Offset = "0x2090AE0", VA = "0x1820920E0")]
        public Scene()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600657A token=0x600657A RVA=0x20920E0");
        }

        [Token(Token = "0x600657B")]
        [Address(RVA = "0x20920F0", Offset = "0x2090AF0", VA = "0x1820920F0")]
        public Scene(UnityEngine.SceneManagement.Scene scene, Bounds bounds, float distance)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600657B token=0x600657B RVA=0x20920F0");
        }
    }

    [Serializable]
    [Token(Token = "0x2000EEA")]
    public class Chunk
    {
        [Token(Token = "0x4005C94")]
        [FieldOffset(Offset = "0x10")]
        public string Name;

        [Token(Token = "0x4005C95")]
        [FieldOffset(Offset = "0x18")]
        public string Path;

        [Token(Token = "0x4005C96")]
        [FieldOffset(Offset = "0x20")]
        [HideInInspector]
        public LoadingState State;

        [Token(Token = "0x600657C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Chunk()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600657C token=0x600657C RVA=0x6C2000");
        }

        [Token(Token = "0x600657D")]
        [Address(RVA = "0x2092220", Offset = "0x2090C20", VA = "0x182092220")]
        public Chunk(UnityEngine.SceneManagement.Scene scene)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600657D token=0x600657D RVA=0x2092220");
        }
    }

    [Token(Token = "0x2000EEB")]
    public enum LoadingState
    {
        [Token(Token = "0x4005C98")]
        Loading,

        [Token(Token = "0x4005C99")]
        Loaded,

        [Token(Token = "0x4005C9A")]
        NotLoaded,
    }

    [Serializable]
    [Token(Token = "0x2000EEC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4005C9B")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4005C9C")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Chunk, AsyncOperation> _003C_003E9__9_0;

        [Token(Token = "0x4005C9D")]
        [FieldOffset(Offset = "0x10")]
        public static Func<AsyncOperation, bool> _003C_003E9__9_1;

        [Token(Token = "0x600657E")]
        [Address(RVA = "0x2092310", Offset = "0x2090D10", VA = "0x182092310")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600657E token=0x600657E RVA=0x2092310");
        }

        [Token(Token = "0x600657F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600657F token=0x600657F RVA=0x6C2000");
        }

        [Token(Token = "0x6006580")]
        [Address(RVA = "0x20923B0", Offset = "0x2090DB0", VA = "0x1820923B0")]
        internal AsyncOperation _003CUnload_003Eb__9_0(Chunk chunk)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006580 token=0x6006580 RVA=0x20923B0");
        }

        [Token(Token = "0x6006581")]
        [Address(RVA = "0x2092410", Offset = "0x2090E10", VA = "0x182092410")]
        internal bool _003CUnload_003Eb__9_1(AsyncOperation operation)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006581 token=0x6006581 RVA=0x2092410");
        }
    }

    [Token(Token = "0x2000EED")]
    [CompilerGenerated]
    private sealed class _003CLoadChunkCoroutine_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4005C9E")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4005C9F")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4005CA0")]
        [FieldOffset(Offset = "0x20")]
        public Chunk chunk;

        [Token(Token = "0x4005CA1")]
        [FieldOffset(Offset = "0x28")]
        private AsyncOperation _003CloadOperation_003E5__2;

        [Token(Token = "0x17000FB0")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6006585")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006585 token=0x6006585 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000FB1")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6006587")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006587 token=0x6006587 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6006582")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CLoadChunkCoroutine_003Ed__12(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006582 token=0x6006582 RVA=0x6C2010");
        }

        [Token(Token = "0x6006583")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006583 token=0x6006583 RVA=0x6C2000");
        }

        [Token(Token = "0x6006584")]
        [Address(RVA = "0x2092490", Offset = "0x2090E90", VA = "0x182092490", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006584 token=0x6006584 RVA=0x2092490");
        }

        [Token(Token = "0x6006586")]
        [Address(RVA = "0x2092900", Offset = "0x2091300", VA = "0x182092900", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006586 token=0x6006586 RVA=0x2092900");
        }
    }

    [Token(Token = "0x2000EEE")]
    [CompilerGenerated]
    private sealed class _003CLoadSceneCoroutine_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4005CA2")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4005CA3")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4005CA4")]
        [FieldOffset(Offset = "0x20")]
        public Streamer _003C_003E4__this;

        [Token(Token = "0x4005CA5")]
        [FieldOffset(Offset = "0x28")]
        public Scene scene;

        [Token(Token = "0x4005CA6")]
        [FieldOffset(Offset = "0x30")]
        private Chunk[] _003C_003E7__wrap1;

        [Token(Token = "0x4005CA7")]
        [FieldOffset(Offset = "0x38")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x4005CA8")]
        [FieldOffset(Offset = "0x40")]
        private Chunk[] _003C_003E7__wrap3;

        [Token(Token = "0x4005CA9")]
        [FieldOffset(Offset = "0x48")]
        private int _003C_003E7__wrap4;

        [Token(Token = "0x17000FB2")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600658B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600658B token=0x600658B RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000FB3")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600658D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600658D token=0x600658D RVA=0x765DD0"); }
        }

        [Token(Token = "0x6006588")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CLoadSceneCoroutine_003Ed__11(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006588 token=0x6006588 RVA=0x6C2010");
        }

        [Token(Token = "0x6006589")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006589 token=0x6006589 RVA=0x6C2000");
        }

        [Token(Token = "0x600658A")]
        [Address(RVA = "0x2092940", Offset = "0x2091340", VA = "0x182092940", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600658A token=0x600658A RVA=0x2092940");
        }

        [Token(Token = "0x600658C")]
        [Address(RVA = "0x2093180", Offset = "0x2091B80", VA = "0x182093180", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600658C token=0x600658C RVA=0x2093180");
        }
    }

    [Token(Token = "0x2000EEF")]
    [CompilerGenerated]
    private sealed class _003CUnload_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4005CAA")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4005CAB")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4005CAC")]
        [FieldOffset(Offset = "0x20")]
        public Scene scene;

        [Token(Token = "0x4005CAD")]
        [FieldOffset(Offset = "0x28")]
        public Streamer _003C_003E4__this;

        [Token(Token = "0x4005CAE")]
        [FieldOffset(Offset = "0x30")]
        private AsyncOperation[] _003CunloadOperations_003E5__2;

        [Token(Token = "0x17000FB4")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6006591")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006591 token=0x6006591 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000FB5")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6006593")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006593 token=0x6006593 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600658E")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CUnload_003Ed__9(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600658E token=0x600658E RVA=0x6C2010");
        }

        [Token(Token = "0x600658F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600658F token=0x600658F RVA=0x6C2000");
        }

        [Token(Token = "0x6006590")]
        [Address(RVA = "0x20931C0", Offset = "0x2091BC0", VA = "0x1820931C0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006590 token=0x6006590 RVA=0x20931C0");
        }

        [Token(Token = "0x6006592")]
        [Address(RVA = "0x2093780", Offset = "0x2092180", VA = "0x182093780", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006592 token=0x6006592 RVA=0x2093780");
        }
    }

    [Token(Token = "0x4005C83")]
    [FieldOffset(Offset = "0x20")]
    public Transform Player;

    [Token(Token = "0x4005C84")]
    [FieldOffset(Offset = "0x28")]
    [Range(0f, 0.5f)]
    public float Backlash;

    [Token(Token = "0x4005C85")]
    [FieldOffset(Offset = "0x2C")]
    public int MaxPerformanceRaiting;

    [Token(Token = "0x4005C86")]
    [FieldOffset(Offset = "0x30")]
    public Scene[] Scenes;

    [Token(Token = "0x4005C87")]
    [FieldOffset(Offset = "0x38")]
    private readonly Queue<Scene> _loadScenesQueue;

    [Token(Token = "0x4005C88")]
    [FieldOffset(Offset = "0x40")]
    private readonly HashSet<Scene> _unloadScenesQueue;

    [Token(Token = "0x4005C89")]
    [FieldOffset(Offset = "0x48")]
    private bool _coroutineExecuting;

    [Token(Token = "0x6006571")]
    [Address(RVA = "0x2091430", Offset = "0x208FE30", VA = "0x182091430")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006571 token=0x6006571 RVA=0x2091430");
    }

    [Token(Token = "0x6006572")]
    [Address(RVA = "0x20916C0", Offset = "0x20900C0", VA = "0x1820916C0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006572 token=0x6006572 RVA=0x20916C0");
    }

    [Token(Token = "0x6006573")]
    [Address(RVA = "0x2091BC0", Offset = "0x20905C0", VA = "0x182091BC0")]
    [IteratorStateMachine(typeof(_003CUnload_003Ed__9))]
    private IEnumerator Unload(Scene scene)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006573 token=0x6006573 RVA=0x2091BC0");
    }

    [Token(Token = "0x6006574")]
    [Address(RVA = "0x2091CC0", Offset = "0x20906C0", VA = "0x182091CC0")]
    private void Load(Scene scene)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006574 token=0x6006574 RVA=0x2091CC0");
    }

    [Token(Token = "0x6006575")]
    [Address(RVA = "0x2091D90", Offset = "0x2090790", VA = "0x182091D90")]
    [IteratorStateMachine(typeof(_003CLoadSceneCoroutine_003Ed__11))]
    private IEnumerator LoadSceneCoroutine(Scene scene)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006575 token=0x6006575 RVA=0x2091D90");
    }

    [Token(Token = "0x6006576")]
    [Address(RVA = "0x2091E90", Offset = "0x2090890", VA = "0x182091E90")]
    [IteratorStateMachine(typeof(_003CLoadChunkCoroutine_003Ed__12))]
    private IEnumerator LoadChunkCoroutine(Chunk chunk)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006576 token=0x6006576 RVA=0x2091E90");
    }

    [Token(Token = "0x6006577")]
    [Address(RVA = "0x2091F30", Offset = "0x2090930", VA = "0x182091F30")]
    public Streamer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006577 token=0x6006577 RVA=0x2091F30");
    }
}
