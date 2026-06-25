using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000095 RID: 149
	[Token(Token = "0x2000095")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0xD1F0", Offset = "0xC5F0")]
	public class PlayerPrefs
	{
		// Token: 0x060004A9 RID: 1193 RVA: 0x00004EF0 File Offset: 0x000030F0
		[Token(Token = "0x60004A9")]
		[Address(RVA = "0xA29100", Offset = "0xA28500", VA = "0x10A29100")]
		[NativeMethod]
		private static bool TrySetInt(string key, int value)
		{
			return default(bool);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00004F08 File Offset: 0x00003108
		[Token(Token = "0x60004AA")]
		[Address(RVA = "0xA29130", Offset = "0xA28530", VA = "0x10A29130")]
		[NativeMethod]
		private static bool TrySetSetString(string key, string value)
		{
			return default(bool);
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004AB")]
		[Address(RVA = "0xA29000", Offset = "0xA28400", VA = "0x10A29000")]
		public static void SetInt(string key, int value)
		{
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00004F20 File Offset: 0x00003120
		[Token(Token = "0x60004AC")]
		[Address(RVA = "0xA28EE0", Offset = "0xA282E0", VA = "0x10A28EE0")]
		public static int GetInt(string key, int defaultValue)
		{
			return 0;
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00004F38 File Offset: 0x00003138
		[Token(Token = "0x60004AD")]
		[Address(RVA = "0xA28EA0", Offset = "0xA282A0", VA = "0x10A28EA0")]
		public static float GetFloat(string key, float defaultValue)
		{
			return 0f;
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004AE")]
		[Address(RVA = "0xA29080", Offset = "0xA28480", VA = "0x10A29080")]
		public static void SetString(string key, string value)
		{
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004AF")]
		[Address(RVA = "0xA28F60", Offset = "0xA28360", VA = "0x10A28F60")]
		public static string GetString(string key, string defaultValue)
		{
			return null;
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004B0")]
		[Address(RVA = "0xA28F10", Offset = "0xA28310", VA = "0x10A28F10")]
		public static string GetString(string key)
		{
			return null;
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00004F50 File Offset: 0x00003150
		[Token(Token = "0x60004B1")]
		[Address(RVA = "0xA28F90", Offset = "0xA28390", VA = "0x10A28F90")]
		public static bool HasKey(string key)
		{
			return default(bool);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004B2")]
		[Address(RVA = "0xA28E70", Offset = "0xA28270", VA = "0x10A28E70")]
		public static void DeleteKey(string key)
		{
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004B3")]
		[Address(RVA = "0xA28E50", Offset = "0xA28250", VA = "0x10A28E50")]
		[NativeMethod]
		public static void DeleteAll()
		{
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004B4")]
		[Address(RVA = "0xA28FC0", Offset = "0xA283C0", VA = "0x10A28FC0")]
		[NativeMethod]
		public static void Save()
		{
		}
	}
}
