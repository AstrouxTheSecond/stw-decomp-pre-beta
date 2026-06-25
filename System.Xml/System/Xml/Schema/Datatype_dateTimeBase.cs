using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200019C RID: 412
	[Token(Token = "0x200019C")]
	internal class Datatype_dateTimeBase : Datatype_anySimpleType
	{
		// Token: 0x060010AF RID: 4271 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010AF")]
		[Address(RVA = "0x820020", Offset = "0x81F420", VA = "0x10820020", Slot = "25")]
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x060010B0 RID: 4272 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000490")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x60010B0")]
			[Address(RVA = "0x8204B0", Offset = "0x81F8B0", VA = "0x108204B0", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x060010B1 RID: 4273 RVA: 0x00007F08 File Offset: 0x00006108
		[Token(Token = "0x17000491")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x60010B1")]
			[Address(RVA = "0x820550", Offset = "0x81F950", VA = "0x10820550", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60010B2")]
		[Address(RVA = "0x820410", Offset = "0x81F810", VA = "0x10820410")]
		internal Datatype_dateTimeBase(XsdDateTimeFlags dateTimeFlags)
		{
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x060010B3 RID: 4275 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000492")]
		public override Type ValueType
		{
			[Token(Token = "0x60010B3")]
			[Address(RVA = "0x820570", Offset = "0x81F970", VA = "0x10820570", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x060010B4 RID: 4276 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000493")]
		internal override Type ListValueType
		{
			[Token(Token = "0x60010B4")]
			[Address(RVA = "0x820500", Offset = "0x81F900", VA = "0x10820500", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x060010B5 RID: 4277 RVA: 0x00007F20 File Offset: 0x00006120
		[Token(Token = "0x17000494")]
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			[Token(Token = "0x60010B5")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "19")]
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x060010B6 RID: 4278 RVA: 0x00007F38 File Offset: 0x00006138
		[Token(Token = "0x17000495")]
		internal override RestrictionFlags ValidRestrictionFlags
		{
			[Token(Token = "0x60010B6")]
			[Address(RVA = "0x820560", Offset = "0x81F960", VA = "0x10820560", Slot = "27")]
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x060010B7 RID: 4279 RVA: 0x00007F50 File Offset: 0x00006150
		[Token(Token = "0x60010B7")]
		[Address(RVA = "0x81FF20", Offset = "0x81F320", VA = "0x1081FF20", Slot = "14")]
		internal override int Compare(object value1, object value2)
		{
			return 0;
		}

		// Token: 0x060010B8 RID: 4280 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010B8")]
		[Address(RVA = "0x820040", Offset = "0x81F440", VA = "0x10820040", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x060010B9 RID: 4281 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60010B9")]
		[Address(RVA = "0x820390", Offset = "0x81F790", VA = "0x10820390")]
		static Datatype_dateTimeBase()
		{
		}

		// Token: 0x040008CA RID: 2250
		[Token(Token = "0x40008CA")]
		private static readonly Type atomicValueType;

		// Token: 0x040008CB RID: 2251
		[Token(Token = "0x40008CB")]
		private static readonly Type listValueType;

		// Token: 0x040008CC RID: 2252
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40008CC")]
		private XsdDateTimeFlags dateTimeFlags;
	}
}
