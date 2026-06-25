using System;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000023 RID: 35
	[Token(Token = "0x2000023")]
	internal static class ExceptionBuilder
	{
		// Token: 0x06000156 RID: 342 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000156")]
		[Address(RVA = "0x77A970", Offset = "0x779D70", VA = "0x1077A970")]
		private static void TraceException(string trace, Exception e)
		{
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000157")]
		[Address(RVA = "0x77A790", Offset = "0x779B90", VA = "0x1077A790")]
		internal static Exception TraceExceptionAsReturnValue(Exception e)
		{
			return null;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000158")]
		[Address(RVA = "0x77A830", Offset = "0x779C30", VA = "0x1077A830")]
		internal static Exception TraceExceptionForCapture(Exception e)
		{
			return null;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000159")]
		[Address(RVA = "0x77A8D0", Offset = "0x779CD0", VA = "0x1077A8D0")]
		internal static Exception TraceExceptionWithoutRethrow(Exception e)
		{
			return null;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600015A")]
		[Address(RVA = "0x77AE60", Offset = "0x77A260", VA = "0x1077AE60")]
		internal static Exception _Argument(string error)
		{
			return null;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600015B")]
		[Address(RVA = "0x77AE10", Offset = "0x77A210", VA = "0x1077AE10")]
		internal static Exception _Argument(string error, Exception innerException)
		{
			return null;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600015C")]
		[Address(RVA = "0x77AD70", Offset = "0x77A170", VA = "0x1077AD70")]
		private static Exception _ArgumentNull(string paramName, string msg)
		{
			return null;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600015D")]
		[Address(RVA = "0x77ADC0", Offset = "0x77A1C0", VA = "0x1077ADC0")]
		internal static Exception _ArgumentOutOfRange(string paramName, string msg)
		{
			return null;
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600015E")]
		[Address(RVA = "0x77B000", Offset = "0x77A400", VA = "0x1077B000")]
		private static Exception _IndexOutOfRange(string error)
		{
			return null;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600015F")]
		[Address(RVA = "0x77B0F0", Offset = "0x77A4F0", VA = "0x1077B0F0")]
		private static Exception _InvalidOperation(string error)
		{
			return null;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000160")]
		[Address(RVA = "0x77B0A0", Offset = "0x77A4A0", VA = "0x1077B0A0")]
		private static Exception _InvalidEnumArgumentException(string error)
		{
			return null;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000161")]
		[Address(RVA = "0xEFC770", Offset = "0xEFBB70", VA = "0x10EFC770")]
		private static Exception _InvalidEnumArgumentException<T>(T value)
		{
			return null;
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000162")]
		[Address(RVA = "0x77A680", Offset = "0x779A80", VA = "0x1077A680")]
		private static void ThrowDataException(string error, Exception innerException)
		{
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000163")]
		[Address(RVA = "0x777CE0", Offset = "0x7770E0", VA = "0x10777CE0")]
		private static Exception _Data(string error)
		{
			return null;
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000164")]
		[Address(RVA = "0x77AEB0", Offset = "0x77A2B0", VA = "0x1077AEB0")]
		private static Exception _Constraint(string error)
		{
			return null;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000165")]
		[Address(RVA = "0x77B050", Offset = "0x77A450", VA = "0x1077B050")]
		private static Exception _InvalidConstraint(string error)
		{
			return null;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000166")]
		[Address(RVA = "0x77AF00", Offset = "0x77A300", VA = "0x1077AF00")]
		private static Exception _DeletedRowInaccessible(string error)
		{
			return null;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000167")]
		[Address(RVA = "0x77AF50", Offset = "0x77A350", VA = "0x1077AF50")]
		private static Exception _DuplicateName(string error)
		{
			return null;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000168")]
		[Address(RVA = "0x77AFA0", Offset = "0x77A3A0", VA = "0x1077AFA0")]
		private static Exception _InRowChangingEvent(string error)
		{
			return null;
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000169")]
		[Address(RVA = "0x77B140", Offset = "0x77A540", VA = "0x1077B140")]
		private static Exception _NoNullAllowed(string error)
		{
			return null;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016A")]
		[Address(RVA = "0x77B190", Offset = "0x77A590", VA = "0x1077B190")]
		private static Exception _ReadOnly(string error)
		{
			return null;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016B")]
		[Address(RVA = "0x77B1E0", Offset = "0x77A5E0", VA = "0x1077B1E0")]
		private static Exception _RowNotInTable(string error)
		{
			return null;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016C")]
		[Address(RVA = "0x77B230", Offset = "0x77A630", VA = "0x1077B230")]
		private static Exception _VersionNotFound(string error)
		{
			return null;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016D")]
		[Address(RVA = "0x773780", Offset = "0x772B80", VA = "0x10773780")]
		public static Exception ArgumentNull(string paramName)
		{
			return null;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016E")]
		[Address(RVA = "0x773800", Offset = "0x772C00", VA = "0x10773800")]
		public static Exception ArgumentOutOfRange(string paramName)
		{
			return null;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016F")]
		[Address(RVA = "0x773AE0", Offset = "0x772EE0", VA = "0x10773AE0")]
		public static Exception BadObjectPropertyAccess(string error)
		{
			return null;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000170")]
		[Address(RVA = "0x774D60", Offset = "0x774160", VA = "0x10774D60")]
		public static Exception CaseInsensitiveNameConflict(string name)
		{
			return null;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000171")]
		[Address(RVA = "0x778140", Offset = "0x777540", VA = "0x10778140")]
		public static Exception NamespaceNameConflict(string name)
		{
			return null;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000172")]
		[Address(RVA = "0x777260", Offset = "0x776660", VA = "0x10777260")]
		public static Exception InvalidOffsetLength()
		{
			return null;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000173")]
		[Address(RVA = "0x775020", Offset = "0x774420", VA = "0x10775020")]
		public static Exception ColumnNotInTheTable(string column, string table)
		{
			return null;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000174")]
		[Address(RVA = "0x774FB0", Offset = "0x7743B0", VA = "0x10774FB0")]
		public static Exception ColumnNotInAnyTable()
		{
			return null;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000175")]
		[Address(RVA = "0x7750A0", Offset = "0x7744A0", VA = "0x107750A0")]
		public static Exception ColumnOutOfRange(int index)
		{
			return null;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000176")]
		[Address(RVA = "0x775150", Offset = "0x774550", VA = "0x10775150")]
		public static Exception ColumnOutOfRange(string column)
		{
			return null;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000177")]
		[Address(RVA = "0x773FC0", Offset = "0x7733C0", VA = "0x10773FC0")]
		public static Exception CannotAddColumn1(string column)
		{
			return null;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000178")]
		[Address(RVA = "0x774040", Offset = "0x773440", VA = "0x10774040")]
		public static Exception CannotAddColumn2(string column)
		{
			return null;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000179")]
		[Address(RVA = "0x7740C0", Offset = "0x7734C0", VA = "0x107740C0")]
		public static Exception CannotAddColumn3()
		{
			return null;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017A")]
		[Address(RVA = "0x774130", Offset = "0x773530", VA = "0x10774130")]
		public static Exception CannotAddColumn4(string column)
		{
			return null;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017B")]
		[Address(RVA = "0x7742D0", Offset = "0x7736D0", VA = "0x107742D0")]
		public static Exception CannotAddDuplicate(string column)
		{
			return null;
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017C")]
		[Address(RVA = "0x7741B0", Offset = "0x7735B0", VA = "0x107741B0")]
		public static Exception CannotAddDuplicate2(string table)
		{
			return null;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017D")]
		[Address(RVA = "0x774240", Offset = "0x773640", VA = "0x10774240")]
		public static Exception CannotAddDuplicate3(string table)
		{
			return null;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017E")]
		[Address(RVA = "0x774640", Offset = "0x773A40", VA = "0x10774640")]
		public static Exception CannotRemoveColumn()
		{
			return null;
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017F")]
		[Address(RVA = "0x7747B0", Offset = "0x773BB0", VA = "0x107747B0")]
		public static Exception CannotRemovePrimaryKey()
		{
			return null;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000180")]
		[Address(RVA = "0x7745C0", Offset = "0x7739C0", VA = "0x107745C0")]
		public static Exception CannotRemoveChildKey(string relation)
		{
			return null;
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000181")]
		[Address(RVA = "0x7746B0", Offset = "0x773AB0", VA = "0x107746B0")]
		public static Exception CannotRemoveConstraint(string constraint, string table)
		{
			return null;
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000182")]
		[Address(RVA = "0x774730", Offset = "0x773B30", VA = "0x10774730")]
		public static Exception CannotRemoveExpression(string column, string expression)
		{
			return null;
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000183")]
		[Address(RVA = "0x773630", Offset = "0x772A30", VA = "0x10773630")]
		public static Exception AddPrimaryKeyConstraint()
		{
			return null;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000184")]
		[Address(RVA = "0x778370", Offset = "0x777770", VA = "0x10778370")]
		public static Exception NoConstraintName()
		{
			return null;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000185")]
		[Address(RVA = "0x7755A0", Offset = "0x7749A0", VA = "0x107755A0")]
		public static Exception ConstraintViolation(string constraint)
		{
			return null;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000186")]
		[Address(RVA = "0x777AC0", Offset = "0x776EC0", VA = "0x10777AC0")]
		public static string KeysToString(object[] keys)
		{
			return null;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000187")]
		[Address(RVA = "0x77AB50", Offset = "0x779F50", VA = "0x1077AB50")]
		public static string UniqueConstraintViolationText(DataColumn[] columns, object[] values)
		{
			return null;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000188")]
		[Address(RVA = "0x775620", Offset = "0x774A20", VA = "0x10775620")]
		public static Exception ConstraintViolation(DataColumn[] columns, object[] values)
		{
			return null;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000189")]
		[Address(RVA = "0x775410", Offset = "0x774810", VA = "0x10775410")]
		public static Exception ConstraintOutOfRange(int index)
		{
			return null;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018A")]
		[Address(RVA = "0x775FE0", Offset = "0x7753E0", VA = "0x10775FE0")]
		public static Exception DuplicateConstraint(string constraint)
		{
			return null;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018B")]
		[Address(RVA = "0x775ED0", Offset = "0x7752D0", VA = "0x10775ED0")]
		public static Exception DuplicateConstraintName(string constraint)
		{
			return null;
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018C")]
		[Address(RVA = "0x7781C0", Offset = "0x7775C0", VA = "0x107781C0")]
		public static Exception NeededForForeignKeyConstraint(UniqueConstraint key, ForeignKeyConstraint fk)
		{
			return null;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018D")]
		[Address(RVA = "0x77AC90", Offset = "0x77A090", VA = "0x1077AC90")]
		public static Exception UniqueConstraintViolation()
		{
			return null;
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018E")]
		[Address(RVA = "0x7753A0", Offset = "0x7747A0", VA = "0x107753A0")]
		public static Exception ConstraintForeignTable()
		{
			return null;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018F")]
		[Address(RVA = "0x7754C0", Offset = "0x7748C0", VA = "0x107754C0")]
		public static Exception ConstraintParentValues()
		{
			return null;
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000190")]
		[Address(RVA = "0x775310", Offset = "0x774710", VA = "0x10775310")]
		public static Exception ConstraintAddFailed(DataTable table)
		{
			return null;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000191")]
		[Address(RVA = "0x775530", Offset = "0x774930", VA = "0x10775530")]
		public static Exception ConstraintRemoveFailed()
		{
			return null;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000192")]
		[Address(RVA = "0x776760", Offset = "0x775B60", VA = "0x10776760")]
		public static Exception FailedCascadeDelete(string constraint)
		{
			return null;
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000193")]
		[Address(RVA = "0x7767E0", Offset = "0x775BE0", VA = "0x107767E0")]
		public static Exception FailedCascadeUpdate(string constraint)
		{
			return null;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000194")]
		[Address(RVA = "0x776860", Offset = "0x775C60", VA = "0x10776860")]
		public static Exception FailedClearParentTable(string table, string constraint, string childTable)
		{
			return null;
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000195")]
		[Address(RVA = "0x7768F0", Offset = "0x775CF0", VA = "0x107768F0")]
		public static Exception ForeignKeyViolation(string constraint, object[] keys)
		{
			return null;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000196")]
		[Address(RVA = "0x779590", Offset = "0x778990", VA = "0x10779590")]
		public static Exception RemoveParentRow(ForeignKeyConstraint constraint)
		{
			return null;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000197")]
		[Address(RVA = "0x777CA0", Offset = "0x7770A0", VA = "0x10777CA0")]
		public static string MaxLengthViolationText(string columnName)
		{
			return null;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000198")]
		[Address(RVA = "0x778620", Offset = "0x777A20", VA = "0x10778620")]
		public static string NotAllowDBNullViolationText(string columnName)
		{
			return null;
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000199")]
		[Address(RVA = "0x774B70", Offset = "0x773F70", VA = "0x10774B70")]
		public static Exception CantAddConstraintToMultipleNestedTable(string tableName)
		{
			return null;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019A")]
		[Address(RVA = "0x773980", Offset = "0x772D80", VA = "0x10773980")]
		public static Exception AutoIncrementAndExpression()
		{
			return null;
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019B")]
		[Address(RVA = "0x773910", Offset = "0x772D10", VA = "0x10773910")]
		public static Exception AutoIncrementAndDefaultValue()
		{
			return null;
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019C")]
		[Address(RVA = "0x773A70", Offset = "0x772E70", VA = "0x10773A70")]
		public static Exception AutoIncrementSeed()
		{
			return null;
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019D")]
		[Address(RVA = "0x774BF0", Offset = "0x773FF0", VA = "0x10774BF0")]
		public static Exception CantChangeDataType()
		{
			return null;
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019E")]
		[Address(RVA = "0x7786D0", Offset = "0x777AD0", VA = "0x107786D0")]
		public static Exception NullDataType()
		{
			return null;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019F")]
		[Address(RVA = "0x774F40", Offset = "0x774340", VA = "0x10774F40")]
		public static Exception ColumnNameRequired()
		{
			return null;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A0")]
		[Address(RVA = "0x775AC0", Offset = "0x774EC0", VA = "0x10775AC0")]
		public static Exception DefaultValueAndAutoIncrement()
		{
			return null;
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A1")]
		[Address(RVA = "0x775BF0", Offset = "0x774FF0", VA = "0x10775BF0")]
		public static Exception DefaultValueDataType(string column, Type defaultType, Type columnType, Exception inner)
		{
			return null;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A2")]
		[Address(RVA = "0x775B30", Offset = "0x774F30", VA = "0x10775B30")]
		public static Exception DefaultValueColumnDataType(string column, Type defaultType, Type columnType, Exception inner)
		{
			return null;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A3")]
		[Address(RVA = "0x7765F0", Offset = "0x7759F0", VA = "0x107765F0")]
		public static Exception ExpressionAndUnique()
		{
			return null;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A4")]
		[Address(RVA = "0x776580", Offset = "0x775980", VA = "0x10776580")]
		public static Exception ExpressionAndReadOnly()
		{
			return null;
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A5")]
		[Address(RVA = "0x7764D0", Offset = "0x7758D0", VA = "0x107764D0")]
		public static Exception ExpressionAndConstraint(DataColumn column, Constraint constraint)
		{
			return null;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A6")]
		[Address(RVA = "0x7766D0", Offset = "0x775AD0", VA = "0x107766D0")]
		public static Exception ExpressionInConstraint(DataColumn column)
		{
			return null;
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A7")]
		[Address(RVA = "0x776660", Offset = "0x775A60", VA = "0x10776660")]
		public static Exception ExpressionCircular()
		{
			return null;
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A8")]
		[Address(RVA = "0x7785A0", Offset = "0x7779A0", VA = "0x107785A0")]
		public static Exception NonUniqueValues(string column)
		{
			return null;
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A9")]
		[Address(RVA = "0x778740", Offset = "0x777B40", VA = "0x10778740")]
		public static Exception NullKeyValues(string column)
		{
			return null;
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001AA")]
		[Address(RVA = "0x778830", Offset = "0x777C30", VA = "0x10778830")]
		public static Exception NullValues(string column)
		{
			return null;
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001AB")]
		[Address(RVA = "0x778BA0", Offset = "0x777FA0", VA = "0x10778BA0")]
		public static Exception ReadOnlyAndExpression()
		{
			return null;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001AC")]
		[Address(RVA = "0x778C10", Offset = "0x778010", VA = "0x10778C10")]
		public static Exception ReadOnly(string column)
		{
			return null;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001AD")]
		[Address(RVA = "0x77AAE0", Offset = "0x779EE0", VA = "0x1077AAE0")]
		public static Exception UniqueAndExpression()
		{
			return null;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001AE")]
		[Address(RVA = "0x779E30", Offset = "0x779230", VA = "0x10779E30")]
		public static Exception SetFailed(object value, DataColumn column, Type type, Exception innerException)
		{
			return null;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001AF")]
		[Address(RVA = "0x774AE0", Offset = "0x773EE0", VA = "0x10774AE0")]
		public static Exception CannotSetToNull(DataColumn column)
		{
			return null;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B0")]
		[Address(RVA = "0x777B90", Offset = "0x776F90", VA = "0x10777B90")]
		public static Exception LongerThanMaxLength(DataColumn column)
		{
			return null;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B1")]
		[Address(RVA = "0x774920", Offset = "0x773D20", VA = "0x10774920")]
		public static Exception CannotSetMaxLength(DataColumn column, int value)
		{
			return null;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B2")]
		[Address(RVA = "0x774890", Offset = "0x773C90", VA = "0x10774890")]
		public static Exception CannotSetMaxLength2(DataColumn column)
		{
			return null;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B3")]
		[Address(RVA = "0x7749E0", Offset = "0x773DE0", VA = "0x107749E0")]
		public static Exception CannotSetSimpleContentType(string columnName, Type type)
		{
			return null;
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B4")]
		[Address(RVA = "0x774A60", Offset = "0x773E60", VA = "0x10774A60")]
		public static Exception CannotSetSimpleContent(string columnName, Type type)
		{
			return null;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B5")]
		[Address(RVA = "0x774440", Offset = "0x773840", VA = "0x10774440")]
		public static Exception CannotChangeNamespace(string columnName)
		{
			return null;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B6")]
		[Address(RVA = "0x776B90", Offset = "0x775F90", VA = "0x10776B90")]
		public static Exception HasToBeStringType(DataColumn column)
		{
			return null;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B7")]
		[Address(RVA = "0x7739F0", Offset = "0x772DF0", VA = "0x107739F0")]
		public static Exception AutoIncrementCannotSetIfHasData(string typeName)
		{
			return null;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B8")]
		[Address(RVA = "0x776CA0", Offset = "0x7760A0", VA = "0x10776CA0")]
		public static Exception INullableUDTwithoutStaticNull(string typeName)
		{
			return null;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B9")]
		[Address(RVA = "0x776C20", Offset = "0x776020", VA = "0x10776C20")]
		public static Exception IComparableNotImplemented(string typeName)
		{
			return null;
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001BA")]
		[Address(RVA = "0x77A9E0", Offset = "0x779DE0", VA = "0x1077A9E0")]
		public static Exception UDTImplementsIChangeTrackingButnotIRevertible(string typeName)
		{
			return null;
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001BB")]
		[Address(RVA = "0x777000", Offset = "0x776400", VA = "0x10777000")]
		public static Exception InvalidDataColumnMapping(Type type)
		{
			return null;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001BC")]
		[Address(RVA = "0x774820", Offset = "0x773C20", VA = "0x10774820")]
		public static Exception CannotSetDateTimeModeForNonDateTimeColumns()
		{
			return null;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001BD")]
		[Address(RVA = "0x7770A0", Offset = "0x7764A0", VA = "0x107770A0")]
		public static Exception InvalidDateTimeMode(DataSetDateTime mode)
		{
			return null;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001BE")]
		[Address(RVA = "0x774C60", Offset = "0x774060", VA = "0x10774C60")]
		public static Exception CantChangeDateTimeMode(DataSetDateTime oldValue, DataSetDateTime newValue)
		{
			return null;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001BF")]
		[Address(RVA = "0x775250", Offset = "0x774650", VA = "0x10775250")]
		public static Exception ColumnTypeNotSupported()
		{
			return null;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001C0")]
		[Address(RVA = "0x779DB0", Offset = "0x7791B0", VA = "0x10779DB0")]
		public static Exception SetFailed(string name)
		{
			return null;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001C1")]
		[Address(RVA = "0x773EE0", Offset = "0x7732E0", VA = "0x10773EE0")]
		public static Exception CanNotUse()
		{
			return null;
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001C2")]
		[Address(RVA = "0x779F30", Offset = "0x779330", VA = "0x10779F30")]
		public static Exception SetIListObject()
		{
			return null;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001C3")]
		[Address(RVA = "0x7735C0", Offset = "0x7729C0", VA = "0x107735C0")]
		public static Exception AddNewNotAllowNull()
		{
			return null;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001C4")]
		[Address(RVA = "0x778660", Offset = "0x777A60", VA = "0x10778660")]
		public static Exception NotOpen()
		{
			return null;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001C5")]
		[Address(RVA = "0x775860", Offset = "0x774C60", VA = "0x10775860")]
		public static Exception CreateChildView()
		{
			return null;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001C6")]
		[Address(RVA = "0x773C40", Offset = "0x773040", VA = "0x10773C40")]
		public static Exception CanNotDelete()
		{
			return null;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001C7")]
		[Address(RVA = "0x776A60", Offset = "0x775E60", VA = "0x10776A60")]
		public static Exception GetElementIndex(int index)
		{
			return null;
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001C8")]
		[Address(RVA = "0x773550", Offset = "0x772950", VA = "0x10773550")]
		public static Exception AddExternalObject()
		{
			return null;
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001C9")]
		[Address(RVA = "0x773BD0", Offset = "0x772FD0", VA = "0x10773BD0")]
		public static Exception CanNotClear()
		{
			return null;
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001CA")]
		[Address(RVA = "0x776E70", Offset = "0x776270", VA = "0x10776E70")]
		public static Exception InsertExternalObject()
		{
			return null;
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001CB")]
		[Address(RVA = "0x779520", Offset = "0x778920", VA = "0x10779520")]
		public static Exception RemoveExternalObject()
		{
			return null;
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001CC")]
		[Address(RVA = "0x7779A0", Offset = "0x776DA0", VA = "0x107779A0")]
		public static Exception KeyTableMismatch()
		{
			return null;
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001CD")]
		[Address(RVA = "0x777930", Offset = "0x776D30", VA = "0x10777930")]
		public static Exception KeyNoColumns()
		{
			return null;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001CE")]
		[Address(RVA = "0x777A10", Offset = "0x776E10", VA = "0x10777A10")]
		public static Exception KeyTooManyColumns(int cols)
		{
			return null;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001CF")]
		[Address(RVA = "0x7777D0", Offset = "0x776BD0", VA = "0x107777D0")]
		public static Exception KeyDuplicateColumns(string columnName)
		{
			return null;
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D0")]
		[Address(RVA = "0x778F50", Offset = "0x778350", VA = "0x10778F50")]
		public static Exception RelationDataSetMismatch()
		{
			return null;
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D1")]
		[Address(RVA = "0x7752A0", Offset = "0x7746A0", VA = "0x107752A0")]
		public static Exception ColumnsTypeMismatch()
		{
			return null;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D2")]
		[Address(RVA = "0x777850", Offset = "0x776C50", VA = "0x10777850")]
		public static Exception KeyLengthMismatch()
		{
			return null;
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D3")]
		[Address(RVA = "0x7778C0", Offset = "0x776CC0", VA = "0x107778C0")]
		public static Exception KeyLengthZero()
		{
			return null;
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D4")]
		[Address(RVA = "0x776980", Offset = "0x775D80", VA = "0x10776980")]
		public static Exception ForeignRelation()
		{
			return null;
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D5")]
		[Address(RVA = "0x777760", Offset = "0x776B60", VA = "0x10777760")]
		public static Exception KeyColumnsIdentical()
		{
			return null;
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D6")]
		[Address(RVA = "0x779120", Offset = "0x778520", VA = "0x10779120")]
		public static Exception RelationForeignTable(string t1, string t2)
		{
			return null;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D7")]
		[Address(RVA = "0x776B10", Offset = "0x775F10", VA = "0x10776B10")]
		public static Exception GetParentRowTableMismatch(string t1, string t2)
		{
			return null;
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D8")]
		[Address(RVA = "0x779FA0", Offset = "0x7793A0", VA = "0x10779FA0")]
		public static Exception SetParentRowTableMismatch(string t1, string t2)
		{
			return null;
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D9")]
		[Address(RVA = "0x7790B0", Offset = "0x7784B0", VA = "0x107790B0")]
		public static Exception RelationForeignRow()
		{
			return null;
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DA")]
		[Address(RVA = "0x7791A0", Offset = "0x7785A0", VA = "0x107791A0")]
		public static Exception RelationNestedReadOnly()
		{
			return null;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DB")]
		[Address(RVA = "0x77A250", Offset = "0x779650", VA = "0x1077A250")]
		public static Exception TableCantBeNestedInTwoTables(string tableName)
		{
			return null;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DC")]
		[Address(RVA = "0x777C20", Offset = "0x777020", VA = "0x10777C20")]
		public static Exception LoopInNestedRelations(string tableName)
		{
			return null;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DD")]
		[Address(RVA = "0x779040", Offset = "0x778440", VA = "0x10779040")]
		public static Exception RelationDoesNotExist()
		{
			return null;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DE")]
		[Address(RVA = "0x7788B0", Offset = "0x777CB0", VA = "0x107788B0")]
		public static Exception ParentOrChildColumnsDoNotHaveDataSet()
		{
			return null;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DF")]
		[Address(RVA = "0x776D20", Offset = "0x776120", VA = "0x10776D20")]
		public static Exception InValidNestedRelation(string childTableName)
		{
			return null;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E0")]
		[Address(RVA = "0x7772D0", Offset = "0x7766D0", VA = "0x107772D0")]
		public static Exception InvalidParentNamespaceinNestedRelation(string childTableName)
		{
			return null;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E1")]
		[Address(RVA = "0x779A30", Offset = "0x778E30", VA = "0x10779A30")]
		public static Exception RowNotInTheDataSet()
		{
			return null;
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E2")]
		[Address(RVA = "0x779AA0", Offset = "0x778EA0", VA = "0x10779AA0")]
		public static Exception RowNotInTheTable()
		{
			return null;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E3")]
		[Address(RVA = "0x776290", Offset = "0x775690", VA = "0x10776290")]
		public static Exception EditInRowChanging()
		{
			return null;
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E4")]
		[Address(RVA = "0x776380", Offset = "0x775780", VA = "0x10776380")]
		public static Exception EndEditInRowChanging()
		{
			return null;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E5")]
		[Address(RVA = "0x773B60", Offset = "0x772F60", VA = "0x10773B60")]
		public static Exception BeginEditInRowChanging()
		{
			return null;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E6")]
		[Address(RVA = "0x773F50", Offset = "0x773350", VA = "0x10773F50")]
		public static Exception CancelEditInRowChanging()
		{
			return null;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E7")]
		[Address(RVA = "0x775D00", Offset = "0x775100", VA = "0x10775D00")]
		public static Exception DeleteInRowDeleting()
		{
			return null;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E8")]
		[Address(RVA = "0x77AD00", Offset = "0x77A100", VA = "0x1077AD00")]
		public static Exception ValueArrayLength()
		{
			return null;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E9")]
		[Address(RVA = "0x7783E0", Offset = "0x7777E0", VA = "0x107783E0")]
		public static Exception NoCurrentData()
		{
			return null;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001EA")]
		[Address(RVA = "0x778450", Offset = "0x777850", VA = "0x10778450")]
		public static Exception NoOriginalData()
		{
			return null;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001EB")]
		[Address(RVA = "0x7784C0", Offset = "0x7778C0", VA = "0x107784C0")]
		public static Exception NoProposedData()
		{
			return null;
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001EC")]
		[Address(RVA = "0x779BC0", Offset = "0x778FC0", VA = "0x10779BC0")]
		public static Exception RowRemovedFromTheTable()
		{
			return null;
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001ED")]
		[Address(RVA = "0x775D70", Offset = "0x775170", VA = "0x10775D70")]
		public static Exception DeletedRowInaccessible()
		{
			return null;
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001EE")]
		[Address(RVA = "0x7796D0", Offset = "0x778AD0", VA = "0x107796D0")]
		public static Exception RowAlreadyDeleted()
		{
			return null;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001EF")]
		[Address(RVA = "0x779890", Offset = "0x778C90", VA = "0x10779890")]
		public static Exception RowEmpty()
		{
			return null;
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F0")]
		[Address(RVA = "0x7774C0", Offset = "0x7768C0", VA = "0x107774C0")]
		public static Exception InvalidRowVersion()
		{
			return null;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F1")]
		[Address(RVA = "0x779B10", Offset = "0x778F10", VA = "0x10779B10")]
		public static Exception RowOutOfRange(int index)
		{
			return null;
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F2")]
		[Address(RVA = "0x779980", Offset = "0x778D80", VA = "0x10779980")]
		public static Exception RowInsertTwice(int index, string tableName)
		{
			return null;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F3")]
		[Address(RVA = "0x779900", Offset = "0x778D00", VA = "0x10779900")]
		public static Exception RowInsertMissing(string tableName)
		{
			return null;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F4")]
		[Address(RVA = "0x779820", Offset = "0x778C20", VA = "0x10779820")]
		public static Exception RowAlreadyRemoved()
		{
			return null;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F5")]
		[Address(RVA = "0x778060", Offset = "0x777460", VA = "0x10778060")]
		public static Exception MultipleParents()
		{
			return null;
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F6")]
		[Address(RVA = "0x777480", Offset = "0x776880", VA = "0x10777480")]
		public static Exception InvalidRowState(DataRowState state)
		{
			return null;
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F7")]
		[Address(RVA = "0x777410", Offset = "0x776810", VA = "0x10777410")]
		public static Exception InvalidRowBitPattern()
		{
			return null;
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F8")]
		[Address(RVA = "0x779D40", Offset = "0x779140", VA = "0x10779D40")]
		internal static Exception SetDataSetNameToEmpty()
		{
			return null;
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F9")]
		[Address(RVA = "0x779CC0", Offset = "0x7790C0", VA = "0x10779CC0")]
		internal static Exception SetDataSetNameConflicting(string name)
		{
			return null;
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001FA")]
		[Address(RVA = "0x7758D0", Offset = "0x774CD0", VA = "0x107758D0")]
		public static Exception DataSetUnsupportedSchema(string ns)
		{
			return null;
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001FB")]
		[Address(RVA = "0x777D30", Offset = "0x777130", VA = "0x10777D30")]
		public static Exception MergeMissingDefinition(string obj)
		{
			return null;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001FC")]
		[Address(RVA = "0x77A610", Offset = "0x779A10", VA = "0x1077A610")]
		public static Exception TablesInDifferentSets()
		{
			return null;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001FD")]
		[Address(RVA = "0x778D00", Offset = "0x778100", VA = "0x10778D00")]
		public static Exception RelationAlreadyExists()
		{
			return null;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001FE")]
		[Address(RVA = "0x779740", Offset = "0x778B40", VA = "0x10779740")]
		public static Exception RowAlreadyInOtherCollection()
		{
			return null;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001FF")]
		[Address(RVA = "0x7797B0", Offset = "0x778BB0", VA = "0x107797B0")]
		public static Exception RowAlreadyInTheCollection()
		{
			return null;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000200")]
		[Address(RVA = "0x778C90", Offset = "0x778090", VA = "0x10778C90")]
		public static Exception RecordStateRange()
		{
			return null;
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000201")]
		[Address(RVA = "0x776DA0", Offset = "0x7761A0", VA = "0x10776DA0")]
		public static Exception IndexKeyLength(int length, int keyLength)
		{
			return null;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000202")]
		[Address(RVA = "0x779630", Offset = "0x778A30", VA = "0x10779630")]
		public static Exception RemovePrimaryKey(DataTable table)
		{
			return null;
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000203")]
		[Address(RVA = "0x778D70", Offset = "0x778170", VA = "0x10778D70")]
		public static Exception RelationAlreadyInOtherDataSet()
		{
			return null;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000204")]
		[Address(RVA = "0x778DE0", Offset = "0x7781E0", VA = "0x10778DE0")]
		public static Exception RelationAlreadyInTheDataSet()
		{
			return null;
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000205")]
		[Address(RVA = "0x779210", Offset = "0x778610", VA = "0x10779210")]
		public static Exception RelationNotInTheDataSet(string relation)
		{
			return null;
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000206")]
		[Address(RVA = "0x779290", Offset = "0x778690", VA = "0x10779290")]
		public static Exception RelationOutOfRange(object index)
		{
			return null;
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000207")]
		[Address(RVA = "0x7760E0", Offset = "0x7754E0", VA = "0x107760E0")]
		public static Exception DuplicateRelation(string relation)
		{
			return null;
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000208")]
		[Address(RVA = "0x779440", Offset = "0x778840", VA = "0x10779440")]
		public static Exception RelationTableNull()
		{
			return null;
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000209")]
		[Address(RVA = "0x778FD0", Offset = "0x7783D0", VA = "0x10778FD0")]
		public static Exception RelationDataSetNull()
		{
			return null;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020A")]
		[Address(RVA = "0x7794B0", Offset = "0x7788B0", VA = "0x107794B0")]
		public static Exception RelationTableWasRemoved()
		{
			return null;
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020B")]
		[Address(RVA = "0x778920", Offset = "0x777D20", VA = "0x10778920")]
		public static Exception ParentTableMismatch()
		{
			return null;
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020C")]
		[Address(RVA = "0x774E50", Offset = "0x774250", VA = "0x10774E50")]
		public static Exception ChildTableMismatch()
		{
			return null;
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020D")]
		[Address(RVA = "0x7763F0", Offset = "0x7757F0", VA = "0x107763F0")]
		public static Exception EnforceConstraint()
		{
			return null;
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020E")]
		[Address(RVA = "0x774DE0", Offset = "0x7741E0", VA = "0x10774DE0")]
		public static Exception CaseLocaleMismatch()
		{
			return null;
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020F")]
		[Address(RVA = "0x7743D0", Offset = "0x7737D0", VA = "0x107743D0")]
		public static Exception CannotChangeCaseLocale()
		{
			return null;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000210")]
		[Address(RVA = "0x774360", Offset = "0x773760", VA = "0x10774360")]
		public static Exception CannotChangeCaseLocale(Exception innerException)
		{
			return null;
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000211")]
		[Address(RVA = "0x7773D0", Offset = "0x7767D0", VA = "0x107773D0")]
		public static Exception InvalidRemotingFormat(SerializationFormat mode)
		{
			return null;
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000212")]
		[Address(RVA = "0x77A2D0", Offset = "0x7796D0", VA = "0x1077A2D0")]
		public static Exception TableForeignPrimaryKey()
		{
			return null;
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000213")]
		[Address(RVA = "0x77A1E0", Offset = "0x7795E0", VA = "0x1077A1E0")]
		public static Exception TableCannotAddToSimpleContent()
		{
			return null;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000214")]
		[Address(RVA = "0x778530", Offset = "0x777930", VA = "0x10778530")]
		public static Exception NoTableName()
		{
			return null;
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000215")]
		[Address(RVA = "0x7780D0", Offset = "0x7774D0", VA = "0x107780D0")]
		public static Exception MultipleTextOnlyColumns()
		{
			return null;
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000216")]
		[Address(RVA = "0x7775B0", Offset = "0x7769B0", VA = "0x107775B0")]
		public static Exception InvalidSortString(string sort)
		{
			return null;
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000217")]
		[Address(RVA = "0x776200", Offset = "0x775600", VA = "0x10776200")]
		public static Exception DuplicateTableName(string table)
		{
			return null;
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000218")]
		[Address(RVA = "0x776170", Offset = "0x775570", VA = "0x10776170")]
		public static Exception DuplicateTableName2(string table, string ns)
		{
			return null;
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000219")]
		[Address(RVA = "0x779C30", Offset = "0x779030", VA = "0x10779C30")]
		public static Exception SelfnestedDatasetConflictingName(string table)
		{
			return null;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600021A")]
		[Address(RVA = "0x7759C0", Offset = "0x774DC0", VA = "0x107759C0")]
		public static Exception DatasetConflictingName(string table)
		{
			return null;
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600021B")]
		[Address(RVA = "0x77A100", Offset = "0x779500", VA = "0x1077A100")]
		public static Exception TableAlreadyInOtherDataSet()
		{
			return null;
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600021C")]
		[Address(RVA = "0x77A170", Offset = "0x779570", VA = "0x1077A170")]
		public static Exception TableAlreadyInTheDataSet()
		{
			return null;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600021D")]
		[Address(RVA = "0x77A560", Offset = "0x779960", VA = "0x1077A560")]
		public static Exception TableOutOfRange(int index)
		{
			return null;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600021E")]
		[Address(RVA = "0x77A4E0", Offset = "0x7798E0", VA = "0x1077A4E0")]
		public static Exception TableNotInTheDataSet(string table)
		{
			return null;
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600021F")]
		[Address(RVA = "0x77A3F0", Offset = "0x7797F0", VA = "0x1077A3F0")]
		public static Exception TableInRelation()
		{
			return null;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000220")]
		[Address(RVA = "0x77A340", Offset = "0x779740", VA = "0x1077A340")]
		public static Exception TableInConstraint(DataTable table, Constraint constraint)
		{
			return null;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000221")]
		[Address(RVA = "0x773D90", Offset = "0x773190", VA = "0x10773D90")]
		public static Exception CanNotSerializeDataTableHierarchy()
		{
			return null;
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000222")]
		[Address(RVA = "0x773D20", Offset = "0x773120", VA = "0x10773D20")]
		public static Exception CanNotRemoteDataTable()
		{
			return null;
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000223")]
		[Address(RVA = "0x773E70", Offset = "0x773270", VA = "0x10773E70")]
		public static Exception CanNotSetRemotingFormat()
		{
			return null;
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000224")]
		[Address(RVA = "0x773E00", Offset = "0x773200", VA = "0x10773E00")]
		public static Exception CanNotSerializeDataTableWithEmptyName()
		{
			return null;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000225")]
		[Address(RVA = "0x77A460", Offset = "0x779860", VA = "0x1077A460")]
		public static Exception TableNotFound(string tableName)
		{
			return null;
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000226")]
		[Address(RVA = "0x7736A0", Offset = "0x772AA0", VA = "0x107736A0")]
		public static Exception AggregateException(AggregateType aggregateType, Type type)
		{
			return null;
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000227")]
		[Address(RVA = "0x777630", Offset = "0x776A30", VA = "0x10777630")]
		public static Exception InvalidStorageType(TypeCode typecode)
		{
			return null;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000228")]
		[Address(RVA = "0x778AE0", Offset = "0x777EE0", VA = "0x10778AE0")]
		public static Exception RangeArgument(int min, int max)
		{
			return null;
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000229")]
		[Address(RVA = "0x7787C0", Offset = "0x777BC0", VA = "0x107787C0")]
		public static Exception NullRange()
		{
			return null;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600022A")]
		[Address(RVA = "0x778280", Offset = "0x777680", VA = "0x10778280")]
		public static Exception NegativeMinimumCapacity()
		{
			return null;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600022B")]
		[Address(RVA = "0x778A10", Offset = "0x777E10", VA = "0x10778A10")]
		public static Exception ProblematicChars(char charValue)
		{
			return null;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600022C")]
		[Address(RVA = "0x77A090", Offset = "0x779490", VA = "0x1077A090")]
		public static Exception StorageSetFailed()
		{
			return null;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600022D")]
		[Address(RVA = "0x77A020", Offset = "0x779420", VA = "0x1077A020")]
		public static Exception SimpleTypeNotSupported()
		{
			return null;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600022E")]
		[Address(RVA = "0x777EA0", Offset = "0x7772A0", VA = "0x10777EA0")]
		public static Exception MissingAttribute(string attribute)
		{
			return null;
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600022F")]
		[Address(RVA = "0x777E20", Offset = "0x777220", VA = "0x10777E20")]
		public static Exception MissingAttribute(string element, string attribute)
		{
			return null;
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000230")]
		[Address(RVA = "0x776F70", Offset = "0x776370", VA = "0x10776F70")]
		public static Exception InvalidAttributeValue(string name, string value)
		{
			return null;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000231")]
		[Address(RVA = "0x773880", Offset = "0x772C80", VA = "0x10773880")]
		public static Exception AttributeValues(string name, string value1, string value2)
		{
			return null;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000232")]
		[Address(RVA = "0x776300", Offset = "0x775700", VA = "0x10776300")]
		public static Exception ElementTypeNotFound(string name)
		{
			return null;
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000233")]
		[Address(RVA = "0x779340", Offset = "0x778740", VA = "0x10779340")]
		public static Exception RelationParentNameMissing(string rel)
		{
			return null;
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000234")]
		[Address(RVA = "0x778ED0", Offset = "0x7782D0", VA = "0x10778ED0")]
		public static Exception RelationChildNameMissing(string rel)
		{
			return null;
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000235")]
		[Address(RVA = "0x7793C0", Offset = "0x7787C0", VA = "0x107793C0")]
		public static Exception RelationTableKeyMissing(string rel)
		{
			return null;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000236")]
		[Address(RVA = "0x778E50", Offset = "0x778250", VA = "0x10778E50")]
		public static Exception RelationChildKeyMissing(string rel)
		{
			return null;
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000237")]
		[Address(RVA = "0x77AA60", Offset = "0x779E60", VA = "0x1077AA60")]
		public static Exception UndefinedDatatype(string name)
		{
			return null;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000238")]
		[Address(RVA = "0x775A50", Offset = "0x774E50", VA = "0x10775A50")]
		public static Exception DatatypeNotDefined()
		{
			return null;
		}

		// Token: 0x06000239 RID: 569 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000239")]
		[Address(RVA = "0x777DB0", Offset = "0x7771B0", VA = "0x10777DB0")]
		public static Exception MismatchKeyLength()
		{
			return null;
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600023A")]
		[Address(RVA = "0x777160", Offset = "0x776560", VA = "0x10777160")]
		public static Exception InvalidField(string name)
		{
			return null;
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600023B")]
		[Address(RVA = "0x777530", Offset = "0x776930", VA = "0x10777530")]
		public static Exception InvalidSelector(string name)
		{
			return null;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600023C")]
		[Address(RVA = "0x774EC0", Offset = "0x7742C0", VA = "0x10774EC0")]
		public static Exception CircularComplexType(string name)
		{
			return null;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600023D")]
		[Address(RVA = "0x774540", Offset = "0x773940", VA = "0x10774540")]
		public static Exception CannotInstantiateAbstract(string name)
		{
			return null;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600023E")]
		[Address(RVA = "0x7771E0", Offset = "0x7765E0", VA = "0x107771E0")]
		public static Exception InvalidKey(string name)
		{
			return null;
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600023F")]
		[Address(RVA = "0x775E50", Offset = "0x775250", VA = "0x10775E50")]
		public static Exception DiffgramMissingTable(string name)
		{
			return null;
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000240")]
		[Address(RVA = "0x775DE0", Offset = "0x7751E0", VA = "0x10775DE0")]
		public static Exception DiffgramMissingSQL()
		{
			return null;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000241")]
		[Address(RVA = "0x775F60", Offset = "0x775360", VA = "0x10775F60")]
		public static Exception DuplicateConstraintRead(string str)
		{
			return null;
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000242")]
		[Address(RVA = "0x7751D0", Offset = "0x7745D0", VA = "0x107751D0")]
		public static Exception ColumnTypeConflict(string name)
		{
			return null;
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000243")]
		[Address(RVA = "0x7744C0", Offset = "0x7738C0", VA = "0x107744C0")]
		public static Exception CannotConvert(string name, string type)
		{
			return null;
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000244")]
		[Address(RVA = "0x777F50", Offset = "0x777350", VA = "0x10777F50")]
		public static Exception MissingRefer(string name)
		{
			return null;
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000245")]
		[Address(RVA = "0x777350", Offset = "0x776750", VA = "0x10777350")]
		public static Exception InvalidPrefix(string name)
		{
			return null;
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000246")]
		[Address(RVA = "0x773CB0", Offset = "0x7730B0", VA = "0x10773CB0")]
		public static Exception CanNotDeserializeObjectType()
		{
			return null;
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000247")]
		[Address(RVA = "0x7776F0", Offset = "0x776AF0", VA = "0x107776F0")]
		public static Exception IsDataSetAttributeMissingInSchema()
		{
			return null;
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000248")]
		[Address(RVA = "0x77A720", Offset = "0x779B20", VA = "0x1077A720")]
		public static Exception TooManyIsDataSetAtributeInSchema()
		{
			return null;
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000249")]
		[Address(RVA = "0x7782F0", Offset = "0x7776F0", VA = "0x107782F0")]
		public static Exception NestedCircular(string name)
		{
			return null;
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600024A")]
		[Address(RVA = "0x777FE0", Offset = "0x7773E0", VA = "0x10777FE0")]
		public static Exception MultipleParentRows(string tableQName)
		{
			return null;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600024B")]
		[Address(RVA = "0x778990", Offset = "0x777D90", VA = "0x10778990")]
		public static Exception PolymorphismNotSupported(string typeName)
		{
			return null;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600024C")]
		[Address(RVA = "0x775950", Offset = "0x774D50", VA = "0x10775950")]
		public static Exception DataTableInferenceNotSupported()
		{
			return null;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600024D")]
		[Address(RVA = "0x77A6E0", Offset = "0x779AE0", VA = "0x1077A6E0")]
		internal static void ThrowMultipleTargetConverter(Exception innerException)
		{
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600024E")]
		[Address(RVA = "0x776060", Offset = "0x775460", VA = "0x10776060")]
		public static Exception DuplicateDeclaration(string name)
		{
			return null;
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600024F")]
		[Address(RVA = "0x7769F0", Offset = "0x775DF0", VA = "0x107769F0")]
		public static Exception FoundEntity()
		{
			return null;
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000250")]
		[Address(RVA = "0x777CE0", Offset = "0x7770E0", VA = "0x10777CE0")]
		public static Exception MergeFailed(string name)
		{
			return null;
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000251")]
		[Address(RVA = "0x7757A0", Offset = "0x774BA0", VA = "0x107757A0")]
		public static Exception ConvertFailed(Type type1, Type type2)
		{
			return null;
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000252")]
		[Address(RVA = "0x7770E0", Offset = "0x7764E0", VA = "0x107770E0")]
		internal static Exception InvalidDuplicateNamedSimpleTypeDelaration(string stName, string errorStr)
		{
			return null;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000253")]
		[Address(RVA = "0x776EE0", Offset = "0x7762E0", VA = "0x10776EE0")]
		internal static Exception InternalRBTreeError(RBTreeError internalError)
		{
			return null;
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000254")]
		[Address(RVA = "0x776460", Offset = "0x775860", VA = "0x10776460")]
		public static Exception EnumeratorModified()
		{
			return null;
		}
	}
}
