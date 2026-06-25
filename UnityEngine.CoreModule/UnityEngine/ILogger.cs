using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000083 RID: 131
	[Token(Token = "0x2000083")]
	public interface ILogger : ILogHandler
	{
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600034D RID: 845
		[Token(Token = "0x170000D3")]
		ILogHandler logHandler { [Token(Token = "0x600034D")] [Address(Slot = "0")] get; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x0600034E RID: 846
		[Token(Token = "0x170000D4")]
		bool logEnabled { [Token(Token = "0x600034E")] [Address(Slot = "1")] get; }

		// Token: 0x0600034F RID: 847
		[Token(Token = "0x600034F")]
		[Address(Slot = "2")]
		void Log(LogType logType, object message);

		// Token: 0x06000350 RID: 848
		[Token(Token = "0x6000350")]
		[Address(Slot = "3")]
		void Log(LogType logType, object message, Object context);

		// Token: 0x06000351 RID: 849
		[Token(Token = "0x6000351")]
		[Address(Slot = "4")]
		void LogError(string tag, object message);

		// Token: 0x06000352 RID: 850
		[Token(Token = "0x6000352")]
		[Address(Slot = "5")]
		void LogFormat(LogType logType, string format, params object[] args);
	}
}
