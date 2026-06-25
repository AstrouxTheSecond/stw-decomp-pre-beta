using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.XR
{
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000009")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeConditionalAttribute", RVA = "0x4D020", Offset = "0x4C420")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4D020", Offset = "0x4C420")]
	public struct InputFeatureUsage : IEquatable<InputFeatureUsage>
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000004")]
		public string name
		{
			[Token(Token = "0x6000006")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002058 File Offset: 0x00000258
		[Token(Token = "0x17000005")]
		internal InputFeatureType internalType
		{
			[Token(Token = "0x6000007")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			get
			{
				return InputFeatureType.Custom;
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002070 File Offset: 0x00000270
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x10601A0", Offset = "0x105F5A0", VA = "0x110601A0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002088 File Offset: 0x00000288
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x1060230", Offset = "0x105F630", VA = "0x11060230", Slot = "4")]
		public bool Equals(InputFeatureUsage other)
		{
			return default(bool);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000020A0 File Offset: 0x000002A0
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x1060260", Offset = "0x105F660", VA = "0x11060260", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x04000036 RID: 54
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000036")]
		internal string m_Name;

		// Token: 0x04000037 RID: 55
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000037")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x4D2C0", Offset = "0x4C6C0")]
		internal InputFeatureType m_InternalType;
	}
}
