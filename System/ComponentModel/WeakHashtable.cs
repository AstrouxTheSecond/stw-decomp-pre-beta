using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	// Token: 0x02000123 RID: 291
	[Token(Token = "0x2000123")]
	internal sealed class WeakHashtable : Hashtable
	{
		// Token: 0x0600067C RID: 1660 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600067C")]
		[Address(RVA = "0x856B70", Offset = "0x855F70", VA = "0x10856B70")]
		internal WeakHashtable()
		{
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600067D")]
		[Address(RVA = "0x856B00", Offset = "0x855F00", VA = "0x10856B00", Slot = "22")]
		public override void Clear()
		{
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600067E")]
		[Address(RVA = "0x856B10", Offset = "0x855F10", VA = "0x10856B10", Slot = "35")]
		public override void Remove(object key)
		{
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600067F")]
		[Address(RVA = "0x856B20", Offset = "0x855F20", VA = "0x10856B20")]
		static WeakHashtable()
		{
		}

		// Token: 0x0400041A RID: 1050
		[Token(Token = "0x400041A")]
		private static IEqualityComparer _comparer;

		// Token: 0x02000124 RID: 292
		[Token(Token = "0x2000124")]
		private class WeakKeyComparer : IEqualityComparer
		{
			// Token: 0x06000680 RID: 1664 RVA: 0x00004728 File Offset: 0x00002928
			[Token(Token = "0x6000680")]
			[Address(RVA = "0x856BD0", Offset = "0x855FD0", VA = "0x10856BD0", Slot = "4")]
			bool IEqualityComparer.Equals(object x, object y)
			{
				return default(bool);
			}

			// Token: 0x06000681 RID: 1665 RVA: 0x00004740 File Offset: 0x00002940
			[Token(Token = "0x6000681")]
			[Address(RVA = "0x856D10", Offset = "0x856110", VA = "0x10856D10", Slot = "5")]
			int IEqualityComparer.GetHashCode(object obj)
			{
				return 0;
			}

			// Token: 0x06000682 RID: 1666 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000682")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public WeakKeyComparer()
			{
			}
		}
	}
}
