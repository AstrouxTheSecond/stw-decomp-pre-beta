using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000199 RID: 409
	[Token(Token = "0x2000199")]
	internal class Datatype_duration : Datatype_anySimpleType
	{
		// Token: 0x0600109E RID: 4254 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600109E")]
		[Address(RVA = "0x81D960", Offset = "0x81CD60", VA = "0x1081D960", Slot = "25")]
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x0600109F RID: 4255 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000488")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x600109F")]
			[Address(RVA = "0x821700", Offset = "0x820B00", VA = "0x10821700", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x060010A0 RID: 4256 RVA: 0x00007E78 File Offset: 0x00006078
		[Token(Token = "0x17000489")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x60010A0")]
			[Address(RVA = "0x2AC120", Offset = "0x2AB520", VA = "0x102AC120", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x060010A1 RID: 4257 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700048A")]
		public override Type ValueType
		{
			[Token(Token = "0x60010A1")]
			[Address(RVA = "0x8217A0", Offset = "0x820BA0", VA = "0x108217A0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x060010A2 RID: 4258 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700048B")]
		internal override Type ListValueType
		{
			[Token(Token = "0x60010A2")]
			[Address(RVA = "0x821750", Offset = "0x820B50", VA = "0x10821750", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x060010A3 RID: 4259 RVA: 0x00007E90 File Offset: 0x00006090
		[Token(Token = "0x1700048C")]
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			[Token(Token = "0x60010A3")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "19")]
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x060010A4 RID: 4260 RVA: 0x00007EA8 File Offset: 0x000060A8
		[Token(Token = "0x1700048D")]
		internal override RestrictionFlags ValidRestrictionFlags
		{
			[Token(Token = "0x60010A4")]
			[Address(RVA = "0x820560", Offset = "0x81F960", VA = "0x10820560", Slot = "27")]
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x060010A5 RID: 4261 RVA: 0x00007EC0 File Offset: 0x000060C0
		[Token(Token = "0x60010A5")]
		[Address(RVA = "0x821400", Offset = "0x820800", VA = "0x10821400", Slot = "14")]
		internal override int Compare(object value1, object value2)
		{
			return 0;
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010A6")]
		[Address(RVA = "0x821470", Offset = "0x820870", VA = "0x10821470", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60010A7")]
		[Address(RVA = "0x821670", Offset = "0x820A70", VA = "0x10821670")]
		public Datatype_duration()
		{
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60010A8")]
		[Address(RVA = "0x8215F0", Offset = "0x8209F0", VA = "0x108215F0")]
		static Datatype_duration()
		{
		}

		// Token: 0x040008C8 RID: 2248
		[Token(Token = "0x40008C8")]
		private static readonly Type atomicValueType;

		// Token: 0x040008C9 RID: 2249
		[Token(Token = "0x40008C9")]
		private static readonly Type listValueType;
	}
}
