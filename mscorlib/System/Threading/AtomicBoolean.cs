using System;
using Cpp2IlInjected;

namespace System.Threading
{
	// Token: 0x020002F3 RID: 755
	[Token(Token = "0x20002F3")]
	internal class AtomicBoolean
	{
		// Token: 0x06001B10 RID: 6928 RVA: 0x000120C0 File Offset: 0x000102C0
		[Token(Token = "0x6001B10")]
		[Address(RVA = "0x8811C0", Offset = "0x8805C0", VA = "0x108811C0")]
		public bool TryRelaxedSet()
		{
			return default(bool);
		}

		// Token: 0x06001B11 RID: 6929 RVA: 0x000120D8 File Offset: 0x000102D8
		[Token(Token = "0x6001B11")]
		[Address(RVA = "0x881180", Offset = "0x880580", VA = "0x10881180")]
		public bool Exchange(bool newVal)
		{
			return default(bool);
		}

		// Token: 0x06001B12 RID: 6930 RVA: 0x000120F0 File Offset: 0x000102F0
		[Token(Token = "0x6001B12")]
		[Address(RVA = "0x881160", Offset = "0x880560", VA = "0x10881160")]
		public bool Equals(AtomicBoolean rhs)
		{
			return default(bool);
		}

		// Token: 0x06001B13 RID: 6931 RVA: 0x00012108 File Offset: 0x00010308
		[Token(Token = "0x6001B13")]
		[Address(RVA = "0x8810D0", Offset = "0x8804D0", VA = "0x108810D0", Slot = "0")]
		public override bool Equals(object rhs)
		{
			return default(bool);
		}

		// Token: 0x06001B14 RID: 6932 RVA: 0x00012120 File Offset: 0x00010320
		[Token(Token = "0x6001B14")]
		[Address(RVA = "0x8811A0", Offset = "0x8805A0", VA = "0x108811A0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06001B15 RID: 6933 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B15")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public AtomicBoolean()
		{
		}

		// Token: 0x04000F33 RID: 3891
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000F33")]
		private int flag;
	}
}
