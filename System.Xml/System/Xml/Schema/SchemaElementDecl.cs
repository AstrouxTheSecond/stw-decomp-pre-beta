using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001EF RID: 495
	[Token(Token = "0x20001EF")]
	internal sealed class SchemaElementDecl : SchemaDeclBase, IDtdAttributeListInfo
	{
		// Token: 0x06001335 RID: 4917 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001335")]
		[Address(RVA = "0x39EA60", Offset = "0x39DE60", VA = "0x1039EA60")]
		internal SchemaElementDecl()
		{
		}

		// Token: 0x06001336 RID: 4918 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001336")]
		[Address(RVA = "0x39E8D0", Offset = "0x39DCD0", VA = "0x1039E8D0")]
		internal SchemaElementDecl(XmlSchemaDatatype dtype)
		{
		}

		// Token: 0x06001337 RID: 4919 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001337")]
		[Address(RVA = "0x39E970", Offset = "0x39DD70", VA = "0x1039E970")]
		internal SchemaElementDecl(XmlQualifiedName name, string prefix)
		{
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001338")]
		[Address(RVA = "0x39E6E0", Offset = "0x39DAE0", VA = "0x1039E6E0")]
		internal static SchemaElementDecl CreateAnyTypeElementDecl()
		{
			return null;
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06001339 RID: 4921 RVA: 0x00008D90 File Offset: 0x00006F90
		[Token(Token = "0x1700053D")]
		bool IDtdAttributeListInfo.HasNonCDataAttributes
		{
			[Token(Token = "0x6001339")]
			[Address(RVA = "0x3008F0", Offset = "0x2FFCF0", VA = "0x103008F0", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600133A RID: 4922 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600133A")]
		[Address(RVA = "0x39E800", Offset = "0x39DC00", VA = "0x1039E800", Slot = "5")]
		IDtdAttributeInfo IDtdAttributeListInfo.LookupAttribute(string prefix, string localName)
		{
			return null;
		}

		// Token: 0x0600133B RID: 4923 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600133B")]
		[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0", Slot = "6")]
		IEnumerable<IDtdDefaultAttributeInfo> IDtdAttributeListInfo.LookupDefaultAttributes()
		{
			return null;
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x0600133C RID: 4924 RVA: 0x00008DA8 File Offset: 0x00006FA8
		// (set) Token: 0x0600133D RID: 4925 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700053E")]
		internal bool IsIdDeclared
		{
			[Token(Token = "0x600133C")]
			[Address(RVA = "0x39EAF0", Offset = "0x39DEF0", VA = "0x1039EAF0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600133D")]
			[Address(RVA = "0x39EB30", Offset = "0x39DF30", VA = "0x1039EB30")]
			set
			{
			}
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x0600133E RID: 4926 RVA: 0x00008DC0 File Offset: 0x00006FC0
		// (set) Token: 0x0600133F RID: 4927 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700053F")]
		internal bool HasNonCDataAttribute
		{
			[Token(Token = "0x600133E")]
			[Address(RVA = "0x3008F0", Offset = "0x2FFCF0", VA = "0x103008F0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600133F")]
			[Address(RVA = "0x39EB10", Offset = "0x39DF10", VA = "0x1039EB10")]
			set
			{
			}
		}

		// Token: 0x06001340 RID: 4928 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001340")]
		[Address(RVA = "0x39E690", Offset = "0x39DA90", VA = "0x1039E690")]
		internal SchemaElementDecl Clone()
		{
			return null;
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06001341 RID: 4929 RVA: 0x00008DD8 File Offset: 0x00006FD8
		// (set) Token: 0x06001342 RID: 4930 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000540")]
		internal bool IsAbstract
		{
			[Token(Token = "0x6001341")]
			[Address(RVA = "0x39EAE0", Offset = "0x39DEE0", VA = "0x1039EAE0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6001342")]
			[Address(RVA = "0x39EB20", Offset = "0x39DF20", VA = "0x1039EB20")]
			set
			{
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06001343 RID: 4931 RVA: 0x00008DF0 File Offset: 0x00006FF0
		// (set) Token: 0x06001344 RID: 4932 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000541")]
		internal bool IsNillable
		{
			[Token(Token = "0x6001343")]
			[Address(RVA = "0x390230", Offset = "0x38F630", VA = "0x10390230")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6001344")]
			[Address(RVA = "0x390430", Offset = "0x38F830", VA = "0x10390430")]
			set
			{
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06001345 RID: 4933 RVA: 0x00008E08 File Offset: 0x00007008
		// (set) Token: 0x06001346 RID: 4934 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000542")]
		internal XmlSchemaDerivationMethod Block
		{
			[Token(Token = "0x6001345")]
			[Address(RVA = "0x1DD430", Offset = "0x1DC830", VA = "0x101DD430")]
			get
			{
				return XmlSchemaDerivationMethod.Empty;
			}
			[Token(Token = "0x6001346")]
			[Address(RVA = "0x1DD490", Offset = "0x1DC890", VA = "0x101DD490")]
			set
			{
			}
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06001347 RID: 4935 RVA: 0x00008E20 File Offset: 0x00007020
		// (set) Token: 0x06001348 RID: 4936 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000543")]
		internal bool IsNotationDeclared
		{
			[Token(Token = "0x6001347")]
			[Address(RVA = "0x39EB00", Offset = "0x39DF00", VA = "0x1039EB00")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6001348")]
			[Address(RVA = "0x39EB40", Offset = "0x39DF40", VA = "0x1039EB40")]
			set
			{
			}
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06001349 RID: 4937 RVA: 0x00008E38 File Offset: 0x00007038
		[Token(Token = "0x17000544")]
		internal bool HasDefaultAttribute
		{
			[Token(Token = "0x6001349")]
			[Address(RVA = "0x39EAD0", Offset = "0x39DED0", VA = "0x1039EAD0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x0600134A RID: 4938 RVA: 0x00008E50 File Offset: 0x00007050
		[Token(Token = "0x17000545")]
		internal bool HasRequiredAttribute
		{
			[Token(Token = "0x600134A")]
			[Address(RVA = "0x301A20", Offset = "0x300E20", VA = "0x10301A20")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x0600134B RID: 4939 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600134C RID: 4940 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000546")]
		internal ContentValidator ContentValidator
		{
			[Token(Token = "0x600134B")]
			[Address(RVA = "0x1DD420", Offset = "0x1DC820", VA = "0x101DD420")]
			get
			{
				return null;
			}
			[Token(Token = "0x600134C")]
			[Address(RVA = "0x1DD480", Offset = "0x1DC880", VA = "0x101DD480")]
			set
			{
			}
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x0600134D RID: 4941 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600134E RID: 4942 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000547")]
		internal XmlSchemaAnyAttribute AnyAttribute
		{
			[Token(Token = "0x600134D")]
			[Address(RVA = "0x2A2E40", Offset = "0x2A2240", VA = "0x102A2E40")]
			get
			{
				return null;
			}
			[Token(Token = "0x600134E")]
			[Address(RVA = "0x1DBE60", Offset = "0x1DB260", VA = "0x101DBE60")]
			set
			{
			}
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x0600134F RID: 4943 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001350 RID: 4944 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000548")]
		internal CompiledIdentityConstraint[] Constraints
		{
			[Token(Token = "0x600134F")]
			[Address(RVA = "0x2A2E60", Offset = "0x2A2260", VA = "0x102A2E60")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001350")]
			[Address(RVA = "0x285090", Offset = "0x284490", VA = "0x10285090")]
			set
			{
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06001351 RID: 4945 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001352 RID: 4946 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000549")]
		internal XmlSchemaElement SchemaElement
		{
			[Token(Token = "0x6001351")]
			[Address(RVA = "0x2A2E50", Offset = "0x2A2250", VA = "0x102A2E50")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001352")]
			[Address(RVA = "0x1DBE80", Offset = "0x1DB280", VA = "0x101DBE80")]
			set
			{
			}
		}

		// Token: 0x06001353 RID: 4947 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001353")]
		[Address(RVA = "0x39E3D0", Offset = "0x39D7D0", VA = "0x1039E3D0")]
		internal void AddAttDef(SchemaAttDef attdef)
		{
		}

		// Token: 0x06001354 RID: 4948 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001354")]
		[Address(RVA = "0x39E7A0", Offset = "0x39DBA0", VA = "0x1039E7A0")]
		internal SchemaAttDef GetAttDef(XmlQualifiedName qname)
		{
			return null;
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06001355 RID: 4949 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700054A")]
		internal IList<IDtdDefaultAttributeInfo> DefaultAttDefs
		{
			[Token(Token = "0x6001355")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06001356 RID: 4950 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700054B")]
		internal Dictionary<XmlQualifiedName, SchemaAttDef> AttDefs
		{
			[Token(Token = "0x6001356")]
			[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06001357 RID: 4951 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700054C")]
		internal Dictionary<XmlQualifiedName, XmlQualifiedName> ProhibitedAttributes
		{
			[Token(Token = "0x6001357")]
			[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001358 RID: 4952 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001358")]
		[Address(RVA = "0x39E480", Offset = "0x39D880", VA = "0x1039E480")]
		internal void CheckAttributes(Hashtable presence, bool standalone)
		{
		}

		// Token: 0x06001359 RID: 4953 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001359")]
		[Address(RVA = "0x39E880", Offset = "0x39DC80", VA = "0x1039E880")]
		static SchemaElementDecl()
		{
		}

		// Token: 0x04000999 RID: 2457
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000999")]
		private Dictionary<XmlQualifiedName, SchemaAttDef> attdefs;

		// Token: 0x0400099A RID: 2458
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400099A")]
		private List<IDtdDefaultAttributeInfo> defaultAttdefs;

		// Token: 0x0400099B RID: 2459
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400099B")]
		private bool isIdDeclared;

		// Token: 0x0400099C RID: 2460
		[FieldOffset(Offset = "0x49")]
		[Token(Token = "0x400099C")]
		private bool hasNonCDataAttribute;

		// Token: 0x0400099D RID: 2461
		[FieldOffset(Offset = "0x4A")]
		[Token(Token = "0x400099D")]
		private bool isAbstract;

		// Token: 0x0400099E RID: 2462
		[FieldOffset(Offset = "0x4B")]
		[Token(Token = "0x400099E")]
		private bool isNillable;

		// Token: 0x0400099F RID: 2463
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400099F")]
		private bool hasRequiredAttribute;

		// Token: 0x040009A0 RID: 2464
		[FieldOffset(Offset = "0x4D")]
		[Token(Token = "0x40009A0")]
		private bool isNotationDeclared;

		// Token: 0x040009A1 RID: 2465
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40009A1")]
		private Dictionary<XmlQualifiedName, XmlQualifiedName> prohibitedAttributes;

		// Token: 0x040009A2 RID: 2466
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40009A2")]
		private ContentValidator contentValidator;

		// Token: 0x040009A3 RID: 2467
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40009A3")]
		private XmlSchemaAnyAttribute anyAttribute;

		// Token: 0x040009A4 RID: 2468
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40009A4")]
		private XmlSchemaDerivationMethod block;

		// Token: 0x040009A5 RID: 2469
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40009A5")]
		private CompiledIdentityConstraint[] constraints;

		// Token: 0x040009A6 RID: 2470
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40009A6")]
		private XmlSchemaElement schemaElement;

		// Token: 0x040009A7 RID: 2471
		[Token(Token = "0x40009A7")]
		internal static readonly SchemaElementDecl Empty;
	}
}
