using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200002B RID: 43
	[Token(Token = "0x200002B")]
	public class VisualElementFocusChangeDirection : FocusChangeDirection
	{
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x17000054")]
		public static FocusChangeDirection left
		{
			[Token(Token = "0x60000E7")]
			[Address(RVA = "0x105F490", Offset = "0x105E890", VA = "0x1105F490")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x17000055")]
		public static FocusChangeDirection right
		{
			[Token(Token = "0x60000E8")]
			[Address(RVA = "0x105F4E0", Offset = "0x105E8E0", VA = "0x1105F4E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E9")]
		[Address(RVA = "0x105F440", Offset = "0x105E840", VA = "0x1105F440")]
		protected VisualElementFocusChangeDirection(int value)
		{
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60000EA")]
		[Address(RVA = "0x105F290", Offset = "0x105E690", VA = "0x1105F290")]
		static VisualElementFocusChangeDirection()
		{
		}

		// Token: 0x040000AA RID: 170
		[Token(Token = "0x40000AA")]
		private static readonly VisualElementFocusChangeDirection s_Left;

		// Token: 0x040000AB RID: 171
		[Token(Token = "0x40000AB")]
		private static readonly VisualElementFocusChangeDirection s_Right;
	}
}
