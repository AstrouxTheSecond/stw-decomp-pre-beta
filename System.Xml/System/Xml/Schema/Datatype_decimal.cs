using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000198 RID: 408
	[Token(Token = "0x2000198")]
	internal class Datatype_decimal : Datatype_anySimpleType
	{
		// Token: 0x06001093 RID: 4243 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001093")]
		[Address(RVA = "0x8209F0", Offset = "0x81FDF0", VA = "0x108209F0", Slot = "25")]
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06001094 RID: 4244 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000482")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x6001094")]
			[Address(RVA = "0x820CE0", Offset = "0x8200E0", VA = "0x10820CE0", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06001095 RID: 4245 RVA: 0x00007E18 File Offset: 0x00006018
		[Token(Token = "0x17000483")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x6001095")]
			[Address(RVA = "0x1F4CF0", Offset = "0x1F40F0", VA = "0x101F4CF0", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06001096 RID: 4246 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000484")]
		public override Type ValueType
		{
			[Token(Token = "0x6001096")]
			[Address(RVA = "0x820D90", Offset = "0x820190", VA = "0x10820D90", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06001097 RID: 4247 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000485")]
		internal override Type ListValueType
		{
			[Token(Token = "0x6001097")]
			[Address(RVA = "0x820D30", Offset = "0x820130", VA = "0x10820D30", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06001098 RID: 4248 RVA: 0x00007E30 File Offset: 0x00006030
		[Token(Token = "0x17000486")]
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			[Token(Token = "0x6001098")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "19")]
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06001099 RID: 4249 RVA: 0x00007E48 File Offset: 0x00006048
		[Token(Token = "0x17000487")]
		internal override RestrictionFlags ValidRestrictionFlags
		{
			[Token(Token = "0x6001099")]
			[Address(RVA = "0x820D80", Offset = "0x820180", VA = "0x10820D80", Slot = "27")]
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x0600109A RID: 4250 RVA: 0x00007E60 File Offset: 0x00006060
		[Token(Token = "0x600109A")]
		[Address(RVA = "0x820980", Offset = "0x81FD80", VA = "0x10820980", Slot = "14")]
		internal override int Compare(object value1, object value2)
		{
			return 0;
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600109B")]
		[Address(RVA = "0x820A10", Offset = "0x81FE10", VA = "0x10820A10", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600109C")]
		[Address(RVA = "0x820C50", Offset = "0x820050", VA = "0x10820C50")]
		public Datatype_decimal()
		{
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600109D")]
		[Address(RVA = "0x820B50", Offset = "0x81FF50", VA = "0x10820B50")]
		static Datatype_decimal()
		{
		}

		// Token: 0x040008C5 RID: 2245
		[Token(Token = "0x40008C5")]
		private static readonly Type atomicValueType;

		// Token: 0x040008C6 RID: 2246
		[Token(Token = "0x40008C6")]
		private static readonly Type listValueType;

		// Token: 0x040008C7 RID: 2247
		[Token(Token = "0x40008C7")]
		private static readonly FacetsChecker numeric10FacetsChecker;
	}
}
