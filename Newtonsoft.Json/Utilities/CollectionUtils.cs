using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200003C RID: 60
	[Token(Token = "0x200003C")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x1CE30", Offset = "0x1C230")]
	[Attribute(Name = "NullableAttribute", RVA = "0x1CE30", Offset = "0x1C230")]
	internal static class CollectionUtils
	{
		// Token: 0x0600012D RID: 301 RVA: 0x00002430 File Offset: 0x00000630
		[Token(Token = "0x600012D")]
		[Address(RVA = "0xB80C10", Offset = "0xB80010", VA = "0x10B80C10")]
		public static bool IsNullOrEmpty<T>(ICollection<T> collection)
		{
			return default(bool);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600012E")]
		[Address(RVA = "0x2E4F70", Offset = "0x2E4370", VA = "0x102E4F70")]
		public static void AddRange<T>(this IList<T> initial, IEnumerable<T> collection)
		{
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00002448 File Offset: 0x00000648
		[Token(Token = "0x600012F")]
		[Address(RVA = "0x438590", Offset = "0x437990", VA = "0x10438590")]
		public static bool IsDictionaryType(Type type)
		{
			return default(bool);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000130")]
		[Address(RVA = "0x4386F0", Offset = "0x437AF0", VA = "0x104386F0")]
		public static ConstructorInfo ResolveEnumerableCollectionConstructor(Type collectionType, Type collectionItemType)
		{
			return null;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000131")]
		[Address(RVA = "0x4387D0", Offset = "0x437BD0", VA = "0x104387D0")]
		public static ConstructorInfo ResolveEnumerableCollectionConstructor(Type collectionType, Type collectionItemType, Type constructorArgumentType)
		{
			return null;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00002460 File Offset: 0x00000660
		[Token(Token = "0x6000132")]
		[Address(RVA = "0x9B0AF0", Offset = "0x9AFEF0", VA = "0x109B0AF0")]
		public static int IndexOf<T>(this IEnumerable<T> collection, Func<T, bool> predicate)
		{
			return 0;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00002478 File Offset: 0x00000678
		[Token(Token = "0x6000133")]
		[Address(RVA = "0xB80B10", Offset = "0xB7FF10", VA = "0x10B80B10")]
		public static bool Contains<T>(this List<T> list, T value, IEqualityComparer comparer)
		{
			return default(bool);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000134")]
		[Address(RVA = "0x297D30", Offset = "0x297130", VA = "0x10297D30")]
		public static T[] ArrayEmpty<T>()
		{
			return null;
		}

		// Token: 0x0200003D RID: 61
		[Token(Token = "0x200003D")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		private static class EmptyArrayContainer<T>
		{
			// Token: 0x06000135 RID: 309 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000135")]
			[Address(RVA = "0x870890", Offset = "0x86FC90", VA = "0x10870890")]
			static EmptyArrayContainer()
			{
			}

			// Token: 0x0400011F RID: 287
			[Token(Token = "0x400011F")]
			[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
			public static readonly T[] Empty;
		}
	}
}
