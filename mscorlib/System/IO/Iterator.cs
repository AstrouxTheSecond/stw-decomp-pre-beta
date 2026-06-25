using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.IO
{
	// Token: 0x0200027B RID: 635
	[Token(Token = "0x200027B")]
	internal abstract class Iterator<TSource> : IEnumerable<!0>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		// Token: 0x06001644 RID: 5700 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001644")]
		[Address(RVA = "0xAF2E60", Offset = "0xAF2260", VA = "0x10AF2E60")]
		public Iterator()
		{
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06001645 RID: 5701 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000297")]
		public TSource Current
		{
			[Token(Token = "0x6001645")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001646 RID: 5702
		[Token(Token = "0x6001646")]
		[Address(Slot = "11")]
		protected abstract Iterator<TSource> Clone();

		// Token: 0x06001647 RID: 5703 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001647")]
		[Address(RVA = "0xE391D0", Offset = "0xE385D0", VA = "0x10E391D0", Slot = "7")]
		public void Dispose()
		{
		}

		// Token: 0x06001648 RID: 5704 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001648")]
		[Address(RVA = "0xAF2B10", Offset = "0xAF1F10", VA = "0x10AF2B10", Slot = "12")]
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001649")]
		[Address(RVA = "0xAF2B50", Offset = "0xAF1F50", VA = "0x10AF2B50", Slot = "4")]
		public IEnumerator<TSource> GetEnumerator()
		{
			return null;
		}

		// Token: 0x0600164A RID: 5706
		[Token(Token = "0x600164A")]
		[Address(Slot = "13")]
		public abstract bool MoveNext();

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x0600164B RID: 5707 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000298")]
		object IEnumerator.Current
		{
			[Token(Token = "0x600164B")]
			[Address(RVA = "0xAF6030", Offset = "0xAF5430", VA = "0x10AF6030", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600164C")]
		[Address(RVA = "0x873840", Offset = "0x872C40", VA = "0x10873840", Slot = "5")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600164D")]
		[Address(RVA = "0xE39240", Offset = "0xE38640", VA = "0x10E39240", Slot = "10")]
		void IEnumerator.Reset()
		{
		}

		// Token: 0x04000BA5 RID: 2981
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BA5")]
		private int threadId;

		// Token: 0x04000BA6 RID: 2982
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BA6")]
		internal int state;

		// Token: 0x04000BA7 RID: 2983
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BA7")]
		internal TSource current;
	}
}
