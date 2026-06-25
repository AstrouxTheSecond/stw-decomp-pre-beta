using System;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200004C RID: 76
	[Token(Token = "0x200002D")]
	[Serializable]
	public abstract class TMP_InputValidator : ScriptableObject
	{
		// Token: 0x06000293 RID: 659
		[Token(Token = "0x6000245")]
		[Address(Slot = "4")]
		public abstract char Validate(ref string text, ref int pos, char ch);

		// Token: 0x06000294 RID: 660 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000246")]
		[Address(RVA = "0x2B5460", Offset = "0x2B4860", VA = "0x102B5460")]
		protected TMP_InputValidator()
		{
		}
	}
}
