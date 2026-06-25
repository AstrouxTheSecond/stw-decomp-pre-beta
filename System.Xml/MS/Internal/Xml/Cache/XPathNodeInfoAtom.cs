using System;
using System.Xml.XPath;
using Cpp2IlInjected;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x0200001B RID: 27
	[Token(Token = "0x200001B")]
	internal sealed class XPathNodeInfoAtom
	{
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000043")]
		public XPathNodePageInfo PageInfo
		{
			[Token(Token = "0x6000092")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000044")]
		public string LocalName
		{
			[Token(Token = "0x6000093")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000045")]
		public string NamespaceUri
		{
			[Token(Token = "0x6000094")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000046")]
		public string Prefix
		{
			[Token(Token = "0x6000095")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000047")]
		public XPathNode[] SiblingPage
		{
			[Token(Token = "0x6000096")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000048")]
		public XPathNode[] ParentPage
		{
			[Token(Token = "0x6000097")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000049")]
		public XPathDocument Document
		{
			[Token(Token = "0x6000098")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00002658 File Offset: 0x00000858
		[Token(Token = "0x1700004A")]
		public int LineNumberBase
		{
			[Token(Token = "0x6000099")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00002670 File Offset: 0x00000870
		[Token(Token = "0x1700004B")]
		public int LinePositionBase
		{
			[Token(Token = "0x600009A")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x040000A9 RID: 169
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000A9")]
		private string localName;

		// Token: 0x040000AA RID: 170
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000AA")]
		private string namespaceUri;

		// Token: 0x040000AB RID: 171
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000AB")]
		private string prefix;

		// Token: 0x040000AC RID: 172
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000AC")]
		private XPathNode[] pageParent;

		// Token: 0x040000AD RID: 173
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000AD")]
		private XPathNode[] pageSibling;

		// Token: 0x040000AE RID: 174
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40000AE")]
		private XPathDocument doc;

		// Token: 0x040000AF RID: 175
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000AF")]
		private int lineNumBase;

		// Token: 0x040000B0 RID: 176
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40000B0")]
		private int linePosBase;

		// Token: 0x040000B1 RID: 177
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000B1")]
		private XPathNodePageInfo pageInfo;
	}
}
