using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005D9 RID: 1497
	[Token(Token = "0x20005D9")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal class EventPayload : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
		// Token: 0x06002B69 RID: 11113 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B69")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		internal EventPayload(List<string> payloadNames, List<object> payloadValues)
		{
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06002B6A RID: 11114 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170006A8")]
		public ICollection<string> Keys
		{
			[Token(Token = "0x6002B6A")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06002B6B RID: 11115 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170006A9")]
		public ICollection<object> Values
		{
			[Token(Token = "0x6002B6B")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
			get
			{
				return null;
			}
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06002B6C RID: 11116 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002B6D RID: 11117 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006AA")]
		public object Item
		{
			[Token(Token = "0x6002B6C")]
			[Address(RVA = "0x427650", Offset = "0x426A50", VA = "0x10427650", Slot = "4")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002B6D")]
			[Address(RVA = "0x427810", Offset = "0x426C10", VA = "0x10427810", Slot = "5")]
			set
			{
			}
		}

		// Token: 0x06002B6E RID: 11118 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B6E")]
		[Address(RVA = "0x427060", Offset = "0x426460", VA = "0x10427060", Slot = "9")]
		public void Add(string key, object value)
		{
		}

		// Token: 0x06002B6F RID: 11119 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B6F")]
		[Address(RVA = "0x427010", Offset = "0x426410", VA = "0x10427010", Slot = "14")]
		public void Add(KeyValuePair<string, object> payloadEntry)
		{
		}

		// Token: 0x06002B70 RID: 11120 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B70")]
		[Address(RVA = "0x4270B0", Offset = "0x4264B0", VA = "0x104270B0", Slot = "15")]
		public void Clear()
		{
		}

		// Token: 0x06002B71 RID: 11121 RVA: 0x000171A8 File Offset: 0x000153A8
		[Token(Token = "0x6002B71")]
		[Address(RVA = "0x427290", Offset = "0x426690", VA = "0x10427290", Slot = "16")]
		public bool Contains(KeyValuePair<string, object> entry)
		{
			return default(bool);
		}

		// Token: 0x06002B72 RID: 11122 RVA: 0x000171C0 File Offset: 0x000153C0
		[Token(Token = "0x6002B72")]
		[Address(RVA = "0x427100", Offset = "0x426500", VA = "0x10427100", Slot = "8")]
		public bool ContainsKey(string key)
		{
			return default(bool);
		}

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x06002B73 RID: 11123 RVA: 0x000171D8 File Offset: 0x000153D8
		[Token(Token = "0x170006AB")]
		public int Count
		{
			[Token(Token = "0x6002B73")]
			[Address(RVA = "0x427610", Offset = "0x426A10", VA = "0x10427610", Slot = "12")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x06002B74 RID: 11124 RVA: 0x000171F0 File Offset: 0x000153F0
		[Token(Token = "0x170006AC")]
		public bool IsReadOnly
		{
			[Token(Token = "0x6002B74")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "13")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06002B75 RID: 11125 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002B75")]
		[Address(RVA = "0x427320", Offset = "0x426720", VA = "0x10427320", Slot = "19")]
		public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
		{
			return null;
		}

		// Token: 0x06002B76 RID: 11126 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002B76")]
		[Address(RVA = "0x427410", Offset = "0x426810", VA = "0x10427410", Slot = "20")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x06002B77 RID: 11127 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B77")]
		[Address(RVA = "0x4272D0", Offset = "0x4266D0", VA = "0x104272D0", Slot = "17")]
		public void CopyTo(KeyValuePair<string, object>[] payloadEntries, int count)
		{
		}

		// Token: 0x06002B78 RID: 11128 RVA: 0x00017208 File Offset: 0x00015408
		[Token(Token = "0x6002B78")]
		[Address(RVA = "0x427370", Offset = "0x426770", VA = "0x10427370", Slot = "10")]
		public bool Remove(string key)
		{
			return default(bool);
		}

		// Token: 0x06002B79 RID: 11129 RVA: 0x00017220 File Offset: 0x00015420
		[Token(Token = "0x6002B79")]
		[Address(RVA = "0x4273C0", Offset = "0x4267C0", VA = "0x104273C0", Slot = "18")]
		public bool Remove(KeyValuePair<string, object> entry)
		{
			return default(bool);
		}

		// Token: 0x06002B7A RID: 11130 RVA: 0x00017238 File Offset: 0x00015438
		[Token(Token = "0x6002B7A")]
		[Address(RVA = "0x427450", Offset = "0x426850", VA = "0x10427450", Slot = "11")]
		public bool TryGetValue(string key, out object value)
		{
			return default(bool);
		}

		// Token: 0x04001877 RID: 6263
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001877")]
		private List<string> m_names;

		// Token: 0x04001878 RID: 6264
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001878")]
		private List<object> m_values;

		// Token: 0x020005DA RID: 1498
		[Token(Token = "0x20005DA")]
		[CompilerGenerated]
		private sealed class <GetEnumerator>d__17 : IEnumerator<KeyValuePair<string, object>>, IDisposable, IEnumerator
		{
			// Token: 0x06002B7B RID: 11131 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002B7B")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <GetEnumerator>d__17(int <>1__state)
			{
			}

			// Token: 0x06002B7C RID: 11132 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002B7C")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06002B7D RID: 11133 RVA: 0x00017250 File Offset: 0x00015450
			[Token(Token = "0x6002B7D")]
			[Address(RVA = "0x436B10", Offset = "0x435F10", VA = "0x10436B10", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x170006AD RID: 1709
			// (get) Token: 0x06002B7E RID: 11134 RVA: 0x00017268 File Offset: 0x00015468
			[Token(Token = "0x170006AD")]
			KeyValuePair<string, object> IEnumerator<KeyValuePair<string, object>>.Current
			{
				[Token(Token = "0x6002B7E")]
				[Address(RVA = "0x436C30", Offset = "0x436030", VA = "0x10436C30", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return default(KeyValuePair<string, object>);
				}
			}

			// Token: 0x06002B7F RID: 11135 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002B7F")]
			[Address(RVA = "0x436C40", Offset = "0x436040", VA = "0x10436C40", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x170006AE RID: 1710
			// (get) Token: 0x06002B80 RID: 11136 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170006AE")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6002B80")]
				[Address(RVA = "0x436C90", Offset = "0x436090", VA = "0x10436C90", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x04001879 RID: 6265
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001879")]
			private int <>1__state;

			// Token: 0x0400187A RID: 6266
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400187A")]
			private KeyValuePair<string, object> <>2__current;

			// Token: 0x0400187B RID: 6267
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400187B")]
			public EventPayload <>4__this;

			// Token: 0x0400187C RID: 6268
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400187C")]
			private int <i>5__1;
		}
	}
}
