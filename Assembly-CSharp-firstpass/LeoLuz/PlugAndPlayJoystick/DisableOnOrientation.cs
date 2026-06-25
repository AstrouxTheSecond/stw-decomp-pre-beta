using System;
using Cpp2IlInjected;
using UnityEngine;

namespace LeoLuz.PlugAndPlayJoystick
{
	// Token: 0x02000008 RID: 8
	[Token(Token = "0x2000006")]
	public class DisableOnOrientation : MonoBehaviour
	{
		// Token: 0x06000057 RID: 87 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000053")]
		[Address(RVA = "0x103F3C0", Offset = "0x103E7C0", VA = "0x1103F3C0")]
		private void Update()
		{
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000024EC File Offset: 0x000006EC
		[Token(Token = "0x6000054")]
		[Address(RVA = "0x103F390", Offset = "0x103E790", VA = "0x1103F390")]
		private bool IsPortrait()
		{
			return default(bool);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000055")]
		[Address(RVA = "0x103F490", Offset = "0x103E890", VA = "0x1103F490")]
		private void disable()
		{
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000056")]
		[Address(RVA = "0x103F520", Offset = "0x103E920", VA = "0x1103F520")]
		private void enable()
		{
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000057")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		public DisableOnOrientation()
		{
		}

		// Token: 0x04000030 RID: 48
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400002D")]
		public DisableOnOrientation.Orientation DisableOn;

		// Token: 0x04000031 RID: 49
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400002E")]
		private bool disabled;

		// Token: 0x02000009 RID: 9
		[Token(Token = "0x200001B")]
		public enum Orientation
		{
			// Token: 0x04000033 RID: 51
			[Token(Token = "0x400004E")]
			portrait,
			// Token: 0x04000034 RID: 52
			[Token(Token = "0x400004F")]
			landscape
		}
	}
}
