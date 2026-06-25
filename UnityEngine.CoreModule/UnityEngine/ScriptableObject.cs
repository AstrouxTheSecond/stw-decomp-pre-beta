using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000C2 RID: 194
	[Token(Token = "0x20000C2")]
	[RequiredByNativeCode]
	[ExtensionOfNativeClass]
	[Attribute(Name = "NativeClassAttribute", RVA = "0x171D0", Offset = "0x165D0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x171D0", Offset = "0x165D0")]
	[StructLayout(0)]
	public class ScriptableObject : Object
	{
		// Token: 0x06000571 RID: 1393 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000571")]
		[Address(RVA = "0xCA2FC0", Offset = "0xCA23C0", VA = "0x10CA2FC0")]
		public ScriptableObject()
		{
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000572")]
		[Address(RVA = "0xCA2F30", Offset = "0xCA2330", VA = "0x10CA2F30")]
		public static ScriptableObject CreateInstance(Type type)
		{
			return null;
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000573")]
		[Address(RVA = "0xBE2300", Offset = "0xBE1700", VA = "0x10BE2300")]
		public static T CreateInstance<T>() where T : ScriptableObject
		{
			return null;
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000574")]
		[Address(RVA = "0xCA2F90", Offset = "0xCA2390", VA = "0x10CA2F90")]
		[NativeMethod]
		private static void CreateScriptableObject([Writable] ScriptableObject self)
		{
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000575")]
		[Address(RVA = "0xCA2F60", Offset = "0xCA2360", VA = "0x10CA2F60")]
		[FreeFunction]
		internal static ScriptableObject CreateScriptableObjectInstanceFromType(Type type, bool applyDefaultsAndReset)
		{
			return null;
		}
	}
}
