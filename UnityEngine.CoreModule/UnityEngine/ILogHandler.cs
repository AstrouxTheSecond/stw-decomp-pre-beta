using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000084 RID: 132
	[Token(Token = "0x2000084")]
	public interface ILogHandler
	{
		// Token: 0x06000353 RID: 851
		[Token(Token = "0x6000353")]
		[Address(Slot = "0")]
		void LogFormat(LogType logType, Object context, string format, params object[] args);

		// Token: 0x06000354 RID: 852
		[Token(Token = "0x6000354")]
		[Address(Slot = "1")]
		void LogException(Exception exception, Object context);
	}
}
