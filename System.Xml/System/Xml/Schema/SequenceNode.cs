using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200017A RID: 378
	[Token(Token = "0x200017A")]
	internal sealed class SequenceNode : InteriorNode
	{
		// Token: 0x06000FA9 RID: 4009 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FA9")]
		[Address(RVA = "0x3A5390", Offset = "0x3A4790", VA = "0x103A5390", Slot = "5")]
		public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06000FAA RID: 4010 RVA: 0x000077B8 File Offset: 0x000059B8
		[Token(Token = "0x17000433")]
		public override bool IsNullable
		{
			[Token(Token = "0x6000FAA")]
			[Address(RVA = "0x3A5710", Offset = "0x3A4B10", VA = "0x103A5710", Slot = "6")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FAB")]
		[Address(RVA = "0x3A56F0", Offset = "0x3A4AF0", VA = "0x103A56F0", Slot = "4")]
		public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FAC")]
		[Address(RVA = "0x3A5700", Offset = "0x3A4B00", VA = "0x103A5700")]
		public SequenceNode()
		{
		}

		// Token: 0x0200017B RID: 379
		[Token(Token = "0x200017B")]
		private struct SequenceConstructPosContext
		{
			// Token: 0x06000FAD RID: 4013 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000FAD")]
			[Address(RVA = "0x3A5360", Offset = "0x3A4760", VA = "0x103A5360")]
			public SequenceConstructPosContext(SequenceNode node, BitSet firstpos, BitSet lastpos)
			{
			}

			// Token: 0x0400080B RID: 2059
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400080B")]
			public SequenceNode this_;

			// Token: 0x0400080C RID: 2060
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400080C")]
			public BitSet firstpos;

			// Token: 0x0400080D RID: 2061
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400080D")]
			public BitSet lastpos;

			// Token: 0x0400080E RID: 2062
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400080E")]
			public BitSet lastposLeft;

			// Token: 0x0400080F RID: 2063
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400080F")]
			public BitSet firstposRight;
		}
	}
}
