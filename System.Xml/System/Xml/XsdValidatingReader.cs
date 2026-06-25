using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Schema;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000A2 RID: 162
	[Token(Token = "0x20000A2")]
	internal class XsdValidatingReader : XmlReader, IXmlSchemaInfo, IXmlLineInfo, IXmlNamespaceResolver
	{
		// Token: 0x06000798 RID: 1944 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000798")]
		[Address(RVA = "0x102FB80", Offset = "0x102EF80", VA = "0x1102FB80")]
		internal XsdValidatingReader(XmlReader reader, XmlResolver xmlResolver, XmlReaderSettings readerSettings, XmlSchemaObject partialValidationType)
		{
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000799")]
		[Address(RVA = "0x102FCA0", Offset = "0x102F0A0", VA = "0x1102FCA0")]
		internal XsdValidatingReader(XmlReader reader, XmlResolver xmlResolver, XmlReaderSettings readerSettings)
		{
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600079A")]
		[Address(RVA = "0x102DAF0", Offset = "0x102CEF0", VA = "0x1102DAF0")]
		private void Init()
		{
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600079B")]
		[Address(RVA = "0x102F050", Offset = "0x102E450", VA = "0x1102F050")]
		private void SetupValidator(XmlReaderSettings readerSettings, XmlReader reader, XmlSchemaObject partialValidationType)
		{
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001E3")]
		public override XmlReaderSettings Settings
		{
			[Token(Token = "0x600079C")]
			[Address(RVA = "0x1030190", Offset = "0x102F590", VA = "0x11030190", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x00004C08 File Offset: 0x00002E08
		[Token(Token = "0x170001E4")]
		public override XmlNodeType NodeType
		{
			[Token(Token = "0x600079D")]
			[Address(RVA = "0x1030090", Offset = "0x102F490", VA = "0x11030090", Slot = "6")]
			get
			{
				return XmlNodeType.None;
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001E5")]
		public override string Name
		{
			[Token(Token = "0x600079E")]
			[Address(RVA = "0x102FF40", Offset = "0x102F340", VA = "0x1102FF40", Slot = "7")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001E6")]
		public override string LocalName
		{
			[Token(Token = "0x600079F")]
			[Address(RVA = "0x102FF00", Offset = "0x102F300", VA = "0x1102FF00", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001E7")]
		public override string NamespaceURI
		{
			[Token(Token = "0x60007A0")]
			[Address(RVA = "0x1030050", Offset = "0x102F450", VA = "0x11030050", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060007A1 RID: 1953 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001E8")]
		public override string Prefix
		{
			[Token(Token = "0x60007A1")]
			[Address(RVA = "0x1030110", Offset = "0x102F510", VA = "0x11030110", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001E9")]
		public override string Value
		{
			[Token(Token = "0x60007A2")]
			[Address(RVA = "0x1030300", Offset = "0x102F700", VA = "0x11030300", Slot = "11")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060007A3 RID: 1955 RVA: 0x00004C20 File Offset: 0x00002E20
		[Token(Token = "0x170001EA")]
		public override int Depth
		{
			[Token(Token = "0x60007A3")]
			[Address(RVA = "0x102FDE0", Offset = "0x102F1E0", VA = "0x1102FDE0", Slot = "12")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060007A4 RID: 1956 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001EB")]
		public override string BaseURI
		{
			[Token(Token = "0x60007A4")]
			[Address(RVA = "0x211FB0", Offset = "0x2113B0", VA = "0x10211FB0", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x00004C38 File Offset: 0x00002E38
		[Token(Token = "0x170001EC")]
		public override bool IsEmptyElement
		{
			[Token(Token = "0x60007A5")]
			[Address(RVA = "0x212070", Offset = "0x211470", VA = "0x10212070", Slot = "14")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060007A6 RID: 1958 RVA: 0x00004C50 File Offset: 0x00002E50
		[Token(Token = "0x170001ED")]
		public override bool IsDefault
		{
			[Token(Token = "0x60007A6")]
			[Address(RVA = "0x102FE20", Offset = "0x102F220", VA = "0x1102FE20", Slot = "15")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x00004C68 File Offset: 0x00002E68
		[Token(Token = "0x170001EE")]
		public override char QuoteChar
		{
			[Token(Token = "0x60007A7")]
			[Address(RVA = "0x212260", Offset = "0x211660", VA = "0x10212260", Slot = "16")]
			get
			{
				return '\0';
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060007A8 RID: 1960 RVA: 0x00004C80 File Offset: 0x00002E80
		[Token(Token = "0x170001EF")]
		public override XmlSpace XmlSpace
		{
			[Token(Token = "0x60007A8")]
			[Address(RVA = "0x2122F0", Offset = "0x2116F0", VA = "0x102122F0", Slot = "17")]
			get
			{
				return XmlSpace.None;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060007A9 RID: 1961 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001F0")]
		public override string XmlLang
		{
			[Token(Token = "0x60007A9")]
			[Address(RVA = "0x2122C0", Offset = "0x2116C0", VA = "0x102122C0", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060007AA RID: 1962 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001F1")]
		public override IXmlSchemaInfo SchemaInfo
		{
			[Token(Token = "0x60007AA")]
			[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "19")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060007AB RID: 1963 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001F2")]
		public override Type ValueType
		{
			[Token(Token = "0x60007AB")]
			[Address(RVA = "0x1030250", Offset = "0x102F650", VA = "0x11030250", Slot = "20")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060007AC RID: 1964 RVA: 0x00004C98 File Offset: 0x00002E98
		[Token(Token = "0x170001F3")]
		public override int AttributeCount
		{
			[Token(Token = "0x60007AC")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970", Slot = "21")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007AD")]
		[Address(RVA = "0x102D380", Offset = "0x102C780", VA = "0x1102D380", Slot = "22")]
		public override string GetAttribute(string name)
		{
			return null;
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007AE")]
		[Address(RVA = "0x102D2A0", Offset = "0x102C6A0", VA = "0x1102D2A0", Slot = "23")]
		public override string GetAttribute(string name, string namespaceURI)
		{
			return null;
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007AF")]
		[Address(RVA = "0x102D3E0", Offset = "0x102C7E0", VA = "0x1102D3E0", Slot = "24")]
		public override string GetAttribute(int i)
		{
			return null;
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x00004CB0 File Offset: 0x00002EB0
		[Token(Token = "0x60007B0")]
		[Address(RVA = "0x102DEE0", Offset = "0x102D2E0", VA = "0x1102DEE0", Slot = "25")]
		public override bool MoveToAttribute(string name)
		{
			return default(bool);
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007B1")]
		[Address(RVA = "0x102DDA0", Offset = "0x102D1A0", VA = "0x1102DDA0", Slot = "26")]
		public override void MoveToAttribute(int i)
		{
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x00004CC8 File Offset: 0x00002EC8
		[Token(Token = "0x60007B2")]
		[Address(RVA = "0x102DFE0", Offset = "0x102D3E0", VA = "0x1102DFE0", Slot = "27")]
		public override bool MoveToFirstAttribute()
		{
			return default(bool);
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x00004CE0 File Offset: 0x00002EE0
		[Token(Token = "0x60007B3")]
		[Address(RVA = "0x102E130", Offset = "0x102D530", VA = "0x1102E130", Slot = "28")]
		public override bool MoveToNextAttribute()
		{
			return default(bool);
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x00004CF8 File Offset: 0x00002EF8
		[Token(Token = "0x60007B4")]
		[Address(RVA = "0x102DF90", Offset = "0x102D390", VA = "0x1102DF90", Slot = "29")]
		public override bool MoveToElement()
		{
			return default(bool);
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00004D10 File Offset: 0x00002F10
		[Token(Token = "0x60007B5")]
		[Address(RVA = "0x102EDE0", Offset = "0x102E1E0", VA = "0x1102EDE0", Slot = "31")]
		public override bool Read()
		{
			return default(bool);
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x00004D28 File Offset: 0x00002F28
		[Token(Token = "0x170001F4")]
		public override bool EOF
		{
			[Token(Token = "0x60007B6")]
			[Address(RVA = "0x212010", Offset = "0x211410", VA = "0x10212010", Slot = "32")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007B7")]
		[Address(RVA = "0x102CFC0", Offset = "0x102C3C0", VA = "0x1102CFC0", Slot = "33")]
		public override void Close()
		{
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x00004D40 File Offset: 0x00002F40
		[Token(Token = "0x170001F5")]
		public override ReadState ReadState
		{
			[Token(Token = "0x60007B8")]
			[Address(RVA = "0x1030150", Offset = "0x102F550", VA = "0x11030150", Slot = "34")]
			get
			{
				return ReadState.Initial;
			}
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007B9")]
		[Address(RVA = "0x102F220", Offset = "0x102E620", VA = "0x1102F220", Slot = "35")]
		public override void Skip()
		{
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060007BA RID: 1978 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001F6")]
		public override XmlNameTable NameTable
		{
			[Token(Token = "0x60007BA")]
			[Address(RVA = "0x1DD430", Offset = "0x1DC830", VA = "0x101DD430", Slot = "36")]
			get
			{
				return null;
			}
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007BB")]
		[Address(RVA = "0x102DD50", Offset = "0x102D150", VA = "0x1102DD50", Slot = "37")]
		public override string LookupNamespace(string prefix)
		{
			return null;
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007BC")]
		[Address(RVA = "0x102F000", Offset = "0x102E400", VA = "0x1102F000", Slot = "39")]
		public override void ResolveEntity()
		{
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x00004D58 File Offset: 0x00002F58
		[Token(Token = "0x60007BD")]
		[Address(RVA = "0x102ECE0", Offset = "0x102E0E0", VA = "0x1102ECE0", Slot = "30")]
		public override bool ReadAttributeValue()
		{
			return default(bool);
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060007BE RID: 1982 RVA: 0x00004D70 File Offset: 0x00002F70
		[Token(Token = "0x170001F7")]
		bool IXmlSchemaInfo.IsDefault
		{
			[Token(Token = "0x60007BE")]
			[Address(RVA = "0x102F520", Offset = "0x102E920", VA = "0x1102F520", Slot = "54")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060007BF RID: 1983 RVA: 0x00004D88 File Offset: 0x00002F88
		[Token(Token = "0x170001F8")]
		bool IXmlSchemaInfo.IsNil
		{
			[Token(Token = "0x60007BF")]
			[Address(RVA = "0x102F5B0", Offset = "0x102E9B0", VA = "0x1102F5B0", Slot = "55")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060007C0 RID: 1984 RVA: 0x00004DA0 File Offset: 0x00002FA0
		[Token(Token = "0x170001F9")]
		XmlSchemaValidity IXmlSchemaInfo.Validity
		{
			[Token(Token = "0x60007C0")]
			[Address(RVA = "0x102F820", Offset = "0x102EC20", VA = "0x1102F820", Slot = "53")]
			get
			{
				return XmlSchemaValidity.NotKnown;
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060007C1 RID: 1985 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001FA")]
		XmlSchemaSimpleType IXmlSchemaInfo.MemberType
		{
			[Token(Token = "0x60007C1")]
			[Address(RVA = "0x102F5F0", Offset = "0x102E9F0", VA = "0x1102F5F0", Slot = "56")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060007C2 RID: 1986 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001FB")]
		XmlSchemaType IXmlSchemaInfo.SchemaType
		{
			[Token(Token = "0x60007C2")]
			[Address(RVA = "0x102F7D0", Offset = "0x102EBD0", VA = "0x1102F7D0", Slot = "57")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001FC")]
		XmlSchemaElement IXmlSchemaInfo.SchemaElement
		{
			[Token(Token = "0x60007C3")]
			[Address(RVA = "0x102F770", Offset = "0x102EB70", VA = "0x1102F770", Slot = "58")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060007C4 RID: 1988 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001FD")]
		XmlSchemaAttribute IXmlSchemaInfo.SchemaAttribute
		{
			[Token(Token = "0x60007C4")]
			[Address(RVA = "0x102F730", Offset = "0x102EB30", VA = "0x1102F730", Slot = "59")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x00004DB8 File Offset: 0x00002FB8
		[Token(Token = "0x170001FE")]
		public int LineNumber
		{
			[Token(Token = "0x60007C5")]
			[Address(RVA = "0x102FE60", Offset = "0x102F260", VA = "0x1102FE60", Slot = "60")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x00004DD0 File Offset: 0x00002FD0
		[Token(Token = "0x170001FF")]
		public int LinePosition
		{
			[Token(Token = "0x60007C6")]
			[Address(RVA = "0x102FEB0", Offset = "0x102F2B0", VA = "0x1102FEB0", Slot = "61")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007C7")]
		[Address(RVA = "0x102F370", Offset = "0x102E770", VA = "0x1102F370", Slot = "62")]
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return null;
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007C8")]
		[Address(RVA = "0x102F440", Offset = "0x102E840", VA = "0x1102F440", Slot = "63")]
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return null;
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007C9")]
		[Address(RVA = "0x102F4B0", Offset = "0x102E8B0", VA = "0x1102F4B0", Slot = "64")]
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return null;
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007CA")]
		[Address(RVA = "0x212290", Offset = "0x211690", VA = "0x10212290")]
		private object GetStringValue()
		{
			return null;
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060007CB RID: 1995 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000200")]
		private XmlSchemaInfo AttributeSchemaInfo
		{
			[Token(Token = "0x60007CB")]
			[Address(RVA = "0x102FDC0", Offset = "0x102F1C0", VA = "0x1102FDC0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007CC")]
		[Address(RVA = "0x102E9B0", Offset = "0x102DDB0", VA = "0x1102E9B0")]
		private void ProcessReaderEvent()
		{
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007CD")]
		[Address(RVA = "0x102E260", Offset = "0x102D660", VA = "0x1102E260")]
		private void ProcessElementEvent()
		{
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007CE")]
		[Address(RVA = "0x102E7B0", Offset = "0x102DBB0", VA = "0x1102E7B0")]
		private void ProcessEndElementEvent()
		{
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007CF")]
		[Address(RVA = "0x102F8C0", Offset = "0x102ECC0", VA = "0x1102F8C0")]
		private void ValidateAttributes()
		{
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007D0")]
		[Address(RVA = "0x102CF70", Offset = "0x102C370", VA = "0x1102CF70")]
		private void ClearAttributesInfo()
		{
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007D1")]
		[Address(RVA = "0x102D100", Offset = "0x102C500", VA = "0x1102D100")]
		private AttributePSVIInfo GetAttributePSVI(string name)
		{
			return null;
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007D2")]
		[Address(RVA = "0x102D070", Offset = "0x102C470", VA = "0x1102D070")]
		private AttributePSVIInfo GetAttributePSVI(string localName, string ns)
		{
			return null;
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007D3")]
		[Address(RVA = "0x102D550", Offset = "0x102C950", VA = "0x1102D550")]
		private ValidatingReaderNodeData GetDefaultAttribute(string name, bool updatePosition)
		{
			return null;
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007D4")]
		[Address(RVA = "0x102D650", Offset = "0x102CA50", VA = "0x1102D650")]
		private ValidatingReaderNodeData GetDefaultAttribute(string attrLocalName, string ns, bool updatePosition)
		{
			return null;
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007D5")]
		[Address(RVA = "0x102CE00", Offset = "0x102C200", VA = "0x1102CE00")]
		private AttributePSVIInfo AddAttributePSVI(int attIndex)
		{
			return null;
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x00004DE8 File Offset: 0x00002FE8
		[Token(Token = "0x60007D6")]
		[Address(RVA = "0x102DD10", Offset = "0x102D110", VA = "0x1102DD10")]
		private bool IsXSDRoot(string localName, string ns)
		{
			return default(bool);
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007D7")]
		[Address(RVA = "0x102E8E0", Offset = "0x102DCE0", VA = "0x1102E8E0")]
		private void ProcessInlineSchema()
		{
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007D8")]
		[Address(RVA = "0x102EB30", Offset = "0x102DF30", VA = "0x1102EB30")]
		private void ReadAheadForMemberType()
		{
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007D9")]
		[Address(RVA = "0x102D770", Offset = "0x102CB70", VA = "0x1102D770")]
		private void GetIsDefault()
		{
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007DA")]
		[Address(RVA = "0x102D9C0", Offset = "0x102CDC0", VA = "0x1102D9C0")]
		private void GetMemberType()
		{
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007DB")]
		[Address(RVA = "0x102D4A0", Offset = "0x102C8A0", VA = "0x1102D4A0")]
		private XsdCachingReader GetCachingReader()
		{
			return null;
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007DC")]
		[Address(RVA = "0x102D000", Offset = "0x102C400", VA = "0x1102D000")]
		internal ValidatingReaderNodeData CreateDummyTextNode(string attributeValue, int depth)
		{
			return null;
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007DD")]
		[Address(RVA = "0x102CF40", Offset = "0x102C340", VA = "0x1102CF40")]
		internal void CachingCallBack(XsdCachingReader cachingReader)
		{
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007DE")]
		[Address(RVA = "0x102DA80", Offset = "0x102CE80", VA = "0x1102DA80")]
		private string GetOriginalAtomicValueStringOfElement()
		{
			return null;
		}

		// Token: 0x0400049A RID: 1178
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400049A")]
		private XmlReader coreReader;

		// Token: 0x0400049B RID: 1179
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400049B")]
		private IXmlNamespaceResolver coreReaderNSResolver;

		// Token: 0x0400049C RID: 1180
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400049C")]
		private IXmlNamespaceResolver thisNSResolver;

		// Token: 0x0400049D RID: 1181
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400049D")]
		private XmlSchemaValidator validator;

		// Token: 0x0400049E RID: 1182
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400049E")]
		private XmlResolver xmlResolver;

		// Token: 0x0400049F RID: 1183
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400049F")]
		private ValidationEventHandler validationEvent;

		// Token: 0x040004A0 RID: 1184
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40004A0")]
		private XsdValidatingReader.ValidatingReaderState validationState;

		// Token: 0x040004A1 RID: 1185
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40004A1")]
		private XmlValueGetter valueGetter;

		// Token: 0x040004A2 RID: 1186
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40004A2")]
		private XmlNamespaceManager nsManager;

		// Token: 0x040004A3 RID: 1187
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40004A3")]
		private bool manageNamespaces;

		// Token: 0x040004A4 RID: 1188
		[FieldOffset(Offset = "0x2D")]
		[Token(Token = "0x40004A4")]
		private bool processInlineSchema;

		// Token: 0x040004A5 RID: 1189
		[FieldOffset(Offset = "0x2E")]
		[Token(Token = "0x40004A5")]
		private bool replayCache;

		// Token: 0x040004A6 RID: 1190
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40004A6")]
		private ValidatingReaderNodeData cachedNode;

		// Token: 0x040004A7 RID: 1191
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40004A7")]
		private AttributePSVIInfo attributePSVI;

		// Token: 0x040004A8 RID: 1192
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40004A8")]
		private int attributeCount;

		// Token: 0x040004A9 RID: 1193
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40004A9")]
		private int coreReaderAttributeCount;

		// Token: 0x040004AA RID: 1194
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40004AA")]
		private int currentAttrIndex;

		// Token: 0x040004AB RID: 1195
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40004AB")]
		private AttributePSVIInfo[] attributePSVINodes;

		// Token: 0x040004AC RID: 1196
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40004AC")]
		private ArrayList defaultAttributes;

		// Token: 0x040004AD RID: 1197
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40004AD")]
		private Parser inlineSchemaParser;

		// Token: 0x040004AE RID: 1198
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40004AE")]
		private object atomicValue;

		// Token: 0x040004AF RID: 1199
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40004AF")]
		private XmlSchemaInfo xmlSchemaInfo;

		// Token: 0x040004B0 RID: 1200
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40004B0")]
		private string originalAtomicValueString;

		// Token: 0x040004B1 RID: 1201
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40004B1")]
		private XmlNameTable coreReaderNameTable;

		// Token: 0x040004B2 RID: 1202
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40004B2")]
		private XsdCachingReader cachingReader;

		// Token: 0x040004B3 RID: 1203
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40004B3")]
		private ValidatingReaderNodeData textNode;

		// Token: 0x040004B4 RID: 1204
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40004B4")]
		private string NsXmlNs;

		// Token: 0x040004B5 RID: 1205
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40004B5")]
		private string NsXs;

		// Token: 0x040004B6 RID: 1206
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40004B6")]
		private string NsXsi;

		// Token: 0x040004B7 RID: 1207
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x40004B7")]
		private string XsiType;

		// Token: 0x040004B8 RID: 1208
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40004B8")]
		private string XsiNil;

		// Token: 0x040004B9 RID: 1209
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x40004B9")]
		private string XsdSchema;

		// Token: 0x040004BA RID: 1210
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x40004BA")]
		private string XsiSchemaLocation;

		// Token: 0x040004BB RID: 1211
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x40004BB")]
		private string XsiNoNamespaceSchemaLocation;

		// Token: 0x040004BC RID: 1212
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x40004BC")]
		private XmlCharType xmlCharType;

		// Token: 0x040004BD RID: 1213
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x40004BD")]
		private IXmlLineInfo lineInfo;

		// Token: 0x040004BE RID: 1214
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x40004BE")]
		private ReadContentAsBinaryHelper readBinaryHelper;

		// Token: 0x040004BF RID: 1215
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x40004BF")]
		private XsdValidatingReader.ValidatingReaderState savedState;

		// Token: 0x040004C0 RID: 1216
		[Token(Token = "0x40004C0")]
		private static Type TypeOfString;

		// Token: 0x020000A3 RID: 163
		[Token(Token = "0x20000A3")]
		private enum ValidatingReaderState
		{
			// Token: 0x040004C2 RID: 1218
			[Token(Token = "0x40004C2")]
			None,
			// Token: 0x040004C3 RID: 1219
			[Token(Token = "0x40004C3")]
			Init,
			// Token: 0x040004C4 RID: 1220
			[Token(Token = "0x40004C4")]
			Read,
			// Token: 0x040004C5 RID: 1221
			[Token(Token = "0x40004C5")]
			OnDefaultAttribute = -1,
			// Token: 0x040004C6 RID: 1222
			[Token(Token = "0x40004C6")]
			OnReadAttributeValue = -2,
			// Token: 0x040004C7 RID: 1223
			[Token(Token = "0x40004C7")]
			OnAttribute = 3,
			// Token: 0x040004C8 RID: 1224
			[Token(Token = "0x40004C8")]
			ClearAttributes,
			// Token: 0x040004C9 RID: 1225
			[Token(Token = "0x40004C9")]
			ParseInlineSchema,
			// Token: 0x040004CA RID: 1226
			[Token(Token = "0x40004CA")]
			ReadAhead,
			// Token: 0x040004CB RID: 1227
			[Token(Token = "0x40004CB")]
			OnReadBinaryContent,
			// Token: 0x040004CC RID: 1228
			[Token(Token = "0x40004CC")]
			ReaderClosed,
			// Token: 0x040004CD RID: 1229
			[Token(Token = "0x40004CD")]
			EOF,
			// Token: 0x040004CE RID: 1230
			[Token(Token = "0x40004CE")]
			Error
		}
	}
}
