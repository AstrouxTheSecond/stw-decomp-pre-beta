using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x0200004E RID: 78
	[Token(Token = "0x200002F")]
	internal static class TMP_ListPool<T>
	{
		// Token: 0x06000295 RID: 661 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000247")]
		[Address(RVA = "0x950890", Offset = "0x94FC90", VA = "0x10950890")]
		public static List<T> Get()
		{
			return null;
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000248")]
		[Address(RVA = "0x9509C0", Offset = "0x94FDC0", VA = "0x109509C0")]
		public static void Release(List<T> toRelease)
		{
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000249")]
		[Address(RVA = "0x950AF0", Offset = "0x94FEF0", VA = "0x10950AF0")]
		static TMP_ListPool()
		{
		}

		// Token: 0x040001E3 RID: 483
		[Token(Token = "0x4000185")]
		private static readonly TMP_ObjectPool<List<T>> s_ListPool;

		// Token: 0x0200004F RID: 79
		[Token(Token = "0x2000095")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06000298 RID: 664 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000620")]
			[Address(RVA = "0x880D00", Offset = "0x880100", VA = "0x10880D00")]
			static <>c()
			{
			}

			// Token: 0x06000299 RID: 665 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000621")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c()
			{
			}

			// Token: 0x0600029A RID: 666 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000622")]
			[Address(RVA = "0x95AAF0", Offset = "0x959EF0", VA = "0x1095AAF0")]
			internal void <.cctor>b__3_0(List<T> l)
			{
			}

			// Token: 0x040001E4 RID: 484
			[Token(Token = "0x40005CD")]
			public static readonly TMP_ListPool<T>.<>c <>9;
		}
	}
}
