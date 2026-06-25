using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000058 RID: 88
	[Token(Token = "0x2000032")]
	public struct TMP_MeshInfo
	{
		// Token: 0x060002B9 RID: 697 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600025E")]
		[Address(RVA = "0x3490F0", Offset = "0x3484F0", VA = "0x103490F0")]
		public TMP_MeshInfo(Mesh mesh, int size)
		{
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600025F")]
		[Address(RVA = "0x3489A0", Offset = "0x347DA0", VA = "0x103489A0")]
		public TMP_MeshInfo(Mesh mesh, int size, bool isVolumetric)
		{
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000260")]
		[Address(RVA = "0x3470A0", Offset = "0x3464A0", VA = "0x103470A0")]
		public void ResizeMeshInfo(int size)
		{
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000261")]
		[Address(RVA = "0x3474B0", Offset = "0x3468B0", VA = "0x103474B0")]
		public void ResizeMeshInfo(int size, bool isVolumetric)
		{
		}

		// Token: 0x060002BD RID: 701 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000262")]
		[Address(RVA = "0x346EE0", Offset = "0x3462E0", VA = "0x10346EE0")]
		public void Clear()
		{
		}

		// Token: 0x060002BE RID: 702 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000263")]
		[Address(RVA = "0x346F80", Offset = "0x346380", VA = "0x10346F80")]
		public void Clear(bool uploadChanges)
		{
		}

		// Token: 0x060002BF RID: 703 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000264")]
		[Address(RVA = "0x346E10", Offset = "0x346210", VA = "0x10346E10")]
		public void ClearUnusedVertices()
		{
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000265")]
		[Address(RVA = "0x346DE0", Offset = "0x3461E0", VA = "0x10346DE0")]
		public void ClearUnusedVertices(int startIndex)
		{
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000266")]
		[Address(RVA = "0x346E40", Offset = "0x346240", VA = "0x10346E40")]
		public void ClearUnusedVertices(int startIndex, bool updateMesh)
		{
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000267")]
		[Address(RVA = "0x347E40", Offset = "0x347240", VA = "0x10347E40")]
		public void SortGeometry(VertexSortingOrder order)
		{
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000268")]
		[Address(RVA = "0x347D30", Offset = "0x347130", VA = "0x10347D30")]
		public void SortGeometry(IList<int> sortingOrder)
		{
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000269")]
		[Address(RVA = "0x347EA0", Offset = "0x3472A0", VA = "0x10347EA0")]
		public void SwapVertexData(int src, int dst)
		{
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600026A")]
		[Address(RVA = "0x348890", Offset = "0x347C90", VA = "0x10348890")]
		static TMP_MeshInfo()
		{
		}

		// Token: 0x040001FA RID: 506
		[Token(Token = "0x400018E")]
		private static readonly Color32 s_DefaultColor;

		// Token: 0x040001FB RID: 507
		[Token(Token = "0x400018F")]
		private static readonly Vector3 s_DefaultNormal;

		// Token: 0x040001FC RID: 508
		[Token(Token = "0x4000190")]
		private static readonly Vector4 s_DefaultTangent;

		// Token: 0x040001FD RID: 509
		[Token(Token = "0x4000191")]
		private static readonly Bounds s_DefaultBounds;

		// Token: 0x040001FE RID: 510
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000192")]
		public Mesh mesh;

		// Token: 0x040001FF RID: 511
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000193")]
		public int vertexCount;

		// Token: 0x04000200 RID: 512
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000194")]
		public Vector3[] vertices;

		// Token: 0x04000201 RID: 513
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000195")]
		public Vector3[] normals;

		// Token: 0x04000202 RID: 514
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000196")]
		public Vector4[] tangents;

		// Token: 0x04000203 RID: 515
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000197")]
		public Vector2[] uvs0;

		// Token: 0x04000204 RID: 516
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000198")]
		public Vector2[] uvs2;

		// Token: 0x04000205 RID: 517
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000199")]
		public Color32[] colors32;

		// Token: 0x04000206 RID: 518
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400019A")]
		public int[] triangles;

		// Token: 0x04000207 RID: 519
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400019B")]
		public Material material;
	}
}
