using System;
using System.IO;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000494 RID: 1172
	[Token(Token = "0x2000494")]
	internal class CADSerializer
	{
		// Token: 0x060024CE RID: 9422 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024CE")]
		[Address(RVA = "0x68D140", Offset = "0x68C540", VA = "0x1068D140")]
		internal static IMessage DeserializeMessage(MemoryStream mem, IMethodCallMessage msg)
		{
			return null;
		}

		// Token: 0x060024CF RID: 9423 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024CF")]
		[Address(RVA = "0x68D2F0", Offset = "0x68C6F0", VA = "0x1068D2F0")]
		internal static MemoryStream SerializeMessage(IMessage msg)
		{
			return null;
		}

		// Token: 0x060024D0 RID: 9424 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024D0")]
		[Address(RVA = "0x68D190", Offset = "0x68C590", VA = "0x1068D190")]
		internal static object DeserializeObjectSafe(byte[] mem)
		{
			return null;
		}

		// Token: 0x060024D1 RID: 9425 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024D1")]
		[Address(RVA = "0x68D3A0", Offset = "0x68C7A0", VA = "0x1068D3A0")]
		internal static MemoryStream SerializeObject(object obj)
		{
			return null;
		}

		// Token: 0x060024D2 RID: 9426 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024D2")]
		[Address(RVA = "0x68D270", Offset = "0x68C670", VA = "0x1068D270")]
		internal static object DeserializeObject(MemoryStream mem)
		{
			return null;
		}
	}
}
