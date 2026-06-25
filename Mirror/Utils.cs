using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000084 RID: 132
	[Token(Token = "0x2000065")]
	public static class Utils
	{
		// Token: 0x060003D2 RID: 978 RVA: 0x000036D8 File Offset: 0x000018D8
		[Token(Token = "0x600038B")]
		[Address(RVA = "0x62B250", Offset = "0x62A650", VA = "0x1062B250")]
		public static uint GetTrueRandomUInt()
		{
			return 0U;
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x000036F0 File Offset: 0x000018F0
		[Token(Token = "0x600038C")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static bool IsPrefab(GameObject obj)
		{
			return default(bool);
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00003708 File Offset: 0x00001908
		[Token(Token = "0x600038D")]
		[Address(RVA = "0x62B540", Offset = "0x62A940", VA = "0x1062B540")]
		public static bool IsSceneObject(NetworkIdentity identity)
		{
			return default(bool);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00003720 File Offset: 0x00001920
		[Token(Token = "0x600038E")]
		[Address(RVA = "0x62B480", Offset = "0x62A880", VA = "0x1062B480")]
		public static bool IsSceneObjectWithPrefabParent(GameObject gameObject, out GameObject prefab)
		{
			return default(bool);
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x00003738 File Offset: 0x00001938
		[Token(Token = "0x600038F")]
		[Address(RVA = "0x62B390", Offset = "0x62A790", VA = "0x1062B390")]
		public static bool IsPointInScreen(Vector2 point)
		{
			return default(bool);
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000390")]
		[Address(RVA = "0x62B770", Offset = "0x62AB70", VA = "0x1062B770")]
		public static string PrettyBytes(long bytes)
		{
			return null;
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000391")]
		[Address(RVA = "0x62B8A0", Offset = "0x62ACA0", VA = "0x1062B8A0")]
		public static string PrettySeconds(double seconds)
		{
			return null;
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000392")]
		[Address(RVA = "0x62AF70", Offset = "0x62A370", VA = "0x1062AF70")]
		public static NetworkIdentity GetSpawnedInServerOrClient(uint netId)
		{
			return null;
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00003750 File Offset: 0x00001950
		[Token(Token = "0x6000393")]
		[Address(RVA = "0x62B5B0", Offset = "0x62A9B0", VA = "0x1062B5B0")]
		public static Rect KeepInScreen(Rect rect)
		{
			return default(Rect);
		}

		// Token: 0x060003DB RID: 987 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000394")]
		[Address(RVA = "0x62AEF0", Offset = "0x62A2F0", VA = "0x1062AEF0")]
		public static void CreateLocalConnections(out LocalConnectionToClient connectionToClient, out LocalConnectionToServer connectionToServer)
		{
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00003768 File Offset: 0x00001968
		[Token(Token = "0x6000395")]
		[Address(RVA = "0x62B3F0", Offset = "0x62A7F0", VA = "0x1062B3F0")]
		public static bool IsSceneActive(string scene)
		{
			return default(bool);
		}
	}
}
