using System;
using System.Text;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x020001A1 RID: 417
	[Token(Token = "0x20001A1")]
	internal class PointerSpec : ModifierSpec
	{
		// Token: 0x06000F99 RID: 3993 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F99")]
		[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
		internal PointerSpec(int pointer_level)
		{
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F9A")]
		[Address(RVA = "0xB0A6D0", Offset = "0xB09AD0", VA = "0x10B0A6D0", Slot = "4")]
		public Type Resolve(Type type)
		{
			return null;
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F9B")]
		[Address(RVA = "0xB0A6A0", Offset = "0xB09AA0", VA = "0x10B0A6A0", Slot = "5")]
		public StringBuilder Append(StringBuilder sb)
		{
			return null;
		}

		// Token: 0x06000F9C RID: 3996 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F9C")]
		[Address(RVA = "0xB0A710", Offset = "0xB09B10", VA = "0x10B0A710", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000862 RID: 2146
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000862")]
		private int pointer_level;
	}
}
