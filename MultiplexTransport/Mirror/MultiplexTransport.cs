using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[DisallowMultipleComponent]
	public class MultiplexTransport : Transport
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x106D3B0", Offset = "0x106C7B0", VA = "0x1106D3B0")]
		public int AddToLookup(int originalConnectionId, int transportIndex)
		{
			return 0;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x106DB30", Offset = "0x106CF30", VA = "0x1106DB30")]
		public void RemoveFromLookup(int originalConnectionId, int transportIndex)
		{
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x106DAE0", Offset = "0x106CEE0", VA = "0x1106DAE0")]
		public void OriginalId(int multiplexId, out int originalConnectionId, out int transportIndex)
		{
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002068 File Offset: 0x00000268
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x106D9B0", Offset = "0x106CDB0", VA = "0x1106D9B0")]
		public int MultiplexId(int originalConnectionId, int transportIndex)
		{
			return 0;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000005")]
		[Address(RVA = "0x106D4C0", Offset = "0x106C8C0", VA = "0x1106D4C0")]
		public void Awake()
		{
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000006")]
		[Address(RVA = "0x106D7E0", Offset = "0x106CBE0", VA = "0x1106D7E0", Slot = "19")]
		public override void ClientEarlyUpdate()
		{
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x106DCE0", Offset = "0x106D0E0", VA = "0x1106DCE0", Slot = "20")]
		public override void ServerEarlyUpdate()
		{
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x106D840", Offset = "0x106CC40", VA = "0x1106D840", Slot = "21")]
		public override void ClientLateUpdate()
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x106DDD0", Offset = "0x106D1D0", VA = "0x1106DDD0", Slot = "22")]
		public override void ServerLateUpdate()
		{
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x106DA80", Offset = "0x106CE80", VA = "0x1106DA80")]
		private void OnEnable()
		{
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x106DA20", Offset = "0x106CE20", VA = "0x1106DA20")]
		private void OnDisable()
		{
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002080 File Offset: 0x00000280
		[Token(Token = "0x600000C")]
		[Address(RVA = "0x106D450", Offset = "0x106C850", VA = "0x1106D450", Slot = "4")]
		public override bool Available()
		{
			return default(bool);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600000D")]
		[Address(RVA = "0x106D690", Offset = "0x106CA90", VA = "0x1106D690", Slot = "6")]
		public override void ClientConnect(string address)
		{
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x106D520", Offset = "0x106C920", VA = "0x1106D520", Slot = "7")]
		public override void ClientConnect(Uri uri)
		{
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002098 File Offset: 0x00000298
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x106D780", Offset = "0x106CB80", VA = "0x1106D780", Slot = "5")]
		public override bool ClientConnected()
		{
			return default(bool);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x106D7B0", Offset = "0x106CBB0", VA = "0x1106D7B0", Slot = "9")]
		public override void ClientDisconnect()
		{
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000011")]
		[Address(RVA = "0x106D8A0", Offset = "0x106CCA0", VA = "0x1106D8A0", Slot = "8")]
		public override void ClientSend(ArraySegment<byte> segment, int channelId)
		{
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000012")]
		[Address(RVA = "0x106D240", Offset = "0x106C640", VA = "0x1106D240")]
		private void AddServerCallbacks()
		{
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000020AE File Offset: 0x000002AE
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x106E0E0", Offset = "0x106D4E0", VA = "0x1106E0E0", Slot = "10")]
		public override Uri ServerUri()
		{
			return null;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000020B4 File Offset: 0x000002B4
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x106DBE0", Offset = "0x106CFE0", VA = "0x1106DBE0", Slot = "11")]
		public override bool ServerActive()
		{
			return default(bool);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000020AE File Offset: 0x000002AE
		[Token(Token = "0x6000015")]
		[Address(RVA = "0x106DD40", Offset = "0x106D140", VA = "0x1106DD40", Slot = "15")]
		public override string ServerGetClientAddress(int connectionId)
		{
			return null;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000016")]
		[Address(RVA = "0x106DC50", Offset = "0x106D050", VA = "0x1106DC50", Slot = "14")]
		public override void ServerDisconnect(int connectionId)
		{
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000017")]
		[Address(RVA = "0x106DE30", Offset = "0x106D230", VA = "0x1106DE30", Slot = "13")]
		public override void ServerSend(int connectionId, ArraySegment<byte> segment, int channelId)
		{
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000018")]
		[Address(RVA = "0x106DED0", Offset = "0x106D2D0", VA = "0x1106DED0", Slot = "12")]
		public override void ServerStart()
		{
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000019")]
		[Address(RVA = "0x106E080", Offset = "0x106D480", VA = "0x1106E080", Slot = "16")]
		public override void ServerStop()
		{
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000020CC File Offset: 0x000002CC
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x106D8F0", Offset = "0x106CCF0", VA = "0x1106D8F0", Slot = "17")]
		public override int GetMaxPacketSize(int channelId = 0)
		{
			return 0;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x106E130", Offset = "0x106D530", VA = "0x1106E130", Slot = "23")]
		public override void Shutdown()
		{
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000020AE File Offset: 0x000002AE
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x106E190", Offset = "0x106D590", VA = "0x1106E190", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x106E270", Offset = "0x106D670", VA = "0x1106E270")]
		public MultiplexTransport()
		{
		}

		// Token: 0x04000001 RID: 1
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000001")]
		public Transport[] transports;

		// Token: 0x04000002 RID: 2
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000002")]
		private Transport available;

		// Token: 0x04000003 RID: 3
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000003")]
		private readonly Dictionary<KeyValuePair<int, int>, int> originalToMultiplexedId;

		// Token: 0x04000004 RID: 4
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000004")]
		private readonly Dictionary<int, KeyValuePair<int, int>> multiplexedToOriginalId;

		// Token: 0x04000005 RID: 5
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000005")]
		private int nextMultiplexedId;

		// Token: 0x02000003 RID: 3
		[Token(Token = "0x2000003")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass22_0
		{
			// Token: 0x0600001E RID: 30 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x600001E")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass22_0()
			{
			}

			// Token: 0x0600001F RID: 31 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x600001F")]
			[Address(RVA = "0x106E2F0", Offset = "0x106D6F0", VA = "0x1106E2F0")]
			internal void <AddServerCallbacks>b__0(int originalConnectionId)
			{
			}

			// Token: 0x06000020 RID: 32 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x6000020")]
			[Address(RVA = "0x106E3E0", Offset = "0x106D7E0", VA = "0x1106E3E0")]
			internal void <AddServerCallbacks>b__1(int originalConnectionId, ArraySegment<byte> data, int channel)
			{
			}

			// Token: 0x06000021 RID: 33 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x6000021")]
			[Address(RVA = "0x106E460", Offset = "0x106D860", VA = "0x1106E460")]
			internal void <AddServerCallbacks>b__2(int originalConnectionId, TransportError error, string reason)
			{
			}

			// Token: 0x06000022 RID: 34 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x6000022")]
			[Address(RVA = "0x106E4D0", Offset = "0x106D8D0", VA = "0x1106E4D0")]
			internal void <AddServerCallbacks>b__3(int originalConnectionId)
			{
			}

			// Token: 0x04000006 RID: 6
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000006")]
			public int transportIndex;

			// Token: 0x04000007 RID: 7
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000007")]
			public MultiplexTransport <>4__this;
		}
	}
}
