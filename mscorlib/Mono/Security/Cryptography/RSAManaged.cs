using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using Cpp2IlInjected;
using Mono.Math;

namespace Mono.Security.Cryptography
{
	// Token: 0x02000049 RID: 73
	[Token(Token = "0x2000049")]
	internal class RSAManaged : RSA
	{
		// Token: 0x060001B6 RID: 438 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B6")]
		[Address(RVA = "0x92F440", Offset = "0x92E840", VA = "0x1092F440")]
		public RSAManaged(int keySize)
		{
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B7")]
		[Address(RVA = "0x428810", Offset = "0x427C10", VA = "0x10428810", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B8")]
		[Address(RVA = "0x92E5A0", Offset = "0x92D9A0", VA = "0x1092E5A0")]
		private void GenerateKeyPair()
		{
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x00002CA0 File Offset: 0x00000EA0
		[Token(Token = "0x17000048")]
		public override int KeySize
		{
			[Token(Token = "0x60001B9")]
			[Address(RVA = "0x92F580", Offset = "0x92E980", VA = "0x1092F580", Slot = "6")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001BA RID: 442 RVA: 0x00002CB8 File Offset: 0x00000EB8
		[Token(Token = "0x17000049")]
		public bool PublicOnly
		{
			[Token(Token = "0x60001BA")]
			[Address(RVA = "0x92F620", Offset = "0x92EA20", VA = "0x1092F620")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00002CD0 File Offset: 0x00000ED0
		[Token(Token = "0x60001BB")]
		[Address(RVA = "0x92E200", Offset = "0x92D600", VA = "0x1092E200", Slot = "10")]
		public override RSAParameters ExportParameters(bool includePrivateParameters)
		{
			return default(RSAParameters);
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001BC")]
		[Address(RVA = "0x92E8E0", Offset = "0x92DCE0", VA = "0x1092E8E0", Slot = "11")]
		public override void ImportParameters(RSAParameters parameters)
		{
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001BD")]
		[Address(RVA = "0x92DF50", Offset = "0x92D350", VA = "0x1092DF50", Slot = "5")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060001BE RID: 446 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x060001BF RID: 447 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000001")]
		public event RSAManaged.KeyGeneratedEventHandler KeyGenerated
		{
			[Token(Token = "0x60001BE")]
			[Address(RVA = "0x92F500", Offset = "0x92E900", VA = "0x1092F500")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x60001BF")]
			[Address(RVA = "0x92F6C0", Offset = "0x92EAC0", VA = "0x1092F6C0")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60001C0")]
		[Address(RVA = "0x92EDF0", Offset = "0x92E1F0", VA = "0x1092EDF0", Slot = "9")]
		public override string ToXmlString(bool includePrivateParameters)
		{
			return null;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60001C1")]
		[Address(RVA = "0x92E850", Offset = "0x92DC50", VA = "0x1092E850")]
		private byte[] GetPaddedValue(BigInteger value, int length)
		{
			return null;
		}

		// Token: 0x04000129 RID: 297
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000129")]
		private bool isCRTpossible;

		// Token: 0x0400012A RID: 298
		[FieldOffset(Offset = "0x11")]
		[Token(Token = "0x400012A")]
		private bool keyBlinding;

		// Token: 0x0400012B RID: 299
		[FieldOffset(Offset = "0x12")]
		[Token(Token = "0x400012B")]
		private bool keypairGenerated;

		// Token: 0x0400012C RID: 300
		[FieldOffset(Offset = "0x13")]
		[Token(Token = "0x400012C")]
		private bool m_disposed;

		// Token: 0x0400012D RID: 301
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400012D")]
		private BigInteger d;

		// Token: 0x0400012E RID: 302
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400012E")]
		private BigInteger p;

		// Token: 0x0400012F RID: 303
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400012F")]
		private BigInteger q;

		// Token: 0x04000130 RID: 304
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000130")]
		private BigInteger dp;

		// Token: 0x04000131 RID: 305
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000131")]
		private BigInteger dq;

		// Token: 0x04000132 RID: 306
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000132")]
		private BigInteger qInv;

		// Token: 0x04000133 RID: 307
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000133")]
		private BigInteger n;

		// Token: 0x04000134 RID: 308
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000134")]
		private BigInteger e;

		// Token: 0x04000135 RID: 309
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000135")]
		[CompilerGenerated]
		private RSAManaged.KeyGeneratedEventHandler KeyGenerated;

		// Token: 0x0200004A RID: 74
		// (Invoke) Token: 0x060001C3 RID: 451
		[Token(Token = "0x200004A")]
		public delegate void KeyGeneratedEventHandler(object sender, EventArgs e);
	}
}
