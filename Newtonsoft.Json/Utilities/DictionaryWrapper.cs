using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000045 RID: 69
	[Token(Token = "0x2000045")]
	[Attribute(Name = "NullableAttribute", RVA = "0x1DCF0", Offset = "0x1D0F0")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x1DCF0", Offset = "0x1D0F0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x1DCF0", Offset = "0x1D0F0")]
	internal class DictionaryWrapper<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IWrappedDictionary, IDictionary, ICollection
	{
		// Token: 0x06000153 RID: 339 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000153")]
		[Address(RVA = "0x870230", Offset = "0x86F630", VA = "0x10870230")]
		public DictionaryWrapper(IDictionary dictionary)
		{
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000154")]
		[Address(RVA = "0x870290", Offset = "0x86F690", VA = "0x10870290")]
		public DictionaryWrapper(IDictionary<TKey, TValue> dictionary)
		{
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000155")]
		[Address(RVA = "0x8702F0", Offset = "0x86F6F0", VA = "0x108702F0")]
		public DictionaryWrapper(IReadOnlyDictionary<TKey, TValue> dictionary)
		{
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000156 RID: 342 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700004B")]
		internal IDictionary<TKey, TValue> GenericDictionary
		{
			[Token(Token = "0x6000156")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000157")]
		[Address(RVA = "0x86E910", Offset = "0x86DD10", VA = "0x1086E910", Slot = "9")]
		public void Add(TKey key, TValue value)
		{
		}

		// Token: 0x06000158 RID: 344 RVA: 0x000025F8 File Offset: 0x000007F8
		[Token(Token = "0x6000158")]
		[Address(RVA = "0x86EC40", Offset = "0x86E040", VA = "0x1086EC40", Slot = "8")]
		public bool ContainsKey(TKey key)
		{
			return default(bool);
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700004C")]
		public ICollection<TKey> Keys
		{
			[Token(Token = "0x6000159")]
			[Address(RVA = "0x870590", Offset = "0x86F990", VA = "0x10870590", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00002610 File Offset: 0x00000810
		[Token(Token = "0x600015A")]
		[Address(RVA = "0x86F5D0", Offset = "0x86E9D0", VA = "0x1086F5D0", Slot = "10")]
		public bool Remove(TKey key)
		{
			return default(bool);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00002628 File Offset: 0x00000828
		[Token(Token = "0x600015B")]
		[Address(RVA = "0x8700B0", Offset = "0x86F4B0", VA = "0x108700B0", Slot = "11")]
		public bool TryGetValue(TKey key, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] out TValue value)
		{
			return default(bool);
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600015C RID: 348 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700004D")]
		public ICollection<TValue> Values
		{
			[Token(Token = "0x600015C")]
			[Address(RVA = "0x8706C0", Offset = "0x86FAC0", VA = "0x108706C0", Slot = "7")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600015E RID: 350 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700004E")]
		public TValue Item
		{
			[Token(Token = "0x600015D")]
			[Address(RVA = "0x870490", Offset = "0x86F890", VA = "0x10870490", Slot = "4")]
			get
			{
				return null;
			}
			[Token(Token = "0x600015E")]
			[Address(RVA = "0x8707C0", Offset = "0x86FBC0", VA = "0x108707C0", Slot = "5")]
			set
			{
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600015F")]
		[Address(RVA = "0x86E9C0", Offset = "0x86DDC0", VA = "0x1086E9C0", Slot = "14")]
		public void Add([Attribute(Name = "NullableAttribute", RVA = "0x1E170", Offset = "0x1D570")] KeyValuePair<TKey, TValue> item)
		{
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000160")]
		[Address(RVA = "0x86EB80", Offset = "0x86DF80", VA = "0x1086EB80", Slot = "28")]
		public void Clear()
		{
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00002640 File Offset: 0x00000840
		[Token(Token = "0x6000161")]
		[Address(RVA = "0x86ED10", Offset = "0x86E110", VA = "0x1086ED10", Slot = "16")]
		public bool Contains([Attribute(Name = "NullableAttribute", RVA = "0x1E270", Offset = "0x1D670")] KeyValuePair<TKey, TValue> item)
		{
			return default(bool);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000162")]
		[Address(RVA = "0x86EE50", Offset = "0x86E250", VA = "0x1086EE50", Slot = "17")]
		public void CopyTo([Attribute(Name = "NullableAttribute", RVA = "0x1E3B0", Offset = "0x1D7B0")] KeyValuePair<TKey, TValue>[] array, int arrayIndex)
		{
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000163 RID: 355 RVA: 0x00002658 File Offset: 0x00000858
		[Token(Token = "0x1700004F")]
		public int Count
		{
			[Token(Token = "0x6000163")]
			[Address(RVA = "0x870350", Offset = "0x86F750", VA = "0x10870350", Slot = "33")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000164 RID: 356 RVA: 0x00002670 File Offset: 0x00000870
		[Token(Token = "0x17000050")]
		public bool IsReadOnly
		{
			[Token(Token = "0x6000164")]
			[Address(RVA = "0x8703F0", Offset = "0x86F7F0", VA = "0x108703F0", Slot = "29")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00002688 File Offset: 0x00000888
		[Token(Token = "0x6000165")]
		[Address(RVA = "0x86F4B0", Offset = "0x86E8B0", VA = "0x1086F4B0", Slot = "18")]
		public bool Remove([Attribute(Name = "NullableAttribute", RVA = "0x1E510", Offset = "0x1D910")] KeyValuePair<TKey, TValue> item)
		{
			return default(bool);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000166")]
		[Address(RVA = "0x86F170", Offset = "0x86E570", VA = "0x1086F170", Slot = "19")]
		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			return null;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000167")]
		[Address(RVA = "0x870080", Offset = "0x86F480", VA = "0x10870080", Slot = "20")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000168")]
		[Address(RVA = "0x86F880", Offset = "0x86EC80", VA = "0x1086F880", Slot = "27")]
		void IDictionary.Add(object key, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object value)
		{
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000169 RID: 361 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600016A RID: 362 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000051")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		object IDictionary.Item
		{
			[Token(Token = "0x6000169")]
			[Address(RVA = "0x86FC20", Offset = "0x86F020", VA = "0x1086FC20", Slot = "22")]
			get
			{
				return null;
			}
			[Token(Token = "0x600016A")]
			[Address(RVA = "0x86FF30", Offset = "0x86F330", VA = "0x1086FF30", Slot = "23")]
			[param: Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
			set
			{
			}
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600016B")]
		[Address(RVA = "0x86FB20", Offset = "0x86EF20", VA = "0x1086FB20", Slot = "30")]
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return null;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x000026A0 File Offset: 0x000008A0
		[Token(Token = "0x600016C")]
		[Address(RVA = "0x86F9D0", Offset = "0x86EDD0", VA = "0x1086F9D0", Slot = "26")]
		bool IDictionary.Contains(object key)
		{
			return default(bool);
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000052")]
		ICollection IDictionary.Keys
		{
			[Token(Token = "0x600016D")]
			[Address(RVA = "0x86FD70", Offset = "0x86F170", VA = "0x1086FD70", Slot = "24")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016E")]
		[Address(RVA = "0x86F3A0", Offset = "0x86E7A0", VA = "0x1086F3A0", Slot = "31")]
		public void Remove(object key)
		{
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600016F RID: 367 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000053")]
		ICollection IDictionary.Values
		{
			[Token(Token = "0x600016F")]
			[Address(RVA = "0x86FE50", Offset = "0x86F250", VA = "0x1086FE50", Slot = "25")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000170")]
		[Address(RVA = "0x86F6C0", Offset = "0x86EAC0", VA = "0x1086F6C0", Slot = "32")]
		void ICollection.CopyTo(Array array, int index)
		{
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000054")]
		object ICollection.SyncRoot
		{
			[Token(Token = "0x6000171")]
			[Address(RVA = "0x86F820", Offset = "0x86EC20", VA = "0x1086F820", Slot = "34")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000055")]
		public object UnderlyingDictionary
		{
			[Token(Token = "0x6000172")]
			[Address(RVA = "0x870690", Offset = "0x86FA90", VA = "0x10870690", Slot = "21")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000154 RID: 340
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000154")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		private readonly IDictionary _dictionary;

		// Token: 0x04000155 RID: 341
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000155")]
		[Attribute(Name = "NullableAttribute", RVA = "0x1DE40", Offset = "0x1D240")]
		private readonly IDictionary<TKey, TValue> _genericDictionary;

		// Token: 0x04000156 RID: 342
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000156")]
		[Attribute(Name = "NullableAttribute", RVA = "0x1DFB0", Offset = "0x1D3B0")]
		private readonly IReadOnlyDictionary<TKey, TValue> _readOnlyDictionary;

		// Token: 0x04000157 RID: 343
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000157")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		private object _syncRoot;

		// Token: 0x02000046 RID: 70
		[Token(Token = "0x2000046")]
		[Attribute(Name = "NullableAttribute", RVA = "0x1E7E0", Offset = "0x1DBE0")]
		private readonly struct DictionaryEnumerator<TEnumeratorKey, TEnumeratorValue> : IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x06000173 RID: 371 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000173")]
			[Address(RVA = "0x86E6B0", Offset = "0x86DAB0", VA = "0x1086E6B0")]
			public DictionaryEnumerator([Attribute(Name = "NullableAttribute", RVA = "0x1E930", Offset = "0x1DD30")] IEnumerator<KeyValuePair<TEnumeratorKey, TEnumeratorValue>> e)
			{
			}

			// Token: 0x17000056 RID: 86
			// (get) Token: 0x06000174 RID: 372 RVA: 0x000026B8 File Offset: 0x000008B8
			[Token(Token = "0x17000056")]
			public DictionaryEntry Entry
			{
				[Token(Token = "0x6000174")]
				[Address(RVA = "0x86E820", Offset = "0x86DC20", VA = "0x1086E820", Slot = "6")]
				get
				{
					return default(DictionaryEntry);
				}
			}

			// Token: 0x17000057 RID: 87
			// (get) Token: 0x06000175 RID: 373 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x17000057")]
			public object Key
			{
				[Token(Token = "0x6000175")]
				[Address(RVA = "0x86E8A0", Offset = "0x86DCA0", VA = "0x1086E8A0", Slot = "4")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000058 RID: 88
			// (get) Token: 0x06000176 RID: 374 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x17000058")]
			[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
			public object Value
			{
				[Token(Token = "0x6000176")]
				[Address(RVA = "0x86E8D0", Offset = "0x86DCD0", VA = "0x1086E8D0", Slot = "5")]
				[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000059 RID: 89
			// (get) Token: 0x06000177 RID: 375 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x17000059")]
			public object Current
			{
				[Token(Token = "0x6000177")]
				[Address(RVA = "0x86E6F0", Offset = "0x86DAF0", VA = "0x1086E6F0", Slot = "8")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000178 RID: 376 RVA: 0x000026D0 File Offset: 0x000008D0
			[Token(Token = "0x6000178")]
			[Address(RVA = "0x86E610", Offset = "0x86DA10", VA = "0x1086E610", Slot = "7")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x06000179 RID: 377 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000179")]
			[Address(RVA = "0x86E660", Offset = "0x86DA60", VA = "0x1086E660", Slot = "9")]
			public void Reset()
			{
			}

			// Token: 0x04000158 RID: 344
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000158")]
			[Attribute(Name = "NullableAttribute", RVA = "0x1E860", Offset = "0x1DC60")]
			private readonly IEnumerator<KeyValuePair<TEnumeratorKey, TEnumeratorValue>> _e;
		}

		// Token: 0x02000047 RID: 71
		[Token(Token = "0x2000047")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x0600017A RID: 378 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x600017A")]
			[Address(RVA = "0x880D00", Offset = "0x880100", VA = "0x10880D00")]
			static <>c()
			{
			}

			// Token: 0x0600017B RID: 379 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600017B")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c()
			{
			}

			// Token: 0x0600017C RID: 380 RVA: 0x000026E8 File Offset: 0x000008E8
			[Token(Token = "0x600017C")]
			[Address(RVA = "0x87A670", Offset = "0x879A70", VA = "0x1087A670")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal KeyValuePair<TKey, TValue> <GetEnumerator>b__29_0(DictionaryEntry de)
			{
				return default(KeyValuePair<TKey, TValue>);
			}

			// Token: 0x04000159 RID: 345
			[Token(Token = "0x4000159")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public static readonly DictionaryWrapper<TKey, TValue>.<>c <>9;

			// Token: 0x0400015A RID: 346
			[Token(Token = "0x400015A")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public static Func<DictionaryEntry, KeyValuePair<TKey, TValue>> <>9__29_0;
		}
	}
}
