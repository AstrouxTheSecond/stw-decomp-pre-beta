using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000041 RID: 65
	[Token(Token = "0x2000041")]
	internal class MethodBinaryExpression : SimpleBinaryExpression
	{
		// Token: 0x0600019B RID: 411 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600019B")]
		[Address(RVA = "0xA11470", Offset = "0xA10870", VA = "0x10A11470")]
		internal MethodBinaryExpression(ExpressionType nodeType, Expression left, Expression right, Type type, MethodInfo method)
		{
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019C")]
		[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10", Slot = "10")]
		internal override MethodInfo GetMethod()
		{
			return null;
		}

		// Token: 0x040000B1 RID: 177
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000B1")]
		private readonly MethodInfo _method;
	}
}
