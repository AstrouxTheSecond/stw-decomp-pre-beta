using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x3DEB0", Offset = "0x3D2B0")]
	public static class JsonUtility
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x1072FA0", Offset = "0x10723A0", VA = "0x11072FA0")]
		[FreeFunction]
		[ThreadSafe]
		private static string ToJsonInternal([NotNull] object obj, bool prettyPrint)
		{
			return null;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x1072E30", Offset = "0x1072230", VA = "0x11072E30")]
		[ThreadSafe]
		[FreeFunction]
		private static object FromJsonInternal(string json, object objectToOverwrite, Type type)
		{
			return null;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x1072FD0", Offset = "0x10723D0", VA = "0x11072FD0")]
		public static string ToJson(object obj)
		{
			return null;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x10730D0", Offset = "0x10724D0", VA = "0x110730D0")]
		public static string ToJson(object obj, bool prettyPrint)
		{
			return null;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000005")]
		[Address(RVA = "0xBE1120", Offset = "0xBE0520", VA = "0x10BE1120")]
		public static T FromJson<T>(string json)
		{
			return null;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000006")]
		[Address(RVA = "0x1072E60", Offset = "0x1072260", VA = "0x11072E60")]
		public static object FromJson(string json, Type type)
		{
			return null;
		}
	}
}
