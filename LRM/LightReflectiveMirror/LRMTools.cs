using System;
using Cpp2IlInjected;

namespace LightReflectiveMirror
{
	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000006")]
	public static class LRMTools
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001F")]
		[Address(RVA = "0xC1F200", Offset = "0xC1E600", VA = "0x10C1F200")]
		public static void WriteByte(this byte[] data, ref int position, byte value)
		{
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000020D0 File Offset: 0x000002D0
		[Token(Token = "0x6000020")]
		[Address(RVA = "0xC1EF60", Offset = "0xC1E360", VA = "0x10C1EF60")]
		public static byte ReadByte(this byte[] data, ref int position)
		{
			return 0;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000021")]
		[Address(RVA = "0xC1F200", Offset = "0xC1E600", VA = "0x10C1F200")]
		public static void WriteBool(this byte[] data, ref int position, bool value)
		{
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000020E8 File Offset: 0x000002E8
		[Token(Token = "0x6000022")]
		[Address(RVA = "0xC1EF00", Offset = "0xC1E300", VA = "0x10C1EF00")]
		public static bool ReadBool(this byte[] data, ref int position)
		{
			return default(bool);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000023")]
		[Address(RVA = "0xC1F330", Offset = "0xC1E730", VA = "0x10C1F330")]
		public static void WriteString(this byte[] data, ref int position, string value)
		{
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000024")]
		[Address(RVA = "0xC1F120", Offset = "0xC1E520", VA = "0x10C1F120")]
		public static string ReadString(this byte[] data, ref int position)
		{
			return null;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000025")]
		[Address(RVA = "0xC1F240", Offset = "0xC1E640", VA = "0x10C1F240")]
		public static void WriteBytes(this byte[] data, ref int position, byte[] value)
		{
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000026")]
		[Address(RVA = "0xC1EF90", Offset = "0xC1E390", VA = "0x10C1EF90")]
		public static byte[] ReadBytes(this byte[] data, ref int position)
		{
			return null;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000027")]
		[Address(RVA = "0xC1F2B0", Offset = "0xC1E6B0", VA = "0x10C1F2B0")]
		public static void WriteChar(this byte[] data, ref int position, char value)
		{
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002100 File Offset: 0x00000300
		[Token(Token = "0x6000028")]
		[Address(RVA = "0xC1F060", Offset = "0xC1E460", VA = "0x10C1F060")]
		public static char ReadChar(this byte[] data, ref int position)
		{
			return '\0';
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000029")]
		[Address(RVA = "0xC1F2F0", Offset = "0xC1E6F0", VA = "0x10C1F2F0")]
		public static void WriteInt(this byte[] data, ref int position, int value)
		{
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002118 File Offset: 0x00000318
		[Token(Token = "0x600002A")]
		[Address(RVA = "0xC1F0C0", Offset = "0xC1E4C0", VA = "0x10C1F0C0")]
		public static int ReadInt(this byte[] data, ref int position)
		{
			return 0;
		}
	}
}
