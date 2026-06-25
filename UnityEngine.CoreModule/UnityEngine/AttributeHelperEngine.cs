using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000A3 RID: 163
	[Token(Token = "0x20000A3")]
	internal class AttributeHelperEngine
	{
		// Token: 0x060004DA RID: 1242 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004DA")]
		[Address(RVA = "0xA8BCB0", Offset = "0xA8B0B0", VA = "0x10A8BCB0")]
		[RequiredByNativeCode]
		private static Type GetParentTypeDisallowingMultipleInclusion(Type type)
		{
			return null;
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004DB")]
		[Address(RVA = "0xA8BD70", Offset = "0xA8B170", VA = "0x10A8BD70")]
		[RequiredByNativeCode]
		private static Type[] GetRequiredComponents(Type klass)
		{
			return null;
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00005070 File Offset: 0x00003270
		[Token(Token = "0x60004DC")]
		[Address(RVA = "0xA8BBD0", Offset = "0xA8AFD0", VA = "0x10A8BBD0")]
		private static int GetExecuteMode(Type klass)
		{
			return 0;
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00005088 File Offset: 0x00003288
		[Token(Token = "0x60004DD")]
		[Address(RVA = "0xA8BAD0", Offset = "0xA8AED0", VA = "0x10A8BAD0")]
		[RequiredByNativeCode]
		private static int CheckIsEditorScript(Type klass)
		{
			return 0;
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x000050A0 File Offset: 0x000032A0
		[Token(Token = "0x60004DE")]
		[Address(RVA = "0xA8BB70", Offset = "0xA8AF70", VA = "0x10A8BB70")]
		[RequiredByNativeCode]
		private static int GetDefaultExecutionOrderFor(Type klass)
		{
			return 0;
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004DF")]
		[Address(RVA = "0xBDDD70", Offset = "0xBDD170", VA = "0x10BDDD70")]
		private static T GetCustomAttributeOfType<T>(Type klass) where T : Attribute
		{
			return null;
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60004E0")]
		[Address(RVA = "0xA8C050", Offset = "0xA8B450", VA = "0x10A8C050")]
		static AttributeHelperEngine()
		{
		}

		// Token: 0x04000361 RID: 865
		[Token(Token = "0x4000361")]
		public static DisallowMultipleComponent[] _disallowMultipleComponentArray;

		// Token: 0x04000362 RID: 866
		[Token(Token = "0x4000362")]
		public static ExecuteInEditMode[] _executeInEditModeArray;

		// Token: 0x04000363 RID: 867
		[Token(Token = "0x4000363")]
		public static RequireComponent[] _requireComponentArray;
	}
}
