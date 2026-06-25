using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Provides static methods for creating tuple objects.</summary>
	// Token: 0x02000084 RID: 132
	[Token(Token = "0x2000084")]
	public static class Tuple
	{
		/// <summary>Creates a new 2-tuple, or pair.</summary>
		/// <param name="item1">The value of the first component of the tuple.</param>
		/// <param name="item2">The value of the second component of the tuple.</param>
		/// <typeparam name="T1">The type of the first component of the tuple.</typeparam>
		/// <typeparam name="T2">The type of the second component of the tuple.</typeparam>
		/// <returns>A 2-tuple whose value is (<paramref name="item1" />, <paramref name="item2" />).</returns>
		// Token: 0x060003C3 RID: 963 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60003C3")]
		[Address(RVA = "0x5AB880", Offset = "0x5AAC80", VA = "0x105AB880")]
		public static Tuple<T1, T2> Create<T1, T2>(T1 item1, T2 item2)
		{
			return null;
		}

		/// <summary>Creates a new 3-tuple, or triple.</summary>
		/// <param name="item1">The value of the first component of the tuple.</param>
		/// <param name="item2">The value of the second component of the tuple.</param>
		/// <param name="item3">The value of the third component of the tuple.</param>
		/// <typeparam name="T1">The type of the first component of the tuple.</typeparam>
		/// <typeparam name="T2">The type of the second component of the tuple.</typeparam>
		/// <typeparam name="T3">The type of the third component of the tuple.</typeparam>
		/// <returns>A 3-tuple whose value is (<paramref name="item1" />, <paramref name="item2" />, <paramref name="item3" />).</returns>
		// Token: 0x060003C4 RID: 964 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60003C4")]
		[Address(RVA = "0x5AB880", Offset = "0x5AAC80", VA = "0x105AB880")]
		public static Tuple<T1, T2, T3> Create<T1, T2, T3>(T1 item1, T2 item2, T3 item3)
		{
			return null;
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00003B88 File Offset: 0x00001D88
		[Token(Token = "0x60003C5")]
		[Address(RVA = "0x98D8D0", Offset = "0x98CCD0", VA = "0x1098D8D0")]
		internal static int CombineHashCodes(int h1, int h2)
		{
			return 0;
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00003BA0 File Offset: 0x00001DA0
		[Token(Token = "0x60003C6")]
		[Address(RVA = "0x9E5080", Offset = "0x9E4480", VA = "0x109E5080")]
		internal static int CombineHashCodes(int h1, int h2, int h3)
		{
			return 0;
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00003BB8 File Offset: 0x00001DB8
		[Token(Token = "0x60003C7")]
		[Address(RVA = "0x9E50A0", Offset = "0x9E44A0", VA = "0x109E50A0")]
		internal static int CombineHashCodes(int h1, int h2, int h3, int h4)
		{
			return 0;
		}
	}
}
