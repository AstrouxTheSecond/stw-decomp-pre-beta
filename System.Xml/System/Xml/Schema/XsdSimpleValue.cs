using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000189 RID: 393
	[Token(Token = "0x2000189")]
	internal class XsdSimpleValue
	{
		// Token: 0x06001007 RID: 4103 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001007")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		public XsdSimpleValue(XmlSchemaSimpleType st, object value)
		{
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06001008 RID: 4104 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000441")]
		public XmlSchemaSimpleType XmlType
		{
			[Token(Token = "0x6001008")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06001009 RID: 4105 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000442")]
		public object TypedValue
		{
			[Token(Token = "0x6001009")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000839 RID: 2105
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000839")]
		private XmlSchemaSimpleType xmlType;

		// Token: 0x0400083A RID: 2106
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400083A")]
		private object typedValue;
	}
}
