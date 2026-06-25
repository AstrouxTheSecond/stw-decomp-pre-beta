using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000017 RID: 23
	[Token(Token = "0x2000017")]
	internal class GUIStateObjects
	{
		// Token: 0x0600012C RID: 300 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x600012C")]
		[Address(RVA = "0xBA8B20", Offset = "0xBA7F20", VA = "0x10BA8B20")]
		internal static object GetStateObject(Type t, int controlID)
		{
			return null;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000207E File Offset: 0x0000027E
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600012D")]
		[Address(RVA = "0xBA8C10", Offset = "0xBA8010", VA = "0x10BA8C10")]
		static GUIStateObjects()
		{
		}

		// Token: 0x04000091 RID: 145
		[Token(Token = "0x4000091")]
		private static Dictionary<int, object> s_StateCache;
	}
}
