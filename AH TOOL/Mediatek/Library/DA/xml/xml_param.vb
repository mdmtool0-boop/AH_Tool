Namespace AH_Tools.Mediatek.library.DA.xml
	Public Class Constants
		Public Const maxNodeValueLength As Integer = 256
		Public Const maxAddressLength As Integer = 9
		Public Const maxXmlDataLength As Integer = &H200000
	End Class

	Public Enum DataType
		DT_PROTOCOL_FLOW = 1
		DT_MESSAGE = 2
	End Enum

	Public Class ChecksumAlgorithm
		Public Const NONE As String = "NONE"
		Public Const USB As String = "USB"
		Public Const STORAGE As String = "STORAGE"
		Public Const USB_STORAGE As String = "USB-STORAGE"
	End Class

	Public Class LogLevel
		Public Const TRACE As String = "TRACE"
		Public Const DEBUG As String = "DEBUG"
		Public Const INFO As String = "INFO"
		Public Const WARN As String = "WARN"
		Public Const [ERROR] As String = "ERROR"
	End Class

	Public Class LogChannel
		Public Const USB As String = "USB"
		Public Const UART As String = "UART"
	End Class

	Public Class BatterySetting
		Public Const YES As String = "YES"
		Public Const NO As String = "NO"
		Public Const AUTO_DETECT As String = "AUTO-DETECT"
	End Class

	Public Class FtSystemOSE
		Public Const OS_WIN As String = "WINDOWS"
		Public Const OS_LINUX As String = "LINUX"
	End Class
	Public Module Cmd
		Public Const MAGIC As UInteger = &HFEEEEEEFUI
		Public Const SYNC_SIGNAL As Integer = &H434E5953
		Public Const UNKNOWN As Integer = &H10000
		Public Const DOWNLOAD As Integer = &H10001
		Public Const UPLOAD As Integer = &H10002
		Public Const FORMAT As Integer = &H10003
		Public Const WRITE_DATA As Integer = &H10004
		Public Const READ_DATA As Integer = &H10005
		Public Const FORMAT_PARTITION As Integer = &H10006
		Public Const SHUTDOWN As Integer = &H10007
		Public Const BOOT_TO As Integer = &H10008
		Public Const DEVICE_CTRL As Integer = &H10009
		Public Const INIT_EXT_RAM As Integer = &H1000A
		Public Const SWITCH_USB_SPEED As Integer = &H1000B
		Public Const READ_OTP_ZONE As Integer = &H1000C
		Public Const WRITE_OTP_ZONE As Integer = &H1000D
		Public Const WRITE_EFUSE As Integer = &H1000E
		Public Const READ_EFUSE As Integer = &H1000F
		Public Const NAND_BMT_REMARK As Integer = &H10010
		Public Const SETUP_ENVIRONMENT As Integer = &H10100
		Public Const SETUP_HW_INIT_PARAMS As Integer = &H10101
		Public Const SET_BMT_PERCENTAGE As Integer = &H20001
		Public Const SET_BATTERY_OPT As Integer = &H20002
		Public Const SET_CHECKSUM_LEVEL As Integer = &H20003
		Public Const SET_RESET_KEY As Integer = &H20004
		Public Const SET_HOST_INFO As Integer = &H20005
		Public Const SET_META_BOOT_MODE As Integer = &H20006
		Public Const SET_EMMC_HWRESET_PIN As Integer = &H20007
		Public Const SET_GENERATE_GPX As Integer = &H20008
		Public Const SET_REGISTER_VALUE As Integer = &H20009
		Public Const SET_EXTERNAL_SIG As Integer = &H2000A
		Public Const SET_REMOTE_SEC_POLICY As Integer = &H2000B
		Public Const SET_ALL_IN_ONE_SIG As Integer = &H2000C
		Public Const SET_RSC_INFO As Integer = &H2000D
		Public Const SET_UPDATE_FW As Integer = &H20010
		Public Const SET_UFS_CONFIG As Integer = &H20011
		Public Const GET_EMMC_INFO As Integer = &H40001
		Public Const GET_NAND_INFO As Integer = &H40002
		Public Const GET_NOR_INFO As Integer = &H40003
		Public Const GET_UFS_INFO As Integer = &H40004
		Public Const GET_DA_VERSION As Integer = &H40005
		Public Const GET_EXPIRE_DATA As Integer = &H40006
		Public Const GET_PACKET_LENGTH As Integer = &H40007
		Public Const GET_RANDOM_ID As Integer = &H40008
		Public Const GET_PARTITION_TBL_CATA As Integer = &H40009
		Public Const GET_CONNECTION_AGENT As Integer = &H4000A
		Public Const GET_USB_SPEED As Integer = &H4000B
		Public Const GET_RAM_INFO As Integer = &H4000C
		Public Const GET_CHIP_ID As Integer = &H4000D
		Public Const GET_OTP_LOCK_STATUS As Integer = &H4000E
		Public Const GET_BATTERY_VOLTAGE As Integer = &H4000F
		Public Const GET_RPMB_STATUS As Integer = &H40010
		Public Const GET_EXPIRE_DATE As Integer = &H40011
		Public Const GET_DRAM_TYPE As Integer = &H40012
		Public Const GET_DEV_FW_INFO As Integer = &H40013
		Public Const GET_HRID As Integer = &H40014
		Public Const GET_ERROR_DETAIL As Integer = &H40015
		Public Const SLA_ENABLED_STATUS As Integer = &H40016
		Public Const START_DL_INFO As Integer = &H80001
		Public Const END_DL_INFO As Integer = &H80002
		Public Const ACT_LOCK_OTP_ZONE As Integer = &H80003
		Public Const DISABLE_EMMC_HWRESET_PIN As Integer = &H80004
		Public Const CC_OPTIONAL_DOWNLOAD_ACT As Integer = &H800005
		Public Const DA_STOR_LIFE_CYCLE_CHECK As Integer = &H80007
		Public Const UNKNOWN_CTRL_CODE As Integer = &HE0000
		Public Const CTRL_STORAGE_TEST As Integer = &HE0001
		Public Const CTRL_RAM_TEST As Integer = &HE0002
		Public Const DEVICE_CTRL_READ_REGISTER As Integer = &HE0003
		Public Const REBOOT As Integer = &HE8D2001
		Public Const META As Integer = &H4154454D
	End Module
End Namespace
