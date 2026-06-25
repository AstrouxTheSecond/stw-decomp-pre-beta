using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000274 RID: 628
	[Token(Token = "0x2000274")]
	internal class XmlListConverter : XmlBaseConverter
	{
		// Token: 0x06001911 RID: 6417 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001911")]
		[Address(RVA = "0x7646D0", Offset = "0x763AD0", VA = "0x107646D0")]
		protected XmlListConverter(XmlBaseConverter atomicConverter)
		{
		}

		// Token: 0x06001912 RID: 6418 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001912")]
		[Address(RVA = "0x764650", Offset = "0x763A50", VA = "0x10764650")]
		protected XmlListConverter(XmlBaseConverter atomicConverter, Type clrTypeDefault)
		{
		}

		// Token: 0x06001913 RID: 6419 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001913")]
		[Address(RVA = "0x764600", Offset = "0x763A00", VA = "0x10764600")]
		protected XmlListConverter(XmlSchemaType schemaType)
		{
		}

		// Token: 0x06001914 RID: 6420 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001914")]
		[Address(RVA = "0x763D90", Offset = "0x763190", VA = "0x10763D90")]
		public static XmlValueConverter Create(XmlValueConverter atomicConverter)
		{
			return null;
		}

		// Token: 0x06001915 RID: 6421 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001915")]
		[Address(RVA = "0x763A40", Offset = "0x762E40", VA = "0x10763A40", Slot = "61")]
		public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x06001916 RID: 6422 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001916")]
		[Address(RVA = "0x762BC0", Offset = "0x761FC0", VA = "0x10762BC0", Slot = "62")]
		protected override object ChangeListType(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x06001917 RID: 6423 RVA: 0x0000A968 File Offset: 0x00008B68
		[Token(Token = "0x6001917")]
		[Address(RVA = "0x763F20", Offset = "0x763320", VA = "0x10763F20")]
		private bool IsListType(Type type)
		{
			return default(bool);
		}

		// Token: 0x06001918 RID: 6424 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001918")]
		[Address(RVA = "0xBE2800", Offset = "0xBE1C00", VA = "0x10BE2800")]
		private T[] ToArray<T>(object list, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x06001919 RID: 6425 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001919")]
		[Address(RVA = "0x764330", Offset = "0x763730", VA = "0x10764330")]
		private IList ToList(object list, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x0600191A RID: 6426 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600191A")]
		[Address(RVA = "0x7642C0", Offset = "0x7636C0", VA = "0x107642C0")]
		private List<string> StringAsList(string value)
		{
			return null;
		}

		// Token: 0x0600191B RID: 6427 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600191B")]
		[Address(RVA = "0x7640C0", Offset = "0x7634C0", VA = "0x107640C0")]
		private string ListAsString(IEnumerable list, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x0600191C RID: 6428 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600191C")]
		[Address(RVA = "0x763B00", Offset = "0x762F00", VA = "0x10763B00")]
		private new Exception CreateInvalidClrMappingException(Type sourceType, Type destinationType)
		{
			return null;
		}

		// Token: 0x04000D53 RID: 3411
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000D53")]
		protected XmlValueConverter atomicConverter;
	}
}
