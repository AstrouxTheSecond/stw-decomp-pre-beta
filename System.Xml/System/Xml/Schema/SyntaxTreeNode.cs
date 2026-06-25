using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000176 RID: 374
	[Token(Token = "0x2000176")]
	internal abstract class SyntaxTreeNode
	{
		// Token: 0x06000F92 RID: 3986
		[Token(Token = "0x6000F92")]
		[Address(Slot = "4")]
		public abstract void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions);

		// Token: 0x06000F93 RID: 3987
		[Token(Token = "0x6000F93")]
		[Address(Slot = "5")]
		public abstract void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos);

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000F94 RID: 3988
		[Token(Token = "0x1700042C")]
		public abstract bool IsNullable { [Token(Token = "0x6000F94")] [Address(Slot = "6")] get; }

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06000F95 RID: 3989 RVA: 0x00007758 File Offset: 0x00005958
		[Token(Token = "0x1700042D")]
		public virtual bool IsRangeNode
		{
			[Token(Token = "0x6000F95")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F96")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected SyntaxTreeNode()
		{
		}
	}
}
