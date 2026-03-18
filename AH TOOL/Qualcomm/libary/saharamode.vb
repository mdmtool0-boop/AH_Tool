Imports System.Runtime.InteropServices

Namespace AH_Tools.Qualcomm.libary
	Public Structure SAHARA_PBL_INFO
		Public serial As String
		Public msm_id As String
		Public oem_id As String 'model_id
		Public model_id As String
		Public pk_hash As String
		Public pbl_sw As String
	End Structure
	Public Enum SAHARA_MODE
		SAHARA_MODE_IMAGE_PENDING = &H0 'IF RESPONDING TO HELLO WITH THIS: SaharaCommandReadData will be returned
		SAHARA_MODE_IMAGE_TX_COMPLETE = &H1
		SAHARA_MODE_MEMDEBUG = &H2
		SAHARA_MODE_COMMAND = &H3 'IF RESPONDING TO HELLO WITH THIS: SaharaCommandReady will be returned
	End Enum
	Public Structure SAHARA_SWITCH_PACKET
		Public header As SAHARA_HEADER
		Public mode As SAHARA_MODE
	End Structure
	Public Structure SAHARA_HEADER
		Public command As SAHARA_CMD
		Public size As Integer
	End Structure
	Public Enum SAHARA_CMD
		SAHARA_CMD_HELLO_REQ = &H1 ' Initialize connection and protocol
		SAHARA_CMD_HELLO_RESP = &H2 ' Acknowledge connection/protocol, mode of operation
		SAHARA_CMD_READ_DATA = &H3 ' Read specified number of bytes from host
		SAHARA_CMD_IMG_END_TRSFR = &H4 ' image transfer end / target transfer failure
		SAHARA_CMD_IMG_DONE_REQ = &H5 ' Acknowledgement: image transfer is complete
		SAHARA_CMD_IMG_DONE_RESP = &H6 ' Target is exiting protocol
		SAHARA_RESET_REQ = &H7 ' Instruct target to perform a reset
		SAHARA_RESET_RSP = &H8
		SAHARA_MEMORY_DEBUG = &H9
		SAHARA_CMD_EXECUTE_REQ = &HD ' Indicate to host: to execute a given client command
		SAHARA_CMD_EXECUTE_RESPONSE = &HE ' Indicate to host: target command execution status
		SAHARA_CMD_EXECUTE_DATA = &HF 'Executed the client cmd
		SAHARA_MEMORY_READ = &HA
		SAHARA_CMD_READY = &HB ' Indicate to host: target ready to receive client commands,
		SAHARA_CMD_SWITCH_MODE = &HC ' Switch to a mode defined in enum SAHARA_MODE
		SAHARA_EXECUTE_REQ = &HD
		SAHARA_EXECUTE_RSP = &HE
		SAHARA_EXECUTE_DATA = &HF
		SAHARA_64BIT_MEMORY_DEBUG = &H10
		SAHARA_64BIT_MEMORY_READ = &H11
		SAHARA_64BIT_MEMORY_READ_DATA = &H12
	End Enum
	<StructLayout(LayoutKind.Sequential, Pack:=1)>
	Public Structure sahara_packet
		Public Command As UInteger
		Public Length As UInteger
	End Structure
	<StructLayout(LayoutKind.Sequential, Pack:=1)>
	Public Structure sahara_switch_Mode_packet
		Public Command As UInteger
		Public Length As UInteger
		Public Mode As UInteger
	End Structure
	<StructLayout(LayoutKind.Sequential, Pack:=1)>
	Public Structure sahara_hello_packet
		Public Command As UInteger
		Public Length As UInteger
		Public Version As UInteger
		Public Version_min As UInteger
		Public Max_Command_Length As UInteger
		Public Mode As UInteger
		<MarshalAs(UnmanagedType.ByValArray, SizeConst:=6)>
		Public Reserved() As UInteger
	End Structure
	<StructLayout(LayoutKind.Sequential, Pack:=1)>
	Public Structure sahara_hello_response
		Public Command As UInteger
		Public Length As UInteger
		Public Version As UInteger
		Public Version_min As UInteger
		Public Status_Conflict As UInteger
		Public Mode As UInteger
		<MarshalAs(UnmanagedType.ByValArray, SizeConst:=6)>
		Public Reserved() As UInteger
	End Structure
	<StructLayout(LayoutKind.Sequential, Pack:=1)>
	Public Structure sahara_readdata_packet
		Public Command As UInteger
		Public Length As UInteger
		Public Image_id As UInteger
		Public Offset As UInteger
		Public SLength As UInteger
	End Structure
	<StructLayout(LayoutKind.Sequential, Pack:=1)>
	Public Structure sahara_64b_readdata_packet
		Public Command As UInteger
		Public Length As UInteger
		Public Image_id As ULong
		Public Offset As ULong
		Public SLength As ULong
	End Structure
	<StructLayout(LayoutKind.Sequential, Pack:=1)>
	Public Structure sahara_end_transfer_packet
		Public Command As UInteger
		Public Length As UInteger
		Public Image_id As UInteger
		Public Status_Conflict As UInteger
	End Structure
	<StructLayout(LayoutKind.Sequential, Pack:=1)>
	Public Structure sahara_done_response
		Public Command As UInteger
		Public Length As UInteger
		Public Status_Conflict As UInteger
	End Structure
End Namespace
