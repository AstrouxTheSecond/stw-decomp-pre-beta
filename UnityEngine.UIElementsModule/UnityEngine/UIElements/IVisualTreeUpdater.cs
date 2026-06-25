using System;
using Cpp2IlInjected;
using Unity.Profiling;

namespace UnityEngine.UIElements
{
	// Token: 0x0200002F RID: 47
	[Token(Token = "0x200002F")]
	internal interface IVisualTreeUpdater : IDisposable
	{
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000EF RID: 239
		[Token(Token = "0x17000058")]
		ProfilerMarker profilerMarker { [Token(Token = "0x60000EF")] [Address(Slot = "0")] get; }

		// Token: 0x060000F0 RID: 240
		[Token(Token = "0x60000F0")]
		[Address(Slot = "1")]
		void Update();

		// Token: 0x060000F1 RID: 241
		[Token(Token = "0x60000F1")]
		[Address(Slot = "2")]
		void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType);
	}
}
