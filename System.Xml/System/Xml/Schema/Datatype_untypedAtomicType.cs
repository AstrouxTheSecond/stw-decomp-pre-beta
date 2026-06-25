using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000193 RID: 403
	[Token(Token = "0x2000193")]
	internal class Datatype_untypedAtomicType : Datatype_anyAtomicType
	{
		// Token: 0x06001066 RID: 4198 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001066")]
		[Address(RVA = "0x8256F0", Offset = "0x824AF0", VA = "0x108256F0", Slot = "25")]
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06001067 RID: 4199 RVA: 0x00007C68 File Offset: 0x00005E68
		[Token(Token = "0x17000469")]
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			[Token(Token = "0x6001067")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "19")]
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06001068 RID: 4200 RVA: 0x00007C80 File Offset: 0x00005E80
		[Token(Token = "0x1700046A")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x6001068")]
			[Address(RVA = "0x5AD470", Offset = "0x5AC870", VA = "0x105AD470", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x06001069 RID: 4201 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001069")]
		[Address(RVA = "0x825740", Offset = "0x824B40", VA = "0x10825740")]
		public Datatype_untypedAtomicType()
		{
		}
	}
}
