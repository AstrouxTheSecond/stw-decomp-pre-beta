using System;
using System.Xml.Schema;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x0200005F RID: 95
	[Token(Token = "0x200005F")]
	internal class XmlAsyncCheckReaderWithLineInfoNSSchema : XmlAsyncCheckReaderWithLineInfoNS, IXmlSchemaInfo
	{
		// Token: 0x060002CE RID: 718 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002CE")]
		[Address(RVA = "0x3804B0", Offset = "0x37F8B0", VA = "0x103804B0")]
		public XmlAsyncCheckReaderWithLineInfoNSSchema(XmlReader reader)
		{
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060002CF RID: 719 RVA: 0x00003348 File Offset: 0x00001548
		[Token(Token = "0x170000BB")]
		XmlSchemaValidity IXmlSchemaInfo.Validity
		{
			[Token(Token = "0x60002CF")]
			[Address(RVA = "0x380460", Offset = "0x37F860", VA = "0x10380460", Slot = "60")]
			get
			{
				return XmlSchemaValidity.NotKnown;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x00003360 File Offset: 0x00001560
		[Token(Token = "0x170000BC")]
		bool IXmlSchemaInfo.IsDefault
		{
			[Token(Token = "0x60002D0")]
			[Address(RVA = "0x3801E0", Offset = "0x37F5E0", VA = "0x103801E0", Slot = "61")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x00003378 File Offset: 0x00001578
		[Token(Token = "0x170000BD")]
		bool IXmlSchemaInfo.IsNil
		{
			[Token(Token = "0x60002D1")]
			[Address(RVA = "0x380230", Offset = "0x37F630", VA = "0x10380230", Slot = "62")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BE")]
		XmlSchemaSimpleType IXmlSchemaInfo.MemberType
		{
			[Token(Token = "0x60002D2")]
			[Address(RVA = "0x380280", Offset = "0x37F680", VA = "0x10380280", Slot = "63")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BF")]
		XmlSchemaType IXmlSchemaInfo.SchemaType
		{
			[Token(Token = "0x60002D3")]
			[Address(RVA = "0x380410", Offset = "0x37F810", VA = "0x10380410", Slot = "64")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C0")]
		XmlSchemaElement IXmlSchemaInfo.SchemaElement
		{
			[Token(Token = "0x60002D4")]
			[Address(RVA = "0x380370", Offset = "0x37F770", VA = "0x10380370", Slot = "65")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C1")]
		XmlSchemaAttribute IXmlSchemaInfo.SchemaAttribute
		{
			[Token(Token = "0x60002D5")]
			[Address(RVA = "0x3802D0", Offset = "0x37F6D0", VA = "0x103802D0", Slot = "66")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000204 RID: 516
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000204")]
		private readonly IXmlSchemaInfo readerAsIXmlSchemaInfo;
	}
}
