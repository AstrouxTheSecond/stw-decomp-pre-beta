using System;
using Cpp2IlInjected;

namespace System.Collections
{
	// Token: 0x02000552 RID: 1362
	[Token(Token = "0x2000552")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	[Serializable]
	internal sealed class EmptyReadOnlyDictionaryInternal : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x060027EF RID: 10223 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027EF")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public EmptyReadOnlyDictionaryInternal()
		{
		}

		// Token: 0x060027F0 RID: 10224 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60027F0")]
		[Address(RVA = "0x731510", Offset = "0x730910", VA = "0x10731510", Slot = "17")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x060027F1 RID: 10225 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027F1")]
		[Address(RVA = "0x731340", Offset = "0x730740", VA = "0x10731340", Slot = "14")]
		public void CopyTo(Array array, int index)
		{
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x060027F2 RID: 10226 RVA: 0x00015A80 File Offset: 0x00013C80
		[Token(Token = "0x170005DD")]
		public int Count
		{
			[Token(Token = "0x60027F2")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "15")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x060027F3 RID: 10227 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005DE")]
		public object SyncRoot
		{
			[Token(Token = "0x60027F3")]
			[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "16")]
			get
			{
				return null;
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x060027F4 RID: 10228 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060027F5 RID: 10229 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005DF")]
		public object Item
		{
			[Token(Token = "0x60027F4")]
			[Address(RVA = "0x731550", Offset = "0x730950", VA = "0x10731550", Slot = "4")]
			get
			{
				return null;
			}
			[Token(Token = "0x60027F5")]
			[Address(RVA = "0x731660", Offset = "0x730A60", VA = "0x10731660", Slot = "5")]
			set
			{
			}
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x060027F6 RID: 10230 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005E0")]
		public ICollection Keys
		{
			[Token(Token = "0x60027F6")]
			[Address(RVA = "0x7315C0", Offset = "0x7309C0", VA = "0x107315C0", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x060027F7 RID: 10231 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005E1")]
		public ICollection Values
		{
			[Token(Token = "0x60027F7")]
			[Address(RVA = "0x731610", Offset = "0x730A10", VA = "0x10731610", Slot = "7")]
			get
			{
				return null;
			}
		}

		// Token: 0x060027F8 RID: 10232 RVA: 0x00015A98 File Offset: 0x00013C98
		[Token(Token = "0x60027F8")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "8")]
		public bool Contains(object key)
		{
			return default(bool);
		}

		// Token: 0x060027F9 RID: 10233 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027F9")]
		[Address(RVA = "0x731180", Offset = "0x730580", VA = "0x10731180", Slot = "9")]
		public void Add(object key, object value)
		{
		}

		// Token: 0x060027FA RID: 10234 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027FA")]
		[Address(RVA = "0x7312E0", Offset = "0x7306E0", VA = "0x107312E0", Slot = "10")]
		public void Clear()
		{
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x060027FB RID: 10235 RVA: 0x00015AB0 File Offset: 0x00013CB0
		[Token(Token = "0x170005E2")]
		public bool IsReadOnly
		{
			[Token(Token = "0x60027FB")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "11")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060027FC RID: 10236 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60027FC")]
		[Address(RVA = "0x731470", Offset = "0x730870", VA = "0x10731470", Slot = "12")]
		public IDictionaryEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x060027FD RID: 10237 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027FD")]
		[Address(RVA = "0x7314B0", Offset = "0x7308B0", VA = "0x107314B0", Slot = "13")]
		public void Remove(object key)
		{
		}

		// Token: 0x02000553 RID: 1363
		[Token(Token = "0x2000553")]
		private sealed class NodeEnumerator : IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x060027FE RID: 10238 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60027FE")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public NodeEnumerator()
			{
			}

			// Token: 0x060027FF RID: 10239 RVA: 0x00015AC8 File Offset: 0x00013CC8
			[Token(Token = "0x60027FF")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "7")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x170005E3 RID: 1507
			// (get) Token: 0x06002800 RID: 10240 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170005E3")]
			public object Current
			{
				[Token(Token = "0x6002800")]
				[Address(RVA = "0x736000", Offset = "0x735400", VA = "0x10736000", Slot = "8")]
				get
				{
					return null;
				}
			}

			// Token: 0x06002801 RID: 10241 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002801")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "9")]
			public void Reset()
			{
			}

			// Token: 0x170005E4 RID: 1508
			// (get) Token: 0x06002802 RID: 10242 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170005E4")]
			public object Key
			{
				[Token(Token = "0x6002802")]
				[Address(RVA = "0x7361C0", Offset = "0x7355C0", VA = "0x107361C0", Slot = "4")]
				get
				{
					return null;
				}
			}

			// Token: 0x170005E5 RID: 1509
			// (get) Token: 0x06002803 RID: 10243 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170005E5")]
			public object Value
			{
				[Token(Token = "0x6002803")]
				[Address(RVA = "0x736290", Offset = "0x735690", VA = "0x10736290", Slot = "5")]
				get
				{
					return null;
				}
			}

			// Token: 0x170005E6 RID: 1510
			// (get) Token: 0x06002804 RID: 10244 RVA: 0x00015AE0 File Offset: 0x00013CE0
			[Token(Token = "0x170005E6")]
			public DictionaryEntry Entry
			{
				[Token(Token = "0x6002804")]
				[Address(RVA = "0x7360F0", Offset = "0x7354F0", VA = "0x107360F0", Slot = "6")]
				get
				{
					return default(DictionaryEntry);
				}
			}
		}
	}
}
