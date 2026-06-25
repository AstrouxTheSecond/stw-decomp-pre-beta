using System;
using Cpp2IlInjected;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x0200001A RID: 26
	[Token(Token = "0x200001A")]
	internal sealed class XPathNodePageInfo
	{
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00002628 File Offset: 0x00000828
		[Token(Token = "0x17000040")]
		public int PageNumber
		{
			[Token(Token = "0x600008F")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00002640 File Offset: 0x00000840
		[Token(Token = "0x17000041")]
		public int NodeCount
		{
			[Token(Token = "0x6000090")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000042")]
		public XPathNode[] NextPage
		{
			[Token(Token = "0x6000091")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x040000A6 RID: 166
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000A6")]
		private int pageNum;

		// Token: 0x040000A7 RID: 167
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000A7")]
		private int nodeCount;

		// Token: 0x040000A8 RID: 168
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000A8")]
		private XPathNode[] pageNext;
	}
}
