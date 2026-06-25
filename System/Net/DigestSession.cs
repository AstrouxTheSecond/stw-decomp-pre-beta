using System;
using System.Security.Cryptography;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001BC RID: 444
	[Token(Token = "0x20001BC")]
	internal class DigestSession
	{
		// Token: 0x0600098E RID: 2446 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600098E")]
		[Address(RVA = "0x605BB0", Offset = "0x604FB0", VA = "0x10605BB0")]
		static DigestSession()
		{
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600098F")]
		[Address(RVA = "0x605BF0", Offset = "0x604FF0", VA = "0x10605BF0")]
		public DigestSession()
		{
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000990 RID: 2448 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001B3")]
		public string Algorithm
		{
			[Token(Token = "0x6000990")]
			[Address(RVA = "0x605C60", Offset = "0x605060", VA = "0x10605C60")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000991 RID: 2449 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001B4")]
		public string Realm
		{
			[Token(Token = "0x6000991")]
			[Address(RVA = "0x605E40", Offset = "0x605240", VA = "0x10605E40")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001B5")]
		public string Nonce
		{
			[Token(Token = "0x6000992")]
			[Address(RVA = "0x605D80", Offset = "0x605180", VA = "0x10605D80")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000993 RID: 2451 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001B6")]
		public string Opaque
		{
			[Token(Token = "0x6000993")]
			[Address(RVA = "0x605DC0", Offset = "0x6051C0", VA = "0x10605DC0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000994 RID: 2452 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001B7")]
		public string QOP
		{
			[Token(Token = "0x6000994")]
			[Address(RVA = "0x605E00", Offset = "0x605200", VA = "0x10605E00")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000995 RID: 2453 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001B8")]
		public string CNonce
		{
			[Token(Token = "0x6000995")]
			[Address(RVA = "0x605CA0", Offset = "0x6050A0", VA = "0x10605CA0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x00005568 File Offset: 0x00003768
		[Token(Token = "0x6000996")]
		[Address(RVA = "0x605790", Offset = "0x604B90", VA = "0x10605790")]
		public bool Parse(string challenge)
		{
			return default(bool);
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000997")]
		[Address(RVA = "0x605660", Offset = "0x604A60", VA = "0x10605660")]
		private string HashToHexString(string toBeHashed)
		{
			return null;
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000998")]
		[Address(RVA = "0x605470", Offset = "0x604870", VA = "0x10605470")]
		private string HA1(string username, string password)
		{
			return null;
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000999")]
		[Address(RVA = "0x6055A0", Offset = "0x6049A0", VA = "0x106055A0")]
		private string HA2(HttpWebRequest webRequest)
		{
			return null;
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600099A")]
		[Address(RVA = "0x6058C0", Offset = "0x604CC0", VA = "0x106058C0")]
		private string Response(string username, string password, HttpWebRequest webRequest)
		{
			return null;
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600099B")]
		[Address(RVA = "0x6050C0", Offset = "0x6044C0", VA = "0x106050C0")]
		public Authorization Authenticate(WebRequest webRequest, ICredentials credentials)
		{
			return null;
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x0600099C RID: 2460 RVA: 0x00005580 File Offset: 0x00003780
		[Token(Token = "0x170001B9")]
		public DateTime LastUse
		{
			[Token(Token = "0x600099C")]
			[Address(RVA = "0x605D70", Offset = "0x605170", VA = "0x10605D70")]
			get
			{
				return default(DateTime);
			}
		}

		// Token: 0x0400069C RID: 1692
		[Token(Token = "0x400069C")]
		private static RandomNumberGenerator rng;

		// Token: 0x0400069D RID: 1693
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400069D")]
		private DateTime lastUse;

		// Token: 0x0400069E RID: 1694
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400069E")]
		private int _nc;

		// Token: 0x0400069F RID: 1695
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400069F")]
		private HashAlgorithm hash;

		// Token: 0x040006A0 RID: 1696
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40006A0")]
		private DigestHeaderParser parser;

		// Token: 0x040006A1 RID: 1697
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40006A1")]
		private string _cnonce;
	}
}
