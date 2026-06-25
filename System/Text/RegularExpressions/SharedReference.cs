using System;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000096 RID: 150
	[Token(Token = "0x2000096")]
	internal sealed class SharedReference
	{
		// Token: 0x060002EA RID: 746 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002EA")]
		[Address(RVA = "0xD449D0", Offset = "0xD43DD0", VA = "0x10D449D0")]
		internal object Get()
		{
			return null;
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002EB")]
		[Address(RVA = "0xD44980", Offset = "0xD43D80", VA = "0x10D44980")]
		internal void Cache(object obj)
		{
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002EC")]
		[Address(RVA = "0xD44A20", Offset = "0xD43E20", VA = "0x10D44A20")]
		public SharedReference()
		{
		}

		// Token: 0x04000261 RID: 609
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000261")]
		private WeakReference _ref;

		// Token: 0x04000262 RID: 610
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000262")]
		private int _locked;
	}
}
