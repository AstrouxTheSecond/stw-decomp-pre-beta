using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Contains a mapping of one type to another.</summary>
	// Token: 0x02000158 RID: 344
	[Token(Token = "0x2000158")]
	public class XmlTypeMapping : XmlMapping
	{
		// Token: 0x06000EA1 RID: 3745 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EA1")]
		[Address(RVA = "0x393FD0", Offset = "0x3933D0", VA = "0x10393FD0")]
		internal XmlTypeMapping(string elementName, string ns, TypeData typeData, string xmlType, string xmlTypeNamespace)
		{
		}

		/// <summary>The fully qualified type name that includes the namespace (or namespaces) and type.</summary>
		/// <returns>The fully qualified type name.</returns>
		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000EA2 RID: 3746 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003D4")]
		public string TypeFullName
		{
			[Token(Token = "0x6000EA2")]
			[Address(RVA = "0x394070", Offset = "0x393470", VA = "0x10394070")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000EA3 RID: 3747 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003D5")]
		internal TypeData TypeData
		{
			[Token(Token = "0x6000EA3")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000EA4 RID: 3748 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000EA5 RID: 3749 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170003D6")]
		internal string XmlType
		{
			[Token(Token = "0x6000EA4")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000EA5")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			set
			{
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000EA6 RID: 3750 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000EA7 RID: 3751 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170003D7")]
		internal string XmlTypeNamespace
		{
			[Token(Token = "0x6000EA6")]
			[Address(RVA = "0x394090", Offset = "0x393490", VA = "0x10394090")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000EA7")]
			[Address(RVA = "0x2C1E10", Offset = "0x2C1210", VA = "0x102C1E10")]
			set
			{
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000EA8 RID: 3752 RVA: 0x000070E0 File Offset: 0x000052E0
		[Token(Token = "0x170003D8")]
		internal bool HasXmlTypeNamespace
		{
			[Token(Token = "0x6000EA8")]
			[Address(RVA = "0x394040", Offset = "0x393440", VA = "0x10394040")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000EA9 RID: 3753 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003D9")]
		internal ArrayList DerivedTypes
		{
			[Token(Token = "0x6000EA9")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000EAA RID: 3754 RVA: 0x000070F8 File Offset: 0x000052F8
		[Token(Token = "0x170003DA")]
		internal bool MultiReferenceType
		{
			[Token(Token = "0x6000EAA")]
			[Address(RVA = "0x2B0DF0", Offset = "0x2B01F0", VA = "0x102B0DF0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000EAB RID: 3755 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000EAC RID: 3756 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170003DB")]
		internal XmlTypeMapping BaseMap
		{
			[Token(Token = "0x6000EAB")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000EAC")]
			[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
			set
			{
			}
		}

		// Token: 0x170003DC RID: 988
		// (set) Token: 0x06000EAD RID: 3757 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170003DC")]
		internal bool IncludeInSchema
		{
			[Token(Token = "0x6000EAD")]
			[Address(RVA = "0x3940D0", Offset = "0x3934D0", VA = "0x103940D0")]
			set
			{
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000EAE RID: 3758 RVA: 0x00007110 File Offset: 0x00005310
		// (set) Token: 0x06000EAF RID: 3759 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170003DD")]
		internal bool IsNullable
		{
			[Token(Token = "0x6000EAE")]
			[Address(RVA = "0x394060", Offset = "0x393460", VA = "0x10394060")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000EAF")]
			[Address(RVA = "0x3940F0", Offset = "0x3934F0", VA = "0x103940F0")]
			set
			{
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000EB0 RID: 3760 RVA: 0x00007128 File Offset: 0x00005328
		// (set) Token: 0x06000EB1 RID: 3761 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170003DE")]
		internal bool IsAny
		{
			[Token(Token = "0x6000EB0")]
			[Address(RVA = "0x394050", Offset = "0x393450", VA = "0x10394050")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000EB1")]
			[Address(RVA = "0x3940E0", Offset = "0x3934E0", VA = "0x103940E0")]
			set
			{
			}
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EB2")]
		[Address(RVA = "0x393E00", Offset = "0x393200", VA = "0x10393E00")]
		internal XmlTypeMapping GetRealTypeMap(Type objectType)
		{
			return null;
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EB3")]
		[Address(RVA = "0x393B90", Offset = "0x392F90", VA = "0x10393B90")]
		internal XmlTypeMapping GetRealElementMap(string name, string ens)
		{
			return null;
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EB4")]
		[Address(RVA = "0x393F60", Offset = "0x393360", VA = "0x10393F60")]
		internal void UpdateRoot(XmlQualifiedName qname)
		{
		}

		// Token: 0x0400077F RID: 1919
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400077F")]
		private string xmlType;

		// Token: 0x04000780 RID: 1920
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000780")]
		private string xmlTypeNamespace;

		// Token: 0x04000781 RID: 1921
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000781")]
		private TypeData type;

		// Token: 0x04000782 RID: 1922
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000782")]
		private XmlTypeMapping baseMap;

		// Token: 0x04000783 RID: 1923
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000783")]
		private bool multiReferenceType;

		// Token: 0x04000784 RID: 1924
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000784")]
		private bool includeInSchema;

		// Token: 0x04000785 RID: 1925
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000785")]
		private bool isNullable;

		// Token: 0x04000786 RID: 1926
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000786")]
		private bool isAny;

		// Token: 0x04000787 RID: 1927
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000787")]
		private ArrayList _derivedTypes;
	}
}
