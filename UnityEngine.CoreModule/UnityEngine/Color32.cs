using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000088 RID: 136
	[Token(Token = "0x2000088")]
	[UsedByNativeCode]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7320", Offset = "0x6720")]
	[StructLayout(2)]
	public struct Color32
	{
		// Token: 0x06000387 RID: 903 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000387")]
		[Address(RVA = "0xA8EB80", Offset = "0xA8DF80", VA = "0x10A8EB80")]
		public Color32(byte r, byte g, byte b, byte a)
		{
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00003BA0 File Offset: 0x00001DA0
		[Token(Token = "0x6000388")]
		[Address(RVA = "0xA8EBA0", Offset = "0xA8DFA0", VA = "0x10A8EBA0")]
		public static implicit operator Color32(Color c)
		{
			return default(Color32);
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00003BB8 File Offset: 0x00001DB8
		[Token(Token = "0x6000389")]
		[Address(RVA = "0xA8ED00", Offset = "0xA8E100", VA = "0x10A8ED00")]
		public static implicit operator Color(Color32 c)
		{
			return default(Color);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600038A")]
		[Address(RVA = "0xA8E9C0", Offset = "0xA8DDC0", VA = "0x10A8E9C0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x040002FB RID: 763
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40002FB")]
		[Ignore]
		private int rgba;

		// Token: 0x040002FC RID: 764
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40002FC")]
		public byte r;

		// Token: 0x040002FD RID: 765
		[Cpp2IlInjected.FieldOffset(Offset = "0x1")]
		[Token(Token = "0x40002FD")]
		public byte g;

		// Token: 0x040002FE RID: 766
		[Cpp2IlInjected.FieldOffset(Offset = "0x2")]
		[Token(Token = "0x40002FE")]
		public byte b;

		// Token: 0x040002FF RID: 767
		[Cpp2IlInjected.FieldOffset(Offset = "0x3")]
		[Token(Token = "0x40002FF")]
		public byte a;
	}
}
