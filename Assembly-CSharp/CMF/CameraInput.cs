using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CMF
{
	// Token: 0x02000133 RID: 307
	[Token(Token = "0x2000133")]
	public abstract class CameraInput : MonoBehaviour
	{
		// Token: 0x0600352A RID: 13610
		[Token(Token = "0x600352A")]
		[Address(Slot = "4")]
		public abstract float GetHorizontalCameraInput();

		// Token: 0x0600352B RID: 13611
		[Token(Token = "0x600352B")]
		[Address(Slot = "5")]
		public abstract float GetVerticalCameraInput();

		// Token: 0x0600352C RID: 13612 RVA: 0x0012F128 File Offset: 0x0012D328
		[Token(Token = "0x600352C")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		protected CameraInput()
		{
		}
	}
}
