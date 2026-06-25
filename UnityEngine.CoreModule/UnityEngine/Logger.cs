using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000085 RID: 133
	[Token(Token = "0x2000085")]
	public class Logger : ILogger, ILogHandler
	{
		// Token: 0x06000355 RID: 853 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000355")]
		[Address(RVA = "0xA962A0", Offset = "0xA956A0", VA = "0x10A962A0")]
		public Logger(ILogHandler logHandler)
		{
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000356 RID: 854 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000357 RID: 855 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D5")]
		public ILogHandler logHandler
		{
			[Token(Token = "0x6000356")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "4")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000357")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0", Slot = "12")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000358 RID: 856 RVA: 0x00003918 File Offset: 0x00001B18
		// (set) Token: 0x06000359 RID: 857 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D6")]
		public bool logEnabled
		{
			[Token(Token = "0x6000358")]
			[Address(RVA = "0x31F630", Offset = "0x31EA30", VA = "0x1031F630", Slot = "5")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000359")]
			[Address(RVA = "0x31F9B0", Offset = "0x31EDB0", VA = "0x1031F9B0", Slot = "13")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600035A RID: 858 RVA: 0x00003930 File Offset: 0x00001B30
		// (set) Token: 0x0600035B RID: 859 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D7")]
		public LogType filterLogType
		{
			[Token(Token = "0x600035A")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "14")]
			[CompilerGenerated]
			get
			{
				return LogType.Error;
			}
			[Token(Token = "0x600035B")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0", Slot = "15")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00003948 File Offset: 0x00001B48
		[Token(Token = "0x600035C")]
		[Address(RVA = "0xA95E90", Offset = "0xA95290", VA = "0x10A95E90", Slot = "16")]
		public bool IsLogTypeAllowed(LogType logType)
		{
			return default(bool);
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600035D")]
		[Address(RVA = "0xA95DA0", Offset = "0xA951A0", VA = "0x10A95DA0")]
		private static string GetString(object message)
		{
			return null;
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600035E")]
		[Address(RVA = "0xA96100", Offset = "0xA95500", VA = "0x10A96100", Slot = "6")]
		public void Log(LogType logType, object message)
		{
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600035F")]
		[Address(RVA = "0xA961D0", Offset = "0xA955D0", VA = "0x10A961D0", Slot = "7")]
		public void Log(LogType logType, object message, Object context)
		{
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000360")]
		[Address(RVA = "0xA95EC0", Offset = "0xA952C0", VA = "0x10A95EC0", Slot = "8")]
		public void LogError(string tag, object message)
		{
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000361")]
		[Address(RVA = "0xA95FD0", Offset = "0xA953D0", VA = "0x10A95FD0", Slot = "11")]
		public void LogException(Exception exception, Object context)
		{
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000362")]
		[Address(RVA = "0xA96090", Offset = "0xA95490", VA = "0x10A96090", Slot = "9")]
		public void LogFormat(LogType logType, string format, params object[] args)
		{
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000363")]
		[Address(RVA = "0xA96020", Offset = "0xA95420", VA = "0x10A96020", Slot = "10")]
		public void LogFormat(LogType logType, Object context, string format, params object[] args)
		{
		}

		// Token: 0x040002F4 RID: 756
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002F4")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private ILogHandler <logHandler>k__BackingField;

		// Token: 0x040002F5 RID: 757
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002F5")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private bool <logEnabled>k__BackingField;

		// Token: 0x040002F6 RID: 758
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002F6")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private LogType <filterLogType>k__BackingField;
	}
}
