using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace LeoLuz.PlugAndPlayJoystick
{
	// Token: 0x02000007 RID: 7
	[Token(Token = "0x2000005")]
	public class ButtonBase : MonoBehaviour
	{
		// Token: 0x06000052 RID: 82 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600004E")]
		[Address(RVA = "0x103F0A0", Offset = "0x103E4A0", VA = "0x1103F0A0", Slot = "4")]
		public virtual void Start()
		{
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600004F")]
		[Address(RVA = "0x103F0A0", Offset = "0x103E4A0", VA = "0x1103F0A0")]
		protected void initialize()
		{
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000050")]
		[Address(RVA = "0x103EFA0", Offset = "0x103E3A0", VA = "0x1103EFA0", Slot = "5")]
		public virtual void Disable()
		{
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000051")]
		[Address(RVA = "0x103F020", Offset = "0x103E420", VA = "0x1103F020", Slot = "6")]
		public virtual void Enable()
		{
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000052")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		public ButtonBase()
		{
		}

		// Token: 0x0400002F RID: 47
		[Token(Token = "0x400002C")]
		public static List<ButtonBase> ButtonsList;
	}
}
