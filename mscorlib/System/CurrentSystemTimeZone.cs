using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000196 RID: 406
	[Token(Token = "0x2000196")]
	[Serializable]
	internal class CurrentSystemTimeZone : TimeZone
	{
		// Token: 0x06000F83 RID: 3971 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F83")]
		[Address(RVA = "0x72D270", Offset = "0x72C670", VA = "0x1072D270")]
		internal CurrentSystemTimeZone()
		{
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x0000C918 File Offset: 0x0000AB18
		[Token(Token = "0x6000F84")]
		[Address(RVA = "0x72D250", Offset = "0x72C650", VA = "0x1072D250")]
		public static bool GetTimeZoneData(int year, out long[] data, out string[] names, out bool daylight_inverted)
		{
			return default(bool);
		}

		// Token: 0x04000847 RID: 2119
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000847")]
		private readonly TimeZoneInfo LocalTimeZone;
	}
}
