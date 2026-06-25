using System;
using System.Reflection;
using Cpp2IlInjected;

namespace Microsoft.Reflection
{
	// Token: 0x02000057 RID: 87
	[Token(Token = "0x2000057")]
	internal static class ReflectionExtensions
	{
		// Token: 0x06000246 RID: 582 RVA: 0x00003048 File Offset: 0x00001248
		[Token(Token = "0x6000246")]
		[Address(RVA = "0x3E7E40", Offset = "0x3E7240", VA = "0x103E7E40")]
		public static bool IsEnum(this Type type)
		{
			return default(bool);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00003060 File Offset: 0x00001260
		[Token(Token = "0x6000247")]
		[Address(RVA = "0x8A4830", Offset = "0x8A3C30", VA = "0x108A4830")]
		public static bool IsAbstract(this Type type)
		{
			return default(bool);
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00003078 File Offset: 0x00001278
		[Token(Token = "0x6000248")]
		[Address(RVA = "0x8A4850", Offset = "0x8A3C50", VA = "0x108A4850")]
		public static bool IsSealed(this Type type)
		{
			return default(bool);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000249")]
		[Address(RVA = "0x8A47B0", Offset = "0x8A3BB0", VA = "0x108A47B0")]
		public static Type BaseType(this Type type)
		{
			return null;
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600024A")]
		[Address(RVA = "0x8A4780", Offset = "0x8A3B80", VA = "0x108A4780")]
		public static Assembly Assembly(this Type type)
		{
			return null;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00003090 File Offset: 0x00001290
		[Token(Token = "0x600024B")]
		[Address(RVA = "0x8A47E0", Offset = "0x8A3BE0", VA = "0x108A47E0")]
		public static TypeCode GetTypeCode(this Type type)
		{
			return TypeCode.Empty;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x000030A8 File Offset: 0x000012A8
		[Token(Token = "0x600024C")]
		[Address(RVA = "0x8A4870", Offset = "0x8A3C70", VA = "0x108A4870")]
		public static bool ReflectionOnly(this Assembly assm)
		{
			return default(bool);
		}
	}
}
