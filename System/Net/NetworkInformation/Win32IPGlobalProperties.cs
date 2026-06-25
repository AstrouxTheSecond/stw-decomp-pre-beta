using System;
using Cpp2IlInjected;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000215 RID: 533
	[Token(Token = "0x2000215")]
	internal class Win32IPGlobalProperties : IPGlobalProperties
	{
		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000CCE RID: 3278 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000288")]
		public override string DomainName
		{
			[Token(Token = "0x6000CCE")]
			[Address(RVA = "0x752310", Offset = "0x751710", VA = "0x10752310", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CCF")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public Win32IPGlobalProperties()
		{
		}
	}
}
