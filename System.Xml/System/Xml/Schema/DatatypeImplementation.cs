using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200018D RID: 397
	[Token(Token = "0x200018D")]
	internal abstract class DatatypeImplementation : XmlSchemaDatatype
	{
		// Token: 0x0600100B RID: 4107 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600100B")]
		[Address(RVA = "0x8180E0", Offset = "0x8174E0", VA = "0x108180E0")]
		static DatatypeImplementation()
		{
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x0600100C RID: 4108 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000443")]
		internal static XmlSchemaSimpleType AnySimpleType
		{
			[Token(Token = "0x600100C")]
			[Address(RVA = "0x81C6B0", Offset = "0x81BAB0", VA = "0x1081C6B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x0600100D RID: 4109 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000444")]
		internal static XmlSchemaSimpleType UntypedAtomicType
		{
			[Token(Token = "0x600100D")]
			[Address(RVA = "0x81C7B0", Offset = "0x81BBB0", VA = "0x1081C7B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600100E RID: 4110 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600100E")]
		[Address(RVA = "0x816FC0", Offset = "0x8163C0", VA = "0x10816FC0")]
		internal new static DatatypeImplementation FromXmlTokenizedType(XmlTokenizedType token)
		{
			return null;
		}

		// Token: 0x0600100F RID: 4111 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600100F")]
		[Address(RVA = "0x816F40", Offset = "0x816340", VA = "0x10816F40")]
		internal new static DatatypeImplementation FromXmlTokenizedTypeXsd(XmlTokenizedType token)
		{
			return null;
		}

		// Token: 0x06001010 RID: 4112 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001010")]
		[Address(RVA = "0x816E80", Offset = "0x816280", VA = "0x10816E80")]
		internal new static DatatypeImplementation FromXdrName(string name)
		{
			return null;
		}

		// Token: 0x06001011 RID: 4113 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001011")]
		[Address(RVA = "0x816DC0", Offset = "0x8161C0", VA = "0x10816DC0")]
		private static DatatypeImplementation FromTypeName(string name)
		{
			return null;
		}

		// Token: 0x06001012 RID: 4114 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001012")]
		[Address(RVA = "0x817C80", Offset = "0x817080", VA = "0x10817C80")]
		internal static XmlSchemaSimpleType StartBuiltinType(XmlQualifiedName qname, XmlSchemaDatatype dataType)
		{
			return null;
		}

		// Token: 0x06001013 RID: 4115 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001013")]
		[Address(RVA = "0x816BB0", Offset = "0x815FB0", VA = "0x10816BB0")]
		internal static void FinishBuiltinType(XmlSchemaSimpleType derivedType, XmlSchemaSimpleType baseType)
		{
		}

		// Token: 0x06001014 RID: 4116 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001014")]
		[Address(RVA = "0x815C40", Offset = "0x815040", VA = "0x10815C40")]
		internal static void CreateBuiltinTypes()
		{
		}

		// Token: 0x06001015 RID: 4117 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001015")]
		[Address(RVA = "0x817330", Offset = "0x816730", VA = "0x10817330")]
		internal static XmlSchemaSimpleType GetSimpleTypeFromTypeCode(XmlTypeCode typeCode)
		{
			return null;
		}

		// Token: 0x06001016 RID: 4118 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001016")]
		[Address(RVA = "0x8173A0", Offset = "0x8167A0", VA = "0x108173A0")]
		internal static XmlSchemaSimpleType GetSimpleTypeFromXsdType(XmlQualifiedName qname)
		{
			return null;
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001017")]
		[Address(RVA = "0x817090", Offset = "0x816490", VA = "0x10817090")]
		internal static XmlSchemaSimpleType GetNormalizedStringTypeV1Compat()
		{
			return null;
		}

		// Token: 0x06001018 RID: 4120 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001018")]
		[Address(RVA = "0x817450", Offset = "0x816850", VA = "0x10817450")]
		internal static XmlSchemaSimpleType GetTokenTypeV1Compat()
		{
			return null;
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001019")]
		[Address(RVA = "0x817040", Offset = "0x816440", VA = "0x10817040")]
		internal static XmlSchemaSimpleType[] GetBuiltInTypes()
		{
			return null;
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x000079B0 File Offset: 0x00005BB0
		[Token(Token = "0x600101A")]
		[Address(RVA = "0x817200", Offset = "0x816600", VA = "0x10817200")]
		internal static XmlTypeCode GetPrimitiveTypeCode(XmlTypeCode typeCode)
		{
			return XmlTypeCode.None;
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600101B")]
		[Address(RVA = "0x8169F0", Offset = "0x815DF0", VA = "0x108169F0", Slot = "20")]
		internal override XmlSchemaDatatype DeriveByRestriction(XmlSchemaObjectCollection facets, XmlNameTable nameTable, XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600101C")]
		[Address(RVA = "0x8169D0", Offset = "0x815DD0", VA = "0x108169D0", Slot = "21")]
		internal override XmlSchemaDatatype DeriveByList(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x0600101D RID: 4125 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600101D")]
		[Address(RVA = "0x8167B0", Offset = "0x815BB0", VA = "0x108167B0")]
		internal XmlSchemaDatatype DeriveByList(int minSize, XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600101E")]
		[Address(RVA = "0x816AB0", Offset = "0x815EB0", VA = "0x10816AB0")]
		internal new static DatatypeImplementation DeriveByUnion(XmlSchemaSimpleType[] types, XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x0600101F RID: 4127 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600101F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "22")]
		internal override void VerifySchemaValid(XmlSchemaObjectTable notations, XmlSchemaObject caller)
		{
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x000079C8 File Offset: 0x00005BC8
		[Token(Token = "0x6001020")]
		[Address(RVA = "0x817710", Offset = "0x816B10", VA = "0x10817710", Slot = "9")]
		public override bool IsDerivedFrom(XmlSchemaDatatype datatype)
		{
			return default(bool);
		}

		// Token: 0x06001021 RID: 4129 RVA: 0x000079E0 File Offset: 0x00005BE0
		[Token(Token = "0x6001021")]
		[Address(RVA = "0x817980", Offset = "0x816D80", VA = "0x10817980", Slot = "23")]
		internal override bool IsEqual(object o1, object o2)
		{
			return default(bool);
		}

		// Token: 0x06001022 RID: 4130 RVA: 0x000079F8 File Offset: 0x00005BF8
		[Token(Token = "0x6001022")]
		[Address(RVA = "0x817630", Offset = "0x816A30", VA = "0x10817630", Slot = "24")]
		internal override bool IsComparable(XmlSchemaDatatype dtype)
		{
			return default(bool);
		}

		// Token: 0x06001023 RID: 4131 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001023")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "25")]
		internal virtual XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06001024 RID: 4132 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000445")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x6001024")]
			[Address(RVA = "0x81C700", Offset = "0x81BB00", VA = "0x1081C700", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06001025 RID: 4133 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000446")]
		internal override XmlValueConverter ValueConverter
		{
			[Token(Token = "0x6001025")]
			[Address(RVA = "0x81C800", Offset = "0x81BC00", VA = "0x1081C800", Slot = "12")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06001026 RID: 4134 RVA: 0x00007A10 File Offset: 0x00005C10
		[Token(Token = "0x17000447")]
		public override XmlTokenizedType TokenizedType
		{
			[Token(Token = "0x6001026")]
			[Address(RVA = "0x1EFD10", Offset = "0x1EF110", VA = "0x101EFD10", Slot = "5")]
			get
			{
				return XmlTokenizedType.CDATA;
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06001027 RID: 4135 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000448")]
		public override Type ValueType
		{
			[Token(Token = "0x6001027")]
			[Address(RVA = "0x81C830", Offset = "0x81BC30", VA = "0x1081C830", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06001028 RID: 4136 RVA: 0x00007A28 File Offset: 0x00005C28
		[Token(Token = "0x17000449")]
		public override XmlSchemaDatatypeVariety Variety
		{
			[Token(Token = "0x6001028")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "7")]
			get
			{
				return XmlSchemaDatatypeVariety.Atomic;
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06001029 RID: 4137 RVA: 0x00007A40 File Offset: 0x00005C40
		[Token(Token = "0x1700044A")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x6001029")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x0600102A RID: 4138 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700044B")]
		internal override RestrictionFacets Restriction
		{
			[Token(Token = "0x600102A")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x0600102B RID: 4139 RVA: 0x00007A58 File Offset: 0x00005C58
		[Token(Token = "0x1700044C")]
		internal override bool HasLexicalFacets
		{
			[Token(Token = "0x600102B")]
			[Address(RVA = "0x81C750", Offset = "0x81BB50", VA = "0x1081C750", Slot = "10")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x0600102C RID: 4140 RVA: 0x00007A70 File Offset: 0x00005C70
		[Token(Token = "0x1700044D")]
		internal override bool HasValueFacets
		{
			[Token(Token = "0x600102C")]
			[Address(RVA = "0x81C780", Offset = "0x81BB80", VA = "0x1081C780", Slot = "11")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x0600102D RID: 4141 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700044E")]
		protected DatatypeImplementation Base
		{
			[Token(Token = "0x600102D")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x0600102E RID: 4142
		[Token(Token = "0x1700044F")]
		internal abstract Type ListValueType { [Token(Token = "0x600102E")] [Address(Slot = "26")] get; }

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x0600102F RID: 4143
		[Token(Token = "0x17000450")]
		internal abstract RestrictionFlags ValidRestrictionFlags { [Token(Token = "0x600102F")] [Address(Slot = "27")] get; }

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06001030 RID: 4144 RVA: 0x00007A88 File Offset: 0x00005C88
		[Token(Token = "0x17000451")]
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			[Token(Token = "0x6001030")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "19")]
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x06001031 RID: 4145 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001031")]
		[Address(RVA = "0x817AF0", Offset = "0x816EF0", VA = "0x10817AF0", Slot = "6")]
		public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr)
		{
			return null;
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001032")]
		[Address(RVA = "0x8179B0", Offset = "0x816DB0", VA = "0x108179B0", Slot = "15")]
		internal override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, bool createAtomicValue)
		{
			return null;
		}

		// Token: 0x06001033 RID: 4147 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001033")]
		[Address(RVA = "0x817D10", Offset = "0x817110", VA = "0x10817D10", Slot = "17")]
		internal override Exception TryParseValue(object value, XmlNameTable nameTable, IXmlNamespaceResolver namespaceResolver, out object typedValue)
		{
			return null;
		}

		// Token: 0x06001034 RID: 4148 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001034")]
		[Address(RVA = "0x8175C0", Offset = "0x8169C0", VA = "0x108175C0")]
		internal string GetTypeName()
		{
			return null;
		}

		// Token: 0x06001035 RID: 4149 RVA: 0x00007AA0 File Offset: 0x00005CA0
		[Token(Token = "0x6001035")]
		[Address(RVA = "0x815BD0", Offset = "0x814FD0", VA = "0x10815BD0")]
		protected int Compare(byte[] value1, byte[] value2)
		{
			return 0;
		}

		// Token: 0x06001036 RID: 4150 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001036")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		protected DatatypeImplementation()
		{
		}

		// Token: 0x0400085A RID: 2138
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400085A")]
		private XmlSchemaDatatypeVariety variety;

		// Token: 0x0400085B RID: 2139
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400085B")]
		private RestrictionFacets restriction;

		// Token: 0x0400085C RID: 2140
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400085C")]
		private DatatypeImplementation baseType;

		// Token: 0x0400085D RID: 2141
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400085D")]
		private XmlValueConverter valueConverter;

		// Token: 0x0400085E RID: 2142
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400085E")]
		private XmlSchemaType parentSchemaType;

		// Token: 0x0400085F RID: 2143
		[Token(Token = "0x400085F")]
		private static Hashtable builtinTypes;

		// Token: 0x04000860 RID: 2144
		[Token(Token = "0x4000860")]
		private static XmlSchemaSimpleType[] enumToTypeCode;

		// Token: 0x04000861 RID: 2145
		[Token(Token = "0x4000861")]
		private static XmlSchemaSimpleType anySimpleType;

		// Token: 0x04000862 RID: 2146
		[Token(Token = "0x4000862")]
		private static XmlSchemaSimpleType anyAtomicType;

		// Token: 0x04000863 RID: 2147
		[Token(Token = "0x4000863")]
		private static XmlSchemaSimpleType untypedAtomicType;

		// Token: 0x04000864 RID: 2148
		[Token(Token = "0x4000864")]
		private static XmlSchemaSimpleType yearMonthDurationType;

		// Token: 0x04000865 RID: 2149
		[Token(Token = "0x4000865")]
		private static XmlSchemaSimpleType dayTimeDurationType;

		// Token: 0x04000866 RID: 2150
		[Token(Token = "0x4000866")]
		private static XmlSchemaSimpleType normalizedStringTypeV1Compat;

		// Token: 0x04000867 RID: 2151
		[Token(Token = "0x4000867")]
		private static XmlSchemaSimpleType tokenTypeV1Compat;

		// Token: 0x04000868 RID: 2152
		[Token(Token = "0x4000868")]
		internal static XmlQualifiedName QnAnySimpleType;

		// Token: 0x04000869 RID: 2153
		[Token(Token = "0x4000869")]
		internal static XmlQualifiedName QnAnyType;

		// Token: 0x0400086A RID: 2154
		[Token(Token = "0x400086A")]
		internal static FacetsChecker stringFacetsChecker;

		// Token: 0x0400086B RID: 2155
		[Token(Token = "0x400086B")]
		internal static FacetsChecker miscFacetsChecker;

		// Token: 0x0400086C RID: 2156
		[Token(Token = "0x400086C")]
		internal static FacetsChecker numeric2FacetsChecker;

		// Token: 0x0400086D RID: 2157
		[Token(Token = "0x400086D")]
		internal static FacetsChecker binaryFacetsChecker;

		// Token: 0x0400086E RID: 2158
		[Token(Token = "0x400086E")]
		internal static FacetsChecker dateTimeFacetsChecker;

		// Token: 0x0400086F RID: 2159
		[Token(Token = "0x400086F")]
		internal static FacetsChecker durationFacetsChecker;

		// Token: 0x04000870 RID: 2160
		[Token(Token = "0x4000870")]
		internal static FacetsChecker listFacetsChecker;

		// Token: 0x04000871 RID: 2161
		[Token(Token = "0x4000871")]
		internal static FacetsChecker qnameFacetsChecker;

		// Token: 0x04000872 RID: 2162
		[Token(Token = "0x4000872")]
		internal static FacetsChecker unionFacetsChecker;

		// Token: 0x04000873 RID: 2163
		[Token(Token = "0x4000873")]
		private static readonly DatatypeImplementation c_anySimpleType;

		// Token: 0x04000874 RID: 2164
		[Token(Token = "0x4000874")]
		private static readonly DatatypeImplementation c_anyURI;

		// Token: 0x04000875 RID: 2165
		[Token(Token = "0x4000875")]
		private static readonly DatatypeImplementation c_base64Binary;

		// Token: 0x04000876 RID: 2166
		[Token(Token = "0x4000876")]
		private static readonly DatatypeImplementation c_boolean;

		// Token: 0x04000877 RID: 2167
		[Token(Token = "0x4000877")]
		private static readonly DatatypeImplementation c_byte;

		// Token: 0x04000878 RID: 2168
		[Token(Token = "0x4000878")]
		private static readonly DatatypeImplementation c_char;

		// Token: 0x04000879 RID: 2169
		[Token(Token = "0x4000879")]
		private static readonly DatatypeImplementation c_date;

		// Token: 0x0400087A RID: 2170
		[Token(Token = "0x400087A")]
		private static readonly DatatypeImplementation c_dateTime;

		// Token: 0x0400087B RID: 2171
		[Token(Token = "0x400087B")]
		private static readonly DatatypeImplementation c_dateTimeNoTz;

		// Token: 0x0400087C RID: 2172
		[Token(Token = "0x400087C")]
		private static readonly DatatypeImplementation c_dateTimeTz;

		// Token: 0x0400087D RID: 2173
		[Token(Token = "0x400087D")]
		private static readonly DatatypeImplementation c_day;

		// Token: 0x0400087E RID: 2174
		[Token(Token = "0x400087E")]
		private static readonly DatatypeImplementation c_decimal;

		// Token: 0x0400087F RID: 2175
		[Token(Token = "0x400087F")]
		private static readonly DatatypeImplementation c_double;

		// Token: 0x04000880 RID: 2176
		[Token(Token = "0x4000880")]
		private static readonly DatatypeImplementation c_doubleXdr;

		// Token: 0x04000881 RID: 2177
		[Token(Token = "0x4000881")]
		private static readonly DatatypeImplementation c_duration;

		// Token: 0x04000882 RID: 2178
		[Token(Token = "0x4000882")]
		private static readonly DatatypeImplementation c_ENTITY;

		// Token: 0x04000883 RID: 2179
		[Token(Token = "0x4000883")]
		private static readonly DatatypeImplementation c_ENTITIES;

		// Token: 0x04000884 RID: 2180
		[Token(Token = "0x4000884")]
		private static readonly DatatypeImplementation c_ENUMERATION;

		// Token: 0x04000885 RID: 2181
		[Token(Token = "0x4000885")]
		private static readonly DatatypeImplementation c_fixed;

		// Token: 0x04000886 RID: 2182
		[Token(Token = "0x4000886")]
		private static readonly DatatypeImplementation c_float;

		// Token: 0x04000887 RID: 2183
		[Token(Token = "0x4000887")]
		private static readonly DatatypeImplementation c_floatXdr;

		// Token: 0x04000888 RID: 2184
		[Token(Token = "0x4000888")]
		private static readonly DatatypeImplementation c_hexBinary;

		// Token: 0x04000889 RID: 2185
		[Token(Token = "0x4000889")]
		private static readonly DatatypeImplementation c_ID;

		// Token: 0x0400088A RID: 2186
		[Token(Token = "0x400088A")]
		private static readonly DatatypeImplementation c_IDREF;

		// Token: 0x0400088B RID: 2187
		[Token(Token = "0x400088B")]
		private static readonly DatatypeImplementation c_IDREFS;

		// Token: 0x0400088C RID: 2188
		[Token(Token = "0x400088C")]
		private static readonly DatatypeImplementation c_int;

		// Token: 0x0400088D RID: 2189
		[Token(Token = "0x400088D")]
		private static readonly DatatypeImplementation c_integer;

		// Token: 0x0400088E RID: 2190
		[Token(Token = "0x400088E")]
		private static readonly DatatypeImplementation c_language;

		// Token: 0x0400088F RID: 2191
		[Token(Token = "0x400088F")]
		private static readonly DatatypeImplementation c_long;

		// Token: 0x04000890 RID: 2192
		[Token(Token = "0x4000890")]
		private static readonly DatatypeImplementation c_month;

		// Token: 0x04000891 RID: 2193
		[Token(Token = "0x4000891")]
		private static readonly DatatypeImplementation c_monthDay;

		// Token: 0x04000892 RID: 2194
		[Token(Token = "0x4000892")]
		private static readonly DatatypeImplementation c_Name;

		// Token: 0x04000893 RID: 2195
		[Token(Token = "0x4000893")]
		private static readonly DatatypeImplementation c_NCName;

		// Token: 0x04000894 RID: 2196
		[Token(Token = "0x4000894")]
		private static readonly DatatypeImplementation c_negativeInteger;

		// Token: 0x04000895 RID: 2197
		[Token(Token = "0x4000895")]
		private static readonly DatatypeImplementation c_NMTOKEN;

		// Token: 0x04000896 RID: 2198
		[Token(Token = "0x4000896")]
		private static readonly DatatypeImplementation c_NMTOKENS;

		// Token: 0x04000897 RID: 2199
		[Token(Token = "0x4000897")]
		private static readonly DatatypeImplementation c_nonNegativeInteger;

		// Token: 0x04000898 RID: 2200
		[Token(Token = "0x4000898")]
		private static readonly DatatypeImplementation c_nonPositiveInteger;

		// Token: 0x04000899 RID: 2201
		[Token(Token = "0x4000899")]
		private static readonly DatatypeImplementation c_normalizedString;

		// Token: 0x0400089A RID: 2202
		[Token(Token = "0x400089A")]
		private static readonly DatatypeImplementation c_NOTATION;

		// Token: 0x0400089B RID: 2203
		[Token(Token = "0x400089B")]
		private static readonly DatatypeImplementation c_positiveInteger;

		// Token: 0x0400089C RID: 2204
		[Token(Token = "0x400089C")]
		private static readonly DatatypeImplementation c_QName;

		// Token: 0x0400089D RID: 2205
		[Token(Token = "0x400089D")]
		private static readonly DatatypeImplementation c_QNameXdr;

		// Token: 0x0400089E RID: 2206
		[Token(Token = "0x400089E")]
		private static readonly DatatypeImplementation c_short;

		// Token: 0x0400089F RID: 2207
		[Token(Token = "0x400089F")]
		private static readonly DatatypeImplementation c_string;

		// Token: 0x040008A0 RID: 2208
		[Token(Token = "0x40008A0")]
		private static readonly DatatypeImplementation c_time;

		// Token: 0x040008A1 RID: 2209
		[Token(Token = "0x40008A1")]
		private static readonly DatatypeImplementation c_timeNoTz;

		// Token: 0x040008A2 RID: 2210
		[Token(Token = "0x40008A2")]
		private static readonly DatatypeImplementation c_timeTz;

		// Token: 0x040008A3 RID: 2211
		[Token(Token = "0x40008A3")]
		private static readonly DatatypeImplementation c_token;

		// Token: 0x040008A4 RID: 2212
		[Token(Token = "0x40008A4")]
		private static readonly DatatypeImplementation c_unsignedByte;

		// Token: 0x040008A5 RID: 2213
		[Token(Token = "0x40008A5")]
		private static readonly DatatypeImplementation c_unsignedInt;

		// Token: 0x040008A6 RID: 2214
		[Token(Token = "0x40008A6")]
		private static readonly DatatypeImplementation c_unsignedLong;

		// Token: 0x040008A7 RID: 2215
		[Token(Token = "0x40008A7")]
		private static readonly DatatypeImplementation c_unsignedShort;

		// Token: 0x040008A8 RID: 2216
		[Token(Token = "0x40008A8")]
		private static readonly DatatypeImplementation c_uuid;

		// Token: 0x040008A9 RID: 2217
		[Token(Token = "0x40008A9")]
		private static readonly DatatypeImplementation c_year;

		// Token: 0x040008AA RID: 2218
		[Token(Token = "0x40008AA")]
		private static readonly DatatypeImplementation c_yearMonth;

		// Token: 0x040008AB RID: 2219
		[Token(Token = "0x40008AB")]
		internal static readonly DatatypeImplementation c_normalizedStringV1Compat;

		// Token: 0x040008AC RID: 2220
		[Token(Token = "0x40008AC")]
		internal static readonly DatatypeImplementation c_tokenV1Compat;

		// Token: 0x040008AD RID: 2221
		[Token(Token = "0x40008AD")]
		private static readonly DatatypeImplementation c_anyAtomicType;

		// Token: 0x040008AE RID: 2222
		[Token(Token = "0x40008AE")]
		private static readonly DatatypeImplementation c_dayTimeDuration;

		// Token: 0x040008AF RID: 2223
		[Token(Token = "0x40008AF")]
		private static readonly DatatypeImplementation c_untypedAtomicType;

		// Token: 0x040008B0 RID: 2224
		[Token(Token = "0x40008B0")]
		private static readonly DatatypeImplementation c_yearMonthDuration;

		// Token: 0x040008B1 RID: 2225
		[Token(Token = "0x40008B1")]
		private static readonly DatatypeImplementation[] c_tokenizedTypes;

		// Token: 0x040008B2 RID: 2226
		[Token(Token = "0x40008B2")]
		private static readonly DatatypeImplementation[] c_tokenizedTypesXsd;

		// Token: 0x040008B3 RID: 2227
		[Token(Token = "0x40008B3")]
		private static readonly DatatypeImplementation.SchemaDatatypeMap[] c_XdrTypes;

		// Token: 0x040008B4 RID: 2228
		[Token(Token = "0x40008B4")]
		private static readonly DatatypeImplementation.SchemaDatatypeMap[] c_XsdTypes;

		// Token: 0x0200018E RID: 398
		[Token(Token = "0x200018E")]
		private class SchemaDatatypeMap : IComparable
		{
			// Token: 0x06001037 RID: 4151 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6001037")]
			[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
			internal SchemaDatatypeMap(string name, DatatypeImplementation type)
			{
			}

			// Token: 0x06001038 RID: 4152 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6001038")]
			[Address(RVA = "0x2A1560", Offset = "0x2A0960", VA = "0x102A1560")]
			internal SchemaDatatypeMap(string name, DatatypeImplementation type, int parentIndex)
			{
			}

			// Token: 0x06001039 RID: 4153 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001039")]
			[Address(RVA = "0x82CFA0", Offset = "0x82C3A0", VA = "0x1082CFA0")]
			public static explicit operator DatatypeImplementation(DatatypeImplementation.SchemaDatatypeMap sdm)
			{
				return null;
			}

			// Token: 0x17000452 RID: 1106
			// (get) Token: 0x0600103A RID: 4154 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000452")]
			public string Name
			{
				[Token(Token = "0x600103A")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000453 RID: 1107
			// (get) Token: 0x0600103B RID: 4155 RVA: 0x00007AB8 File Offset: 0x00005CB8
			[Token(Token = "0x17000453")]
			public int ParentIndex
			{
				[Token(Token = "0x600103B")]
				[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
				get
				{
					return 0;
				}
			}

			// Token: 0x0600103C RID: 4156 RVA: 0x00007AD0 File Offset: 0x00005CD0
			[Token(Token = "0x600103C")]
			[Address(RVA = "0x82CF40", Offset = "0x82C340", VA = "0x1082CF40", Slot = "4")]
			public int CompareTo(object obj)
			{
				return 0;
			}

			// Token: 0x040008B5 RID: 2229
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40008B5")]
			private string name;

			// Token: 0x040008B6 RID: 2230
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40008B6")]
			private DatatypeImplementation type;

			// Token: 0x040008B7 RID: 2231
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40008B7")]
			private int parentIndex;
		}
	}
}
