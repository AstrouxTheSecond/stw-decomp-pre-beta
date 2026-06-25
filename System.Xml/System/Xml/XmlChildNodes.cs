using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000AA RID: 170
	[Token(Token = "0x20000AA")]
	internal class XmlChildNodes : XmlNodeList
	{
		// Token: 0x06000838 RID: 2104 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000838")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public XmlChildNodes(XmlNode container)
		{
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000839")]
		[Address(RVA = "0x385BF0", Offset = "0x384FF0", VA = "0x10385BF0", Slot = "6")]
		public override XmlNode Item(int i)
		{
			return null;
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x0600083A RID: 2106 RVA: 0x00004F80 File Offset: 0x00003180
		[Token(Token = "0x17000224")]
		public override int Count
		{
			[Token(Token = "0x600083A")]
			[Address(RVA = "0x385C50", Offset = "0x385050", VA = "0x10385C50", Slot = "7")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600083B")]
		[Address(RVA = "0x385B30", Offset = "0x384F30", VA = "0x10385B30", Slot = "8")]
		public override IEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x040004DA RID: 1242
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004DA")]
		private XmlNode container;
	}
}
