using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Playables
{
	// Token: 0x020001FC RID: 508
	[Token(Token = "0x20001FC")]
	[RequiredByNativeCode]
	public interface INotificationReceiver
	{
		// Token: 0x060008DC RID: 2268
		[Token(Token = "0x60008DC")]
		[Address(Slot = "0")]
		[RequiredByNativeCode]
		void OnNotify(Playable origin, INotification notification, object context);
	}
}
