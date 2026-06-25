using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Playables
{
	// Token: 0x02000200 RID: 512
	[Token(Token = "0x2000200")]
	[RequiredByNativeCode]
	[Serializable]
	public abstract class PlayableBehaviour : IPlayableBehaviour, ICloneable
	{
		// Token: 0x060008F0 RID: 2288 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008F0")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public PlayableBehaviour()
		{
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008F1")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "13")]
		public virtual void OnGraphStart(Playable playable)
		{
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008F2")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "14")]
		public virtual void OnGraphStop(Playable playable)
		{
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008F3")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "15")]
		public virtual void OnPlayableCreate(Playable playable)
		{
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008F4")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "16")]
		public virtual void OnPlayableDestroy(Playable playable)
		{
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008F5")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "17")]
		public virtual void OnBehaviourPlay(Playable playable, FrameData info)
		{
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008F6")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "18")]
		public virtual void OnBehaviourPause(Playable playable, FrameData info)
		{
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008F7")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "19")]
		public virtual void PrepareFrame(Playable playable, FrameData info)
		{
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008F8")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "20")]
		public virtual void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60008F9")]
		[Address(RVA = "0x423E20", Offset = "0x423220", VA = "0x10423E20", Slot = "21")]
		public virtual object Clone()
		{
			return null;
		}
	}
}
