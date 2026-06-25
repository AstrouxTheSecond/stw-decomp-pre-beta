using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x0200000B RID: 11
	[Token(Token = "0x200000B")]
	internal class ConstraintEnumerator
	{
		// Token: 0x06000053 RID: 83 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000053")]
		[Address(RVA = "0x95FDB0", Offset = "0x95F1B0", VA = "0x1095FDB0")]
		public ConstraintEnumerator(DataSet dataSet)
		{
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000021A4 File Offset: 0x000003A4
		[Token(Token = "0x6000054")]
		[Address(RVA = "0x95FC20", Offset = "0x95F020", VA = "0x1095FC20")]
		public bool GetNext()
		{
			return default(bool);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000055")]
		[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
		public Constraint GetConstraint()
		{
			return null;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000021BC File Offset: 0x000003BC
		[Token(Token = "0x6000056")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "4")]
		protected virtual bool IsValidCandidate(Constraint constraint)
		{
			return default(bool);
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000E")]
		protected Constraint CurrentObject
		{
			[Token(Token = "0x6000057")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0400001D RID: 29
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400001D")]
		private IEnumerator _tables;

		// Token: 0x0400001E RID: 30
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400001E")]
		private IEnumerator _constraints;

		// Token: 0x0400001F RID: 31
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400001F")]
		private Constraint _currentObject;
	}
}
