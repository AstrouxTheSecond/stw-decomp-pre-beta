using System;
using System.Diagnostics;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000058 RID: 88
	[Token(Token = "0x2000046")]
	public static class NetworkTime
	{
		// Token: 0x0600029B RID: 667 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600026E")]
		[Address(RVA = "0x6259A0", Offset = "0x624DA0", VA = "0x106259A0")]
		static NetworkTime()
		{
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600029C RID: 668 RVA: 0x00003048 File Offset: 0x00001248
		[Token(Token = "0x1700004A")]
		public static double localTime
		{
			[Token(Token = "0x600026F")]
			[Address(RVA = "0x625A60", Offset = "0x624E60", VA = "0x10625A60")]
			get
			{
				return 0.0;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600029D RID: 669 RVA: 0x00003060 File Offset: 0x00001260
		[Token(Token = "0x1700004B")]
		public static double time
		{
			[Token(Token = "0x6000270")]
			[Address(RVA = "0x625C70", Offset = "0x625070", VA = "0x10625C70")]
			get
			{
				return 0.0;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600029E RID: 670 RVA: 0x00003078 File Offset: 0x00001278
		[Token(Token = "0x1700004C")]
		public static double offset
		{
			[Token(Token = "0x6000271")]
			[Address(RVA = "0x625AE0", Offset = "0x624EE0", VA = "0x10625AE0")]
			get
			{
				return 0.0;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600029F RID: 671 RVA: 0x00003090 File Offset: 0x00001290
		[Token(Token = "0x1700004D")]
		public static double rtt
		{
			[Token(Token = "0x6000272")]
			[Address(RVA = "0x625C20", Offset = "0x625020", VA = "0x10625C20")]
			get
			{
				return 0.0;
			}
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000273")]
		[Address(RVA = "0x6257E0", Offset = "0x624BE0", VA = "0x106257E0")]
		[RuntimeInitializeOnLoadMethod]
		public static void ResetStatics()
		{
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000274")]
		[Address(RVA = "0x6258B0", Offset = "0x624CB0", VA = "0x106258B0")]
		internal static void UpdateClient()
		{
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000275")]
		[Address(RVA = "0x625750", Offset = "0x624B50", VA = "0x10625750")]
		internal static void OnServerPing(NetworkConnectionToClient conn, NetworkPingMessage message)
		{
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000276")]
		[Address(RVA = "0x6256D0", Offset = "0x624AD0", VA = "0x106256D0")]
		internal static void OnClientPong(NetworkPongMessage message)
		{
		}

		// Token: 0x0400010E RID: 270
		[Token(Token = "0x40000EA")]
		public static float PingFrequency;

		// Token: 0x0400010F RID: 271
		[Token(Token = "0x40000EB")]
		public static int PingWindowSize;

		// Token: 0x04000110 RID: 272
		[Token(Token = "0x40000EC")]
		private static double lastPingTime;

		// Token: 0x04000111 RID: 273
		[Token(Token = "0x40000ED")]
		private static ExponentialMovingAverage _rtt;

		// Token: 0x04000112 RID: 274
		[Token(Token = "0x40000EE")]
		private static readonly Stopwatch stopwatch;
	}
}
