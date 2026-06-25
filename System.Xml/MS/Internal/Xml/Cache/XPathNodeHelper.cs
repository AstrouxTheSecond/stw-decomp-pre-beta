using System;
using Cpp2IlInjected;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x02000019 RID: 25
	[Token(Token = "0x2000019")]
	internal abstract class XPathNodeHelper
	{
		// Token: 0x06000089 RID: 137 RVA: 0x00002598 File Offset: 0x00000798
		[Token(Token = "0x6000089")]
		[Address(RVA = "0x659950", Offset = "0x658D50", VA = "0x10659950")]
		public static int GetLocalNamespaces(XPathNode[] pageElem, int idxElem, out XPathNode[] pageNmsp)
		{
			return 0;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000025B0 File Offset: 0x000007B0
		[Token(Token = "0x600008A")]
		[Address(RVA = "0x659890", Offset = "0x658C90", VA = "0x10659890")]
		public static int GetInScopeNamespaces(XPathNode[] pageElem, int idxElem, out XPathNode[] pageNmsp)
		{
			return 0;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000025C8 File Offset: 0x000007C8
		[Token(Token = "0x600008B")]
		[Address(RVA = "0x659A90", Offset = "0x658E90", VA = "0x10659A90")]
		public static bool GetParent(ref XPathNode[] pageNode, ref int idxNode)
		{
			return default(bool);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000025E0 File Offset: 0x000007E0
		[Token(Token = "0x600008C")]
		[Address(RVA = "0x6599C0", Offset = "0x658DC0", VA = "0x106599C0")]
		public static int GetLocation(XPathNode[] pageNode, int idxNode)
		{
			return 0;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000025F8 File Offset: 0x000007F8
		[Token(Token = "0x600008D")]
		[Address(RVA = "0x659AF0", Offset = "0x658EF0", VA = "0x10659AF0")]
		public static bool GetTextFollowing(ref XPathNode[] pageCurrent, ref int idxCurrent, XPathNode[] pageEnd, int idxEnd)
		{
			return default(bool);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00002610 File Offset: 0x00000810
		[Token(Token = "0x600008E")]
		[Address(RVA = "0x659A00", Offset = "0x658E00", VA = "0x10659A00")]
		public static bool GetNonDescendant(ref XPathNode[] pageNode, ref int idxNode)
		{
			return default(bool);
		}
	}
}
