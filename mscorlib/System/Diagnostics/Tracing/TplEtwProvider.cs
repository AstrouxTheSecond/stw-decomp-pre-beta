using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000623 RID: 1571
	[Token(Token = "0x2000623")]
	[EventSource]
	internal class TplEtwProvider : EventSource
	{
		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06002D1A RID: 11546 RVA: 0x00017850 File Offset: 0x00015A50
		[Token(Token = "0x170006CC")]
		public bool Debug
		{
			[Token(Token = "0x6002D1A")]
			[Address(RVA = "0x3E86B0", Offset = "0x3E7AB0", VA = "0x103E86B0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06002D1B RID: 11547 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D1B")]
		[Address(RVA = "0x3E8500", Offset = "0x3E7900", VA = "0x103E8500")]
		public void DebugFacilityMessage(string Facility, string Message)
		{
		}

		// Token: 0x06002D1C RID: 11548 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D1C")]
		[Address(RVA = "0x3E84E0", Offset = "0x3E78E0", VA = "0x103E84E0")]
		public void DebugFacilityMessage1(string Facility, string Message, string Arg)
		{
		}

		// Token: 0x06002D1D RID: 11549 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D1D")]
		[Address(RVA = "0x3E8520", Offset = "0x3E7920", VA = "0x103E8520")]
		public void SetActivityId(Guid Id)
		{
		}

		// Token: 0x06002D1E RID: 11550 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D1E")]
		[Address(RVA = "0x3E8660", Offset = "0x3E7A60", VA = "0x103E8660")]
		public TplEtwProvider()
		{
		}

		// Token: 0x06002D1F RID: 11551 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002D1F")]
		[Address(RVA = "0x3E85D0", Offset = "0x3E79D0", VA = "0x103E85D0")]
		static TplEtwProvider()
		{
		}

		// Token: 0x04001927 RID: 6439
		[Token(Token = "0x4001927")]
		public static TplEtwProvider Log;

		// Token: 0x02000624 RID: 1572
		[Token(Token = "0x2000624")]
		public class Keywords
		{
			// Token: 0x04001928 RID: 6440
			[Token(Token = "0x4001928")]
			public const EventKeywords Debug = (EventKeywords)1L;
		}
	}
}
