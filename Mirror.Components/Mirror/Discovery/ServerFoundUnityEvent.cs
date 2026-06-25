using System;
using Cpp2IlInjected;
using UnityEngine.Events;

namespace Mirror.Discovery
{
	// Token: 0x02000023 RID: 35
	[Token(Token = "0x2000023")]
	[Serializable]
	public class ServerFoundUnityEvent : UnityEvent<ServerResponse>
	{
		// Token: 0x060001A6 RID: 422 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A6")]
		[Address(RVA = "0x306620", Offset = "0x305A20", VA = "0x10306620")]
		public ServerFoundUnityEvent()
		{
		}
	}
}
