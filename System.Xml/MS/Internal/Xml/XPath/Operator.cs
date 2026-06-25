using System;
using System.Xml.XPath;
using Cpp2IlInjected;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200000E RID: 14
	[Token(Token = "0x200000E")]
	internal class Operator : AstNode
	{
		// Token: 0x06000025 RID: 37 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000025")]
		[Address(RVA = "0x2A1560", Offset = "0x2A0960", VA = "0x102A1560")]
		public Operator(Operator.Op op, AstNode opnd1, AstNode opnd2)
		{
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002190 File Offset: 0x00000390
		[Token(Token = "0x17000014")]
		public override AstNode.AstType Type
		{
			[Token(Token = "0x6000026")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return AstNode.AstType.Axis;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000027 RID: 39 RVA: 0x000021A8 File Offset: 0x000003A8
		[Token(Token = "0x17000015")]
		public override XPathResultType ReturnType
		{
			[Token(Token = "0x6000027")]
			[Address(RVA = "0x658E20", Offset = "0x658220", VA = "0x10658E20", Slot = "5")]
			get
			{
				return XPathResultType.Number;
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000028")]
		[Address(RVA = "0x658DD0", Offset = "0x6581D0", VA = "0x10658DD0")]
		static Operator()
		{
		}

		// Token: 0x04000048 RID: 72
		[Token(Token = "0x4000048")]
		private static Operator.Op[] invertOp;

		// Token: 0x04000049 RID: 73
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000049")]
		private Operator.Op opType;

		// Token: 0x0400004A RID: 74
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400004A")]
		private AstNode opnd1;

		// Token: 0x0400004B RID: 75
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400004B")]
		private AstNode opnd2;

		// Token: 0x0200000F RID: 15
		[Token(Token = "0x200000F")]
		public enum Op
		{
			// Token: 0x0400004D RID: 77
			[Token(Token = "0x400004D")]
			INVALID,
			// Token: 0x0400004E RID: 78
			[Token(Token = "0x400004E")]
			OR,
			// Token: 0x0400004F RID: 79
			[Token(Token = "0x400004F")]
			AND,
			// Token: 0x04000050 RID: 80
			[Token(Token = "0x4000050")]
			EQ,
			// Token: 0x04000051 RID: 81
			[Token(Token = "0x4000051")]
			NE,
			// Token: 0x04000052 RID: 82
			[Token(Token = "0x4000052")]
			LT,
			// Token: 0x04000053 RID: 83
			[Token(Token = "0x4000053")]
			LE,
			// Token: 0x04000054 RID: 84
			[Token(Token = "0x4000054")]
			GT,
			// Token: 0x04000055 RID: 85
			[Token(Token = "0x4000055")]
			GE,
			// Token: 0x04000056 RID: 86
			[Token(Token = "0x4000056")]
			PLUS,
			// Token: 0x04000057 RID: 87
			[Token(Token = "0x4000057")]
			MINUS,
			// Token: 0x04000058 RID: 88
			[Token(Token = "0x4000058")]
			MUL,
			// Token: 0x04000059 RID: 89
			[Token(Token = "0x4000059")]
			DIV,
			// Token: 0x0400005A RID: 90
			[Token(Token = "0x400005A")]
			MOD,
			// Token: 0x0400005B RID: 91
			[Token(Token = "0x400005B")]
			UNION
		}
	}
}
