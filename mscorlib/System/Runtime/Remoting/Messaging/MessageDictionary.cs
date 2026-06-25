using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004CC RID: 1228
	[Token(Token = "0x20004CC")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	[Serializable]
	internal class MessageDictionary : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x060025C6 RID: 9670 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025C6")]
		[Address(RVA = "0x2B2780", Offset = "0x2B1B80", VA = "0x102B2780")]
		public MessageDictionary(IMethodMessage message)
		{
		}

		// Token: 0x060025C7 RID: 9671 RVA: 0x00015078 File Offset: 0x00013278
		[Token(Token = "0x60025C7")]
		[Address(RVA = "0x5F3950", Offset = "0x5F2D50", VA = "0x105F3950")]
		internal bool HasUserData()
		{
			return default(bool);
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x060025C8 RID: 9672 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000566")]
		internal IDictionary InternalDictionary
		{
			[Token(Token = "0x60025C8")]
			[Address(RVA = "0x5F3E30", Offset = "0x5F3230", VA = "0x105F3E30")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000567 RID: 1383
		// (set) Token: 0x060025C9 RID: 9673 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000567")]
		public string[] MethodKeys
		{
			[Token(Token = "0x60025C9")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			set
			{
			}
		}

		// Token: 0x060025CA RID: 9674 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60025CA")]
		[Address(RVA = "0x5F3320", Offset = "0x5F2720", VA = "0x105F3320", Slot = "18")]
		protected virtual IDictionary AllocInternalProperties()
		{
			return null;
		}

		// Token: 0x060025CB RID: 9675 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60025CB")]
		[Address(RVA = "0x5F3640", Offset = "0x5F2A40", VA = "0x105F3640")]
		public IDictionary GetInternalProperties()
		{
			return null;
		}

		// Token: 0x060025CC RID: 9676 RVA: 0x00015090 File Offset: 0x00013290
		[Token(Token = "0x60025CC")]
		[Address(RVA = "0x5F3A00", Offset = "0x5F2E00", VA = "0x105F3A00")]
		private bool IsOverridenKey(string key)
		{
			return default(bool);
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x060025CD RID: 9677 RVA: 0x000150A8 File Offset: 0x000132A8
		[Token(Token = "0x17000568")]
		public bool IsReadOnly
		{
			[Token(Token = "0x60025CD")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "11")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x060025CE RID: 9678 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060025CF RID: 9679 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000569")]
		public object Item
		{
			[Token(Token = "0x60025CE")]
			[Address(RVA = "0x5F3EC0", Offset = "0x5F32C0", VA = "0x105F3EC0", Slot = "4")]
			get
			{
				return null;
			}
			[Token(Token = "0x60025CF")]
			[Address(RVA = "0x5F3200", Offset = "0x5F2600", VA = "0x105F3200", Slot = "5")]
			set
			{
			}
		}

		// Token: 0x060025D0 RID: 9680 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60025D0")]
		[Address(RVA = "0x5F3670", Offset = "0x5F2A70", VA = "0x105F3670", Slot = "19")]
		protected virtual object GetMethodProperty(string key)
		{
			return null;
		}

		// Token: 0x060025D1 RID: 9681 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025D1")]
		[Address(RVA = "0x5F3B60", Offset = "0x5F2F60", VA = "0x105F3B60", Slot = "20")]
		protected virtual void SetMethodProperty(string key, object value)
		{
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x060025D2 RID: 9682 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700056A")]
		public ICollection Keys
		{
			[Token(Token = "0x60025D2")]
			[Address(RVA = "0x5F3FA0", Offset = "0x5F33A0", VA = "0x105F3FA0", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x060025D3 RID: 9683 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700056B")]
		public ICollection Values
		{
			[Token(Token = "0x60025D3")]
			[Address(RVA = "0x5F4260", Offset = "0x5F3660", VA = "0x105F4260", Slot = "7")]
			get
			{
				return null;
			}
		}

		// Token: 0x060025D4 RID: 9684 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025D4")]
		[Address(RVA = "0x5F3200", Offset = "0x5F2600", VA = "0x105F3200", Slot = "9")]
		public void Add(object key, object value)
		{
		}

		// Token: 0x060025D5 RID: 9685 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025D5")]
		[Address(RVA = "0x5F3370", Offset = "0x5F2770", VA = "0x105F3370", Slot = "10")]
		public void Clear()
		{
		}

		// Token: 0x060025D6 RID: 9686 RVA: 0x000150C0 File Offset: 0x000132C0
		[Token(Token = "0x60025D6")]
		[Address(RVA = "0x5F33B0", Offset = "0x5F27B0", VA = "0x105F33B0", Slot = "8")]
		public bool Contains(object key)
		{
			return default(bool);
		}

		// Token: 0x060025D7 RID: 9687 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025D7")]
		[Address(RVA = "0x5F3A70", Offset = "0x5F2E70", VA = "0x105F3A70", Slot = "13")]
		public void Remove(object key)
		{
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x060025D8 RID: 9688 RVA: 0x000150D8 File Offset: 0x000132D8
		[Token(Token = "0x1700056C")]
		public int Count
		{
			[Token(Token = "0x60025D8")]
			[Address(RVA = "0x5F3DC0", Offset = "0x5F31C0", VA = "0x105F3DC0", Slot = "15")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x060025D9 RID: 9689 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700056D")]
		public object SyncRoot
		{
			[Token(Token = "0x60025D9")]
			[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "16")]
			get
			{
				return null;
			}
		}

		// Token: 0x060025DA RID: 9690 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025DA")]
		[Address(RVA = "0x5F34F0", Offset = "0x5F28F0", VA = "0x105F34F0", Slot = "14")]
		public void CopyTo(Array array, int index)
		{
		}

		// Token: 0x060025DB RID: 9691 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60025DB")]
		[Address(RVA = "0x5F3D10", Offset = "0x5F3110", VA = "0x105F3D10", Slot = "17")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x060025DC RID: 9692 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60025DC")]
		[Address(RVA = "0x5F3590", Offset = "0x5F2990", VA = "0x105F3590", Slot = "12")]
		public IDictionaryEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x0400160E RID: 5646
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400160E")]
		private IDictionary _internalProperties;

		// Token: 0x0400160F RID: 5647
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400160F")]
		protected IMethodMessage _message;

		// Token: 0x04001610 RID: 5648
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001610")]
		private string[] _methodKeys;

		// Token: 0x04001611 RID: 5649
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001611")]
		private bool _ownProperties;

		// Token: 0x020004CD RID: 1229
		[Token(Token = "0x20004CD")]
		private class DictionaryEnumerator : IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x060025DD RID: 9693 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60025DD")]
			[Address(RVA = "0x5EEFA0", Offset = "0x5EE3A0", VA = "0x105EEFA0")]
			public DictionaryEnumerator(MessageDictionary methodDictionary)
			{
			}

			// Token: 0x1700056E RID: 1390
			// (get) Token: 0x060025DE RID: 9694 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700056E")]
			public object Current
			{
				[Token(Token = "0x60025DE")]
				[Address(RVA = "0x5EF020", Offset = "0x5EE420", VA = "0x105EF020", Slot = "8")]
				get
				{
					return null;
				}
			}

			// Token: 0x060025DF RID: 9695 RVA: 0x000150F0 File Offset: 0x000132F0
			[Token(Token = "0x60025DF")]
			[Address(RVA = "0x5EEE70", Offset = "0x5EE270", VA = "0x105EEE70", Slot = "7")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x060025E0 RID: 9696 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60025E0")]
			[Address(RVA = "0x5EEF50", Offset = "0x5EE350", VA = "0x105EEF50", Slot = "9")]
			public void Reset()
			{
			}

			// Token: 0x1700056F RID: 1391
			// (get) Token: 0x060025E1 RID: 9697 RVA: 0x00015108 File Offset: 0x00013308
			[Token(Token = "0x1700056F")]
			public DictionaryEntry Entry
			{
				[Token(Token = "0x60025E1")]
				[Address(RVA = "0x5EF070", Offset = "0x5EE470", VA = "0x105EF070", Slot = "6")]
				get
				{
					return default(DictionaryEntry);
				}
			}

			// Token: 0x17000570 RID: 1392
			// (get) Token: 0x060025E2 RID: 9698 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000570")]
			public object Key
			{
				[Token(Token = "0x60025E2")]
				[Address(RVA = "0x5EF1B0", Offset = "0x5EE5B0", VA = "0x105EF1B0", Slot = "4")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000571 RID: 1393
			// (get) Token: 0x060025E3 RID: 9699 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000571")]
			public object Value
			{
				[Token(Token = "0x60025E3")]
				[Address(RVA = "0x5EF1C0", Offset = "0x5EE5C0", VA = "0x105EF1C0", Slot = "5")]
				get
				{
					return null;
				}
			}

			// Token: 0x04001612 RID: 5650
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001612")]
			private MessageDictionary _methodDictionary;

			// Token: 0x04001613 RID: 5651
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4001613")]
			private IDictionaryEnumerator _hashtableEnum;

			// Token: 0x04001614 RID: 5652
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4001614")]
			private int _posMethod;
		}
	}
}
