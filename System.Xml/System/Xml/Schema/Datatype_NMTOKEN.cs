using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001B2 RID: 434
	[Token(Token = "0x20001B2")]
	internal class Datatype_NMTOKEN : Datatype_token
	{
		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06001108 RID: 4360 RVA: 0x00008280 File Offset: 0x00006480
		[Token(Token = "0x170004C0")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x6001108")]
			[Address(RVA = "0x1F41D0", Offset = "0x1F35D0", VA = "0x101F41D0", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06001109 RID: 4361 RVA: 0x00008298 File Offset: 0x00006498
		[Token(Token = "0x170004C1")]
		public override XmlTokenizedType TokenizedType
		{
			[Token(Token = "0x6001109")]
			[Address(RVA = "0x5B4590", Offset = "0x5B3990", VA = "0x105B4590", Slot = "5")]
			get
			{
				return XmlTokenizedType.CDATA;
			}
		}

		// Token: 0x0600110A RID: 4362 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600110A")]
		[Address(RVA = "0x81C880", Offset = "0x81BC80", VA = "0x1081C880")]
		public Datatype_NMTOKEN()
		{
		}
	}
}
