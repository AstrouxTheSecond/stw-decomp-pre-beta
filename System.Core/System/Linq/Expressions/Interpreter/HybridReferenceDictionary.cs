using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000240 RID: 576
	[Token(Token = "0x2000240")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal class HybridReferenceDictionary<TKey, TValue> where TKey : class
	{
		// Token: 0x06000ACF RID: 2767 RVA: 0x00005E98 File Offset: 0x00004098
		[Token(Token = "0x6000ACF")]
		[Address(RVA = "0xAF2350", Offset = "0xAF1750", VA = "0x10AF2350")]
		public bool TryGetValue(TKey key, out TValue value)
		{
			return default(bool);
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AD0")]
		[Address(RVA = "0xAF22D0", Offset = "0xAF16D0", VA = "0x10AF22D0")]
		public void Remove(TKey key)
		{
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x00005EB0 File Offset: 0x000040B0
		[Token(Token = "0x6000AD1")]
		[Address(RVA = "0xAF2180", Offset = "0xAF1580", VA = "0x10AF2180")]
		public bool ContainsKey(TKey key)
		{
			return default(bool);
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AD2")]
		[Address(RVA = "0xAF2250", Offset = "0xAF1650", VA = "0x10AF2250")]
		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			return null;
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AD3")]
		[Address(RVA = "0xAF21F0", Offset = "0xAF15F0", VA = "0x10AF21F0")]
		private IEnumerator<KeyValuePair<TKey, TValue>> GetEnumeratorWorker()
		{
			return null;
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000AD4 RID: 2772 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000AD5 RID: 2773 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000241")]
		public TValue Item
		{
			[Token(Token = "0x6000AD4")]
			[Address(RVA = "0xAF23E0", Offset = "0xAF17E0", VA = "0x10AF23E0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000AD5")]
			[Address(RVA = "0xAF2470", Offset = "0xAF1870", VA = "0x10AF2470")]
			set
			{
			}
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AD6")]
		[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
		public HybridReferenceDictionary()
		{
		}

		// Token: 0x040003E8 RID: 1000
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003E8")]
		private KeyValuePair<TKey, TValue>[] _keysAndValues;

		// Token: 0x040003E9 RID: 1001
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003E9")]
		private Dictionary<TKey, TValue> _dict;

		// Token: 0x02000241 RID: 577
		[Token(Token = "0x2000241")]
		[CompilerGenerated]
		private sealed class <GetEnumeratorWorker>d__7 : IEnumerator<KeyValuePair<TKey, TValue>>, IDisposable, IEnumerator
		{
			// Token: 0x06000AD7 RID: 2775 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000AD7")]
			[Address(RVA = "0x3B9630", Offset = "0x3B8A30", VA = "0x103B9630")]
			[DebuggerHidden]
			public <GetEnumeratorWorker>d__7(int <>1__state)
			{
			}

			// Token: 0x06000AD8 RID: 2776 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000AD8")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06000AD9 RID: 2777 RVA: 0x00005EC8 File Offset: 0x000040C8
			[Token(Token = "0x6000AD9")]
			[Address(RVA = "0xAF74F0", Offset = "0xAF68F0", VA = "0x10AF74F0", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000242 RID: 578
			// (get) Token: 0x06000ADA RID: 2778 RVA: 0x00005EE0 File Offset: 0x000040E0
			[Token(Token = "0x17000242")]
			KeyValuePair<TKey, TValue> IEnumerator<KeyValuePair<!0, !1>>.Current
			{
				[Token(Token = "0x6000ADA")]
				[Address(RVA = "0x436C30", Offset = "0x436030", VA = "0x10436C30", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return default(KeyValuePair<TKey, TValue>);
				}
			}

			// Token: 0x06000ADB RID: 2779 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000ADB")]
			[Address(RVA = "0xAF7590", Offset = "0xAF6990", VA = "0x10AF7590", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000243 RID: 579
			// (get) Token: 0x06000ADC RID: 2780 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000243")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000ADC")]
				[Address(RVA = "0xAF75E0", Offset = "0xAF69E0", VA = "0x10AF75E0", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x040003EA RID: 1002
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40003EA")]
			private int <>1__state;

			// Token: 0x040003EB RID: 1003
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40003EB")]
			private KeyValuePair<TKey, TValue> <>2__current;

			// Token: 0x040003EC RID: 1004
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40003EC")]
			public HybridReferenceDictionary<TKey, TValue> <>4__this;

			// Token: 0x040003ED RID: 1005
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40003ED")]
			private int <i>5__1;
		}
	}
}
