using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x0200003C RID: 60
	[Token(Token = "0x200003C")]
	internal sealed class LogicalBinaryExpression : BinaryExpression
	{
		// Token: 0x0600018C RID: 396 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600018C")]
		[Address(RVA = "0xA11070", Offset = "0xA10470", VA = "0x10A11070")]
		internal LogicalBinaryExpression(ExpressionType nodeType, Expression left, Expression right)
		{
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000042")]
		public sealed override Type Type
		{
			[Token(Token = "0x600018D")]
			[Address(RVA = "0xA110A0", Offset = "0xA104A0", VA = "0x10A110A0", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00002730 File Offset: 0x00000930
		[Token(Token = "0x17000043")]
		public sealed override ExpressionType NodeType
		{
			[Token(Token = "0x600018E")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "4")]
			[CompilerGenerated]
			get
			{
				return ExpressionType.Add;
			}
		}

		// Token: 0x040000AC RID: 172
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000AC")]
		[CompilerGenerated]
		private readonly ExpressionType <NodeType>k__BackingField;
	}
}
