using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x0200003F RID: 63
	[Token(Token = "0x200003F")]
	internal sealed class OpAssignMethodConversionBinaryExpression : MethodBinaryExpression
	{
		// Token: 0x06000196 RID: 406 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000196")]
		[Address(RVA = "0xFE0380", Offset = "0xFDF780", VA = "0x10FE0380")]
		internal OpAssignMethodConversionBinaryExpression(ExpressionType nodeType, Expression left, Expression right, Type type, MethodInfo method, LambdaExpression conversion)
		{
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000197")]
		[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00", Slot = "11")]
		internal override LambdaExpression GetConversion()
		{
			return null;
		}

		// Token: 0x040000AE RID: 174
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40000AE")]
		private readonly LambdaExpression _conversion;
	}
}
