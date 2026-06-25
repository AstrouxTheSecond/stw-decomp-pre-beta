using System;
using Cpp2IlInjected;

namespace System.Threading
{
	// Token: 0x02000304 RID: 772
	[Token(Token = "0x2000304")]
	internal static class PlatformHelper
	{
		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06001B97 RID: 7063 RVA: 0x000124E0 File Offset: 0x000106E0
		[Token(Token = "0x170003C3")]
		internal static int ProcessorCount
		{
			[Token(Token = "0x6001B97")]
			[Address(RVA = "0x889050", Offset = "0x888450", VA = "0x10889050")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06001B98 RID: 7064 RVA: 0x000124F8 File Offset: 0x000106F8
		[Token(Token = "0x170003C4")]
		internal static bool IsSingleProcessor
		{
			[Token(Token = "0x6001B98")]
			[Address(RVA = "0x889030", Offset = "0x888430", VA = "0x10889030")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x04000F80 RID: 3968
		[Token(Token = "0x4000F80")]
		private static int s_processorCount;

		// Token: 0x04000F81 RID: 3969
		[Token(Token = "0x4000F81")]
		private static int s_lastProcessorCountRefreshTicks;
	}
}
