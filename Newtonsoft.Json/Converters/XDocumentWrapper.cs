using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000CA RID: 202
	[Token(Token = "0x20000CA")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	internal class XDocumentWrapper : XContainerWrapper, IXmlNode
	{
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000108")]
		private XDocument Document
		{
			[Token(Token = "0x60004A2")]
			[Address(RVA = "0x2AC310", Offset = "0x2AB710", VA = "0x102AC310")]
			get
			{
				return null;
			}
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004A3")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public XDocumentWrapper(XDocument document)
		{
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000109")]
		public override List<IXmlNode> ChildNodes
		{
			[Token(Token = "0x60004A4")]
			[Address(RVA = "0x2AC240", Offset = "0x2AB640", VA = "0x102AC240", Slot = "14")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x00003690 File Offset: 0x00001890
		[Token(Token = "0x1700010A")]
		protected override bool HasChildNodes
		{
			[Token(Token = "0x60004A5")]
			[Address(RVA = "0x2AC370", Offset = "0x2AB770", VA = "0x102AC370", Slot = "19")]
			get
			{
				return default(bool);
			}
		}
	}
}
