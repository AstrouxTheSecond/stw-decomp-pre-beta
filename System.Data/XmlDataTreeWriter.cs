using System;
using System.Collections;
using System.Xml;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000097 RID: 151
	[Token(Token = "0x2000097")]
	internal sealed class XmlDataTreeWriter
	{
		// Token: 0x060007E1 RID: 2017 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007E1")]
		[Address(RVA = "0xCD1C10", Offset = "0xCD1010", VA = "0x10CD1C10")]
		internal XmlDataTreeWriter(DataSet ds)
		{
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007E2")]
		[Address(RVA = "0xCD1E20", Offset = "0xCD1220", VA = "0x10CD1E20")]
		internal XmlDataTreeWriter(DataTable dt, bool writeHierarchy)
		{
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007E3")]
		[Address(RVA = "0xCCF9E0", Offset = "0xCCEDE0", VA = "0x10CCF9E0")]
		private DataTable[] CreateToplevelTables()
		{
			return null;
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007E4")]
		[Address(RVA = "0xCCF7A0", Offset = "0xCCEBA0", VA = "0x10CCF7A0")]
		private void CreateTablesHierarchy(DataTable dt)
		{
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x000049F4 File Offset: 0x00002BF4
		[Token(Token = "0x60007E5")]
		[Address(RVA = "0xCCFF20", Offset = "0xCCF320", VA = "0x10CCFF20")]
		internal static bool RowHasErrors(DataRow row)
		{
			return default(bool);
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007E6")]
		[Address(RVA = "0xCCFFD0", Offset = "0xCCF3D0", VA = "0x10CCFFD0")]
		internal void SaveDiffgramData(XmlWriter xw, Hashtable rowsOrder)
		{
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007E7")]
		[Address(RVA = "0xCD04E0", Offset = "0xCCF8E0", VA = "0x10CD04E0")]
		internal void Save(XmlWriter xw, bool writeSchema)
		{
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007E8")]
		[Address(RVA = "0xCCFC60", Offset = "0xCCF060", VA = "0x10CCFC60")]
		private ArrayList GetNestedChildRelations(DataRow row)
		{
			return null;
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007E9")]
		[Address(RVA = "0xCD0BC0", Offset = "0xCCFFC0", VA = "0x10CD0BC0")]
		internal void XmlDataRowWriter(DataRow row, string encodedTableName)
		{
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x00004A0C File Offset: 0x00002C0C
		[Token(Token = "0x60007EA")]
		[Address(RVA = "0xCCFE80", Offset = "0xCCF280", VA = "0x10CCFE80")]
		internal static bool PreserveSpace(object value)
		{
			return default(bool);
		}

		// Token: 0x0400031D RID: 797
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400031D")]
		private XmlWriter _xmlw;

		// Token: 0x0400031E RID: 798
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400031E")]
		private DataSet _ds;

		// Token: 0x0400031F RID: 799
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400031F")]
		private DataTable _dt;

		// Token: 0x04000320 RID: 800
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000320")]
		private ArrayList _dTables;

		// Token: 0x04000321 RID: 801
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000321")]
		private DataTable[] _topLevelTables;

		// Token: 0x04000322 RID: 802
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000322")]
		private bool _fFromTable;

		// Token: 0x04000323 RID: 803
		[FieldOffset(Offset = "0x1D")]
		[Token(Token = "0x4000323")]
		private bool _isDiffgram;

		// Token: 0x04000324 RID: 804
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000324")]
		private Hashtable _rowsOrder;

		// Token: 0x04000325 RID: 805
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000325")]
		private bool _writeHierarchy;
	}
}
