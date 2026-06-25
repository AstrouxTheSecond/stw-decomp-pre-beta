using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000040 RID: 64
	[Token(Token = "0x2000040")]
	internal class SimpleBinaryExpression : BinaryExpression
	{
		// Token: 0x06000198 RID: 408 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000198")]
		[Address(RVA = "0xFE2B30", Offset = "0xFE1F30", VA = "0x10FE2B30")]
		internal SimpleBinaryExpression(ExpressionType nodeType, Expression left, Expression right, Type type)
		{
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00002778 File Offset: 0x00000978
		[Token(Token = "0x17000048")]
		public sealed override ExpressionType NodeType
		{
			[Token(Token = "0x6000199")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "4")]
			[CompilerGenerated]
			get
			{
				return ExpressionType.Add;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600019A RID: 410 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000049")]
		public sealed override Type Type
		{
			[Token(Token = "0x600019A")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "5")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x040000AF RID: 175
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000AF")]
		[CompilerGenerated]
		private readonly ExpressionType <NodeType>k__BackingField;

		// Token: 0x040000B0 RID: 176
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000B0")]
		[CompilerGenerated]
		private readonly Type <Type>k__BackingField;
	}
}
