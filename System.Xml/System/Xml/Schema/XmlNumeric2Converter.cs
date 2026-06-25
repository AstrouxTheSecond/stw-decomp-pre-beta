using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200026C RID: 620
	[Token(Token = "0x200026C")]
	internal class XmlNumeric2Converter : XmlBaseConverter
	{
		// Token: 0x060018A1 RID: 6305 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60018A1")]
		[Address(RVA = "0x76C430", Offset = "0x76B830", VA = "0x1076C430")]
		protected XmlNumeric2Converter(XmlSchemaType schemaType)
		{
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018A2")]
		[Address(RVA = "0x76B7E0", Offset = "0x76ABE0", VA = "0x1076B7E0")]
		public static XmlValueConverter Create(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x060018A3 RID: 6307 RVA: 0x0000A5D8 File Offset: 0x000087D8
		[Token(Token = "0x60018A3")]
		[Address(RVA = "0x76B860", Offset = "0x76AC60", VA = "0x1076B860", Slot = "28")]
		public override double ToDouble(string value)
		{
			return 0.0;
		}

		// Token: 0x060018A4 RID: 6308 RVA: 0x0000A5F0 File Offset: 0x000087F0
		[Token(Token = "0x60018A4")]
		[Address(RVA = "0x76B910", Offset = "0x76AD10", VA = "0x1076B910", Slot = "29")]
		public override double ToDouble(object value)
		{
			return 0.0;
		}

		// Token: 0x060018A5 RID: 6309 RVA: 0x0000A608 File Offset: 0x00008808
		[Token(Token = "0x60018A5")]
		[Address(RVA = "0x76BF10", Offset = "0x76B310", VA = "0x1076BF10", Slot = "30")]
		public override float ToSingle(double value)
		{
			return 0f;
		}

		// Token: 0x060018A6 RID: 6310 RVA: 0x0000A620 File Offset: 0x00008820
		[Token(Token = "0x60018A6")]
		[Address(RVA = "0x76BF20", Offset = "0x76B320", VA = "0x1076BF20", Slot = "31")]
		public override float ToSingle(string value)
		{
			return 0f;
		}

		// Token: 0x060018A7 RID: 6311 RVA: 0x0000A638 File Offset: 0x00008838
		[Token(Token = "0x60018A7")]
		[Address(RVA = "0x76BBF0", Offset = "0x76AFF0", VA = "0x1076BBF0", Slot = "32")]
		public override float ToSingle(object value)
		{
			return 0f;
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018A8")]
		[Address(RVA = "0x76C2D0", Offset = "0x76B6D0", VA = "0x1076C2D0", Slot = "48")]
		public override string ToString(double value)
		{
			return null;
		}

		// Token: 0x060018A9 RID: 6313 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018A9")]
		[Address(RVA = "0x76C390", Offset = "0x76B790", VA = "0x1076C390", Slot = "47")]
		public override string ToString(float value)
		{
			return null;
		}

		// Token: 0x060018AA RID: 6314 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018AA")]
		[Address(RVA = "0x76BFE0", Offset = "0x76B3E0", VA = "0x1076BFE0", Slot = "52")]
		public override string ToString(object value, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x060018AB RID: 6315 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018AB")]
		[Address(RVA = "0x76AFB0", Offset = "0x76A3B0", VA = "0x1076AFB0", Slot = "57")]
		public override object ChangeType(double value, Type destinationType)
		{
			return null;
		}

		// Token: 0x060018AC RID: 6316 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018AC")]
		[Address(RVA = "0x76B3C0", Offset = "0x76A7C0", VA = "0x1076B3C0", Slot = "59")]
		public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x060018AD RID: 6317 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018AD")]
		[Address(RVA = "0x76A700", Offset = "0x769B00", VA = "0x1076A700", Slot = "61")]
		public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}
	}
}
