using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001E7 RID: 487
	[Token(Token = "0x20001E7")]
	internal sealed class SchemaAttDef : SchemaDeclBase, IDtdDefaultAttributeInfo, IDtdAttributeInfo
	{
		// Token: 0x0600128D RID: 4749 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600128D")]
		[Address(RVA = "0x1DD3D0", Offset = "0x1DC7D0", VA = "0x101DD3D0")]
		public SchemaAttDef(XmlQualifiedName name, string prefix)
		{
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600128E")]
		[Address(RVA = "0x1DD3F0", Offset = "0x1DC7F0", VA = "0x101DD3F0")]
		public SchemaAttDef(XmlQualifiedName name)
		{
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600128F")]
		[Address(RVA = "0x1DD3E0", Offset = "0x1DC7E0", VA = "0x101DD3E0")]
		private SchemaAttDef()
		{
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06001290 RID: 4752 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700051D")]
		string IDtdAttributeInfo.Prefix
		{
			[Token(Token = "0x6001290")]
			[Address(RVA = "0x1DD310", Offset = "0x1DC710", VA = "0x101DD310", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06001291 RID: 4753 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700051E")]
		string IDtdAttributeInfo.LocalName
		{
			[Token(Token = "0x6001291")]
			[Address(RVA = "0x1DD2F0", Offset = "0x1DC6F0", VA = "0x101DD2F0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06001292 RID: 4754 RVA: 0x00008A18 File Offset: 0x00006C18
		[Token(Token = "0x1700051F")]
		int IDtdAttributeInfo.LineNumber
		{
			[Token(Token = "0x6001292")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0", Slot = "10")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06001293 RID: 4755 RVA: 0x00008A30 File Offset: 0x00006C30
		[Token(Token = "0x17000520")]
		int IDtdAttributeInfo.LinePosition
		{
			[Token(Token = "0x6001293")]
			[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0", Slot = "11")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06001294 RID: 4756 RVA: 0x00008A48 File Offset: 0x00006C48
		[Token(Token = "0x17000521")]
		bool IDtdAttributeInfo.IsNonCDataType
		{
			[Token(Token = "0x6001294")]
			[Address(RVA = "0x1DD290", Offset = "0x1DC690", VA = "0x101DD290", Slot = "12")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06001295 RID: 4757 RVA: 0x00008A60 File Offset: 0x00006C60
		[Token(Token = "0x17000522")]
		bool IDtdAttributeInfo.IsDeclaredInExternal
		{
			[Token(Token = "0x6001295")]
			[Address(RVA = "0x1C96A0", Offset = "0x1C8AA0", VA = "0x101C96A0", Slot = "13")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06001296 RID: 4758 RVA: 0x00008A78 File Offset: 0x00006C78
		[Token(Token = "0x17000523")]
		bool IDtdAttributeInfo.IsXmlAttribute
		{
			[Token(Token = "0x6001296")]
			[Address(RVA = "0x1DD2C0", Offset = "0x1DC6C0", VA = "0x101DD2C0", Slot = "14")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06001297 RID: 4759 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000524")]
		string IDtdDefaultAttributeInfo.DefaultValueExpanded
		{
			[Token(Token = "0x6001297")]
			[Address(RVA = "0x1DD320", Offset = "0x1DC720", VA = "0x101DD320", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06001298 RID: 4760 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000525")]
		object IDtdDefaultAttributeInfo.DefaultValueTyped
		{
			[Token(Token = "0x6001298")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06001299 RID: 4761 RVA: 0x00008A90 File Offset: 0x00006C90
		[Token(Token = "0x17000526")]
		int IDtdDefaultAttributeInfo.ValueLineNumber
		{
			[Token(Token = "0x6001299")]
			[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360", Slot = "6")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x0600129A RID: 4762 RVA: 0x00008AA8 File Offset: 0x00006CA8
		[Token(Token = "0x17000527")]
		int IDtdDefaultAttributeInfo.ValueLinePosition
		{
			[Token(Token = "0x600129A")]
			[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370", Slot = "7")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x0600129B RID: 4763 RVA: 0x00008AC0 File Offset: 0x00006CC0
		// (set) Token: 0x0600129C RID: 4764 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000528")]
		internal int LinePosition
		{
			[Token(Token = "0x600129B")]
			[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600129C")]
			[Address(RVA = "0x1DBE50", Offset = "0x1DB250", VA = "0x101DBE50")]
			set
			{
			}
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x0600129D RID: 4765 RVA: 0x00008AD8 File Offset: 0x00006CD8
		// (set) Token: 0x0600129E RID: 4766 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000529")]
		internal int LineNumber
		{
			[Token(Token = "0x600129D")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600129E")]
			[Address(RVA = "0x1DBE70", Offset = "0x1DB270", VA = "0x101DBE70")]
			set
			{
			}
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x0600129F RID: 4767 RVA: 0x00008AF0 File Offset: 0x00006CF0
		// (set) Token: 0x060012A0 RID: 4768 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700052A")]
		internal int ValueLinePosition
		{
			[Token(Token = "0x600129F")]
			[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60012A0")]
			[Address(RVA = "0x1DD4D0", Offset = "0x1DC8D0", VA = "0x101DD4D0")]
			set
			{
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x060012A1 RID: 4769 RVA: 0x00008B08 File Offset: 0x00006D08
		// (set) Token: 0x060012A2 RID: 4770 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700052B")]
		internal int ValueLineNumber
		{
			[Token(Token = "0x60012A1")]
			[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60012A2")]
			[Address(RVA = "0x1DD4C0", Offset = "0x1DC8C0", VA = "0x101DD4C0")]
			set
			{
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x060012A3 RID: 4771 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060012A4 RID: 4772 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700052C")]
		internal string DefaultValueExpanded
		{
			[Token(Token = "0x60012A3")]
			[Address(RVA = "0x1DD320", Offset = "0x1DC720", VA = "0x101DD320")]
			get
			{
				return null;
			}
			[Token(Token = "0x60012A4")]
			[Address(RVA = "0x1DD470", Offset = "0x1DC870", VA = "0x101DD470")]
			set
			{
			}
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x060012A5 RID: 4773 RVA: 0x00008B20 File Offset: 0x00006D20
		// (set) Token: 0x060012A6 RID: 4774 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700052D")]
		internal XmlTokenizedType TokenizedType
		{
			[Token(Token = "0x60012A5")]
			[Address(RVA = "0x1DD440", Offset = "0x1DC840", VA = "0x101DD440")]
			get
			{
				return XmlTokenizedType.CDATA;
			}
			[Token(Token = "0x60012A6")]
			[Address(RVA = "0x1DD4A0", Offset = "0x1DC8A0", VA = "0x101DD4A0")]
			set
			{
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x060012A7 RID: 4775 RVA: 0x00008B38 File Offset: 0x00006D38
		// (set) Token: 0x060012A8 RID: 4776 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700052E")]
		internal SchemaAttDef.Reserve Reserved
		{
			[Token(Token = "0x60012A7")]
			[Address(RVA = "0x1DD420", Offset = "0x1DC820", VA = "0x101DD420")]
			get
			{
				return SchemaAttDef.Reserve.None;
			}
			[Token(Token = "0x60012A8")]
			[Address(RVA = "0x1DD480", Offset = "0x1DC880", VA = "0x101DD480")]
			set
			{
			}
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x060012A9 RID: 4777 RVA: 0x00008B50 File Offset: 0x00006D50
		[Token(Token = "0x1700052F")]
		internal bool DefaultValueChecked
		{
			[Token(Token = "0x60012A9")]
			[Address(RVA = "0x1DD410", Offset = "0x1DC810", VA = "0x101DD410")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x060012AA RID: 4778 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060012AB RID: 4779 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000530")]
		internal XmlSchemaAttribute SchemaAttribute
		{
			[Token(Token = "0x60012AA")]
			[Address(RVA = "0x1DD430", Offset = "0x1DC830", VA = "0x101DD430")]
			get
			{
				return null;
			}
			[Token(Token = "0x60012AB")]
			[Address(RVA = "0x1DD490", Offset = "0x1DC890", VA = "0x101DD490")]
			set
			{
			}
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012AC")]
		[Address(RVA = "0x1DD060", Offset = "0x1DC460", VA = "0x101DD060")]
		internal void CheckXmlSpace(IValidationEventHandling validationEventHandling)
		{
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012AD")]
		[Address(RVA = "0x1DD240", Offset = "0x1DC640", VA = "0x101DD240")]
		internal SchemaAttDef Clone()
		{
			return null;
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60012AE")]
		[Address(RVA = "0x1DD380", Offset = "0x1DC780", VA = "0x101DD380")]
		static SchemaAttDef()
		{
		}

		// Token: 0x04000968 RID: 2408
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000968")]
		private string defExpanded;

		// Token: 0x04000969 RID: 2409
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000969")]
		private int lineNum;

		// Token: 0x0400096A RID: 2410
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400096A")]
		private int linePos;

		// Token: 0x0400096B RID: 2411
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400096B")]
		private int valueLineNum;

		// Token: 0x0400096C RID: 2412
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400096C")]
		private int valueLinePos;

		// Token: 0x0400096D RID: 2413
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400096D")]
		private SchemaAttDef.Reserve reserved;

		// Token: 0x0400096E RID: 2414
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x400096E")]
		private bool defaultValueChecked;

		// Token: 0x0400096F RID: 2415
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x400096F")]
		private XmlSchemaAttribute schemaAttribute;

		// Token: 0x04000970 RID: 2416
		[Token(Token = "0x4000970")]
		public static readonly SchemaAttDef Empty;

		// Token: 0x020001E8 RID: 488
		[Token(Token = "0x20001E8")]
		internal enum Reserve
		{
			// Token: 0x04000972 RID: 2418
			[Token(Token = "0x4000972")]
			None,
			// Token: 0x04000973 RID: 2419
			[Token(Token = "0x4000973")]
			XmlSpace,
			// Token: 0x04000974 RID: 2420
			[Token(Token = "0x4000974")]
			XmlLang
		}
	}
}
