using System;
using System.Collections.ObjectModel;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x020000AD RID: 173
	[Token(Token = "0x20000AD")]
	internal sealed class NewArrayInitExpression : NewArrayExpression
	{
		// Token: 0x060004A5 RID: 1189 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004A5")]
		[Address(RVA = "0xFDFE50", Offset = "0xFDF250", VA = "0x10FDFE50")]
		internal NewArrayInitExpression(Type type, ReadOnlyCollection<Expression> expressions)
		{
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x00002F40 File Offset: 0x00001140
		[Token(Token = "0x170000D0")]
		public sealed override ExpressionType NodeType
		{
			[Token(Token = "0x60004A6")]
			[Address(RVA = "0x823C40", Offset = "0x823040", VA = "0x10823C40", Slot = "4")]
			get
			{
				return ExpressionType.Add;
			}
		}
	}
}
