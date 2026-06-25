using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Events;

namespace UnityEngine.Networking.PlayerConnection
{
	// Token: 0x020001C6 RID: 454
	[Token(Token = "0x20001C6")]
	[Serializable]
	internal class PlayerEditorConnectionEvents
	{
		// Token: 0x06000824 RID: 2084 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000824")]
		[Address(RVA = "0xA28970", Offset = "0xA27D70", VA = "0x10A28970")]
		public void InvokeMessageIdSubscribers(Guid messageId, byte[] data, int playerId)
		{
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000825")]
		[Address(RVA = "0xA287E0", Offset = "0xA27BE0", VA = "0x10A287E0")]
		public UnityEvent<MessageEventArgs> AddAndCreate(Guid messageId)
		{
			return null;
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000826")]
		[Address(RVA = "0xA28C60", Offset = "0xA28060", VA = "0x10A28C60")]
		public void UnregisterManagedCallback(Guid messageId, UnityAction<MessageEventArgs> callback)
		{
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000827")]
		[Address(RVA = "0xA28D30", Offset = "0xA28130", VA = "0x10A28D30")]
		public PlayerEditorConnectionEvents()
		{
		}

		// Token: 0x04000491 RID: 1169
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000491")]
		[SerializeField]
		public List<PlayerEditorConnectionEvents.MessageTypeSubscribers> messageTypeSubscribers;

		// Token: 0x04000492 RID: 1170
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000492")]
		[SerializeField]
		public PlayerEditorConnectionEvents.ConnectionChangeEvent connectionEvent;

		// Token: 0x04000493 RID: 1171
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000493")]
		[SerializeField]
		public PlayerEditorConnectionEvents.ConnectionChangeEvent disconnectionEvent;

		// Token: 0x020001C7 RID: 455
		[Token(Token = "0x20001C7")]
		[Serializable]
		public class MessageEvent : UnityEvent<MessageEventArgs>
		{
			// Token: 0x06000828 RID: 2088 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000828")]
			[Address(RVA = "0xA23890", Offset = "0xA22C90", VA = "0x10A23890")]
			public MessageEvent()
			{
			}
		}

		// Token: 0x020001C8 RID: 456
		[Token(Token = "0x20001C8")]
		[Serializable]
		public class ConnectionChangeEvent : UnityEvent<int>
		{
			// Token: 0x06000829 RID: 2089 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000829")]
			[Address(RVA = "0xA21360", Offset = "0xA20760", VA = "0x10A21360")]
			public ConnectionChangeEvent()
			{
			}
		}

		// Token: 0x020001C9 RID: 457
		[Token(Token = "0x20001C9")]
		[Serializable]
		public class MessageTypeSubscribers
		{
			// Token: 0x1700019D RID: 413
			// (get) Token: 0x0600082A RID: 2090 RVA: 0x00006360 File Offset: 0x00004560
			// (set) Token: 0x0600082B RID: 2091 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700019D")]
			public Guid MessageTypeId
			{
				[Token(Token = "0x600082A")]
				[Address(RVA = "0xA23950", Offset = "0xA22D50", VA = "0x10A23950")]
				get
				{
					return default(Guid);
				}
				[Token(Token = "0x600082B")]
				[Address(RVA = "0xA23990", Offset = "0xA22D90", VA = "0x10A23990")]
				set
				{
				}
			}

			// Token: 0x0600082C RID: 2092 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600082C")]
			[Address(RVA = "0xA238D0", Offset = "0xA22CD0", VA = "0x10A238D0")]
			public MessageTypeSubscribers()
			{
			}

			// Token: 0x04000494 RID: 1172
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000494")]
			[SerializeField]
			private string m_messageTypeId;

			// Token: 0x04000495 RID: 1173
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000495")]
			public int subscriberCount;

			// Token: 0x04000496 RID: 1174
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000496")]
			public PlayerEditorConnectionEvents.MessageEvent messageCallback;
		}

		// Token: 0x020001CA RID: 458
		[Token(Token = "0x20001CA")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			// Token: 0x0600082D RID: 2093 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600082D")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass6_0()
			{
			}

			// Token: 0x0600082E RID: 2094 RVA: 0x00006378 File Offset: 0x00004578
			[Token(Token = "0x600082E")]
			[Address(RVA = "0xA32590", Offset = "0xA31990", VA = "0x10A32590")]
			internal bool <InvokeMessageIdSubscribers>b__0(PlayerEditorConnectionEvents.MessageTypeSubscribers x)
			{
				return default(bool);
			}

			// Token: 0x04000497 RID: 1175
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000497")]
			public Guid messageId;
		}

		// Token: 0x020001CB RID: 459
		[Token(Token = "0x20001CB")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0
		{
			// Token: 0x0600082F RID: 2095 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600082F")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass7_0()
			{
			}

			// Token: 0x06000830 RID: 2096 RVA: 0x00006390 File Offset: 0x00004590
			[Token(Token = "0x6000830")]
			[Address(RVA = "0xA32630", Offset = "0xA31A30", VA = "0x10A32630")]
			internal bool <AddAndCreate>b__0(PlayerEditorConnectionEvents.MessageTypeSubscribers x)
			{
				return default(bool);
			}

			// Token: 0x04000498 RID: 1176
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000498")]
			public Guid messageId;
		}

		// Token: 0x020001CC RID: 460
		[Token(Token = "0x20001CC")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			// Token: 0x06000831 RID: 2097 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000831")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass8_0()
			{
			}

			// Token: 0x06000832 RID: 2098 RVA: 0x000063A8 File Offset: 0x000045A8
			[Token(Token = "0x6000832")]
			[Address(RVA = "0xA326D0", Offset = "0xA31AD0", VA = "0x10A326D0")]
			internal bool <UnregisterManagedCallback>b__0(PlayerEditorConnectionEvents.MessageTypeSubscribers x)
			{
				return default(bool);
			}

			// Token: 0x04000499 RID: 1177
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000499")]
			public Guid messageId;
		}
	}
}
