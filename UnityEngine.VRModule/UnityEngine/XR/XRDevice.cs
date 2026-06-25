using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.XR
{
	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	[Attribute(Name = "NativeConditionalAttribute", RVA = "0x40DB0", Offset = "0x401B0")]
	public static class XRDevice
	{
		// Token: 0x06000007 RID: 7 RVA: 0x000020C6 File Offset: 0x000002C6
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x1071BC0", Offset = "0x1070FC0", VA = "0x11071BC0")]
		[RequiredByNativeCode]
		private static void InvokeDeviceLoaded(string loadedDeviceName)
		{
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000020C6 File Offset: 0x000002C6
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x1071C50", Offset = "0x1071050", VA = "0x11071C50")]
		static XRDevice()
		{
		}

		// Token: 0x04000001 RID: 1
		[Token(Token = "0x4000001")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static Action<string> deviceLoaded;
	}
}
