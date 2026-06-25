using System;
using System.Linq.Expressions;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200004C RID: 76
	[Token(Token = "0x200004C")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	internal class NoThrowExpressionVisitor : ExpressionVisitor
	{
		// Token: 0x06000187 RID: 391 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000187")]
		[Address(RVA = "0xFFF240", Offset = "0xFFE640", VA = "0x10FFF240", Slot = "7")]
		protected override Expression VisitConditional(ConditionalExpression node)
		{
			return null;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000188")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public NoThrowExpressionVisitor()
		{
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000189")]
		[Address(RVA = "0xFFF320", Offset = "0xFFE720", VA = "0x10FFF320")]
		static NoThrowExpressionVisitor()
		{
		}

		// Token: 0x04000162 RID: 354
		[Token(Token = "0x4000162")]
		internal static readonly object ErrorResult;
	}
}
