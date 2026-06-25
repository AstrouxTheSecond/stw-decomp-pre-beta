using System;
using System.Runtime.InteropServices;
using System.Text;
using Cpp2IlInjected;

namespace System.IO
{
	// Token: 0x020002AE RID: 686
	[Token(Token = "0x20002AE")]
	internal class UnexceptionalStreamReader : StreamReader
	{
		// Token: 0x0600184E RID: 6222 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600184E")]
		[Address(RVA = "0x83EF70", Offset = "0x83E370", VA = "0x1083EF70")]
		static UnexceptionalStreamReader()
		{
		}

		// Token: 0x0600184F RID: 6223 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600184F")]
		[Address(RVA = "0x83F000", Offset = "0x83E400", VA = "0x1083F000")]
		public UnexceptionalStreamReader(Stream stream, Encoding encoding)
		{
		}

		// Token: 0x06001850 RID: 6224 RVA: 0x00010530 File Offset: 0x0000E730
		[Token(Token = "0x6001850")]
		[Address(RVA = "0x83EA30", Offset = "0x83DE30", VA = "0x1083EA30", Slot = "9")]
		public override int Peek()
		{
			return 0;
		}

		// Token: 0x06001851 RID: 6225 RVA: 0x00010548 File Offset: 0x0000E748
		[Token(Token = "0x6001851")]
		[Address(RVA = "0x83ECA0", Offset = "0x83E0A0", VA = "0x1083ECA0", Slot = "10")]
		public override int Read()
		{
			return 0;
		}

		// Token: 0x06001852 RID: 6226 RVA: 0x00010560 File Offset: 0x0000E760
		[Token(Token = "0x6001852")]
		[Address(RVA = "0x83ED70", Offset = "0x83E170", VA = "0x1083ED70", Slot = "11")]
		public override int Read([In] [Out] char[] dest_buffer, int index, int count)
		{
			return 0;
		}

		// Token: 0x06001853 RID: 6227 RVA: 0x00010578 File Offset: 0x0000E778
		[Token(Token = "0x6001853")]
		[Address(RVA = "0x83E8A0", Offset = "0x83DCA0", VA = "0x1083E8A0")]
		private bool CheckEOL(char current)
		{
			return default(bool);
		}

		// Token: 0x06001854 RID: 6228 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001854")]
		[Address(RVA = "0x83EB00", Offset = "0x83DF00", VA = "0x1083EB00", Slot = "13")]
		public override string ReadLine()
		{
			return null;
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001855")]
		[Address(RVA = "0x83EBD0", Offset = "0x83DFD0", VA = "0x1083EBD0", Slot = "12")]
		public override string ReadToEnd()
		{
			return null;
		}

		// Token: 0x04000CAC RID: 3244
		[Token(Token = "0x4000CAC")]
		private static bool[] newline;

		// Token: 0x04000CAD RID: 3245
		[Token(Token = "0x4000CAD")]
		private static char newlineChar;
	}
}
