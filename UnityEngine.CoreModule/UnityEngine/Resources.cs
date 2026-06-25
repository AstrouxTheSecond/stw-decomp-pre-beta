using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x020000A1 RID: 161
	[Token(Token = "0x20000A1")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0xF030", Offset = "0xE430")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0xF030", Offset = "0xE430")]
	public sealed class Resources
	{
		// Token: 0x060004CC RID: 1228 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004CC")]
		[Address(RVA = "0xBE2060", Offset = "0xBE1460", VA = "0x10BE2060")]
		internal static T[] ConvertObjects<T>(Object[] rawObjects) where T : Object
		{
			return null;
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004CD")]
		[Address(RVA = "0xA314B0", Offset = "0xA308B0", VA = "0x10A314B0")]
		[FreeFunction]
		[Attribute(Name = "TypeInferenceRuleAttribute", RVA = "0x102C0", Offset = "0xF6C0")]
		[Attribute(Name = "FreeFunctionAttribute", RVA = "0x102C0", Offset = "0xF6C0")]
		public static Object[] FindObjectsOfTypeAll(Type type)
		{
			return null;
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004CE")]
		[Address(RVA = "0xBE2150", Offset = "0xBE1550", VA = "0x10BE2150")]
		public static T[] FindObjectsOfTypeAll<T>() where T : Object
		{
			return null;
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004CF")]
		[Address(RVA = "0xA31510", Offset = "0xA30910", VA = "0x10A31510")]
		public static Object Load(string path)
		{
			return null;
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004D0")]
		[Address(RVA = "0xBE2260", Offset = "0xBE1660", VA = "0x10BE2260")]
		public static T Load<T>(string path) where T : Object
		{
			return null;
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004D1")]
		[Address(RVA = "0xA31590", Offset = "0xA30990", VA = "0x10A31590")]
		[NativeThrows]
		[FreeFunction]
		[Attribute(Name = "TypeInferenceRuleAttribute", RVA = "0x10380", Offset = "0xF780")]
		[Attribute(Name = "FreeFunctionAttribute", RVA = "0x10380", Offset = "0xF780")]
		public static Object Load(string path, [NotNull] Type systemTypeInstance)
		{
			return null;
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004D2")]
		[Address(RVA = "0xA314E0", Offset = "0xA308E0", VA = "0x10A314E0")]
		[FreeFunction]
		[Attribute(Name = "FreeFunctionAttribute", RVA = "0x10550", Offset = "0xF950")]
		[Attribute(Name = "TypeInferenceRuleAttribute", RVA = "0x10550", Offset = "0xF950")]
		public static Object GetBuiltinResource([NotNull] Type type, string path)
		{
			return null;
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004D3")]
		[Address(RVA = "0xBE21C0", Offset = "0xBE15C0", VA = "0x10BE21C0")]
		public static T GetBuiltinResource<T>(string path) where T : Object
		{
			return null;
		}
	}
}
