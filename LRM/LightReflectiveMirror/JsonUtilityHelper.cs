using System;
using Cpp2IlInjected;

namespace LightReflectiveMirror
{
	// Token: 0x02000008 RID: 8
	[Token(Token = "0x2000008")]
	internal static class JsonUtilityHelper
	{
		// Token: 0x0600002C RID: 44 RVA: 0x00002130 File Offset: 0x00000330
		[Token(Token = "0x600002C")]
		[Address(RVA = "0xC1E310", Offset = "0xC1D710", VA = "0x10C1E310")]
		public static bool IsJsonArray(string json)
		{
			return default(bool);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600002D")]
		[Address(RVA = "0xBE0F20", Offset = "0xBE0320", VA = "0x10BE0F20")]
		public static T[] FromJson<T>(string json)
		{
			return null;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600002E")]
		[Address(RVA = "0x5A1E50", Offset = "0x5A1250", VA = "0x105A1E50")]
		public static string ToJson<T>(T[] array)
		{
			return null;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600002F")]
		[Address(RVA = "0x5A1EB0", Offset = "0x5A12B0", VA = "0x105A1EB0")]
		public static string ToJson<T>(T[] array, bool prettyPrint)
		{
			return null;
		}

		// Token: 0x02000009 RID: 9
		[Token(Token = "0x2000009")]
		[Serializable]
		private class JsonWrapper<T>
		{
			// Token: 0x06000030 RID: 48 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000030")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public JsonWrapper()
			{
			}

			// Token: 0x0400000D RID: 13
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400000D")]
			public T[] Items;
		}
	}
}
