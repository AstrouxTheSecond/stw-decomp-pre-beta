using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000270 RID: 624
	[Token(Token = "0x2000270")]
	internal class XmlStringConverter : XmlBaseConverter
	{
		// Token: 0x060018CC RID: 6348 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60018CC")]
		[Address(RVA = "0x2859C0", Offset = "0x284DC0", VA = "0x102859C0")]
		protected XmlStringConverter(XmlSchemaType schemaType)
		{
		}

		// Token: 0x060018CD RID: 6349 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018CD")]
		[Address(RVA = "0x285770", Offset = "0x284B70", VA = "0x10285770")]
		public static XmlValueConverter Create(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x060018CE RID: 6350 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018CE")]
		[Address(RVA = "0x2857F0", Offset = "0x284BF0", VA = "0x102857F0", Slot = "52")]
		public override string ToString(object value, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x060018CF RID: 6351 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018CF")]
		[Address(RVA = "0x2850C0", Offset = "0x2844C0", VA = "0x102850C0", Slot = "59")]
		public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x060018D0 RID: 6352 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018D0")]
		[Address(RVA = "0x285320", Offset = "0x284720", VA = "0x10285320", Slot = "61")]
		public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}
	}
}
