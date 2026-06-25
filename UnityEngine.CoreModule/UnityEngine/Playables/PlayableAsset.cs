using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Playables
{
	// Token: 0x020001FF RID: 511
	[Token(Token = "0x20001FF")]
	[RequiredByNativeCode]
	[Serializable]
	public abstract class PlayableAsset : ScriptableObject
	{
		// Token: 0x060008EA RID: 2282
		[Token(Token = "0x60008EA")]
		[Address(Slot = "4")]
		public abstract Playable CreatePlayable(PlayableGraph graph, GameObject owner);

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060008EB RID: 2283 RVA: 0x00006750 File Offset: 0x00004950
		[Token(Token = "0x170001C1")]
		public virtual double duration
		{
			[Token(Token = "0x60008EB")]
			[Address(RVA = "0xA267A0", Offset = "0xA25BA0", VA = "0x10A267A0", Slot = "5")]
			get
			{
				return 0.0;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060008EC RID: 2284 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001C2")]
		public virtual IEnumerable<PlayableBinding> outputs
		{
			[Token(Token = "0x60008EC")]
			[Address(RVA = "0xA267F0", Offset = "0xA25BF0", VA = "0x10A267F0", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008ED")]
		[Address(RVA = "0xA265D0", Offset = "0xA259D0", VA = "0x10A265D0")]
		[RequiredByNativeCode]
		internal static void Internal_CreatePlayable(PlayableAsset asset, PlayableGraph graph, GameObject go, IntPtr ptr)
		{
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008EE")]
		[Address(RVA = "0xA26770", Offset = "0xA25B70", VA = "0x10A26770")]
		[RequiredByNativeCode]
		internal static void Internal_GetPlayableAssetDuration(PlayableAsset asset, IntPtr ptrToDouble)
		{
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008EF")]
		[Address(RVA = "0x2B5460", Offset = "0x2B4860", VA = "0x102B5460")]
		protected PlayableAsset()
		{
		}
	}
}
