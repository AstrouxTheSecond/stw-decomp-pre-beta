using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine._Scripting.APIUpdating
{
	// Token: 0x020000F3 RID: 243
	[Token(Token = "0x20000F3")]
	internal class APIUpdaterRuntimeHelpers
	{
		// Token: 0x060006D0 RID: 1744 RVA: 0x00005E80 File Offset: 0x00004080
		[Token(Token = "0x60006D0")]
		[Address(RVA = "0xC9FC60", Offset = "0xC9F060", VA = "0x10C9FC60")]
		[RequiredByNativeCode]
		internal static bool GetMovedFromAttributeDataForType(Type sourceType, out string assembly, out string nsp, out string klass)
		{
			return default(bool);
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x00005E98 File Offset: 0x00004098
		[Token(Token = "0x60006D1")]
		[Address(RVA = "0xC9FD50", Offset = "0xC9F150", VA = "0x10C9FD50")]
		[RequiredByNativeCode]
		internal static bool GetObsoleteTypeRedirection(Type sourceType, out string assemblyName, out string nsp, out string className)
		{
			return default(bool);
		}
	}
}
