using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Cpp2IlInjected;

namespace System.Dynamic.Utils
{
	// Token: 0x0200025F RID: 607
	[Token(Token = "0x200025F")]
	internal static class ContractUtils
	{
		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000B8D RID: 2957 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000267")]
		[ExcludeFromCodeCoverage]
		public static Exception Unreachable
		{
			[Token(Token = "0x6000B8D")]
			[Address(RVA = "0x452EE0", Offset = "0x4522E0", VA = "0x10452EE0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B8E")]
		[Address(RVA = "0x452E90", Offset = "0x452290", VA = "0x10452E90")]
		public static void Requires(bool precondition, string paramName)
		{
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B8F")]
		[Address(RVA = "0x452E30", Offset = "0x452230", VA = "0x10452E30")]
		public static void RequiresNotNull(object value, string paramName)
		{
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B90")]
		[Address(RVA = "0x452DC0", Offset = "0x4521C0", VA = "0x10452DC0")]
		public static void RequiresNotNull(object value, string paramName, int index)
		{
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B91")]
		[Address(RVA = "0x5CEAA0", Offset = "0x5CDEA0", VA = "0x105CEAA0")]
		public static void RequiresNotNullItems<T>(IList<T> array, string arrayName)
		{
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B92")]
		[Address(RVA = "0x452D60", Offset = "0x452160", VA = "0x10452D60")]
		private static string GetParamName(string paramName, int index)
		{
			return null;
		}
	}
}
