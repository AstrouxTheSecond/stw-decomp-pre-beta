using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000D1 RID: 209
	[Token(Token = "0x20000D1")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	internal class XElementWrapper : XContainerWrapper, IXmlElement, IXmlNode
	{
		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000125")]
		private XElement Element
		{
			[Token(Token = "0x60004C7")]
			[Address(RVA = "0x2AC980", Offset = "0x2ABD80", VA = "0x102AC980")]
			get
			{
				return null;
			}
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004C8")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public XElementWrapper(XElement element)
		{
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000126")]
		public override List<IXmlNode> Attributes
		{
			[Token(Token = "0x60004C9")]
			[Address(RVA = "0x2AC690", Offset = "0x2ABA90", VA = "0x102AC690", Slot = "15")]
			get
			{
				return null;
			}
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x000036D8 File Offset: 0x000018D8
		[Token(Token = "0x60004CA")]
		[Address(RVA = "0x2AC400", Offset = "0x2AB800", VA = "0x102AC400")]
		private bool HasImplicitNamespaceAttribute(string namespaceUri)
		{
			return default(bool);
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000127")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		public override string Value
		{
			[Token(Token = "0x60004CB")]
			[Address(RVA = "0x2ACA70", Offset = "0x2ABE70", VA = "0x102ACA70", Slot = "17")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000128")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		public override string LocalName
		{
			[Token(Token = "0x60004CC")]
			[Address(RVA = "0x2ACA10", Offset = "0x2ABE10", VA = "0x102ACA10", Slot = "13")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000129")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		public override string NamespaceUri
		{
			[Token(Token = "0x60004CD")]
			[Address(RVA = "0x2ACA40", Offset = "0x2ABE40", VA = "0x102ACA40", Slot = "18")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
			get
			{
				return null;
			}
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004CE")]
		[Address(RVA = "0x2AC3C0", Offset = "0x2AB7C0", VA = "0x102AC3C0", Slot = "21")]
		public string GetPrefixOfNamespace(string namespaceUri)
		{
			return null;
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x000036F0 File Offset: 0x000018F0
		[Token(Token = "0x1700012A")]
		public bool IsEmpty
		{
			[Token(Token = "0x60004CF")]
			[Address(RVA = "0x2AC9E0", Offset = "0x2ABDE0", VA = "0x102AC9E0", Slot = "20")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x040002A1 RID: 673
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002A1")]
		[Attribute(Name = "NullableAttribute", RVA = "0x51F10", Offset = "0x51310")]
		private List<IXmlNode> _attributes;
	}
}
