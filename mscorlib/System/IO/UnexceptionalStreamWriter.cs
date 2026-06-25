using System;
using System.Text;
using Cpp2IlInjected;

namespace System.IO
{
	// Token: 0x020002AF RID: 687
	[Token(Token = "0x20002AF")]
	internal class UnexceptionalStreamWriter : StreamWriter
	{
		// Token: 0x06001856 RID: 6230 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001856")]
		[Address(RVA = "0x83F450", Offset = "0x83E850", VA = "0x1083F450")]
		public UnexceptionalStreamWriter(Stream stream, Encoding encoding)
		{
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001857")]
		[Address(RVA = "0x83F050", Offset = "0x83E450", VA = "0x1083F050", Slot = "10")]
		public override void Flush()
		{
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001858")]
		[Address(RVA = "0x83F380", Offset = "0x83E780", VA = "0x1083F380", Slot = "15")]
		public override void Write(char[] buffer, int index, int count)
		{
		}

		// Token: 0x06001859 RID: 6233 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001859")]
		[Address(RVA = "0x83F110", Offset = "0x83E510", VA = "0x1083F110", Slot = "13")]
		public override void Write(char value)
		{
		}

		// Token: 0x0600185A RID: 6234 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600185A")]
		[Address(RVA = "0x83F2B0", Offset = "0x83E6B0", VA = "0x1083F2B0", Slot = "14")]
		public override void Write(char[] value)
		{
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600185B")]
		[Address(RVA = "0x83F1E0", Offset = "0x83E5E0", VA = "0x1083F1E0", Slot = "16")]
		public override void Write(string value)
		{
		}
	}
}
