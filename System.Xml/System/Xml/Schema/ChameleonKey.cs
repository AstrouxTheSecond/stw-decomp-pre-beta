using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000168 RID: 360
	[Token(Token = "0x2000168")]
	internal class ChameleonKey
	{
		// Token: 0x06000F51 RID: 3921 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F51")]
		[Address(RVA = "0x3BE870", Offset = "0x3BDC70", VA = "0x103BE870")]
		public ChameleonKey(string ns, XmlSchema originalSchema)
		{
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x000074D0 File Offset: 0x000056D0
		[Token(Token = "0x6000F52")]
		[Address(RVA = "0x3BE7E0", Offset = "0x3BDBE0", VA = "0x103BE7E0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x000074E8 File Offset: 0x000056E8
		[Token(Token = "0x6000F53")]
		[Address(RVA = "0x3BE730", Offset = "0x3BDB30", VA = "0x103BE730", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x040007D1 RID: 2001
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40007D1")]
		internal string targetNS;

		// Token: 0x040007D2 RID: 2002
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40007D2")]
		internal Uri chameleonLocation;

		// Token: 0x040007D3 RID: 2003
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007D3")]
		internal XmlSchema originalSchema;

		// Token: 0x040007D4 RID: 2004
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40007D4")]
		private int hashCode;
	}
}
