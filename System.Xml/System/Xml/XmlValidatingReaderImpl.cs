using System;
using System.Collections.Generic;
using System.Xml.Schema;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000088 RID: 136
	[Token(Token = "0x2000088")]
	internal sealed class XmlValidatingReaderImpl : XmlReader, IXmlLineInfo, IXmlNamespaceResolver
	{
		// Token: 0x06000680 RID: 1664 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000680")]
		[Address(RVA = "0x681F90", Offset = "0x681390", VA = "0x10681F90")]
		internal XmlValidatingReaderImpl(XmlReader reader, ValidationEventHandler settingsEventHandler, bool processIdentityConstraints)
		{
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000190")]
		public override XmlReaderSettings Settings
		{
			[Token(Token = "0x6000681")]
			[Address(RVA = "0x682420", Offset = "0x681820", VA = "0x10682420", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x000045F0 File Offset: 0x000027F0
		[Token(Token = "0x17000191")]
		public override XmlNodeType NodeType
		{
			[Token(Token = "0x6000682")]
			[Address(RVA = "0x1D0730", Offset = "0x1CFB30", VA = "0x101D0730", Slot = "6")]
			get
			{
				return XmlNodeType.None;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000192")]
		public override string Name
		{
			[Token(Token = "0x6000683")]
			[Address(RVA = "0x212160", Offset = "0x211560", VA = "0x10212160", Slot = "7")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000193")]
		public override string LocalName
		{
			[Token(Token = "0x6000684")]
			[Address(RVA = "0x212100", Offset = "0x211500", VA = "0x10212100", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000194")]
		public override string NamespaceURI
		{
			[Token(Token = "0x6000685")]
			[Address(RVA = "0x2121C0", Offset = "0x2115C0", VA = "0x102121C0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000195")]
		public override string Prefix
		{
			[Token(Token = "0x6000686")]
			[Address(RVA = "0x212230", Offset = "0x211630", VA = "0x10212230", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000196")]
		public override string Value
		{
			[Token(Token = "0x6000687")]
			[Address(RVA = "0x212290", Offset = "0x211690", VA = "0x10212290", Slot = "11")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x00004608 File Offset: 0x00002808
		[Token(Token = "0x17000197")]
		public override int Depth
		{
			[Token(Token = "0x6000688")]
			[Address(RVA = "0x211FE0", Offset = "0x2113E0", VA = "0x10211FE0", Slot = "12")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000689 RID: 1673 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000198")]
		public override string BaseURI
		{
			[Token(Token = "0x6000689")]
			[Address(RVA = "0x211FB0", Offset = "0x2113B0", VA = "0x10211FB0", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600068A RID: 1674 RVA: 0x00004620 File Offset: 0x00002820
		[Token(Token = "0x17000199")]
		public override bool IsEmptyElement
		{
			[Token(Token = "0x600068A")]
			[Address(RVA = "0x212070", Offset = "0x211470", VA = "0x10212070", Slot = "14")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600068B RID: 1675 RVA: 0x00004638 File Offset: 0x00002838
		[Token(Token = "0x1700019A")]
		public override bool IsDefault
		{
			[Token(Token = "0x600068B")]
			[Address(RVA = "0x212040", Offset = "0x211440", VA = "0x10212040", Slot = "15")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x00004650 File Offset: 0x00002850
		[Token(Token = "0x1700019B")]
		public override char QuoteChar
		{
			[Token(Token = "0x600068C")]
			[Address(RVA = "0x212260", Offset = "0x211660", VA = "0x10212260", Slot = "16")]
			get
			{
				return '\0';
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x0600068D RID: 1677 RVA: 0x00004668 File Offset: 0x00002868
		[Token(Token = "0x1700019C")]
		public override XmlSpace XmlSpace
		{
			[Token(Token = "0x600068D")]
			[Address(RVA = "0x2122F0", Offset = "0x2116F0", VA = "0x102122F0", Slot = "17")]
			get
			{
				return XmlSpace.None;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700019D")]
		public override string XmlLang
		{
			[Token(Token = "0x600068E")]
			[Address(RVA = "0x2122C0", Offset = "0x2116C0", VA = "0x102122C0", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x0600068F RID: 1679 RVA: 0x00004680 File Offset: 0x00002880
		[Token(Token = "0x1700019E")]
		public override ReadState ReadState
		{
			[Token(Token = "0x600068F")]
			[Address(RVA = "0x6823E0", Offset = "0x6817E0", VA = "0x106823E0", Slot = "34")]
			get
			{
				return ReadState.Initial;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x00004698 File Offset: 0x00002898
		[Token(Token = "0x1700019F")]
		public override bool EOF
		{
			[Token(Token = "0x6000690")]
			[Address(RVA = "0x212010", Offset = "0x211410", VA = "0x10212010", Slot = "32")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000691 RID: 1681 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001A0")]
		public override XmlNameTable NameTable
		{
			[Token(Token = "0x6000691")]
			[Address(RVA = "0x212130", Offset = "0x211530", VA = "0x10212130", Slot = "36")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000692 RID: 1682 RVA: 0x000046B0 File Offset: 0x000028B0
		[Token(Token = "0x170001A1")]
		public override int AttributeCount
		{
			[Token(Token = "0x6000692")]
			[Address(RVA = "0x1D0850", Offset = "0x1CFC50", VA = "0x101D0850", Slot = "21")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000693")]
		[Address(RVA = "0x2118A0", Offset = "0x210CA0", VA = "0x102118A0", Slot = "22")]
		public override string GetAttribute(string name)
		{
			return null;
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000694")]
		[Address(RVA = "0x2118D0", Offset = "0x210CD0", VA = "0x102118D0", Slot = "23")]
		public override string GetAttribute(string localName, string namespaceURI)
		{
			return null;
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000695")]
		[Address(RVA = "0x211900", Offset = "0x210D00", VA = "0x10211900", Slot = "24")]
		public override string GetAttribute(int i)
		{
			return null;
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x000046C8 File Offset: 0x000028C8
		[Token(Token = "0x6000696")]
		[Address(RVA = "0x6814C0", Offset = "0x6808C0", VA = "0x106814C0", Slot = "25")]
		public override bool MoveToAttribute(string name)
		{
			return default(bool);
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000697")]
		[Address(RVA = "0x681500", Offset = "0x680900", VA = "0x10681500", Slot = "26")]
		public override void MoveToAttribute(int i)
		{
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x000046E0 File Offset: 0x000028E0
		[Token(Token = "0x6000698")]
		[Address(RVA = "0x681580", Offset = "0x680980", VA = "0x10681580", Slot = "27")]
		public override bool MoveToFirstAttribute()
		{
			return default(bool);
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x000046F8 File Offset: 0x000028F8
		[Token(Token = "0x6000699")]
		[Address(RVA = "0x6815C0", Offset = "0x6809C0", VA = "0x106815C0", Slot = "28")]
		public override bool MoveToNextAttribute()
		{
			return default(bool);
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x00004710 File Offset: 0x00002910
		[Token(Token = "0x600069A")]
		[Address(RVA = "0x681540", Offset = "0x680940", VA = "0x10681540", Slot = "29")]
		public override bool MoveToElement()
		{
			return default(bool);
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x00004728 File Offset: 0x00002928
		[Token(Token = "0x600069B")]
		[Address(RVA = "0x681970", Offset = "0x680D70", VA = "0x10681970", Slot = "31")]
		public override bool Read()
		{
			return default(bool);
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600069C")]
		[Address(RVA = "0x6811F0", Offset = "0x6805F0", VA = "0x106811F0", Slot = "33")]
		public override void Close()
		{
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600069D")]
		[Address(RVA = "0x681390", Offset = "0x680790", VA = "0x10681390", Slot = "37")]
		public override string LookupNamespace(string prefix)
		{
			return null;
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x00004740 File Offset: 0x00002940
		[Token(Token = "0x600069E")]
		[Address(RVA = "0x681850", Offset = "0x680C50", VA = "0x10681850", Slot = "30")]
		public override bool ReadAttributeValue()
		{
			return default(bool);
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x00004758 File Offset: 0x00002958
		[Token(Token = "0x170001A2")]
		public override bool CanResolveEntity
		{
			[Token(Token = "0x600069F")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "38")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006A0")]
		[Address(RVA = "0x681CB0", Offset = "0x6810B0", VA = "0x10681CB0", Slot = "39")]
		public override void ResolveEntity()
		{
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006A1")]
		[Address(RVA = "0x681410", Offset = "0x680810", VA = "0x10681410")]
		internal void MoveOffEntityReference()
		{
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006A2")]
		[Address(RVA = "0x6818B0", Offset = "0x680CB0", VA = "0x106818B0", Slot = "42")]
		public override string ReadString()
		{
			return null;
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x00004770 File Offset: 0x00002970
		[Token(Token = "0x170001A3")]
		public int LineNumber
		{
			[Token(Token = "0x60006A3")]
			[Address(RVA = "0x682290", Offset = "0x681690", VA = "0x10682290", Slot = "53")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x00004788 File Offset: 0x00002988
		[Token(Token = "0x170001A4")]
		public int LinePosition
		{
			[Token(Token = "0x60006A4")]
			[Address(RVA = "0x682310", Offset = "0x681710", VA = "0x10682310", Slot = "54")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006A5")]
		[Address(RVA = "0x681230", Offset = "0x680630", VA = "0x10681230", Slot = "55")]
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return null;
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006A6")]
		[Address(RVA = "0x20EC40", Offset = "0x20E040", VA = "0x1020EC40", Slot = "56")]
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return null;
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006A7")]
		[Address(RVA = "0x6813C0", Offset = "0x6807C0", VA = "0x106813C0", Slot = "57")]
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return null;
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006A8")]
		[Address(RVA = "0x681230", Offset = "0x680630", VA = "0x10681230")]
		internal IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return null;
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006A9")]
		[Address(RVA = "0x6813C0", Offset = "0x6807C0", VA = "0x106813C0")]
		internal string LookupPrefix(string namespaceName)
		{
			return null;
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x000047A0 File Offset: 0x000029A0
		[Token(Token = "0x170001A5")]
		internal ValidationType ValidationType
		{
			[Token(Token = "0x60006AA")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return ValidationType.None;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001A6")]
		internal XmlSchemaCollection Schemas
		{
			[Token(Token = "0x60006AB")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x000047B8 File Offset: 0x000029B8
		[Token(Token = "0x170001A7")]
		internal bool Namespaces
		{
			[Token(Token = "0x60006AC")]
			[Address(RVA = "0x6823C0", Offset = "0x6817C0", VA = "0x106823C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006AD")]
		[Address(RVA = "0x681600", Offset = "0x680A00", VA = "0x10681600")]
		private void ParseDtdFromParserContext()
		{
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006AE")]
		[Address(RVA = "0x681F20", Offset = "0x681320", VA = "0x10681F20")]
		private void ValidateDtd()
		{
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006AF")]
		[Address(RVA = "0x681C20", Offset = "0x681020", VA = "0x10681C20")]
		private void ResolveEntityInternally()
		{
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006B0")]
		[Address(RVA = "0x681CF0", Offset = "0x6810F0", VA = "0x10681CF0")]
		private void SetupValidation(ValidationType valType)
		{
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006B1")]
		[Address(RVA = "0x6812E0", Offset = "0x6806E0", VA = "0x106812E0")]
		private XmlResolver GetResolver()
		{
			return null;
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006B2")]
		[Address(RVA = "0x681740", Offset = "0x680B40", VA = "0x10681740")]
		private void ProcessCoreReaderEvent()
		{
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060006B3 RID: 1715 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060006B4 RID: 1716 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001A8")]
		internal BaseValidator Validator
		{
			[Token(Token = "0x60006B3")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
			[Token(Token = "0x60006B4")]
			[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
			set
			{
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001A9")]
		internal override XmlNamespaceManager NamespaceManager
		{
			[Token(Token = "0x60006B5")]
			[Address(RVA = "0x682390", Offset = "0x681790", VA = "0x10682390", Slot = "51")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x000047D0 File Offset: 0x000029D0
		[Token(Token = "0x170001AA")]
		internal bool StandAlone
		{
			[Token(Token = "0x60006B6")]
			[Address(RVA = "0x6824E0", Offset = "0x6818E0", VA = "0x106824E0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001AB RID: 427
		// (set) Token: 0x060006B7 RID: 1719 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001AB")]
		internal object SchemaTypeObject
		{
			[Token(Token = "0x60006B7")]
			[Address(RVA = "0x682530", Offset = "0x681930", VA = "0x10682530")]
			set
			{
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001AC")]
		internal object TypedValueObject
		{
			[Token(Token = "0x60006B8")]
			[Address(RVA = "0x682500", Offset = "0x681900", VA = "0x10682500")]
			get
			{
				return null;
			}
			[Token(Token = "0x60006B9")]
			[Address(RVA = "0x682560", Offset = "0x681960", VA = "0x10682560")]
			set
			{
			}
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x000047E8 File Offset: 0x000029E8
		[Token(Token = "0x60006BA")]
		[Address(RVA = "0x6811C0", Offset = "0x6805C0", VA = "0x106811C0")]
		internal bool AddDefaultAttribute(SchemaAttDef attdef)
		{
			return default(bool);
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001AD")]
		internal override IDtdInfo DtdInfo
		{
			[Token(Token = "0x60006BB")]
			[Address(RVA = "0x682260", Offset = "0x681660", VA = "0x10682260", Slot = "52")]
			get
			{
				return null;
			}
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006BC")]
		[Address(RVA = "0x681E20", Offset = "0x681220", VA = "0x10681E20")]
		internal void ValidateDefaultAttributeOnUse(IDtdDefaultAttributeInfo defaultAttribute, XmlTextReaderImpl coreReader)
		{
		}

		// Token: 0x040003BD RID: 957
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003BD")]
		private XmlReader coreReader;

		// Token: 0x040003BE RID: 958
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40003BE")]
		private XmlTextReaderImpl coreReaderImpl;

		// Token: 0x040003BF RID: 959
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40003BF")]
		private IXmlNamespaceResolver coreReaderNSResolver;

		// Token: 0x040003C0 RID: 960
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40003C0")]
		private ValidationType validationType;

		// Token: 0x040003C1 RID: 961
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40003C1")]
		private BaseValidator validator;

		// Token: 0x040003C2 RID: 962
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40003C2")]
		private XmlSchemaCollection schemaCollection;

		// Token: 0x040003C3 RID: 963
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40003C3")]
		private bool processIdentityConstraints;

		// Token: 0x040003C4 RID: 964
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40003C4")]
		private XmlValidatingReaderImpl.ParsingFunction parsingFunction;

		// Token: 0x040003C5 RID: 965
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40003C5")]
		private XmlValidatingReaderImpl.ValidationEventHandling eventHandling;

		// Token: 0x040003C6 RID: 966
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40003C6")]
		private XmlParserContext parserContext;

		// Token: 0x040003C7 RID: 967
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40003C7")]
		private ReadContentAsBinaryHelper readBinaryHelper;

		// Token: 0x040003C8 RID: 968
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40003C8")]
		private XmlReader outerReader;

		// Token: 0x040003C9 RID: 969
		[Token(Token = "0x40003C9")]
		private static XmlResolver s_tempResolver;

		// Token: 0x02000089 RID: 137
		[Token(Token = "0x2000089")]
		private enum ParsingFunction
		{
			// Token: 0x040003CB RID: 971
			[Token(Token = "0x40003CB")]
			Read,
			// Token: 0x040003CC RID: 972
			[Token(Token = "0x40003CC")]
			Init,
			// Token: 0x040003CD RID: 973
			[Token(Token = "0x40003CD")]
			ParseDtdFromContext,
			// Token: 0x040003CE RID: 974
			[Token(Token = "0x40003CE")]
			ResolveEntityInternally,
			// Token: 0x040003CF RID: 975
			[Token(Token = "0x40003CF")]
			InReadBinaryContent,
			// Token: 0x040003D0 RID: 976
			[Token(Token = "0x40003D0")]
			ReaderClosed,
			// Token: 0x040003D1 RID: 977
			[Token(Token = "0x40003D1")]
			Error,
			// Token: 0x040003D2 RID: 978
			[Token(Token = "0x40003D2")]
			None
		}

		// Token: 0x0200008A RID: 138
		[Token(Token = "0x200008A")]
		internal class ValidationEventHandling : IValidationEventHandling
		{
			// Token: 0x060006BD RID: 1725 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006BD")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			internal ValidationEventHandling(XmlValidatingReaderImpl reader)
			{
			}

			// Token: 0x170001AE RID: 430
			// (get) Token: 0x060006BE RID: 1726 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001AE")]
			object IValidationEventHandling.EventHandler
			{
				[Token(Token = "0x60006BE")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				get
				{
					return null;
				}
			}

			// Token: 0x060006BF RID: 1727 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006BF")]
			[Address(RVA = "0x677C90", Offset = "0x677090", VA = "0x10677C90", Slot = "5")]
			void IValidationEventHandling.SendEvent(Exception exception, XmlSeverityType severity)
			{
			}

			// Token: 0x060006C0 RID: 1728 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006C0")]
			[Address(RVA = "0x677C30", Offset = "0x677030", VA = "0x10677C30")]
			internal void AddHandler(ValidationEventHandler handler)
			{
			}

			// Token: 0x040003D3 RID: 979
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40003D3")]
			private XmlValidatingReaderImpl reader;

			// Token: 0x040003D4 RID: 980
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40003D4")]
			private ValidationEventHandler eventHandler;
		}
	}
}
