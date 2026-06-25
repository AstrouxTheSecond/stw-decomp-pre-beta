using System;
using System.Runtime.InteropServices;
using System.Text;
using Cpp2IlInjected;

namespace System.IO
{
	// Token: 0x020002B0 RID: 688
	[Token(Token = "0x20002B0")]
	internal class CStreamReader : StreamReader
	{
		// Token: 0x0600185C RID: 6236 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600185C")]
		[Address(RVA = "0x7E6540", Offset = "0x7E5940", VA = "0x107E6540")]
		public CStreamReader(Stream stream, Encoding encoding)
		{
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x00010590 File Offset: 0x0000E790
		[Token(Token = "0x600185D")]
		[Address(RVA = "0x7E5FF0", Offset = "0x7E53F0", VA = "0x107E5FF0", Slot = "9")]
		public override int Peek()
		{
			return 0;
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x000105A8 File Offset: 0x0000E7A8
		[Token(Token = "0x600185E")]
		[Address(RVA = "0x7E6450", Offset = "0x7E5850", VA = "0x107E6450", Slot = "10")]
		public override int Read()
		{
			return 0;
		}

		// Token: 0x0600185F RID: 6239 RVA: 0x000105C0 File Offset: 0x0000E7C0
		[Token(Token = "0x600185F")]
		[Address(RVA = "0x7E62B0", Offset = "0x7E56B0", VA = "0x107E62B0", Slot = "11")]
		public override int Read([In] [Out] char[] dest, int index, int count)
		{
			return 0;
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001860")]
		[Address(RVA = "0x7E6110", Offset = "0x7E5510", VA = "0x107E6110", Slot = "13")]
		public override string ReadLine()
		{
			return null;
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001861")]
		[Address(RVA = "0x7E61E0", Offset = "0x7E55E0", VA = "0x107E61E0", Slot = "12")]
		public override string ReadToEnd()
		{
			return null;
		}

		// Token: 0x04000CAE RID: 3246
		[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000CAE")]
		private TermInfoDriver driver;
	}
}
