using System;
using System.Net.Sockets;
using Cpp2IlInjected;

namespace System.Net.Configuration
{
	// Token: 0x0200021A RID: 538
	[Token(Token = "0x200021A")]
	internal sealed class SettingsSectionInternal
	{
		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000CD8 RID: 3288 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700028C")]
		internal static SettingsSectionInternal Section
		{
			[Token(Token = "0x6000CD8")]
			[Address(RVA = "0x84E4D0", Offset = "0x84D8D0", VA = "0x1084E4D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x00006A98 File Offset: 0x00004C98
		[Token(Token = "0x1700028D")]
		internal bool Ipv6Enabled
		{
			[Token(Token = "0x6000CD9")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CDA")]
		[Address(RVA = "0x84E4A0", Offset = "0x84D8A0", VA = "0x1084E4A0")]
		public SettingsSectionInternal()
		{
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000CDB")]
		[Address(RVA = "0x84E450", Offset = "0x84D850", VA = "0x1084E450")]
		static SettingsSectionInternal()
		{
		}

		// Token: 0x04000979 RID: 2425
		[Token(Token = "0x4000979")]
		private static readonly SettingsSectionInternal instance;

		// Token: 0x0400097A RID: 2426
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400097A")]
		internal readonly bool HttpListenerUnescapeRequestUrl;

		// Token: 0x0400097B RID: 2427
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400097B")]
		internal readonly IPProtectionLevel IPProtectionLevel;
	}
}
