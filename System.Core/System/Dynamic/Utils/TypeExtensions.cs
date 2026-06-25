using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Dynamic.Utils
{
	// Token: 0x02000263 RID: 611
	[Token(Token = "0x2000263")]
	internal static class TypeExtensions
	{
		// Token: 0x06000BA2 RID: 2978 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BA2")]
		[Address(RVA = "0x471EC0", Offset = "0x4712C0", VA = "0x10471EC0")]
		public static MethodInfo GetAnyStaticMethodValidated(this Type type, string name, Type[] types)
		{
			return null;
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x00006288 File Offset: 0x00004488
		[Token(Token = "0x6000BA3")]
		[Address(RVA = "0x472140", Offset = "0x471540", VA = "0x10472140")]
		private static bool MatchesArgumentTypes(this MethodInfo mi, Type[] argTypes)
		{
			return default(bool);
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BA4")]
		[Address(RVA = "0x472050", Offset = "0x471450", VA = "0x10472050")]
		public static Type GetReturnType(this MethodBase mi)
		{
			return null;
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x000062A0 File Offset: 0x000044A0
		[Token(Token = "0x6000BA5")]
		[Address(RVA = "0x4720F0", Offset = "0x4714F0", VA = "0x104720F0")]
		public static TypeCode GetTypeCode(this Type type)
		{
			return TypeCode.Empty;
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BA6")]
		[Address(RVA = "0x471F40", Offset = "0x471340", VA = "0x10471F40")]
		internal static ParameterInfo[] GetParametersCached(this MethodBase method)
		{
			return null;
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000BA7")]
		[Address(RVA = "0x472310", Offset = "0x471710", VA = "0x10472310")]
		static TypeExtensions()
		{
		}

		// Token: 0x0400042A RID: 1066
		[Token(Token = "0x400042A")]
		private static readonly CacheDict<MethodBase, ParameterInfo[]> s_paramInfoCache;
	}
}
