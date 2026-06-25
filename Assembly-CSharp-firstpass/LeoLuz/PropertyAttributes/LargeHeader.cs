using System;
using Cpp2IlInjected;
using UnityEngine;

namespace LeoLuz.PropertyAttributes
{
	// Token: 0x0200000F RID: 15
	[Token(Token = "0x200000C")]
	public class LargeHeader : PropertyAttribute
	{
		// Token: 0x06000076 RID: 118 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000072")]
		[Address(RVA = "0x1040A70", Offset = "0x103FE70", VA = "0x11040A70")]
		public LargeHeader(string name, string _color = "cyan", int size = 17)
		{
		}

		// Token: 0x04000049 RID: 73
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000043")]
		public string name;

		// Token: 0x0400004A RID: 74
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000044")]
		public string color;

		// Token: 0x0400004B RID: 75
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000045")]
		public int Size;
	}
}
