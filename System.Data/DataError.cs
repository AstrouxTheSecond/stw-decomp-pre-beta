using System;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000017 RID: 23
	[Token(Token = "0x2000017")]
	internal sealed class DataError
	{
		// Token: 0x0600012B RID: 299 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600012B")]
		[Address(RVA = "0x9693E0", Offset = "0x9687E0", VA = "0x109693E0")]
		internal DataError()
		{
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600012C")]
		[Address(RVA = "0x969360", Offset = "0x968760", VA = "0x10969360")]
		internal DataError(string rowError)
		{
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600012E RID: 302 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000051")]
		internal string Text
		{
			[Token(Token = "0x600012D")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600012E")]
			[Address(RVA = "0x969460", Offset = "0x968860", VA = "0x10969460")]
			set
			{
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600012F RID: 303 RVA: 0x000026CC File Offset: 0x000008CC
		[Token(Token = "0x17000052")]
		internal bool HasErrors
		{
			[Token(Token = "0x600012F")]
			[Address(RVA = "0x969430", Offset = "0x968830", VA = "0x10969430")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000130 RID: 304 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000130")]
		[Address(RVA = "0x969160", Offset = "0x968560", VA = "0x10969160")]
		internal void SetColumnError(DataColumn column, string error)
		{
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000131")]
		[Address(RVA = "0x968F00", Offset = "0x968300", VA = "0x10968F00")]
		internal string GetColumnError(DataColumn column)
		{
			return null;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000132")]
		[Address(RVA = "0x968E70", Offset = "0x968270", VA = "0x10968E70")]
		internal void Clear(DataColumn column)
		{
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000133")]
		[Address(RVA = "0x968DF0", Offset = "0x9681F0", VA = "0x10968DF0")]
		internal void Clear()
		{
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000134")]
		[Address(RVA = "0x968F80", Offset = "0x968380", VA = "0x10968F80")]
		internal DataColumn[] GetColumnsInError()
		{
			return null;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000135")]
		[Address(RVA = "0x969320", Offset = "0x968720", VA = "0x10969320")]
		private void SetText(string errorText)
		{
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000026E4 File Offset: 0x000008E4
		[Token(Token = "0x6000136")]
		[Address(RVA = "0x969050", Offset = "0x968450", VA = "0x10969050")]
		internal int IndexOf(DataColumn column)
		{
			return 0;
		}

		// Token: 0x0400005C RID: 92
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400005C")]
		private string _rowError;

		// Token: 0x0400005D RID: 93
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400005D")]
		private int _count;

		// Token: 0x0400005E RID: 94
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400005E")]
		private DataError.ColumnError[] _errorList;

		// Token: 0x02000018 RID: 24
		[Token(Token = "0x2000018")]
		internal struct ColumnError
		{
			// Token: 0x0400005F RID: 95
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400005F")]
			internal DataColumn _column;

			// Token: 0x04000060 RID: 96
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000060")]
			internal string _error;
		}
	}
}
