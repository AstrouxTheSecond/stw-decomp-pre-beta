using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000275 RID: 629
	[Token(Token = "0x2000275")]
	internal class XmlUnionConverter : XmlBaseConverter
	{
		// Token: 0x0600191D RID: 6429 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600191D")]
		[Address(RVA = "0x285E40", Offset = "0x285240", VA = "0x10285E40")]
		protected XmlUnionConverter(XmlSchemaType schemaType)
		{
		}

		// Token: 0x0600191E RID: 6430 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600191E")]
		[Address(RVA = "0x285DF0", Offset = "0x2851F0", VA = "0x10285DF0")]
		public static XmlValueConverter Create(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x0600191F RID: 6431 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600191F")]
		[Address(RVA = "0x285A10", Offset = "0x284E10", VA = "0x10285A10", Slot = "61")]
		public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x04000D54 RID: 3412
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000D54")]
		private XmlValueConverter[] converters;

		// Token: 0x04000D55 RID: 3413
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000D55")]
		private bool hasAtomicMember;

		// Token: 0x04000D56 RID: 3414
		[FieldOffset(Offset = "0x19")]
		[Token(Token = "0x4000D56")]
		private bool hasListMember;
	}
}
