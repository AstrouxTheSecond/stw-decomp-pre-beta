using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000080 RID: 128
	[Token(Token = "0x2000080")]
	internal sealed class Listeners<TElem> where TElem : class
	{
		// Token: 0x060006CB RID: 1739 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006CB")]
		[Address(RVA = "0xF88230", Offset = "0xF87630", VA = "0x10F88230")]
		internal Listeners(int ObjectID, Listeners<TElem>.Func<TElem, bool> notifyFilter)
		{
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x000044B4 File Offset: 0x000026B4
		[Token(Token = "0x170000FF")]
		internal bool HasListeners
		{
			[Token(Token = "0x60006CC")]
			[Address(RVA = "0xF882A0", Offset = "0xF876A0", VA = "0x10F882A0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006CD")]
		[Address(RVA = "0x6F3650", Offset = "0x6F2A50", VA = "0x106F3650")]
		internal void Add(TElem listener)
		{
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x000044CC File Offset: 0x000026CC
		[Token(Token = "0x60006CE")]
		[Address(RVA = "0xF88120", Offset = "0xF87520", VA = "0x10F88120")]
		internal int IndexOfReference(TElem listener)
		{
			return 0;
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006CF")]
		[Address(RVA = "0xF881A0", Offset = "0xF875A0", VA = "0x10F881A0")]
		internal void Remove(TElem listener)
		{
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006D0")]
		[Address(RVA = "0x5D16B0", Offset = "0x5D0AB0", VA = "0x105D16B0")]
		internal void Notify<T1, T2, T3>(T1 arg1, T2 arg2, T3 arg3, Listeners<TElem>.Action<TElem, T1, T2, T3> action)
		{
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006D1")]
		[Address(RVA = "0xF88140", Offset = "0xF87540", VA = "0x10F88140")]
		private void RemoveNullListeners(int nullIndex)
		{
		}

		// Token: 0x04000297 RID: 663
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000297")]
		private readonly List<TElem> _listeners;

		// Token: 0x04000298 RID: 664
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000298")]
		private readonly Listeners<TElem>.Func<TElem, bool> _filter;

		// Token: 0x04000299 RID: 665
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000299")]
		private readonly int _objectID;

		// Token: 0x0400029A RID: 666
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400029A")]
		private int _listenerReaderCount;

		// Token: 0x02000081 RID: 129
		// (Invoke) Token: 0x060006D3 RID: 1747
		[Token(Token = "0x2000081")]
		internal delegate void Action<T1, T2, T3, T4>(T1 arg1, T2 arg2, T3 arg3, T4 arg4);

		// Token: 0x02000082 RID: 130
		// (Invoke) Token: 0x060006D7 RID: 1751
		[Token(Token = "0x2000082")]
		internal delegate TResult Func<T1, TResult>(T1 arg1);
	}
}
