// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D67")]
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
[ExecuteInEditMode]
public class LocalDustParticlesParent : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000D68")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400503F")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4005040")]
        [FieldOffset(Offset = "0x8")]
        public static Func<LocalDustParticles, bool> _003C_003E9__13_0;

        [Token(Token = "0x6005C06")]
        [Address(RVA = "0x1F85D00", Offset = "0x1F84700", VA = "0x181F85D00")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C06 token=0x6005C06 RVA=0x1F85D00");
        }

        [Token(Token = "0x6005C07")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C07 token=0x6005C07 RVA=0x6C2000");
        }

        [Token(Token = "0x6005C08")]
        [Address(RVA = "0x1F85DA0", Offset = "0x1F847A0", VA = "0x181F85DA0")]
        internal bool _003CGenerateMesh_003Eb__13_0(LocalDustParticles ldp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C08 token=0x6005C08 RVA=0x1F85DA0");
        }
    }

    [Token(Token = "0x4005033")]
    [FieldOffset(Offset = "0x20")]
    public LocalDustParticles[] Childs;

    [Token(Token = "0x4005034")]
    [FieldOffset(Offset = "0x28")]
    public float TimeSpeed;

    [Token(Token = "0x4005035")]
    [FieldOffset(Offset = "0x2C")]
    public float Size;

    [Token(Token = "0x4005036")]
    [FieldOffset(Offset = "0x30")]
    public int QuadTileSetSide;

    [Token(Token = "0x4005037")]
    [FieldOffset(Offset = "0x34")]
    public float UvTilePadding;

    [Token(Token = "0x4005038")]
    [FieldOffset(Offset = "0x38")]
    private Material _material;

    [Token(Token = "0x4005039")]
    [FieldOffset(Offset = "0x0")]
    private static Vector2 _size;

    [Token(Token = "0x400503A")]
    [FieldOffset(Offset = "0x40")]
    private Vector3 _time;

    [Token(Token = "0x400503B")]
    [FieldOffset(Offset = "0x4C")]
    public bool Regenerate;

    [Token(Token = "0x400503C")]
    [FieldOffset(Offset = "0x50")]
    private Mesh _mesh;

    [Token(Token = "0x400503D")]
    [FieldOffset(Offset = "0x58")]
    private float _editorLastTime;

    [Token(Token = "0x400503E")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _selfTime;

    [Token(Token = "0x6005BF3")]
    [Address(RVA = "0x1F82420", Offset = "0x1F80E20", VA = "0x181F82420")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BF3 token=0x6005BF3 RVA=0x1F82420");
    }

    [Token(Token = "0x6005BF4")]
    [Address(RVA = "0x1F82430", Offset = "0x1F80E30", VA = "0x181F82430")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BF4 token=0x6005BF4 RVA=0x1F82430");
    }

    [Token(Token = "0x6005BF5")]
    [Address(RVA = "0x1F82460", Offset = "0x1F80E60", VA = "0x181F82460")]
    private void ClampValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BF5 token=0x6005BF5 RVA=0x1F82460");
    }

    [Token(Token = "0x6005BF6")]
    [Address(RVA = "0x1F82480", Offset = "0x1F80E80", VA = "0x181F82480")]
    public void GenerateMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BF6 token=0x6005BF6 RVA=0x1F82480");
    }

    [Token(Token = "0x6005BF7")]
    [Address(RVA = "0x1F837E0", Offset = "0x1F821E0", VA = "0x181F837E0")]
    private static void GetPlane(
        int i,
        int[] triangles,
        Vector3[] positions,
        Vector2[] uv0,
        Vector2[] uv1,
        Vector4[] tangents,
        Color32[] colors,
        Matrix4x4 matrix,
        float sideSpeed,
        Vector2[][] uvs,
        Vector2[][] shifts,
        Color32[] rndColors
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BF7 token=0x6005BF7 RVA=0x1F837E0");
    }

    [Token(Token = "0x6005BF8")]
    [Address(RVA = "0x1F84050", Offset = "0x1F82A50", VA = "0x181F84050")]
    private static Color32[] GetRandomColors(Color color, int count, float randomnessAlpha)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BF8 token=0x6005BF8 RVA=0x1F84050");
    }

    [Token(Token = "0x6005BF9")]
    [Address(RVA = "0x1F842A0", Offset = "0x1F82CA0", VA = "0x181F842A0")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BF9 token=0x6005BF9 RVA=0x1F842A0");
    }

    [Token(Token = "0x6005BFA")]
    [Address(RVA = "0x1F84480", Offset = "0x1F82E80", VA = "0x181F84480")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BFA token=0x6005BFA RVA=0x1F84480");
    }

    [Token(Token = "0x6005BFB")]
    [Address(RVA = "0x1F847D0", Offset = "0x1F831D0", VA = "0x181F847D0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BFB token=0x6005BFB RVA=0x1F847D0");
    }

    [Token(Token = "0x6005BFC")]
    [Address(RVA = "0x1F84AD0", Offset = "0x1F834D0", VA = "0x181F84AD0")]
    private static Vector2[][] GetRotatedShifts(Vector2 size, int steps, float randomnessSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BFC token=0x6005BFC RVA=0x1F84AD0");
    }

    [Token(Token = "0x6005BFD")]
    [Address(RVA = "0x1F84DD0", Offset = "0x1F837D0", VA = "0x181F84DD0")]
    private static Vector2[][] GetTileUv(int width, int heigth, float padding = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BFD token=0x6005BFD RVA=0x1F84DD0");
    }

    [Token(Token = "0x6005BFE")]
    private static T[] Remove<T>(T[] array, Func<T, bool> needToRemove)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BFE token=0x6005BFE RVA=unavailable");
    }

    [Token(Token = "0x6005BFF")]
    [Address(RVA = "0x1F85020", Offset = "0x1F83A20", VA = "0x181F85020")]
    private static Texture2D[] GetTextures(Texture3D tex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BFF token=0x6005BFF RVA=0x1F85020");
    }

    [Token(Token = "0x6005C00")]
    [Address(RVA = "0x1F85360", Offset = "0x1F83D60", VA = "0x181F85360")]
    private static Texture3D Built(Texture2D[] textures)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C00 token=0x6005C00 RVA=0x1F85360");
    }

    [Token(Token = "0x6005C01")]
    [Address(RVA = "0x1F855B0", Offset = "0x1F83FB0", VA = "0x181F855B0")]
    private static Texture2D ResizeTex(Texture2D tex, int width, int height, float xScale, float yScale, float xOffset, float yOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C01 token=0x6005C01 RVA=0x1F855B0");
    }

    [Token(Token = "0x6005C02")]
    [Address(RVA = "0x1F85890", Offset = "0x1F84290", VA = "0x181F85890")]
    private static void Qweqwe(Texture2D[] textures, int width, int height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C02 token=0x6005C02 RVA=0x1F85890");
    }

    [Token(Token = "0x6005C03")]
    [Address(RVA = "0x1F85B00", Offset = "0x1F84500", VA = "0x181F85B00")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C03 token=0x6005C03 RVA=0x1F85B00");
    }

    [Token(Token = "0x6005C04")]
    [Address(RVA = "0x1F85C30", Offset = "0x1F84630", VA = "0x181F85C30")]
    public LocalDustParticlesParent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C04 token=0x6005C04 RVA=0x1F85C30");
    }

    [Token(Token = "0x6005C05")]
    [Address(RVA = "0x1F85CA0", Offset = "0x1F846A0", VA = "0x181F85CA0")]
    static LocalDustParticlesParent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C05 token=0x6005C05 RVA=0x1F85CA0");
    }
}
