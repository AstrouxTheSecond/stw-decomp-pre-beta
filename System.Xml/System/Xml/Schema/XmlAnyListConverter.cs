using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000273 RID: 627
	[Token(Token = "0x2000273")]
	internal class XmlAnyListConverter : XmlListConverter
	{
		// Token: 0x0600190E RID: 6414 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600190E")]
		[Address(RVA = "0x7591A0", Offset = "0x7585A0", VA = "0x107591A0")]
		protected XmlAnyListConverter(XmlBaseConverter atomicConverter)
		{
		}

		// Token: 0x0600190F RID: 6415 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600190F")]
		[Address(RVA = "0x758EA0", Offset = "0x7582A0", VA = "0x10758EA0", Slot = "61")]
		public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x06001910 RID: 6416 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001910")]
		[Address(RVA = "0x7590A0", Offset = "0x7584A0", VA = "0x107590A0")]
		static XmlAnyListConverter()
		{
		}

		// Token: 0x04000D51 RID: 3409
		[Token(Token = "0x4000D51")]
		public static readonly XmlValueConverter ItemList;

		// Token: 0x04000D52 RID: 3410
		[Token(Token = "0x4000D52")]
		public static readonly XmlValueConverter AnyAtomicList;
	}
}
