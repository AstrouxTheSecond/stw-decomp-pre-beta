using System;
using Cpp2IlInjected;

namespace CodeStage.AntiCheat.Common
{
	// Token: 0x0200004D RID: 77
	[Token(Token = "0x2000031")]
	public static class ACTkConstants
	{
		// Token: 0x06000451 RID: 1105 RVA: 0x0000212A File Offset: 0x0000032A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60003F3")]
		[Address(RVA = "0x90EA00", Offset = "0x90DE00", VA = "0x1090EA00")]
		static ACTkConstants()
		{
		}

		// Token: 0x0400019C RID: 412
		[Token(Token = "0x400012B")]
		public const string Version = "2.3.4";

		// Token: 0x0400019D RID: 413
		[Token(Token = "0x400012C")]
		internal const string LogPrefix = "[ACTk] ";

		// Token: 0x0400019E RID: 414
		[Token(Token = "0x400012D")]
		internal const string DocsRootUrl = "http://codestage.net/uas_files/actk/api/";

		// Token: 0x0400019F RID: 415
		[Token(Token = "0x400012E")]
		internal static readonly char[] StringKey;
	}
}
