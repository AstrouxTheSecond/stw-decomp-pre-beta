using System;
using System.Collections;
using System.Xml;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000096 RID: 150
	[Token(Token = "0x2000096")]
	internal sealed class NewDiffgramGen
	{
		// Token: 0x060007D5 RID: 2005 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007D5")]
		[Address(RVA = "0x4D5050", Offset = "0x4D4450", VA = "0x104D5050")]
		internal NewDiffgramGen(DataSet ds)
		{
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007D6")]
		[Address(RVA = "0x4D5140", Offset = "0x4D4540", VA = "0x104D5140")]
		internal NewDiffgramGen(DataTable dt, bool writeHierarchy)
		{
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007D7")]
		[Address(RVA = "0x4D3350", Offset = "0x4D2750", VA = "0x104D3350")]
		private void CreateTableHierarchy(DataTable dt)
		{
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007D8")]
		[Address(RVA = "0x4D3590", Offset = "0x4D2990", VA = "0x104D3590")]
		private void DoAssignments(ArrayList tables)
		{
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x000049DC File Offset: 0x00002BDC
		[Token(Token = "0x60007D9")]
		[Address(RVA = "0x4D3790", Offset = "0x4D2B90", VA = "0x104D3790")]
		private bool EmptyData()
		{
			return default(bool);
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007DA")]
		[Address(RVA = "0x4D5030", Offset = "0x4D4430", VA = "0x104D5030")]
		internal void Save(XmlWriter xmlw)
		{
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007DB")]
		[Address(RVA = "0x4D4AD0", Offset = "0x4D3ED0", VA = "0x104D4AD0")]
		internal void Save(XmlWriter xmlw, DataTable table)
		{
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007DC")]
		[Address(RVA = "0x4D4A10", Offset = "0x4D3E10", VA = "0x104D4A10")]
		private void GenerateTable(DataTable table)
		{
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007DD")]
		[Address(RVA = "0x4D4560", Offset = "0x4D3960", VA = "0x104D4560")]
		private void GenerateTableErrors(DataTable table)
		{
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007DE")]
		[Address(RVA = "0x4D4050", Offset = "0x4D3450", VA = "0x104D4050")]
		private void GenerateRow(DataRow row)
		{
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007DF")]
		[Address(RVA = "0x4D3880", Offset = "0x4D2C80", VA = "0x104D3880")]
		private void GenerateColumn(DataRow row, DataColumn col, DataRowVersion version)
		{
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007E0")]
		[Address(RVA = "0x4D4A80", Offset = "0x4D3E80", VA = "0x104D4A80")]
		internal static string QualifiedName(string prefix, string name)
		{
			return null;
		}

		// Token: 0x04000314 RID: 788
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000314")]
		internal XmlDocument _doc;

		// Token: 0x04000315 RID: 789
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000315")]
		internal DataSet _ds;

		// Token: 0x04000316 RID: 790
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000316")]
		internal DataTable _dt;

		// Token: 0x04000317 RID: 791
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000317")]
		internal XmlWriter _xmlw;

		// Token: 0x04000318 RID: 792
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000318")]
		private bool _fBefore;

		// Token: 0x04000319 RID: 793
		[FieldOffset(Offset = "0x19")]
		[Token(Token = "0x4000319")]
		private bool _fErrors;

		// Token: 0x0400031A RID: 794
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400031A")]
		internal Hashtable _rowsOrder;

		// Token: 0x0400031B RID: 795
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400031B")]
		private ArrayList _tables;

		// Token: 0x0400031C RID: 796
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400031C")]
		private bool _writeHierarchy;
	}
}
