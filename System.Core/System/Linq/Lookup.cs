using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq
{
	/// <summary>Represents a collection of keys each mapped to one or more values.</summary>
	/// <typeparam name="TKey">The type of the keys in the <see cref="T:System.Linq.Lookup`2" />.</typeparam>
	/// <typeparam name="TElement">The type of the elements of each <see cref="T:System.Collections.Generic.IEnumerable`1" /> value in the <see cref="T:System.Linq.Lookup`2" />.</typeparam>
	// Token: 0x0200002D RID: 45
	[Token(Token = "0x200002D")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public class Lookup<TKey, TElement> : IEnumerable<IGrouping<TKey, TElement>>, IEnumerable
	{
		// Token: 0x06000128 RID: 296 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000128")]
		[Address(RVA = "0x5A1F10", Offset = "0x5A1310", VA = "0x105A1F10")]
		internal static Lookup<TKey, TElement> Create<TSource>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer)
		{
			return null;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000129")]
		[Address(RVA = "0xAF32E0", Offset = "0xAF26E0", VA = "0x10AF32E0")]
		private Lookup(IEqualityComparer<TKey> comparer)
		{
		}

		/// <summary>Returns a generic enumerator that iterates through the <see cref="T:System.Linq.Lookup`2" />.</summary>
		/// <returns>An enumerator for the <see cref="T:System.Linq.Lookup`2" />.</returns>
		// Token: 0x0600012A RID: 298 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600012A")]
		[Address(RVA = "0xAF2EA0", Offset = "0xAF22A0", VA = "0x10AF2EA0", Slot = "4")]
		public IEnumerator<IGrouping<TKey, TElement>> GetEnumerator()
		{
			return null;
		}

		/// <summary>Returns an enumerator that iterates through the <see cref="T:System.Linq.Lookup`2" />. This class cannot be inherited.</summary>
		/// <returns>An enumerator for the <see cref="T:System.Linq.Lookup`2" />.</returns>
		// Token: 0x0600012B RID: 299 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600012B")]
		[Address(RVA = "0xAF32B0", Offset = "0xAF26B0", VA = "0x10AF32B0", Slot = "5")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00002550 File Offset: 0x00000750
		[Token(Token = "0x600012C")]
		[Address(RVA = "0xAF3110", Offset = "0xAF2510", VA = "0x10AF3110")]
		internal int InternalGetHashCode(TKey key)
		{
			return 0;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600012D")]
		[Address(RVA = "0xAF2F00", Offset = "0xAF2300", VA = "0x10AF2F00")]
		internal Lookup<TKey, TElement>.Grouping GetGrouping(TKey key, bool create)
		{
			return null;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600012E")]
		[Address(RVA = "0xAF3170", Offset = "0xAF2570", VA = "0x10AF3170")]
		private void Resize()
		{
		}

		// Token: 0x0400006D RID: 109
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400006D")]
		private IEqualityComparer<TKey> comparer;

		// Token: 0x0400006E RID: 110
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400006E")]
		private Lookup<TKey, TElement>.Grouping[] groupings;

		// Token: 0x0400006F RID: 111
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400006F")]
		private Lookup<TKey, TElement>.Grouping lastGrouping;

		// Token: 0x04000070 RID: 112
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000070")]
		private int count;

		// Token: 0x0200002E RID: 46
		[Token(Token = "0x200002E")]
		internal class Grouping : IGrouping<TKey, TElement>, IEnumerable<TElement>, IEnumerable, IList<TElement>, ICollection<TElement>
		{
			// Token: 0x0600012F RID: 303 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600012F")]
			[Address(RVA = "0xAF1DE0", Offset = "0xAF11E0", VA = "0x10AF1DE0")]
			internal void Add(TElement element)
			{
			}

			// Token: 0x06000130 RID: 304 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000130")]
			[Address(RVA = "0xAF1EA0", Offset = "0xAF12A0", VA = "0x10AF1EA0", Slot = "4")]
			public IEnumerator<TElement> GetEnumerator()
			{
				return null;
			}

			// Token: 0x06000131 RID: 305 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000131")]
			[Address(RVA = "0xAF1CF0", Offset = "0xAF10F0", VA = "0x10AF1CF0", Slot = "5")]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}

			// Token: 0x17000023 RID: 35
			// (get) Token: 0x06000132 RID: 306 RVA: 0x00002568 File Offset: 0x00000768
			[Token(Token = "0x17000023")]
			int ICollection<!1>.Count
			{
				[Token(Token = "0x6000132")]
				[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "11")]
				get
				{
					return 0;
				}
			}

			// Token: 0x17000024 RID: 36
			// (get) Token: 0x06000133 RID: 307 RVA: 0x00002580 File Offset: 0x00000780
			[Token(Token = "0x17000024")]
			bool ICollection<!1>.IsReadOnly
			{
				[Token(Token = "0x6000133")]
				[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "12")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x06000134 RID: 308 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000134")]
			[Address(RVA = "0xAF1F00", Offset = "0xAF1300", VA = "0x10AF1F00", Slot = "13")]
			void ICollection<!1>.Add(TElement item)
			{
			}

			// Token: 0x06000135 RID: 309 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000135")]
			[Address(RVA = "0xAF1F40", Offset = "0xAF1340", VA = "0x10AF1F40", Slot = "14")]
			void ICollection<!1>.Clear()
			{
			}

			// Token: 0x06000136 RID: 310 RVA: 0x00002598 File Offset: 0x00000798
			[Token(Token = "0x6000136")]
			[Address(RVA = "0xAF1F80", Offset = "0xAF1380", VA = "0x10AF1F80", Slot = "15")]
			bool ICollection<!1>.Contains(TElement item)
			{
				return default(bool);
			}

			// Token: 0x06000137 RID: 311 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000137")]
			[Address(RVA = "0xAF1FB0", Offset = "0xAF13B0", VA = "0x10AF1FB0", Slot = "16")]
			void ICollection<!1>.CopyTo(TElement[] array, int arrayIndex)
			{
			}

			// Token: 0x06000138 RID: 312 RVA: 0x000025B0 File Offset: 0x000007B0
			[Token(Token = "0x6000138")]
			[Address(RVA = "0xAF1FD0", Offset = "0xAF13D0", VA = "0x10AF1FD0", Slot = "17")]
			bool ICollection<!1>.Remove(TElement item)
			{
				return default(bool);
			}

			// Token: 0x06000139 RID: 313 RVA: 0x000025C8 File Offset: 0x000007C8
			[Token(Token = "0x6000139")]
			[Address(RVA = "0xAF2010", Offset = "0xAF1410", VA = "0x10AF2010", Slot = "8")]
			int IList<!1>.IndexOf(TElement item)
			{
				return 0;
			}

			// Token: 0x0600013A RID: 314 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600013A")]
			[Address(RVA = "0xAF2040", Offset = "0xAF1440", VA = "0x10AF2040", Slot = "9")]
			void IList<!1>.Insert(int index, TElement item)
			{
			}

			// Token: 0x0600013B RID: 315 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600013B")]
			[Address(RVA = "0xAF2080", Offset = "0xAF1480", VA = "0x10AF2080", Slot = "10")]
			void IList<!1>.RemoveAt(int index)
			{
			}

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x0600013C RID: 316 RVA: 0x00002050 File Offset: 0x00000250
			// (set) Token: 0x0600013D RID: 317 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x17000025")]
			TElement IList<!1>.Item
			{
				[Token(Token = "0x600013C")]
				[Address(RVA = "0xAF20C0", Offset = "0xAF14C0", VA = "0x10AF20C0", Slot = "6")]
				get
				{
					return null;
				}
				[Token(Token = "0x600013D")]
				[Address(RVA = "0xAF2140", Offset = "0xAF1540", VA = "0x10AF2140", Slot = "7")]
				set
				{
				}
			}

			// Token: 0x0600013E RID: 318 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600013E")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public Grouping()
			{
			}

			// Token: 0x04000071 RID: 113
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000071")]
			internal TKey key;

			// Token: 0x04000072 RID: 114
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000072")]
			internal int hashCode;

			// Token: 0x04000073 RID: 115
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000073")]
			internal TElement[] elements;

			// Token: 0x04000074 RID: 116
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000074")]
			internal int count;

			// Token: 0x04000075 RID: 117
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000075")]
			internal Lookup<TKey, TElement>.Grouping hashNext;

			// Token: 0x04000076 RID: 118
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000076")]
			internal Lookup<TKey, TElement>.Grouping next;

			// Token: 0x0200002F RID: 47
			[Token(Token = "0x200002F")]
			[CompilerGenerated]
			private sealed class <GetEnumerator>d__7 : IEnumerator<TElement>, IDisposable, IEnumerator
			{
				// Token: 0x0600013F RID: 319 RVA: 0x00002053 File Offset: 0x00000253
				[Token(Token = "0x600013F")]
				[Address(RVA = "0x3B9630", Offset = "0x3B8A30", VA = "0x103B9630")]
				[DebuggerHidden]
				public <GetEnumerator>d__7(int <>1__state)
				{
				}

				// Token: 0x06000140 RID: 320 RVA: 0x00002053 File Offset: 0x00000253
				[Token(Token = "0x6000140")]
				[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
				[DebuggerHidden]
				void IDisposable.Dispose()
				{
				}

				// Token: 0x06000141 RID: 321 RVA: 0x000025E0 File Offset: 0x000007E0
				[Token(Token = "0x6000141")]
				[Address(RVA = "0xAF7430", Offset = "0xAF6830", VA = "0x10AF7430", Slot = "6")]
				private bool MoveNext()
				{
					return default(bool);
				}

				// Token: 0x17000026 RID: 38
				// (get) Token: 0x06000142 RID: 322 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x17000026")]
				TElement IEnumerator<!1>.Current
				{
					[Token(Token = "0x6000142")]
					[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
					[DebuggerHidden]
					get
					{
						return null;
					}
				}

				// Token: 0x06000143 RID: 323 RVA: 0x00002053 File Offset: 0x00000253
				[Token(Token = "0x6000143")]
				[Address(RVA = "0xAF74A0", Offset = "0xAF68A0", VA = "0x10AF74A0", Slot = "8")]
				[DebuggerHidden]
				void IEnumerator.Reset()
				{
				}

				// Token: 0x17000027 RID: 39
				// (get) Token: 0x06000144 RID: 324 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x17000027")]
				object IEnumerator.Current
				{
					[Token(Token = "0x6000144")]
					[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
					[DebuggerHidden]
					get
					{
						return null;
					}
				}

				// Token: 0x04000077 RID: 119
				[FieldOffset(Offset = "0x0")]
				[Token(Token = "0x4000077")]
				private int <>1__state;

				// Token: 0x04000078 RID: 120
				[FieldOffset(Offset = "0x0")]
				[Token(Token = "0x4000078")]
				private TElement <>2__current;

				// Token: 0x04000079 RID: 121
				[FieldOffset(Offset = "0x0")]
				[Token(Token = "0x4000079")]
				public Lookup<TKey, TElement>.Grouping <>4__this;

				// Token: 0x0400007A RID: 122
				[FieldOffset(Offset = "0x0")]
				[Token(Token = "0x400007A")]
				private int <i>5__1;
			}
		}

		// Token: 0x02000030 RID: 48
		[Token(Token = "0x2000030")]
		[CompilerGenerated]
		private sealed class <GetEnumerator>d__12 : IEnumerator<IGrouping<TKey, TElement>>, IDisposable, IEnumerator
		{
			// Token: 0x06000145 RID: 325 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000145")]
			[Address(RVA = "0x3B9630", Offset = "0x3B8A30", VA = "0x103B9630")]
			[DebuggerHidden]
			public <GetEnumerator>d__12(int <>1__state)
			{
			}

			// Token: 0x06000146 RID: 326 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000146")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06000147 RID: 327 RVA: 0x000025F8 File Offset: 0x000007F8
			[Token(Token = "0x6000147")]
			[Address(RVA = "0xAF7210", Offset = "0xAF6610", VA = "0x10AF7210", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000028 RID: 40
			// (get) Token: 0x06000148 RID: 328 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000028")]
			IGrouping<TKey, TElement> IEnumerator<IGrouping<!0, !1>>.Current
			{
				[Token(Token = "0x6000148")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000149 RID: 329 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000149")]
			[Address(RVA = "0xAF7270", Offset = "0xAF6670", VA = "0x10AF7270", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000029 RID: 41
			// (get) Token: 0x0600014A RID: 330 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000029")]
			object IEnumerator.Current
			{
				[Token(Token = "0x600014A")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0400007B RID: 123
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400007B")]
			private int <>1__state;

			// Token: 0x0400007C RID: 124
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400007C")]
			private IGrouping<TKey, TElement> <>2__current;

			// Token: 0x0400007D RID: 125
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400007D")]
			public Lookup<TKey, TElement> <>4__this;

			// Token: 0x0400007E RID: 126
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400007E")]
			private Lookup<TKey, TElement>.Grouping <g>5__1;
		}
	}
}
