using System;
using System.Collections;
using System.Threading;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Lifetime
{
	// Token: 0x0200047B RID: 1147
	[Token(Token = "0x200047B")]
	internal class LeaseManager
	{
		// Token: 0x06002455 RID: 9301 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002455")]
		[Address(RVA = "0x5F0B10", Offset = "0x5EFF10", VA = "0x105F0B10")]
		public void SetPollTime(TimeSpan timeSpan)
		{
		}

		// Token: 0x06002456 RID: 9302 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002456")]
		[Address(RVA = "0x5F0D70", Offset = "0x5F0170", VA = "0x105F0D70")]
		public void TrackLifetime(ServerIdentity identity)
		{
		}

		// Token: 0x06002457 RID: 9303 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002457")]
		[Address(RVA = "0x5F0C00", Offset = "0x5F0000", VA = "0x105F0C00")]
		public void StartManager()
		{
		}

		// Token: 0x06002458 RID: 9304 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002458")]
		[Address(RVA = "0x5F0D40", Offset = "0x5F0140", VA = "0x105F0D40")]
		public void StopManager()
		{
		}

		// Token: 0x06002459 RID: 9305 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002459")]
		[Address(RVA = "0x5F0900", Offset = "0x5EFD00", VA = "0x105F0900")]
		public void ManageLeases(object state)
		{
		}

		// Token: 0x0600245A RID: 9306 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600245A")]
		[Address(RVA = "0x5F0FC0", Offset = "0x5F03C0", VA = "0x105F0FC0")]
		public LeaseManager()
		{
		}

		// Token: 0x0400156E RID: 5486
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400156E")]
		private ArrayList _objects;

		// Token: 0x0400156F RID: 5487
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400156F")]
		private Timer _timer;
	}
}
