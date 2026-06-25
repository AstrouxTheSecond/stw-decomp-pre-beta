using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000192 RID: 402
	[Token(Token = "0x2000192")]
	internal class Datatype_anyAtomicType : Datatype_anySimpleType
	{
		// Token: 0x06001062 RID: 4194 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001062")]
		[Address(RVA = "0x81E740", Offset = "0x81DB40", VA = "0x1081E740", Slot = "25")]
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06001063 RID: 4195 RVA: 0x00007C38 File Offset: 0x00005E38
		[Token(Token = "0x17000467")]
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			[Token(Token = "0x6001063")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "19")]
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06001064 RID: 4196 RVA: 0x00007C50 File Offset: 0x00005E50
		[Token(Token = "0x17000468")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x6001064")]
			[Address(RVA = "0x3FB360", Offset = "0x3FA760", VA = "0x103FB360", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x06001065 RID: 4197 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001065")]
		[Address(RVA = "0x81E790", Offset = "0x81DB90", VA = "0x1081E790")]
		public Datatype_anyAtomicType()
		{
		}
	}
}
