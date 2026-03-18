Namespace AH_Tools.Unisoc
    Public Class Unisoc_CMD
        Public Enum CmdPktType As UShort
            BSL_PKT_TYPE_MIN = 0US          ' the bottom of the DL packet type range
            ' Link Control
            BSL_CMD_CONNECT = BSL_PKT_TYPE_MIN ' 0x00

            ' Data Download
            BSL_CMD_START_DATA = 1US       ' 0x01 the start flag of the data downloading
            BSL_CMD_MIDST_DATA = 2US       ' 0x02 the midst flag of the data downloading
            BSL_CMD_END_DATA = 3US         ' 0x03 the end flag of the data downloading
            BSL_CMD_EXEC_DATA = 4US        ' 0x04 Execute from a certain address
            ' End of Data Download command

            BSL_CMD_NORMAL_RESET = 5US     ' 0x05 Reset to normal mode
            BSL_CMD_READ_FLASH = 6US       ' 0x06 Read flash content
            BSL_CMD_READ_CHIP_TYPE = 7US   ' 0x07 Read chip type
            BSL_CMD_READ_NVITEM = 8US      ' 0x08 Lookup a nvitem in specified area
            BSL_CMD_CHANGE_BAUD = 9US      ' 0x09 Change baudrate
            BSL_CMD_ERASE_FLASH = 10US     ' 0x0A Erase an area of flash
            BSL_CMD_REPARTITION = 11US     ' 0x0B Repartition nand flash
            BSL_CMD_READ_FLASH_TYPE = 12US ' 0x0C Read flash type
            BSL_CMD_READ_FLASH_INFO = 13US ' 0x0D Read flash infomation
            BSL_CMD_READ_SECTOR_SIZE = 15US ' 0x0F Read Nor flash sector size
            BSL_CMD_READ_START = 16US      ' 0x10 Read flash start
            BSL_CMD_READ_MIDST = 17US      ' 0x11 Read flash midst
            BSL_CMD_READ_END = 18US        ' 0x12 Read flash end

            BSL_CMD_KEEP_CHARGE = 19US     ' keep charge
            BSL_CMD_EXTTABLE = 20US        ' 0x14 Set ExtTable
            BSL_CMD_READ_FLASH_UID = 21US  ' 0x15 Read flash UID
            BSL_CMD_READ_SOFTSIM_EID = 22US ' 0x16 Read softSIM EID
            BSL_CMD_POWER_OFF = 23US       ' 0x17 Power Off
            BSL_CMD_CHECK_ROOT = 25US      ' 0x19 Check Root
            BSL_CMD_READ_CHIP_UID = 26US   ' 0x1A Read Chip UID
            BSL_CMD_ENABLE_WRITE_FLASH = 27US ' 0x1B Enable flash
            BSL_CMD_ENABLE_SECUREBOOT = 28US ' 0x1C Enable secure boot
            BSL_CMD_IDENTIFY_START = 29US  ' 0x1D Identify start
            BSL_CMD_IDENTIFY_END = 30US    ' 0x1E Identify end
            BSL_CMD_READ_CU_REF = 31US     ' 0x1F Read CU ref
            BSL_CMD_READ_REFINFO = 32US    ' 0x20 Read Ref Info
            BSL_CMD_DISABLE_TRANSCODE = 33US ' 0x21 Use the non-escape function
            BSL_CMD_WRITE_APR_INFO = 34US  ' 0x22 Write pac file build time to miscdata for APR
            BSL_CMD_CUST_DUMMY = 35US      ' 0x23 Customized Dummy
            BSL_CMD_READ_RF_TRANSCEIVER_TYPE = 36US ' 0x24 Read RF transceiver type
            BSL_CMD_ENABLE_DEBUG_MODE = 37US ' 0x25 Enable debug mode
            BSL_CMD_DDR_CHECK = 38US       ' 0x26 DDR check
            BSL_CMD_SELF_REFRESH = 39US    ' 0x27 Self Refresh

            BSL_CMD_UNKNOWN0 = 40US        ' 0x28 fix me i don't know what's that, may be changed big endianess to little endianess

            BSL_CMD_READ_NAND_BLOCK_INFO = 41US ' 0x29 ReadNandBlockInfo
            BSL_CMD_SET_FIRST_MODE = 42US  ' 0x2A Set First Mode

            BSL_CMD_SEND_AUTH = 43US       ' may be send auth, fix me please

            BSL_CMD_READ_PARTITION = 45US  ' 0x2D Read Partition Table

            BSL_CMD_MIDST_DOWNLOAD = 51US  ' 0x02 the midst flag of the partition downloading

            BSL_CMD_UNKNOWN1 = 53US        ' FIX ME, I DON'T KNOW WHAT THAT

            BSL_CMD_GET_DEV_TOKEN = 113US  ' FIX ME, I DON'T KNOW WHAT THAT

            BSL_CMD_RPMB_GET_LENGTH = 115US
            BSL_CMD_RPMB_GET_COUNTER = 116US
            BSL_CMD_RPMB_READ = 117US
            BSL_CMD_RPMB_WRITE = 118US

            ' valid : 0x2B == 0xB9

            BSL_CMD_CHECK_BAUD = 126US     ' CheckBaud command,for internal use
            BSL_CMD_END_PROCESS = 127US    ' 0x7F End flash process
            ' End of the Command can be received by phone

            ' Start of the Command can be transmited by phone
            BSL_REP_TYPE_MIN = 128US

            BSL_REP_ACK = BSL_REP_TYPE_MIN ' The operation acknowledge
            BSL_REP_VER = 129US            ' 0x81

            ' the operation not acknowledge
            ' system
            BSL_REP_INVALID_CMD = 130US    ' 0x82
            BSL_REP_UNKNOW_CMD = 131US     ' 0x83
            BSL_REP_OPERATION_FAILED = 132US ' 0x84

            ' Link Control
            BSL_REP_NOT_SUPPORT_BAUDRATE = 133US ' 0x85

            ' Data Download
            BSL_REP_DOWN_NOT_START = 134US ' 0x86
            BSL_REP_DOWN_MULTI_START = 135US ' 0x87
            BSL_REP_DOWN_EARLY_END = 136US ' 0x88
            BSL_REP_DOWN_DEST_ERROR = 137US ' 0x89
            BSL_REP_DOWN_SIZE_ERROR = 138US ' 0x8A
            BSL_REP_VERIFY_ERROR = 139US   ' 0x8B
            BSL_REP_NOT_VERIFY = 140US     ' 0x8C

            ' Phone Internal Error
            BSL_PHONE_NOT_ENOUGH_MEMORY = 141US ' 0x8D
            BSL_PHONE_WAIT_INPUT_TIMEOUT = 142US ' 0x8E

            ' Phone Internal return value
            BSL_PHONE_SUCCEED = 143US      ' 0x8F
            BSL_PHONE_VALID_BAUDRATE = 144US ' 0x90
            BSL_PHONE_REPEAT_CONTINUE = 145US ' 0x91
            BSL_PHONE_REPEAT_BREAK = 146US ' 0x92

            ' End of the Command can be transmited by phone
            BSL_REP_READ_FLASH = 147US     ' 0x93
            BSL_REP_READ_CHIP_TYPE = 148US ' 0x94
            BSL_REP_READ_NVITEM = 149US    ' 0x95

            BSL_REP_INCOMPATIBLE_PARTITION = 150US ' 0x96
            BSL_REP_UNKNOWN_DEVICE = 151US ' 0x97
            BSL_REP_INVALID_DEVICE_SIZE = 152US ' 0x98
            BSL_REP_ILLEGAL_SDRAM = 153US  ' 0x99
            BSL_WRONG_SDRAM_PARAMETER = 154US ' 0x9A
            BSL_REP_READ_FLASH_INFO = 155US ' 0x9B
            BSL_REP_READ_SECTOR_SIZE = 156US ' 0x9C
            BSL_REP_READ_FLASH_TYPE = 157US ' 0x9D
            BSL_REP_READ_FLASH_UID = 158US ' 0x9E
            BSL_REP_READ_SOFTSIM_EID = 159US ' 0x9F

            ' information returned from FDL when downloading fixed NV
            BSL_ERROR_CHECKSUM = 160US
            BSL_CHECKSUM_DIFF = 161US
            BSL_WRITE_ERROR = 162US
            BSL_CHIPID_NOT_MATCH = 163US
            BSL_FLASH_CFG_ERROR = 164US
            BSL_REP_DOWN_STL_SIZE_ERROR = 165US
            BSL_REP_PHONE_IS_ROOTED = 167US ' 0xA7 Phone has been rooted
            BSL_REP_SEC_VERIFY_ERROR = 170US ' 0xAA Security data verify error
            BSL_REP_READ_CHIP_UID = 171US ' 0xAB Received Chip UID
            BSL_REP_NOT_ENABLE_WRITE_FLASH = 172US ' 0xAC Not enable to write flash
            BSL_REP_ENABLE_SECUREBOOT_ERROR = 173US ' 0xAD Enable secure boot fail
            BSL_REP_IDENTIFY_START = 174US ' 0xAE Identify start
            BSL_REP_IDENTIFY_END = 175US   ' 0xAF Identify end
            BSL_REP_READ_CU_REF = 176US    ' 0xB0 Report CU ref
            BSL_REP_READ_REFINFO = 177US   ' 0xB1 Read Ref Info
            BSL_REP_CUST_DUMMY = 178US     ' 0xB2 Response Customized Dummy
            BSL_REP_FLASH_WRITTEN_PROTECTION = 179US ' 0xB3 Flash written protection
            BSL_REP_FLASH_INITIALIZING_FAIL = 180US ' 0xB4 Flash initializing failed
            BSL_REP_RF_TRANSCEIVER_TYPE = 181US ' 0xB5 RF transceiver type
            BSL_REP_DDR_CHECK_ERROR = 182US ' 0xB6 DDR Check error
            BSL_REP_SELF_REFRESH_ERROR = 183US ' 0xB7 Self Refresh error
            BSL_REP_READ_NAND_BLOCK_INFO = 184US ' 0xB8 Read Nand Block Info rep

            BSL_REP_READ_PARTITION = 186US ' 0xBA Read partition table rep
            BSL_REP_WRITE_PRELOAD = 187US  ' FIX ME, I GUESS 0xBB REPLY PATCH PRELOAD

            BSL_REP_GET_DEV_TOKEN = 225US  ' FIX ME, I DON'T KNOW WHAT THAT

            BSL_REP_RPMB_GET_LENGTH = 227US
            BSL_REP_RPMB_GET_COUNTER = 228US
            BSL_REP_RPMB_READ = 229US

            BSL_REP_UNSUPPORTED_COMMAND = 254US ' 0xFE Software has not supported this feature
            BSL_REP_LOG = 255US                ' FDL can output some log info use this type

            BSL_PKT_TYPE_MAX = 256US

            BSL_UART_SEND_ERROR = 257US
            BSL_REP_DECODE_ERROR = 258US     ' Decode or verify received buffer error
            BSL_REP_INCOMPLETE_DATA = 259US  ' Received buffer is not in the format we want
            BSL_REP_READ_ERROR = 260US
            BSL_REP_TOO_MUCH_DATA = 261US
            BSL_USER_CANCEL = 262US
            BSL_REP_SIZE_ZERO = 263US
            BSL_REP_PORT_ERROR = 264US
            BSL_REP_OLD_MEMORY_REGISTER_CHANGE_ERROR = 265US     ' Old Memory: Register Changed error
            BSL_REP_OLD_MEMORY_EMMC_HAS_FLAG_ERROR = 266US       ' Old Memory: EMMC has flag error
            BSL_REP_OLD_MEMORY_RPMB_WRITTEN_ERROR = 267US        ' Old Memory: RPMB written error
            BSL_REP_OLD_MEMORY_REGISTER_EMMC_ERROR = 268US       ' Old Memory: Register Changed & EMMC has flag error
            BSL_REP_OLD_MEMORY_REGISTER_RPMB_ERROR = 269US       ' Old Memory: Register Changed & RPMB written error
            BSL_REP_OLD_MEMORY_EMMC_RPMB_ERROR = 270US           ' Old Memory: EMMC has flag & RPMB written error
            BSL_REP_OLD_MEMORY_REGISTER_EMMC_RPMB_ERROR = 271US  ' Old Memory: Register Changed & EMMC has flag & RPMB written error
            BSL_REP_OLD_MEMORY_UNSUPPORT_ERROR = 272US           ' Old Memory: Software has not supported this feature
            BSL_ERROR_CRC_CHECK = 273US
            BSL_REP_CREATE_READBACK_FILE_ERROR = 274US           ' Failed to create readback file.
        End Enum
        Public Enum ChecksumMode As Integer
            XMODEM = 0
            FDL = 1
        End Enum
        Public Enum SocType As Integer
            SOC_TYPE_OLD = 0
            SOC_TYPE_NEW = 1
        End Enum
    End Class
End Namespace
