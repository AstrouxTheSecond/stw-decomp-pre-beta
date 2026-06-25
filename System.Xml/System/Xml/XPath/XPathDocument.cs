using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using MS.Internal.Xml.Cache;

namespace System.Xml.XPath
{
	/// <summary>Provides a fast, read-only, in-memory representation of an XML document by using the XPath data model.</summary>
	// Token: 0x020000FE RID: 254
	[Token(Token = "0x20000FE")]
	public class XPathDocument
	{
		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000C2B RID: 3115 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700032B")]
		internal XmlNameTable NameTable
		{
			[Token(Token = "0x6000C2B")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x000068B8 File Offset: 0x00004AB8
		[Token(Token = "0x6000C2C")]
		[Address(RVA = "0x37E3B0", Offset = "0x37D7B0", VA = "0x1037E3B0")]
		internal int GetXmlNamespaceNode(out XPathNode[] pageXmlNmsp)
		{
			return 0;
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x000068D0 File Offset: 0x00004AD0
		[Token(Token = "0x6000C2D")]
		[Address(RVA = "0x37E3D0", Offset = "0x37D7D0", VA = "0x1037E3D0")]
		internal int LookupNamespaces(XPathNode[] pageElem, int idxElem, out XPathNode[] pageNmsp)
		{
			return 0;
		}

		// Token: 0x0400065E RID: 1630
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400065E")]
		private XPathNode[] pageXmlNmsp;

		// Token: 0x0400065F RID: 1631
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400065F")]
		private int idxXmlNmsp;

		// Token: 0x04000660 RID: 1632
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000660")]
		private XmlNameTable nameTable;

		// Token: 0x04000661 RID: 1633
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000661")]
		private Dictionary<XPathNodeRef, XPathNodeRef> mapNmsp;
	}
}
