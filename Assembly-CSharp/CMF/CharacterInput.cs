using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CMF
{
	// Token: 0x02000136 RID: 310
	[Token(Token = "0x2000136")]
	public abstract class CharacterInput : MonoBehaviour
	{
		// Token: 0x060035C6 RID: 13766
		[Token(Token = "0x60035C6")]
		[Address(Slot = "4")]
		public abstract float GetHorizontalMovementInput();

		// Token: 0x060035C7 RID: 13767
		[Token(Token = "0x60035C7")]
		[Address(Slot = "5")]
		public abstract float GetVerticalMovementInput();

		// Token: 0x060035C8 RID: 13768
		[Token(Token = "0x60035C8")]
		[Address(Slot = "6")]
		public abstract bool IsJumpKeyPressed();

		// Token: 0x060035C9 RID: 13769
		[Token(Token = "0x60035C9")]
		[Address(Slot = "7")]
		public abstract bool IsSprintKeyPressed();

		// Token: 0x060035CA RID: 13770 RVA: 0x00130C04 File Offset: 0x0012EE04
		[Token(Token = "0x60035CA")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		protected CharacterInput()
		{
		}
	}
}
