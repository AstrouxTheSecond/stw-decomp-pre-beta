using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x0200005E RID: 94
	[Token(Token = "0x200005E")]
	internal class XmlAsyncCheckReaderWithLineInfoNS : XmlAsyncCheckReaderWithLineInfo, IXmlNamespaceResolver
	{
		// Token: 0x060002CA RID: 714 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002CA")]
		[Address(RVA = "0x380610", Offset = "0x37FA10", VA = "0x10380610")]
		public XmlAsyncCheckReaderWithLineInfoNS(XmlReader reader)
		{
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002CB")]
		[Address(RVA = "0x380520", Offset = "0x37F920", VA = "0x10380520", Slot = "57")]
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return null;
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002CC")]
		[Address(RVA = "0x380570", Offset = "0x37F970", VA = "0x10380570", Slot = "58")]
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return null;
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002CD")]
		[Address(RVA = "0x3805C0", Offset = "0x37F9C0", VA = "0x103805C0", Slot = "59")]
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return null;
		}

		// Token: 0x04000203 RID: 515
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000203")]
		private readonly IXmlNamespaceResolver readerAsIXmlNamespaceResolver;
	}
}
