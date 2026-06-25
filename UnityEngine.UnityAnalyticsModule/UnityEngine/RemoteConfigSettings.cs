using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000004 RID: 4
	[Token(Token = "0x2000004")]
	[ExcludeFromDocs]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2E5F0", Offset = "0x2D9F0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2E5F0", Offset = "0x2D9F0")]
	[StructLayout(0)]
	public class RemoteConfigSettings
	{
		// Token: 0x06000008 RID: 8 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x10712D0", Offset = "0x10706D0", VA = "0x110712D0")]
		[RequiredByNativeCode]
		internal static void RemoteConfigSettingsUpdated(RemoteConfigSettings rcs, bool wasLastUpdatedFromServer)
		{
		}

		// Token: 0x04000004 RID: 4
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000004")]
		[NonSerialized]
		internal IntPtr m_Ptr;

		// Token: 0x04000005 RID: 5
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000005")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private Action<bool> Updated;
	}
}
