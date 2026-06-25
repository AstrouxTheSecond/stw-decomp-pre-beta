using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Schema;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x0200008A RID: 138
	[Token(Token = "0x200008A")]
	internal sealed class XSDSchema : XMLSchema
	{
		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000730 RID: 1840 RVA: 0x00004694 File Offset: 0x00002894
		// (set) Token: 0x06000731 RID: 1841 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x1700010F")]
		internal bool FromInference
		{
			[Token(Token = "0x6000730")]
			[Address(RVA = "0x1F1EF0", Offset = "0x1F12F0", VA = "0x101F1EF0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000731")]
			[Address(RVA = "0x267AD0", Offset = "0x266ED0", VA = "0x10267AD0")]
			set
			{
			}
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000732")]
		[Address(RVA = "0x259870", Offset = "0x258C70", VA = "0x10259870")]
		private void CollectElementsAnnotations(XmlSchema schema)
		{
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000733")]
		[Address(RVA = "0x2591A0", Offset = "0x2585A0", VA = "0x102591A0")]
		private void CollectElementsAnnotations(XmlSchema schema, ArrayList schemaList)
		{
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000734")]
		[Address(RVA = "0x265D30", Offset = "0x265130", VA = "0x10265D30")]
		internal static string QualifiedName(string name)
		{
			return null;
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000735")]
		[Address(RVA = "0x2661F0", Offset = "0x2655F0", VA = "0x102661F0")]
		internal static void SetProperties(object instance, XmlAttribute[] attrs)
		{
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000736")]
		[Address(RVA = "0x265F60", Offset = "0x265360", VA = "0x10265F60")]
		private static void SetExtProperties(object instance, XmlAttribute[] attrs)
		{
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000737")]
		[Address(RVA = "0x25BFD0", Offset = "0x25B3D0", VA = "0x1025BFD0")]
		private void HandleColumnExpression(object instance, XmlAttribute[] attrs)
		{
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000738")]
		[Address(RVA = "0x25A5A0", Offset = "0x2599A0", VA = "0x1025A5A0")]
		internal static string GetMsdataAttribute(XmlSchemaAnnotated node, string ln)
		{
			return null;
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000739")]
		[Address(RVA = "0x265D90", Offset = "0x265190", VA = "0x10265D90")]
		private static void SetExtProperties(object instance, XmlAttributeCollection attrs)
		{
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600073A")]
		[Address(RVA = "0x25F9F0", Offset = "0x25EDF0", VA = "0x1025F9F0")]
		internal void HandleRefTableProperties(ArrayList RefTables, XmlSchemaElement element)
		{
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600073B")]
		[Address(RVA = "0x25FAD0", Offset = "0x25EED0", VA = "0x1025FAD0")]
		internal void HandleRelation(XmlElement node, bool fNested)
		{
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x000046AC File Offset: 0x000028AC
		[Token(Token = "0x600073C")]
		[Address(RVA = "0x261350", Offset = "0x260750", VA = "0x10261350")]
		private bool HasAttributes(XmlSchemaObjectCollection attributes)
		{
			return default(bool);
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x000046C4 File Offset: 0x000028C4
		[Token(Token = "0x600073D")]
		[Address(RVA = "0x263C50", Offset = "0x263050", VA = "0x10263C50")]
		private bool IsDatasetParticle(XmlSchemaParticle pt)
		{
			return default(bool);
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x000046DC File Offset: 0x000028DC
		[Token(Token = "0x600073E")]
		[Address(RVA = "0x2598E0", Offset = "0x258CE0", VA = "0x102598E0")]
		private int DatasetElementCount(XmlSchemaObjectCollection elements)
		{
			return 0;
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600073F")]
		[Address(RVA = "0x259A50", Offset = "0x258E50", VA = "0x10259A50")]
		private XmlSchemaElement FindDatasetElement(XmlSchemaObjectCollection elements)
		{
			return null;
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000740")]
		[Address(RVA = "0x265AB0", Offset = "0x264EB0", VA = "0x10265AB0")]
		public void LoadSchema(XmlSchemaSet schemaSet, DataTable dt)
		{
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000741")]
		[Address(RVA = "0x264400", Offset = "0x263800", VA = "0x10264400")]
		public void LoadSchema(XmlSchemaSet schemaSet, DataSet ds)
		{
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000742")]
		[Address(RVA = "0x2601A0", Offset = "0x25F5A0", VA = "0x102601A0")]
		private void HandleRelations(XmlSchemaAnnotation ann, bool fNested)
		{
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000743")]
		[Address(RVA = "0x25A8E0", Offset = "0x259CE0", VA = "0x1025A8E0")]
		internal XmlSchemaObjectCollection GetParticleItems(XmlSchemaParticle pt)
		{
			return null;
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000744")]
		[Address(RVA = "0x25EED0", Offset = "0x25E2D0", VA = "0x1025EED0")]
		internal void HandleParticle(XmlSchemaParticle pt, DataTable table, ArrayList tableChildren, bool isBase)
		{
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000745")]
		[Address(RVA = "0x25BDE0", Offset = "0x25B1E0", VA = "0x1025BDE0")]
		internal void HandleAttributes(XmlSchemaObjectCollection attributes, DataTable table, bool isBase)
		{
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000746")]
		[Address(RVA = "0x25BB10", Offset = "0x25AF10", VA = "0x1025BB10")]
		private void HandleAttributeGroup(XmlSchemaAttributeGroup attributeGroup, DataTable table, bool isBase)
		{
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000747")]
		[Address(RVA = "0x25C140", Offset = "0x25B540", VA = "0x1025C140")]
		internal void HandleComplexType(XmlSchemaComplexType ct, DataTable table, ArrayList tableChildren, bool isNillable)
		{
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000748")]
		[Address(RVA = "0x25AA70", Offset = "0x259E70", VA = "0x1025AA70")]
		internal XmlSchemaParticle GetParticle(XmlSchemaComplexType ct)
		{
			return null;
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000749")]
		[Address(RVA = "0x259EA0", Offset = "0x2592A0", VA = "0x10259EA0")]
		internal DataColumn FindField(DataTable table, string field)
		{
			return null;
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600074A")]
		[Address(RVA = "0x258FB0", Offset = "0x2583B0", VA = "0x10258FB0")]
		internal DataColumn[] BuildKey(XmlSchemaIdentityConstraint keyNode, DataTable table)
		{
			return null;
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x000046F4 File Offset: 0x000028F4
		[Token(Token = "0x600074B")]
		[Address(RVA = "0x25A3E0", Offset = "0x2597E0", VA = "0x1025A3E0")]
		internal bool GetBooleanAttribute(XmlSchemaAnnotated element, string attrName, bool defVal)
		{
			return default(bool);
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600074C")]
		[Address(RVA = "0x25ADE0", Offset = "0x25A1E0", VA = "0x1025ADE0")]
		internal string GetStringAttribute(XmlSchemaAnnotated element, string attrName, string defVal)
		{
			return null;
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x0000470C File Offset: 0x0000290C
		[Token(Token = "0x600074D")]
		[Address(RVA = "0x2665A0", Offset = "0x2659A0", VA = "0x102665A0")]
		internal static AcceptRejectRule TranslateAcceptRejectRule(string strRule)
		{
			return AcceptRejectRule.None;
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00004724 File Offset: 0x00002924
		[Token(Token = "0x600074E")]
		[Address(RVA = "0x266600", Offset = "0x265A00", VA = "0x10266600")]
		internal static Rule TranslateRule(string strRule)
		{
			return Rule.None;
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600074F")]
		[Address(RVA = "0x25E760", Offset = "0x25DB60", VA = "0x1025E760")]
		internal void HandleKeyref(XmlSchemaKeyref keyref)
		{
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000750")]
		[Address(RVA = "0x25C770", Offset = "0x25BB70", VA = "0x1025C770")]
		internal void HandleConstraint(XmlSchemaIdentityConstraint keyNode)
		{
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000751")]
		[Address(RVA = "0x261510", Offset = "0x260910", VA = "0x10261510")]
		internal DataTable InstantiateSimpleTable(XmlSchemaElement node)
		{
			return null;
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000752")]
		[Address(RVA = "0x25A4C0", Offset = "0x2598C0", VA = "0x1025A4C0")]
		internal string GetInstanceName(XmlSchemaAnnotated node)
		{
			return null;
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000753")]
		[Address(RVA = "0x262200", Offset = "0x261600", VA = "0x10262200")]
		internal DataTable InstantiateTable(XmlSchemaElement node, XmlSchemaComplexType typeNode, bool isRef)
		{
			return null;
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000754")]
		[Address(RVA = "0x2666A0", Offset = "0x265AA0", VA = "0x102666A0")]
		public static Type XsdtoClr(string xsdTypeName)
		{
			return null;
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000755")]
		[Address(RVA = "0x25A020", Offset = "0x259420", VA = "0x1025A020")]
		private static XSDSchema.NameType FindNameType(string name)
		{
			return null;
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000756")]
		[Address(RVA = "0x265AE0", Offset = "0x264EE0", VA = "0x10265AE0")]
		private Type ParseDataType(string dt)
		{
			return null;
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x0000473C File Offset: 0x0000293C
		[Token(Token = "0x6000757")]
		[Address(RVA = "0x2643A0", Offset = "0x2637A0", VA = "0x102643A0")]
		internal static bool IsXsdType(string name)
		{
			return default(bool);
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000758")]
		[Address(RVA = "0x25A0E0", Offset = "0x2594E0", VA = "0x1025A0E0")]
		internal XmlSchemaAnnotated FindTypeNode(XmlSchemaAnnotated node)
		{
			return null;
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000759")]
		[Address(RVA = "0x2609D0", Offset = "0x25FDD0", VA = "0x102609D0")]
		internal void HandleSimpleTypeSimpleContentColumn(XmlSchemaSimpleType typeNode, string strType, DataTable table, bool isBase, XmlAttribute[] attrs, bool isNillable)
		{
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600075A")]
		[Address(RVA = "0x2603C0", Offset = "0x25F7C0", VA = "0x102603C0")]
		internal void HandleSimpleContentColumn(string strType, DataTable table, bool isBase, XmlAttribute[] attrs, bool isNillable)
		{
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600075B")]
		[Address(RVA = "0x25B0D0", Offset = "0x25A4D0", VA = "0x1025B0D0")]
		internal void HandleAttributeColumn(XmlSchemaAttribute attrib, DataTable table, bool isBase)
		{
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600075C")]
		[Address(RVA = "0x25DA40", Offset = "0x25CE40", VA = "0x1025DA40")]
		internal void HandleElementColumn(XmlSchemaElement elem, DataTable table, bool isBase)
		{
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600075D")]
		[Address(RVA = "0x25CB40", Offset = "0x25BF40", VA = "0x1025CB40")]
		internal void HandleDataSet(XmlSchemaElement node, bool isNewDataSet)
		{
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600075E")]
		[Address(RVA = "0x258E40", Offset = "0x258240", VA = "0x10258E40")]
		private void AddTablesToList(List<DataTable> tableList, DataTable dt)
		{
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600075F")]
		[Address(RVA = "0x25AB90", Offset = "0x259F90", VA = "0x1025AB90")]
		private string GetPrefix(string ns)
		{
			return null;
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000760")]
		[Address(RVA = "0x25A690", Offset = "0x259A90", VA = "0x1025A690")]
		private string GetNamespaceFromPrefix(string prefix)
		{
			return null;
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000761")]
		[Address(RVA = "0x25AF50", Offset = "0x25A350", VA = "0x1025AF50")]
		private string GetTableNamespace(XmlSchemaIdentityConstraint key)
		{
			return null;
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000762")]
		[Address(RVA = "0x25AE40", Offset = "0x25A240", VA = "0x1025AE40")]
		private string GetTableName(XmlSchemaIdentityConstraint key)
		{
			return null;
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00004754 File Offset: 0x00002954
		[Token(Token = "0x6000763")]
		[Address(RVA = "0x264150", Offset = "0x263550", VA = "0x10264150")]
		internal bool IsTable(XmlSchemaElement node)
		{
			return default(bool);
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000764")]
		[Address(RVA = "0x2611F0", Offset = "0x2605F0", VA = "0x102611F0")]
		internal DataTable HandleTable(XmlSchemaElement node)
		{
			return null;
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000765")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public XSDSchema()
		{
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000766")]
		[Address(RVA = "0x266770", Offset = "0x265B70", VA = "0x10266770")]
		static XSDSchema()
		{
		}

		// Token: 0x040002BA RID: 698
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002BA")]
		private XmlSchemaSet _schemaSet;

		// Token: 0x040002BB RID: 699
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002BB")]
		private XmlSchemaElement _dsElement;

		// Token: 0x040002BC RID: 700
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002BC")]
		private DataSet _ds;

		// Token: 0x040002BD RID: 701
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40002BD")]
		private string _schemaName;

		// Token: 0x040002BE RID: 702
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002BE")]
		private ArrayList _columnExpressions;

		// Token: 0x040002BF RID: 703
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40002BF")]
		private Hashtable _constraintNodes;

		// Token: 0x040002C0 RID: 704
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002C0")]
		private ArrayList _refTables;

		// Token: 0x040002C1 RID: 705
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40002C1")]
		private ArrayList _complexTypes;

		// Token: 0x040002C2 RID: 706
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40002C2")]
		private XmlSchemaObjectCollection _annotations;

		// Token: 0x040002C3 RID: 707
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40002C3")]
		private XmlSchemaObjectCollection _elements;

		// Token: 0x040002C4 RID: 708
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40002C4")]
		private Hashtable _attributes;

		// Token: 0x040002C5 RID: 709
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40002C5")]
		private Hashtable _elementsTable;

		// Token: 0x040002C6 RID: 710
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40002C6")]
		private Hashtable _attributeGroups;

		// Token: 0x040002C7 RID: 711
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40002C7")]
		private Hashtable _schemaTypes;

		// Token: 0x040002C8 RID: 712
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40002C8")]
		private Hashtable _expressions;

		// Token: 0x040002C9 RID: 713
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40002C9")]
		private Dictionary<DataTable, List<DataTable>> _tableDictionary;

		// Token: 0x040002CA RID: 714
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40002CA")]
		private Hashtable _udSimpleTypes;

		// Token: 0x040002CB RID: 715
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40002CB")]
		private Hashtable _existingSimpleTypeMap;

		// Token: 0x040002CC RID: 716
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40002CC")]
		private bool _fromInference;

		// Token: 0x040002CD RID: 717
		[Token(Token = "0x40002CD")]
		private static readonly XSDSchema.NameType[] s_mapNameTypeXsd;

		// Token: 0x0200008B RID: 139
		[Token(Token = "0x200008B")]
		private sealed class NameType : IComparable
		{
			// Token: 0x06000767 RID: 1895 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x6000767")]
			[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
			public NameType(string n, Type t)
			{
			}

			// Token: 0x06000768 RID: 1896 RVA: 0x0000476C File Offset: 0x0000296C
			[Token(Token = "0x6000768")]
			[Address(RVA = "0xCCA370", Offset = "0xCC9770", VA = "0x10CCA370", Slot = "4")]
			public int CompareTo(object obj)
			{
				return 0;
			}

			// Token: 0x040002CE RID: 718
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40002CE")]
			public readonly string name;

			// Token: 0x040002CF RID: 719
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40002CF")]
			public readonly Type type;
		}
	}
}
