using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200004E RID: 78
	[Token(Token = "0x200004E")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	internal static class EnumUtils
	{
		// Token: 0x0600018B RID: 395 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600018B")]
		[Address(RVA = "0x43BD60", Offset = "0x43B160", VA = "0x1043BD60")]
		private static EnumInfo InitializeValuesAndNames([Attribute(Name = "NullableAttribute", RVA = "0x20860", Offset = "0x1FC60")] StructMultiKey<Type, NamingStrategy> key)
		{
			return null;
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00002700 File Offset: 0x00000900
		[Token(Token = "0x600018C")]
		[Address(RVA = "0x43C510", Offset = "0x43B910", VA = "0x1043C510")]
		public static bool TryToString(Type enumType, object value, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] NamingStrategy namingStrategy, [Attribute(Name = "NullableAttribute", RVA = "0x20A30", Offset = "0x1FE30")] [Attribute(Name = "NotNullWhenAttribute", RVA = "0x20A30", Offset = "0x1FE30")] out string name)
		{
			return default(bool);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600018D")]
		[Address(RVA = "0x43C100", Offset = "0x43B500", VA = "0x1043C100")]
		private static string InternalFlagsFormat(EnumInfo entry, ulong result)
		{
			return null;
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600018E")]
		[Address(RVA = "0x43BCD0", Offset = "0x43B0D0", VA = "0x1043BCD0")]
		public static EnumInfo GetEnumValuesAndNames(Type enumType)
		{
			return null;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00002718 File Offset: 0x00000918
		[Token(Token = "0x600018F")]
		[Address(RVA = "0x43C2A0", Offset = "0x43B6A0", VA = "0x1043C2A0")]
		private static ulong ToUInt64(object value)
		{
			return 0UL;
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000190")]
		[Address(RVA = "0x43C650", Offset = "0x43BA50", VA = "0x1043C650")]
		static EnumUtils()
		{
		}

		// Token: 0x04000167 RID: 359
		[Token(Token = "0x4000167")]
		[Attribute(Name = "NullableAttribute", RVA = "0x20730", Offset = "0x1FB30")]
		private static readonly ThreadSafeStore<StructMultiKey<Type, NamingStrategy>, EnumInfo> ValuesAndNamesPerEnum;

		// Token: 0x04000168 RID: 360
		[Token(Token = "0x4000168")]
		private static CamelCaseNamingStrategy _camelCaseNamingStrategy;

		// Token: 0x0200004F RID: 79
		[Token(Token = "0x200004F")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06000191 RID: 401 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000191")]
			[Address(RVA = "0x44EDB0", Offset = "0x44E1B0", VA = "0x1044EDB0")]
			static <>c()
			{
			}

			// Token: 0x06000192 RID: 402 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000192")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06000193 RID: 403 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x6000193")]
			[Address(RVA = "0x2C2080", Offset = "0x2C1480", VA = "0x102C2080")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal string <InitializeValuesAndNames>b__3_0(EnumMemberAttribute a)
			{
				return null;
			}

			// Token: 0x04000169 RID: 361
			[Token(Token = "0x4000169")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public static readonly EnumUtils.<>c <>9;

			// Token: 0x0400016A RID: 362
			[Token(Token = "0x400016A")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public static Func<EnumMemberAttribute, string> <>9__3_0;
		}
	}
}
