using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

// Token: 0x02000002 RID: 2
[Token(Token = "0x2000002")]
public class Input : MonoBehaviour
{
	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	// (set) Token: 0x06000002 RID: 2 RVA: 0x00002066 File Offset: 0x00000266
	[Token(Token = "0x17000001")]
	public static bool simulateMouseWithTouches
	{
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x1040A00", Offset = "0x103FE00", VA = "0x11040A00")]
		get
		{
			return default(bool);
		}
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x1040A60", Offset = "0x103FE60", VA = "0x11040A60")]
		set
		{
		}
	}

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x06000003 RID: 3 RVA: 0x00002068 File Offset: 0x00000268
	[Token(Token = "0x17000002")]
	public static bool anyKey
	{
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x1040880", Offset = "0x103FC80", VA = "0x11040880")]
		get
		{
			return default(bool);
		}
	}

	// Token: 0x17000003 RID: 3
	// (get) Token: 0x06000004 RID: 4 RVA: 0x00002080 File Offset: 0x00000280
	[Token(Token = "0x17000003")]
	public static bool anyKeyDown
	{
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x1040870", Offset = "0x103FC70", VA = "0x11040870")]
		get
		{
			return default(bool);
		}
	}

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x06000005 RID: 5 RVA: 0x00002096 File Offset: 0x00000296
	[Token(Token = "0x17000004")]
	public static string inputString
	{
		[Token(Token = "0x6000005")]
		[Address(RVA = "0x1040900", Offset = "0x103FD00", VA = "0x11040900")]
		get
		{
			return null;
		}
	}

	// Token: 0x17000005 RID: 5
	// (get) Token: 0x06000006 RID: 6 RVA: 0x0000209C File Offset: 0x0000029C
	[Token(Token = "0x17000005")]
	public static Vector3 acceleration
	{
		[Token(Token = "0x6000006")]
		[Address(RVA = "0x1040840", Offset = "0x103FC40", VA = "0x11040840")]
		get
		{
			return default(Vector3);
		}
	}

	// Token: 0x17000006 RID: 6
	// (get) Token: 0x06000007 RID: 7 RVA: 0x00002096 File Offset: 0x00000296
	[Token(Token = "0x17000006")]
	public static AccelerationEvent[] accelerationEvents
	{
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x1040830", Offset = "0x103FC30", VA = "0x11040830")]
		get
		{
			return null;
		}
	}

	// Token: 0x17000007 RID: 7
	// (get) Token: 0x06000008 RID: 8 RVA: 0x000020B4 File Offset: 0x000002B4
	[Token(Token = "0x17000007")]
	public static int accelerationEventCount
	{
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x1040820", Offset = "0x103FC20", VA = "0x11040820")]
		get
		{
			return 0;
		}
	}

	// Token: 0x17000008 RID: 8
	// (get) Token: 0x06000009 RID: 9 RVA: 0x00002096 File Offset: 0x00000296
	[Token(Token = "0x17000008")]
	public static Touch[] touches
	{
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x1040A30", Offset = "0x103FE30", VA = "0x11040A30")]
		get
		{
			return null;
		}
	}

	// Token: 0x17000009 RID: 9
	// (get) Token: 0x0600000A RID: 10 RVA: 0x000020CC File Offset: 0x000002CC
	[Token(Token = "0x17000009")]
	public static int touchCount
	{
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x48C4C0", Offset = "0x48B8C0", VA = "0x1048C4C0")]
		get
		{
			return 0;
		}
	}

	// Token: 0x1700000A RID: 10
	// (get) Token: 0x0600000B RID: 11 RVA: 0x000020E4 File Offset: 0x000002E4
	[Token(Token = "0x1700000A")]
	public static bool mousePresent
	{
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x48C4A0", Offset = "0x48B8A0", VA = "0x1048C4A0")]
		get
		{
			return default(bool);
		}
	}

	// Token: 0x1700000B RID: 11
	// (get) Token: 0x0600000C RID: 12 RVA: 0x000020FC File Offset: 0x000002FC
	// (set) Token: 0x0600000D RID: 13 RVA: 0x00002066 File Offset: 0x00000266
	[Token(Token = "0x1700000B")]
	[Obsolete]
	public static bool eatKeyPressOnTextFieldFocus
	{
		[Token(Token = "0x600000C")]
		[Address(RVA = "0x10408D0", Offset = "0x103FCD0", VA = "0x110408D0")]
		get
		{
			return default(bool);
		}
		[Token(Token = "0x600000D")]
		[Address(RVA = "0x1040A40", Offset = "0x103FE40", VA = "0x11040A40")]
		set
		{
		}
	}

	// Token: 0x1700000C RID: 12
	// (get) Token: 0x0600000E RID: 14 RVA: 0x00002114 File Offset: 0x00000314
	[Token(Token = "0x1700000C")]
	public static bool stylusTouchSupported
	{
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x1040A10", Offset = "0x103FE10", VA = "0x11040A10")]
		get
		{
			return default(bool);
		}
	}

	// Token: 0x1700000D RID: 13
	// (get) Token: 0x0600000F RID: 15 RVA: 0x0000212C File Offset: 0x0000032C
	[Token(Token = "0x1700000D")]
	public static bool touchSupported
	{
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x48C4D0", Offset = "0x48B8D0", VA = "0x1048C4D0")]
		get
		{
			return default(bool);
		}
	}

	// Token: 0x1700000E RID: 14
	// (get) Token: 0x06000010 RID: 16 RVA: 0x00002144 File Offset: 0x00000344
	// (set) Token: 0x06000011 RID: 17 RVA: 0x00002066 File Offset: 0x00000266
	[Token(Token = "0x1700000E")]
	public static bool multiTouchEnabled
	{
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x10409F0", Offset = "0x103FDF0", VA = "0x110409F0")]
		get
		{
			return default(bool);
		}
		[Token(Token = "0x6000011")]
		[Address(RVA = "0x1040A50", Offset = "0x103FE50", VA = "0x11040A50")]
		set
		{
		}
	}

	// Token: 0x1700000F RID: 15
	// (get) Token: 0x06000012 RID: 18 RVA: 0x00002096 File Offset: 0x00000296
	[Token(Token = "0x1700000F")]
	public static LocationService location
	{
		[Token(Token = "0x6000012")]
		[Address(RVA = "0x1040920", Offset = "0x103FD20", VA = "0x11040920")]
		get
		{
			return null;
		}
	}

	// Token: 0x17000010 RID: 16
	// (get) Token: 0x06000013 RID: 19 RVA: 0x00002096 File Offset: 0x00000296
	[Token(Token = "0x17000010")]
	public static Compass compass
	{
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x10408A0", Offset = "0x103FCA0", VA = "0x110408A0")]
		get
		{
			return null;
		}
	}

	// Token: 0x17000011 RID: 17
	// (get) Token: 0x06000014 RID: 20 RVA: 0x0000215C File Offset: 0x0000035C
	[Token(Token = "0x17000011")]
	public static DeviceOrientation deviceOrientation
	{
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x10408C0", Offset = "0x103FCC0", VA = "0x110408C0")]
		get
		{
			return DeviceOrientation.Unknown;
		}
	}

	// Token: 0x17000012 RID: 18
	// (get) Token: 0x06000015 RID: 21 RVA: 0x00002174 File Offset: 0x00000374
	[Token(Token = "0x17000012")]
	public static IMECompositionMode imeCompositionMode
	{
		[Token(Token = "0x6000015")]
		[Address(RVA = "0x48C480", Offset = "0x48B880", VA = "0x1048C480")]
		get
		{
			return IMECompositionMode.Auto;
		}
	}

	// Token: 0x17000013 RID: 19
	// (get) Token: 0x06000016 RID: 22 RVA: 0x00002096 File Offset: 0x00000296
	[Token(Token = "0x17000013")]
	public static string compositionString
	{
		[Token(Token = "0x6000016")]
		[Address(RVA = "0x48C470", Offset = "0x48B870", VA = "0x1048C470")]
		get
		{
			return null;
		}
	}

	// Token: 0x17000014 RID: 20
	// (get) Token: 0x06000017 RID: 23 RVA: 0x0000218C File Offset: 0x0000038C
	[Token(Token = "0x17000014")]
	public static bool imeIsSelected
	{
		[Token(Token = "0x6000017")]
		[Address(RVA = "0x10408F0", Offset = "0x103FCF0", VA = "0x110408F0")]
		get
		{
			return default(bool);
		}
	}

	// Token: 0x17000015 RID: 21
	// (get) Token: 0x06000018 RID: 24 RVA: 0x000021A4 File Offset: 0x000003A4
	[Token(Token = "0x17000015")]
	public static bool touchPressureSupported
	{
		[Token(Token = "0x6000018")]
		[Address(RVA = "0x1040A20", Offset = "0x103FE20", VA = "0x11040A20")]
		get
		{
			return default(bool);
		}
	}

	// Token: 0x17000016 RID: 22
	// (get) Token: 0x06000019 RID: 25 RVA: 0x000021BC File Offset: 0x000003BC
	[Token(Token = "0x17000016")]
	public static Vector2 mouseScrollDelta
	{
		[Token(Token = "0x6000019")]
		[Address(RVA = "0x48C4B0", Offset = "0x48B8B0", VA = "0x1048C4B0")]
		get
		{
			return default(Vector2);
		}
	}

	// Token: 0x17000017 RID: 23
	// (get) Token: 0x0600001A RID: 26 RVA: 0x000021D4 File Offset: 0x000003D4
	[Token(Token = "0x17000017")]
	public static Vector2 mousePosition
	{
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x1040970", Offset = "0x103FD70", VA = "0x11040970")]
		get
		{
			return default(Vector2);
		}
	}

	// Token: 0x17000018 RID: 24
	// (get) Token: 0x0600001B RID: 27 RVA: 0x00002096 File Offset: 0x00000296
	[Token(Token = "0x17000018")]
	public static Gyroscope gyro
	{
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x10408E0", Offset = "0x103FCE0", VA = "0x110408E0")]
		get
		{
			return null;
		}
	}

	// Token: 0x17000019 RID: 25
	// (get) Token: 0x0600001C RID: 28 RVA: 0x000021EC File Offset: 0x000003EC
	[Token(Token = "0x17000019")]
	public static Vector2 compositionCursorPos
	{
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x48C460", Offset = "0x48B860", VA = "0x1048C460")]
		get
		{
			return default(Vector2);
		}
	}

	// Token: 0x1700001A RID: 26
	// (get) Token: 0x0600001D RID: 29 RVA: 0x00002204 File Offset: 0x00000404
	[Token(Token = "0x1700001A")]
	public static bool backButtonLeavesApp
	{
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x1040890", Offset = "0x103FC90", VA = "0x11040890")]
		get
		{
			return default(bool);
		}
	}

	// Token: 0x1700001B RID: 27
	// (get) Token: 0x0600001E RID: 30 RVA: 0x0000221C File Offset: 0x0000041C
	[Token(Token = "0x1700001B")]
	[Obsolete]
	public static bool isGyroAvailable
	{
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x1040910", Offset = "0x103FD10", VA = "0x11040910")]
		get
		{
			return default(bool);
		}
	}

	// Token: 0x1700001C RID: 28
	// (get) Token: 0x0600001F RID: 31 RVA: 0x00002234 File Offset: 0x00000434
	[Token(Token = "0x1700001C")]
	public static bool compensateSensors
	{
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x10408B0", Offset = "0x103FCB0", VA = "0x110408B0")]
		get
		{
			return default(bool);
		}
	}

	// Token: 0x06000020 RID: 32 RVA: 0x0000224C File Offset: 0x0000044C
	[Token(Token = "0x6000020")]
	[Address(RVA = "0x103F5D0", Offset = "0x103E9D0", VA = "0x1103F5D0")]
	public static AccelerationEvent GetAccelerationEvent(int index)
	{
		return default(AccelerationEvent);
	}

	// Token: 0x06000021 RID: 33 RVA: 0x00002264 File Offset: 0x00000464
	[Token(Token = "0x6000021")]
	[Address(RVA = "0x103F7B0", Offset = "0x103EBB0", VA = "0x1103F7B0")]
	public static float GetAxis(string axis)
	{
		return 0f;
	}

	// Token: 0x06000022 RID: 34 RVA: 0x0000227C File Offset: 0x0000047C
	[Token(Token = "0x6000022")]
	[Address(RVA = "0x103F740", Offset = "0x103EB40", VA = "0x1103F740")]
	public static float GetAxisRaw(string axis)
	{
		return 0f;
	}

	// Token: 0x06000023 RID: 35 RVA: 0x00002294 File Offset: 0x00000494
	[Token(Token = "0x6000023")]
	[Address(RVA = "0x103FF80", Offset = "0x103F380", VA = "0x1103FF80")]
	public static bool GetButton(string Button)
	{
		return default(bool);
	}

	// Token: 0x06000024 RID: 36 RVA: 0x000022AC File Offset: 0x000004AC
	[Token(Token = "0x6000024")]
	[Address(RVA = "0x103FA20", Offset = "0x103EE20", VA = "0x1103FA20")]
	public static bool GetButtonDown(string Button)
	{
		return default(bool);
	}

	// Token: 0x06000025 RID: 37 RVA: 0x000022C4 File Offset: 0x000004C4
	[Token(Token = "0x6000025")]
	[Address(RVA = "0x103FE00", Offset = "0x103F200", VA = "0x1103FE00")]
	public static bool GetButtonUp(string Button)
	{
		return default(bool);
	}

	// Token: 0x06000026 RID: 38 RVA: 0x00002096 File Offset: 0x00000296
	[Token(Token = "0x6000026")]
	[Address(RVA = "0x1040100", Offset = "0x103F500", VA = "0x11040100")]
	public static string[] GetJoystickNames()
	{
		return null;
	}

	// Token: 0x06000027 RID: 39 RVA: 0x000022DC File Offset: 0x000004DC
	[Token(Token = "0x6000027")]
	[Address(RVA = "0x1040150", Offset = "0x103F550", VA = "0x11040150")]
	public static bool GetKey(string key)
	{
		return default(bool);
	}

	// Token: 0x06000028 RID: 40 RVA: 0x000022F4 File Offset: 0x000004F4
	[Token(Token = "0x6000028")]
	[Address(RVA = "0x1040140", Offset = "0x103F540", VA = "0x11040140")]
	public static bool GetKey(KeyCode key)
	{
		return default(bool);
	}

	// Token: 0x06000029 RID: 41 RVA: 0x0000230C File Offset: 0x0000050C
	[Token(Token = "0x6000029")]
	[Address(RVA = "0x1040120", Offset = "0x103F520", VA = "0x11040120")]
	public static bool GetKeyDown(string key)
	{
		return default(bool);
	}

	// Token: 0x0600002A RID: 42 RVA: 0x00002324 File Offset: 0x00000524
	[Token(Token = "0x600002A")]
	[Address(RVA = "0x1040110", Offset = "0x103F510", VA = "0x11040110")]
	public static bool GetKeyDown(KeyCode key)
	{
		return default(bool);
	}

	// Token: 0x0600002B RID: 43 RVA: 0x0000233C File Offset: 0x0000053C
	[Token(Token = "0x600002B")]
	[Address(RVA = "0x1040130", Offset = "0x103F530", VA = "0x11040130")]
	public static bool GetKeyUp(string key)
	{
		return default(bool);
	}

	// Token: 0x0600002C RID: 44 RVA: 0x00002354 File Offset: 0x00000554
	[Token(Token = "0x600002C")]
	[Address(RVA = "0x1040140", Offset = "0x103F540", VA = "0x11040140")]
	public static bool GetKeyUp(KeyCode key)
	{
		return default(bool);
	}

	// Token: 0x0600002D RID: 45 RVA: 0x0000236C File Offset: 0x0000056C
	[Token(Token = "0x600002D")]
	[Address(RVA = "0x1040180", Offset = "0x103F580", VA = "0x11040180")]
	public static bool GetMouseButton(int button)
	{
		return default(bool);
	}

	// Token: 0x0600002E RID: 46 RVA: 0x00002384 File Offset: 0x00000584
	[Token(Token = "0x600002E")]
	[Address(RVA = "0x1040160", Offset = "0x103F560", VA = "0x11040160")]
	public static bool GetMouseButtonDown(int button)
	{
		return default(bool);
	}

	// Token: 0x0600002F RID: 47 RVA: 0x0000239C File Offset: 0x0000059C
	[Token(Token = "0x600002F")]
	[Address(RVA = "0x1040170", Offset = "0x103F570", VA = "0x11040170")]
	public static bool GetMouseButtonUp(int button)
	{
		return default(bool);
	}

	// Token: 0x06000030 RID: 48 RVA: 0x000023B4 File Offset: 0x000005B4
	[Token(Token = "0x6000030")]
	[Address(RVA = "0x1040190", Offset = "0x103F590", VA = "0x11040190")]
	public static Touch GetTouch(int index)
	{
		return default(Touch);
	}

	// Token: 0x06000031 RID: 49 RVA: 0x00002066 File Offset: 0x00000266
	[Token(Token = "0x6000031")]
	[Address(RVA = "0x1040660", Offset = "0x103FA60", VA = "0x11040660")]
	public static void ResetInputAxes()
	{
	}

	// Token: 0x06000032 RID: 50 RVA: 0x000023CC File Offset: 0x000005CC
	[Token(Token = "0x6000032")]
	[Address(RVA = "0x103F8F0", Offset = "0x103ECF0", VA = "0x1103F8F0")]
	public static bool GetButtonDownMobile(string name)
	{
		return default(bool);
	}

	// Token: 0x06000033 RID: 51 RVA: 0x00002096 File Offset: 0x00000296
	[Token(Token = "0x6000033")]
	[Address(RVA = "0x103F820", Offset = "0x103EC20", VA = "0x1103F820")]
	public static string GetButtonDownList()
	{
		return null;
	}

	// Token: 0x06000034 RID: 52 RVA: 0x000023E4 File Offset: 0x000005E4
	[Token(Token = "0x6000034")]
	[Address(RVA = "0x103FBA0", Offset = "0x103EFA0", VA = "0x1103FBA0")]
	public static bool GetButtonMobile(string name)
	{
		return default(bool);
	}

	// Token: 0x06000035 RID: 53 RVA: 0x000023FC File Offset: 0x000005FC
	[Token(Token = "0x6000035")]
	[Address(RVA = "0x103FCD0", Offset = "0x103F0D0", VA = "0x1103FCD0")]
	public static bool GetButtonUpMobile(string name)
	{
		return default(bool);
	}

	// Token: 0x06000036 RID: 54 RVA: 0x00002066 File Offset: 0x00000266
	[Token(Token = "0x6000036")]
	[Address(RVA = "0x10401E0", Offset = "0x103F5E0", VA = "0x110401E0")]
	public static void PressButtonDownMobile(string buttonName)
	{
	}

	// Token: 0x06000037 RID: 55 RVA: 0x00002066 File Offset: 0x00000266
	[Token(Token = "0x6000037")]
	[Address(RVA = "0x1040320", Offset = "0x103F720", VA = "0x11040320")]
	public static void PressButtonMobile(string buttonName)
	{
	}

	// Token: 0x06000038 RID: 56 RVA: 0x00002066 File Offset: 0x00000266
	[Token(Token = "0x6000038")]
	[Address(RVA = "0x1040460", Offset = "0x103F860", VA = "0x11040460")]
	public static void PressButtonUpMobile(string buttonName)
	{
	}

	// Token: 0x06000039 RID: 57 RVA: 0x00002414 File Offset: 0x00000614
	[Token(Token = "0x6000039")]
	[Address(RVA = "0x103F600", Offset = "0x103EA00", VA = "0x1103F600")]
	public static float GetAxisMobile(string axisName)
	{
		return 0f;
	}

	// Token: 0x0600003A RID: 58 RVA: 0x00002066 File Offset: 0x00000266
	[Token(Token = "0x600003A")]
	[Address(RVA = "0x1040670", Offset = "0x103FA70", VA = "0x11040670")]
	public static void SetAxisMobile(string Name, float value)
	{
	}

	// Token: 0x0600003B RID: 59 RVA: 0x00002066 File Offset: 0x00000266
	[Token(Token = "0x600003B")]
	[Address(RVA = "0x10405A0", Offset = "0x103F9A0", VA = "0x110405A0")]
	public static void RegisterAxisMobile(string Name)
	{
	}

	// Token: 0x0600003C RID: 60 RVA: 0x00002066 File Offset: 0x00000266
	[Token(Token = "0x600003C")]
	[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
	public Input()
	{
	}

	// Token: 0x0600003D RID: 61 RVA: 0x00002066 File Offset: 0x00000266
	// Note: this type is marked as 'beforefieldinit'.
	[Token(Token = "0x600003D")]
	[Address(RVA = "0x1040760", Offset = "0x103FB60", VA = "0x11040760")]
	static Input()
	{
	}

	// Token: 0x04000001 RID: 1
	[Token(Token = "0x4000001")]
	private static List<string> ButtonsDown;

	// Token: 0x04000002 RID: 2
	[Token(Token = "0x4000002")]
	private static List<string> ButtonsHold;

	// Token: 0x04000003 RID: 3
	[Token(Token = "0x4000003")]
	private static List<string> ButtonsUp;

	// Token: 0x04000004 RID: 4
	[Token(Token = "0x4000004")]
	private static int lastFrameUpdated;

	// Token: 0x04000005 RID: 5
	[Token(Token = "0x4000005")]
	private static IDictionary<string, float> MobileAxes;
}
