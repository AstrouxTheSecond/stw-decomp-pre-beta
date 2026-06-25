using System;
using Cpp2IlInjected;

namespace UnityEngine.Internal
{
	// Token: 0x020001CD RID: 461
	[Token(Token = "0x20001CD")]
	[Serializable]
	public class DefaultValueAttribute : Attribute
	{
		// Token: 0x06000833 RID: 2099 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000833")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public DefaultValueAttribute(string value)
		{
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000834 RID: 2100 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700019E")]
		public object Value
		{
			[Token(Token = "0x6000834")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x000063C0 File Offset: 0x000045C0
		[Token(Token = "0x6000835")]
		[Address(RVA = "0xA921C0", Offset = "0xA915C0", VA = "0x10A921C0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x000063D8 File Offset: 0x000045D8
		[Token(Token = "0x6000836")]
		[Address(RVA = "0xA92240", Offset = "0xA91640", VA = "0x10A92240", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x0400049A RID: 1178
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400049A")]
		private object DefaultValue;
	}
}
