using System;
using System.Xml;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000C1 RID: 193
	[Token(Token = "0x20000C1")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x17670", Offset = "0x16A70")]
	[Attribute(Name = "NullableAttribute", RVA = "0x17670", Offset = "0x16A70")]
	internal class XmlDeclarationWrapper : XmlNodeWrapper, IXmlDeclaration, IXmlNode
	{
		// Token: 0x06000473 RID: 1139 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000473")]
		[Address(RVA = "0x2ACCF0", Offset = "0x2AC0F0", VA = "0x102ACCF0")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public XmlDeclarationWrapper(XmlDeclaration declaration)
		{
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000DF")]
		public string Version
		{
			[Token(Token = "0x6000474")]
			[Address(RVA = "0x2ACD50", Offset = "0x2AC150", VA = "0x102ACD50", Slot = "12")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000E0")]
		public string Encoding
		{
			[Token(Token = "0x6000475")]
			[Address(RVA = "0x2ACD10", Offset = "0x2AC110", VA = "0x102ACD10", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000E1")]
		public string Standalone
		{
			[Token(Token = "0x6000476")]
			[Address(RVA = "0x2ACD30", Offset = "0x2AC130", VA = "0x102ACD30", Slot = "14")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000298 RID: 664
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000298")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		private readonly XmlDeclaration _declaration;
	}
}
