using System;
using System.Reflection;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000078 RID: 120
	[Token(Token = "0x2000078")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x1CE30", Offset = "0x1C230")]
	[Attribute(Name = "NullableAttribute", RVA = "0x1CE30", Offset = "0x1C230")]
	internal static class TypeExtensions
	{
		// Token: 0x0600026D RID: 621 RVA: 0x00002B50 File Offset: 0x00000D50
		[Token(Token = "0x600026D")]
		[Address(RVA = "0x1004A10", Offset = "0x1003E10", VA = "0x11004A10")]
		public static MemberTypes MemberType(this MemberInfo memberInfo)
		{
			return (MemberTypes)0;
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00002B68 File Offset: 0x00000D68
		[Token(Token = "0x600026E")]
		[Address(RVA = "0x10046A0", Offset = "0x1003AA0", VA = "0x110046A0")]
		public static bool ContainsGenericParameters(this Type type)
		{
			return default(bool);
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00002B80 File Offset: 0x00000D80
		[Token(Token = "0x600026F")]
		[Address(RVA = "0x10049D0", Offset = "0x1003DD0", VA = "0x110049D0")]
		public static bool IsInterface(this Type type)
		{
			return default(bool);
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00002B98 File Offset: 0x00000D98
		[Token(Token = "0x6000270")]
		[Address(RVA = "0x10049A0", Offset = "0x1003DA0", VA = "0x110049A0")]
		public static bool IsGenericType(this Type type)
		{
			return default(bool);
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00002BB0 File Offset: 0x00000DB0
		[Token(Token = "0x6000271")]
		[Address(RVA = "0x1004970", Offset = "0x1003D70", VA = "0x11004970")]
		public static bool IsGenericTypeDefinition(this Type type)
		{
			return default(bool);
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000272")]
		[Address(RVA = "0x8A47B0", Offset = "0x8A3BB0", VA = "0x108A47B0")]
		public static Type BaseType(this Type type)
		{
			return null;
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000273")]
		[Address(RVA = "0x8A4780", Offset = "0x8A3B80", VA = "0x108A4780")]
		public static Assembly Assembly(this Type type)
		{
			return null;
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00002BC8 File Offset: 0x00000DC8
		[Token(Token = "0x6000274")]
		[Address(RVA = "0x3E7E40", Offset = "0x3E7240", VA = "0x103E7E40")]
		public static bool IsEnum(this Type type)
		{
			return default(bool);
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00002BE0 File Offset: 0x00000DE0
		[Token(Token = "0x6000275")]
		[Address(RVA = "0x1004950", Offset = "0x1003D50", VA = "0x11004950")]
		public static bool IsClass(this Type type)
		{
			return default(bool);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00002BF8 File Offset: 0x00000DF8
		[Token(Token = "0x6000276")]
		[Address(RVA = "0x8A4850", Offset = "0x8A3C50", VA = "0x108A4850")]
		public static bool IsSealed(this Type type)
		{
			return default(bool);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00002C10 File Offset: 0x00000E10
		[Token(Token = "0x6000277")]
		[Address(RVA = "0x8A4830", Offset = "0x8A3C30", VA = "0x108A4830")]
		public static bool IsAbstract(this Type type)
		{
			return default(bool);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00002C28 File Offset: 0x00000E28
		[Token(Token = "0x6000278")]
		[Address(RVA = "0x3E7F50", Offset = "0x3E7350", VA = "0x103E7F50")]
		public static bool IsValueType(this Type type)
		{
			return default(bool);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00002C40 File Offset: 0x00000E40
		[Token(Token = "0x6000279")]
		[Address(RVA = "0x10049F0", Offset = "0x1003DF0", VA = "0x110049F0")]
		public static bool IsPrimitive(this Type type)
		{
			return default(bool);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00002C58 File Offset: 0x00000E58
		[Token(Token = "0x600027A")]
		[Address(RVA = "0x1004550", Offset = "0x1003950", VA = "0x11004550")]
		public static bool AssignableToTypeName(this Type type, string fullTypeName, bool searchInterfaces, [Attribute(Name = "NullableAttribute", RVA = "0x20A30", Offset = "0x1FE30")] [Attribute(Name = "NotNullWhenAttribute", RVA = "0x20A30", Offset = "0x1FE30")] out Type match)
		{
			return default(bool);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00002C70 File Offset: 0x00000E70
		[Token(Token = "0x600027B")]
		[Address(RVA = "0x1004520", Offset = "0x1003920", VA = "0x11004520")]
		public static bool AssignableToTypeName(this Type type, string fullTypeName, bool searchInterfaces)
		{
			return default(bool);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00002C88 File Offset: 0x00000E88
		[Token(Token = "0x600027C")]
		[Address(RVA = "0x10046D0", Offset = "0x1003AD0", VA = "0x110046D0")]
		public static bool ImplementInterface(this Type type, Type interfaceType)
		{
			return default(bool);
		}
	}
}
