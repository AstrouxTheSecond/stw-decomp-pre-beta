using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000041 RID: 65
	[Token(Token = "0x2000041")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	internal static class ConvertUtils
	{
		// Token: 0x0600013A RID: 314 RVA: 0x000024A8 File Offset: 0x000006A8
		[Token(Token = "0x600013A")]
		[Address(RVA = "0x438E20", Offset = "0x438220", VA = "0x10438E20")]
		public static PrimitiveTypeCode GetTypeCode(Type t)
		{
			return PrimitiveTypeCode.Empty;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x000024C0 File Offset: 0x000006C0
		[Token(Token = "0x600013B")]
		[Address(RVA = "0x438BE0", Offset = "0x437FE0", VA = "0x10438BE0")]
		public static PrimitiveTypeCode GetTypeCode(Type t, out bool isEnum)
		{
			return PrimitiveTypeCode.Empty;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600013C")]
		[Address(RVA = "0x438E80", Offset = "0x438280", VA = "0x10438E80")]
		public static TypeInformation GetTypeInformation(IConvertible convertable)
		{
			return null;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x000024D8 File Offset: 0x000006D8
		[Token(Token = "0x600013D")]
		[Address(RVA = "0x438F10", Offset = "0x438310", VA = "0x10438F10")]
		public static bool IsConvertible(Type t)
		{
			return default(bool);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600013E")]
		[Address(RVA = "0x438A00", Offset = "0x437E00", VA = "0x10438A00")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		private static Func<object, object> CreateCastConverter([Attribute(Name = "NullableAttribute", RVA = "0x1D5B0", Offset = "0x1C9B0")] StructMultiKey<Type, Type> t)
		{
			return null;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x000024F0 File Offset: 0x000006F0
		[Token(Token = "0x600013F")]
		[Address(RVA = "0x438F90", Offset = "0x438390", VA = "0x10438F90")]
		public static bool IsInteger(object value)
		{
			return default(bool);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000140")]
		[Address(RVA = "0x439080", Offset = "0x438480", VA = "0x10439080")]
		static ConvertUtils()
		{
		}

		// Token: 0x0400014D RID: 333
		[Token(Token = "0x400014D")]
		private static readonly Dictionary<Type, PrimitiveTypeCode> TypeCodeMap;

		// Token: 0x0400014E RID: 334
		[Token(Token = "0x400014E")]
		private static readonly TypeInformation[] PrimitiveTypeCodes;

		// Token: 0x0400014F RID: 335
		[Token(Token = "0x400014F")]
		[Attribute(Name = "NullableAttribute", RVA = "0x1D3B0", Offset = "0x1C7B0")]
		private static readonly ThreadSafeStore<StructMultiKey<Type, Type>, Func<object, object>> CastConverters;

		// Token: 0x02000042 RID: 66
		[Token(Token = "0x2000042")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			// Token: 0x06000141 RID: 321 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000141")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass8_0()
			{
			}

			// Token: 0x06000142 RID: 322 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x6000142")]
			[Address(RVA = "0x44ED10", Offset = "0x44E110", VA = "0x1044ED10")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
			internal object <CreateCastConverter>b__0(object o)
			{
				return null;
			}

			// Token: 0x04000150 RID: 336
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000150")]
			[Attribute(Name = "NullableAttribute", RVA = "0x1D730", Offset = "0x1CB30")]
			public MethodCall<object, object> call;
		}
	}
}
