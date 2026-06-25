using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using Cpp2IlInjected;
using Mono.Math;

namespace Mono.Security.Cryptography
{
	// Token: 0x0200004C RID: 76
	[Token(Token = "0x200004C")]
	internal class DSAManaged : DSA
	{
		// Token: 0x060001DC RID: 476 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DC")]
		[Address(RVA = "0x923990", Offset = "0x922D90", VA = "0x10923990")]
		public DSAManaged(int dwKeySize)
		{
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DD")]
		[Address(RVA = "0x428810", Offset = "0x427C10", VA = "0x10428810", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DE")]
		[Address(RVA = "0x923550", Offset = "0x922950", VA = "0x10923550")]
		private void Generate()
		{
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DF")]
		[Address(RVA = "0x922F10", Offset = "0x922310", VA = "0x10922F10")]
		private void GenerateKeyPair()
		{
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E0")]
		[Address(RVA = "0x923AD0", Offset = "0x922ED0", VA = "0x10923AD0")]
		private void add(byte[] a, byte[] b, int value)
		{
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E1")]
		[Address(RVA = "0x923010", Offset = "0x922410", VA = "0x10923010")]
		private void GenerateParams(int keyLength)
		{
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700004E")]
		private RandomNumberGenerator Random
		{
			[Token(Token = "0x60001E2")]
			[Address(RVA = "0x923C00", Offset = "0x923000", VA = "0x10923C00")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x00002D78 File Offset: 0x00000F78
		[Token(Token = "0x1700004F")]
		public override int KeySize
		{
			[Token(Token = "0x60001E3")]
			[Address(RVA = "0x923B70", Offset = "0x922F70", VA = "0x10923B70", Slot = "6")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x00002D90 File Offset: 0x00000F90
		[Token(Token = "0x17000050")]
		public bool PublicOnly
		{
			[Token(Token = "0x60001E4")]
			[Address(RVA = "0x923BA0", Offset = "0x922FA0", VA = "0x10923BA0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60001E5")]
		[Address(RVA = "0x923910", Offset = "0x922D10", VA = "0x10923910")]
		private byte[] NormalizeArray(byte[] array)
		{
			return null;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00002DA8 File Offset: 0x00000FA8
		[Token(Token = "0x60001E6")]
		[Address(RVA = "0x922BB0", Offset = "0x921FB0", VA = "0x10922BB0", Slot = "10")]
		public override DSAParameters ExportParameters(bool includePrivateParameters)
		{
			return default(DSAParameters);
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E7")]
		[Address(RVA = "0x923680", Offset = "0x922A80", VA = "0x10923680", Slot = "11")]
		public override void ImportParameters(DSAParameters parameters)
		{
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E8")]
		[Address(RVA = "0x922940", Offset = "0x921D40", VA = "0x10922940", Slot = "5")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060001E9 RID: 489 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x060001EA RID: 490 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000002")]
		public event DSAManaged.KeyGeneratedEventHandler KeyGenerated
		{
			[Token(Token = "0x60001E9")]
			[Address(RVA = "0x923A50", Offset = "0x922E50", VA = "0x10923A50")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x60001EA")]
			[Address(RVA = "0x923C20", Offset = "0x923020", VA = "0x10923C20")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x04000142 RID: 322
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000142")]
		private bool keypairGenerated;

		// Token: 0x04000143 RID: 323
		[FieldOffset(Offset = "0x11")]
		[Token(Token = "0x4000143")]
		private bool m_disposed;

		// Token: 0x04000144 RID: 324
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000144")]
		private BigInteger p;

		// Token: 0x04000145 RID: 325
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000145")]
		private BigInteger q;

		// Token: 0x04000146 RID: 326
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000146")]
		private BigInteger g;

		// Token: 0x04000147 RID: 327
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000147")]
		private BigInteger x;

		// Token: 0x04000148 RID: 328
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000148")]
		private BigInteger y;

		// Token: 0x04000149 RID: 329
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000149")]
		private BigInteger j;

		// Token: 0x0400014A RID: 330
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400014A")]
		private BigInteger seed;

		// Token: 0x0400014B RID: 331
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400014B")]
		private int counter;

		// Token: 0x0400014C RID: 332
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400014C")]
		private bool j_missing;

		// Token: 0x0400014D RID: 333
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400014D")]
		private RandomNumberGenerator rng;

		// Token: 0x0400014E RID: 334
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400014E")]
		[CompilerGenerated]
		private DSAManaged.KeyGeneratedEventHandler KeyGenerated;

		// Token: 0x0200004D RID: 77
		// (Invoke) Token: 0x060001EC RID: 492
		[Token(Token = "0x200004D")]
		public delegate void KeyGeneratedEventHandler(object sender, EventArgs e);
	}
}
