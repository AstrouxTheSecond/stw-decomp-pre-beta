using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001C9 RID: 457
	[Token(Token = "0x20001C9")]
	internal class Datatype_ENUMERATION : Datatype_NMTOKEN
	{
		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x00008628 File Offset: 0x00006828
		[Token(Token = "0x17000500")]
		public override XmlTokenizedType TokenizedType
		{
			[Token(Token = "0x6001185")]
			[Address(RVA = "0x390240", Offset = "0x38F640", VA = "0x10390240", Slot = "5")]
			get
			{
				return XmlTokenizedType.CDATA;
			}
		}

		// Token: 0x06001186 RID: 4486 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001186")]
		[Address(RVA = "0x81C880", Offset = "0x81BC80", VA = "0x1081C880")]
		public Datatype_ENUMERATION()
		{
		}
	}
}
