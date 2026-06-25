using System;
using Cpp2IlInjected;

namespace System.IO
{
	// Token: 0x020002A9 RID: 681
	[Token(Token = "0x20002A9")]
	internal enum MonoIOError
	{
		// Token: 0x04000C7C RID: 3196
		[Token(Token = "0x4000C7C")]
		ERROR_SUCCESS,
		// Token: 0x04000C7D RID: 3197
		[Token(Token = "0x4000C7D")]
		ERROR_FILE_NOT_FOUND = 2,
		// Token: 0x04000C7E RID: 3198
		[Token(Token = "0x4000C7E")]
		ERROR_PATH_NOT_FOUND,
		// Token: 0x04000C7F RID: 3199
		[Token(Token = "0x4000C7F")]
		ERROR_TOO_MANY_OPEN_FILES,
		// Token: 0x04000C80 RID: 3200
		[Token(Token = "0x4000C80")]
		ERROR_ACCESS_DENIED,
		// Token: 0x04000C81 RID: 3201
		[Token(Token = "0x4000C81")]
		ERROR_INVALID_HANDLE,
		// Token: 0x04000C82 RID: 3202
		[Token(Token = "0x4000C82")]
		ERROR_INVALID_DRIVE = 15,
		// Token: 0x04000C83 RID: 3203
		[Token(Token = "0x4000C83")]
		ERROR_NOT_SAME_DEVICE = 17,
		// Token: 0x04000C84 RID: 3204
		[Token(Token = "0x4000C84")]
		ERROR_NO_MORE_FILES,
		// Token: 0x04000C85 RID: 3205
		[Token(Token = "0x4000C85")]
		ERROR_NOT_READY = 21,
		// Token: 0x04000C86 RID: 3206
		[Token(Token = "0x4000C86")]
		ERROR_WRITE_FAULT = 29,
		// Token: 0x04000C87 RID: 3207
		[Token(Token = "0x4000C87")]
		ERROR_READ_FAULT,
		// Token: 0x04000C88 RID: 3208
		[Token(Token = "0x4000C88")]
		ERROR_GEN_FAILURE,
		// Token: 0x04000C89 RID: 3209
		[Token(Token = "0x4000C89")]
		ERROR_SHARING_VIOLATION,
		// Token: 0x04000C8A RID: 3210
		[Token(Token = "0x4000C8A")]
		ERROR_LOCK_VIOLATION,
		// Token: 0x04000C8B RID: 3211
		[Token(Token = "0x4000C8B")]
		ERROR_HANDLE_DISK_FULL = 39,
		// Token: 0x04000C8C RID: 3212
		[Token(Token = "0x4000C8C")]
		ERROR_FILE_EXISTS = 80,
		// Token: 0x04000C8D RID: 3213
		[Token(Token = "0x4000C8D")]
		ERROR_CANNOT_MAKE = 82,
		// Token: 0x04000C8E RID: 3214
		[Token(Token = "0x4000C8E")]
		ERROR_INVALID_PARAMETER = 87,
		// Token: 0x04000C8F RID: 3215
		[Token(Token = "0x4000C8F")]
		ERROR_BROKEN_PIPE = 109,
		// Token: 0x04000C90 RID: 3216
		[Token(Token = "0x4000C90")]
		ERROR_INVALID_NAME = 123,
		// Token: 0x04000C91 RID: 3217
		[Token(Token = "0x4000C91")]
		ERROR_DIR_NOT_EMPTY = 145,
		// Token: 0x04000C92 RID: 3218
		[Token(Token = "0x4000C92")]
		ERROR_ALREADY_EXISTS = 183,
		// Token: 0x04000C93 RID: 3219
		[Token(Token = "0x4000C93")]
		ERROR_FILENAME_EXCED_RANGE = 206,
		// Token: 0x04000C94 RID: 3220
		[Token(Token = "0x4000C94")]
		ERROR_DIRECTORY = 267,
		// Token: 0x04000C95 RID: 3221
		[Token(Token = "0x4000C95")]
		ERROR_ENCRYPTION_FAILED = 6000
	}
}
