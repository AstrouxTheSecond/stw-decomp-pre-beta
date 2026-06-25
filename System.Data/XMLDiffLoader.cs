using System;
using System.Collections;
using System.Xml;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000087 RID: 135
	[Token(Token = "0x2000087")]
	internal sealed class XMLDiffLoader
	{
		// Token: 0x0600071E RID: 1822 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600071E")]
		[Address(RVA = "0x2571B0", Offset = "0x2565B0", VA = "0x102571B0")]
		internal void LoadDiffGram(DataSet ds, XmlReader dataTextReader)
		{
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600071F")]
		[Address(RVA = "0x256C40", Offset = "0x256040", VA = "0x10256C40")]
		private void CreateTablesHierarchy(DataTable dt)
		{
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000720")]
		[Address(RVA = "0x257030", Offset = "0x256430", VA = "0x10257030")]
		internal void LoadDiffGram(DataTable dt, XmlReader dataTextReader)
		{
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000721")]
		[Address(RVA = "0x257530", Offset = "0x256930", VA = "0x10257530")]
		internal void ProcessDiffs(DataSet ds, XmlReader ssync)
		{
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000722")]
		[Address(RVA = "0x2572F0", Offset = "0x2566F0", VA = "0x102572F0")]
		internal void ProcessDiffs(ArrayList tableList, XmlReader ssync)
		{
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000723")]
		[Address(RVA = "0x257B20", Offset = "0x256F20", VA = "0x10257B20")]
		internal void ProcessErrors(DataSet ds, XmlReader ssync)
		{
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000724")]
		[Address(RVA = "0x257780", Offset = "0x256B80", VA = "0x10257780")]
		internal void ProcessErrors(ArrayList dt, XmlReader ssync)
		{
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000725")]
		[Address(RVA = "0x256E80", Offset = "0x256280", VA = "0x10256E80")]
		private DataTable GetTable(string tableName, string ns)
		{
			return null;
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x0000464C File Offset: 0x0000284C
		[Token(Token = "0x6000726")]
		[Address(RVA = "0x257E00", Offset = "0x257200", VA = "0x10257E00")]
		private int ReadOldRowData(DataSet ds, ref DataTable table, ref int pos, XmlReader row)
		{
			return 0;
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000727")]
		[Address(RVA = "0x258820", Offset = "0x257C20", VA = "0x10258820")]
		internal void SkipWhitespaces(XmlReader reader)
		{
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000728")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public XMLDiffLoader()
		{
		}

		// Token: 0x040002B5 RID: 693
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002B5")]
		private ArrayList _tables;

		// Token: 0x040002B6 RID: 694
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002B6")]
		private DataSet _dataSet;

		// Token: 0x040002B7 RID: 695
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002B7")]
		private DataTable _dataTable;
	}
}
