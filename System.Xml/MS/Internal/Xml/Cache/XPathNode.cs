using System;
using System.Xml.XPath;
using Cpp2IlInjected;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x02000017 RID: 23
	[Token(Token = "0x2000017")]
	internal struct XPathNode
	{
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00002460 File Offset: 0x00000660
		[Token(Token = "0x1700002F")]
		public XPathNodeType NodeType
		{
			[Token(Token = "0x6000074")]
			[Address(RVA = "0x659F20", Offset = "0x659320", VA = "0x10659F20")]
			get
			{
				return XPathNodeType.Root;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000030")]
		public string Prefix
		{
			[Token(Token = "0x6000075")]
			[Address(RVA = "0x659F50", Offset = "0x659350", VA = "0x10659F50")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000031")]
		public string LocalName
		{
			[Token(Token = "0x6000076")]
			[Address(RVA = "0x659F00", Offset = "0x659300", VA = "0x10659F00")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000032")]
		public string NamespaceUri
		{
			[Token(Token = "0x6000077")]
			[Address(RVA = "0x31E590", Offset = "0x31D990", VA = "0x1031E590")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000033")]
		public XPathDocument Document
		{
			[Token(Token = "0x6000078")]
			[Address(RVA = "0x659D80", Offset = "0x659180", VA = "0x10659D80")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00002478 File Offset: 0x00000678
		[Token(Token = "0x17000034")]
		public int LineNumber
		{
			[Token(Token = "0x6000079")]
			[Address(RVA = "0x659EB0", Offset = "0x6592B0", VA = "0x10659EB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00002490 File Offset: 0x00000690
		[Token(Token = "0x17000035")]
		public int LinePosition
		{
			[Token(Token = "0x600007A")]
			[Address(RVA = "0x659EE0", Offset = "0x6592E0", VA = "0x10659EE0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600007B RID: 123 RVA: 0x000024A8 File Offset: 0x000006A8
		[Token(Token = "0x17000036")]
		public int CollapsedLinePosition
		{
			[Token(Token = "0x600007B")]
			[Address(RVA = "0x659D60", Offset = "0x659160", VA = "0x10659D60")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000037")]
		public XPathNodePageInfo PageInfo
		{
			[Token(Token = "0x600007C")]
			[Address(RVA = "0x659F30", Offset = "0x659330", VA = "0x10659F30")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000024C0 File Offset: 0x000006C0
		[Token(Token = "0x600007D")]
		[Address(RVA = "0x659D20", Offset = "0x659120", VA = "0x10659D20")]
		public int GetParent(out XPathNode[] pageNode)
		{
			return 0;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000024D8 File Offset: 0x000006D8
		[Token(Token = "0x600007E")]
		[Address(RVA = "0x659D40", Offset = "0x659140", VA = "0x10659D40")]
		public int GetSibling(out XPathNode[] pageNode)
		{
			return 0;
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600007F RID: 127 RVA: 0x000024F0 File Offset: 0x000006F0
		[Token(Token = "0x17000038")]
		public bool IsXmlNamespaceNode
		{
			[Token(Token = "0x600007F")]
			[Address(RVA = "0x659E50", Offset = "0x659250", VA = "0x10659E50")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00002508 File Offset: 0x00000708
		[Token(Token = "0x17000039")]
		public bool HasSibling
		{
			[Token(Token = "0x6000080")]
			[Address(RVA = "0x659DE0", Offset = "0x6591E0", VA = "0x10659DE0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000081 RID: 129 RVA: 0x00002520 File Offset: 0x00000720
		[Token(Token = "0x1700003A")]
		public bool HasCollapsedText
		{
			[Token(Token = "0x6000081")]
			[Address(RVA = "0x659DA0", Offset = "0x6591A0", VA = "0x10659DA0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00002538 File Offset: 0x00000738
		[Token(Token = "0x1700003B")]
		public bool IsText
		{
			[Token(Token = "0x6000082")]
			[Address(RVA = "0x659DF0", Offset = "0x6591F0", VA = "0x10659DF0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00002550 File Offset: 0x00000750
		[Token(Token = "0x1700003C")]
		public bool HasNamespaceDecls
		{
			[Token(Token = "0x6000083")]
			[Address(RVA = "0x659DC0", Offset = "0x6591C0", VA = "0x10659DC0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700003D")]
		public string Value
		{
			[Token(Token = "0x6000084")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0400009D RID: 157
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400009D")]
		private XPathNodeInfoAtom info;

		// Token: 0x0400009E RID: 158
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400009E")]
		private ushort idxSibling;

		// Token: 0x0400009F RID: 159
		[FieldOffset(Offset = "0x6")]
		[Token(Token = "0x400009F")]
		private ushort idxParent;

		// Token: 0x040000A0 RID: 160
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000A0")]
		private ushort idxSimilar;

		// Token: 0x040000A1 RID: 161
		[FieldOffset(Offset = "0xA")]
		[Token(Token = "0x40000A1")]
		private ushort posOffset;

		// Token: 0x040000A2 RID: 162
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000A2")]
		private uint props;

		// Token: 0x040000A3 RID: 163
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000A3")]
		private string value;
	}
}
