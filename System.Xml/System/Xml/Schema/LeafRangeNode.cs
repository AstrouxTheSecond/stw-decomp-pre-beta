using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000180 RID: 384
	[Token(Token = "0x2000180")]
	internal sealed class LeafRangeNode : LeafNode
	{
		// Token: 0x06000FBC RID: 4028 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FBC")]
		[Address(RVA = "0x1CA100", Offset = "0x1C9500", VA = "0x101CA100")]
		public LeafRangeNode(decimal min, decimal max)
		{
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FBD")]
		[Address(RVA = "0x1CA130", Offset = "0x1C9530", VA = "0x101CA130")]
		public LeafRangeNode(int pos, decimal min, decimal max)
		{
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000FBE RID: 4030 RVA: 0x00007830 File Offset: 0x00005A30
		[Token(Token = "0x17000438")]
		public decimal Max
		{
			[Token(Token = "0x6000FBE")]
			[Address(RVA = "0x1CA170", Offset = "0x1C9570", VA = "0x101CA170")]
			get
			{
				return 0m;
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000FBF RID: 4031 RVA: 0x00007848 File Offset: 0x00005A48
		[Token(Token = "0x17000439")]
		public decimal Min
		{
			[Token(Token = "0x6000FBF")]
			[Address(RVA = "0x1CA190", Offset = "0x1C9590", VA = "0x101CA190")]
			get
			{
				return 0m;
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000FC0 RID: 4032 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000FC1 RID: 4033 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700043A")]
		public BitSet NextIteration
		{
			[Token(Token = "0x6000FC0")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000FC1")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
			set
			{
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000FC2 RID: 4034 RVA: 0x00007860 File Offset: 0x00005A60
		[Token(Token = "0x1700043B")]
		public override bool IsRangeNode
		{
			[Token(Token = "0x6000FC2")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FC3")]
		[Address(RVA = "0x1CA0C0", Offset = "0x1C94C0", VA = "0x101CA0C0", Slot = "4")]
		public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
		}

		// Token: 0x04000810 RID: 2064
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000810")]
		private decimal min;

		// Token: 0x04000811 RID: 2065
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000811")]
		private decimal max;

		// Token: 0x04000812 RID: 2066
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000812")]
		private BitSet nextIteration;
	}
}
