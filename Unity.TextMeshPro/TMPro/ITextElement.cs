using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace TMPro
{
	// Token: 0x0200006F RID: 111
	[Token(Token = "0x2000046")]
	public interface ITextElement
	{
		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060003AF RID: 943
		[Token(Token = "0x170000D7")]
		Material sharedMaterial { [Token(Token = "0x6000349")] [Address(Slot = "0")] get; }

		// Token: 0x060003B0 RID: 944
		[Token(Token = "0x600034A")]
		[Address(Slot = "1")]
		void Rebuild(CanvasUpdate update);

		// Token: 0x060003B1 RID: 945
		[Token(Token = "0x600034B")]
		[Address(Slot = "2")]
		int GetInstanceID();
	}
}
