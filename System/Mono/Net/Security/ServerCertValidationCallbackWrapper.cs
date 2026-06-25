using System;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using Cpp2IlInjected;
using Mono.Security.Interface;

namespace Mono.Net.Security
{
	// Token: 0x0200005B RID: 91
	// (Invoke) Token: 0x06000150 RID: 336
	[Token(Token = "0x200005B")]
	internal delegate bool ServerCertValidationCallbackWrapper(ServerCertValidationCallback callback, X509Certificate certificate, X509Chain chain, MonoSslPolicyErrors sslPolicyErrors);
}
