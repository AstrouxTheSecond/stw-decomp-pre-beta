using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x020000E2 RID: 226
	[Token(Token = "0x20000E2")]
	[VisibleToOtherModules]
	internal class SystemClock
	{
		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x00005838 File Offset: 0x00003A38
		[Token(Token = "0x17000145")]
		public static DateTime now
		{
			[Token(Token = "0x6000610")]
			[Address(RVA = "0xCA5060", Offset = "0xCA4460", VA = "0x10CA5060")]
			get
			{
				return default(DateTime);
			}
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000611")]
		[Address(RVA = "0xCA4FF0", Offset = "0xCA43F0", VA = "0x10CA4FF0")]
		static SystemClock()
		{
		}

		// Token: 0x040003A4 RID: 932
		[Token(Token = "0x40003A4")]
		private static readonly DateTime s_Epoch;
	}
}
