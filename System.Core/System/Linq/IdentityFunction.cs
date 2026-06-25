using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq
{
	// Token: 0x02000029 RID: 41
	[Token(Token = "0x2000029")]
	internal class IdentityFunction<TElement>
	{
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000022")]
		public static Func<TElement, TElement> Instance
		{
			[Token(Token = "0x6000123")]
			[Address(RVA = "0xAF26B0", Offset = "0xAF1AB0", VA = "0x10AF26B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0200002A RID: 42
		[Token(Token = "0x200002A")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06000124 RID: 292 RVA: 0x00002053 File Offset: 0x00000253
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000124")]
			[Address(RVA = "0x880D00", Offset = "0x880100", VA = "0x10880D00")]
			static <>c()
			{
			}

			// Token: 0x06000125 RID: 293 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000125")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c()
			{
			}

			// Token: 0x06000126 RID: 294 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000126")]
			[Address(RVA = "0x3DFAA0", Offset = "0x3DEEA0", VA = "0x103DFAA0")]
			internal TElement <get_Instance>b__1_0(TElement x)
			{
				return null;
			}

			// Token: 0x0400006B RID: 107
			[Token(Token = "0x400006B")]
			public static readonly IdentityFunction<TElement>.<>c <>9;

			// Token: 0x0400006C RID: 108
			[Token(Token = "0x400006C")]
			public static Func<TElement, TElement> <>9__1_0;
		}
	}
}
