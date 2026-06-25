using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x0200007B RID: 123
	[Token(Token = "0x200005C")]
	public static class Extensions
	{
		// Token: 0x060003B2 RID: 946 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600036B")]
		[Address(RVA = "0x62DC60", Offset = "0x62D060", VA = "0x1062DC60")]
		public static string ToHexString(this ArraySegment<byte> segment)
		{
			return null;
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00003648 File Offset: 0x00001848
		[Token(Token = "0x600036C")]
		[Address(RVA = "0x62DC10", Offset = "0x62D010", VA = "0x1062DC10")]
		public static int GetStableHashCode(this string text)
		{
			return 0;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600036D")]
		[Address(RVA = "0x62DBD0", Offset = "0x62CFD0", VA = "0x1062DBD0")]
		internal static string GetMethodName(this Delegate func)
		{
			return null;
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600036E")]
		[Address(RVA = "0x5A1DA0", Offset = "0x5A11A0", VA = "0x105A1DA0")]
		public static void CopyTo<T>(this IEnumerable<T> source, List<T> destination)
		{
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00003660 File Offset: 0x00001860
		[Token(Token = "0x600036F")]
		[Address(RVA = "0xB816A0", Offset = "0xB80AA0", VA = "0x10B816A0")]
		public static bool TryDequeue<T>(this Queue<T> source, out T element)
		{
			return default(bool);
		}
	}
}
