using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Resources
{
	// Token: 0x020001E5 RID: 485
	[Token(Token = "0x20001E5")]
	internal sealed class FastResourceComparer : IComparer, IEqualityComparer, IComparer<string>, IEqualityComparer<string>
	{
		// Token: 0x06001213 RID: 4627 RVA: 0x0000E2E0 File Offset: 0x0000C4E0
		[Token(Token = "0x6001213")]
		[Address(RVA = "0x692270", Offset = "0x691670", VA = "0x10692270", Slot = "6")]
		public int GetHashCode(object key)
		{
			return 0;
		}

		// Token: 0x06001214 RID: 4628 RVA: 0x0000E2F8 File Offset: 0x0000C4F8
		[Token(Token = "0x6001214")]
		[Address(RVA = "0x6921F0", Offset = "0x6915F0", VA = "0x106921F0", Slot = "9")]
		public int GetHashCode(string key)
		{
			return 0;
		}

		// Token: 0x06001215 RID: 4629 RVA: 0x0000E310 File Offset: 0x0000C510
		[Token(Token = "0x6001215")]
		[Address(RVA = "0x692310", Offset = "0x691710", VA = "0x10692310")]
		internal static int HashFunction(string key)
		{
			return 0;
		}

		// Token: 0x06001216 RID: 4630 RVA: 0x0000E328 File Offset: 0x0000C528
		[Token(Token = "0x6001216")]
		[Address(RVA = "0x6920B0", Offset = "0x6914B0", VA = "0x106920B0", Slot = "4")]
		public int Compare(object a, object b)
		{
			return 0;
		}

		// Token: 0x06001217 RID: 4631 RVA: 0x0000E340 File Offset: 0x0000C540
		[Token(Token = "0x6001217")]
		[Address(RVA = "0x692130", Offset = "0x691530", VA = "0x10692130", Slot = "7")]
		public int Compare(string a, string b)
		{
			return 0;
		}

		// Token: 0x06001218 RID: 4632 RVA: 0x0000E358 File Offset: 0x0000C558
		[Token(Token = "0x6001218")]
		[Address(RVA = "0x6921D0", Offset = "0x6915D0", VA = "0x106921D0", Slot = "8")]
		public bool Equals(string a, string b)
		{
			return default(bool);
		}

		// Token: 0x06001219 RID: 4633 RVA: 0x0000E370 File Offset: 0x0000C570
		[Token(Token = "0x6001219")]
		[Address(RVA = "0x692150", Offset = "0x691550", VA = "0x10692150", Slot = "5")]
		public bool Equals(object a, object b)
		{
			return default(bool);
		}

		// Token: 0x0600121A RID: 4634 RVA: 0x0000E388 File Offset: 0x0000C588
		[Token(Token = "0x600121A")]
		[Address(RVA = "0x691EB0", Offset = "0x6912B0", VA = "0x10691EB0")]
		public static int CompareOrdinal(string a, byte[] bytes, int bCharLength)
		{
			return 0;
		}

		// Token: 0x0600121B RID: 4635 RVA: 0x0000E3A0 File Offset: 0x0000C5A0
		[Token(Token = "0x600121B")]
		[Address(RVA = "0x691FD0", Offset = "0x6913D0", VA = "0x10691FD0")]
		public static int CompareOrdinal(byte[] bytes, int aCharLength, string b)
		{
			return 0;
		}

		// Token: 0x0600121C RID: 4636 RVA: 0x0000E3B8 File Offset: 0x0000C5B8
		[Token(Token = "0x600121C")]
		[Address(RVA = "0x691F50", Offset = "0x691350", VA = "0x10691F50")]
		internal unsafe static int CompareOrdinal(byte* a, int byteLen, string b)
		{
			return 0;
		}

		// Token: 0x0600121D RID: 4637 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600121D")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public FastResourceComparer()
		{
		}

		// Token: 0x0600121E RID: 4638 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600121E")]
		[Address(RVA = "0x692360", Offset = "0x691760", VA = "0x10692360")]
		static FastResourceComparer()
		{
		}

		// Token: 0x04000985 RID: 2437
		[Token(Token = "0x4000985")]
		internal static readonly FastResourceComparer Default;
	}
}
