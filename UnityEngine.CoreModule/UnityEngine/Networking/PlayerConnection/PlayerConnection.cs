using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Events;
using UnityEngine.Scripting;

namespace UnityEngine.Networking.PlayerConnection
{
	// Token: 0x020001C2 RID: 450
	[Token(Token = "0x20001C2")]
	[Serializable]
	public class PlayerConnection : ScriptableObject
	{
		// Token: 0x1700019B RID: 411
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700019B")]
		public static PlayerConnection instance
		{
			[Token(Token = "0x600080B")]
			[Address(RVA = "0xA285E0", Offset = "0xA279E0", VA = "0x10A285E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x000062E8 File Offset: 0x000044E8
		[Token(Token = "0x1700019C")]
		public bool isConnected
		{
			[Token(Token = "0x600080C")]
			[Address(RVA = "0xA28760", Offset = "0xA27B60", VA = "0x10A28760")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600080D")]
		[Address(RVA = "0xA27750", Offset = "0xA26B50", VA = "0x10A27750")]
		private static PlayerConnection CreateInstance()
		{
			return null;
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600080E")]
		[Address(RVA = "0xA27A20", Offset = "0xA26E20", VA = "0x10A27A20")]
		public void OnEnable()
		{
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600080F")]
		[Address(RVA = "0xA278D0", Offset = "0xA26CD0", VA = "0x10A278D0")]
		private IPlayerEditorConnectionNative GetConnectionNativeApi()
		{
			return null;
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000810")]
		[Address(RVA = "0xA27C60", Offset = "0xA27060", VA = "0x10A27C60", Slot = "4")]
		public void Register(Guid messageId, UnityAction<MessageEventArgs> callback)
		{
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000811")]
		[Address(RVA = "0xA282D0", Offset = "0xA276D0", VA = "0x10A282D0", Slot = "5")]
		public void Unregister(Guid messageId, UnityAction<MessageEventArgs> callback)
		{
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000812")]
		[Address(RVA = "0xA27AC0", Offset = "0xA26EC0", VA = "0x10A27AC0", Slot = "6")]
		public void RegisterConnection(UnityAction<int> callback)
		{
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000813")]
		[Address(RVA = "0xA27C10", Offset = "0xA27010", VA = "0x10A27C10", Slot = "7")]
		public void RegisterDisconnection(UnityAction<int> callback)
		{
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000814")]
		[Address(RVA = "0xA28230", Offset = "0xA27630", VA = "0x10A28230", Slot = "8")]
		public void UnregisterConnection(UnityAction<int> callback)
		{
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000815")]
		[Address(RVA = "0xA28280", Offset = "0xA27680", VA = "0x10A28280", Slot = "9")]
		public void UnregisterDisconnection(UnityAction<int> callback)
		{
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000816")]
		[Address(RVA = "0xA27F70", Offset = "0xA27370", VA = "0x10A27F70", Slot = "10")]
		public void Send(Guid messageId, byte[] data)
		{
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x00006300 File Offset: 0x00004500
		[Token(Token = "0x6000817")]
		[Address(RVA = "0xA280D0", Offset = "0xA274D0", VA = "0x10A280D0", Slot = "11")]
		public bool TrySend(Guid messageId, byte[] data)
		{
			return default(bool);
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x00006318 File Offset: 0x00004518
		[Token(Token = "0x6000818")]
		[Address(RVA = "0xA274C0", Offset = "0xA268C0", VA = "0x10A274C0")]
		public bool BlockUntilRecvMsg(Guid messageId, int timeout)
		{
			return default(bool);
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000819")]
		[Address(RVA = "0xA277D0", Offset = "0xA26BD0", VA = "0x10A277D0", Slot = "12")]
		public void DisconnectAll()
		{
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600081A")]
		[Address(RVA = "0xA27920", Offset = "0xA26D20", VA = "0x10A27920")]
		[RequiredByNativeCode]
		private static void MessageCallbackInternal(IntPtr data, ulong size, ulong guid, string messageId)
		{
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600081B")]
		[Address(RVA = "0xA276D0", Offset = "0xA26AD0", VA = "0x10A276D0")]
		[RequiredByNativeCode]
		private static void ConnectedCallbackInternal(int playerId)
		{
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600081C")]
		[Address(RVA = "0xA27850", Offset = "0xA26C50", VA = "0x10A27850")]
		[RequiredByNativeCode]
		private static void DisconnectedCallback(int playerId)
		{
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600081D")]
		[Address(RVA = "0xA284B0", Offset = "0xA278B0", VA = "0x10A284B0")]
		public PlayerConnection()
		{
		}

		// Token: 0x04000489 RID: 1161
		[Token(Token = "0x4000489")]
		internal static IPlayerEditorConnectionNative connectionNative;

		// Token: 0x0400048A RID: 1162
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400048A")]
		[SerializeField]
		private PlayerEditorConnectionEvents m_PlayerEditorConnectionEvents;

		// Token: 0x0400048B RID: 1163
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400048B")]
		[SerializeField]
		private List<int> m_connectedPlayers;

		// Token: 0x0400048C RID: 1164
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400048C")]
		private bool m_IsInitilized;

		// Token: 0x0400048D RID: 1165
		[Token(Token = "0x400048D")]
		private static PlayerConnection s_Instance;

		// Token: 0x020001C3 RID: 451
		[Token(Token = "0x20001C3")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass12_0
		{
			// Token: 0x0600081E RID: 2078 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600081E")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass12_0()
			{
			}

			// Token: 0x0600081F RID: 2079 RVA: 0x00006330 File Offset: 0x00004530
			[Token(Token = "0x600081F")]
			[Address(RVA = "0xA32450", Offset = "0xA31850", VA = "0x10A32450")]
			internal bool <Register>b__0(PlayerEditorConnectionEvents.MessageTypeSubscribers x)
			{
				return default(bool);
			}

			// Token: 0x0400048E RID: 1166
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400048E")]
			public Guid messageId;
		}

		// Token: 0x020001C4 RID: 452
		[Token(Token = "0x20001C4")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass13_0
		{
			// Token: 0x06000820 RID: 2080 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000820")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass13_0()
			{
			}

			// Token: 0x06000821 RID: 2081 RVA: 0x00006348 File Offset: 0x00004548
			[Token(Token = "0x6000821")]
			[Address(RVA = "0xA324F0", Offset = "0xA318F0", VA = "0x10A324F0")]
			internal bool <Unregister>b__0(PlayerEditorConnectionEvents.MessageTypeSubscribers x)
			{
				return default(bool);
			}

			// Token: 0x0400048F RID: 1167
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400048F")]
			public Guid messageId;
		}

		// Token: 0x020001C5 RID: 453
		[Token(Token = "0x20001C5")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass20_0
		{
			// Token: 0x06000822 RID: 2082 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000822")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass20_0()
			{
			}

			// Token: 0x06000823 RID: 2083 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000823")]
			[Address(RVA = "0x48ADD0", Offset = "0x48A1D0", VA = "0x1048ADD0")]
			internal void <BlockUntilRecvMsg>b__0(MessageEventArgs args)
			{
			}

			// Token: 0x04000490 RID: 1168
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000490")]
			public bool msgReceived;
		}
	}
}
