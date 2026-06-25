using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.XR
{
	// Token: 0x0200000C RID: 12
	[Token(Token = "0x200000C")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4D690", Offset = "0x4CA90")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4D690", Offset = "0x4CA90")]
	[Attribute(Name = "NativeConditionalAttribute", RVA = "0x4D690", Offset = "0x4CA90")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x4D690", Offset = "0x4CA90")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4D690", Offset = "0x4CA90")]
	public struct Eyes : IEquatable<Eyes>
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002190 File Offset: 0x00000390
		[Token(Token = "0x17000009")]
		internal ulong deviceId
		{
			[Token(Token = "0x6000015")]
			[Address(RVA = "0x72FA00", Offset = "0x72EE00", VA = "0x1072FA00")]
			get
			{
				return 0UL;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000021A8 File Offset: 0x000003A8
		[Token(Token = "0x1700000A")]
		internal uint featureIndex
		{
			[Token(Token = "0x6000016")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0U;
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000021C0 File Offset: 0x000003C0
		[Token(Token = "0x6000017")]
		[Address(RVA = "0x105FE50", Offset = "0x105F250", VA = "0x1105FE50", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000021D8 File Offset: 0x000003D8
		[Token(Token = "0x6000018")]
		[Address(RVA = "0x105FDD0", Offset = "0x105F1D0", VA = "0x1105FDD0", Slot = "4")]
		public bool Equals(Eyes other)
		{
			return default(bool);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000021F0 File Offset: 0x000003F0
		[Token(Token = "0x6000019")]
		[Address(RVA = "0x105FE00", Offset = "0x105F200", VA = "0x1105FE00", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x0400003C RID: 60
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400003C")]
		private ulong m_DeviceId;

		// Token: 0x0400003D RID: 61
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400003D")]
		private uint m_FeatureIndex;
	}
}
