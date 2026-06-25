using System;
using System.Xml.XPath;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000272 RID: 626
	[Token(Token = "0x2000272")]
	internal class XmlAnyConverter : XmlBaseConverter
	{
		// Token: 0x060018F9 RID: 6393 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60018F9")]
		[Address(RVA = "0x758D80", Offset = "0x758180", VA = "0x10758D80")]
		protected XmlAnyConverter(XmlTypeCode typeCode)
		{
		}

		// Token: 0x060018FA RID: 6394 RVA: 0x0000A8A8 File Offset: 0x00008AA8
		[Token(Token = "0x60018FA")]
		[Address(RVA = "0x758020", Offset = "0x757420", VA = "0x10758020", Slot = "9")]
		public override bool ToBoolean(object value)
		{
			return default(bool);
		}

		// Token: 0x060018FB RID: 6395 RVA: 0x0000A8C0 File Offset: 0x00008AC0
		[Token(Token = "0x60018FB")]
		[Address(RVA = "0x758320", Offset = "0x757720", VA = "0x10758320", Slot = "39")]
		public override DateTime ToDateTime(object value)
		{
			return default(DateTime);
		}

		// Token: 0x060018FC RID: 6396 RVA: 0x0000A8D8 File Offset: 0x00008AD8
		[Token(Token = "0x60018FC")]
		[Address(RVA = "0x758180", Offset = "0x757580", VA = "0x10758180", Slot = "42")]
		public override DateTimeOffset ToDateTimeOffset(object value)
		{
			return default(DateTimeOffset);
		}

		// Token: 0x060018FD RID: 6397 RVA: 0x0000A8F0 File Offset: 0x00008AF0
		[Token(Token = "0x60018FD")]
		[Address(RVA = "0x758480", Offset = "0x757880", VA = "0x10758480", Slot = "23")]
		public override decimal ToDecimal(object value)
		{
			return 0m;
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x0000A908 File Offset: 0x00008B08
		[Token(Token = "0x60018FE")]
		[Address(RVA = "0x758620", Offset = "0x757A20", VA = "0x10758620", Slot = "29")]
		public override double ToDouble(object value)
		{
			return 0.0;
		}

		// Token: 0x060018FF RID: 6399 RVA: 0x0000A920 File Offset: 0x00008B20
		[Token(Token = "0x60018FF")]
		[Address(RVA = "0x758780", Offset = "0x757B80", VA = "0x10758780", Slot = "15")]
		public override int ToInt32(object value)
		{
			return 0;
		}

		// Token: 0x06001900 RID: 6400 RVA: 0x0000A938 File Offset: 0x00008B38
		[Token(Token = "0x6001900")]
		[Address(RVA = "0x7588E0", Offset = "0x757CE0", VA = "0x107588E0", Slot = "21")]
		public override long ToInt64(object value)
		{
			return 0L;
		}

		// Token: 0x06001901 RID: 6401 RVA: 0x0000A950 File Offset: 0x00008B50
		[Token(Token = "0x6001901")]
		[Address(RVA = "0x758AE0", Offset = "0x757EE0", VA = "0x10758AE0", Slot = "32")]
		public override float ToSingle(object value)
		{
			return 0f;
		}

		// Token: 0x06001902 RID: 6402 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001902")]
		[Address(RVA = "0x755A90", Offset = "0x754E90", VA = "0x10755A90", Slot = "53")]
		public override object ChangeType(bool value, Type destinationType)
		{
			return null;
		}

		// Token: 0x06001903 RID: 6403 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001903")]
		[Address(RVA = "0x757840", Offset = "0x756C40", VA = "0x10757840", Slot = "58")]
		public override object ChangeType(DateTime value, Type destinationType)
		{
			return null;
		}

		// Token: 0x06001904 RID: 6404 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001904")]
		[Address(RVA = "0x755C80", Offset = "0x755080", VA = "0x10755C80", Slot = "56")]
		public override object ChangeType(decimal value, Type destinationType)
		{
			return null;
		}

		// Token: 0x06001905 RID: 6405 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001905")]
		[Address(RVA = "0x755890", Offset = "0x754C90", VA = "0x10755890", Slot = "57")]
		public override object ChangeType(double value, Type destinationType)
		{
			return null;
		}

		// Token: 0x06001906 RID: 6406 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001906")]
		[Address(RVA = "0x757C40", Offset = "0x757040", VA = "0x10757C40", Slot = "54")]
		public override object ChangeType(int value, Type destinationType)
		{
			return null;
		}

		// Token: 0x06001907 RID: 6407 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001907")]
		[Address(RVA = "0x757A40", Offset = "0x756E40", VA = "0x10757A40", Slot = "55")]
		public override object ChangeType(long value, Type destinationType)
		{
			return null;
		}

		// Token: 0x06001908 RID: 6408 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001908")]
		[Address(RVA = "0x757E30", Offset = "0x757230", VA = "0x10757E30", Slot = "59")]
		public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x06001909 RID: 6409 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001909")]
		[Address(RVA = "0x755EA0", Offset = "0x7552A0", VA = "0x10755EA0", Slot = "61")]
		public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x0600190A RID: 6410 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600190A")]
		[Address(RVA = "0x755680", Offset = "0x754A80", VA = "0x10755680")]
		private object ChangeTypeWildcardDestination(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x0600190B RID: 6411 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600190B")]
		[Address(RVA = "0x755770", Offset = "0x754B70", VA = "0x10755770")]
		private object ChangeTypeWildcardSource(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x0600190C RID: 6412 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600190C")]
		[Address(RVA = "0x758A40", Offset = "0x757E40", VA = "0x10758A40")]
		private XPathNavigator ToNavigator(XPathNavigator nav)
		{
			return null;
		}

		// Token: 0x0600190D RID: 6413 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600190D")]
		[Address(RVA = "0x758C80", Offset = "0x758080", VA = "0x10758C80")]
		static XmlAnyConverter()
		{
		}

		// Token: 0x04000D4F RID: 3407
		[Token(Token = "0x4000D4F")]
		public static readonly XmlValueConverter Item;

		// Token: 0x04000D50 RID: 3408
		[Token(Token = "0x4000D50")]
		public static readonly XmlValueConverter AnyAtomic;
	}
}
