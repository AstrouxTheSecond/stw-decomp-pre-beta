using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x0200005C RID: 92
	[Token(Token = "0x200005C")]
	internal class XmlAsyncCheckReaderWithNS : XmlAsyncCheckReader, IXmlNamespaceResolver
	{
		// Token: 0x060002C3 RID: 707 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002C3")]
		[Address(RVA = "0x3808B0", Offset = "0x37FCB0", VA = "0x103808B0")]
		public XmlAsyncCheckReaderWithNS(XmlReader reader)
		{
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C4")]
		[Address(RVA = "0x3807C0", Offset = "0x37FBC0", VA = "0x103807C0", Slot = "53")]
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return null;
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C5")]
		[Address(RVA = "0x380810", Offset = "0x37FC10", VA = "0x10380810", Slot = "54")]
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return null;
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C6")]
		[Address(RVA = "0x380860", Offset = "0x37FC60", VA = "0x10380860", Slot = "55")]
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return null;
		}

		// Token: 0x04000201 RID: 513
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000201")]
		private readonly IXmlNamespaceResolver readerAsIXmlNamespaceResolver;
	}
}
