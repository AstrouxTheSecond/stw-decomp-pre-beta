using System;
using System.IO;
using System.Security.Cryptography;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x02000022 RID: 34
	[Token(Token = "0x200001C")]
	internal class ServerHandshake
	{
		// Token: 0x06000089 RID: 137 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000080")]
		[Address(RVA = "0xFEF260", Offset = "0xFEE660", VA = "0x10FEF260")]
		public ServerHandshake(BufferPool bufferPool, int handshakeMaxSize)
		{
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000081")]
		[Address(RVA = "0xFEECE0", Offset = "0xFEE0E0", VA = "0x10FEECE0", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000022C8 File Offset: 0x000004C8
		[Token(Token = "0x6000082")]
		[Address(RVA = "0xFEF030", Offset = "0xFEE430", VA = "0x10FEF030")]
		public bool TryHandshake(Connection conn)
		{
			return default(bool);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000083")]
		[Address(RVA = "0xFEEEA0", Offset = "0xFEE2A0", VA = "0x10FEEEA0")]
		private string ReadToEndForHandshake(Stream stream)
		{
			return null;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000022E0 File Offset: 0x000004E0
		[Token(Token = "0x6000084")]
		[Address(RVA = "0xFEEE30", Offset = "0xFEE230", VA = "0x10FEEE30")]
		private static bool IsGet(byte[] getHeader)
		{
			return default(bool);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000085")]
		[Address(RVA = "0xFEE840", Offset = "0xFEDC40", VA = "0x10FEE840")]
		private void AcceptHandshake(Stream stream, string msg)
		{
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000086")]
		[Address(RVA = "0xFEEDA0", Offset = "0xFEE1A0", VA = "0x10FEEDA0")]
		private static void GetKey(string msg, byte[] keyBuffer)
		{
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000087")]
		[Address(RVA = "0xFEEBB0", Offset = "0xFEDFB0", VA = "0x10FEEBB0")]
		private static void AppendGuid(byte[] keyBuffer)
		{
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000088")]
		[Address(RVA = "0xFEEC10", Offset = "0xFEE010", VA = "0x10FEEC10")]
		private byte[] CreateHash(byte[] keyBuffer)
		{
			return null;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000089")]
		[Address(RVA = "0xFEEC40", Offset = "0xFEE040", VA = "0x10FEEC40")]
		private static void CreateResponse(byte[] keyHash, byte[] responseBuffer)
		{
		}

		// Token: 0x04000062 RID: 98
		[Token(Token = "0x400004C")]
		private const int GetSize = 3;

		// Token: 0x04000063 RID: 99
		[Token(Token = "0x400004D")]
		private const int ResponseLength = 129;

		// Token: 0x04000064 RID: 100
		[Token(Token = "0x400004E")]
		private const int KeyLength = 24;

		// Token: 0x04000065 RID: 101
		[Token(Token = "0x400004F")]
		private const int MergedKeyLength = 60;

		// Token: 0x04000066 RID: 102
		[Token(Token = "0x4000050")]
		private const string KeyHeaderString = "\r\nSec-WebSocket-Key: ";

		// Token: 0x04000067 RID: 103
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000051")]
		private readonly int maxHttpHeaderSize;

		// Token: 0x04000068 RID: 104
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000052")]
		private readonly SHA1 sha1;

		// Token: 0x04000069 RID: 105
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000053")]
		private readonly BufferPool bufferPool;
	}
}
