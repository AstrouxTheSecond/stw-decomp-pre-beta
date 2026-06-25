using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.XR
{
	// Token: 0x0200000B RID: 11
	[Token(Token = "0x200000B")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeConditionalAttribute", RVA = "0x4D420", Offset = "0x4C820")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4D420", Offset = "0x4C820")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4D420", Offset = "0x4C820")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x4D420", Offset = "0x4C820")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4D420", Offset = "0x4C820")]
	public struct Hand : IEquatable<Hand>
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002118 File Offset: 0x00000318
		[Token(Token = "0x17000007")]
		internal ulong deviceId
		{
			[Token(Token = "0x6000010")]
			[Address(RVA = "0x72FA00", Offset = "0x72EE00", VA = "0x1072FA00")]
			get
			{
				return 0UL;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00002130 File Offset: 0x00000330
		[Token(Token = "0x17000008")]
		internal uint featureIndex
		{
			[Token(Token = "0x6000011")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0U;
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002148 File Offset: 0x00000348
		[Token(Token = "0x6000012")]
		[Address(RVA = "0x105FEF0", Offset = "0x105F2F0", VA = "0x1105FEF0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002160 File Offset: 0x00000360
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x105FDD0", Offset = "0x105F1D0", VA = "0x1105FDD0", Slot = "4")]
		public bool Equals(Hand other)
		{
			return default(bool);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002178 File Offset: 0x00000378
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x105FE00", Offset = "0x105F200", VA = "0x1105FE00", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x0400003A RID: 58
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400003A")]
		private ulong m_DeviceId;

		// Token: 0x0400003B RID: 59
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400003B")]
		private uint m_FeatureIndex;
	}
}
