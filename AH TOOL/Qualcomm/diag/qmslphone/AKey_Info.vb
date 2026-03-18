Imports System
Imports System.Collections.Generic
Imports System.Runtime.InteropServices
Imports System.Runtime.Serialization

Namespace AH_Tools.Qmslphone
    Public Structure AKey_Info
        Public akeyHex As String
        Public akeyDecimal As String
        Public akeyChecksum As String
    End Structure
    Public Class AsyncMessage
        Public msgID As UShort
        Public message As Byte()

        Public Sub New(messageID As UShort, msg As Byte())
            msgID = messageID
            message = New Byte(msg.Length - 1) {}
            For i = 0 To msg.Length - 1
                message(i) = msg(i)
            Next
        End Sub

        Public Function getShort(stIndex As Integer) As Short
            Return (message(stIndex + 1) << 8) + message(stIndex)
        End Function

        Public Function getWord(stIndex As Integer) As UShort
            Return (message(stIndex + 1) << 8) + message(stIndex)
        End Function

        Public Function method_0(stIndex As Integer) As UInteger
            Dim num = 0UI
            For num2 = stIndex + 3 To stIndex Step -1
                num <<= 8
                num += message(num2)
            Next
            Return num
        End Function

        Public Function method_1(stIndex As Integer) As ULong
            Dim num = 0UL
            For num2 = stIndex + 7 To stIndex Step -1
                num <<= 8
                num += message(num2)
            Next
            Return num
        End Function

        Public Overrides Function ToString() As String
            Dim text = ""
            Dim array = message
            For Each b In array
                text += $"{b:x2} "
            Next
            Return text
        End Function
    End Class
    Public Class AsyncMsgQueue
        Private RegisteredMsgIDs As List(Of UShort)
        Private AsyncMsgQueues As List(Of Queue(Of AsyncMessage))
        Private maxQueueSize As List(Of Integer)

        Public Sub New()
            RegisteredMsgIDs = New List(Of UShort)()
            AsyncMsgQueues = New List(Of Queue(Of AsyncMessage))()
            maxQueueSize = New List(Of Integer)()
        End Sub

        Public Sub stopAllQueues()
            RegisteredMsgIDs.Clear()
            AsyncMsgQueues.Clear()
            maxQueueSize.Clear()
        End Sub

        Public Sub RemoveQueue(msgID As UShort)
            Dim msgIDIndex = getMsgIDIndex(msgID)
            If msgIDIndex >= 0 Then
                RegisteredMsgIDs.RemoveAt(msgIDIndex)
                AsyncMsgQueues.RemoveAt(msgIDIndex)
                maxQueueSize.RemoveAt(msgIDIndex)
            End If
        End Sub

        Public Function isMsgIDRegistered(messageID As UShort) As Boolean
            If getMsgIDIndex(messageID) >= 0 Then
                Return True
            End If
            Return False
        End Function

        Protected Function getMsgIDIndex(messageID As UShort) As Integer
            Dim num = 0
            For Each registeredMsgID In RegisteredMsgIDs
                If registeredMsgID <> messageID Then
                    num += 1
                    Continue For
                End If
                Return num
            Next
            Return -1
        End Function

        Public Function registerAsyncMsgID(messageID As UShort, maxSize As Integer) As Boolean
            If Not isMsgIDRegistered(messageID) Then
                RegisteredMsgIDs.Add(messageID)
                AsyncMsgQueues.Add(New Queue(Of AsyncMessage)(maxSize))
                maxQueueSize.Add(maxSize)
                Return True
            End If
            flushLogQueue(messageID)
            Return False
        End Function

        Public Function getAsyncMessage(msgCode As UShort) As AsyncMessage
            Dim asyncMsgQueue = getAsyncMsgQueue(msgCode)
            If asyncMsgQueue IsNot Nothing AndAlso asyncMsgQueue.Count > 0 Then
                Return asyncMsgQueue.Dequeue()
            End If
            Return Nothing
        End Function

        Public Sub flushLogQueue(msgCode As UShort)
            getAsyncMsgQueue(msgCode)?.Clear()
        End Sub

        Public Function getMessageCount() As Integer
            Return AsyncMsgQueues.Count
        End Function

        Public Function getMessageCount(logCode As UShort) As Integer
            Dim asyncMsgQueue = getAsyncMsgQueue(logCode)
            Return asyncMsgQueue.Count
        End Function

        Public Sub queueAsyncMessage(msg As AsyncMessage)
            Try
                Dim msgIDIndex = getMsgIDIndex(msg.msgID)
                If msgIDIndex >= 0 Then
                    Dim queue = AsyncMsgQueues(msgIDIndex)
                    If queue.Count < maxQueueSize(msgIDIndex) Then
                        queue.Enqueue(msg)
                    End If
                End If
            Catch __unusedException1__ As Exception
            End Try
        End Sub

        Private Function getAsyncMsgQueue(msgCode As UShort) As Queue(Of AsyncMessage)
            Try
                Dim msgIDIndex = getMsgIDIndex(msgCode)
                If msgIDIndex >= 0 Then
                    Return AsyncMsgQueues(msgIDIndex)
                End If
            Catch __unusedException1__ As Exception
            End Try
            Return Nothing
        End Function
    End Class
    Public Enum BCValue_UInt64_BitMask
        GSM_850 = 524288
        EGSM_900 = 256
        PGSM_900 = 512
        DCS_1800 = 128
        PCS_1900 = 2097152
    End Enum
    Public Enum CDMA_Bands
        CDMA_BC0 = 5
        CDMA_BC1 = 6
        CDMA_BC3 = 14
        CDMA_BC4 = 8
        CDMA_BC6 = 19
        CDMA_BC15 = 32
    End Enum
    Public Enum CGPS_GEN8_GNSS_ENGINE_Revisions
        CGPS_GEN8_GNSS_ENGINE_REVISION_UNKNOWN = 0
        CGPS_GEN8_GNSS_ENGINE_REVISION_GEN8 = 50
        CGPS_GEN8_GNSS_ENGINE_REVISION_GEN8A = 51
        CGPS_GEN8_GNSS_ENGINE_REVISION_GEN8A_SpecAn = 52
        CGPS_GEN8_GNSS_ENGINE_REVISION_GEN8B = 53
        CGPS_GEN8_GNSS_ENGINE_REVISION_GEN8B_BDS = 54
        CGPS_GEN8_GNSS_ENGINE_REVISION_GEN8C = 55
        CGPS_GEN8_GNSS_ENGINE_REVISION_GEN8C_GAL = 56
        CGPS_GEN8_GNSS_ENGINE_REVISION_GEN9 = 90
        UNKNOWN_REVISION = 9999
    End Enum
    Public Enum CGPS_GEN8_HwConfig_RF_LINEARITY
        CGPS_GEN8_HW_CONFIG_RF_LINEARITY_IGNORE_FIELD
        CGPS_GEN8_HW_CONFIG_RF_LINEARITY_LOW
        CGPS_GEN8_HW_CONFIG_RF_LINEARITY_HIGH
        CGPS_GEN8_HW_CONFIG_RF_LINEARITY_AUTO
    End Enum
    Public Enum CGPS_GEN8_HwConfig_RF_MODE
        CGPS_GEN8_HW_CONFIG_RF_MODE_IGNORE_FIELD
        CGPS_GEN8_HW_CONFIG_RF_MODE_PRI_NB_RXD_ALWAYS_OFF
        CGPS_GEN8_HW_CONFIG_RF_MODE_PRI_WB_RXD_ALWAYS_OFF
        CGPS_GEN8_HW_CONFIG_RF_MODE_PRI_WB_RXD_ON
        CGPS_GEN8_HW_CONFIG_RF_MODE_BP4_GLO_TEST
        CGPS_GEN8_HW_CONFIG_RF_MODE_BP2_BDS_TEST
    End Enum
    Public Structure CGPS_Gen8_HwConfig_Struct_type
        Public u_RfMode As Byte
        Public u_RfLinearity As Byte
        Public u_RfRxdOnTimeSec As Byte
        Public u_RfRxdOffTimeSec As Byte
        Public q_Reserved As Byte
    End Structure
    Public Enum cmd_code
        _DIAG_VERNO_F = 0
        _DIAG_ESN_F = 1
        _DIAG_MEMORY_PEEK_BYTE_F = 2
        _DIAG_MEMORY_PEEK_WORD_F = 3
        _DIAG_MEMORY_PEEK_DWORD_F = 4
        _DIAG_MEMORY_POKE_BYTE_F = 5
        _DIAG_MEMORY_POKE_WORD_F = 6
        _DIAG_MEMORY_POKE_DWORD_F = 7
        _DIAG_STATUS_REQUEST_F = 12
        _DIAG_STATUS_F = 14
        _DIAG_LOG_F = 16
        _DIAG_BAD_CMD_F = 19
        _DIAG_BAD_PARM_F = 20
        _DIAG_BAD_LEN_F = 21
        _DIAG_BAD_MODE_F = 24
        DIAG_BAD_MODE_F = 24
        _DIAG_MSG_F = 31
        _DIAG_HS_KEY_F = 32
        _DIAG_NV_READ_F = 38
        _DIAG_NV_WRITE_F = 39
        _DIAG_CONTROL_F = 41
        _DIAG_ERR_READ_F = 42
        _DIAG_ERR_CLEAR_F = 43
        _DIAG_GET_DIPSW_F = 47
        _DIAG_SET_DIPSW_F = 48
        _DIAG_VOC_PCM_LB_F = 49
        _DIAG_VOC_PKT_LB_F = 50
        _DIAG_DLOAD_F = 58
        _DIAG_SPC_F = 65
        _DIAG_SERIAL_MODE_CHANGE = 68
        _DIAG_EXT_LOGMASK_F = 93
        _DIAG_EVENT_REPORT_F = 96
        _DIAG_SUBSYS_CMD_F = 75
        _DIAG_NV_WRITE_ONLINE_F = 76
        _DIAG_GPS_CMD_F = 108
        _DIAG_LOG_CONFIG_F = 115
        _DIAG_EXT_MSG_F = 121
        _DIAG_PROTOCOL_LOOPBACK_F = 123
        _DIAG_EXT_BUILD_ID_F = 124
        _DIAG_EXT_MSG_CONFIG_F = 125
        _DIAG_SECURITY_FREEZE_F = 255
        _DIAG_MAX_F = 126
        _DIAG_SUBSYS_CMD_VER_2_F = 128
        _DIAG_EVENT_MASK_GET_F = 129
        _DIAG_EVENT_MASK_SET_F = 130
    End Enum
    Public Structure ESN_Info
        Public esnHex As String

        Public esnDecimal As String
    End Structure
    Public Class EventMessage
        Inherits AsyncMessage
        Public Sub New(eventID As UShort, msg As Byte())
            MyBase.New(eventID And &HFFFUI, msg)
        End Sub
    End Class
    Public Class F3Message
        Inherits AsyncMessage
        Private Const SSMASKOFS As Integer = 16
        Private Const NUMARGSOFS As Integer = 2
        Private Const ARGSOFS As Integer = 20
        Public ssMask As UShort
        Public formatStr As String
        Public fileNameStr As String
        Public args As List(Of Integer) = New List(Of Integer)()

        Public Sub New(id As UShort, msg As Byte())
            MyBase.New(id, msg)
            msgID = id
            Dim num As Integer = message(2)
            Dim num2 = 20 + 4 * num
            ssMask = getWord(16)
            For i = 0 To num - 1
                Dim item As Integer = message(20 + i * 4 + 3) << 24 Or message(20 + i * 4 + 2) << 16 Or message(20 + i * 4 + 1) << 8 Or message(20 + i * 4)
                args.Add(item)
            Next
            Dim num3 = 0
            formatStr = ""
            For j = num2 To message.Length - 1
                If message(j) <> 0 Then
                    formatStr += Microsoft.VisualBasic.ChrW(message(j))
                    Continue For
                End If
                num3 = j + 1
                Exit For
            Next
            fileNameStr = ""
            Dim k = num3

            While k < message.Length AndAlso message(k) <> 0
                fileNameStr += Microsoft.VisualBasic.ChrW(message(k))
                k += 1
            End While
        End Sub
    End Class
    <StructLayout(LayoutKind.Sequential, Pack:=1)>
    Public Structure FTM_GET_RFFE_DEVICE_IDS_Response
        Public status As UShort
        Public num_device_instances As UShort
        Public device_info_ids As FTM_RFFE_Info_Type()
    End Structure
    <StructLayout(LayoutKind.Sequential, Pack:=1)>
    Public Structure FTM_GET_RFFE_DEVICE_INFO_Request
        Public rf_mode As Byte
        Public rfm_device As Byte
        Public rffe_device_type As Byte
    End Structure
    <StructLayout(LayoutKind.Sequential, Pack:=1)>
    Public Structure FTM_GET_RFFE_DEVICE_INFO_Response
        Public cmd As Byte
        Public subsys As Byte
        Public mode As UShort
        Public ftm_cmd As UShort
        Public status As UShort
        Public mfg_id0 As UShort
        Public mfg_id1 As UShort
        Public mfg_id2 As UShort
        Public mfg_id3 As UShort
        Public mfg_id4 As UShort
        Public prd_id0 As UShort
        Public prd_id1 As UShort
        Public prd_id2 As UShort
        Public prd_id3 As UShort
        Public prd_id4 As UShort
        Public rev_id0 As UShort
        Public rev_id1 As UShort
        Public rev_id2 As UShort
        Public rev_id3 As UShort
        Public rev_id4 As UShort
    End Structure
    Public Enum FTM_Mode_Id_Enum
        FTM_MODE_ID_CDMA_1X = 0
        FTM_MODE_ID_WCDMA = 1
        FTM_MODE_ID_GSM = 2
        FTM_MODE_ID_CDMA_1X_RX1 = 3
        FTM_MODE_ID_BLUETOOTH = 4
        FTM_MODE_ID_CDMA_1X_CALL = 7
        FTM_MODE_ID_HDR_C = 8
        FTM_MODE_ID_LOGGING = 9
        FTM_MODE_ID_AGPS = 10
        FTM_MODE_ID_PMIC = 11
        FTM_MODE_GSM_BER = 13
        FTM_MODE_ID_AUDIO = 14
        FTM_MODE_ID_CAMERA = 15
        FTM_MODE_WCDMA_BER = 16
        FTM_MODE_ID_GSM_EXTENDED_C = 17
        FTM_MODE_CDMA_API_V2 = 18
        FTM_MODE_ID_MF_C = 19
        FTM_MODE_RF_COMMON = 20
        FTM_MODE_WCDMA_RX1 = 21
        FTM_MODE_WLAN = 22
        FTM_MODE_QFUSE = 24
        FTM_MODE_ID_MF_NS = 26
        FTM_MODE_ID_LTE = 29
        FTM_MODE_ID_CDMA_1X_C2 = 32
        FTM_MODE_IRAT = 33
        FTM_MODE_LTE_RX1 = 35
        FTM_MODE_ID_1X_C3_C = 40
        FTM_MODE_ID_TDSCDMA = 42
        FTM_MODE_ID_TDSCDMA_RX1 = 43
        FTM_MODE_ID_1X_C4_C = 45
        FTM_MODE_ID_LTE_C3 = 47
        FTM_MODE_ID_LTE_C4 = 48
        FTM_MODE_ID_GSM_C2 = 49
        FTM_MODE_WCDMA_RX3_C = 56
        FTM_MODE_WCDMA_RX4_C = 57
        FTM_MODE_ID_LTE_C5 = 65
        FTM_MODE_ID_LTE_C6 = 66
        FTM_MODE_WCDMA_RX5_C = 68
        FTM_MODE_WCDMA_RX6_C = 69
        FTM_MODE_WCDMA_RX7_C = 70
        FTM_MODE_WCDMA_RX8_C = 71
        FTM_TDSCDMA_C2_C = 99
        FTM_TDSCDMA_C3_C = 100
        FTM_MODE_ID_1X_C5_C = 118
        FTM_MODE_ID_GSM_C4 = 101
        FTM_MODE_ID_PRODUCTION = 32768
        FTM_MODE_ID_LTM = 32769
    End Enum
    Public Structure FTM_RF_Debug_Property_Date_Type
        Public type As UInteger
        Public value As Long
    End Structure
    Public Structure FTM_RF_Debug_Property_Struct
        Public num_properties As UInteger
        Public properties As FTM_RF_Debug_Property_Date_Type()
    End Structure
    Public Enum FTM_RF_Mode_Enum
        PHONE_MODE_FM = 1
        PHONE_MODE_SLEEP = 2
        PHONE_MODE_GPS = 3
        PHONE_MODE_GPS_SINAD = 4
        PHONE_MODE_CDMA_800 = 5
        PHONE_MODE_CDMA_1900 = 6
        PHONE_MODE_CDMA_1800 = 8
        PHONE_MODE_J_CDMA = 14
        PHONE_MODE_CDMA_450 = 17
        PHONE_MODE_CDMA_IMT = 19
        PHONE_MODE_CDMA_1900_EXT = 26
        PHONE_MODE_CDMA_450_EXT = 27
        PHONE_MODE_CDMA_800_SEC = 33
        PHONE_MODE_WCDMA_IMT = 9
        PHONE_MODE_GSM_900 = 10
        PHONE_MODE_GSM_1800 = 11
        PHONE_MODE_GSM_1900 = 12
        PHONE_MODE_BLUETOOTH = 13
        PHONE_MODE_WCDMA_1900A = 15
        PHONE_MODE_WCDMA_1900B = 16
        PHONE_MODE_GSM_850 = 18
        PHONE_MODE_WCDMA_800 = 22
        PHONE_MODE_WCDMA_800A = 23
        PHONE_MODE_WCDMA_1800 = 25
        PHONE_MODE_WCDMA_BC4 = 28
        PHONE_MODE_WCDMA_BC8 = 29
        PHONE_MODE_MF_700 = 30
        PHONE_MODE_WCDMA_BC9 = 31
        PHONE_MODE_CDMA_BC15 = 32
        PHONE_MODE_LTE_B1 = 34
        PHONE_MODE_LTE_B7 = 35
        PHONE_MODE_LTE_B4 = 42
        PHONE_MODE_LTE_B11 = 41
        PHONE_MODE_LTE_B13 = 36
        PHONE_MODE_LTE_B17 = 37
        PHONE_MODE_LTE_B38 = 38
        PHONE_MODE_LTE_B40 = 39
        PHONE_MODE_WCDMA_1500 = 40
        PHONE_MODE_LTE_B2 = 43
        PHONE_MODE_LTE_B3 = 44
        PHONE_MODE_LTE_B5 = 45
        PHONE_MODE_LTE_B6 = 46
        PHONE_MODE_LTE_B8 = 47
        PHONE_MODE_LTE_B9 = 48
        PHONE_MODE_LTE_B10 = 49
        PHONE_MODE_LTE_B12 = 50
        PHONE_MODE_LTE_B14 = 51
        PHONE_MODE_LTE_B15 = 52
        PHONE_MODE_LTE_B16 = 53
        PHONE_MODE_LTE_B18 = 54
        PHONE_MODE_LTE_B19 = 55
        PHONE_MODE_LTE_B20 = 56
        PHONE_MODE_LTE_B21 = 57
        PHONE_MODE_LTE_B22 = 58
        PHONE_MODE_LTE_B23 = 59
        PHONE_MODE_LTE_B24 = 60
        PHONE_MODE_LTE_B25 = 61
        PHONE_MODE_LTE_B26 = 62
        PHONE_MODE_LTE_B27 = 63
        PHONE_MODE_LTE_B28 = 64
        PHONE_MODE_LTE_B29 = 65
        PHONE_MODE_LTE_B30 = 66
        PHONE_MODE_LTE_B31 = 67
        PHONE_MODE_LTE_B32 = 68
        PHONE_MODE_LTE_B33 = 69
        PHONE_MODE_LTE_B34 = 70
        PHONE_MODE_LTE_B35 = 71
        PHONE_MODE_LTE_B36 = 72
        PHONE_MODE_LTE_B37 = 73
        PHONE_MODE_LTE_B39 = 74
        PHONE_MODE_WCDMA_BC19 = 75
        PHONE_MODE_LTE_B41 = 76
        PHONE_MODE_LTE_B42 = 77
        PHONE_MODE_LTE_B39_B = 78
        PHONE_MODE_LTE_B45 = 79
        PHONE_MODE_LTE_B250 = 94
        PHONE_MODE_LTE_B252 = 80
        PHONE_MODE_LTE_B255 = 82
        PHONE_MODE_LTE_B66 = 83
        PHONE_MODE_LTE_B43 = 88
        PHONE_MODE_LTE_B46 = 89
        PHONE_MODE_LTE_B47 = 95
        PHONE_MODE_LTE_B48 = 96
        PHONE_MODE_LTE_B71 = 97
        PHONE_MODE_LTE_B72 = 123
        PHONE_MODE_LTE_B73 = 124
        PHONE_MODE_LTE_B85 = 125
        PHONE_MODE_TDSCDMA_B34 = 90
        PHONE_MODE_TDSCDMA_B39 = 91
        PHONE_MODE_TDSCDMA_B40 = 92
        PHONE_MODE_MAX = 255
    End Enum
    <StructLayout(LayoutKind.Sequential, Pack:=1)>
    Public Structure FTM_RFFE_Info_Type
        Public mfg_id As UShort
        Public prd_id As UShort
        Public prd_rev As UShort
    End Structure
    Public Enum FTM_SecondaryChainMode
        FTM_Secondary_Rx_Disabled
        FTM_Secondary_Rx_Diversity
        FTM_Secondary_Rx_OFS
    End Enum
    Public Enum GEnum0
        NW
        NS
        SP
        CP
        SM
        NWU
        NSU
        SPU
        CPU
        SMU
    End Enum
    <StructLayout(LayoutKind.Explicit)>
    Public Structure GNSS_WB_FFT_Stats_v2
        <FieldOffset(0)>
        Public iVersion As Byte
        <FieldOffset(1)>
        Public uint_0 As UInteger
        <FieldOffset(5)>
        Public iGPSFreq As Integer
        <FieldOffset(9)>
        Public uint_1 As UInteger
        <FieldOffset(13)>
        Public iGLOFreq As Integer
        <FieldOffset(17)>
        Public uint_2 As UInteger
        <FieldOffset(21)>
        Public iBDSFreq As Integer
        <FieldOffset(25)>
        Public uint_3 As UInteger
        <FieldOffset(29)>
        Public iGALFreq As Integer
        <FieldOffset(33)>
        Public iGNSSConfigMask As Byte
        <FieldOffset(34)>
        Public int_0 As Integer
        <FieldOffset(38)>
        Public int_1 As Integer
        <FieldOffset(42)>
        Public iADCAmpI As Integer
        <FieldOffset(46)>
        Public iADCAmpQ As Integer
    End Structure
    Public Enum GPS_CFG_ENUM_MASK
        GPS = 1
        GLO = 2
        BDS = &H10
        GAL = &H20
    End Enum
    Public Enum GPS_Collect_Mode
        GPS_Primary_Rx = 1
        GLONASS_Primary_Rx = 3
        GPS_High_Bandwidth_Rx = 4
        BDS = 17
        GAL = 18
        UNKNOWN = 9999
    End Enum
    Public Enum GSDI_DIAG_EventId
        EVENT_GSDI_ACTIVATE_FEATURE_IND = 1037
        EVENT_GSDI_DEACTIVATE_FEATURE_IND
        EVENT_GSDI_GET_FEATURE_IND
        EVENT_GSDI_SET_FEATURE_DATA
        EVENT_GSDI_UNBLOCK_FEATURE_IND
        EVENT_GSDI_GET_CONTROL_KEY
    End Enum
    Public Enum GSM_Bands
        GSM_Band_Cell_850 = 18
        GSM_Band_PCS_1900 = 12
        GSM_Band_EGSM_900 = 10
        GSM_Band_DCS_1800 = 11
    End Enum
    Public Enum GSM_ModulationScheme
        MCS1
        MCS2
        MCS3
        MCS4
        MCS5
        MCS6
        MCS7
        MCS8
        MCS9
    End Enum
    Public Structure Imei_Info
        Public imei As String
        Public tac As String
        Public fac As String
        Public snr As String
        Public svn As String
        Public luhnCode As String
    End Structure
    Public Enum IsInfiniteDuration
        Count_bursts
        Infinate
    End Enum
    Public Enum LibraryModeEnum
        QPhoneMS
        QPST
        QUTS
    End Enum
    Public Enum LogCodes
        CGPS_MEASUREMENT_REPORT_LOG = 4977
        CGPS_RF_STATUS_REPORT_LOG = 4978
        CGPS_IQ_DATA_LOG = 5002
        CGPS_PRESCRIBED_DWELL_STATUS_LOG = 4980
        GPS_DEMOD_SOFT_DECISIONS_LOG = 4691
        AAGPS_TYPE3_MEASUREMENT_REPORT_LOG = 28703
    End Enum
    Public Enum MessageType
        QLIB_EXCEPTION_MESSAGE
        QLIB_PRE_CALL_MESSAGE
        QLIB_POST_CALL_MESSAGE
    End Enum
    Public Structure logRecordHeader
        Public msgType As UShort
        Public length As UShort
        Public length2 As UShort
        Public log_code As UShort
        Public timestamp As Byte()
        Public data As Byte()
    End Structure
    Public Enum LTELogCodes
        LTE_AGC_LOG = 45329
        LTE_ANT_CORRELATION_RESULTS = 45344
    End Enum
    <UnmanagedFunctionPointer(CallingConvention.StdCall)>
    Friend Delegate Function SWDownloadEMMCLogHandlerCallBack(msgPtr As IntPtr, MsgSize As Integer) As Boolean

    Public Structure Meid_Info
        Public meidHex As String
        Public meidDecimal As String
        Public RR As String
        Public MAC As String
        Public SNR As String
        Public pEsn As String
    End Structure

    Public Enum mf_hw_config
        Narrow_Band_ICOff_MultiFreq = 0
        Narrow_Band_ICOff = 2
        Narrow_Band_ICOn_MultiFreq = 8
        Narrow_Band_ICOn = 10
        Narrow_Band_ICOn_Adaptive_MultiFreq = 12
        Narrow_Band_ICOn_Adaptive = 14
        Wide_Band_ICOff_MultiFreq = 16
        Wide_Band_ICOff = 18
        Wide_Band_ICOn_MultiFreq = 24
        Wide_Band_ICOn = 26
        Wide_Band_ICOn_Adaptive_MultiFreq = 28
        Wide_Band_ICOn_Adaptive = 30
        L_Band_ICOff_MultiFreq = 32
        L_Band_ICOff = 34
        L_Band_ICOn_MultiFreq = 40
        L_Band_ICOn = 42
        L_Band_ICOn_Adaptive_MultiFreq = 44
        L_Band_ICOn_Adaptive = 46
    End Enum
    Public Class Mobile_CNo_Config
        Public iCollect_Mode As UShort
        Public iCapture_Size As UShort
        Public iNumber_FFT_Integrations As UShort
        Public GL0_FrequencyID As Integer
        Public GL0_HW_Channel As Integer
        Public bCollectAllConstellations As Boolean
        Public Exit_Sarf_On_Completion As Boolean
    End Class
    Public Class Mobile_CNo_Result
        Public bool_0 As Boolean
        Public bool_1 As Boolean
        Public bool_2 As Boolean
        Public bool_3 As Boolean
        Public dMobile_reported_GPS_CNo_dB As Double
        Public dMobile_reported_GPS_Frequency_kHz As Double
        Public dMobile_reported_GLO_CNo_dB As Double
        Public dMobile_reported_GLO_Frequency_kHz As Double
        Public dMobile_reported_BDS_CNo_dB As Double
        Public dMobile_reported_BDS_Frequency_kHz As Double
        Public dMobile_reported_GAL_CNo_dB As Double
        Public dMobile_reported_GAL_Frequency_kHz As Double
        Public dMobile_reported_ADC_Mean_I_mv As Double
        Public dMobile_reported_ADC_Mean_q_mv As Double
        Public dMobile_reported_ADC_Amp_I_mv As Double
        Public dMobile_reported_ADC_Amp_q_mv As Double
    End Class
    Public Enum mode_enum_type
        MODE_OFFLINE_A_F
        MODE_OFFLINE_D_F
        MODE_RESET_F
        MODE_FTM_F
        MODE_ONLINE_F
        MODE_LPM_F
        MODE_POWER_OFF_F
        MODE_MAX_F
    End Enum
    Public Enum Modulation_Data_Source
        FTM_GSM_TX_DATA_SOURCE_PSDRND
        FTM_GSM_TX_DATA_SOURCE_TONE
        FTM_GSM_TX_DATA_SOURCE_BUFFER
        FTM_GSM_TX_DATA_SOURCE_TWOTONE
    End Enum
    Public Class NAI_Info
        Public name As String
        Public active As Boolean
        Public enabled As Boolean
        Public usePrefix As Boolean
        Public length As Integer
        Public nai_domain_prefix As String
        Public nai_domain As String
        Public nai_tethered_domain As String
        Public nai_tethered_domain_prefix As String
        Public useTetheredPrefix As Boolean
        Public mn_ha_spi_enable As Boolean
        Public mn_ha_spi As Integer
        Public mn_aaa_spi_enable As Boolean
        Public mn_aaa_spi As Integer
        Public rev_tunnel_enable As Boolean
        Public home_addr As String
        Public primary_ha_addr As String
        Public secondary_ha_addr As String
    End Class
    Public Enum nv_items_enum_type
        NV_ESN_I = 0
        NV_ESN_CHKSUM_I = 1
        NV_VERNO_MAJ_I = 2
        NV_VERNO_MIN_I = 3
        NV_SCM_I = 4
        NV_SLOT_CYCLE_INDEX_I = 5
        NV_MOB_CAI_REV_I = 6
        NV_MOB_FIRM_REV_I = 7
        NV_MOB_MODEL_I = 8
        NV_CONFIG_CHKSUM_I = 9
        NV_PREF_MODE_I = 10
        NV_CDMA_PREF_SERV_I = 11
        NV_ANALOG_PREF_SERV_I = 12
        NV_CDMA_SID_LOCK_I = 13
        NV_CDMA_SID_ACQ_I = 14
        NV_ANALOG_SID_LOCK_I = 15
        NV_ANALOG_SID_ACQ_I = 16
        NV_ANALOG_FIRSTCHP_I = 17
        NV_ANALOG_HOME_SID_I = 18
        NV_ANALOG_REG_I = 19
        NV_PCDMACH_I = 20
        NV_SCDMACH_I = 21
        NV_PPCNCH_I = 22
        NV_SPCNCH_I = 23
        NV_NAM_CHKSUM_I = 24
        NV_A_KEY_I = 25
        NV_A_KEY_CHKSUM_I = 26
        NV_SSD_A_I = 27
        NV_SSD_A_CHKSUM_I = 28
        NV_SSD_B_I = 29
        NV_SSD_B_CHKSUM_I = 30
        NV_COUNT_I = 31
        NV_MIN1_I = 32
        NV_MIN2_I = 33
        NV_MOB_TERM_HOME_I = 34
        NV_MOB_TERM_FOR_SID_I = 35
        NV_MOB_TERM_FOR_NID_I = 36
        NV_ACCOLC_I = 37
        NV_SID_NID_I = 38
        NV_MIN_CHKSUM_I = 39
        NV_CURR_NAM_I = 40
        NV_ORIG_MIN_I = 41
        NV_AUTO_NAM_I = 42
        NV_NAME_NAM_I = 43
        NV_NXTREG_I = 44
        NV_LSTSID_I = 45
        NV_LOCAID_I = 46
        NV_PUREG_I = 47
        NV_ZONE_LIST_I = 48
        NV_SID_NID_LIST_I = 49
        NV_DIST_REG_I = 50
        NV_LAST_CDMACH_I = 51
        NV_CALL_TIMER_I = 52
        NV_AIR_TIMER_I = 53
        NV_ROAM_TIMER_I = 54
        NV_LIFE_TIMER_I = 55
        NV_RUN_TIMER_I = 56
        NV_DIAL_I = 57
        NV_STACK_I = 58
        NV_STACK_IDX_I = 59
        NV_PAGE_SET_I = 60
        NV_PAGE_MSG_I = 61
        NV_EAR_LVL_I = 62
        NV_SPEAKER_LVL_I = 63
        NV_RINGER_LVL_I = 64
        NV_BEEP_LVL_I = 65
        NV_CALL_BEEP_I = 66
        NV_CONT_KEY_DTMF_I = 67
        NV_CONT_STR_DTMF_I = 68
        NV_SVC_AREA_ALERT_I = 69
        NV_CALL_FADE_ALERT_I = 70
        NV_BANNER_I = 71
        NV_LCD_I = 72
        NV_AUTO_POWER_I = 73
        NV_AUTO_ANSWER_I = 74
        NV_AUTO_REDIAL_I = 75
        NV_AUTO_HYPHEN_I = 76
        NV_BACK_LIGHT_I = 77
        NV_AUTO_MUTE_I = 78
        NV_MAINTRSN_I = 79
        NV_LCKRSN_P_I = 80
        NV_LOCK_I = 81
        NV_LOCK_CODE_I = 82
        NV_AUTO_LOCK_I = 83
        NV_CALL_RSTRC_I = 84
        NV_SEC_CODE_I = 85
        NV_HORN_ALERT_I = 86
        NV_ERR_LOG_I = 87
        NV_UNIT_ID_I = 88
        NV_FREQ_ADJ_I = 89
        NV_VBATT_I = 90
        NV_FM_TX_PWR_I = 91
        NV_FR_TEMP_OFFSET_I = 92
        NV_DM_IO_MODE_I = 93
        NV_CDMA_TX_LIMIT_I = 94
        NV_FM_RSSI_I = 95
        NV_CDMA_RIPPLE_I = 96
        NV_CDMA_RX_OFFSET_I = 97
        NV_CDMA_RX_POWER_I = 98
        NV_CDMA_RX_ERROR_I = 99
        NV_CDMA_TX_SLOPE_1_I = 100
        NV_CDMA_TX_SLOPE_2_I = 101
        NV_CDMA_TX_ERROR_I = 102
        NV_PA_CURRENT_CTL_I = 103
        NV_SONY_ATTEN_1_I = 104
        NV_SONY_ATTEN_2_I = 105
        NV_VOC_GAIN_I = 106
        NV_SPARE_1_I = 107
        NV_SPARE_2_I = 108
        NV_DATA_SRVC_STATE_I = 109
        NV_DATA_IO_MODE_I = 110
        NV_IDLE_DATA_TIMEOUT_I = 111
        NV_MAX_TX_ADJ_I = 112
        NV_INI_MUTE_I = 113
        NV_FACTORY_INFO_I = 114
        NV_SONY_ATTEN_3_I = 115
        NV_SONY_ATTEN_4_I = 116
        NV_SONY_ATTEN_5_I = 117
        NV_DM_ADDR_I = 118
        NV_CDMA_PN_MASK_I = 119
        NV_SEND_TIMEOUT_I = 120
        NV_FM_AGC_SET_VS_PWR_I = 121
        NV_FM_AGC_SET_VS_FREQ_I = 122
        NV_FM_AGC_SET_VS_TEMP_I = 123
        NV_FM_EXP_HDET_VS_PWR_I = 124
        NV_FM_ERR_SLP_VS_PWR_I = 125
        NV_FM_FREQ_SENSE_GAIN_I = 126
        NV_CDMA_RX_LIN_OFF_0_I = 127
        NV_CDMA_RX_LIN_SLP_I = 128
        NV_CDMA_RX_COMP_VS_FREQ_I = 129
        NV_CDMA_TX_COMP_VS_FREQ_I = 130
        NV_CDMA_TX_COMP_VS_VOLT_I = 131
        NV_CDMA_TX_LIN_MASTER_OFF_0_I = 132
        NV_CDMA_TX_LIN_MASTER_SLP_I = 133
        NV_CDMA_TX_LIN_VS_TEMP_I = 134
        NV_CDMA_TX_LIN_VS_VOLT_I = 135
        NV_CDMA_TX_LIM_VS_TEMP_I = 136
        NV_CDMA_TX_LIM_VS_VOLT_I = 137
        NV_CDMA_TX_LIM_VS_FREQ_I = 138
        NV_CDMA_EXP_HDET_VS_AGC_I = 139
        NV_CDMA_ERR_SLP_VS_HDET_I = 140
        NV_THERM_I = 141
        NV_VBATT_PA_I = 142
        NV_HDET_OFF_I = 143
        NV_HDET_SPN_I = 144
        NV_ONETOUCH_DIAL_I = 145
        NV_FM_AGC_ADJ_VS_FREQ_I = 146
        NV_FM_AGC_ADJ_VS_TEMP_I = 147
        NV_RF_CONFIG_I = 148
        NV_R1_RISE_I = 149
        NV_R1_FALL_I = 150
        NV_R2_RISE_I = 151
        NV_R2_FALL_I = 152
        NV_R3_RISE_I = 153
        NV_R3_FALL_I = 154
        NV_PA_RANGE_STEP_CAL_I = 155
        NV_LNA_RANGE_POL_I = 156
        NV_LNA_RANGE_RISE_I = 157
        NV_LNA_RANGE_FALL_I = 158
        NV_LNA_RANGE_OFFSET_I = 159
        NV_POWER_CYCLES_I = 160
        NV_ALERTS_LVL_I = 161
        NV_ALERTS_LVL_SHADOW_I = 162
        NV_RINGER_LVL_SHADOW_I = 163
        NV_BEEP_LVL_SHADOW_I = 164
        NV_EAR_LVL_SHADOW_I = 165
        NV_TIME_SHOW_I = 166
        NV_MESSAGE_ALERT_I = 167
        NV_AIR_CNT_I = 168
        NV_ROAM_CNT_I = 169
        NV_LIFE_CNT_I = 170
        NV_SEND_PIN_I = 171
        NV_AUTO_ANSWER_SHADOW_I = 172
        NV_AUTO_REDIAL_SHADOW_I = 173
        NV_SMS_I = 174
        NV_SMS_DM_I = 175
        NV_IMSI_MCC_I = 176
        NV_IMSI_11_12_I = 177
        NV_DIR_NUMBER_I = 178
        NV_VOICE_PRIV_I = 179
        NV_SPARE_B1_I = 180
        NV_SPARE_B2_I = 181
        NV_SPARE_W1_I = 182
        NV_SPARE_W2_I = 183
        NV_FSC_I = 184
        NV_ALARMS_I = 185
        NV_STANDING_ALARM_I = 186
        NV_ISD_STD_PASSWD_I = 187
        NV_ISD_STD_RESTRICT_I = 188
        NV_DIALING_PLAN_I = 189
        NV_FM_LNA_CTL_I = 190
        NV_LIFE_TIMER_G_I = 191
        NV_CALL_TIMER_G_I = 192
        NV_PWR_DWN_CNT_I = 193
        NV_FM_AGC_I = 194
        NV_FSC2_I = 195
        NV_FSC2_CHKSUM_I = 196
        NV_WDC_I = 197
        NV_HW_CONFIG_I = 198
        NV_CDMA_RX_LIN_VS_TEMP_I = 199
        NV_CDMA_ADJ_FACTOR_I = 200
        NV_CDMA_TX_LIM_BOOSTER_OFF_I = 201
        NV_CDMA_RX_SLP_VS_TEMP_I = 202
        NV_CDMA_TX_SLP_VS_TEMP_I = 203
        NV_PA_RANGE_VS_TEMP_I = 204
        NV_LNA_SWITCH_VS_TEMP_I = 205
        NV_FM_EXP_HDET_VS_TEMP_I = 206
        NV_N1M_I = 207
        NV_IMSI_I = 208
        NV_IMSI_ADDR_NUM_I = 209
        NV_ASSIGNING_TMSI_ZONE_LEN_I = 210
        NV_ASSIGNING_TMSI_ZONE_I = 211
        NV_TMSI_CODE_I = 212
        NV_TMSI_EXP_I = 213
        NV_HOME_PCS_FREQ_BLOCK_I = 214
        NV_DIR_NUMBER_PCS_I = 215
        NV_ROAMING_LIST_I = 216
        NV_MRU_TABLE_I = 217
        NV_REDIAL_I = 218
        NV_OTKSL_I = 219
        NV_TIMED_PREF_MODE_I = 220
        NV_RINGER_TYPE_I = 221
        NV_ANY_KEY_ANSWER_I = 222
        NV_BACK_LIGHT_HFK_I = 223
        NV_RESTRICT_GLOBAL_I = 224
        NV_KEY_SOUND_I = 225
        NV_DIALS_SORTING_METHOD_I = 226
        NV_LANGUAGE_SELECTION_I = 227
        NV_MENU_FORMAT_I = 228
        NV_RINGER_SPKR_LVL_I = 229
        NV_BEEP_SPKR_LVL_I = 230
        NV_MRU2_TABLE_I = 231
        NV_VIBRATOR_I = 232
        NV_FLIP_ANSWERS_I = 233
        NV_DIAL_RESTRICT_LVLS_I = 234
        NV_DIAL_STATE_TABLE_LEN_I = 235
        NV_DIAL_STATE_TABLE_I = 236
        NV_VOICE_PRIV_ALERT_I = 237
        NV_IP_ADDRESS_I = 238
        NV_CURR_GATEWAY_I = 239
        NV_DATA_QNC_ENABLED_I = 240
        NV_DATA_SO_SET_I = 241
        NV_UP_LINK_INFO_I = 242
        NV_UP_PARMS_I = 243
        NV_UP_CACHE_I = 244
        NV_ELAPSED_TIME_I = 245
        NV_PDM2_I = 246
        NV_RX_AGC_MINMAX_I = 247
        NV_VBATT_AUX_I = 248
        NV_DTACO_CONTROL_I = 249
        NV_DTACO_INTERDIGIT_TIMEOUT_I = 250
        NV_PDM1_I = 251
        NV_BELL_MODEM_I = 252
        NV_PDM1_VS_TEMP_I = 253
        NV_PDM2_VS_TEMP_I = 254
        NV_SID_NID_LOCK_I = 255
        NV_PRL_ENABLED_I = 256
        NV_ROAMING_LIST_683_I = 257
        NV_SYSTEM_PREF_I = 258
        NV_HOME_SID_NID_I = 259
        NV_OTAPA_ENABLED_I = 260
        NV_NAM_LOCK_I = 261
        NV_IMSI_T_S1_I = 262
        NV_IMSI_T_S2_I = 263
        NV_IMSI_T_MCC_I = 264
        NV_IMSI_T_11_12_I = 265
        NV_IMSI_T_ADDR_NUM_I = 266
        NV_UP_ALERTS_I = 267
        NV_UP_IDLE_TIMER_I = 268
        NV_SMS_UTC_I = 269
        NV_ROAM_RINGER_I = 270
        NV_RENTAL_TIMER_I = 271
        NV_RENTAL_TIMER_INC_I = 272
        NV_RENTAL_CNT_I = 273
        NV_RENTAL_TIMER_ENABLED_I = 274
        NV_FULL_SYSTEM_PREF_I = 275
        NV_BORSCHT_RINGER_FREQ_I = 276
        NV_PAYPHONE_ENABLE_I = 277
        NV_DSP_ANSWER_DET_ENABLE_I = 278
        NV_EVRC_PRI_I = 279
        NV_AFAX_CLASS_20_I = 280
        NV_V52_CONTROL_I = 281
        NV_CARRIER_INFO_I = 282
        NV_AFAX_I = 283
        NV_SIO_PWRDWN_I = 284
        NV_PREF_VOICE_SO_I = 285
        NV_VRHFK_ENABLED_I = 286
        NV_VRHFK_VOICE_ANSWER_I = 287
        NV_PDM1_VS_FREQ_I = 288
        NV_PDM2_VS_FREQ_I = 289
        NV_SMS_AUTO_DELETE_I = 290
        NV_SRDA_ENABLED_I = 291
        NV_OUTPUT_UI_KEYS_I = 292
        NV_POL_REV_TIMEOUT_I = 293
        NV_SI_TEST_DATA_1_I = 294
        NV_SI_TEST_DATA_2_I = 295
        NV_SPC_CHANGE_ENABLED_I = 296
        NV_DATA_MDR_MODE_I = 297
        NV_DATA_PKT_ORIG_STR_I = 298
        NV_UP_KEY_I = 299
        NV_DATA_AUTO_PACKET_DETECTION_I = 300
        NV_AUTO_VOLUME_ENABLED_I = 301
        NV_WILDCARD_SID_I = 302
        NV_ROAM_MSG_I = 303
        NV_OTKSL_FLAG_I = 304
        NV_BROWSER_TYPE_I = 305
        NV_SMS_REMINDER_TONE_I = 306
        NV_UBROWSER_I = 307
        NV_BTF_ADJUST_I = 308
        NV_FULL_PREF_MODE_I = 309
        NV_UP_BROWSER_WARN_I = 310
        NV_FM_HDET_ADC_RANGE_I = 311
        NV_CDMA_HDET_ADC_RANGE_I = 312
        NV_PN_ID_I = 313
        NV_USER_ZONE_ENABLED_I = 314
        NV_USER_ZONE_I = 315
        NV_PAP_DATA_I = 316
        NV_DATA_DEFAULT_PROFILE_I = 317
        NV_PAP_USER_ID_I = 318
        NV_PAP_PASSWORD_I = 319
        NV_STA_TBYE_I = 320
        NV_STA_MIN_THR_I = 321
        NV_STA_MIN_RX_I = 322
        NV_STA_MIN_ECIO_I = 323
        NV_STA_PRI_I = 324
        NV_PCS_RX_LIN_OFF_0_I = 325
        NV_PCS_RX_LIN_SLP_I = 326
        NV_PCS_RX_COMP_VS_FREQ_I = 327
        NV_PCS_TX_COMP_VS_FREQ_I = 328
        NV_PCS_TX_LIN_MASTER_OFF_0_I = 329
        NV_PCS_TX_LIN_MASTER_SLP_I = 330
        NV_PCS_TX_LIN_VS_TEMP_I = 331
        NV_PCS_TX_LIM_VS_TEMP_I = 332
        NV_PCS_TX_LIM_VS_FREQ_I = 333
        NV_PCS_EXP_HDET_VS_AGC_I = 334
        NV_PCS_HDET_OFF_I = 335
        NV_PCS_HDET_SPN_I = 336
        NV_PCS_R1_RISE_I = 337
        NV_PCS_R1_FALL_I = 338
        NV_PCS_R2_RISE_I = 339
        NV_PCS_R2_FALL_I = 340
        NV_PCS_R3_RISE_I = 341
        NV_PCS_R3_FALL_I = 342
        NV_PCS_PA_RANGE_STEP_CAL_I = 343
        NV_PCS_PDM1_VS_FREQ_I = 344
        NV_PCS_PDM2_VS_FREQ_I = 345
        NV_PCS_LNA_RANGE_POL_I = 346
        NV_PCS_LNA_RANGE_RISE_I = 347
        NV_PCS_LNA_RANGE_FALL_I = 348
        NV_PCS_LNA_RANGE_OFFSET_I = 349
        NV_PCS_RX_LIN_VS_TEMP_I = 350
        NV_PCS_ADJ_FACTOR_I = 351
        NV_PCS_PA_RANGE_VS_TEMP_I = 352
        NV_PCS_PDM1_VS_TEMP_I = 353
        NV_PCS_PDM2_VS_TEMP_I = 354
        NV_PCS_RX_SLP_VS_TEMP_I = 355
        NV_PCS_TX_SLP_VS_TEMP_I = 356
        NV_PCS_RX_AGC_MINMAX_I = 357
        NV_PA_OFFSETS_I = 358
        NV_CDMA_TX_LIN_MASTER_I = 359
        NV_VEXT_I = 360
        NV_VLCD_ADC_CNT_I = 361
        NV_VLCD_DRVR_CNT_I = 362
        NV_VREF_ADJ_PDM_CNT_I = 363
        NV_IBAT_PER_LSB_I = 364
        NV_IEXT_I = 365
        NV_IEXT_THR_I = 366
        NV_CDMA_TX_LIN_MASTER0_I = 367
        NV_CDMA_TX_LIN_MASTER1_I = 368
        NV_CDMA_TX_LIN_MASTER2_I = 369
        NV_CDMA_TX_LIN_MASTER3_I = 370
        NV_TIME_FMT_SELECTION_I = 371
        NV_SMS_BC_SERVICE_TABLE_SIZE_I = 372
        NV_SMS_BC_SERVICE_TABLE_I = 373
        NV_SMS_BC_CONFIG_I = 374
        NV_SMS_BC_USER_PREF_I = 375
        NV_LNA_RANGE_2_RISE_I = 376
        NV_LNA_RANGE_2_FALL_I = 377
        NV_LNA_RANGE_12_OFFSET_I = 378
        NV_NONBYPASS_TIMER_I = 379
        NV_BYPASS_TIMER_I = 380
        NV_IM_LEVEL1_I = 381
        NV_IM_LEVEL2_I = 382
        NV_CDMA_LNA_OFFSET_VS_FREQ_I = 383
        NV_CDMA_LNA_12_OFFSET_VS_FREQ_I = 384
        NV_AGC_PHASE_OFFSET_I = 385
        NV_RX_AGC_MIN_11_I = 386
        NV_PCS_LNA_RANGE_2_RISE_I = 387
        NV_PCS_LNA_RANGE_2_FALL_I = 388
        NV_PCS_LNA_RANGE_12_OFFSET_I = 389
        NV_PCS_NONBYPASS_TIMER_I = 390
        NV_PCS_BYPASS_TIMER_I = 391
        NV_PCS_IM_LEVEL1_I = 392
        NV_PCS_IM_LEVEL2_I = 393
        NV_PCS_CDMA_LNA_OFFSET_VS_FREQ_I = 394
        NV_PCS_CDMA_LNA_12_OFFSET_VS_FREQ_I = 395
        NV_PCS_AGC_PHASE_OFFSET_I = 396
        NV_PCS_RX_AGC_MIN_11_I = 397
        NV_RUIM_CHV_1_I = 398
        NV_RUIM_CHV_2_I = 399
        NV_GPS1_CAPABILITIES_I = 400
        NV_GPS1_PDE_ADDRESS_I = 401
        NV_GPS1_ALLOWED_I = 402
        NV_GPS1_PDE_TRANSPORT_I = 403
        NV_GPS1_MOBILE_CALC_I = 404
        NV_PREF_FOR_RC_I = 405
        NV_DS_DEFAULT_BAUD_I = 406
        NV_DIAG_DEFAULT_BAUD_I = 407
        NV_SIO_DEV_MAP_MENU_ITEM_I = 408
        NV_TTY_I = 409
        NV_PA_RANGE_OFFSETS_I = 410
        NV_TX_COMP0_I = 411
        NV_MM_SDAC_LVL_I = 412
        NV_BEEP_SDAC_LVL_I = 413
        NV_SDAC_LVL_I = 414
        NV_MM_LVL_I = 415
        NV_MM_LVL_SHADOW_I = 416
        NV_MM_SPEAKER_LVL_I = 417
        NV_MM_PLAY_MODE_I = 418
        NV_MM_REPEAT_MODE_I = 419
        NV_TX_COMP1_I = 420
        NV_TX_COMP2_I = 421
        NV_TX_COMP3_I = 422
        NV_PRIMARY_DNS_I = 423
        NV_SECONDARY_DNS_I = 424
        NV_DIAG_PORT_SELECT_I = 425
        NV_GPS1_PDE_PORT_I = 426
        NV_MM_RINGER_FILE_I = 427
        NV_MM_STORAGE_DEVICE_I = 428
        NV_DATA_SCRM_ENABLED_I = 429
        NV_RUIM_SMS_STATUS_I = 430
        NV_PCS_TX_LIN_MASTER0_I = 431
        NV_PCS_TX_LIN_MASTER1_I = 432
        NV_PCS_TX_LIN_MASTER2_I = 433
        NV_PCS_TX_LIN_MASTER3_I = 434
        NV_PCS_PA_RANGE_OFFSETS_I = 435
        NV_PCS_TX_COMP0_I = 436
        NV_PCS_TX_COMP1_I = 437
        NV_PCS_TX_COMP2_I = 438
        NV_PCS_TX_COMP3_I = 439
        NV_DIAG_RESTART_CONFIG_I = 440
        NV_BAND_PREF_I = 441
        NV_ROAM_PREF_I = 442
        NV_GPS1_GPS_RF_DELAY_I = 443
        NV_GPS1_CDMA_RF_DELAY_I = 444
        NV_PCS_ENC_BTF_I = 445
        NV_CDMA_ENC_BTF_I = 446
        NV_BD_ADDR_I = 447
        NV_SUBPCG_PA_WARMUP_DELAY_I = 448
        NV_GPS1_GPS_RF_LOSS_I = 449
        NV_DATA_TRTL_ENABLED_I = 450
        NV_AMPS_BACKSTOP_ENABLED_I = 451
        NV_GPS1_LOCK_I = 452
        NV_FTM_MODE_I = 453
        NV_DS_DEFAULT_BAUDRATE_I = 454
        NV_DIAG_DEFAULT_BAUDRATE_I = 455
        NV_JCDMA_DS_F92_I = 456
        NV_IMEI_I = 457
        NV_IMEI_CHKSUM_I = 458
        NV_DS_QCMIP_I = 459
        NV_DS_MIP_RETRIES_I = 460
        NV_DS_MIP_RETRY_INT_I = 461
        NV_DS_MIP_PRE_RE_PRQ_TIME_I = 462
        NV_DS_MIP_NUM_PROF_I = 463
        NV_DS_MIP_ACTIVE_PROF_I = 464
        NV_DS_MIP_GEN_USER_PROF_I = 465
        NV_DS_MIP_SS_USER_PROF_I = 466
        NV_HDR_CON_SUSPEND_I = 467
        NV_HDR_PRE_CC_CYC_ENABLED_I = 468
        NV_HDR_PRE_CC_CYC_I = 469
        NV_HDR_SRCH_PARAMS_I = 470
        NV_HDRSMP_KEEP_ALIVE_START_I = 471
        NV_HDRSMP_KEEP_ALIVE_SENT_I = 472
        NV_HDRSMP_KEEP_ALIVE_REQ_INT_I = 473
        NV_HDRAMP_ADDRESS_DATA_I = 474
        NV_HDRSCP_SESSION_STATUS_I = 475
        NV_HDRSCP_TOKEN_I = 476
        NV_HDRSCP_PROTOCOL_SUBTYPE_I = 477
        NV_HDRAMP_DUAL_EXPIRE_TIME_I = 478
        NV_HDRSTREAM_CURR_STREAM_CFG_I = 479
        NV_HDR_SET_MNGMT_SAME_CHAN_I = 480
        NV_HDR_SET_MNGMT_DIFF_CHAN_I = 481
        NV_HDRLUP_UNSOLICITED_ENABLED_I = 482
        NV_HDRAMAC_INITIAL_CONFIG_I = 483
        NV_HDRAMAC_POWER_PARAMS_I = 484
        NV_HDRFMAC_DRC_GATING_I = 485
        NV_HDRFMAC_HANDOFF_DELAYS_I = 486
        NV_HDRRMAC_POWER_PARAMS_I = 487
        NV_HDRRMAC_RATE_PARAMS_I = 488
        NV_HDRSLP_RESET_SEQNO_I = 489
        NV_PWR_BACKOFF_VS_VOLT_MED_I = 490
        NV_PWR_BACKOFF_VS_VOLT_LOW_I = 491
        NV_PA_BACKOFF_VOLTS_I = 492
        NV_VBATT_MIN_MAX_I = 493
        NV_DS_MIP_MN_HA_TIME_DELTA_I = 494
        NV_DS_MIP_QC_DRS_OPT_I = 495
        NV_ANT2_CDMA_RX_LIN_OFF_0_I = 496
        NV_ANT2_CDMA_RX_LIN_SLP_I = 497
        NV_ANT2_CDMA_RX_COMP_VS_FREQ_I = 498
        NV_ANT2_CDMA_RX_LIN_VS_TEMP_I = 499
        NV_ANT2_CDMA_RX_SLP_VS_TEMP_I = 500
        NV_ANT2_LNA_RANGE_OFFSET_I = 501
        NV_ANT2_LNA_RANGE_12_OFFSET_I = 502
        NV_ANT2_CDMA_LNA_OFFSET_VS_FREQ_I = 503
        NV_ANT2_CDMA_LNA_12_OFFSET_VS_FREQ_I = 504
        NV_ANT2_PCS_RX_LIN_OFF_0_I = 505
        NV_ANT2_PCS_RX_LIN_SLP_I = 506
        NV_ANT2_PCS_RX_COMP_VS_FREQ_I = 507
        NV_ANT2_PCS_RX_LIN_VS_TEMP_I = 508
        NV_ANT2_PCS_RX_SLP_VS_TEMP_I = 509
        NV_ANT2_PCS_LNA_RANGE_OFFSET_I = 510
        NV_ANT2_PCS_LNA_RANGE_12_OFFSET_I = 511
        NV_ANT2_PCS_CDMA_LNA_OFFSET_VS_FREQ_I = 512
        NV_ANT2_PCS_CDMA_LNA_12_OFFSET_VS_FREQ_I = 513
        NV_WCDMA_RX_LIN_I = 514
        NV_WCDMA_RX_COMP_VS_FREQ_I = 515
        NV_WCDMA_RX_LIN_VS_TEMP_I = 516
        NV_WCDMA_RX_SLP_VS_TEMP_I = 517
        NV_WCDMA_LNA_RANGE_POL_I = 518
        NV_WCDMA_LNA_RANGE_RISE_I = 519
        NV_WCDMA_LNA_RANGE_FALL_I = 520
        NV_WCDMA_IM_LEVEL_I = 521
        NV_WCDMA_NONBYPASS_TIMER_I = 522
        NV_WCDMA_BYPASS_TIMER_I = 523
        NV_WCDMA_LNA_RANGE_OFFSET_I = 524
        NV_WCDMA_LNA_OFFSET_VS_FREQ_I = 525
        NV_WCDMA_RX_AGC_MIN_I = 526
        NV_WCDMA_RX_AGC_MAX_I = 527
        NV_WCDMA_AGC_PHASE_OFFSET_I = 528
        NV_WCDMA_TX_LIN_MASTER_0_I = 529
        NV_WCDMA_TX_LIN_MASTER_1_I = 530
        NV_WCDMA_TX_COMP_VS_FREQ_0_I = 531
        NV_WCDMA_TX_COMP_VS_FREQ_1_I = 532
        NV_WCDMA_TX_LIN_VS_TEMP_0_I = 533
        NV_WCDMA_TX_LIN_VS_TEMP_1_I = 534
        NV_WCDMA_TX_SLP_VS_TEMP_0_I = 535
        NV_WCDMA_TX_SLP_VS_TEMP_1_I = 536
        NV_WCDMA_R1_RISE_I = 537
        NV_WCDMA_R1_FALL_I = 538
        NV_WCDMA_TX_LIM_VS_TEMP_I = 539
        NV_WCDMA_TX_LIM_VS_FREQ_I = 540
        NV_WCDMA_ADJ_FACTOR_I = 541
        NV_WCDMA_EXP_HDET_VS_AGC_I = 542
        NV_WCDMA_HDET_OFF_I = 543
        NV_WCDMA_HDET_SPN_I = 544
        NV_WCDMA_ENC_BTF_I = 545
        NV_DS_MIP_2002BIS_MN_HA_AUTH_I = 546
        NV_UE_RAT_CAPABILITY_I = 547
        NV_GSM_UE_OP_CLASS_I = 548
        NV_UMTS_UE_OP_CLASS_I = 549
        NV_UE_IMEI_I = 550
        NV_MSRAC_SMS_VALUE_I = 551
        NV_MSRAC_SM_VALUE_I = 552
        NV_GSM_A5_ALGORITHMS_SUPPORTED_I = 553
        NV_HDRFMAC_DRC_LOCK_I = 554
        NV_GPS1_LO_CAL_I = 555
        NV_GPS1_ANT_OFF_DB_I = 556
        NV_GPS1_PCS_RF_DELAY_I = 557
        NV_SMS_VM_NUMBER_I = 558
        NV_SMS_GW_PARMS_I = 559
        NV_SMS_ROUTING_I = 560
        NV_SMS_GW_I = 561
        NV_HYBRID_PREF_I = 562
        NV_SP_ECC_ENABLED_I = 563
        NV_ECC_LIST_I = 564
        NV_BT_LPOS_LAT_I = 565
        NV_BT_LPOS_LONG_I = 566
        NV_TEST_CODE_VER_I = 567
        NV_SYS_SW_VER_I = 568
        NV_RF_CAL_VER_I = 569
        NV_RF_CONFIG_VER_I = 570
        NV_RF_CAL_DATE_I = 571
        NV_RF_NV_LOADED_DATE_I = 572
        NV_RF_CAL_DAT_FILE_I = 573
        NV_DOMAIN_NAME_I = 574
        NV_NETWORK_SEL_MODE_I = 575
        NV_SERVICE_TYPE_I = 576
        NV_PREF_PLMN_I = 577
        NV_DS_MIP_USER_PROF_VALID_I = 578
        NV_HDR_AN_AUTH_NAI_I = 579
        NV_HDR_AN_AUTH_PASSWORD_I = 580
        NV_PUZL_ENABLED_I = 581
        NV_PUZL_I = 582
        NV_HDRKEP_CONFIG_I = 583
        NV_HDRAUTH_CONFIG_I = 584
        NV_IM_LEVEL3_I = 585
        NV_IM_LEVEL4_I = 586
        NV_AGC_VALUE_3_MIN_I = 587
        NV_AGC_VALUE_4_MIN_I = 588
        NV_TX_GAIN_ATTEN_LIMIT_I = 589
        NV_CDMA_LNA_3_FALL_I = 590
        NV_CDMA_LNA_3_OFFSET_I = 591
        NV_CDMA_LNA_3_RISE_I = 592
        NV_CDMA_LNA_3_OFFSET_VS_FREQ_I = 593
        NV_PCS_LNA_3_FALL_I = 594
        NV_PCS_LNA_3_OFFSET_I = 595
        NV_PCS_LNA_3_RISE_I = 596
        NV_PCS_LNA_3_OFFSET_VS_FREQ_I = 597
        NV_CDMA_LNA_4_FALL_I = 598
        NV_CDMA_LNA_4_OFFSET_I = 599
        NV_CDMA_LNA_4_RISE_I = 600
        NV_CDMA_LNA_4_OFFSET_VS_FREQ_I = 601
        NV_PCS_LNA_4_FALL_I = 602
        NV_PCS_LNA_4_OFFSET_I = 603
        NV_PCS_LNA_4_RISE_I = 604
        NV_PCS_LNA_4_OFFSET_VS_FREQ_I = 605
        NV_DFM_LNA_FALL_I = 606
        NV_DFM_LNA_OFFSET_I = 607
        NV_DFM_LNA_RISE_I = 608
        NV_DFM_LNA_OFFSET_VS_FREQ_I = 609
        NV_DFM_AGC_ACC_MIN_1_I = 610
        NV_DFM_AGC_IM_GAIN_I = 611
        NV_DFM_AGC_DC_GAIN_I = 612
        NV_DFM_IM_LEVEL1_I = 613
        NV_GPS_FG_TRK_OFFSET_SCALER_I = 614
        NV_DIGITAL_FG_TRK_OFFSET_SCALER_I = 615
        NV_FM_FG_TRK_OFFSET_SCALER_I = 616
        NV_DFM_LNA_S0_PHASE_OFFSET_I = 617
        NV_DFM_LNA_S1_PHASE_OFFSET_I = 618
        NV_CDMA_RXF_CG_IOFFSET_I = 619
        NV_PCS_RXF_CG_IOFFSET_I = 620
        NV_FM_RXF_CG_IOFFSET_I = 621
        NV_GPS_RXF_CG_IOFFSET_I = 622
        NV_CDMA_RXF_CG_QOFFSET_I = 623
        NV_PCS_RXF_CG_QOFFSET_I = 624
        NV_FM_RXF_CG_QOFFSET_I = 625
        NV_GPS_RXF_CG_QOFFSET_I = 626
        NV_CDMA_RXF_FG_IOFFSET_I = 627
        NV_PCS_RXF_FG_IOFFSET_I = 628
        NV_FM_RXF_FG_IOFFSET_I = 629
        NV_GPS_RXF_FG_IOFFSET_I = 630
        NV_CDMA_RXF_FG_QOFFSET_I = 631
        NV_PCS_RXF_FG_QOFFSET_I = 632
        NV_FM_RXF_FG_QOFFSET_I = 633
        NV_GPS_RXF_FG_QOFFSET_I = 634
        NV_CDMA_DACC_EST_IOFFSET_I = 635
        NV_PCS_DACC_EST_IOFFSET_I = 636
        NV_FM_DACC_EST_IOFFSET_I = 637
        NV_GPS_DACC_EST_IOFFSET_I = 638
        NV_CDMA_DACC_EST_QOFFSET_I = 639
        NV_PCS_DACC_EST_QOFFSET_I = 640
        NV_FM_DACC_EST_QOFFSET_I = 641
        NV_GPS_DACC_EST_QOFFSET_I = 642
        NV_CDMA_DACC_IACCUM0_I = 643
        NV_PCS_DACC_IACCUM0_I = 644
        NV_FM_DACC_IACCUM0_I = 645
        NV_GPS_DACC_IACCUM0_I = 646
        NV_CDMA_DACC_IACCUM1_I = 647
        NV_PCS_DACC_IACCUM1_I = 648
        NV_FM_DACC_IACCUM1_I = 649
        NV_GPS_DACC_IACCUM1_I = 650
        NV_CDMA_DACC_IACCUM2_I = 651
        NV_PCS_DACC_IACCUM2_I = 652
        NV_FM_DACC_IACCUM2_I = 653
        NV_GPS_DACC_IACCUM2_I = 654
        NV_CDMA_DACC_IACCUM3_I = 655
        NV_PCS_DACC_IACCUM3_I = 656
        NV_FM_DACC_IACCUM3_I = 657
        NV_GPS_DACC_IACCUM3_I = 658
        NV_CDMA_DACC_IACCUM4_I = 659
        NV_PCS_DACC_IACCUM4_I = 660
        NV_FM_DACC_IACCUM4_I = 661
        NV_GPS_DACC_IACCUM4_I = 662
        NV_CDMA_DACC_QACCUM0_I = 663
        NV_PCS_DACC_QACCUM0_I = 664
        NV_FM_DACC_QACCUM0_I = 665
        NV_GPS_DACC_QACCUM0_I = 666
        NV_CDMA_DACC_QACCUM1_I = 667
        NV_PCS_DACC_QACCUM1_I = 668
        NV_FM_DACC_QACCUM1_I = 669
        NV_GPS_DACC_QACCUM1_I = 670
        NV_CDMA_DACC_QACCUM2_I = 671
        NV_PCS_DACC_QACCUM2_I = 672
        NV_FM_DACC_QACCUM2_I = 673
        NV_GPS_DACC_QACCUM2_I = 674
        NV_CDMA_DACC_QACCUM3_I = 675
        NV_PCS_DACC_QACCUM3_I = 676
        NV_FM_DACC_QACCUM3_I = 677
        NV_GPS_DACC_QACCUM3_I = 678
        NV_CDMA_DACC_QACCUM4_I = 679
        NV_PCS_DACC_QACCUM4_I = 680
        NV_FM_DACC_QACCUM4_I = 681
        NV_GPS_DACC_QACCUM4_I = 682
        NV_CDMA_DACC_GAIN_MULT_I = 683
        NV_PCS_DACC_GAIN_MULT_I = 684
        NV_FM_DACC_GAIN_MULT_I = 685
        NV_GPS_DACC_GAIN_MULT_I = 686
        NV_CDMA_IM2_I_VALUE_I = 687
        NV_PCS_IM2_I_VALUE_I = 688
        NV_CDMA_IM2_Q_VALUE_I = 689
        NV_PCS_IM2_Q_VALUE_I = 690
        NV_RTC_TIME_ADJUST_I = 691
        NV_FM_VGA_GAIN_OFFSET_I = 692
        NV_CDMA_VGA_GAIN_OFFSET_I = 693
        NV_PCS_VGA_GAIN_OFFSET_I = 694
        NV_FM_VGA_GAIN_OFFSET_VS_FREQ_I = 695
        NV_CDMA_VGA_GAIN_OFFSET_VS_FREQ_I = 696
        NV_PCS_VGA_GAIN_OFFSET_VS_FREQ_I = 697
        NV_FM_VGA_GAIN_OFFSET_VS_TEMP_I = 698
        NV_CDMA_VGA_GAIN_OFFSET_VS_TEMP_I = 699
        NV_PCS_VGA_GAIN_OFFSET_VS_TEMP_I = 700
        NV_FM_MIS_COMP_A_OFFSET_I = 701
        NV_DIGITAL_MIS_COMP_A_OFFSET_I = 702
        NV_GPS_MIS_COMP_A_OFFSET_I = 703
        NV_FM_MIS_COMP_B_OFFSET_I = 704
        NV_DIGITAL_MIS_COMP_B_OFFSET_I = 705
        NV_GPS_MIS_COMP_B_OFFSET_I = 706
        NV_DS_MIP_RRQ_IF_TFRK_I = 707
        NV_COLLOC_DISALLOWED_TIME_I = 708
        NV_HOLD_HDR_TIME_I = 709
        NV_LO_BIAS_UPDATE_CNT_I = 710
        NV_SPARE_3_I = 711
        NV_HDRSCP_AN_AUTH_STATUS_I = 712
        NV_IMSI_INDEX_I = 713
        NV_DS_MIP_ENABLE_PROF_I = 714
        NV_PCS_IM_LEVEL3_I = 715
        NV_PCS_IM_LEVEL4_I = 716
        NV_PCS_AGC_VALUE_3_MIN_I = 717
        NV_PCS_AGC_VALUE_4_MIN_I = 718
        NV_HDRSMPKA_START_TIME_I = 719
        NV_HDRSMPKA_SENT_TIME_I = 720
        NV_SMS_BC_SERVICE_TABLE_OPTIONS_I = 721
        NV_ACQ_DB_I = 722
        NV_ACQ_LIST_I = 723
        NV_GSM_CAL_ARFCN_I = 724
        NV_DCS_CAL_ARFCN_I = 725
        NV_GSM_RX_GAIN_RANGE_1_FREQ_COMP_I = 726
        NV_GSM_RX_GAIN_RANGE_2_FREQ_COMP_I = 727
        NV_GSM_RX_GAIN_RANGE_3_FREQ_COMP_I = 728
        NV_GSM_RX_GAIN_RANGE_4_FREQ_COMP_I = 729
        NV_DCS_RX_GAIN_RANGE_1_FREQ_COMP_I = 730
        NV_DCS_RX_GAIN_RANGE_2_FREQ_COMP_I = 731
        NV_DCS_RX_GAIN_RANGE_3_FREQ_COMP_I = 732
        NV_DCS_RX_GAIN_RANGE_4_FREQ_COMP_I = 733
        NV_TRK_LO_ADJ_PDM_INIT_VAL_I = 734
        NV_GSM_TRK_LO_ADJ_PDM_GAIN_SLOPE_I = 735
        NV_GPS_DOPP_SDEV_I = 736
        NV_ACQ_LIST_2_I = 737
        NV_ACQ_LIST_3_I = 738
        NV_ACQ_LIST_4_I = 739
        NV_GSM_TX_BURST_RAMP_UP_INDEX_00_I = 740
        NV_GSM_TX_BURST_RAMP_UP_INDEX_01_I = 741
        NV_GSM_TX_BURST_RAMP_UP_INDEX_02_I = 742
        NV_GSM_TX_BURST_RAMP_UP_INDEX_03_I = 743
        NV_GSM_TX_BURST_RAMP_UP_INDEX_04_I = 744
        NV_GSM_TX_BURST_RAMP_UP_INDEX_05_I = 745
        NV_GSM_TX_BURST_RAMP_UP_INDEX_06_I = 746
        NV_GSM_TX_BURST_RAMP_UP_INDEX_07_I = 747
        NV_GSM_TX_BURST_RAMP_UP_INDEX_08_I = 748
        NV_GSM_TX_BURST_RAMP_UP_INDEX_09_I = 749
        NV_GSM_TX_BURST_RAMP_UP_INDEX_10_I = 750
        NV_GSM_TX_BURST_RAMP_UP_INDEX_11_I = 751
        NV_GSM_TX_BURST_RAMP_UP_INDEX_12_I = 752
        NV_GSM_TX_BURST_RAMP_UP_INDEX_13_I = 753
        NV_GSM_TX_BURST_RAMP_UP_INDEX_14_I = 754
        NV_GSM_TX_BURST_RAMP_DOWN_INDEX_00_I = 755
        NV_GSM_TX_BURST_RAMP_DOWN_INDEX_01_I = 756
        NV_GSM_TX_BURST_RAMP_DOWN_INDEX_02_I = 757
        NV_GSM_TX_BURST_RAMP_DOWN_INDEX_03_I = 758
        NV_GSM_TX_BURST_RAMP_DOWN_INDEX_04_I = 759
        NV_GSM_TX_BURST_RAMP_DOWN_INDEX_05_I = 760
        NV_GSM_TX_BURST_RAMP_DOWN_INDEX_06_I = 761
        NV_GSM_TX_BURST_RAMP_DOWN_INDEX_07_I = 762
        NV_GSM_TX_BURST_RAMP_DOWN_INDEX_08_I = 763
        NV_GSM_TX_BURST_RAMP_DOWN_INDEX_09_I = 764
        NV_GSM_TX_BURST_RAMP_DOWN_INDEX_10_I = 765
        NV_GSM_TX_BURST_RAMP_DOWN_INDEX_11_I = 766
        NV_GSM_TX_BURST_RAMP_DOWN_INDEX_12_I = 767
        NV_GSM_TX_BURST_RAMP_DOWN_INDEX_13_I = 768
        NV_GSM_TX_BURST_RAMP_DOWN_INDEX_14_I = 769
        NV_DCS_TX_BURST_RAMP_UP_INDEX_00_I = 770
        NV_DCS_TX_BURST_RAMP_UP_INDEX_01_I = 771
        NV_DCS_TX_BURST_RAMP_UP_INDEX_02_I = 772
        NV_DCS_TX_BURST_RAMP_UP_INDEX_03_I = 773
        NV_DCS_TX_BURST_RAMP_UP_INDEX_04_I = 774
        NV_DCS_TX_BURST_RAMP_UP_INDEX_05_I = 775
        NV_DCS_TX_BURST_RAMP_UP_INDEX_06_I = 776
        NV_DCS_TX_BURST_RAMP_UP_INDEX_07_I = 777
        NV_DCS_TX_BURST_RAMP_UP_INDEX_08_I = 778
        NV_DCS_TX_BURST_RAMP_UP_INDEX_09_I = 779
        NV_DCS_TX_BURST_RAMP_UP_INDEX_10_I = 780
        NV_DCS_TX_BURST_RAMP_UP_INDEX_11_I = 781
        NV_DCS_TX_BURST_RAMP_UP_INDEX_12_I = 782
        NV_DCS_TX_BURST_RAMP_UP_INDEX_13_I = 783
        NV_DCS_TX_BURST_RAMP_UP_INDEX_14_I = 784
        NV_DCS_TX_BURST_RAMP_UP_INDEX_15_I = 785
        NV_DCS_TX_BURST_RAMP_DOWN_INDEX_00_I = 786
        NV_DCS_TX_BURST_RAMP_DOWN_INDEX_01_I = 787
        NV_DCS_TX_BURST_RAMP_DOWN_INDEX_02_I = 788
        NV_DCS_TX_BURST_RAMP_DOWN_INDEX_03_I = 789
        NV_DCS_TX_BURST_RAMP_DOWN_INDEX_04_I = 790
        NV_DCS_TX_BURST_RAMP_DOWN_INDEX_05_I = 791
        NV_DCS_TX_BURST_RAMP_DOWN_INDEX_06_I = 792
        NV_DCS_TX_BURST_RAMP_DOWN_INDEX_07_I = 793
        NV_DCS_TX_BURST_RAMP_DOWN_INDEX_08_I = 794
        NV_DCS_TX_BURST_RAMP_DOWN_INDEX_09_I = 795
        NV_DCS_TX_BURST_RAMP_DOWN_INDEX_10_I = 796
        NV_DCS_TX_BURST_RAMP_DOWN_INDEX_11_I = 797
        NV_DCS_TX_BURST_RAMP_DOWN_INDEX_12_I = 798
        NV_DCS_TX_BURST_RAMP_DOWN_INDEX_13_I = 799
        NV_DCS_TX_BURST_RAMP_DOWN_INDEX_14_I = 800
        NV_DCS_TX_BURST_RAMP_DOWN_INDEX_15_I = 801
        NV_GSM_PA_GAIN_SLOPE_I = 802
        NV_DCS_PA_GAIN_SLOPE_I = 803
        NV_GSM_TX_FREQ_COMP_I = 804
        NV_DCS_TX_FREQ_COMP_I = 805
        NV_GSM_VBATT_HI_PA_COMP_I = 806
        NV_GSM_VBATT_LO_PA_COMP_I = 807
        NV_DCS_VBATT_HI_PA_COMP_I = 808
        NV_DCS_VBATT_LO_PA_COMP_I = 809
        NV_VBATT_3200_MV_ADC_I = 810
        NV_VBATT_3700_MV_ADC_I = 811
        NV_VBATT_4200_MV_ADC_I = 812
        NV_GSM_PRECHARGE_I = 813
        NV_DCS_PRECHARGE_I = 814
        NV_GSM_PRECHARGE_DUR_I = 815
        NV_DCS_PRECHARGE_DUR_I = 816
        NV_DIGITAL_PLL_LOCK_TIMER_I = 817
        NV_HDR_RX_DIVERSITY_CTRL_I = 818
        NV_GSM_PA_START_TIME_OFFSET_I = 819
        NV_GSM_PA_STOP_TIME_OFFSET_I = 820
        NV_DCS_PA_START_TIME_OFFSET_I = 821
        NV_DCS_PA_STOP_TIME_OFFSET_I = 822
        NV_GPS1_PRIVACY_I = 823
        NV_GPS1_NET_ACCESS_I = 824
        NV_GPS1_CELLBASED_SMS_I = 825
        NV_GPS1_TELESERVICE_ID_I = 826
        NV_HDRRUP_SRCH_PARAMS_I = 827
        NV_DFM_LNA_BYPASS_TIMER_I = 828
        NV_DFM_LNA_NONBYPASS_TIMER_I = 829
        NV_SMS_CFG_ROUTING_I = 830
        NV_GPS1_NET_DBM_SIZE_I = 831
        NV_HDR_DO_NOT_DISTURB_I = 832
        NV_CDMA_TX_GAIN_ATTEN_LIMIT_I = 833
        NV_PCS_TX_GAIN_ATTEN_LIMIT_I = 834
        NV_AMPS_TX_GAIN_ATTEN_LIMIT_I = 835
        NV_GPS_TX_GAIN_ATTEN_LIMIT_I = 836
        NV_CDMA_IM2_TRANSCONDUCTOR_VALUE_I = 837
        NV_PCS_IM2_TRANSCONDUCTOR_VALUE_I = 838
        NV_LNA_NON_BYPASS_TIMER_0_I = 839
        NV_LNA_NON_BYPASS_TIMER_1_I = 840
        NV_LNA_NON_BYPASS_TIMER_2_I = 841
        NV_LNA_NON_BYPASS_TIMER_3_I = 842
        NV_LNA_BYPASS_TIMER_0_I = 843
        NV_LNA_BYPASS_TIMER_1_I = 844
        NV_LNA_BYPASS_TIMER_2_I = 845
        NV_LNA_BYPASS_TIMER_3_I = 846
        NV_SMS_CD_PARMS_I = 847
        NV_ACQ_ORDER_PREF_I = 848
        NV_NET_SEL_MODE_PREF_I = 849
        NV_SERVICE_DOMAIN_PREF_I = 850
        NV_PPP_AUTHENTICATION_I = 851
        NV_APN_NAME_I = 852
        NV_EQUIVALENT_PLMN_LIST_I = 853
        NV_DS_MIP_DMU_PKOID_I = 854
        NV_RTRE_CONFIG_I = 855
        NV_WCDMA_VGA_GAIN_OFFSET_I = 856
        NV_WCDMA_VGA_GAIN_OFFSET_VS_FREQ_I = 857
        NV_WCDMA_VGA_GAIN_OFFSET_VS_TEMP_I = 858
        NV_WCDMA_LNA_RANGE_RISE_2_I = 859
        NV_WCDMA_LNA_RANGE_RISE_3_I = 860
        NV_WCDMA_LNA_RANGE_FALL_2_I = 861
        NV_WCDMA_LNA_RANGE_FALL_3_I = 862
        NV_WCDMA_IM_LEVEL_2_I = 863
        NV_WCDMA_IM_LEVEL_3_I = 864
        NV_WCDMA_LNA_RANGE_OFFSET_2_I = 865
        NV_WCDMA_LNA_RANGE_OFFSET_3_I = 866
        NV_WCDMA_LNA_OFFSET_VS_FREQ_2_I = 867
        NV_WCDMA_LNA_OFFSET_VS_FREQ_3_I = 868
        NV_WCDMA_IM2_I_VALUE_I = 869
        NV_WCDMA_IM2_Q_VALUE_I = 870
        NV_WCDMA_IM2_TRANSCONDUCTOR_VALUE_I = 871
        NV_WCDMA_RX_AGC_MIN_2_I = 872
        NV_WCDMA_RX_AGC_MIN_3_I = 873
        NV_WCDMA_VBATT_I = 874
        NV_WCDMA_THERM_I = 875
        NV_WCDMA_MAX_TX_POWER_I = 876
        NV_FM_PA_MAC_HIGH_I = 877
        NV_CDMA_DYNAMIC_RANGE_I = 878
        NV_CDMA_MIN_RX_RSSI_I = 879
        NV_RRC_INTEGRITY_ENABLED_I = 880
        NV_RRC_CIPHERING_ENABLED_I = 881
        NV_RRC_FAKE_SECURITY_ENABLED_I = 882
        NV_CDMA_POWERUP_REG_PERFORMED_I = 883
        NV_TX_WARMUP_I = 884
        NV_LAST_TX_DATA_COUNT_I = 885
        NV_LAST_RX_DATA_COUNT_I = 886
        NV_TOTAL_TX_DATA_COUNT_I = 887
        NV_TOTAL_RX_DATA_COUNT_I = 888
        NV_DS_MIP_DMU_MN_AUTH_I = 889
        NV_USB_PRODUCT_ID_OFFSET_I = 890
        NV_AVCD_CALL_DURATION_I = 891
        NV_AVCD_TIME_BETWEEN_CALLS_I = 892
        NV_AVCD_NUMBER_OF_CALLS_I = 893
        NV_AVCD_SO_I = 894
        NV_WCDMA_OUT_OF_SERVICE_THRESH_I = 895
        NV_UIM_FIRST_INST_CLASS_I = 896
        NV_HDRRUP_OVERRIDE_ALLOWED_I = 897
        NV_JCDMA_M511_MODE_I = 898
        NV_JCDMA_M512_MODE_I = 899
        NV_JCDMA_M513_MODE_I = 900
        NV_BAND_PREF_16_31 = 946
        NV_C1_CDMA_LNA_OFFSET_I = 948
        NV_C1_CDMA_LNA_OFFSET_VS_FREQ_I = 949
        NV_C1_PCS_LNA_OFFSET_I = 950
        NV_C1_PCS_LNA_OFFSET_VS_FREQ_I = 951
        NV_C1_CDMA_LNA_2_OFFSET_I = 952
        NV_C1_CDMA_LNA_2_OFFSET_VS_FREQ_I = 953
        NV_C1_PCS_LNA_2_OFFSET_I = 954
        NV_C1_PCS_LNA_2_OFFSET_VS_FREQ_I = 955
        NV_C1_CDMA_LNA_3_OFFSET_I = 956
        NV_C1_CDMA_LNA_3_OFFSET_VS_FREQ_I = 957
        NV_C1_PCS_LNA_3_OFFSET_I = 958
        NV_C1_PCS_LNA_3_OFFSET_VS_FREQ_I = 959
        NV_C1_CDMA_LNA_4_OFFSET_I = 960
        NV_C1_CDMA_LNA_4_OFFSET_VS_FREQ_I = 961
        NV_C1_PCS_LNA_4_OFFSET_I = 962
        NV_C1_PCS_LNA_4_OFFSET_VS_FREQ_I = 963
        NV_C1_CDMA_VGA_GAIN_OFFSET_I = 974
        NV_C1_CDMA_VGA_GAIN_OFFSET_VS_FREQ_I = 975
        NV_C1_CDMA_VGA_GAIN_OFFSET_VS_TEMP_I = 976
        NV_C1_PCS_VGA_GAIN_OFFSET_I = 977
        NV_C1_PCS_VGA_GAIN_OFFSET_VS_FREQ_I = 978
        NV_C1_PCS_VGA_GAIN_OFFSET_VS_TEMP_I = 979
        NV_C1_DIGITAL_MIS_COMP_A_OFFSET_I = 980
        NV_C1_DIGITAL_MIS_COMP_B_OFFSET_I = 982
        NV_CDMA_RX_DIVERSITY_CTRL_I = 1018
        NV_C1_CDMA_IM2_Q_VALUE_I = 1020
        NV_C1_PCS_IM2_Q_VALUE_I = 1021
        NV_C1_CDMA_IM2_I_VALUE_I = 1022
        NV_C1_PCS_IM2_I_VALUE_I = 1023
        NV_C1_CDMA_IM2_TRANSCONDUCTOR_VALUE_I = 1024
        NV_C1_PCS_IM2_TRANSCONDUCTOR_VALUE_I = 1025
        NV_GPS_RF_CONFIG_I = 1032
        NV_C1_CDMA_LNA_1_RISE_I = 1033
        NV_C1_CDMA_LNA_2_RISE_I = 1034
        NV_C1_CDMA_LNA_3_RISE_I = 1035
        NV_C1_CDMA_LNA_4_RISE_I = 1036
        NV_C1_PCS_LNA_1_RISE_I = 1037
        NV_C1_PCS_LNA_2_RISE_I = 1038
        NV_C1_PCS_LNA_3_RISE_I = 1039
        NV_C1_PCS_LNA_4_RISE_I = 1040
        NV_C1_CDMA_LNA_1_FALL_I = 1041
        NV_C1_CDMA_LNA_2_FALL_I = 1042
        NV_C1_CDMA_LNA_3_FALL_I = 1043
        NV_C1_CDMA_LNA_4_FALL_I = 1044
        NV_C1_PCS_LNA_1_FALL_I = 1045
        NV_C1_PCS_LNA_2_FALL_I = 1046
        NV_C1_PCS_LNA_3_FALL_I = 1047
        NV_C1_PCS_LNA_4_FALL_I = 1048
        NV_C1_CDMA_IM_LEVEL1_I = 1049
        NV_C1_CDMA_IM_LEVEL2_I = 1050
        NV_C1_CDMA_IM_LEVEL3_I = 1051
        NV_C1_CDMA_IM_LEVEL4_I = 1052
        NV_C1_PCS_IM_LEVEL1_I = 1053
        NV_C1_PCS_IM_LEVEL2_I = 1054
        NV_C1_PCS_IM_LEVEL3_I = 1055
        NV_C1_PCS_IM_LEVEL4_I = 1056
        NV_BC0_ENC_BTF_I = 1734
        NV_BC0_EXP_HDET_VS_AGC_I = 1733
        NV_BC0_HDET_OFF_I = 1731
        NV_BC0_HDET_SPN_I = 1732
        NV_BC0_P1_RISE_FALL_OFF_I = 1736
        NV_BC0_PA_R1_FALL_I = 1726
        NV_BC0_PA_R1_RISE_I = 1725
        NV_BC0_PA_R2_FALL_I = 1728
        NV_BC0_PA_R2_RISE_I = 1727
        NV_BC0_PA_R3_FALL_I = 1730
        NV_BC0_PA_R3_RISE_I = 1729
        NV_BC0_TX_COMP0_I = 1720
        NV_BC0_TX_COMP1_I = 1721
        NV_BC0_TX_COMP2_I = 1722
        NV_BC0_TX_COMP3_I = 1723
        NV_BC0_TX_LIM_VS_FREQ_I = 1724
        NV_BC0_TX_LIM_VS_TEMP_I = 1715
        NV_BC0_TX_LIN_MASTER0_I = 1716
        NV_BC0_TX_LIN_MASTER1_I = 1717
        NV_BC0_TX_LIN_MASTER2_I = 1718
        NV_BC0_TX_LIN_MASTER3_I = 1719
        NV_BC0_VCO_COARSE_TUNE_TABLE_I = 1735
        NV_BC1_ENC_BTF_I = 1645
        NV_BC1_EXP_HDET_VS_AGC_I = 1644
        NV_BC1_HDET_OFF_I = 1642
        NV_BC1_HDET_SPN_I = 1643
        NV_BC1_P1_RISE_FALL_OFF_I = 1647
        NV_BC1_PA_R1_FALL_I = 1637
        NV_BC1_PA_R1_RISE_I = 1636
        NV_BC1_PA_R2_FALL_I = 1639
        NV_BC1_PA_R2_RISE_I = 1638
        NV_BC1_PA_R3_FALL_I = 1641
        NV_BC1_PA_R3_RISE_I = 1640
        NV_BC1_TX_COMP0_I = 1631
        NV_BC1_TX_COMP1_I = 1632
        NV_BC1_TX_COMP2_I = 1633
        NV_BC1_TX_COMP3_I = 1634
        NV_BC1_TX_LIM_VS_FREQ_I = 1635
        NV_BC1_TX_LIM_VS_TEMP_I = 1626
        NV_BC1_TX_LIN_MASTER0_I = 1627
        NV_BC1_TX_LIN_MASTER1_I = 1628
        NV_BC1_TX_LIN_MASTER2_I = 1629
        NV_BC1_TX_LIN_MASTER3_I = 1630
        NV_BC1_VCO_COARSE_TUNE_TABLE_I = 1646
        NV_BC3_ENC_BTF_I = 1567
        NV_BC3_EXP_HDET_VS_AGC_I = 1566
        NV_BC3_HDET_OFF_I = 1564
        NV_BC3_HDET_SPN_I = 1565
        NV_BC3_P1_RISE_FALL_OFF_I = 1569
        NV_BC3_PA_R1_FALL_I = 1559
        NV_BC3_PA_R1_RISE_I = 1558
        NV_BC3_PA_R2_FALL_I = 1561
        NV_BC3_PA_R2_RISE_I = 1560
        NV_BC3_PA_R3_FALL_I = 1563
        NV_BC3_PA_R3_RISE_I = 1562
        NV_BC3_TX_COMP0_I = 1552
        NV_BC3_TX_COMP1_I = 1553
        NV_BC3_TX_COMP2_I = 1554
        NV_BC3_TX_COMP3_I = 1555
        NV_BC3_TX_LIM_VS_FREQ_I = 1557
        NV_BC3_TX_LIM_VS_TEMP_I = 1547
        NV_BC3_TX_LIN_MASTER0_I = 1548
        NV_BC3_TX_LIN_MASTER1_I = 1549
        NV_BC3_TX_LIN_MASTER2_I = 1550
        NV_BC3_TX_LIN_MASTER3_I = 1551
        NV_BC3_VCO_COARSE_TUNE_TABLE_I = 1568
        NV_BC4_ENC_BTF_I = 1488
        NV_BC4_EXP_HDET_VS_AGC_I = 1487
        NV_BC4_HDET_OFF_I = 1485
        NV_BC4_HDET_SPN_I = 1486
        NV_BC4_P1_RISE_FALL_OFF_I = 1490
        NV_BC4_PA_R1_FALL_I = 1480
        NV_BC4_PA_R1_RISE_I = 1479
        NV_BC4_PA_R2_FALL_I = 1482
        NV_BC4_PA_R2_RISE_I = 1481
        NV_BC4_PA_R3_FALL_I = 1484
        NV_BC4_PA_R3_RISE_I = 1483
        NV_BC4_TX_COMP0_I = 1474
        NV_BC4_TX_COMP1_I = 1475
        NV_BC4_TX_COMP2_I = 1476
        NV_BC4_TX_COMP3_I = 1477
        NV_BC4_TX_LIM_VS_FREQ_I = 1478
        NV_BC4_TX_LIM_VS_TEMP_I = 1469
        NV_BC4_TX_LIN_MASTER0_I = 1470
        NV_BC4_TX_LIN_MASTER1_I = 1471
        NV_BC4_TX_LIN_MASTER2_I = 1472
        NV_BC4_TX_LIN_MASTER3_I = 1473
        NV_BC4_VCO_COARSE_TUNE_TABLE_I = 1489
        NV_BC5_ENC_BTF_I = 1410
        NV_BC5_EXP_HDET_VS_AGC_I = 1409
        NV_BC5_HDET_OFF_I = 1407
        NV_BC5_HDET_SPN_I = 1408
        NV_BC5_P1_RISE_FALL_OFF_I = 1412
        NV_BC5_PA_R1_FALL_I = 1402
        NV_BC5_PA_R1_RISE_I = 1401
        NV_BC5_PA_R2_FALL_I = 1404
        NV_BC5_PA_R2_RISE_I = 1403
        NV_BC5_PA_R3_FALL_I = 1406
        NV_BC5_PA_R3_RISE_I = 1405
        NV_BC5_TX_COMP0_I = 1396
        NV_BC5_TX_COMP1_I = 1397
        NV_BC5_TX_COMP2_I = 1398
        NV_BC5_TX_COMP3_I = 1399
        NV_BC5_TX_LIM_VS_FREQ_I = 1400
        NV_BC5_TX_LIM_VS_TEMP_I = 1391
        NV_BC5_TX_LIN_MASTER0_I = 1392
        NV_BC5_TX_LIN_MASTER1_I = 1393
        NV_BC5_TX_LIN_MASTER2_I = 1394
        NV_BC5_TX_LIN_MASTER3_I = 1395
        NV_BC5_VCO_COARSE_TUNE_TABLE_I = 1411
        NV_BC6_ENC_BTF_I = 1240
        NV_BC6_EXP_HDET_VS_AGC_I = 1217
        NV_BC6_HDET_OFF_I = 1218
        NV_BC6_HDET_SPN_I = 1219
        NV_BC6_LNA_1_FALL_I = 1224
        NV_BC6_LNA_1_RISE_I = 1223
        NV_BC6_LNA_2_FALL_I = 1228
        NV_BC6_LNA_2_RISE_I = 1227
        NV_BC6_LNA_3_FALL_I = 1242
        NV_BC6_LNA_3_OFFSET_I = 1244
        NV_BC6_LNA_3_RISE_I = 1243
        NV_BC6_LNA_4_FALL_I = 1247
        NV_BC6_LNA_4_RISE_I = 1248
        NV_BC6_LNA_RANGE_12_OFFSET_I = 1229
        NV_BC6_LNA_RANGE_POL_I = 1222
        NV_BC6_P1_RISE_FALL_OFF_I = 1261
        NV_BC6_PA_R1_FALL_I = 1221
        NV_BC6_PA_R1_RISE_I = 1220
        NV_BC6_PA_R2_FALL_I = 1356
        NV_BC6_PA_R2_RISE_I = 1355
        NV_BC6_PA_R3_FALL_I = 1358
        NV_BC6_PA_R3_RISE_I = 1357
        NV_BC6_TX_COMP0_I = 1214
        NV_BC6_TX_COMP1_I = 1215
        NV_BC6_TX_COMP2_I = 1353
        NV_BC6_TX_COMP3_I = 1354
        NV_BC6_TX_LIM_VS_FREQ_I = 1216
        NV_BC6_TX_LIM_VS_TEMP_I = 1210
        NV_BC6_TX_LIN_MASTER0_I = 1212
        NV_BC6_TX_LIN_MASTER1_I = 1213
        NV_BC6_TX_LIN_MASTER2_I = 1351
        NV_BC6_TX_LIN_MASTER3_I = 1352
        NV_BC6_VCO_COARSE_TUNE_TABLE_I = 1272
        NV_BC6_GPS1_RF_DELAY_I = 1349
        NV_BC5_GPS1_RF_DELAY_I = 1389
        NV_BC4_GPS1_RF_DELAY_I = 1467
        NV_BC3_GPS1_RF_DELAY_I = 1545
        NV_BC1_GPS1_RF_DELAY_I = 1624
        NV_BC0_GPS1_RF_DELAY_I = 1713
        NV_C0_BC0_IM_LEVEL1_I = 1760
        NV_C0_BC0_IM_LEVEL2_I = 1761
        NV_C0_BC0_IM_LEVEL3_I = 1762
        NV_C0_BC0_IM_LEVEL4_I = 1763
        NV_C0_BC0_IM2_I_VALUE_I = 1747
        NV_C0_BC0_IM2_Q_VALUE_I = 1748
        NV_C0_BC0_IM2_TRANSCONDUCTOR_VALUE_I = 1751
        NV_C0_BC0_LNA_1_FALL_I = 1753
        NV_C0_BC0_LNA_1_OFFSET_I = 1743
        NV_C0_BC0_LNA_1_OFFSET_VS_FREQ_I = 1739
        NV_C0_BC0_LNA_1_RISE_I = 1752
        NV_C0_BC0_LNA_2_FALL_I = 1755
        NV_C0_BC0_LNA_2_OFFSET_I = 1744
        NV_C0_BC0_LNA_2_OFFSET_VS_FREQ_I = 1740
        NV_C0_BC0_LNA_2_RISE_I = 1754
        NV_C0_BC0_LNA_3_FALL_I = 1757
        NV_C0_BC0_LNA_3_OFFSET_I = 1745
        NV_C0_BC0_LNA_3_OFFSET_VS_FREQ_I = 1741
        NV_C0_BC0_LNA_3_RISE_I = 1756
        NV_C0_BC0_LNA_4_FALL_I = 1759
        NV_C0_BC0_LNA_4_OFFSET_I = 1746
        NV_C0_BC0_LNA_4_OFFSET_VS_FREQ_I = 1742
        NV_C0_BC0_LNA_4_RISE_I = 1758
        NV_C0_BC0_TX_CAL_CHAN_I = 1737
        NV_C0_BC0_RX_CAL_CHAN_I = 1738
        NV_C0_BC0_VGA_GAIN_OFFSET_I = 1749
        NV_C0_BC0_VGA_GAIN_OFFSET_VS_FREQ_I = 1750
        NV_C0_BC1_IM_LEVEL1_I = 1681
        NV_C0_BC1_IM_LEVEL2_I = 1682
        NV_C0_BC1_IM_LEVEL3_I = 1683
        NV_C0_BC1_IM_LEVEL4_I = 1684
        NV_C0_BC1_IM2_I_VALUE_I = 1668
        NV_C0_BC1_IM2_Q_VALUE_I = 1669
        NV_C0_BC1_IM2_TRANSCONDUCTOR_VALUE_I = 1672
        NV_C0_BC1_LNA_1_FALL_I = 1674
        NV_C0_BC1_LNA_1_OFFSET_I = 1654
        NV_C0_BC1_LNA_1_OFFSET_VS_FREQ_I = 1650
        NV_C0_BC1_LNA_1_RISE_I = 1673
        NV_C0_BC1_LNA_2_FALL_I = 1676
        NV_C0_BC1_LNA_2_OFFSET_I = 1655
        NV_C0_BC1_LNA_2_OFFSET_VS_FREQ_I = 1651
        NV_C0_BC1_LNA_2_RISE_I = 1675
        NV_C0_BC1_LNA_3_FALL_I = 1678
        NV_C0_BC1_LNA_3_OFFSET_I = 1666
        NV_C0_BC1_LNA_3_OFFSET_VS_FREQ_I = 1652
        NV_C0_BC1_LNA_3_RISE_I = 1677
        NV_C0_BC1_LNA_4_FALL_I = 1680
        NV_C0_BC1_LNA_4_OFFSET_I = 1667
        NV_C0_BC1_LNA_4_OFFSET_VS_FREQ_I = 1653
        NV_C0_BC1_LNA_4_RISE_I = 1679
        NV_C0_BC1_TX_CAL_CHAN_I = 1648
        NV_C0_BC1_RX_CAL_CHAN_I = 1649
        NV_C0_BC1_VGA_GAIN_OFFSET_I = 1670
        NV_C0_BC1_VGA_GAIN_OFFSET_VS_FREQ_I = 1671
        NV_C0_BC3__VS_FREQ_I = 1572
        NV_C0_BC3_IM_LEVEL1_I = 1593
        NV_C0_BC3_IM_LEVEL2_I = 1594
        NV_C0_BC3_IM_LEVEL3_I = 1595
        NV_C0_BC3_IM_LEVEL4_I = 1596
        NV_C0_BC3_IM2_I_VALUE_I = 1580
        NV_C0_BC3_IM2_Q_VALUE_I = 1581
        NV_C0_BC3_IM2_TRANSCONDUCTOR_VALUE_I = 1584
        NV_C0_BC3_LNA_1_FALL_I = 1586
        NV_C0_BC3_LNA_1_OFFSET_I = 1576
        NV_C0_BC3_LNA_1_RISE_I = 1585
        NV_C0_BC3_LNA_2_FALL_I = 1588
        NV_C0_BC3_LNA_2_OFFSET_I = 1577
        NV_C0_BC3_LNA_2_OFFSET_VS_FREQ_I = 1573
        NV_C0_BC3_LNA_2_RISE_I = 1587
        NV_C0_BC3_LNA_3_FALL_I = 1590
        NV_C0_BC3_LNA_3_OFFSET_I = 1578
        NV_C0_BC3_LNA_3_OFFSET_VS_FREQ_I = 1574
        NV_C0_BC3_LNA_3_RISE_I = 1589
        NV_C0_BC3_LNA_4_FALL_I = 1592
        NV_C0_BC3_LNA_4_OFFSET_I = 1579
        NV_C0_BC3_LNA_4_OFFSET_VS_FREQ_I = 1575
        NV_C0_BC3_LNA_4_RISE_I = 1591
        NV_C0_BC3_TX_CAL_CHAN_I = 1570
        NV_C0_BC3_RX_CAL_CHAN_I = 1571
        NV_C0_BC3_VGA_GAIN_OFFSET_I = 1582
        NV_C0_BC3_VGA_GAIN_OFFSET_VS_FREQ_I = 1583
        NV_C0_BC4__VS_FREQ_I = 1493
        NV_C0_BC4_IM_LEVEL1_I = 1514
        NV_C0_BC4_IM_LEVEL2_I = 1515
        NV_C0_BC4_IM_LEVEL3_I = 1516
        NV_C0_BC4_IM_LEVEL4_I = 1517
        NV_C0_BC4_IM2_I_VALUE_I = 1501
        NV_C0_BC4_IM2_Q_VALUE_I = 1502
        NV_C0_BC4_IM2_TRANSCONDUCTOR_VALUE_I = 1505
        NV_C0_BC4_LNA_1_FALL_I = 1507
        NV_C0_BC4_LNA_1_OFFSET_I = 1497
        NV_C0_BC4_LNA_1_RISE_I = 1506
        NV_C0_BC4_LNA_2_FALL_I = 1509
        NV_C0_BC4_LNA_2_OFFSET_I = 1498
        NV_C0_BC4_LNA_2_OFFSET_VS_FREQ_I = 1494
        NV_C0_BC4_LNA_2_RISE_I = 1508
        NV_C0_BC4_LNA_3_FALL_I = 1511
        NV_C0_BC4_LNA_3_OFFSET_I = 1499
        NV_C0_BC4_LNA_3_OFFSET_VS_FREQ_I = 1495
        NV_C0_BC4_LNA_3_RISE_I = 1510
        NV_C0_BC4_LNA_4_FALL_I = 1513
        NV_C0_BC4_LNA_4_OFFSET_I = 1500
        NV_C0_BC4_LNA_4_OFFSET_VS_FREQ_I = 1496
        NV_C0_BC4_LNA_4_RISE_I = 1512
        NV_C0_BC4_TX_CAL_CHAN_I = 1491
        NV_C0_BC4_RX_CAL_CHAN_I = 1492
        NV_C0_BC4_VGA_GAIN_OFFSET_I = 1503
        NV_C0_BC4_VGA_GAIN_OFFSET_VS_FREQ_I = 1504
        NV_C0_BC5_IM_LEVEL1_I = 1436
        NV_C0_BC5_IM_LEVEL2_I = 1437
        NV_C0_BC5_IM_LEVEL3_I = 1438
        NV_C0_BC5_IM_LEVEL4_I = 1439
        NV_C0_BC5_IM2_I_VALUE_I = 1423
        NV_C0_BC5_IM2_Q_VALUE_I = 1424
        NV_C0_BC5_IM2_TRANSCONDUCTOR_VALUE_I = 1427
        NV_C0_BC5_LNA_1_FALL_I = 1429
        NV_C0_BC5_LNA_1_OFFSET_I = 1419
        NV_C0_BC5_LNA_1_OFFSET_VS_FREQ_I = 1415
        NV_C0_BC5_LNA_1_RISE_I = 1428
        NV_C0_BC5_LNA_2_FALL_I = 1431
        NV_C0_BC5_LNA_2_OFFSET_I = 1420
        NV_C0_BC5_LNA_2_OFFSET_VS_FREQ_I = 1416
        NV_C0_BC5_LNA_2_RISE_I = 1430
        NV_C0_BC5_LNA_3_FALL_I = 1433
        NV_C0_BC5_LNA_3_OFFSET_I = 1421
        NV_C0_BC5_LNA_3_OFFSET_VS_FREQ_I = 1417
        NV_C0_BC5_LNA_3_RISE_I = 1432
        NV_C0_BC5_LNA_4_FALL_I = 1435
        NV_C0_BC5_LNA_4_OFFSET_I = 1422
        NV_C0_BC5_LNA_4_OFFSET_VS_FREQ_I = 1418
        NV_C0_BC5_LNA_4_RISE_I = 1434
        NV_C0_BC5_TX_CAL_CHAN_I = 1413
        NV_C0_BC5_RX_CAL_CHAN_I = 1414
        NV_C0_BC5_VGA_GAIN_OFFSET_I = 1425
        NV_C0_BC5_VGA_GAIN_OFFSET_VS_FREQ_I = 1426
        NV_C0_BC6_DIGITAL_MIS_COMP_A_OFFSET_I = 1266
        NV_C0_BC6_DIGITAL_MIS_COMP_B_OFFSET_I = 1268
        NV_C0_BC6_IM_LEVEL1_I = 1230
        NV_C0_BC6_IM_LEVEL2_I = 1231
        NV_C0_BC6_IM_LEVEL3_I = 1232
        NV_C0_BC6_IM_LEVEL4_I = 1233
        NV_C0_BC6_IM2_I_VALUE_I = 1251
        NV_C0_BC6_IM2_Q_VALUE_I = 1253
        NV_C0_BC6_IM2_TRANSCONDUCTOR_VALUE_I = 1270
        NV_C0_BC6_LNA_1_FALL_I = 1364
        NV_C0_BC6_LNA_1_OFFSET_I = 1360
        NV_C0_BC6_LNA_1_OFFSET_VS_FREQ_I = 1234
        NV_C0_BC6_LNA_1_RISE_I = 1363
        NV_C0_BC6_LNA_2_FALL_I = 1366
        NV_C0_BC6_LNA_2_OFFSET_I = 1361
        NV_C0_BC6_LNA_2_OFFSET_VS_FREQ_I = 1359
        NV_C0_BC6_LNA_2_RISE_I = 1365
        NV_C0_BC6_LNA_3_FALL_I = 1368
        NV_C0_BC6_LNA_3_OFFSET_I = 1362
        NV_C0_BC6_LNA_3_OFFSET_VS_FREQ_I = 1245
        NV_C0_BC6_LNA_3_RISE_I = 1367
        NV_C0_BC6_LNA_4_FALL_I = 1370
        NV_C0_BC6_LNA_4_OFFSET_I = 1249
        NV_C0_BC6_LNA_4_OFFSET_VS_FREQ_I = 1262
        NV_C0_BC6_LNA_4_RISE_I = 1369
        NV_C0_BC6_LNA_RANGE_OFFSET_I = 1225
        NV_C0_BC6_P1_RISE_FALL_OFFSET_I = 1264
        NV_C0_BC6_TX_CAL_CHAN_I = 1306
        NV_C0_BC6_RX_CAL_CHAN_I = 1211
        NV_C0_BC6_VGA_GAIN_OFFSET_I = 1255
        NV_C0_BC6_VGA_GAIN_OFFSET_VS_FREQ_I = 1257
        NV_C0_BC6_VGA_GAIN_OFFSET_VS_TEMP_I = 1259
        NV_C1_BC0_IM_LEVEL1_I = 1787
        NV_C1_BC0_IM_LEVEL2_I = 1788
        NV_C1_BC0_IM_LEVEL3_I = 1789
        NV_C1_BC0_IM_LEVEL4_I = 1790
        NV_C1_BC0_IM2_I_VALUE_I = 1774
        NV_C1_BC0_IM2_Q_VALUE_I = 1775
        NV_C1_BC0_IM2_TRANSCONDUCTOR_VALUE_I = 1778
        NV_C1_BC0_LNA_1_FALL_I = 1780
        NV_C1_BC0_LNA_1_OFFSET_I = 1770
        NV_C1_BC0_LNA_1_OFFSET_VS_FREQ_I = 1766
        NV_C1_BC0_LNA_1_RISE_I = 1779
        NV_C1_BC0_LNA_2_FALL_I = 1782
        NV_C1_BC0_LNA_2_OFFSET_I = 1771
        NV_C1_BC0_LNA_2_OFFSET_VS_FREQ_I = 1767
        NV_C1_BC0_LNA_2_RISE_I = 1781
        NV_C1_BC0_LNA_3_FALL_I = 1784
        NV_C1_BC0_LNA_3_OFFSET_I = 1772
        NV_C1_BC0_LNA_3_OFFSET_VS_FREQ_I = 1768
        NV_C1_BC0_LNA_3_RISE_I = 1783
        NV_C1_BC0_LNA_4_FALL_I = 1786
        NV_C1_BC0_LNA_4_OFFSET_I = 1773
        NV_C1_BC0_LNA_4_OFFSET_VS_FREQ_I = 1769
        NV_C1_BC0_LNA_4_RISE_I = 1785
        NV_C1_BC0_TX_CAL_CHAN_I = 1764
        NV_C1_BC0_RX_CAL_CHAN_I = 1765
        NV_C1_BC0_VGA_GAIN_OFFSET_I = 1776
        NV_C1_BC0_VGA_GAIN_OFFSET_VS_FREQ_I = 1777
        NV_C1_BC1_IM_LEVEL1_I = 1709
        NV_C1_BC1_IM_LEVEL2_I = 1710
        NV_C1_BC1_IM_LEVEL3_I = 1711
        NV_C1_BC1_IM_LEVEL4_I = 1712
        NV_C1_BC1_IM2_I_VALUE_I = 1696
        NV_C1_BC1_IM2_Q_VALUE_I = 1697
        NV_C1_BC1_IM2_TRANSCONDUCTOR_VALUE_I = 1700
        NV_C1_BC1_LNA_1_FALL_I = 1702
        NV_C1_BC1_LNA_1_OFFSET_I = 1692
        NV_C1_BC1_LNA_1_OFFSET_VS_FREQ_I = 1687
        NV_C1_BC1_LNA_1_RISE_I = 1701
        NV_C1_BC1_LNA_2_FALL_I = 1704
        NV_C1_BC1_LNA_2_OFFSET_I = 1693
        NV_C1_BC1_LNA_2_OFFSET_VS_FREQ_I = 1689
        NV_C1_BC1_LNA_2_RISE_I = 1703
        NV_C1_BC1_LNA_3_FALL_I = 1706
        NV_C1_BC1_LNA_3_OFFSET_I = 1694
        NV_C1_BC1_LNA_3_OFFSET_VS_FREQ_I = 1690
        NV_C1_BC1_LNA_3_RISE_I = 1705
        NV_C1_BC1_LNA_4_FALL_I = 1708
        NV_C1_BC1_LNA_4_OFFSET_I = 1695
        NV_C1_BC1_LNA_4_OFFSET_VS_FREQ_I = 1691
        NV_C1_BC1_LNA_4_RISE_I = 1707
        NV_C1_BC1_TX_CAL_CHAN_I = 1685
        NV_C1_BC1_RX_CAL_CHAN_I = 1686
        NV_C1_BC1_VGA_GAIN_OFFSET_I = 1698
        NV_C1_BC1_VGA_GAIN_OFFSET_VS_FREQ_I = 1699
        NV_C1_BC3_IM_LEVEL1_I = 1620
        NV_C1_BC3_IM_LEVEL2_I = 1621
        NV_C1_BC3_IM_LEVEL3_I = 1622
        NV_C1_BC3_IM_LEVEL4_I = 1623
        NV_C1_BC3_IM2_I_VALUE_I = 1607
        NV_C1_BC3_IM2_Q_VALUE_I = 1608
        NV_C1_BC3_IM2_TRANSCONDUCTOR_VALUE_I = 1611
        NV_C1_BC3_LNA_1_FALL_I = 1613
        NV_C1_BC3_LNA_1_OFFSET_I = 1603
        NV_C1_BC3_LNA_1_OFFSET_VS_FREQ_I = 1599
        NV_C1_BC3_LNA_1_RISE_I = 1612
        NV_C1_BC3_LNA_2_FALL_I = 1615
        NV_C1_BC3_LNA_2_OFFSET_I = 1604
        NV_C1_BC3_LNA_2_OFFSET_VS_FREQ_I = 1600
        NV_C1_BC3_LNA_2_RISE_I = 1614
        NV_C1_BC3_LNA_3_FALL_I = 1617
        NV_C1_BC3_LNA_3_OFFSET_I = 1605
        NV_C1_BC3_LNA_3_OFFSET_VS_FREQ_I = 1601
        NV_C1_BC3_LNA_3_RISE_I = 1616
        NV_C1_BC3_LNA_4_FALL_I = 1619
        NV_C1_BC3_LNA_4_OFFSET_I = 1606
        NV_C1_BC3_LNA_4_OFFSET_VS_FREQ_I = 1602
        NV_C1_BC3_LNA_4_RISE_I = 1618
        NV_C1_BC3_TX_CAL_CHAN_I = 1597
        NV_C1_BC3_RX_CAL_CHAN_I = 1598
        NV_C1_BC3_VGA_GAIN_OFFSET_I = 1609
        NV_C1_BC3_VGA_GAIN_OFFSET_VS_FREQ_I = 1610
        NV_C1_BC4_IM_LEVEL1_I = 1541
        NV_C1_BC4_IM_LEVEL2_I = 1542
        NV_C1_BC4_IM_LEVEL3_I = 1543
        NV_C1_BC4_IM_LEVEL4_I = 1544
        NV_C1_BC4_IM2_I_VALUE_I = 1528
        NV_C1_BC4_IM2_Q_VALUE_I = 1529
        NV_C1_BC4_IM2_TRANSCONDUCTOR_VALUE_I = 1532
        NV_C1_BC4_LNA_1_FALL_I = 1534
        NV_C1_BC4_LNA_1_OFFSET_I = 1524
        NV_C1_BC4_LNA_1_OFFSET_VS_FREQ_I = 1520
        NV_C1_BC4_LNA_1_RISE_I = 1533
        NV_C1_BC4_LNA_2_FALL_I = 1536
        NV_C1_BC4_LNA_2_OFFSET_I = 1525
        NV_C1_BC4_LNA_2_OFFSET_VS_FREQ_I = 1521
        NV_C1_BC4_LNA_2_RISE_I = 1535
        NV_C1_BC4_LNA_3_FALL_I = 1538
        NV_C1_BC4_LNA_3_OFFSET_I = 1526
        NV_C1_BC4_LNA_3_OFFSET_VS_FREQ_I = 1522
        NV_C1_BC4_LNA_3_RISE_I = 1537
        NV_C1_BC4_LNA_4_FALL_I = 1540
        NV_C1_BC4_LNA_4_OFFSET_I = 1527
        NV_C1_BC4_LNA_4_OFFSET_VS_FREQ_I = 1523
        NV_C1_BC4_LNA_4_RISE_I = 1539
        NV_C1_BC4_TX_CAL_CHAN_I = 1518
        NV_C1_BC4_RX_CAL_CHAN_I = 1519
        NV_C1_BC4_VGA_GAIN_OFFSET_I = 1530
        NV_C1_BC4_VGA_GAIN_OFFSET_VS_FREQ_I = 1531
        NV_C1_BC5_IM_LEVEL1_I = 1463
        NV_C1_BC5_IM_LEVEL2_I = 1464
        NV_C1_BC5_IM_LEVEL3_I = 1465
        NV_C1_BC5_IM_LEVEL4_I = 1466
        NV_C1_BC5_IM2_I_VALUE_I = 1450
        NV_C1_BC5_IM2_Q_VALUE_I = 1451
        NV_C1_BC5_IM2_TRANSCONDUCTOR_VALUE_I = 1454
        NV_C1_BC5_LNA_1_FALL_I = 1456
        NV_C1_BC5_LNA_1_OFFSET_I = 1446
        NV_C1_BC5_LNA_1_OFFSET_VS_FREQ_I = 1442
        NV_C1_BC5_LNA_1_RISE_I = 1455
        NV_C1_BC5_LNA_2_FALL_I = 1458
        NV_C1_BC5_LNA_2_OFFSET_I = 1447
        NV_C1_BC5_LNA_2_OFFSET_VS_FREQ_I = 1443
        NV_C1_BC5_LNA_2_RISE_I = 1457
        NV_C1_BC5_LNA_3_FALL_I = 1460
        NV_C1_BC5_LNA_3_OFFSET_I = 1448
        NV_C1_BC5_LNA_3_OFFSET_VS_FREQ_I = 1444
        NV_C1_BC5_LNA_3_RISE_I = 1459
        NV_C1_BC5_LNA_4_FALL_I = 1462
        NV_C1_BC5_LNA_4_OFFSET_I = 1449
        NV_C1_BC5_LNA_4_OFFSET_VS_FREQ_I = 1445
        NV_C1_BC5_LNA_4_RISE_I = 1461
        NV_C1_BC5_TX_CAL_CHAN_I = 1440
        NV_C1_BC5_RX_CAL_CHAN_I = 1441
        NV_C1_BC5_VGA_GAIN_OFFSET_I = 1452
        NV_C1_BC5_VGA_GAIN_OFFSET_VS_FREQ_I = 1453
        NV_C1_BC6_DIGITAL_MIS_COMP_A_OFFSET_I = 1267
        NV_C1_BC6_DIGITAL_MIS_COMP_B_OFFSET_I = 1269
        NV_C1_BC6_IM_LEVEL1_I = 1385
        NV_C1_BC6_IM_LEVEL2_I = 1386
        NV_C1_BC6_IM_LEVEL3_I = 1387
        NV_C1_BC6_IM_LEVEL4_I = 1388
        NV_C1_BC6_IM2_I_VALUE_I = 1252
        NV_C1_BC6_IM2_Q_VALUE_I = 1254
        NV_C1_BC6_IM2_TRANSCONDUCTOR_VALUE_I = 1271
        NV_C1_BC6_LNA_1_FALL_I = 1378
        NV_C1_BC6_LNA_1_OFFSET_I = 1374
        NV_C1_BC6_LNA_1_OFFSET_VS_FREQ_I = 1235
        NV_C1_BC6_LNA_1_RISE_I = 1377
        NV_C1_BC6_LNA_2_FALL_I = 1380
        NV_C1_BC6_LNA_2_OFFSET_I = 1375
        NV_C1_BC6_LNA_2_OFFSET_VS_FREQ_I = 1373
        NV_C1_BC6_LNA_2_RISE_I = 1379
        NV_C1_BC6_LNA_3_FALL_I = 1382
        NV_C1_BC6_LNA_3_OFFSET_I = 1376
        NV_C1_BC6_LNA_3_OFFSET_VS_FREQ_I = 1246
        NV_C1_BC6_LNA_3_RISE_I = 1381
        NV_C1_BC6_LNA_4_FALL_I = 1384
        NV_C1_BC6_LNA_4_OFFSET_I = 1250
        NV_C1_BC6_LNA_4_OFFSET_VS_FREQ_I = 1263
        NV_C1_BC6_LNA_4_RISE_I = 1383
        NV_C1_BC6_LNA_RANGE_OFFSET_I = 1226
        NV_C1_BC6_P1_RISE_FALL_OFFSET_I = 1265
        NV_C1_BC6_TX_CAL_CHAN_I = 1371
        NV_C1_BC6_RX_CAL_CHAN_I = 1372
        NV_C1_BC6_VGA_GAIN_OFFSET_I = 1256
        NV_C1_BC6_VGA_GAIN_OFFSET_VS_FREQ_I = 1258
        NV_C1_BC6_VGA_GAIN_OFFSET_VS_TEMP_I = 1260
        NV_RFR_BB_FILTER_I = 1791
        NV_RFR_IQ_LINE_RESISTOR_I = 1792
        NV_PA_R_MAP_I = 1875
        NV_RF_BC_CONFIG_I = 1877
        NV_RF_HW_CONFIG_I = 1878
        NV_BC0_HDR_IM_FALL_I = 1879
        NV_BC0_HDR_IM_RISE_I = 1880
        NV_BC0_HDR_IM_LEVEL_I = 1890
        NV_CDMA_P1_RISE_FALL_OFF_I = 1891
        NV_PCS_P1_RISE_FALL_OFF_I = 1892
        NV_MEID_I = 1943
        NV_FACTORY_DATA_1_I = 2497
        NV_FACTORY_DATA_2_I = 2498
        NV_FACTORY_DATA_3_I = 2499
        NV_FACTORY_DATA_4_I = 2500
        NV_DS_MIP_RM_NAI = 2825
        NV_MF_700_AGC_VS_FREQ_I = 3370
        NV_MF_HW_CONFIG = 3372
        NV_MF_BAND_CONFIG = 3373
        NV_WCDMA_RX_DIVERSITY_CTRL = 3851
        NV_MF_CHAN_SUPPORT = 4104
        NV_MF_RSSI_CAL_VS_FREQ_0 = 4106
        NV_MF_RSSI_CAL_VS_FREQ_1 = 4107
        NV_MF_RSSI_CAL_VS_FREQ_2 = 4108
        NV_MF_RSSI_CAL_VS_FREQ_3 = 4109
        NV_SEC_CSPRNG_INIT_SEED_I = 4184
        NV_PM_CONFIG = 4257
        NV_HS_USB_CURRENT_COMPOSITION_I = 4526
        NV_WLAN_MAC_ADDRESS_I = 4678
        NV_MF_RSSI_CAL_VS_FREQ_4 = 4720
        NV_MF_RSSI_CAL_VS_FREQ_5 = 4721
        NV_HW_ENTROPY_I = 5045
        NV_CGPS_NMEA_CONFIG_INFO_I = 5047
        RFNV_RF_BC_CONFIG_C2_I = 22131
        RFNV_RF_BC_CONFIG_C3_I = 23387
        RFNV_RF_BC_CONFIG_C4_I = 28775
        RFNV_RF_BC_CONFIG_C5_I = 28776
        NV_MAX_I = 28777
        NV_ITEMS_ENUM_PAD = 32767
    End Enum
    Public Enum nv_stat_enum_type
        NV_DONE_S = 0
        NV_BUSY_S = 1
        NV_BADCMD_S = 2
        NV_FULL_S = 3
        NV_FAIL_S = 4
        NV_NOTACTIVE_S = 5
        NV_BADPARM_S = 6
        NV_READONLY_S = 7
        NV_BADTG_S = 8
        NV_NOMEM_S = 9
        NV_NOTALLOC_S = 10
        NV_STAT_ENUM_PAD = 32767
    End Enum
    Public Enum operatingMode_enum_type
        SYS_OPRT_MODE_PWROFF = 0
        SYS_OPRT_MODE_FTM = 1
        SYS_OPRT_MODE_OFFLINE = 2
        SYS_OPRT_MODE_OFFLINE_AMPS = 3
        SYS_OPRT_MODE_OFFLINE_CDMA = 4
        SYS_OPRT_MODE_ONLINE = 5
        SYS_OPRT_MODE_LPM = 6
        SYS_OPRT_MODE_RESET = 7
        SYS_OPRT_MODE_NET_TEST_GW = 8
        SYS_OPRT_MODE_OFFLINE_IF_NOT_FTM = 9
        SYS_OPRT_MODE_PSEUDO_ONLINE = 10
        SYS_OPRT_MODE_APQ_DIAG_ALIVE = 12
        SYS_OPRT_MODE_APQ_DIAG_NO_RESPONSE = 13
    End Enum
    Public Enum Phone_Operational_Mode
        MODE_POWER_OFF
        MODE_FTM
        MODE_OFFLINE
        MODE_OFFLINE_AMPS
        MODE_OFFLINE_CDMA
        MODE_ONLINE
        MODE_LPM
        MODE_RESET
        MODE_NET_TEST_GW
        MODE_MAX
    End Enum
    Public NotInheritable Class PhoneConstants
        Public Const AutoSearchComPort As Integer = 65535
        Public Const PhoneConnectTimeOutInSec As Integer = 10
        Public Const MaxDiagPktSize As Integer = 4096
        Public Const DefaultRespSize As Integer = 2048
        Public Const RespSize As Integer = 10000
        Public Const NumberOfDemodBitsInOneLogPacket As Integer = 20
        Public Const MaxLogMsgSize As Integer = 4096
        Public Const LOG_NOTHING As Integer = 0
        Public Const LOG_C_HIGH_LEVEL_START As Integer = 512
        Public Const LOG_C_HIGH_LEVEL_STOP As Integer = 16384
        Public Const LOG_IO As Integer = 1
        Public Const LOG_FN As Integer = 2
        Public Const LOG_RET As Integer = 4
        Public Const LOG_INF As Integer = 8
        Public Const LOG_ASYNC As Integer = 8
        Public Const LOG_ERR As Integer = 16
        Public Const LOG_IO_AHDLC As Integer = 32
        Public Const LOG_FN_AHDLC As Integer = 64
        Public Const LOG_RET_AHDLC As Integer = 128
        Public Const LOG_INF_AHDLC As Integer = 256
        Public Const LOG_ERR_AHDLC As Integer = 256
        Public Const LOG_IO_DEV As Integer = 1024
        Public Const LOG_FN_DEV As Integer = 2048
        Public Const LOG_RET_DEV As Integer = 4096
        Public Const LOG_INF_DEV As Integer = 8192
        Public Const LOG_ERR_DEV As Integer = 8192
        Public Const LOG_DEFAULT As Integer = 16927
        Public Const LOG_ALL As Integer = 65535

        Private Sub New()
        End Sub
    End Class
    <Serializable>
    Public Class PhoneException
        Inherits Exception
        Public Sub New()
        End Sub

        Public Sub New(ExceptionMessage As String)
            MyBase.New(ExceptionMessage)
        End Sub

        Public Sub New(ExceptionMessage As String, innerException As Exception)
            MyBase.New(ExceptionMessage, innerException)
        End Sub

        Protected Sub New(info As SerializationInfo, context As StreamingContext)
            MyBase.New(info, context)
        End Sub
    End Class
    Public Class QMSL_Event_Element_Struct
        Public time_length As Byte
        Public time As Byte()
        Public event_id As UShort
        Public payload_len As Byte
        Public payload_data As Byte()
    End Class
    Public Enum QMSL_TimeOutType_Enum
        QMSL_Timeout_General
        QMSL_Timeout_IsPhoneConnected
        QMSL_Timeout_Connect
        QMSL_Timeout_Nonsignaling
        QMSL_Timeout_GSDI
        QMSL_Timeout_CNV
        QMSL_Timeout_CDMA_FreqSweep
        QMSL_Timeout_WriteData
        QMSL_Timeout_ReadData
        QMSL_Timeout_GSDI_Event
        QMSL_Timeout_CGPS_Event
        QMSL_Timeout_Delay_ONLINE_FTM
        QMSL_Timeout_Delay_ONLINE
        QMSL_Timeout_Delay_OFFLINE
        QMSL_Timeout_Delay_GSM_RF_Mode
        QMSL_Timeout_Delay_MediaFLO_StatusCheck
        QMSL_Timeout_ICI_IQ_Data
        QMSL_Timeout_BT_HCI_Response
        QMSL_Timeout_Runtime_Mode_Switching
        QMSL_Timeout_Embedded_Sequencer_Execution
        QMSL_Timeout_SoftwareDownloadActivity
        QMSL_Timeout_ListSizeMax
    End Enum
    Public Structure rfCardElementInfo
        Private tech As String
        Private band As String
        Private device As String
    End Structure
    Public Enum TestCallMode
        PrimaryOnly
        SecondaryOnly
        PrimaryAndSecondary
    End Enum
    Public Structure VidPid_Info
        Public vid As String
        Public pid As String
        Public boot_pid As String
        Public comp0_pid As String
        Public comp1_pid As String
        Public manf_str As String
        Public prod_str As String
        Public valid_flag As Integer
        Public composition As Integer
    End Structure
    Public Enum WCDMA_Bands
        WCDMA_Band_I = 9
        WCDMA_Band_II = 16
        WCDMA_Band_III = 25
        WCDMA_Band_IV = 28
        WCDMA_Band_V = 22
        WCDMA_Band_VIII = 29
        WCDMA_Band_IX = 31
    End Enum
End Namespace
