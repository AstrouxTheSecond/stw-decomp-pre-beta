using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Playables
{
	// Token: 0x020001FD RID: 509
	[Token(Token = "0x20001FD")]
	public interface IPlayableBehaviour
	{
		// Token: 0x060008DD RID: 2269
		[Token(Token = "0x60008DD")]
		[Address(Slot = "0")]
		[RequiredByNativeCode]
		void OnGraphStart(Playable playable);

		// Token: 0x060008DE RID: 2270
		[Token(Token = "0x60008DE")]
		[Address(Slot = "1")]
		[RequiredByNativeCode]
		void OnGraphStop(Playable playable);

		// Token: 0x060008DF RID: 2271
		[Token(Token = "0x60008DF")]
		[Address(Slot = "2")]
		[RequiredByNativeCode]
		void OnPlayableCreate(Playable playable);

		// Token: 0x060008E0 RID: 2272
		[Token(Token = "0x60008E0")]
		[Address(Slot = "3")]
		[RequiredByNativeCode]
		void OnPlayableDestroy(Playable playable);

		// Token: 0x060008E1 RID: 2273
		[Token(Token = "0x60008E1")]
		[Address(Slot = "4")]
		[RequiredByNativeCode]
		void OnBehaviourPlay(Playable playable, FrameData info);

		// Token: 0x060008E2 RID: 2274
		[Token(Token = "0x60008E2")]
		[Address(Slot = "5")]
		[RequiredByNativeCode]
		void OnBehaviourPause(Playable playable, FrameData info);

		// Token: 0x060008E3 RID: 2275
		[Token(Token = "0x60008E3")]
		[Address(Slot = "6")]
		[RequiredByNativeCode]
		void PrepareFrame(Playable playable, FrameData info);

		// Token: 0x060008E4 RID: 2276
		[Token(Token = "0x60008E4")]
		[Address(Slot = "7")]
		[RequiredByNativeCode]
		void ProcessFrame(Playable playable, FrameData info, object playerData);
	}
}
