using System;
using System.IO;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200042B RID: 1067
	[Token(Token = "0x200042B")]
	internal sealed class MessageEnd
	{
		// Token: 0x0600221B RID: 8731 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600221B")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal MessageEnd()
		{
		}

		// Token: 0x0600221C RID: 8732 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600221C")]
		[Address(RVA = "0x6656C0", Offset = "0x664AC0", VA = "0x106656C0", Slot = "4")]
		public void Write(__BinaryWriter sout)
		{
		}

		// Token: 0x0600221D RID: 8733 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600221D")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		public void Read(__BinaryParser input)
		{
		}

		// Token: 0x0600221E RID: 8734 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600221E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void Dump()
		{
		}

		// Token: 0x0600221F RID: 8735 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600221F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void Dump(Stream sout)
		{
		}
	}
}
