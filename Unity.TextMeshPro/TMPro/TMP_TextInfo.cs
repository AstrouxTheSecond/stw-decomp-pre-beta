using System;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000085 RID: 133
	[Token(Token = "0x2000056")]
	[Serializable]
	public class TMP_TextInfo
	{
		// Token: 0x060004F8 RID: 1272 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000486")]
		[Address(RVA = "0x3164A0", Offset = "0x3158A0", VA = "0x103164A0")]
		public TMP_TextInfo()
		{
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000487")]
		[Address(RVA = "0x316400", Offset = "0x315800", VA = "0x10316400")]
		internal TMP_TextInfo(int characterCount)
		{
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000488")]
		[Address(RVA = "0x316320", Offset = "0x315720", VA = "0x10316320")]
		public TMP_TextInfo(TMP_Text textComponent)
		{
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000489")]
		[Address(RVA = "0x315DA0", Offset = "0x3151A0", VA = "0x10315DA0")]
		public void Clear()
		{
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600048A")]
		[Address(RVA = "0x3158A0", Offset = "0x314CA0", VA = "0x103158A0")]
		internal void ClearAllData()
		{
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600048B")]
		[Address(RVA = "0x315C00", Offset = "0x315000", VA = "0x10315C00")]
		public void ClearMeshInfo(bool updateMesh)
		{
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600048C")]
		[Address(RVA = "0x315970", Offset = "0x314D70", VA = "0x10315970")]
		public void ClearAllMeshInfo()
		{
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600048D")]
		[Address(RVA = "0x316200", Offset = "0x315600", VA = "0x10316200")]
		public void ResetVertexLayout(bool isVolumetric)
		{
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600048E")]
		[Address(RVA = "0x315D40", Offset = "0x315140", VA = "0x10315D40")]
		public void ClearUnusedVertices(MaterialReference[] materials)
		{
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600048F")]
		[Address(RVA = "0x3159D0", Offset = "0x314DD0", VA = "0x103159D0")]
		public void ClearLineInfo()
		{
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000490")]
		[Address(RVA = "0x315C60", Offset = "0x315060", VA = "0x10315C60")]
		internal void ClearPageInfo()
		{
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000491")]
		[Address(RVA = "0x315E30", Offset = "0x315230", VA = "0x10315E30")]
		public TMP_MeshInfo[] CopyMeshInfoVertexData()
		{
			return null;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000492")]
		[Address(RVA = "0x2792B0", Offset = "0x2786B0", VA = "0x102792B0")]
		public static void Resize<T>(ref T[] array, int size)
		{
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000493")]
		[Address(RVA = "0x279210", Offset = "0x278610", VA = "0x10279210")]
		public static void Resize<T>(ref T[] array, int size, bool isBlockAllocated)
		{
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000494")]
		[Address(RVA = "0x316270", Offset = "0x315670", VA = "0x10316270")]
		static TMP_TextInfo()
		{
		}

		// Token: 0x040004CE RID: 1230
		[Token(Token = "0x400043B")]
		internal static Vector2 k_InfinityVectorPositive;

		// Token: 0x040004CF RID: 1231
		[Token(Token = "0x400043C")]
		internal static Vector2 k_InfinityVectorNegative;

		// Token: 0x040004D0 RID: 1232
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400043D")]
		public TMP_Text textComponent;

		// Token: 0x040004D1 RID: 1233
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400043E")]
		public int characterCount;

		// Token: 0x040004D2 RID: 1234
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400043F")]
		public int spriteCount;

		// Token: 0x040004D3 RID: 1235
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000440")]
		public int spaceCount;

		// Token: 0x040004D4 RID: 1236
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000441")]
		public int wordCount;

		// Token: 0x040004D5 RID: 1237
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000442")]
		public int linkCount;

		// Token: 0x040004D6 RID: 1238
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000443")]
		public int lineCount;

		// Token: 0x040004D7 RID: 1239
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000444")]
		public int pageCount;

		// Token: 0x040004D8 RID: 1240
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000445")]
		public int materialCount;

		// Token: 0x040004D9 RID: 1241
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000446")]
		public TMP_CharacterInfo[] characterInfo;

		// Token: 0x040004DA RID: 1242
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000447")]
		public TMP_WordInfo[] wordInfo;

		// Token: 0x040004DB RID: 1243
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000448")]
		public TMP_LinkInfo[] linkInfo;

		// Token: 0x040004DC RID: 1244
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000449")]
		public TMP_LineInfo[] lineInfo;

		// Token: 0x040004DD RID: 1245
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400044A")]
		public TMP_PageInfo[] pageInfo;

		// Token: 0x040004DE RID: 1246
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400044B")]
		public TMP_MeshInfo[] meshInfo;

		// Token: 0x040004DF RID: 1247
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400044C")]
		private TMP_MeshInfo[] m_CachedMeshInfo;
	}
}
