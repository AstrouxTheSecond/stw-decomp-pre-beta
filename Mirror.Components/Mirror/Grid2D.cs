using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000009")]
	public struct Grid2D<T>
	{
		// Token: 0x06000021 RID: 33 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000021")]
		[Address(RVA = "0x8712F0", Offset = "0x8706F0", VA = "0x108712F0")]
		public Grid2D(int initialCapacity)
		{
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000022")]
		[Address(RVA = "0x870AA0", Offset = "0x86FEA0", VA = "0x10870AA0")]
		public void Add(Vector2Int position, T value)
		{
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000023")]
		[Address(RVA = "0x870F00", Offset = "0x870300", VA = "0x10870F00")]
		private void GetAt(Vector2Int position, HashSet<T> result)
		{
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000024")]
		[Address(RVA = "0x8711D0", Offset = "0x8705D0", VA = "0x108711D0")]
		public void GetWithNeighbours(Vector2Int position, HashSet<T> result)
		{
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000025")]
		[Address(RVA = "0x870C50", Offset = "0x870050", VA = "0x10870C50")]
		public void ClearNonAlloc()
		{
		}

		// Token: 0x04000014 RID: 20
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000014")]
		private readonly Dictionary<Vector2Int, HashSet<T>> grid;

		// Token: 0x04000015 RID: 21
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000015")]
		private readonly Vector2Int[] neighbourOffsets;
	}
}
