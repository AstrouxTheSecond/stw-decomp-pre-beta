using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200026F RID: 623
	[Token(Token = "0x200026F")]
	internal class XmlMiscConverter : XmlBaseConverter
	{
		// Token: 0x060018C5 RID: 6341 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60018C5")]
		[Address(RVA = "0x766540", Offset = "0x765940", VA = "0x10766540")]
		protected XmlMiscConverter(XmlSchemaType schemaType)
		{
		}

		// Token: 0x060018C6 RID: 6342 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018C6")]
		[Address(RVA = "0x765E10", Offset = "0x765210", VA = "0x10765E10")]
		public static XmlValueConverter Create(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x060018C7 RID: 6343 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018C7")]
		[Address(RVA = "0x765E90", Offset = "0x765290", VA = "0x10765E90", Slot = "52")]
		public override string ToString(object value, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x060018C8 RID: 6344 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018C8")]
		[Address(RVA = "0x7657E0", Offset = "0x764BE0", VA = "0x107657E0", Slot = "59")]
		public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x060018C9 RID: 6345 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018C9")]
		[Address(RVA = "0x764970", Offset = "0x763D70", VA = "0x10764970", Slot = "61")]
		public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x060018CA RID: 6346 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018CA")]
		[Address(RVA = "0x764760", Offset = "0x763B60", VA = "0x10764760")]
		private object ChangeTypeWildcardDestination(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x060018CB RID: 6347 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018CB")]
		[Address(RVA = "0x764850", Offset = "0x763C50", VA = "0x10764850")]
		private object ChangeTypeWildcardSource(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}
	}
}
