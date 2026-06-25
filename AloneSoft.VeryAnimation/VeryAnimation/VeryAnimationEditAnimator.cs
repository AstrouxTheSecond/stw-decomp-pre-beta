using System;
using Cpp2IlInjected;
using UnityEngine;

namespace VeryAnimation
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[RequireComponent(typeof(Animator))]
	public class VeryAnimationEditAnimator : MonoBehaviour
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x1072D90", Offset = "0x1072190", VA = "0x11072D90")]
		private void Awake()
		{
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		public VeryAnimationEditAnimator()
		{
		}
	}
}
