using System;
using Cpp2IlInjected;
using UnityEngine;

namespace LeoLuz.Extensions
{
	// Token: 0x02000012 RID: 18
	[Token(Token = "0x200000F")]
	public static class CanvasExtension
	{
		// Token: 0x06000079 RID: 121 RVA: 0x0000251C File Offset: 0x0000071C
		[Token(Token = "0x6000075")]
		[Address(RVA = "0x103F130", Offset = "0x103E530", VA = "0x1103F130")]
		public static Vector3 CanvasPositionToWorldPosition(this Canvas canvas, Vector3 position)
		{
			return default(Vector3);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00002534 File Offset: 0x00000734
		[Token(Token = "0x6000076")]
		[Address(RVA = "0x103F260", Offset = "0x103E660", VA = "0x1103F260")]
		public static Vector3 WorldPositionToCanvasPosition(this Canvas canvas, Vector3 position)
		{
			return default(Vector3);
		}
	}
}
