using System;
using System.Collections.ObjectModel;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x020000AE RID: 174
	[Token(Token = "0x20000AE")]
	internal sealed class NewArrayBoundsExpression : NewArrayExpression
	{
		// Token: 0x060004A7 RID: 1191 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004A7")]
		[Address(RVA = "0xFDFE50", Offset = "0xFDF250", VA = "0x10FDFE50")]
		internal NewArrayBoundsExpression(Type type, ReadOnlyCollection<Expression> expressions)
		{
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x00002F58 File Offset: 0x00001158
		[Token(Token = "0x170000D1")]
		public sealed override ExpressionType NodeType
		{
			[Token(Token = "0x60004A8")]
			[Address(RVA = "0x822B80", Offset = "0x821F80", VA = "0x10822B80", Slot = "4")]
			get
			{
				return ExpressionType.Add;
			}
		}
	}
}
