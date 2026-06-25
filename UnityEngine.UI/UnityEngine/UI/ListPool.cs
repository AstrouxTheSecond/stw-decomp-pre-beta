using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace UnityEngine.UI
{
	// Token: 0x02000077 RID: 119
	[Token(Token = "0x200003C")]
	internal static class ListPool<T>
	{
		// Token: 0x060004D1 RID: 1233 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600046A")]
		[Address(RVA = "0xF9ED40", Offset = "0xF9E140", VA = "0x10F9ED40")]
		private static void Clear(List<T> l)
		{
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600046B")]
		[Address(RVA = "0xF9EDA0", Offset = "0xF9E1A0", VA = "0x10F9EDA0")]
		public static List<T> Get()
		{
			return null;
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600046C")]
		[Address(RVA = "0xF9EED0", Offset = "0xF9E2D0", VA = "0x10F9EED0")]
		public static void Release(List<T> toRelease)
		{
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600046D")]
		[Address(RVA = "0xF9F010", Offset = "0xF9E410", VA = "0x10F9F010")]
		static ListPool()
		{
		}

		// Token: 0x0400024C RID: 588
		[Token(Token = "0x4000173")]
		private static readonly ObjectPool<List<T>> s_ListPool;
	}
}
