using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001F2 RID: 498
	[Token(Token = "0x20001F2")]
	internal class SchemaInfo : IDtdInfo
	{
		// Token: 0x0600137F RID: 4991 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600137F")]
		[Address(RVA = "0x39FE10", Offset = "0x39F210", VA = "0x1039FE10")]
		internal SchemaInfo()
		{
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06001380 RID: 4992 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001381 RID: 4993 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000565")]
		public XmlQualifiedName DocTypeName
		{
			[Token(Token = "0x6001380")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001381")]
			[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
			set
			{
			}
		}

		// Token: 0x17000566 RID: 1382
		// (set) Token: 0x06001382 RID: 4994 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000566")]
		internal string InternalDtdSubset
		{
			[Token(Token = "0x6001382")]
			[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
			set
			{
			}
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06001383 RID: 4995 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000567")]
		internal Dictionary<XmlQualifiedName, SchemaElementDecl> ElementDecls
		{
			[Token(Token = "0x6001383")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06001384 RID: 4996 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000568")]
		internal Dictionary<XmlQualifiedName, SchemaElementDecl> UndeclaredElementDecls
		{
			[Token(Token = "0x6001384")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06001385 RID: 4997 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000569")]
		internal Dictionary<XmlQualifiedName, SchemaEntity> GeneralEntities
		{
			[Token(Token = "0x6001385")]
			[Address(RVA = "0x39FF20", Offset = "0x39F320", VA = "0x1039FF20")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06001386 RID: 4998 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700056A")]
		internal Dictionary<XmlQualifiedName, SchemaEntity> ParameterEntities
		{
			[Token(Token = "0x6001386")]
			[Address(RVA = "0x39FFE0", Offset = "0x39F3E0", VA = "0x1039FFE0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06001387 RID: 4999 RVA: 0x00008F88 File Offset: 0x00007188
		// (set) Token: 0x06001388 RID: 5000 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700056B")]
		internal SchemaType SchemaType
		{
			[Token(Token = "0x6001387")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return SchemaType.None;
			}
			[Token(Token = "0x6001388")]
			[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
			set
			{
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06001389 RID: 5001 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700056C")]
		internal Dictionary<string, bool> TargetNamespaces
		{
			[Token(Token = "0x6001389")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x0600138A RID: 5002 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700056D")]
		internal Dictionary<XmlQualifiedName, SchemaElementDecl> ElementDeclsByType
		{
			[Token(Token = "0x600138A")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x0600138B RID: 5003 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700056E")]
		internal Dictionary<XmlQualifiedName, SchemaAttDef> AttributeDecls
		{
			[Token(Token = "0x600138B")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x0600138C RID: 5004 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700056F")]
		internal Dictionary<string, SchemaNotation> Notations
		{
			[Token(Token = "0x600138C")]
			[Address(RVA = "0x39FF80", Offset = "0x39F380", VA = "0x1039FF80")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x0600138D RID: 5005 RVA: 0x00008FA0 File Offset: 0x000071A0
		// (set) Token: 0x0600138E RID: 5006 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000570")]
		internal int ErrorCount
		{
			[Token(Token = "0x600138D")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600138E")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
			set
			{
			}
		}

		// Token: 0x0600138F RID: 5007 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600138F")]
		[Address(RVA = "0x39FB50", Offset = "0x39EF50", VA = "0x1039FB50")]
		internal SchemaElementDecl GetElementDecl(XmlQualifiedName qname)
		{
			return null;
		}

		// Token: 0x06001390 RID: 5008 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001390")]
		[Address(RVA = "0x39FC20", Offset = "0x39F020", VA = "0x1039FC20")]
		internal SchemaElementDecl GetTypeDecl(XmlQualifiedName qname)
		{
			return null;
		}

		// Token: 0x06001391 RID: 5009 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001391")]
		[Address(RVA = "0x39FBB0", Offset = "0x39EFB0", VA = "0x1039FBB0")]
		internal XmlSchemaElement GetElement(XmlQualifiedName qname)
		{
			return null;
		}

		// Token: 0x06001392 RID: 5010 RVA: 0x00008FB8 File Offset: 0x000071B8
		[Token(Token = "0x6001392")]
		[Address(RVA = "0x39FC80", Offset = "0x39F080", VA = "0x1039FC80")]
		internal bool HasSchema(string ns)
		{
			return default(bool);
		}

		// Token: 0x06001393 RID: 5011 RVA: 0x00008FD0 File Offset: 0x000071D0
		[Token(Token = "0x6001393")]
		[Address(RVA = "0x39F550", Offset = "0x39E950", VA = "0x1039F550")]
		internal bool Contains(string ns)
		{
			return default(bool);
		}

		// Token: 0x06001394 RID: 5012 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001394")]
		[Address(RVA = "0x39F730", Offset = "0x39EB30", VA = "0x1039F730")]
		internal SchemaAttDef GetAttributeXdr(SchemaElementDecl ed, XmlQualifiedName qname)
		{
			return null;
		}

		// Token: 0x06001395 RID: 5013 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001395")]
		[Address(RVA = "0x39F920", Offset = "0x39ED20", VA = "0x1039F920")]
		internal SchemaAttDef GetAttributeXsd(SchemaElementDecl ed, XmlQualifiedName qname, XmlSchemaObject partialValidationType, out AttributeMatchState attributeMatchState)
		{
			return null;
		}

		// Token: 0x06001396 RID: 5014 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001396")]
		[Address(RVA = "0x39F830", Offset = "0x39EC30", VA = "0x1039F830")]
		internal SchemaAttDef GetAttributeXsd(SchemaElementDecl ed, XmlQualifiedName qname, ref bool skip)
		{
			return null;
		}

		// Token: 0x06001397 RID: 5015 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001397")]
		[Address(RVA = "0x39ED90", Offset = "0x39E190", VA = "0x1039ED90")]
		internal void Add(SchemaInfo sinfo, ValidationEventHandler eventhandler)
		{
		}

		// Token: 0x06001398 RID: 5016 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001398")]
		[Address(RVA = "0x39F5A0", Offset = "0x39E9A0", VA = "0x1039F5A0")]
		internal void Finish()
		{
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06001399 RID: 5017 RVA: 0x00008FE8 File Offset: 0x000071E8
		[Token(Token = "0x17000571")]
		bool IDtdInfo.HasDefaultAttributes
		{
			[Token(Token = "0x6001399")]
			[Address(RVA = "0x39FE00", Offset = "0x39F200", VA = "0x1039FE00", Slot = "6")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x0600139A RID: 5018 RVA: 0x00009000 File Offset: 0x00007200
		[Token(Token = "0x17000572")]
		bool IDtdInfo.HasNonCDataAttributes
		{
			[Token(Token = "0x600139A")]
			[Address(RVA = "0x1F1EE0", Offset = "0x1F12E0", VA = "0x101F1EE0", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600139B RID: 5019 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600139B")]
		[Address(RVA = "0x39FCD0", Offset = "0x39F0D0", VA = "0x1039FCD0", Slot = "8")]
		IDtdAttributeListInfo IDtdInfo.LookupAttributeList(string prefix, string localName)
		{
			return null;
		}

		// Token: 0x0600139C RID: 5020 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600139C")]
		[Address(RVA = "0x39FD70", Offset = "0x39F170", VA = "0x1039FD70", Slot = "9")]
		IDtdEntityInfo IDtdInfo.LookupEntity(string name)
		{
			return null;
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x0600139D RID: 5021 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000573")]
		XmlQualifiedName IDtdInfo.Name
		{
			[Token(Token = "0x600139D")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x0600139E RID: 5022 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000574")]
		string IDtdInfo.InternalDtdSubset
		{
			[Token(Token = "0x600139E")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x040009C0 RID: 2496
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009C0")]
		private Dictionary<XmlQualifiedName, SchemaElementDecl> elementDecls;

		// Token: 0x040009C1 RID: 2497
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40009C1")]
		private Dictionary<XmlQualifiedName, SchemaElementDecl> undeclaredElementDecls;

		// Token: 0x040009C2 RID: 2498
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40009C2")]
		private Dictionary<XmlQualifiedName, SchemaEntity> generalEntities;

		// Token: 0x040009C3 RID: 2499
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40009C3")]
		private Dictionary<XmlQualifiedName, SchemaEntity> parameterEntities;

		// Token: 0x040009C4 RID: 2500
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40009C4")]
		private XmlQualifiedName docTypeName;

		// Token: 0x040009C5 RID: 2501
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40009C5")]
		private string internalDtdSubset;

		// Token: 0x040009C6 RID: 2502
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40009C6")]
		private bool hasNonCDataAttributes;

		// Token: 0x040009C7 RID: 2503
		[FieldOffset(Offset = "0x21")]
		[Token(Token = "0x40009C7")]
		private bool hasDefaultAttributes;

		// Token: 0x040009C8 RID: 2504
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40009C8")]
		private Dictionary<string, bool> targetNamespaces;

		// Token: 0x040009C9 RID: 2505
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40009C9")]
		private Dictionary<XmlQualifiedName, SchemaAttDef> attributeDecls;

		// Token: 0x040009CA RID: 2506
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40009CA")]
		private int errorCount;

		// Token: 0x040009CB RID: 2507
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40009CB")]
		private SchemaType schemaType;

		// Token: 0x040009CC RID: 2508
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40009CC")]
		private Dictionary<XmlQualifiedName, SchemaElementDecl> elementDeclsByType;

		// Token: 0x040009CD RID: 2509
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40009CD")]
		private Dictionary<string, SchemaNotation> notations;
	}
}
