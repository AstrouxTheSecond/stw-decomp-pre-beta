using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x0200003D RID: 61
	[Token(Token = "0x200003D")]
	internal class AssignBinaryExpression : BinaryExpression
	{
		// Token: 0x0600018F RID: 399 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600018F")]
		[Address(RVA = "0x44EEA0", Offset = "0x44E2A0", VA = "0x1044EEA0")]
		internal AssignBinaryExpression(Expression left, Expression right)
		{
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000044")]
		public sealed override Type Type
		{
			[Token(Token = "0x6000190")]
			[Address(RVA = "0x44EF10", Offset = "0x44E310", VA = "0x1044EF10", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00002748 File Offset: 0x00000948
		[Token(Token = "0x17000045")]
		public sealed override ExpressionType NodeType
		{
			[Token(Token = "0x6000191")]
			[Address(RVA = "0x44EF00", Offset = "0x44E300", VA = "0x1044EF00", Slot = "4")]
			get
			{
				return ExpressionType.Add;
			}
		}
	}
}
