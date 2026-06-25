using System;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Remoting.Proxies;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x0200049E RID: 1182
	[Token(Token = "0x200049E")]
	internal class ActivationServices
	{
		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x060024DF RID: 9439 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700050E")]
		private static IActivator ConstructionActivator
		{
			[Token(Token = "0x60024DF")]
			[Address(RVA = "0x68C240", Offset = "0x68B640", VA = "0x1068C240")]
			get
			{
				return null;
			}
		}

		// Token: 0x060024E0 RID: 9440 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024E0")]
		[Address(RVA = "0x68B4D0", Offset = "0x68A8D0", VA = "0x1068B4D0")]
		public static IMessage Activate(RemotingProxy proxy, ConstructionCall ctorCall)
		{
			return null;
		}

		// Token: 0x060024E1 RID: 9441 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024E1")]
		[Address(RVA = "0x68C130", Offset = "0x68B530", VA = "0x1068C130")]
		public static IMessage RemoteActivate(IConstructionCallMessage ctorCall)
		{
			return null;
		}

		// Token: 0x060024E2 RID: 9442 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024E2")]
		[Address(RVA = "0x68B630", Offset = "0x68AA30", VA = "0x1068B630")]
		public static ConstructionCall CreateConstructionCall(Type type, string activationUrl, object[] activationAttributes)
		{
			return null;
		}

		// Token: 0x060024E3 RID: 9443 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024E3")]
		[Address(RVA = "0x68BCB0", Offset = "0x68B0B0", VA = "0x1068BCB0")]
		public static IMessage CreateInstanceFromMessage(IConstructionCallMessage ctorCall)
		{
			return null;
		}

		// Token: 0x060024E4 RID: 9444 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024E4")]
		[Address(RVA = "0x68BFE0", Offset = "0x68B3E0", VA = "0x1068BFE0")]
		public static object CreateProxyForType(Type type)
		{
			return null;
		}

		// Token: 0x060024E5 RID: 9445 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024E5")]
		[Address(RVA = "0x68B620", Offset = "0x68AA20", VA = "0x1068B620")]
		public static object AllocateUninitializedClassInstance(Type type)
		{
			return null;
		}

		// Token: 0x060024E6 RID: 9446 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60024E6")]
		[Address(RVA = "0x68C110", Offset = "0x68B510", VA = "0x1068C110")]
		public static void EnableProxyActivation(Type type, bool enable)
		{
		}

		// Token: 0x040015A4 RID: 5540
		[Token(Token = "0x40015A4")]
		private static IActivator _constructionActivator;
	}
}
