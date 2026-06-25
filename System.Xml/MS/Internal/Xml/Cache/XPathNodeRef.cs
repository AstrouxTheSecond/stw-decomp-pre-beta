using System;
using Cpp2IlInjected;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x02000018 RID: 24
	[Token(Token = "0x2000018")]
	internal struct XPathNodeRef
	{
		// Token: 0x06000085 RID: 133 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000085")]
		[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
		public XPathNodeRef(XPathNode[] page, int idx)
		{
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700003E")]
		public XPathNode[] Page
		{
			[Token(Token = "0x6000086")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00002568 File Offset: 0x00000768
		[Token(Token = "0x1700003F")]
		public int Index
		{
			[Token(Token = "0x6000087")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00002580 File Offset: 0x00000780
		[Token(Token = "0x6000088")]
		[Address(RVA = "0x659CE0", Offset = "0x6590E0", VA = "0x10659CE0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x040000A4 RID: 164
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000A4")]
		private XPathNode[] page;

		// Token: 0x040000A5 RID: 165
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40000A5")]
		private int idx;
	}
}
