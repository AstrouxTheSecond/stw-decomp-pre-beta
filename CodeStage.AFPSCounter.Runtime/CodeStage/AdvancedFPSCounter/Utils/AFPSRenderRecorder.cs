using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AdvancedFPSCounter.Utils
{
	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000006")]
	[DisallowMultipleComponent]
	public class AFPSRenderRecorder : MonoBehaviour
	{
		// Token: 0x0600004E RID: 78 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600004E")]
		[Address(RVA = "0xE8AE60", Offset = "0xE8A260", VA = "0x10E8AE60")]
		private void OnPreCull()
		{
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600004F")]
		[Address(RVA = "0xE8AD50", Offset = "0xE8A150", VA = "0x10E8AD50")]
		private void OnPostRender()
		{
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000050")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		public AFPSRenderRecorder()
		{
		}

		// Token: 0x04000037 RID: 55
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000037")]
		private bool recording;

		// Token: 0x04000038 RID: 56
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000038")]
		private float renderTime;
	}
}
