using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000CE RID: 206
	[Token(Token = "0x20000CE")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	internal class XContainerWrapper : XObjectWrapper
	{
		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000114")]
		private XContainer Container
		{
			[Token(Token = "0x60004B2")]
			[Address(RVA = "0x2ABFE0", Offset = "0x2AB3E0", VA = "0x102ABFE0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004B3")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public XContainerWrapper(XContainer container)
		{
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000115")]
		public override List<IXmlNode> ChildNodes
		{
			[Token(Token = "0x60004B4")]
			[Address(RVA = "0x2ABDC0", Offset = "0x2AB1C0", VA = "0x102ABDC0", Slot = "14")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x000036A8 File Offset: 0x000018A8
		[Token(Token = "0x17000116")]
		protected virtual bool HasChildNodes
		{
			[Token(Token = "0x60004B5")]
			[Address(RVA = "0x2AC040", Offset = "0x2AB440", VA = "0x102AC040", Slot = "19")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000117")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		public override IXmlNode ParentNode
		{
			[Token(Token = "0x60004B6")]
			[Address(RVA = "0x2AC070", Offset = "0x2AB470", VA = "0x102AC070", Slot = "16")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
			get
			{
				return null;
			}
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004B7")]
		[Address(RVA = "0x2ABC10", Offset = "0x2AB010", VA = "0x102ABC10")]
		internal static IXmlNode WrapNode(XObject node)
		{
			return null;
		}

		// Token: 0x0400029F RID: 671
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400029F")]
		[Attribute(Name = "NullableAttribute", RVA = "0x512A0", Offset = "0x506A0")]
		private List<IXmlNode> _childNodes;
	}
}
