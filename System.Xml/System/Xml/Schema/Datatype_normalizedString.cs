using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001AD RID: 429
	[Token(Token = "0x20001AD")]
	internal class Datatype_normalizedString : Datatype_string
	{
		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x060010FA RID: 4346 RVA: 0x000081A8 File Offset: 0x000063A8
		[Token(Token = "0x170004B7")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x60010FA")]
			[Address(RVA = "0x8233D0", Offset = "0x8227D0", VA = "0x108233D0", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x060010FB RID: 4347 RVA: 0x000081C0 File Offset: 0x000063C0
		[Token(Token = "0x170004B8")]
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			[Token(Token = "0x60010FB")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "19")]
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x060010FC RID: 4348 RVA: 0x000081D8 File Offset: 0x000063D8
		[Token(Token = "0x170004B9")]
		internal override bool HasValueFacets
		{
			[Token(Token = "0x60010FC")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "11")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060010FD RID: 4349 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60010FD")]
		[Address(RVA = "0x81C880", Offset = "0x81BC80", VA = "0x1081C880")]
		public Datatype_normalizedString()
		{
		}
	}
}
