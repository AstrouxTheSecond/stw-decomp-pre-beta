using System;
using System.Collections;
using System.Xml;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x0200008D RID: 141
	[Token(Token = "0x200008D")]
	internal sealed class XmlDataLoader
	{
		// Token: 0x0600076C RID: 1900 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600076C")]
		[Address(RVA = "0xCCF640", Offset = "0xCCEA40", VA = "0x10CCF640")]
		internal XmlDataLoader(DataSet dataset, bool IsXdr, bool ignoreSchema)
		{
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600076D")]
		[Address(RVA = "0xCCF710", Offset = "0xCCEB10", VA = "0x10CCF710")]
		internal XmlDataLoader(DataSet dataset, bool IsXdr, XmlElement topNode, bool ignoreSchema)
		{
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600076E")]
		[Address(RVA = "0xCCF6A0", Offset = "0xCCEAA0", VA = "0x10CCF6A0")]
		internal XmlDataLoader(DataTable datatable, bool IsXdr, bool ignoreSchema)
		{
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600076F")]
		[Address(RVA = "0xCCF5B0", Offset = "0xCCE9B0", VA = "0x10CCF5B0")]
		internal XmlDataLoader(DataTable datatable, bool IsXdr, XmlElement topNode, bool ignoreSchema)
		{
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x000047B4 File Offset: 0x000029B4
		// (set) Token: 0x06000771 RID: 1905 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000110")]
		internal bool FromInference
		{
			[Token(Token = "0x6000770")]
			[Address(RVA = "0x2CC040", Offset = "0x2CB440", VA = "0x102CC040")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000771")]
			[Address(RVA = "0xCCF790", Offset = "0xCCEB90", VA = "0x10CCF790")]
			set
			{
			}
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000772")]
		[Address(RVA = "0xCCA450", Offset = "0xCC9850", VA = "0x10CCA450")]
		private void AttachRows(DataRow parentRow, XmlNode parentElement)
		{
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x000047CC File Offset: 0x000029CC
		[Token(Token = "0x6000773")]
		[Address(RVA = "0xCCA590", Offset = "0xCC9990", VA = "0x10CCA590")]
		private int CountNonNSAttributes(XmlNode node)
		{
			return 0;
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000774")]
		[Address(RVA = "0xCCAE60", Offset = "0xCCA260", VA = "0x10CCAE60")]
		private string GetValueForTextOnlyColums(XmlNode n)
		{
			return null;
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000775")]
		[Address(RVA = "0xCCAAA0", Offset = "0xCC9EA0", VA = "0x10CCAAA0")]
		private string GetInitialTextFromNodes(ref XmlNode n)
		{
			return null;
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000776")]
		[Address(RVA = "0xCCADE0", Offset = "0xCCA1E0", VA = "0x10CCADE0")]
		private DataColumn GetTextOnlyColumn(DataRow row)
		{
			return null;
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000777")]
		[Address(RVA = "0xCCAD50", Offset = "0xCCA150", VA = "0x10CCAD50")]
		internal DataRow GetRowFromElement(XmlElement e)
		{
			return null;
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x000047E4 File Offset: 0x000029E4
		[Token(Token = "0x6000778")]
		[Address(RVA = "0xCCA6E0", Offset = "0xCC9AE0", VA = "0x10CCA6E0")]
		internal bool FColumnElement(XmlElement e)
		{
			return default(bool);
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x000047FC File Offset: 0x000029FC
		[Token(Token = "0x6000779")]
		[Address(RVA = "0xCCA8E0", Offset = "0xCC9CE0", VA = "0x10CCA8E0")]
		private bool FExcludedNamespace(string ns)
		{
			return default(bool);
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00004814 File Offset: 0x00002A14
		[Token(Token = "0x600077A")]
		[Address(RVA = "0xCCA9C0", Offset = "0xCC9DC0", VA = "0x10CCA9C0")]
		private bool FIgnoreNamespace(XmlNode node)
		{
			return default(bool);
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x0000482C File Offset: 0x00002A2C
		[Token(Token = "0x600077B")]
		[Address(RVA = "0xCCA950", Offset = "0xCC9D50", VA = "0x10CCA950")]
		private bool FIgnoreNamespace(XmlReader node)
		{
			return default(bool);
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x00004844 File Offset: 0x00002A44
		[Token(Token = "0x600077C")]
		[Address(RVA = "0xCCB2B0", Offset = "0xCCA6B0", VA = "0x10CCB2B0")]
		internal bool IsTextLikeNode(XmlNodeType n)
		{
			return default(bool);
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x0000485C File Offset: 0x00002A5C
		[Token(Token = "0x600077D")]
		[Address(RVA = "0xCCB310", Offset = "0xCCA710", VA = "0x10CCB310")]
		internal bool IsTextOnly(DataColumn c)
		{
			return default(bool);
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600077E")]
		[Address(RVA = "0xCCBC40", Offset = "0xCCB040", VA = "0x10CCBC40")]
		internal void LoadData(XmlDocument xdoc)
		{
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600077F")]
		[Address(RVA = "0xCCC210", Offset = "0xCCB610", VA = "0x10CCC210")]
		private void LoadRowData(DataRow row, XmlElement rowElement)
		{
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000780")]
		[Address(RVA = "0xCCD5D0", Offset = "0xCCC9D0", VA = "0x10CCD5D0")]
		private void LoadRows(DataRow parentRow, XmlNode parentElement)
		{
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000781")]
		[Address(RVA = "0xCCF570", Offset = "0xCCE970", VA = "0x10CCF570")]
		private void SetRowValueFromXmlText(DataRow row, DataColumn col, string xmlText)
		{
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000782")]
		[Address(RVA = "0xCCB110", Offset = "0xCCA510", VA = "0x10CCB110")]
		private void InitNameTable()
		{
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000783")]
		[Address(RVA = "0xCCBED0", Offset = "0xCCB2D0", VA = "0x10CCBED0")]
		internal void LoadData(XmlReader reader)
		{
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000784")]
		[Address(RVA = "0xCCE7E0", Offset = "0xCCDBE0", VA = "0x10CCE7E0")]
		private void LoadTopMostTable(DataTable table)
		{
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000785")]
		[Address(RVA = "0xCCDBE0", Offset = "0xCCCFE0", VA = "0x10CCDBE0")]
		private void LoadTable(DataTable table, bool isNested)
		{
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000786")]
		[Address(RVA = "0xCCB340", Offset = "0xCCA740", VA = "0x10CCB340")]
		private void LoadColumn(DataColumn column, object[] foundColumns)
		{
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x00004874 File Offset: 0x00002A74
		[Token(Token = "0x6000787")]
		[Address(RVA = "0xCCF350", Offset = "0xCCE750", VA = "0x10CCF350")]
		private bool ProcessXsdSchema()
		{
			return default(bool);
		}

		// Token: 0x040002D1 RID: 721
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002D1")]
		private DataSet _dataSet;

		// Token: 0x040002D2 RID: 722
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002D2")]
		private XmlToDatasetMap _nodeToSchemaMap;

		// Token: 0x040002D3 RID: 723
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002D3")]
		private Hashtable _nodeToRowMap;

		// Token: 0x040002D4 RID: 724
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40002D4")]
		private Stack _childRowsStack;

		// Token: 0x040002D5 RID: 725
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002D5")]
		private Hashtable _htableExcludedNS;

		// Token: 0x040002D6 RID: 726
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40002D6")]
		private bool _fIsXdr;

		// Token: 0x040002D7 RID: 727
		[FieldOffset(Offset = "0x1D")]
		[Token(Token = "0x40002D7")]
		internal bool _isDiffgram;

		// Token: 0x040002D8 RID: 728
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002D8")]
		private XmlElement _topMostNode;

		// Token: 0x040002D9 RID: 729
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40002D9")]
		private bool _ignoreSchema;

		// Token: 0x040002DA RID: 730
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40002DA")]
		private DataTable _dataTable;

		// Token: 0x040002DB RID: 731
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40002DB")]
		private bool _isTableLevel;

		// Token: 0x040002DC RID: 732
		[FieldOffset(Offset = "0x2D")]
		[Token(Token = "0x40002DC")]
		private bool _fromInference;

		// Token: 0x040002DD RID: 733
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40002DD")]
		private XmlReader _dataReader;

		// Token: 0x040002DE RID: 734
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40002DE")]
		private object _XSD_XMLNS_NS;

		// Token: 0x040002DF RID: 735
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40002DF")]
		private object _XDR_SCHEMA;

		// Token: 0x040002E0 RID: 736
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40002E0")]
		private object _XDRNS;

		// Token: 0x040002E1 RID: 737
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40002E1")]
		private object _SQL_SYNC;

		// Token: 0x040002E2 RID: 738
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40002E2")]
		private object _UPDGNS;

		// Token: 0x040002E3 RID: 739
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40002E3")]
		private object _XSD_SCHEMA;

		// Token: 0x040002E4 RID: 740
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40002E4")]
		private object _XSDNS;

		// Token: 0x040002E5 RID: 741
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40002E5")]
		private object _DFFNS;

		// Token: 0x040002E6 RID: 742
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40002E6")]
		private object _MSDNS;

		// Token: 0x040002E7 RID: 743
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40002E7")]
		private object _DIFFID;

		// Token: 0x040002E8 RID: 744
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40002E8")]
		private object _HASCHANGES;

		// Token: 0x040002E9 RID: 745
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40002E9")]
		private object _ROWORDER;
	}
}
