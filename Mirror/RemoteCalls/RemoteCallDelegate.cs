using System;
using Cpp2IlInjected;

namespace Mirror.RemoteCalls
{
	// Token: 0x02000089 RID: 137
	// (Invoke) Token: 0x06000404 RID: 1028
	[Token(Token = "0x200006A")]
	public delegate void RemoteCallDelegate(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection);
}
