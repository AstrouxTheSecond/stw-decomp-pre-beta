using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Events;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine.SceneManagement
{
	// Token: 0x0200013C RID: 316
	[Token(Token = "0x200013C")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x25380", Offset = "0x24780")]
	public class SceneManager
	{
		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060007E3 RID: 2019 RVA: 0x000061F8 File Offset: 0x000043F8
		[Token(Token = "0x1700019A")]
		public static int sceneCount
		{
			[Token(Token = "0x60007E3")]
			[Address(RVA = "0xCA2C20", Offset = "0xCA2020", VA = "0x10CA2C20")]
			[NativeMethod]
			[Attribute(Name = "NativeMethodAttribute", RVA = "0x25540", Offset = "0x24940")]
			[Attribute(Name = "NativeHeaderAttribute", RVA = "0x25540", Offset = "0x24940")]
			[Attribute(Name = "StaticAccessorAttribute", RVA = "0x25540", Offset = "0x24940")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x00006210 File Offset: 0x00004410
		[Token(Token = "0x60007E4")]
		[Address(RVA = "0xCA1F60", Offset = "0xCA1360", VA = "0x10CA1F60")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x25670", Offset = "0x24A70")]
		public static Scene GetActiveScene()
		{
			return default(Scene);
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x00006228 File Offset: 0x00004428
		[Token(Token = "0x60007E5")]
		[Address(RVA = "0xCA2170", Offset = "0xCA1570", VA = "0x10CA2170")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x25670", Offset = "0x24A70")]
		public static Scene GetSceneByPath(string scenePath)
		{
			return default(Scene);
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x00006240 File Offset: 0x00004440
		[Token(Token = "0x60007E6")]
		[Address(RVA = "0xCA20C0", Offset = "0xCA14C0", VA = "0x10CA20C0")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x25670", Offset = "0x24A70")]
		public static Scene GetSceneByName(string name)
		{
			return default(Scene);
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x00006258 File Offset: 0x00004458
		[Token(Token = "0x60007E7")]
		[Address(RVA = "0xCA2010", Offset = "0xCA1410", VA = "0x10CA2010")]
		[NativeThrows]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x25780", Offset = "0x24B80")]
		public static Scene GetSceneAt(int index)
		{
			return default(Scene);
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007E8")]
		[Address(RVA = "0xCA23C0", Offset = "0xCA17C0", VA = "0x10CA23C0")]
		private static AsyncOperation LoadSceneAsyncNameIndexInternal(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame)
		{
			return null;
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007E9")]
		[Address(RVA = "0xCA2AA0", Offset = "0xCA1EA0", VA = "0x10CA2AA0")]
		private static AsyncOperation UnloadSceneNameIndexInternal(string sceneName, int sceneBuildIndex, bool immediately, UnloadSceneOptions options, out bool outSuccess)
		{
			return null;
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007EA")]
		[Address(RVA = "0xCA2960", Offset = "0xCA1D60", VA = "0x10CA2960")]
		[NativeThrows]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x25820", Offset = "0x24C20")]
		public static void MoveGameObjectToScene([NotNull] GameObject go, Scene scene)
		{
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060007EB RID: 2027 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x060007EC RID: 2028 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000006")]
		public static event UnityAction<Scene, LoadSceneMode> sceneLoaded
		{
			[Token(Token = "0x60007EB")]
			[Address(RVA = "0xCA2B60", Offset = "0xCA1F60", VA = "0x10CA2B60")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x60007EC")]
			[Address(RVA = "0xCA2C40", Offset = "0xCA2040", VA = "0x10CA2C40")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007ED")]
		[Address(RVA = "0xCA2830", Offset = "0xCA1C30", VA = "0x10CA2830")]
		public static void LoadScene(string sceneName, [Attribute(Name = "DefaultValueAttribute", RVA = "0x25960", Offset = "0x24D60")] LoadSceneMode mode)
		{
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007EE")]
		[Address(RVA = "0xCA28B0", Offset = "0xCA1CB0", VA = "0x10CA28B0")]
		[ExcludeFromDocs]
		public static void LoadScene(string sceneName)
		{
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x00006270 File Offset: 0x00004470
		[Token(Token = "0x60007EF")]
		[Address(RVA = "0xCA2640", Offset = "0xCA1A40", VA = "0x10CA2640")]
		public static Scene LoadScene(string sceneName, LoadSceneParameters parameters)
		{
			return default(Scene);
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007F0")]
		[Address(RVA = "0xCA26C0", Offset = "0xCA1AC0", VA = "0x10CA26C0")]
		public static void LoadScene(int sceneBuildIndex, [Attribute(Name = "DefaultValueAttribute", RVA = "0x25960", Offset = "0x24D60")] LoadSceneMode mode)
		{
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x00006288 File Offset: 0x00004488
		[Token(Token = "0x60007F1")]
		[Address(RVA = "0xCA27B0", Offset = "0xCA1BB0", VA = "0x10CA27B0")]
		public static Scene LoadScene(int sceneBuildIndex, LoadSceneParameters parameters)
		{
			return default(Scene);
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007F2")]
		[Address(RVA = "0xCA2580", Offset = "0xCA1980", VA = "0x10CA2580")]
		public static AsyncOperation LoadSceneAsync(string sceneName, [Attribute(Name = "DefaultValueAttribute", RVA = "0x25960", Offset = "0x24D60")] LoadSceneMode mode)
		{
			return null;
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007F3")]
		[Address(RVA = "0xCA2460", Offset = "0xCA1860", VA = "0x10CA2460")]
		[ExcludeFromDocs]
		public static AsyncOperation LoadSceneAsync(string sceneName)
		{
			return null;
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007F4")]
		[Address(RVA = "0xCA2520", Offset = "0xCA1920", VA = "0x10CA2520")]
		public static AsyncOperation LoadSceneAsync(string sceneName, LoadSceneParameters parameters)
		{
			return null;
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007F5")]
		[Address(RVA = "0xCA29D0", Offset = "0xCA1DD0", VA = "0x10CA29D0")]
		public static AsyncOperation UnloadSceneAsync(string sceneName, UnloadSceneOptions options)
		{
			return null;
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007F6")]
		[Address(RVA = "0xCA2290", Offset = "0xCA1690", VA = "0x10CA2290")]
		[RequiredByNativeCode]
		private static void Internal_SceneLoaded(Scene scene, LoadSceneMode mode)
		{
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007F7")]
		[Address(RVA = "0xCA2330", Offset = "0xCA1730", VA = "0x10CA2330")]
		[RequiredByNativeCode]
		private static void Internal_SceneUnloaded(Scene scene)
		{
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007F8")]
		[Address(RVA = "0xCA21F0", Offset = "0xCA15F0", VA = "0x10CA21F0")]
		[RequiredByNativeCode]
		private static void Internal_ActiveSceneChanged(Scene previousActiveScene, Scene newActiveScene)
		{
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60007F9")]
		[Address(RVA = "0xCA2B30", Offset = "0xCA1F30", VA = "0x10CA2B30")]
		static SceneManager()
		{
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007FA")]
		[Address(RVA = "0xCA1F30", Offset = "0xCA1330", VA = "0x10CA1F30")]
		private static void GetActiveScene_Injected(out Scene ret)
		{
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007FB")]
		[Address(RVA = "0xCA2140", Offset = "0xCA1540", VA = "0x10CA2140")]
		private static void GetSceneByPath_Injected(string scenePath, out Scene ret)
		{
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007FC")]
		[Address(RVA = "0xCA2090", Offset = "0xCA1490", VA = "0x10CA2090")]
		private static void GetSceneByName_Injected(string name, out Scene ret)
		{
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007FD")]
		[Address(RVA = "0xCA1FE0", Offset = "0xCA13E0", VA = "0x10CA1FE0")]
		private static void GetSceneAt_Injected(int index, out Scene ret)
		{
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007FE")]
		[Address(RVA = "0xCA2930", Offset = "0xCA1D30", VA = "0x10CA2930")]
		private static void MoveGameObjectToScene_Injected(GameObject go, ref Scene scene)
		{
		}

		// Token: 0x0400046D RID: 1133
		[Token(Token = "0x400046D")]
		internal static bool s_AllowLoadScene;

		// Token: 0x0400046E RID: 1134
		[Token(Token = "0x400046E")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static UnityAction<Scene, LoadSceneMode> sceneLoaded;

		// Token: 0x0400046F RID: 1135
		[Token(Token = "0x400046F")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static UnityAction<Scene> sceneUnloaded;

		// Token: 0x04000470 RID: 1136
		[Token(Token = "0x4000470")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static UnityAction<Scene, Scene> activeSceneChanged;
	}
}
