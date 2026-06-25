using System;
using System.Xml;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000C2 RID: 194
	[Token(Token = "0x20000C2")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x17670", Offset = "0x16A70")]
	[Attribute(Name = "NullableAttribute", RVA = "0x17670", Offset = "0x16A70")]
	internal class XmlDocumentTypeWrapper : XmlNodeWrapper, IXmlDocumentType, IXmlNode
	{
		// Token: 0x06000477 RID: 1143 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000477")]
		[Address(RVA = "0x2ACCF0", Offset = "0x2AC0F0", VA = "0x102ACCF0")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public XmlDocumentTypeWrapper(XmlDocumentType documentType)
		{
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000E2")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		public string Name
		{
			[Token(Token = "0x6000478")]
			[Address(RVA = "0x2ACDC0", Offset = "0x2AC1C0", VA = "0x102ACDC0", Slot = "12")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000E3")]
		public string System
		{
			[Token(Token = "0x6000479")]
			[Address(RVA = "0x2ACD30", Offset = "0x2AC130", VA = "0x102ACD30", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000E4")]
		public string Public
		{
			[Token(Token = "0x600047A")]
			[Address(RVA = "0x2ACD10", Offset = "0x2AC110", VA = "0x102ACD10", Slot = "14")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000E5")]
		public string InternalSubset
		{
			[Token(Token = "0x600047B")]
			[Address(RVA = "0x2ACD70", Offset = "0x2AC170", VA = "0x102ACD70", Slot = "15")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000E6")]
		public override string LocalName
		{
			[Token(Token = "0x600047C")]
			[Address(RVA = "0x2ACD90", Offset = "0x2AC190", VA = "0x102ACD90", Slot = "11")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000299 RID: 665
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000299")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		private readonly XmlDocumentType _documentType;
	}
}
