using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x0200003A RID: 58
	[Token(Token = "0x200003A")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x45F10", Offset = "0x45310")]
	internal sealed class DebugLogHandler : ILogHandler
	{
		// Token: 0x060000E7 RID: 231 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E7")]
		[Address(RVA = "0xA90D70", Offset = "0xA90170", VA = "0x10A90D70")]
		[ThreadAndSerializationSafe]
		internal static void Internal_Log(LogType level, LogOption options, string msg, Object obj)
		{
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E8")]
		[Address(RVA = "0xA90D40", Offset = "0xA90140", VA = "0x10A90D40")]
		[ThreadAndSerializationSafe]
		internal static void Internal_LogException(Exception exception, Object obj)
		{
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E9")]
		[Address(RVA = "0xA90E30", Offset = "0xA90230", VA = "0x10A90E30", Slot = "4")]
		public void LogFormat(LogType logType, Object context, string format, params object[] args)
		{
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EA")]
		[Address(RVA = "0xA90DB0", Offset = "0xA901B0", VA = "0x10A90DB0", Slot = "5")]
		public void LogException(Exception exception, Object context)
		{
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EB")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public DebugLogHandler()
		{
		}
	}
}
