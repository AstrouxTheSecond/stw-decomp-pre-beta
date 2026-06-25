using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200000B RID: 11
	[Token(Token = "0x200000B")]
	[UsedByNativeCode]
	public struct UIVertex
	{
		// Token: 0x06000023 RID: 35 RVA: 0x00002096 File Offset: 0x00000296
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000023")]
		[Address(RVA = "0x1069990", Offset = "0x1068D90", VA = "0x11069990")]
		static UIVertex()
		{
		}

		// Token: 0x0400003E RID: 62
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400003E")]
		public Vector3 position;

		// Token: 0x0400003F RID: 63
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400003F")]
		public Vector3 normal;

		// Token: 0x04000040 RID: 64
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000040")]
		public Vector4 tangent;

		// Token: 0x04000041 RID: 65
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000041")]
		public Color32 color;

		// Token: 0x04000042 RID: 66
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000042")]
		public Vector2 uv0;

		// Token: 0x04000043 RID: 67
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000043")]
		public Vector2 uv1;

		// Token: 0x04000044 RID: 68
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000044")]
		public Vector2 uv2;

		// Token: 0x04000045 RID: 69
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000045")]
		public Vector2 uv3;

		// Token: 0x04000046 RID: 70
		[Token(Token = "0x4000046")]
		private static readonly Color32 s_DefaultColor;

		// Token: 0x04000047 RID: 71
		[Token(Token = "0x4000047")]
		private static readonly Vector4 s_DefaultTangent;

		// Token: 0x04000048 RID: 72
		[Token(Token = "0x4000048")]
		public static UIVertex simpleVert;
	}
}
