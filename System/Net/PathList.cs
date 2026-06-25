using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001A5 RID: 421
	[Token(Token = "0x20001A5")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	[Serializable]
	internal class PathList
	{
		// Token: 0x06000910 RID: 2320 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000910")]
		[Address(RVA = "0x7420D0", Offset = "0x7414D0", VA = "0x107420D0")]
		public PathList()
		{
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x00005358 File Offset: 0x00003558
		[Token(Token = "0x1700019B")]
		public int Count
		{
			[Token(Token = "0x6000911")]
			[Address(RVA = "0x742180", Offset = "0x741580", VA = "0x10742180")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x00005370 File Offset: 0x00003570
		[Token(Token = "0x6000912")]
		[Address(RVA = "0x741E70", Offset = "0x741270", VA = "0x10741E70")]
		public int GetCookiesCount()
		{
			return 0;
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700019C")]
		public ICollection Values
		{
			[Token(Token = "0x6000913")]
			[Address(RVA = "0x7421E0", Offset = "0x7415E0", VA = "0x107421E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000915 RID: 2325 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700019D")]
		public object Item
		{
			[Token(Token = "0x6000914")]
			[Address(RVA = "0x7421B0", Offset = "0x7415B0", VA = "0x107421B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000915")]
			[Address(RVA = "0x742210", Offset = "0x741610", VA = "0x10742210")]
			set
			{
			}
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000916")]
		[Address(RVA = "0x1EF990", Offset = "0x1EED90", VA = "0x101EF990")]
		public IEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700019E")]
		public object SyncRoot
		{
			[Token(Token = "0x6000917")]
			[Address(RVA = "0x735120", Offset = "0x734520", VA = "0x10735120")]
			get
			{
				return null;
			}
		}

		// Token: 0x0400065F RID: 1631
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400065F")]
		private SortedList m_list;

		// Token: 0x020001A6 RID: 422
		[Token(Token = "0x20001A6")]
		[Serializable]
		private class PathListComparer : IComparer
		{
			// Token: 0x06000918 RID: 2328 RVA: 0x00005388 File Offset: 0x00003588
			[Token(Token = "0x6000918")]
			[Address(RVA = "0x741CE0", Offset = "0x7410E0", VA = "0x10741CE0", Slot = "4")]
			int IComparer.Compare(object ol, object or)
			{
				return 0;
			}

			// Token: 0x06000919 RID: 2329 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000919")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public PathListComparer()
			{
			}

			// Token: 0x0600091A RID: 2330 RVA: 0x00002053 File Offset: 0x00000253
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x600091A")]
			[Address(RVA = "0x741E20", Offset = "0x741220", VA = "0x10741E20")]
			static PathListComparer()
			{
			}

			// Token: 0x04000660 RID: 1632
			[Token(Token = "0x4000660")]
			internal static readonly PathList.PathListComparer StaticInstance;
		}
	}
}
