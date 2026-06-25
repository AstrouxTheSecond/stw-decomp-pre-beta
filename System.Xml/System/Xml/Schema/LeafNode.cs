using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000177 RID: 375
	[Token(Token = "0x2000177")]
	internal class LeafNode : SyntaxTreeNode
	{
		// Token: 0x06000F97 RID: 3991 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F97")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public LeafNode(int pos)
		{
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06000F98 RID: 3992 RVA: 0x00007770 File Offset: 0x00005970
		// (set) Token: 0x06000F99 RID: 3993 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700042E")]
		public int Pos
		{
			[Token(Token = "0x6000F98")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000F99")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F9A")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "4")]
		public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F9B")]
		[Address(RVA = "0x1CA050", Offset = "0x1C9450", VA = "0x101CA050", Slot = "5")]
		public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06000F9C RID: 3996 RVA: 0x00007788 File Offset: 0x00005988
		[Token(Token = "0x1700042F")]
		public override bool IsNullable
		{
			[Token(Token = "0x6000F9C")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "6")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x04000806 RID: 2054
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000806")]
		private int pos;
	}
}
