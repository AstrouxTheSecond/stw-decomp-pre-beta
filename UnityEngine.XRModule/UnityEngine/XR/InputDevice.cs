using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.XR
{
	// Token: 0x0200000A RID: 10
	[Token(Token = "0x200000A")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeConditionalAttribute", RVA = "0x4D320", Offset = "0x4C720")]
	public struct InputDevice : IEquatable<InputDevice>
	{
		// Token: 0x0600000B RID: 11 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x10600C0", Offset = "0x105F4C0", VA = "0x110600C0")]
		internal InputDevice(ulong deviceId)
		{
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000020B8 File Offset: 0x000002B8
		[Token(Token = "0x17000006")]
		private ulong deviceId
		{
			[Token(Token = "0x600000C")]
			[Address(RVA = "0x10600E0", Offset = "0x105F4E0", VA = "0x110600E0")]
			get
			{
				return 0UL;
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000020D0 File Offset: 0x000002D0
		[Token(Token = "0x600000D")]
		[Address(RVA = "0x105FFA0", Offset = "0x105F3A0", VA = "0x1105FFA0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000020E8 File Offset: 0x000002E8
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x1060040", Offset = "0x105F440", VA = "0x11060040", Slot = "4")]
		public bool Equals(InputDevice other)
		{
			return default(bool);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002100 File Offset: 0x00000300
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x1060080", Offset = "0x105F480", VA = "0x11060080", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x04000038 RID: 56
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000038")]
		private ulong m_DeviceId;

		// Token: 0x04000039 RID: 57
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000039")]
		private bool m_Initialized;
	}
}
