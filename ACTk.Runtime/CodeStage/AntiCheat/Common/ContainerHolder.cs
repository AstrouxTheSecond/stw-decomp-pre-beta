using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AntiCheat.Common
{
	// Token: 0x0200004E RID: 78
	[Token(Token = "0x2000032")]
	internal class ContainerHolder
	{
		// Token: 0x06000452 RID: 1106 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003F4")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public ContainerHolder()
		{
		}

		// Token: 0x040001A0 RID: 416
		[Token(Token = "0x400012F")]
		public const string ContainerName = "Anti-Cheat Toolkit";

		// Token: 0x040001A1 RID: 417
		[Token(Token = "0x4000130")]
		public static GameObject container;
	}
}
