using System;
using System.IO;
using System.Text;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000086 RID: 134
	[Token(Token = "0x2000086")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x6F80", Offset = "0x6380")]
	internal class UnityLogWriter : TextWriter
	{
		// Token: 0x06000364 RID: 868 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000364")]
		[Address(RVA = "0xCAA1F0", Offset = "0xCA95F0", VA = "0x10CAA1F0")]
		[ThreadAndSerializationSafe]
		public static void WriteStringToUnityLog(string s)
		{
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000365")]
		[Address(RVA = "0xCAA1C0", Offset = "0xCA95C0", VA = "0x10CAA1C0")]
		[FreeFunction]
		private static void WriteStringToUnityLogImpl(string s)
		{
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000366")]
		[Address(RVA = "0xCAA120", Offset = "0xCA9520", VA = "0x10CAA120")]
		public static void Init()
		{
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000367 RID: 871 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000D8")]
		public override Encoding Encoding
		{
			[Token(Token = "0x6000367")]
			[Address(RVA = "0xCAA320", Offset = "0xCA9720", VA = "0x10CAA320", Slot = "11")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000368")]
		[Address(RVA = "0xCAA220", Offset = "0xCA9620", VA = "0x10CAA220", Slot = "13")]
		public override void Write(char value)
		{
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000369")]
		[Address(RVA = "0xCAA2A0", Offset = "0xCA96A0", VA = "0x10CAA2A0", Slot = "16")]
		public override void Write(string s)
		{
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600036A")]
		[Address(RVA = "0xCAA260", Offset = "0xCA9660", VA = "0x10CAA260", Slot = "15")]
		public override void Write(char[] buffer, int index, int count)
		{
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600036B")]
		[Address(RVA = "0xCAA2D0", Offset = "0xCA96D0", VA = "0x10CAA2D0")]
		public UnityLogWriter()
		{
		}
	}
}
