using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000194 RID: 404
	[Token(Token = "0x2000194")]
	internal class Datatype_string : Datatype_anySimpleType
	{
		// Token: 0x0600106A RID: 4202 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600106A")]
		[Address(RVA = "0x823960", Offset = "0x822D60", VA = "0x10823960", Slot = "25")]
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x0600106B RID: 4203 RVA: 0x00007C98 File Offset: 0x00005E98
		[Token(Token = "0x1700046B")]
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			[Token(Token = "0x600106B")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "19")]
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x0600106C RID: 4204 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700046C")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x600106C")]
			[Address(RVA = "0x823AE0", Offset = "0x822EE0", VA = "0x10823AE0", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x0600106D RID: 4205 RVA: 0x00007CB0 File Offset: 0x00005EB0
		[Token(Token = "0x1700046D")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x600106D")]
			[Address(RVA = "0x1EFD10", Offset = "0x1EF110", VA = "0x101EFD10", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x0600106E RID: 4206 RVA: 0x00007CC8 File Offset: 0x00005EC8
		[Token(Token = "0x1700046E")]
		public override XmlTokenizedType TokenizedType
		{
			[Token(Token = "0x600106E")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "5")]
			get
			{
				return XmlTokenizedType.CDATA;
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x0600106F RID: 4207 RVA: 0x00007CE0 File Offset: 0x00005EE0
		[Token(Token = "0x1700046F")]
		internal override RestrictionFlags ValidRestrictionFlags
		{
			[Token(Token = "0x600106F")]
			[Address(RVA = "0x81D840", Offset = "0x81CC40", VA = "0x1081D840", Slot = "27")]
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x06001070 RID: 4208 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001070")]
		[Address(RVA = "0x823980", Offset = "0x822D80", VA = "0x10823980", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001071")]
		[Address(RVA = "0x823A50", Offset = "0x822E50", VA = "0x10823A50")]
		public Datatype_string()
		{
		}
	}
}
