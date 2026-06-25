using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq.Expressions;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Dynamic.Utils
{
	// Token: 0x02000261 RID: 609
	[Token(Token = "0x2000261")]
	internal static class ExpressionUtils
	{
		// Token: 0x06000B94 RID: 2964 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B94")]
		[Address(RVA = "0x308630", Offset = "0x307A30", VA = "0x10308630")]
		public static ReadOnlyCollection<T> ReturnReadOnly<T>(ref IReadOnlyList<T> collection)
		{
			return null;
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B95")]
		[Address(RVA = "0xBE0830", Offset = "0xBDFC30", VA = "0x10BE0830")]
		public static T ReturnObject<T>(object collectionOrT) where T : class
		{
			return null;
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B96")]
		[Address(RVA = "0x459920", Offset = "0x458D20", VA = "0x10459920")]
		public static void ValidateArgumentTypes(MethodBase method, ExpressionType nodeKind, ref ReadOnlyCollection<Expression> arguments, string methodParamName)
		{
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B97")]
		[Address(RVA = "0x459860", Offset = "0x458C60", VA = "0x10459860")]
		public static void ValidateArgumentCount(MethodBase method, ExpressionType nodeKind, int count, ParameterInfo[] pis)
		{
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B98")]
		[Address(RVA = "0x459B30", Offset = "0x458F30", VA = "0x10459B30")]
		public static Expression ValidateOneArgument(MethodBase method, ExpressionType nodeKind, Expression arguments, ParameterInfo pi, string methodParamName, string argumentParamName, int index = -1)
		{
			return null;
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B99")]
		[Address(RVA = "0x459540", Offset = "0x458940", VA = "0x10459540")]
		public static void RequiresCanRead(Expression expression, string paramName)
		{
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B9A")]
		[Address(RVA = "0x459560", Offset = "0x458960", VA = "0x10459560")]
		public static void RequiresCanRead(Expression expression, string paramName, int idx)
		{
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x00006240 File Offset: 0x00004440
		[Token(Token = "0x6000B9B")]
		[Address(RVA = "0x459720", Offset = "0x458B20", VA = "0x10459720")]
		public static bool TryQuote(Type parameterType, ref Expression argument)
		{
			return default(bool);
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B9C")]
		[Address(RVA = "0x4594D0", Offset = "0x4588D0", VA = "0x104594D0")]
		internal static ParameterInfo[] GetParametersForValidation(MethodBase method, ExpressionType nodeKind)
		{
			return null;
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x00006258 File Offset: 0x00004458
		[Token(Token = "0x6000B9D")]
		[Address(RVA = "0x489720", Offset = "0x488B20", VA = "0x10489720")]
		internal static bool SameElements<T>(ref IEnumerable<T> replacement, IReadOnlyList<T> current) where T : class
		{
			return default(bool);
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x00006270 File Offset: 0x00004470
		[Token(Token = "0x6000B9E")]
		[Address(RVA = "0x4894A0", Offset = "0x4888A0", VA = "0x104894A0")]
		private static bool SameElementsInCollection<T>(ICollection<T> replacement, IReadOnlyList<T> current) where T : class
		{
			return default(bool);
		}
	}
}
