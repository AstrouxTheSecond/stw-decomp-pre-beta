using System;
using System.Xml.Linq;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000C9 RID: 201
	[Token(Token = "0x20000C9")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x17670", Offset = "0x16A70")]
	[Attribute(Name = "NullableAttribute", RVA = "0x17670", Offset = "0x16A70")]
	internal class XDocumentTypeWrapper : XObjectWrapper, IXmlDocumentType, IXmlNode
	{
		// Token: 0x0600049C RID: 1180 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600049C")]
		[Address(RVA = "0x2AC170", Offset = "0x2AB570", VA = "0x102AC170")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public XDocumentTypeWrapper(XDocumentType documentType)
		{
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600049D RID: 1181 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000103")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		public string Name
		{
			[Token(Token = "0x600049D")]
			[Address(RVA = "0x2AC1E0", Offset = "0x2AB5E0", VA = "0x102AC1E0", Slot = "19")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000104")]
		public string System
		{
			[Token(Token = "0x600049E")]
			[Address(RVA = "0x2AC220", Offset = "0x2AB620", VA = "0x102AC220", Slot = "20")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600049F RID: 1183 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000105")]
		public string Public
		{
			[Token(Token = "0x600049F")]
			[Address(RVA = "0x2AC200", Offset = "0x2AB600", VA = "0x102AC200", Slot = "21")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000106")]
		public string InternalSubset
		{
			[Token(Token = "0x60004A0")]
			[Address(RVA = "0x2AC190", Offset = "0x2AB590", VA = "0x102AC190", Slot = "22")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000107")]
		public override string LocalName
		{
			[Token(Token = "0x60004A1")]
			[Address(RVA = "0x2AC1B0", Offset = "0x2AB5B0", VA = "0x102AC1B0", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x0400029E RID: 670
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400029E")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		private readonly XDocumentType _documentType;
	}
}
