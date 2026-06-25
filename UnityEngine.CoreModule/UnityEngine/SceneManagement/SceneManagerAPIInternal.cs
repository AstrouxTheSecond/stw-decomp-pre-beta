using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine.SceneManagement
{
	// Token: 0x0200013B RID: 315
	[Token(Token = "0x200013B")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x25140", Offset = "0x24540")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x25140", Offset = "0x24540")]
	internal static class SceneManagerAPIInternal
	{
		// Token: 0x060007E0 RID: 2016 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007E0")]
		[Address(RVA = "0xCA1EB0", Offset = "0xCA12B0", VA = "0x10CA1EB0")]
		[NativeThrows]
		public static AsyncOperation LoadSceneAsyncNameIndexInternal(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame)
		{
			return null;
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007E1")]
		[Address(RVA = "0xCA1EF0", Offset = "0xCA12F0", VA = "0x10CA1EF0")]
		[NativeThrows]
		public static AsyncOperation UnloadSceneNameIndexInternal(string sceneName, int sceneBuildIndex, bool immediately, UnloadSceneOptions options, out bool outSuccess)
		{
			return null;
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007E2")]
		[Address(RVA = "0xCA1E70", Offset = "0xCA1270", VA = "0x10CA1E70")]
		private static AsyncOperation LoadSceneAsyncNameIndexInternal_Injected(string sceneName, int sceneBuildIndex, ref LoadSceneParameters parameters, bool mustCompleteNextFrame)
		{
			return null;
		}
	}
}
