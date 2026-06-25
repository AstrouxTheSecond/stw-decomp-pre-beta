using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001B6 RID: 438
	[Token(Token = "0x20001B6")]
	internal class Datatype_IDREF : Datatype_NCName
	{
		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06001113 RID: 4371 RVA: 0x00008310 File Offset: 0x00006510
		[Token(Token = "0x170004C6")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x6001113")]
			[Address(RVA = "0x81C8A0", Offset = "0x81BCA0", VA = "0x1081C8A0", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06001114 RID: 4372 RVA: 0x00008328 File Offset: 0x00006528
		[Token(Token = "0x170004C7")]
		public override XmlTokenizedType TokenizedType
		{
			[Token(Token = "0x6001114")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "5")]
			get
			{
				return XmlTokenizedType.CDATA;
			}
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001115")]
		[Address(RVA = "0x81C880", Offset = "0x81BC80", VA = "0x1081C880")]
		public Datatype_IDREF()
		{
		}
	}
}
