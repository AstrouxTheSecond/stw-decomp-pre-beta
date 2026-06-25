using System;
using Cpp2IlInjected;

namespace UnityEngine.SceneManagement
{
	// Token: 0x0200013F RID: 319
	[Token(Token = "0x200013F")]
	[Serializable]
	public struct LoadSceneParameters
	{
		// Token: 0x060007FF RID: 2047 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007FF")]
		[Address(RVA = "0xA219A0", Offset = "0xA20DA0", VA = "0x10A219A0")]
		public LoadSceneParameters(LoadSceneMode mode)
		{
		}

		// Token: 0x04000478 RID: 1144
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000478")]
		[SerializeField]
		private LoadSceneMode m_LoadSceneMode;

		// Token: 0x04000479 RID: 1145
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000479")]
		[SerializeField]
		private LocalPhysicsMode m_LocalPhysicsMode;
	}
}
