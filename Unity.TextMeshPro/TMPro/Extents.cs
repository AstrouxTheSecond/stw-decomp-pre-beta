using System;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200009A RID: 154
	[Token(Token = "0x200006A")]
	public struct Extents
	{
		// Token: 0x06000587 RID: 1415 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000514")]
		[Address(RVA = "0x2B0510", Offset = "0x2AF910", VA = "0x102B0510")]
		public Extents(Vector2 min, Vector2 max)
		{
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000515")]
		[Address(RVA = "0x2B00C0", Offset = "0x2AF4C0", VA = "0x102B00C0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000516")]
		[Address(RVA = "0x2B03F0", Offset = "0x2AF7F0", VA = "0x102B03F0")]
		static Extents()
		{
		}

		// Token: 0x0400054B RID: 1355
		[Token(Token = "0x40004B6")]
		internal static Extents zero;

		// Token: 0x0400054C RID: 1356
		[Token(Token = "0x40004B7")]
		internal static Extents uninitialized;

		// Token: 0x0400054D RID: 1357
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004B8")]
		public Vector2 min;

		// Token: 0x0400054E RID: 1358
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004B9")]
		public Vector2 max;
	}
}
