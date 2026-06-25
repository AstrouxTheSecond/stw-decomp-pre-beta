using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.XR
{
	// Token: 0x0200000D RID: 13
	[Token(Token = "0x200000D")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4DA10", Offset = "0x4CE10")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4DA10", Offset = "0x4CE10")]
	[Attribute(Name = "NativeConditionalAttribute", RVA = "0x4DA10", Offset = "0x4CE10")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4DA10", Offset = "0x4CE10")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x4DA10", Offset = "0x4CE10")]
	public struct Bone : IEquatable<Bone>
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002208 File Offset: 0x00000408
		[Token(Token = "0x1700000B")]
		internal ulong deviceId
		{
			[Token(Token = "0x600001A")]
			[Address(RVA = "0x72FA00", Offset = "0x72EE00", VA = "0x1072FA00")]
			get
			{
				return 0UL;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002220 File Offset: 0x00000420
		[Token(Token = "0x1700000C")]
		internal uint featureIndex
		{
			[Token(Token = "0x600001B")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0U;
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002238 File Offset: 0x00000438
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x105FD30", Offset = "0x105F130", VA = "0x1105FD30", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002250 File Offset: 0x00000450
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x105FDD0", Offset = "0x105F1D0", VA = "0x1105FDD0", Slot = "4")]
		public bool Equals(Bone other)
		{
			return default(bool);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002268 File Offset: 0x00000468
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x105FE00", Offset = "0x105F200", VA = "0x1105FE00", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x0400003E RID: 62
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400003E")]
		private ulong m_DeviceId;

		// Token: 0x0400003F RID: 63
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400003F")]
		private uint m_FeatureIndex;
	}
}
