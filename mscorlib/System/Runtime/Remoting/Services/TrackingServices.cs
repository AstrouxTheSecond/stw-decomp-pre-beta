using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Services
{
	/// <summary>Provides a way to register, unregister, and obtain a list of tracking handlers.</summary>
	// Token: 0x02000472 RID: 1138
	[Token(Token = "0x2000472")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class TrackingServices
	{
		// Token: 0x0600241B RID: 9243 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600241B")]
		[Address(RVA = "0x6744A0", Offset = "0x6738A0", VA = "0x106744A0")]
		internal static void NotifyMarshaledObject(object obj, ObjRef or)
		{
		}

		// Token: 0x0600241C RID: 9244 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600241C")]
		[Address(RVA = "0x6747A0", Offset = "0x673BA0", VA = "0x106747A0")]
		internal static void NotifyUnmarshaledObject(object obj, ObjRef or)
		{
		}

		// Token: 0x0600241D RID: 9245 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600241D")]
		[Address(RVA = "0x6741B0", Offset = "0x6735B0", VA = "0x106741B0")]
		internal static void NotifyDisconnectedObject(object obj)
		{
		}

		// Token: 0x0600241E RID: 9246 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600241E")]
		[Address(RVA = "0x674AA0", Offset = "0x673EA0", VA = "0x10674AA0")]
		static TrackingServices()
		{
		}

		// Token: 0x04001555 RID: 5461
		[Token(Token = "0x4001555")]
		private static ArrayList _handlers;
	}
}
