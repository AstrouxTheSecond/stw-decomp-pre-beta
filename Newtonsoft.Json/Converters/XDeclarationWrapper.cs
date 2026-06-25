using System;
using System.Runtime.CompilerServices;
using System.Xml;
using System.Xml.Linq;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000C8 RID: 200
	[Token(Token = "0x20000C8")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x17670", Offset = "0x16A70")]
	[Attribute(Name = "NullableAttribute", RVA = "0x17670", Offset = "0x16A70")]
	internal class XDeclarationWrapper : XObjectWrapper, IXmlDeclaration, IXmlNode
	{
		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000FE")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		internal XDeclaration Declaration
		{
			[Token(Token = "0x6000496")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x6A70", Offset = "0x5E70")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000497")]
		[Address(RVA = "0x2AC0D0", Offset = "0x2AB4D0", VA = "0x102AC0D0")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public XDeclarationWrapper(XDeclaration declaration)
		{
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x00003678 File Offset: 0x00001878
		[Token(Token = "0x170000FF")]
		public override XmlNodeType NodeType
		{
			[Token(Token = "0x6000498")]
			[Address(RVA = "0x2AC120", Offset = "0x2AB520", VA = "0x102AC120", Slot = "12")]
			get
			{
				return XmlNodeType.None;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000100")]
		public string Version
		{
			[Token(Token = "0x6000499")]
			[Address(RVA = "0x2AC150", Offset = "0x2AB550", VA = "0x102AC150", Slot = "19")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000101")]
		public string Encoding
		{
			[Token(Token = "0x600049A")]
			[Address(RVA = "0x2AC100", Offset = "0x2AB500", VA = "0x102AC100", Slot = "20")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000102")]
		public string Standalone
		{
			[Token(Token = "0x600049B")]
			[Address(RVA = "0x2AC130", Offset = "0x2AB530", VA = "0x102AC130", Slot = "21")]
			get
			{
				return null;
			}
		}

		// Token: 0x0400029D RID: 669
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400029D")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x17730", Offset = "0x16B30")]
		private readonly XDeclaration <Declaration>k__BackingField;
	}
}
