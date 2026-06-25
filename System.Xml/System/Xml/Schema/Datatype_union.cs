using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000190 RID: 400
	[Token(Token = "0x2000190")]
	internal class Datatype_union : Datatype_anySimpleType
	{
		// Token: 0x06001048 RID: 4168 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001048")]
		[Address(RVA = "0x823D30", Offset = "0x823130", VA = "0x10823D30", Slot = "25")]
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x06001049 RID: 4169 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001049")]
		[Address(RVA = "0x8244D0", Offset = "0x8238D0", VA = "0x108244D0")]
		internal Datatype_union(XmlSchemaSimpleType[] types)
		{
		}

		// Token: 0x0600104A RID: 4170 RVA: 0x00007B48 File Offset: 0x00005D48
		[Token(Token = "0x600104A")]
		[Address(RVA = "0x823C50", Offset = "0x823050", VA = "0x10823C50", Slot = "14")]
		internal override int Compare(object value1, object value2)
		{
			return 0;
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x0600104B RID: 4171 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700045A")]
		public override Type ValueType
		{
			[Token(Token = "0x600104B")]
			[Address(RVA = "0x824610", Offset = "0x823A10", VA = "0x10824610", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x0600104C RID: 4172 RVA: 0x00007B60 File Offset: 0x00005D60
		[Token(Token = "0x1700045B")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x600104C")]
			[Address(RVA = "0x3FB360", Offset = "0x3FA760", VA = "0x103FB360", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x0600104D RID: 4173 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700045C")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x600104D")]
			[Address(RVA = "0x824570", Offset = "0x823970", VA = "0x10824570", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x0600104E RID: 4174 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700045D")]
		internal override Type ListValueType
		{
			[Token(Token = "0x600104E")]
			[Address(RVA = "0x8245C0", Offset = "0x8239C0", VA = "0x108245C0", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x0600104F RID: 4175 RVA: 0x00007B78 File Offset: 0x00005D78
		[Token(Token = "0x1700045E")]
		internal override RestrictionFlags ValidRestrictionFlags
		{
			[Token(Token = "0x600104F")]
			[Address(RVA = "0x820970", Offset = "0x81FD70", VA = "0x10820970", Slot = "27")]
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06001050 RID: 4176 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700045F")]
		internal XmlSchemaSimpleType[] BaseMemberTypes
		{
			[Token(Token = "0x6001050")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x00007B90 File Offset: 0x00005D90
		[Token(Token = "0x6001051")]
		[Address(RVA = "0x823D50", Offset = "0x823150", VA = "0x10823D50")]
		internal bool HasAtomicMembers()
		{
			return default(bool);
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x00007BA8 File Offset: 0x00005DA8
		[Token(Token = "0x6001052")]
		[Address(RVA = "0x823DE0", Offset = "0x8231E0", VA = "0x10823DE0")]
		internal bool IsUnionBaseOf(DatatypeImplementation derivedType)
		{
			return default(bool);
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001053")]
		[Address(RVA = "0x823E70", Offset = "0x823270", VA = "0x10823E70", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001054")]
		[Address(RVA = "0x824040", Offset = "0x823440", VA = "0x10824040", Slot = "17")]
		internal override Exception TryParseValue(object value, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x06001055 RID: 4181 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001055")]
		[Address(RVA = "0x824450", Offset = "0x823850", VA = "0x10824450")]
		static Datatype_union()
		{
		}

		// Token: 0x040008BA RID: 2234
		[Token(Token = "0x40008BA")]
		private static readonly Type atomicValueType;

		// Token: 0x040008BB RID: 2235
		[Token(Token = "0x40008BB")]
		private static readonly Type listValueType;

		// Token: 0x040008BC RID: 2236
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40008BC")]
		private XmlSchemaSimpleType[] types;
	}
}
