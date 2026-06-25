using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200001B RID: 27
	[Token(Token = "0x200001B")]
	public class GUITargetAttribute : Attribute
	{
		// Token: 0x06000187 RID: 391 RVA: 0x000029E4 File Offset: 0x00000BE4
		[Token(Token = "0x6000187")]
		[Address(RVA = "0xBAADF0", Offset = "0xBAA1F0", VA = "0x10BAADF0")]
		[RequiredByNativeCode]
		private static int GetGUITargetAttrValue(Type klass, string methodName)
		{
			return 0;
		}

		// Token: 0x040000A9 RID: 169
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000A9")]
		internal int displayMask;
	}
}
