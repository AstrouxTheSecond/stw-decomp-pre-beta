using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.XR
{
	// Token: 0x0200000E RID: 14
	[Token(Token = "0x200000E")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeConditionalAttribute", RVA = "0x4DCE0", Offset = "0x4D0E0")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x4DCE0", Offset = "0x4D0E0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4DCE0", Offset = "0x4D0E0")]
	[StructLayout(0)]
	public class InputDevices
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x1060100", Offset = "0x105F500", VA = "0x11060100")]
		[RequiredByNativeCode]
		private static void InvokeConnectionEvent(ulong deviceId, ConnectionChangeType change)
		{
		}

		// Token: 0x04000040 RID: 64
		[Token(Token = "0x4000040")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static Action<InputDevice> deviceConnected;

		// Token: 0x04000041 RID: 65
		[Token(Token = "0x4000041")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static Action<InputDevice> deviceDisconnected;

		// Token: 0x04000042 RID: 66
		[Token(Token = "0x4000042")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static Action<InputDevice> deviceConfigChanged;
	}
}
