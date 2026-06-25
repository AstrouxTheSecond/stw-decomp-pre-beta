using System;
using System.Runtime.Remoting.Activation;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004BD RID: 1213
	[Token(Token = "0x20004BD")]
	internal class ConstructionCallDictionary : MessageDictionary
	{
		// Token: 0x0600257B RID: 9595 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600257B")]
		[Address(RVA = "0x5EB980", Offset = "0x5EAD80", VA = "0x105EB980")]
		public ConstructionCallDictionary(IConstructionCallMessage message)
		{
		}

		// Token: 0x0600257C RID: 9596 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600257C")]
		[Address(RVA = "0x5EB1E0", Offset = "0x5EA5E0", VA = "0x105EB1E0", Slot = "19")]
		protected override object GetMethodProperty(string key)
		{
			return null;
		}

		// Token: 0x0600257D RID: 9597 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600257D")]
		[Address(RVA = "0x5EB480", Offset = "0x5EA880", VA = "0x105EB480", Slot = "20")]
		protected override void SetMethodProperty(string key, object value)
		{
		}

		// Token: 0x0600257E RID: 9598 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600257E")]
		[Address(RVA = "0x5EB5E0", Offset = "0x5EA9E0", VA = "0x105EB5E0")]
		static ConstructionCallDictionary()
		{
		}

		// Token: 0x040015FB RID: 5627
		[Token(Token = "0x40015FB")]
		public static string[] InternalKeys;
	}
}
