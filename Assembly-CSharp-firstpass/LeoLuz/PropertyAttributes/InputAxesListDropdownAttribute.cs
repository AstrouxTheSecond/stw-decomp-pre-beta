using System;
using Cpp2IlInjected;
using UnityEngine;

namespace LeoLuz.PropertyAttributes
{
	// Token: 0x0200000E RID: 14
	[Token(Token = "0x200000B")]
	public class InputAxesListDropdownAttribute : PropertyAttribute
	{
		// Token: 0x06000075 RID: 117 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000071")]
		[Address(RVA = "0x103F5B0", Offset = "0x103E9B0", VA = "0x1103F5B0")]
		public InputAxesListDropdownAttribute(bool hideLabel = false)
		{
		}

		// Token: 0x04000048 RID: 72
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000042")]
		public bool hideLabel;
	}
}
