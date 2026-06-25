using System;
using Cpp2IlInjected;

namespace Mono.Security.Protocol.Ntlm
{
	// Token: 0x02000012 RID: 18
	[Token(Token = "0x2000012")]
	[Obsolete]
	public class ChallengeResponse : IDisposable
	{
		// Token: 0x0600008B RID: 139 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600008B")]
		[Address(RVA = "0xBFCB30", Offset = "0xBFBF30", VA = "0x10BFCB30")]
		public ChallengeResponse()
		{
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600008C")]
		[Address(RVA = "0xBFCB90", Offset = "0xBFBF90", VA = "0x10BFCB90")]
		public ChallengeResponse(string password, byte[] challenge)
		{
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600008D")]
		[Address(RVA = "0xBFC3F0", Offset = "0xBFB7F0", VA = "0x10BFC3F0", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x17000027 RID: 39
		// (set) Token: 0x0600008E RID: 142 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000027")]
		public string Password
		{
			[Token(Token = "0x600008E")]
			[Address(RVA = "0xBFCE60", Offset = "0xBFC260", VA = "0x10BFCE60")]
			set
			{
			}
		}

		// Token: 0x17000028 RID: 40
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000028")]
		public byte[] Challenge
		{
			[Token(Token = "0x600008F")]
			[Address(RVA = "0xBFCD90", Offset = "0xBFC190", VA = "0x10BFCD90")]
			set
			{
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000029")]
		public byte[] LM
		{
			[Token(Token = "0x6000090")]
			[Address(RVA = "0xBFCCB0", Offset = "0xBFC0B0", VA = "0x10BFCCB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700002A")]
		public byte[] NT
		{
			[Token(Token = "0x6000091")]
			[Address(RVA = "0xBFCD20", Offset = "0xBFC120", VA = "0x10BFCD20")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000092")]
		[Address(RVA = "0xBFC2E0", Offset = "0xBFB6E0", VA = "0x10BFC2E0", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000093")]
		[Address(RVA = "0xBFC390", Offset = "0xBFB790", VA = "0x10BFC390")]
		private void Dispose(bool disposing)
		{
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000094")]
		[Address(RVA = "0xBFC540", Offset = "0xBFB940", VA = "0x10BFC540")]
		private byte[] GetResponse(byte[] pwd)
		{
			return null;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000095")]
		[Address(RVA = "0xBFC7D0", Offset = "0xBFBBD0", VA = "0x10BFC7D0")]
		private byte[] PrepareDESKey(byte[] key56bits, int position)
		{
			return null;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000096")]
		[Address(RVA = "0xBFC6C0", Offset = "0xBFBAC0", VA = "0x10BFC6C0")]
		private byte[] PasswordToKey(string password, int position)
		{
			return null;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000097")]
		[Address(RVA = "0xBFCAB0", Offset = "0xBFBEB0", VA = "0x10BFCAB0")]
		static ChallengeResponse()
		{
		}

		// Token: 0x04000048 RID: 72
		[Token(Token = "0x4000048")]
		private static byte[] magic;

		// Token: 0x04000049 RID: 73
		[Token(Token = "0x4000049")]
		private static byte[] nullEncMagic;

		// Token: 0x0400004A RID: 74
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400004A")]
		private bool _disposed;

		// Token: 0x0400004B RID: 75
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400004B")]
		private byte[] _challenge;

		// Token: 0x0400004C RID: 76
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400004C")]
		private byte[] _lmpwd;

		// Token: 0x0400004D RID: 77
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400004D")]
		private byte[] _ntpwd;
	}
}
