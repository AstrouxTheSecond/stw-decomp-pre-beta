using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000167 RID: 359
	[Token(Token = "0x2000167")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal sealed class BitSet
	{
		// Token: 0x06000F40 RID: 3904 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F40")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		private BitSet()
		{
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F41")]
		[Address(RVA = "0x3BE690", Offset = "0x3BDA90", VA = "0x103BE690")]
		public BitSet(int count)
		{
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06000F42 RID: 3906 RVA: 0x000073F8 File Offset: 0x000055F8
		[Token(Token = "0x17000411")]
		public int Count
		{
			[Token(Token = "0x6000F42")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000F43 RID: 3907 RVA: 0x00007410 File Offset: 0x00005610
		[Token(Token = "0x17000412")]
		public bool Item
		{
			[Token(Token = "0x6000F43")]
			[Address(RVA = "0x3BE400", Offset = "0x3BD800", VA = "0x103BE400")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F44")]
		[Address(RVA = "0x3BE110", Offset = "0x3BD510", VA = "0x103BE110")]
		public void Clear()
		{
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F45")]
		[Address(RVA = "0x3BE620", Offset = "0x3BDA20", VA = "0x103BE620")]
		public void Set(int index)
		{
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x00007428 File Offset: 0x00005628
		[Token(Token = "0x6000F46")]
		[Address(RVA = "0x3BE400", Offset = "0x3BD800", VA = "0x103BE400")]
		public bool Get(int index)
		{
			return default(bool);
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x00007440 File Offset: 0x00005640
		[Token(Token = "0x6000F47")]
		[Address(RVA = "0x3BE520", Offset = "0x3BD920", VA = "0x103BE520")]
		public int NextSet(int startFrom)
		{
			return 0;
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F48")]
		[Address(RVA = "0x3BE050", Offset = "0x3BD450", VA = "0x103BE050")]
		public void And(BitSet other)
		{
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F49")]
		[Address(RVA = "0x3BE5A0", Offset = "0x3BD9A0", VA = "0x103BE5A0")]
		public void Or(BitSet other)
		{
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x00007458 File Offset: 0x00005658
		[Token(Token = "0x6000F4A")]
		[Address(RVA = "0x3BE3C0", Offset = "0x3BD7C0", VA = "0x103BE3C0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x00007470 File Offset: 0x00005670
		[Token(Token = "0x6000F4B")]
		[Address(RVA = "0x3BE290", Offset = "0x3BD690", VA = "0x103BE290", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F4C")]
		[Address(RVA = "0x3BE170", Offset = "0x3BD570", VA = "0x103BE170")]
		public BitSet Clone()
		{
			return null;
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000F4D RID: 3917 RVA: 0x00007488 File Offset: 0x00005688
		[Token(Token = "0x17000413")]
		public bool IsEmpty
		{
			[Token(Token = "0x6000F4D")]
			[Address(RVA = "0x3BE6E0", Offset = "0x3BDAE0", VA = "0x103BE6E0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x000074A0 File Offset: 0x000056A0
		[Token(Token = "0x6000F4E")]
		[Address(RVA = "0x3BE460", Offset = "0x3BD860", VA = "0x103BE460")]
		public bool Intersects(BitSet other)
		{
			return default(bool);
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x000074B8 File Offset: 0x000056B8
		[Token(Token = "0x6000F4F")]
		[Address(RVA = "0x3BE680", Offset = "0x3BDA80", VA = "0x103BE680")]
		private int Subscript(int bitIndex)
		{
			return 0;
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F50")]
		[Address(RVA = "0x3BE210", Offset = "0x3BD610", VA = "0x103BE210")]
		private void EnsureLength(int nRequiredLength)
		{
		}

		// Token: 0x040007CF RID: 1999
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40007CF")]
		private int count;

		// Token: 0x040007D0 RID: 2000
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40007D0")]
		private uint[] bits;
	}
}
