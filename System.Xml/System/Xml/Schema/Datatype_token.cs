using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001AF RID: 431
	[Token(Token = "0x20001AF")]
	internal class Datatype_token : Datatype_normalizedString
	{
		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06001101 RID: 4353 RVA: 0x00008220 File Offset: 0x00006420
		[Token(Token = "0x170004BC")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x6001101")]
			[Address(RVA = "0x823C40", Offset = "0x823040", VA = "0x10823C40", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06001102 RID: 4354 RVA: 0x00008238 File Offset: 0x00006438
		[Token(Token = "0x170004BD")]
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			[Token(Token = "0x6001102")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "19")]
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x06001103 RID: 4355 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001103")]
		[Address(RVA = "0x81C880", Offset = "0x81BC80", VA = "0x1081C880")]
		public Datatype_token()
		{
		}
	}
}
