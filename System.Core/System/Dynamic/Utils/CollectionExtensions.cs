using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Dynamic.Utils
{
	// Token: 0x0200025E RID: 606
	[Token(Token = "0x200025E")]
	internal static class CollectionExtensions
	{
		// Token: 0x06000B88 RID: 2952 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B88")]
		[Address(RVA = "0x5A00D0", Offset = "0x59F4D0", VA = "0x105A00D0")]
		public static TrueReadOnlyCollection<T> AddFirst<T>(this ReadOnlyCollection<T> list, T item)
		{
			return null;
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B89")]
		[Address(RVA = "0xBDDFA0", Offset = "0xBDD3A0", VA = "0x10BDDFA0")]
		public static T[] AddLast<T>(this T[] array, T item)
		{
			return null;
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B8A")]
		[Address(RVA = "0xBDE110", Offset = "0xBDD510", VA = "0x10BDE110")]
		public static T[] RemoveFirst<T>(this T[] array)
		{
			return null;
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B8B")]
		[Address(RVA = "0xBDE170", Offset = "0xBDD570", VA = "0x10BDE170")]
		public static T[] RemoveLast<T>(this T[] array)
		{
			return null;
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B8C")]
		[Address(RVA = "0x306AC0", Offset = "0x305EC0", VA = "0x10306AC0")]
		public static ReadOnlyCollection<T> ToReadOnly<T>(this IEnumerable<T> enumerable)
		{
			return null;
		}
	}
}
