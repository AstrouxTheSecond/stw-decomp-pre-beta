using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x0200003E RID: 62
	[Token(Token = "0x200003E")]
	internal sealed class CoalesceConversionBinaryExpression : BinaryExpression
	{
		// Token: 0x06000192 RID: 402 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000192")]
		[Address(RVA = "0x452600", Offset = "0x451A00", VA = "0x10452600")]
		internal CoalesceConversionBinaryExpression(Expression left, Expression right, LambdaExpression conversion)
		{
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000193")]
		[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "11")]
		internal override LambdaExpression GetConversion()
		{
			return null;
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00002760 File Offset: 0x00000960
		[Token(Token = "0x17000046")]
		public sealed override ExpressionType NodeType
		{
			[Token(Token = "0x6000194")]
			[Address(RVA = "0x1F03C0", Offset = "0x1EF7C0", VA = "0x101F03C0", Slot = "4")]
			get
			{
				return ExpressionType.Add;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000047")]
		public sealed override Type Type
		{
			[Token(Token = "0x6000195")]
			[Address(RVA = "0x452670", Offset = "0x451A70", VA = "0x10452670", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x040000AD RID: 173
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000AD")]
		private readonly LambdaExpression _conversion;
	}
}
