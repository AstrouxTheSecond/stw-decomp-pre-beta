using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq
{
	// Token: 0x02000034 RID: 52
	[Token(Token = "0x2000034")]
	internal abstract class OrderedEnumerable<TElement> : IOrderedEnumerable<TElement>, IEnumerable<TElement>, IEnumerable
	{
		// Token: 0x06000153 RID: 339 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000153")]
		[Address(RVA = "0xAF5FD0", Offset = "0xAF53D0", VA = "0x10AF5FD0", Slot = "5")]
		public IEnumerator<TElement> GetEnumerator()
		{
			return null;
		}

		// Token: 0x06000154 RID: 340
		[Token(Token = "0x6000154")]
		[Address(Slot = "7")]
		internal abstract EnumerableSorter<TElement> GetEnumerableSorter(EnumerableSorter<TElement> next);

		// Token: 0x06000155 RID: 341 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000155")]
		[Address(RVA = "0xAF6030", Offset = "0xAF5430", VA = "0x10AF6030", Slot = "6")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000156")]
		[Address(RVA = "0x5A95D0", Offset = "0x5A89D0", VA = "0x105A95D0", Slot = "4")]
		IOrderedEnumerable<TElement> IOrderedEnumerable<!0>.CreateOrderedEnumerable<TKey>(Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending)
		{
			return null;
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000157")]
		[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
		protected OrderedEnumerable()
		{
		}

		// Token: 0x0400008B RID: 139
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400008B")]
		internal IEnumerable<TElement> source;

		// Token: 0x02000035 RID: 53
		[Token(Token = "0x2000035")]
		[CompilerGenerated]
		private sealed class <GetEnumerator>d__1 : IEnumerator<TElement>, IDisposable, IEnumerator
		{
			// Token: 0x06000158 RID: 344 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000158")]
			[Address(RVA = "0x3B9630", Offset = "0x3B8A30", VA = "0x103B9630")]
			[DebuggerHidden]
			public <GetEnumerator>d__1(int <>1__state)
			{
			}

			// Token: 0x06000159 RID: 345 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000159")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x0600015A RID: 346 RVA: 0x00002658 File Offset: 0x00000858
			[Token(Token = "0x600015A")]
			[Address(RVA = "0xAF72C0", Offset = "0xAF66C0", VA = "0x10AF72C0", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x1700002A RID: 42
			// (get) Token: 0x0600015B RID: 347 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700002A")]
			TElement IEnumerator<!0>.Current
			{
				[Token(Token = "0x600015B")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0600015C RID: 348 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600015C")]
			[Address(RVA = "0xAF73E0", Offset = "0xAF67E0", VA = "0x10AF73E0", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x1700002B RID: 43
			// (get) Token: 0x0600015D RID: 349 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700002B")]
			object IEnumerator.Current
			{
				[Token(Token = "0x600015D")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0400008C RID: 140
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400008C")]
			private int <>1__state;

			// Token: 0x0400008D RID: 141
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400008D")]
			private TElement <>2__current;

			// Token: 0x0400008E RID: 142
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400008E")]
			public OrderedEnumerable<TElement> <>4__this;

			// Token: 0x0400008F RID: 143
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400008F")]
			private Buffer<TElement> <buffer>5__1;

			// Token: 0x04000090 RID: 144
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000090")]
			private int[] <map>5__2;

			// Token: 0x04000091 RID: 145
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000091")]
			private int <i>5__3;
		}
	}
}
