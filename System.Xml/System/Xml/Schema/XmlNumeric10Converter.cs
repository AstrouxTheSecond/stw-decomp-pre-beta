using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200026B RID: 619
	[Token(Token = "0x200026B")]
	internal class XmlNumeric10Converter : XmlBaseConverter
	{
		// Token: 0x0600188C RID: 6284 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600188C")]
		[Address(RVA = "0x76A6B0", Offset = "0x769AB0", VA = "0x1076A6B0")]
		protected XmlNumeric10Converter(XmlSchemaType schemaType)
		{
		}

		// Token: 0x0600188D RID: 6285 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600188D")]
		[Address(RVA = "0x7692C0", Offset = "0x7686C0", VA = "0x107692C0")]
		public static XmlValueConverter Create(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x0600188E RID: 6286 RVA: 0x0000A518 File Offset: 0x00008718
		[Token(Token = "0x600188E")]
		[Address(RVA = "0x769340", Offset = "0x768740", VA = "0x10769340", Slot = "22")]
		public override decimal ToDecimal(string value)
		{
			return 0m;
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x0000A530 File Offset: 0x00008730
		[Token(Token = "0x600188F")]
		[Address(RVA = "0x769410", Offset = "0x768810", VA = "0x10769410", Slot = "23")]
		public override decimal ToDecimal(object value)
		{
			return 0m;
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x0000A548 File Offset: 0x00008748
		[Token(Token = "0x6001890")]
		[Address(RVA = "0x769810", Offset = "0x768C10", VA = "0x10769810", Slot = "11")]
		public override int ToInt32(long value)
		{
			return 0;
		}

		// Token: 0x06001891 RID: 6289 RVA: 0x0000A560 File Offset: 0x00008760
		[Token(Token = "0x6001891")]
		[Address(RVA = "0x769C00", Offset = "0x769000", VA = "0x10769C00", Slot = "14")]
		public override int ToInt32(string value)
		{
			return 0;
		}

		// Token: 0x06001892 RID: 6290 RVA: 0x0000A578 File Offset: 0x00008778
		[Token(Token = "0x6001892")]
		[Address(RVA = "0x769860", Offset = "0x768C60", VA = "0x10769860", Slot = "15")]
		public override int ToInt32(object value)
		{
			return 0;
		}

		// Token: 0x06001893 RID: 6291 RVA: 0x0000A590 File Offset: 0x00008790
		[Token(Token = "0x6001893")]
		[Address(RVA = "0x769D00", Offset = "0x769100", VA = "0x10769D00", Slot = "17")]
		public override long ToInt64(int value)
		{
			return 0L;
		}

		// Token: 0x06001894 RID: 6292 RVA: 0x0000A5A8 File Offset: 0x000087A8
		[Token(Token = "0x6001894")]
		[Address(RVA = "0x76A0A0", Offset = "0x7694A0", VA = "0x1076A0A0", Slot = "20")]
		public override long ToInt64(string value)
		{
			return 0L;
		}

		// Token: 0x06001895 RID: 6293 RVA: 0x0000A5C0 File Offset: 0x000087C0
		[Token(Token = "0x6001895")]
		[Address(RVA = "0x769D10", Offset = "0x769110", VA = "0x10769D10", Slot = "21")]
		public override long ToInt64(object value)
		{
			return 0L;
		}

		// Token: 0x06001896 RID: 6294 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001896")]
		[Address(RVA = "0x76A590", Offset = "0x769990", VA = "0x1076A590", Slot = "46")]
		public override string ToString(decimal value)
		{
			return null;
		}

		// Token: 0x06001897 RID: 6295 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001897")]
		[Address(RVA = "0x76A660", Offset = "0x769A60", VA = "0x1076A660", Slot = "44")]
		public override string ToString(int value)
		{
			return null;
		}

		// Token: 0x06001898 RID: 6296 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001898")]
		[Address(RVA = "0x76A1A0", Offset = "0x7695A0", VA = "0x1076A1A0", Slot = "45")]
		public override string ToString(long value)
		{
			return null;
		}

		// Token: 0x06001899 RID: 6297 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001899")]
		[Address(RVA = "0x76A1F0", Offset = "0x7695F0", VA = "0x1076A1F0", Slot = "52")]
		public override string ToString(object value, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x0600189A RID: 6298 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600189A")]
		[Address(RVA = "0x766DD0", Offset = "0x7661D0", VA = "0x10766DD0", Slot = "56")]
		public override object ChangeType(decimal value, Type destinationType)
		{
			return null;
		}

		// Token: 0x0600189B RID: 6299 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600189B")]
		[Address(RVA = "0x768E10", Offset = "0x768210", VA = "0x10768E10", Slot = "54")]
		public override object ChangeType(int value, Type destinationType)
		{
			return null;
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600189C")]
		[Address(RVA = "0x7672D0", Offset = "0x7666D0", VA = "0x107672D0", Slot = "55")]
		public override object ChangeType(long value, Type destinationType)
		{
			return null;
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600189D")]
		[Address(RVA = "0x767710", Offset = "0x766B10", VA = "0x10767710", Slot = "59")]
		public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600189E")]
		[Address(RVA = "0x767BD0", Offset = "0x766FD0", VA = "0x10767BD0", Slot = "61")]
		public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600189F")]
		[Address(RVA = "0x766590", Offset = "0x765990", VA = "0x10766590")]
		private object ChangeTypeWildcardDestination(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x060018A0 RID: 6304 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018A0")]
		[Address(RVA = "0x766940", Offset = "0x765D40", VA = "0x10766940")]
		private object ChangeTypeWildcardSource(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}
	}
}
