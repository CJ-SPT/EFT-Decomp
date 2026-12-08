// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x200066E")]
[AttributeUsage(AttributeTargets.Field)]
public class CommentAttribute : Attribute
{
    [Token(Token = "0x400271B")]
    [FieldOffset(Offset = "0x10")]
    private string _comment;

    [Token(Token = "0x17000834")]
    public string Comment
    {
        [Token(Token = "0x60030BF")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x060030BF nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._comment;
        }
    }

    [Token(Token = "0x60030C0")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public CommentAttribute(string commentText)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030C0 token=0x60030C0 RVA=0x700780");
    }
}
