using System;
using System.Collections;
using System.Xml;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000085 RID: 133
	[Token(Token = "0x2000085")]
	internal sealed class XDRSchema : XMLSchema
	{
		// Token: 0x0600070C RID: 1804 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600070C")]
		[Address(RVA = "0x256BE0", Offset = "0x255FE0", VA = "0x10256BE0")]
		internal XDRSchema(DataSet ds, bool fInline)
		{
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600070D")]
		[Address(RVA = "0x254D30", Offset = "0x254130", VA = "0x10254D30")]
		internal void LoadSchema(XmlElement schemaRoot, DataSet ds)
		{
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600070E")]
		[Address(RVA = "0x252F10", Offset = "0x252310", VA = "0x10252F10")]
		internal XmlElement FindTypeNode(XmlElement node)
		{
			return null;
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00004604 File Offset: 0x00002804
		[Token(Token = "0x600070F")]
		[Address(RVA = "0x254970", Offset = "0x253D70", VA = "0x10254970")]
		internal bool IsTextOnlyContent(XmlElement node)
		{
			return default(bool);
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x0000461C File Offset: 0x0000281C
		[Token(Token = "0x6000710")]
		[Address(RVA = "0x254A90", Offset = "0x253E90", VA = "0x10254A90")]
		internal bool IsXDRField(XmlElement node, XmlElement typeNode)
		{
			return default(bool);
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000711")]
		[Address(RVA = "0x254020", Offset = "0x253420", VA = "0x10254020")]
		internal DataTable HandleTable(XmlElement node)
		{
			return null;
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000712")]
		[Address(RVA = "0x252E40", Offset = "0x252240", VA = "0x10252E40")]
		private static XDRSchema.NameType FindNameType(string name)
		{
			return null;
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000713")]
		[Address(RVA = "0x255A30", Offset = "0x254E30", VA = "0x10255A30")]
		private Type ParseDataType(string dt, string dtValues)
		{
			return null;
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000714")]
		[Address(RVA = "0x253290", Offset = "0x252690", VA = "0x10253290")]
		internal string GetInstanceName(XmlElement node)
		{
			return null;
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000715")]
		[Address(RVA = "0x253740", Offset = "0x252B40", VA = "0x10253740")]
		internal void HandleColumn(XmlElement node, DataTable table)
		{
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000716")]
		[Address(RVA = "0x253710", Offset = "0x252B10", VA = "0x10253710")]
		internal void GetMinMax(XmlElement elNode, ref int minOccurs, ref int maxOccurs)
		{
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000717")]
		[Address(RVA = "0x253400", Offset = "0x252800", VA = "0x10253400")]
		internal void GetMinMax(XmlElement elNode, bool isAttribute, ref int minOccurs, ref int maxOccurs)
		{
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000718")]
		[Address(RVA = "0x254180", Offset = "0x253580", VA = "0x10254180")]
		internal void HandleTypeNode(XmlElement typeNode, DataTable table, ArrayList tableChildren)
		{
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000719")]
		[Address(RVA = "0x2544F0", Offset = "0x2538F0", VA = "0x102544F0")]
		internal DataTable InstantiateTable(DataSet dataSet, XmlElement node, XmlElement typeNode)
		{
			return null;
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600071A")]
		[Address(RVA = "0x254310", Offset = "0x253710", VA = "0x10254310")]
		internal DataTable InstantiateSimpleTable(DataSet dataSet, XmlElement node)
		{
			return null;
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600071B")]
		[Address(RVA = "0x255B30", Offset = "0x254F30", VA = "0x10255B30")]
		static XDRSchema()
		{
		}

		// Token: 0x040002AC RID: 684
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002AC")]
		internal string _schemaName;

		// Token: 0x040002AD RID: 685
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002AD")]
		internal string _schemaUri;

		// Token: 0x040002AE RID: 686
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002AE")]
		internal XmlElement _schemaRoot;

		// Token: 0x040002AF RID: 687
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40002AF")]
		internal DataSet _ds;

		// Token: 0x040002B0 RID: 688
		[Token(Token = "0x40002B0")]
		private static readonly char[] s_colonArray;

		// Token: 0x040002B1 RID: 689
		[Token(Token = "0x40002B1")]
		private static XDRSchema.NameType[] s_mapNameTypeXdr;

		// Token: 0x040002B2 RID: 690
		[Token(Token = "0x40002B2")]
		private static XDRSchema.NameType s_enumerationNameType;

		// Token: 0x02000086 RID: 134
		[Token(Token = "0x2000086")]
		private sealed class NameType : IComparable
		{
			// Token: 0x0600071C RID: 1820 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x600071C")]
			[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
			public NameType(string n, Type t)
			{
			}

			// Token: 0x0600071D RID: 1821 RVA: 0x00004634 File Offset: 0x00002834
			[Token(Token = "0x600071D")]
			[Address(RVA = "0x244E60", Offset = "0x244260", VA = "0x10244E60", Slot = "4")]
			public int CompareTo(object obj)
			{
				return 0;
			}

			// Token: 0x040002B3 RID: 691
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40002B3")]
			public string name;

			// Token: 0x040002B4 RID: 692
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40002B4")]
			public Type type;
		}
	}
}
