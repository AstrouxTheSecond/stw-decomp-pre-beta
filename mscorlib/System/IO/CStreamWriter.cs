using System;
using System.Text;
using Cpp2IlInjected;

namespace System.IO
{
	// Token: 0x020002B1 RID: 689
	[Token(Token = "0x20002B1")]
	internal class CStreamWriter : StreamWriter
	{
		// Token: 0x06001862 RID: 6242 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001862")]
		[Address(RVA = "0x7E6E30", Offset = "0x7E6230", VA = "0x107E6E30")]
		public CStreamWriter(Stream stream, Encoding encoding, bool leaveOpen)
		{
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001863")]
		[Address(RVA = "0x7E6A10", Offset = "0x7E5E10", VA = "0x107E6A10", Slot = "15")]
		public override void Write(char[] buffer, int index, int count)
		{
		}

		// Token: 0x06001864 RID: 6244 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001864")]
		[Address(RVA = "0x7E6CA0", Offset = "0x7E60A0", VA = "0x107E6CA0", Slot = "13")]
		public override void Write(char val)
		{
		}

		// Token: 0x06001865 RID: 6245 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001865")]
		[Address(RVA = "0x7E6830", Offset = "0x7E5C30", VA = "0x107E6830")]
		public void InternalWriteString(string val)
		{
		}

		// Token: 0x06001866 RID: 6246 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001866")]
		[Address(RVA = "0x7E6640", Offset = "0x7E5A40", VA = "0x107E6640")]
		public void InternalWriteChar(char val)
		{
		}

		// Token: 0x06001867 RID: 6247 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001867")]
		[Address(RVA = "0x7E6760", Offset = "0x7E5B60", VA = "0x107E6760")]
		public void InternalWriteChars(char[] buffer, int n)
		{
		}

		// Token: 0x06001868 RID: 6248 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001868")]
		[Address(RVA = "0x7E6E00", Offset = "0x7E6200", VA = "0x107E6E00", Slot = "14")]
		public override void Write(char[] val)
		{
		}

		// Token: 0x06001869 RID: 6249 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001869")]
		[Address(RVA = "0x7E6900", Offset = "0x7E5D00", VA = "0x107E6900", Slot = "16")]
		public override void Write(string val)
		{
		}

		// Token: 0x04000CAF RID: 3247
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000CAF")]
		private TermInfoDriver driver;
	}
}
