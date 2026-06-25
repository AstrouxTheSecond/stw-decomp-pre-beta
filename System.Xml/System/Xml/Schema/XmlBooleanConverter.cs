using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200026E RID: 622
	[Token(Token = "0x200026E")]
	internal class XmlBooleanConverter : XmlBaseConverter
	{
		// Token: 0x060018BC RID: 6332 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60018BC")]
		[Address(RVA = "0x7606D0", Offset = "0x75FAD0", VA = "0x107606D0")]
		protected XmlBooleanConverter(XmlSchemaType schemaType)
		{
		}

		// Token: 0x060018BD RID: 6333 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018BD")]
		[Address(RVA = "0x760080", Offset = "0x75F480", VA = "0x10760080")]
		public static XmlValueConverter Create(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x060018BE RID: 6334 RVA: 0x0000A6E0 File Offset: 0x000088E0
		[Token(Token = "0x60018BE")]
		[Address(RVA = "0x760390", Offset = "0x75F790", VA = "0x10760390", Slot = "8")]
		public override bool ToBoolean(string value)
		{
			return default(bool);
		}

		// Token: 0x060018BF RID: 6335 RVA: 0x0000A6F8 File Offset: 0x000088F8
		[Token(Token = "0x60018BF")]
		[Address(RVA = "0x760100", Offset = "0x75F500", VA = "0x10760100", Slot = "9")]
		public override bool ToBoolean(object value)
		{
			return default(bool);
		}

		// Token: 0x060018C0 RID: 6336 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018C0")]
		[Address(RVA = "0x760680", Offset = "0x75FA80", VA = "0x10760680", Slot = "43")]
		public override string ToString(bool value)
		{
			return null;
		}

		// Token: 0x060018C1 RID: 6337 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018C1")]
		[Address(RVA = "0x760410", Offset = "0x75F810", VA = "0x10760410", Slot = "52")]
		public override string ToString(object value, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x060018C2 RID: 6338 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018C2")]
		[Address(RVA = "0x75F970", Offset = "0x75ED70", VA = "0x1075F970", Slot = "53")]
		public override object ChangeType(bool value, Type destinationType)
		{
			return null;
		}

		// Token: 0x060018C3 RID: 6339 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018C3")]
		[Address(RVA = "0x75FCF0", Offset = "0x75F0F0", VA = "0x1075FCF0", Slot = "59")]
		public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x060018C4 RID: 6340 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018C4")]
		[Address(RVA = "0x75F280", Offset = "0x75E680", VA = "0x1075F280", Slot = "61")]
		public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}
	}
}
