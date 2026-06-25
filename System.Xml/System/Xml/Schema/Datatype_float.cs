using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000196 RID: 406
	[Token(Token = "0x2000196")]
	internal class Datatype_float : Datatype_anySimpleType
	{
		// Token: 0x0600107D RID: 4221 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600107D")]
		[Address(RVA = "0x8210A0", Offset = "0x8204A0", VA = "0x108210A0", Slot = "25")]
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x0600107E RID: 4222 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000476")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x600107E")]
			[Address(RVA = "0x822060", Offset = "0x821460", VA = "0x10822060", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x0600107F RID: 4223 RVA: 0x00007D58 File Offset: 0x00005F58
		[Token(Token = "0x17000477")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x600107F")]
			[Address(RVA = "0x3E6770", Offset = "0x3E5B70", VA = "0x103E6770", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06001080 RID: 4224 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000478")]
		public override Type ValueType
		{
			[Token(Token = "0x6001080")]
			[Address(RVA = "0x822100", Offset = "0x821500", VA = "0x10822100", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06001081 RID: 4225 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000479")]
		internal override Type ListValueType
		{
			[Token(Token = "0x6001081")]
			[Address(RVA = "0x8220B0", Offset = "0x8214B0", VA = "0x108220B0", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06001082 RID: 4226 RVA: 0x00007D70 File Offset: 0x00005F70
		[Token(Token = "0x1700047A")]
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			[Token(Token = "0x6001082")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "19")]
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06001083 RID: 4227 RVA: 0x00007D88 File Offset: 0x00005F88
		[Token(Token = "0x1700047B")]
		internal override RestrictionFlags ValidRestrictionFlags
		{
			[Token(Token = "0x6001083")]
			[Address(RVA = "0x820560", Offset = "0x81F960", VA = "0x10820560", Slot = "27")]
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x06001084 RID: 4228 RVA: 0x00007DA0 File Offset: 0x00005FA0
		[Token(Token = "0x6001084")]
		[Address(RVA = "0x821DA0", Offset = "0x8211A0", VA = "0x10821DA0", Slot = "14")]
		internal override int Compare(object value1, object value2)
		{
			return 0;
		}

		// Token: 0x06001085 RID: 4229 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001085")]
		[Address(RVA = "0x821E10", Offset = "0x821210", VA = "0x10821E10", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x06001086 RID: 4230 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001086")]
		[Address(RVA = "0x821FD0", Offset = "0x8213D0", VA = "0x10821FD0")]
		public Datatype_float()
		{
		}

		// Token: 0x06001087 RID: 4231 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001087")]
		[Address(RVA = "0x821F50", Offset = "0x821350", VA = "0x10821F50")]
		static Datatype_float()
		{
		}

		// Token: 0x040008C1 RID: 2241
		[Token(Token = "0x40008C1")]
		private static readonly Type atomicValueType;

		// Token: 0x040008C2 RID: 2242
		[Token(Token = "0x40008C2")]
		private static readonly Type listValueType;
	}
}
