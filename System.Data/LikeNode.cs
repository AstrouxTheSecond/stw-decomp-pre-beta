using System;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x0200004E RID: 78
	[Token(Token = "0x200004E")]
	internal sealed class LikeNode : BinaryNode
	{
		// Token: 0x060004FF RID: 1279 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004FF")]
		[Address(RVA = "0x4D00E0", Offset = "0x4CF4E0", VA = "0x104D00E0")]
		internal LikeNode(DataTable table, int op, ExpressionNode left, ExpressionNode right)
		{
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000500")]
		[Address(RVA = "0x4CF960", Offset = "0x4CED60", VA = "0x104CF960", Slot = "7")]
		internal override object Eval(DataRow row, DataRowVersion version)
		{
			return null;
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000501")]
		[Address(RVA = "0x4CF6A0", Offset = "0x4CEAA0", VA = "0x104CF6A0")]
		internal string AnalyzePattern(string pat)
		{
			return null;
		}

		// Token: 0x04000191 RID: 401
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000191")]
		private int _kind;

		// Token: 0x04000192 RID: 402
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000192")]
		private string _pattern;
	}
}
