using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001AE RID: 430
	[Token(Token = "0x20001AE")]
	internal class Datatype_normalizedStringV1Compat : Datatype_string
	{
		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x060010FE RID: 4350 RVA: 0x000081F0 File Offset: 0x000063F0
		[Token(Token = "0x170004BA")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x60010FE")]
			[Address(RVA = "0x8233D0", Offset = "0x8227D0", VA = "0x108233D0", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x060010FF RID: 4351 RVA: 0x00008208 File Offset: 0x00006408
		[Token(Token = "0x170004BB")]
		internal override bool HasValueFacets
		{
			[Token(Token = "0x60010FF")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "11")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001100 RID: 4352 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001100")]
		[Address(RVA = "0x81C880", Offset = "0x81BC80", VA = "0x1081C880")]
		public Datatype_normalizedStringV1Compat()
		{
		}
	}
}
