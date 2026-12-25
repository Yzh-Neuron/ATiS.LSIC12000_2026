









namespace LSIC.App
{
    public sealed partial class LangProvider : LanguageProviderBase
    {
        public static LangProvider Instance { get; } = new();
        public UiLanguage CurrentLanguage => GlobalLanguageManager.CurrentLanguage;


        /// <summary>
        /// 主控板
        /// </summary>
        public string MainBoard => GetString("MainBoard");

        /// <summary>
        /// 全砖10V10A
        /// </summary>
        public string FULL10V10A => GetString("FULL10V10A");

        /// <summary>
        /// 全砖6V25A
        /// </summary>
        public string FULL6V25A => GetString("FULL6V25A");

        /// <summary>
        /// 全砖6V50A
        /// </summary>
        public string FULL6V50A => GetString("FULL6V50A");

        /// <summary>
        /// 全砖36V5A
        /// </summary>
        public string FULL36V05A => GetString("FULL36V05A");

        /// <summary>
        /// 底板
        /// </summary>
        public string BaseBoard => GetString("BaseBoard");

        /// <summary>
        /// 数字板
        /// </summary>
        public string DigitalBoard => GetString("DigitalBoard");

        /// <summary>
        /// 模拟板
        /// </summary>
        public string AnalogBoard => GetString("AnalogBoard");

        /// <summary>
        /// 电源板
        /// </summary>
        public string PowerBoard => GetString("PowerBoard");

        /// <summary>
        /// 温控板
        /// </summary>
        public string TempControlBoard => GetString("TempControlBoard");

        /// <summary>
        /// 老化板
        /// </summary>
        public string BurnInBoard => GetString("BurnInBoard");

        /// <summary>
        /// 主控板
        /// </summary>
        public string DeviceCheckItem_Type_00 => GetString("DeviceCheckItem.Type[00]");

        /// <summary>
        /// 底板
        /// </summary>
        public string DeviceCheckItem_Type_10 => GetString("DeviceCheckItem.Type[10]");

        /// <summary>
        /// 数字板
        /// </summary>
        public string DeviceCheckItem_Type_20 => GetString("DeviceCheckItem.Type[20]");

        /// <summary>
        /// 电源板
        /// </summary>
        public string DeviceCheckItem_Type_30 => GetString("DeviceCheckItem.Type[30]");

        /// <summary>
        /// 竖向板
        /// </summary>
        public string DeviceCheckItem_Type_E0 => GetString("DeviceCheckItem.Type[E0]");

        /// <summary>
        /// 老化板
        /// </summary>
        public string DeviceCheckItem_Type_EA => GetString("DeviceCheckItem.Type[EA]");

        /// <summary>
        /// 环境变量
        /// </summary>
        public string DeviceCheckItem_Item_01 => GetString("DeviceCheckItem.Item[01]");

        /// <summary>
        /// 配置文件
        /// </summary>
        public string DeviceCheckItem_Item_02 => GetString("DeviceCheckItem.Item[02]");

        /// <summary>
        /// EEPROM
        /// </summary>
        public string DeviceCheckItem_Item_03 => GetString("DeviceCheckItem.Item[03]");

        /// <summary>
        /// 扩展I/O
        /// </summary>
        public string DeviceCheckItem_Item_04 => GetString("DeviceCheckItem.Item[04]");

        /// <summary>
        /// 电源模块
        /// </summary>
        public string DeviceCheckItem_Item_05 => GetString("DeviceCheckItem.Item[05]");

        /// <summary>
        /// DAC自检
        /// </summary>
        public string DeviceCheckItem_Item_06 => GetString("DeviceCheckItem.Item[06]");

        /// <summary>
        /// FPGA自检
        /// </summary>
        public string DeviceCheckItem_Item_07 => GetString("DeviceCheckItem.Item[07]");

        /// <summary>
        /// 电源自检(XADC)
        /// </summary>
        public string DeviceCheckItem_Item_08 => GetString("DeviceCheckItem.Item[08]");

        /// <summary>
        /// FLASH自检
        /// </summary>
        public string DeviceCheckItem_Item_09 => GetString("DeviceCheckItem.Item[09]");

        /// <summary>
        /// PL机型自检
        /// </summary>
        public string DeviceCheckItem_Item_0A => GetString("DeviceCheckItem.Item[0A]");

        /// <summary>
        /// 温控自检
        /// </summary>
        public string DeviceCheckItem_Item_0B => GetString("DeviceCheckItem.Item[0B]");

        /// <summary>
        /// COMPARE VREF自检
        /// </summary>
        public string DeviceCheckItem_Item_0C => GetString("DeviceCheckItem.Item[0C]");

        /// <summary>
        /// Dps VIN自检
        /// </summary>
        public string DeviceCheckItem_Item_0D => GetString("DeviceCheckItem.Item[0D]");

        /// <summary>
        /// 通过
        /// </summary>
        public string DeviceCheckItem_Result_00 => GetString("DeviceCheckItem.Result[00]");

        /// <summary>
        /// 环境变量丢失
        /// </summary>
        public string DeviceCheckItem_Result_01 => GetString("DeviceCheckItem.Result[01]");

        /// <summary>
        /// 配置文件不存在
        /// </summary>
        public string DeviceCheckItem_Result_02 => GetString("DeviceCheckItem.Result[02]");

        /// <summary>
        /// 配置文件格式错误
        /// </summary>
        public string DeviceCheckItem_Result_03 => GetString("DeviceCheckItem.Result[03]");

        /// <summary>
        /// EEPROM通信错误
        /// </summary>
        public string DeviceCheckItem_Result_04 => GetString("DeviceCheckItem.Result[04]");

        /// <summary>
        /// I/O扩展芯片通信错误
        /// </summary>
        public string DeviceCheckItem_Result_05 => GetString("DeviceCheckItem.Result[05]");

        /// <summary>
        /// ADC通信错误
        /// </summary>
        public string DeviceCheckItem_Result_06 => GetString("DeviceCheckItem.Result[06]");

        /// <summary>
        /// 电源模块通信错误
        /// </summary>
        public string DeviceCheckItem_Result_07 => GetString("DeviceCheckItem.Result[07]");

        /// <summary>
        /// 电源模块混插
        /// </summary>
        public string DeviceCheckItem_Result_08 => GetString("DeviceCheckItem.Result[08]");

        /// <summary>
        /// 电源模块固件错误
        /// </summary>
        public string DeviceCheckItem_Result_09 => GetString("DeviceCheckItem.Result[09]");

        /// <summary>
        /// LVDS寄存器通信错误
        /// </summary>
        public string DeviceCheckItem_Result_0A => GetString("DeviceCheckItem.Result[0A]");

        /// <summary>
        /// LVDS数据流通信错误
        /// </summary>
        public string DeviceCheckItem_Result_0B => GetString("DeviceCheckItem.Result[0B]");

        /// <summary>
        /// 电源通信错误
        /// </summary>
        public string DeviceCheckItem_Result_0C => GetString("DeviceCheckItem.Result[0C]");

        /// <summary>
        /// 电源电压错误
        /// </summary>
        public string DeviceCheckItem_Result_0D => GetString("DeviceCheckItem.Result[0D]");

        /// <summary>
        /// FLASH选择错误(打开)
        /// </summary>
        public string DeviceCheckItem_Result_0E => GetString("DeviceCheckItem.Result[0E]");

        /// <summary>
        /// FLASH通信错误
        /// </summary>
        public string DeviceCheckItem_Result_0F => GetString("DeviceCheckItem.Result[0F]");

        /// <summary>
        /// FLASH选择错误(关闭)
        /// </summary>
        public string DeviceCheckItem_Result_10 => GetString("DeviceCheckItem.Result[10]");

        /// <summary>
        /// PL机型读取错误(AXIBUS)
        /// </summary>
        public string DeviceCheckItem_Result_11 => GetString("DeviceCheckItem.Result[11]");

        /// <summary>
        /// ADC通信错误(SPI)
        /// </summary>
        public string DeviceCheckItem_Result_12 => GetString("DeviceCheckItem.Result[12]");

        /// <summary>
        /// COMPARE VREF 打开错误
        /// </summary>
        public string DeviceCheckItem_Result_13 => GetString("DeviceCheckItem.Result[13]");

        /// <summary>
        /// Dps VIN 打开错误
        /// </summary>
        public string DeviceCheckItem_Result_14 => GetString("DeviceCheckItem.Result[14]");

        /// <summary>
        /// 生产模式
        /// </summary>
        public string Enum_DeviceMode_Production => GetString("Enum.DeviceMode.Production");

        /// <summary>
        /// 工程模式
        /// </summary>
        public string Enum_DeviceMode_Engineering => GetString("Enum.DeviceMode.Engineering");

        /// <summary>
        /// 管理员模式
        /// </summary>
        public string Enum_DeviceMode_Administrator => GetString("Enum.DeviceMode.Administrator");

        /// <summary>
        /// 秒
        /// </summary>
        public string Enum_TimeUnit_Second => GetString("Enum.TimeUnit.Second");

        /// <summary>
        /// 分钟
        /// </summary>
        public string Enum_TimeUnit_Minute => GetString("Enum.TimeUnit.Minute");

        /// <summary>
        /// 小时
        /// </summary>
        public string Enum_TimeUnit_Hour => GetString("Enum.TimeUnit.Hour");

        /// <summary>
        /// 天
        /// </summary>
        public string Enum_TimeUnit_Day => GetString("Enum.TimeUnit.Day");

        /// <summary>
        /// 时间
        /// </summary>
        public string Enum_ExecuteMode_Time => GetString("Enum.ExecuteMode.Time");

        /// <summary>
        /// 次数
        /// </summary>
        public string Enum_ExecuteMode_Times => GetString("Enum.ExecuteMode.Times");

        /// <summary>
        /// 初始化中
        /// </summary>
        public string Enum_ZoneState_Init => GetString("Enum.ZoneState.Init");

        /// <summary>
        /// 空闲
        /// </summary>
        public string Enum_ZoneState_Idle => GetString("Enum.ZoneState.Idle");

        /// <summary>
        /// 就绪
        /// </summary>
        public string Enum_ZoneState_Ready => GetString("Enum.ZoneState.Ready");

        /// <summary>
        /// 上电中
        /// </summary>
        public string Enum_ZoneState_PowerUp => GetString("Enum.ZoneState.PowerUp");

        /// <summary>
        /// 老化中
        /// </summary>
        public string Enum_ZoneState_Burning => GetString("Enum.ZoneState.Burning");

        /// <summary>
        /// 下电中
        /// </summary>
        public string Enum_ZoneState_PowerDown => GetString("Enum.ZoneState.PowerDown");

        /// <summary>
        /// 老化停止
        /// </summary>
        public string Enum_ZoneState_Stop => GetString("Enum.ZoneState.Stop");

        /// <summary>
        /// 传输中
        /// </summary>
        public string Enum_ZoneState_Transition => GetString("Enum.ZoneState.Transition");

        /// <summary>
        /// 设备自检中
        /// </summary>
        public string Enum_ZoneState_DeviceChecking => GetString("Enum.ZoneState.DeviceChecking");

        /// <summary>
        /// 电源自检中
        /// </summary>
        public string Enum_ZoneState_DpsChecking => GetString("Enum.ZoneState.DpsChecking");

        /// <summary>
        /// 固件升级中
        /// </summary>
        public string Enum_ZoneState_Upgrading => GetString("Enum.ZoneState.Upgrading");

        /// <summary>
        /// 离线
        /// </summary>
        public string Enum_ZoneState_Offline => GetString("Enum.ZoneState.Offline");

        /// <summary>
        /// 器件发送中
        /// </summary>
        public string Enum_ZoneState_Sending => GetString("Enum.ZoneState.Sending");

        /// <summary>
        /// 自检错误
        /// </summary>
        public string Enum_ZoneState_DeviceCheckFail => GetString("Enum.ZoneState.DeviceCheckFail");

        /// <summary>
        /// 器件配置错误
        /// </summary>
        public string Enum_ZoneState_IcError => GetString("Enum.ZoneState.IcError");

        /// <summary>
        /// 错误
        /// </summary>
        public string Enum_ZoneState_Error => GetString("Enum.ZoneState.Error");

        /// <summary>
        /// 全部载入
        /// </summary>
        public string Enum_LoadMode_Default => GetString("Enum.LoadMode.Default");

        /// <summary>
        /// 单步载入
        /// </summary>
        public string Enum_LoadMode_Step => GetString("Enum.LoadMode.Step");

        /// <summary>
        /// 空闲
        /// </summary>
        public string Enum_DutState_Idle => GetString("Enum.DutState.Idle");

        /// <summary>
        /// 测试中
        /// </summary>
        public string Enum_DutState_Test => GetString("Enum.DutState.Test");

        /// <summary>
        /// 通过
        /// </summary>
        public string Enum_DutState_Pass => GetString("Enum.DutState.Pass");

        /// <summary>
        /// 错误
        /// </summary>
        public string Enum_DutState_Fail => GetString("Enum.DutState.Fail");

        /// <summary>
        /// 忽略
        /// </summary>
        public string Enum_DutState_Ignore => GetString("Enum.DutState.Ignore");

        /// <summary>
        /// 老化板
        /// </summary>
        public string Enum_BoardType_BurnInBoard => GetString("Enum.BoardType.BurnInBoard");

        /// <summary>
        /// 关闭
        /// </summary>
        public string Enum_DpsState_Off => GetString("Enum.DpsState.Off");

        /// <summary>
        /// 输出过压
        /// </summary>
        public string Enum_DpsState_OutputOv => GetString("Enum.DpsState.OutputOv");

        /// <summary>
        /// 输出过流
        /// </summary>
        public string Enum_DpsState_OutputOc => GetString("Enum.DpsState.OutputOc");

        /// <summary>
        /// 输入电压OV/UV
        /// </summary>
        public string Enum_DpsState_InputOvUv => GetString("Enum.DpsState.InputOvUv");

        /// <summary>
        /// 芯片过温
        /// </summary>
        public string Enum_DpsState_ChipOt => GetString("Enum.DpsState.ChipOt");

        /// <summary>
        /// 通信/命令逻辑故障
        /// </summary>
        public string Enum_DpsState_CommLogicFault => GetString("Enum.DpsState.CommLogicFault");

        /// <summary>
        /// 厂商自定义故障
        /// </summary>
        public string Enum_DpsState_VendorCustomFault => GetString("Enum.DpsState.VendorCustomFault");

        /// <summary>
        /// PG电源异常
        /// </summary>
        public string Enum_DpsState_PgAbnormal => GetString("Enum.DpsState.PgAbnormal");

        /// <summary>
        /// 电源异常
        /// </summary>
        public string Enum_DpsState_FaultSummary => GetString("Enum.DpsState.FaultSummary");

        /// <summary>
        /// 输出欠压
        /// </summary>
        public string Enum_DpsState_OutputUv => GetString("Enum.DpsState.OutputUv");

        /// <summary>
        /// 输出电流告警
        /// </summary>
        public string Enum_DpsState_OutputCurrentWarning => GetString("Enum.DpsState.OutputCurrentWarning");

        /// <summary>
        /// 温度告警
        /// </summary>
        public string Enum_DpsState_TemperatureWarning => GetString("Enum.DpsState.TemperatureWarning");

        /// <summary>
        /// MOS管功率回路故障
        /// </summary>
        public string Enum_DpsState_MosPowerLoopFault => GetString("Enum.DpsState.MosPowerLoopFault");

        /// <summary>
        /// 其他故障
        /// </summary>
        public string Enum_DpsState_OtherFault => GetString("Enum.DpsState.OtherFault");

        /// <summary>
        /// 运行
        /// </summary>
        public string Enum_DpsState_Runing => GetString("Enum.DpsState.Runing");

        /// <summary>
        /// 向量加载错误
        /// </summary>
        public string Enum_PatternErrorType_Load => GetString("Enum.PatternErrorType.Load");

        /// <summary>
        /// 向量解码错误
        /// </summary>
        public string Enum_PatternErrorType_Decode => GetString("Enum.PatternErrorType.Decode");

        /// <summary>
        /// 向量运行超时
        /// </summary>
        public string Enum_PatternErrorType_Timeout => GetString("Enum.PatternErrorType.Timeout");

        /// <summary>
        /// 关闭
        /// </summary>
        public string Enum_TriggerOutputType_Close => GetString("Enum.TriggerOutputType.Close");

        /// <summary>
        /// 信号
        /// </summary>
        public string Enum_TriggerOutputType_Signal => GetString("Enum.TriggerOutputType.Signal");

        /// <summary>
        /// Sync
        /// </summary>
        public string Enum_TriggerOutputType_Sync => GetString("Enum.TriggerOutputType.Sync");

        /// <summary>
        /// 升级中
        /// </summary>
        public string Enum_UpgradeState_Updating => GetString("Enum.UpgradeState.Updating");

        /// <summary>
        /// 升级完成
        /// </summary>
        public string Enum_UpgradeState_Finish => GetString("Enum.UpgradeState.Finish");

        /// <summary>
        /// 擦除中
        /// </summary>
        public string Enum_UpgradeState_Erase => GetString("Enum.UpgradeState.Erase");

        /// <summary>
        /// 切换板卡失败
        /// </summary>
        public string Enum_UpgradeState_SwitchBoardFail => GetString("Enum.UpgradeState.SwitchBoardFail");

        /// <summary>
        /// 写入更新时间失败
        /// </summary>
        public string Enum_UpgradeState_WriteTimeFail => GetString("Enum.UpgradeState.WriteTimeFail");

        /// <summary>
        /// 读取FLASH ID失败
        /// </summary>
        public string Enum_UpgradeState_ReadFlashIdFail => GetString("Enum.UpgradeState.ReadFlashIdFail");

        /// <summary>
        /// 更新超时
        /// </summary>
        public string Enum_UpgradeState_TimeOut => GetString("Enum.UpgradeState.TimeOut");

        /// <summary>
        /// 其他
        /// </summary>
        public string Enum_UpgradeState_Other => GetString("Enum.UpgradeState.Other");

        /// <summary>
        /// 通信错误
        /// </summary>
        public string Enum_UpgradeState_CommunicateFail => GetString("Enum.UpgradeState.CommunicateFail");

        /// <summary>
        /// 数据校验失败
        /// </summary>
        public string Enum_UpgradeState_DataVerifyFail => GetString("Enum.UpgradeState.DataVerifyFail");

        /// <summary>
        /// 错误
        /// </summary>
        public string Enum_UpgradeState_Error => GetString("Enum.UpgradeState.Error");

        /// <summary>
        /// 版本信息
        /// </summary>
        public string Enum_ZoneFunctionCode_Version => GetString("Enum.ZoneFunctionCode.Version");

        /// <summary>
        /// 老化控制与状态
        /// </summary>
        public string Enum_ZoneFunctionCode_ControlAndState => GetString("Enum.ZoneFunctionCode.ControlAndState");

        /// <summary>
        /// 插板状态
        /// </summary>
        public string Enum_ZoneFunctionCode_BurnInBoardInsertState => GetString("Enum.ZoneFunctionCode.BurnInBoardInsertState");

        /// <summary>
        /// 电源状态
        /// </summary>
        public string Enum_ZoneFunctionCode_DpsState => GetString("Enum.ZoneFunctionCode.DpsState");

        /// <summary>
        /// 当前电源方案
        /// </summary>
        public string Enum_ZoneFunctionCode_CurrentDpsPlan => GetString("Enum.ZoneFunctionCode.CurrentDpsPlan");

        /// <summary>
        /// 老化进程
        /// </summary>
        public string Enum_ZoneFunctionCode_BurnState => GetString("Enum.ZoneFunctionCode.BurnState");

        /// <summary>
        /// 回检报错
        /// </summary>
        public string Enum_ZoneFunctionCode_CompareError => GetString("Enum.ZoneFunctionCode.CompareError");

        /// <summary>
        /// 触发通道
        /// </summary>
        public string Enum_ZoneFunctionCode_Trigger => GetString("Enum.ZoneFunctionCode.Trigger");

        /// <summary>
        /// 电源方案数量
        /// </summary>
        public string Enum_ZoneFunctionCode_DpsPlanCount => GetString("Enum.ZoneFunctionCode.DpsPlanCount");

        /// <summary>
        /// 电源方案配置
        /// </summary>
        public string Enum_ZoneFunctionCode_DpsPlan => GetString("Enum.ZoneFunctionCode.DpsPlan");

        /// <summary>
        /// 向量数量
        /// </summary>
        public string Enum_ZoneFunctionCode_PatternCount => GetString("Enum.ZoneFunctionCode.PatternCount");

        /// <summary>
        /// 向量配置
        /// </summary>
        public string Enum_ZoneFunctionCode_Pattern => GetString("Enum.ZoneFunctionCode.Pattern");

        /// <summary>
        /// 寄存器数量
        /// </summary>
        public string Enum_ZoneFunctionCode_RegisterCount => GetString("Enum.ZoneFunctionCode.RegisterCount");

        /// <summary>
        /// 寄存器配置
        /// </summary>
        public string Enum_ZoneFunctionCode_Register => GetString("Enum.ZoneFunctionCode.Register");

        /// <summary>
        /// 上电设置
        /// </summary>
        public string Enum_ZoneFunctionCode_UpSet => GetString("Enum.ZoneFunctionCode.UpSet");

        /// <summary>
        /// 步次设置
        /// </summary>
        public string Enum_ZoneFunctionCode_StepSet => GetString("Enum.ZoneFunctionCode.StepSet");

        /// <summary>
        /// 下电设置
        /// </summary>
        public string Enum_ZoneFunctionCode_DownSet => GetString("Enum.ZoneFunctionCode.DownSet");

        /// <summary>
        /// SPI设置
        /// </summary>
        public string Enum_ZoneFunctionCode_SpiSet => GetString("Enum.ZoneFunctionCode.SpiSet");

        /// <summary>
        /// 器件发送完成
        /// </summary>
        public string Enum_ZoneFunctionCode_ConfigFinish => GetString("Enum.ZoneFunctionCode.ConfigFinish");

        /// <summary>
        /// 在线升级
        /// </summary>
        public string Enum_ZoneFunctionCode_Upgrade => GetString("Enum.ZoneFunctionCode.Upgrade");

        /// <summary>
        /// 升级结束
        /// </summary>
        public string Enum_ZoneFunctionCode_UpgradeFinish => GetString("Enum.ZoneFunctionCode.UpgradeFinish");

        /// <summary>
        /// 设备自检
        /// </summary>
        public string Enum_ZoneFunctionCode_DeviceCheck => GetString("Enum.ZoneFunctionCode.DeviceCheck");

        /// <summary>
        /// 电源自检
        /// </summary>
        public string Enum_ZoneFunctionCode_DpsCheck => GetString("Enum.ZoneFunctionCode.DpsCheck");

        /// <summary>
        /// 温控信息
        /// </summary>
        public string Enum_ZoneFunctionCode_Thermostat => GetString("Enum.ZoneFunctionCode.Thermostat");

        /// <summary>
        /// 温控PID
        /// </summary>
        public string Enum_ZoneFunctionCode_ThermostatPID => GetString("Enum.ZoneFunctionCode.ThermostatPID");

        /// <summary>
        /// 跟踪
        /// </summary>
        public string Enum_LogLevel_Trace => GetString("Enum.LogLevel.Trace");

        /// <summary>
        /// 调试
        /// </summary>
        public string Enum_LogLevel_Debug => GetString("Enum.LogLevel.Debug");

        /// <summary>
        /// 消息
        /// </summary>
        public string Enum_LogLevel_Info => GetString("Enum.LogLevel.Info");

        /// <summary>
        /// 警告
        /// </summary>
        public string Enum_LogLevel_Warn => GetString("Enum.LogLevel.Warn");

        /// <summary>
        /// 错误
        /// </summary>
        public string Enum_LogLevel_Error => GetString("Enum.LogLevel.Error");

        /// <summary>
        /// 异常
        /// </summary>
        public string Enum_LogLevel_Fatal => GetString("Enum.LogLevel.Fatal");

        /// <summary>
        /// 红灯
        /// </summary>
        public string Enum_LightAlarmState_Red => GetString("Enum.LightAlarmState.Red");

        /// <summary>
        /// 黄灯
        /// </summary>
        public string Enum_LightAlarmState_Yellow => GetString("Enum.LightAlarmState.Yellow");

        /// <summary>
        /// 绿灯
        /// </summary>
        public string Enum_LightAlarmState_Green => GetString("Enum.LightAlarmState.Green");

        /// <summary>
        /// 报警
        /// </summary>
        public string Enum_LightAlarmState_Alarming => GetString("Enum.LightAlarmState.Alarming");

        /// <summary>
        /// 运行中
        /// </summary>
        public string Enum_WaterCoolerState_Running => GetString("Enum.WaterCoolerState.Running");

        /// <summary>
        /// 空闲
        /// </summary>
        public string Enum_WaterCoolerState_Idle => GetString("Enum.WaterCoolerState.Idle");

        /// <summary>
        /// 异常
        /// </summary>
        public string Enum_WaterCoolerState_Fault => GetString("Enum.WaterCoolerState.Fault");

        /// <summary>
        /// 水冷机状态
        /// </summary>
        public string Enum_ControllerFunctionCode_ChillerFeedback => GetString("Enum.ControllerFunctionCode.ChillerFeedback");

        /// <summary>
        /// 水阀控制
        /// </summary>
        public string Enum_ControllerFunctionCode_WaterValveControlFeedback => GetString("Enum.ControllerFunctionCode.WaterValveControlFeedback");

        /// <summary>
        /// 老化门控制
        /// </summary>
        public string Enum_ControllerFunctionCode_DoorControlFeedback => GetString("Enum.ControllerFunctionCode.DoorControlFeedback");

        /// <summary>
        /// 报警灯控制
        /// </summary>
        public string Enum_ControllerFunctionCode_AlarmLightControlFeedback => GetString("Enum.ControllerFunctionCode.AlarmLightControlFeedback");

        /// <summary>
        /// 程序已运行
        /// </summary>
        public string AppHasLaunchedMessage => GetString("AppHasLaunchedMessage");

        /// <summary>
        /// 程序启动
        /// </summary>
        public string AppStartMessage => GetString("AppStartMessage");

        /// <summary>
        /// 程序退出
        /// </summary>
        public string AppExitMessage => GetString("AppExitMessage");

        /// <summary>
        /// 密码错误
        /// </summary>
        public string InvalidPasswordMessage => GetString("InvalidPasswordMessage");

        /// <summary>
        /// 未捕获到的异常，{0}
        /// </summary>
        public string UnhandledExceptionMessage => GetString("UnhandledExceptionMessage");

        /// <summary>
        /// 下发器件失败：{0}
        /// </summary>
        public string SendIcFailureMessage => GetString("SendIcFailureMessage");

        /// <summary>
        /// 老化启动失败：{0}
        /// </summary>
        public string BurnStartFailureMessage => GetString("BurnStartFailureMessage");

        /// <summary>
        /// 老化停止失败：{0}
        /// </summary>
        public string BurnStopFailureMessage => GetString("BurnStopFailureMessage");

        /// <summary>
        /// 接收解析超时，已丢弃 {0} 字节数据
        /// </summary>
        public string ReceiveBusyDropMessage => GetString("ReceiveBusyDropMessage");

        /// <summary>
        /// 比较错误队列已满，累计丢弃 {0} 条
        /// </summary>
        public string ErrorQueueFullMessage => GetString("ErrorQueueFullMessage");

        /// <summary>
        /// 文件导入成功
        /// </summary>
        public string FileImportSuccessMessage => GetString("FileImportSuccessMessage");

        /// <summary>
        /// 文件导入失败
        /// </summary>
        public string FileImportFailureMessage => GetString("FileImportFailureMessage");

        /// <summary>
        /// 文件导出成功
        /// </summary>
        public string FileExportSuccessMessage => GetString("FileExportSuccessMessage");

        /// <summary>
        /// 文件导出失败
        /// </summary>
        public string FileExportFailureMessage => GetString("FileExportFailureMessage");

        /// <summary>
        /// 文件不存在
        /// </summary>
        public string FileNotExistMessage => GetString("FileNotExistMessage");

        /// <summary>
        /// 确定删除所选项目？
        /// </summary>
        public string DeleteAskMessage => GetString("DeleteAskMessage");

        /// <summary>
        /// 已存在同名器件文件，是否覆盖？
        /// </summary>
        public string ImportIcFileExistMessage => GetString("ImportIcFileExistMessage");

        /// <summary>
        /// 存在与导入器件同名的器件 是否对导入器件重命名？
        /// </summary>
        public string ImportIcNameExistsMessage => GetString("ImportIcNameExistsMessage");

        /// <summary>
        /// 名称不可以为空或包含空格
        /// </summary>
        public string NameNotNullMessage => GetString("NameNotNullMessage");

        /// <summary>
        /// 名称不可以超过 {0} 位长度
        /// </summary>
        public string NameNotExceedMessage => GetString("NameNotExceedMessage");

        /// <summary>
        /// 名称已存在
        /// </summary>
        public string NameExistMessage => GetString("NameExistMessage");

        /// <summary>
        /// 设备配置文件解析失败，{0}
        /// </summary>
        public string DeviceConfigParseFailureMessage => GetString("DeviceConfigParseFailureMessage");

        /// <summary>
        /// 值必须介于 {0}
        /// </summary>
        public string MustBeInRangeMessage => GetString("MustBeInRangeMessage");

        /// <summary>
        /// 仅支持英文字母、数字和下划线
        /// </summary>
        public string ValidStringRuleMessage => GetString("ValidStringRuleMessage");

        /// <summary>
        /// 文件 [ {0} ] 解析失败，第 {1} 行 {2} 列
        /// </summary>
        public string FileParseErrorMessage => GetString("FileParseErrorMessage");

        /// <summary>
        /// 文件 [ {0} ] 长度不正确，预期长度为 {1} 字节
        /// </summary>
        public string FileLengthErrorMessage => GetString("FileLengthErrorMessage");

        /// <summary>
        /// ABM 文件 [ {0} ] 不匹配，请使用该上位机软件中的向量转换工具生成的 ABM 文件
        /// </summary>
        public string AbmFileNotMatchMessage => GetString("AbmFileNotMatchMessage");

        /// <summary>
        /// 报文解析错误，{0}
        /// </summary>
        public string AnalysisFrameErrorMessage => GetString("AnalysisFrameErrorMessage");

        /// <summary>
        /// CRC32不匹配，{0}
        /// </summary>
        public string Crc32NotMatchMessage => GetString("Crc32NotMatchMessage");

        /// <summary>
        /// 帧尾不匹配
        /// </summary>
        public string FrameEndingNotMatchMessage => GetString("FrameEndingNotMatchMessage");

        /// <summary>
        /// 数据长度非法 {0}
        /// </summary>
        public string InvalidFrameLengthMessage => GetString("InvalidFrameLengthMessage");

        /// <summary>
        /// 老化板插入
        /// </summary>
        public string PluggedMessage => GetString("PluggedMessage");

        /// <summary>
        /// 老化板卸下
        /// </summary>
        public string UnpluggedMessage => GetString("UnpluggedMessage");

        /// <summary>
        /// 请设置 [ {0} ]
        /// </summary>
        public string PleaseSetMessage => GetString("PleaseSetMessage");

        /// <summary>
        /// 至少需要配置一个步次
        /// </summary>
        public string AtLeastOneStepMessage => GetString("AtLeastOneStepMessage");

        /// <summary>
        /// 至少需要配置一个子步次
        /// </summary>
        public string AtLeastOneSubStepMessage => GetString("AtLeastOneSubStepMessage");

        /// <summary>
        /// 当前状态 [ {0} ]
        /// </summary>
        public string StateMessage => GetString("StateMessage");

        /// <summary>
        /// 器件配置错误，请检查后重试！{0}
        /// </summary>
        public string IcErrorMessage => GetString("IcErrorMessage");

        /// <summary>
        /// 发送器件数据 [ {0} ]
        /// </summary>
        public string SendIcDataMessage => GetString("SendIcDataMessage");

        /// <summary>
        /// 不支持该数据文件
        /// </summary>
        public string UnsupportedDataFileMessage => GetString("UnsupportedDataFileMessage");

        /// <summary>
        /// 请先勾选要升级的老化区
        /// </summary>
        public string UpgradeSelectZoneMessage => GetString("UpgradeSelectZoneMessage");

        /// <summary>
        /// 请先为要升级的板卡类型选择固件文件
        /// </summary>
        public string UpgradeSelectFirmwareMessage => GetString("UpgradeSelectFirmwareMessage");

        /// <summary>
        /// 固件文件名必须以 {0} 开头，请确认选择的是该类型固件
        /// </summary>
        public string UpgradeFilePrefixMismatchMessage => GetString("UpgradeFilePrefixMismatchMessage");

        /// <summary>
        /// 电源自检脚本：找不到目标电源，编号{0}，位于{1}行
        /// </summary>
        public string DpsCheckScriptDpsNotFoundMessage => GetString("DpsCheckScriptDpsNotFoundMessage");

        /// <summary>
        /// 电源自检脚本：参数错误或数值超出范围，位于{0}行
        /// </summary>
        public string DpsCheckScriptParameterErrorMessage => GetString("DpsCheckScriptParameterErrorMessage");

        /// <summary>
        /// 当前状态不允许运行电源自检
        /// </summary>
        public string DpsCheckIsNotPermittedMessage => GetString("DpsCheckIsNotPermittedMessage");

        /// <summary>
        /// 检测到当前区已插老化板，运行电源自检可能会烧毁器件 是否继续？
        /// </summary>
        public string DpsCheckAskMessage => GetString("DpsCheckAskMessage");

        /// <summary>
        /// 电源错误：{0} ->[{1}]
        /// </summary>
        public string ZoneDpsErrorMessage => GetString("ZoneDpsErrorMessage");

        /// <summary>
        /// 电源错误：VIH{0} ->[{1}]
        /// </summary>
        public string ZoneVIHErrorMessage => GetString("ZoneVIHErrorMessage");

        /// <summary>
        /// 向量错误：[{0}] 请检查第{1}步 第{2}组向量配置
        /// </summary>
        public string ZonePatternErrorMessage => GetString("ZonePatternErrorMessage");

        /// <summary>
        /// 设备异常：请联系售后人员！错误码[{0}]
        /// </summary>
        public string ZoneDeviceErrorMessage => GetString("ZoneDeviceErrorMessage");

        /// <summary>
        /// 当前步次：[{0}]	向量：[{1}]
        /// </summary>
        public string StepRunInfoMessage => GetString("StepRunInfoMessage");

        /// <summary>
        /// 运行电源自检脚本：{0}
        /// </summary>
        public string RunDpsCheckScriptMessage => GetString("RunDpsCheckScriptMessage");

        /// <summary>
        /// 电源自检[{0}/{1}] ->{2}    {3}V    {4}A    ({5}/{6})
        /// </summary>
        public string DpsCheckResultMessage => GetString("DpsCheckResultMessage");

        /// <summary>
        /// 触发通道 {0} 设置成功
        /// </summary>
        public string TriggerDrSetSuccessMessage => GetString("TriggerDrSetSuccessMessage");

        /// <summary>
        /// 释放超时，强制退出
        /// </summary>
        public string ForceExitOnTimeoutMessage => GetString("ForceExitOnTimeoutMessage");

        /// <summary>
        /// 不支持的分隔符
        /// </summary>
        public string SplitCharUnsupportedMessage => GetString("SplitCharUnsupportedMessage");

        /// <summary>
        /// 分隔符无效
        /// </summary>
        public string SplitCharInvalidMessage => GetString("SplitCharInvalidMessage");

        /// <summary>
        /// 老化板配置未解析，无法进入老化界面
        /// </summary>
        public string BurnInBoardNotParsedMessage => GetString("BurnInBoardNotParsedMessage");

        /// <summary>
        /// 循环引用了流程中不存在的条目
        /// </summary>
        public string LoopStepMissingMessage => GetString("LoopStepMissingMessage");

        /// <summary>
        /// 循环区间非法：首条目必须排在末条目之前，且不能越界
        /// </summary>
        public string LoopRangeInvalidMessage => GetString("LoopRangeInvalidMessage");

        /// <summary>
        /// 循环不能包含固定的上电 / 下电块
        /// </summary>
        public string LoopContainsPowerMessage => GetString("LoopContainsPowerMessage");

        /// <summary>
        /// 请选择连续的向量步（不能包含上电/下电步）
        /// </summary>
        public string LoopSelectConsecutiveMessage => GetString("LoopSelectConsecutiveMessage");

        /// <summary>
        /// 循环只能并列，不能嵌套或交叉
        /// </summary>
        public string LoopOverlapMessage => GetString("LoopOverlapMessage");

        /// <summary>
        /// 循环起始步骤 "{0}" 不存在
        /// </summary>
        public string LoopStartNotFoundMessage => GetString("LoopStartNotFoundMessage");

        /// <summary>
        /// 循环结束步骤 "{0}" 不存在
        /// </summary>
        public string LoopEndNotFoundMessage => GetString("LoopEndNotFoundMessage");

        /// <summary>
        /// 尚未进入老化，无法下发配置
        /// </summary>
        public string ZoneNotInBurnMessage => GetString("ZoneNotInBurnMessage");

        /// <summary>
        /// 无法识别的流程步骤类型
        /// </summary>
        public string ProcessStepTypeUnknownMessage => GetString("ProcessStepTypeUnknownMessage");

        /// <summary>
        /// 工作线程已启动
        /// </summary>
        public string WorkerThreadStartedMessage => GetString("WorkerThreadStartedMessage");

        /// <summary>
        /// 工作线程已退出
        /// </summary>
        public string WorkerThreadEndedMessage => GetString("WorkerThreadEndedMessage");

        /// <summary>
        /// 长度必须为 {0} 字节
        /// </summary>
        public string PayloadLengthMessage => GetString("PayloadLengthMessage");

        /// <summary>
        /// 可视子元素索引 '{0}' 超出范围
        /// </summary>
        public string VisualChildIndexOutOfRangeMessage => GetString("VisualChildIndexOutOfRangeMessage");

        /// <summary>
        /// 无法设置作业对象信息，错误码：{0}
        /// </summary>
        public string JobObjectSetInformationFailedMessage => GetString("JobObjectSetInformationFailedMessage");

        /// <summary>
        /// 温控系数设置成功
        /// </summary>
        public string ThermostatCoefficientSetSuccessMessage => GetString("ThermostatCoefficientSetSuccessMessage");

        /// <summary>
        /// {0} 区后台任务异常：{1}
        /// </summary>
        public string ZoneBackgroundTaskErrorMessage => GetString("ZoneBackgroundTaskErrorMessage");

        /// <summary>
        /// 加密锁和设备不匹配, 请联系售后人员
        /// </summary>
        public string IllegalDongleMessage => GetString("IllegalDongleMessage");

        /// <summary>
        /// 设备授权已到期 [ {0:yyyy/MM/dd HH:mm:ss} ], 请联系售后人员
        /// </summary>
        public string DongleExpireMessage => GetString("DongleExpireMessage");

        /// <summary>
        /// 见微知著·科技赋能·创造非凡价值
        /// </summary>
        public string ConceptText => GetString("ConceptText");

        /// <summary>
        /// 从微观到宏观，以科技赋能，为客户创造非凡价值
        /// </summary>
        public string SloganText => GetString("SloganText");

        /// <summary>
        /// 切换主题
        /// </summary>
        public string SwitchThemeText => GetString("SwitchThemeText");

        /// <summary>
        /// 确认
        /// </summary>
        public string ConfirmText => GetString("ConfirmText");

        /// <summary>
        /// 取消
        /// </summary>
        public string CancelText => GetString("CancelText");

        /// <summary>
        /// 新建
        /// </summary>
        public string CreateNewText => GetString("CreateNewText");

        /// <summary>
        /// 重命名
        /// </summary>
        public string RenameText => GetString("RenameText");

        /// <summary>
        /// 保存
        /// </summary>
        public string SaveText => GetString("SaveText");

        /// <summary>
        /// 另存为
        /// </summary>
        public string SaveAsText => GetString("SaveAsText");

        /// <summary>
        /// 删除
        /// </summary>
        public string DeleteText => GetString("DeleteText");

        /// <summary>
        /// 导入
        /// </summary>
        public string ImportText => GetString("ImportText");

        /// <summary>
        /// 导出
        /// </summary>
        public string ExportText => GetString("ExportText");

        /// <summary>
        /// 查看
        /// </summary>
        public string ViewText => GetString("ViewText");

        /// <summary>
        /// 编辑
        /// </summary>
        public string EditText => GetString("EditText");

        /// <summary>
        /// 名称
        /// </summary>
        public string NameText => GetString("NameText");

        /// <summary>
        /// 关于
        /// </summary>
        public string AboutText => GetString("AboutText");

        /// <summary>
        /// 全选
        /// </summary>
        public string AllSelectText => GetString("AllSelectText");

        /// <summary>
        /// 帮助(_H)
        /// </summary>
        public string HelpMenuText => GetString("HelpMenuText");

        /// <summary>
        /// 刷新
        /// </summary>
        public string RefreshText => GetString("RefreshText");

        /// <summary>
        /// 系统(_S)
        /// </summary>
        public string SystemMenuText => GetString("SystemMenuText");

        /// <summary>
        /// 模式
        /// </summary>
        public string ModeText => GetString("ModeText");

        /// <summary>
        /// 密码
        /// </summary>
        public string PasswordText => GetString("PasswordText");

        /// <summary>
        /// 管理员密码
        /// </summary>
        public string AdminPasswordText => GetString("AdminPasswordText");

        /// <summary>
        /// 切换语言
        /// </summary>
        public string SwitchLanguageText => GetString("SwitchLanguageText");

        /// <summary>
        /// 语言
        /// </summary>
        public string LanguageText => GetString("LanguageText");

        /// <summary>
        /// 中文
        /// </summary>
        public string ChineseText => GetString("ChineseText");

        /// <summary>
        /// English
        /// </summary>
        public string EnglishText => GetString("EnglishText");

        /// <summary>
        /// 许可认证
        /// </summary>
        public string LicenseCertificationText => GetString("LicenseCertificationText");

        /// <summary>
        /// 机器码
        /// </summary>
        public string MachineCodeText => GetString("MachineCodeText");

        /// <summary>
        /// 选择文件
        /// </summary>
        public string ChoseFileText => GetString("ChoseFileText");

        /// <summary>
        /// 复制
        /// </summary>
        public string CopyText => GetString("CopyText");

        /// <summary>
        /// 粘贴
        /// </summary>
        public string PasteText => GetString("PasteText");

        /// <summary>
        /// 初始化中...
        /// </summary>
        public string InitText => GetString("InitText");

        /// <summary>
        /// [{0}] 区通信检测中...
        /// </summary>
        public string ConnectionCheckingText => GetString("ConnectionCheckingText");

        /// <summary>
        /// [{0}] 区通信成功
        /// </summary>
        public string ConnectSuccessText => GetString("ConnectSuccessText");

        /// <summary>
        /// [{0}] 区通信失败
        /// </summary>
        public string ConnectFailureText => GetString("ConnectFailureText");

        /// <summary>
        /// 老化区索引
        /// </summary>
        public string ZoneIndexText => GetString("ZoneIndexText");

        /// <summary>
        /// 区
        /// </summary>
        public string ZoneText => GetString("ZoneText");

        /// <summary>
        /// {0} 区
        /// </summary>
        public string ZoneFormatText => GetString("ZoneFormatText");

        /// <summary>
        /// 状态
        /// </summary>
        public string StateText => GetString("StateText");

        /// <summary>
        /// 类型
        /// </summary>
        public string TypeText => GetString("TypeText");

        /// <summary>
        /// 规格
        /// </summary>
        public string SpecText => GetString("SpecText");

        /// <summary>
        /// 工位
        /// </summary>
        public string DutText => GetString("DutText");

        /// <summary>
        /// 工位 {0}
        /// </summary>
        public string DutFormatText => GetString("DutFormatText");

        /// <summary>
        /// 行
        /// </summary>
        public string RowText => GetString("RowText");

        /// <summary>
        /// 列
        /// </summary>
        public string ColumnText => GetString("ColumnText");

        /// <summary>
        /// 所属片选
        /// </summary>
        public string BelongChipSelectText => GetString("BelongChipSelectText");

        /// <summary>
        /// 使用的电源
        /// </summary>
        public string UsedDpsText => GetString("UsedDpsText");

        /// <summary>
        /// 关联的管脚
        /// </summary>
        public string LinkedDrText => GetString("LinkedDrText");

        /// <summary>
        /// 管脚
        /// </summary>
        public string DrText => GetString("DrText");

        /// <summary>
        /// 片选
        /// </summary>
        public string CSText => GetString("CSText");

        /// <summary>
        /// 工位屏蔽
        /// </summary>
        public string DutMaskText => GetString("DutMaskText");

        /// <summary>
        /// 器件名称
        /// </summary>
        public string IcNameText => GetString("IcNameText");

        /// <summary>
        /// 器件编辑
        /// </summary>
        public string IcEditText => GetString("IcEditText");

        /// <summary>
        /// 当前器件
        /// </summary>
        public string CurrentIcText => GetString("CurrentIcText");

        /// <summary>
        /// 向量格式转换
        /// </summary>
        public string PatternFormatConvertText => GetString("PatternFormatConvertText");

        /// <summary>
        /// Abm 文件查看器
        /// </summary>
        public string AbmFileViewerText => GetString("AbmFileViewerText");

        /// <summary>
        /// Abm 文件
        /// </summary>
        public string AbmFileText => GetString("AbmFileText");

        /// <summary>
        /// 向量记录
        /// </summary>
        public string VectorRecordText => GetString("VectorRecordText");

        /// <summary>
        /// 起始行:
        /// </summary>
        public string StartRowText => GetString("StartRowText");

        /// <summary>
        /// 第 {0} ~ {1} 条 / 共 {2} 条
        /// </summary>
        public string VectorRecordRangeText => GetString("VectorRecordRangeText");

        /// <summary>
        /// 无向量记录
        /// </summary>
        public string NoVectorRecordText => GetString("NoVectorRecordText");

        /// <summary>
        /// 数字板
        /// </summary>
        public string DigitalBoardText => GetString("DigitalBoardText");

        /// <summary>
        /// 曲线查看
        /// </summary>
        public string ChartViewText => GetString("ChartViewText");

        /// <summary>
        /// 触发设置
        /// </summary>
        public string TriggerSetText => GetString("TriggerSetText");

        /// <summary>
        /// 发送
        /// </summary>
        public string SendParameterText => GetString("SendParameterText");

        /// <summary>
        /// 开始
        /// </summary>
        public string StartBurnText => GetString("StartBurnText");

        /// <summary>
        /// 终止
        /// </summary>
        public string StopBurnText => GetString("StopBurnText");

        /// <summary>
        /// 进入老化界面
        /// </summary>
        public string EnterBurnViewText => GetString("EnterBurnViewText");

        /// <summary>
        /// 重选器件
        /// </summary>
        public string ReSelectIcText => GetString("ReSelectIcText");

        /// <summary>
        /// 关闭报警
        /// </summary>
        public string CloseAlarmText => GetString("CloseAlarmText");

        /// <summary>
        /// 器件库
        /// </summary>
        public string IcLibraryText => GetString("IcLibraryText");

        /// <summary>
        /// 运行策略
        /// </summary>
        public string RunStrategyText => GetString("RunStrategyText");

        /// <summary>
        /// 运行模式
        /// </summary>
        public string RunModeText => GetString("RunModeText");

        /// <summary>
        /// 循环策略
        /// </summary>
        public string LoopStrategyText => GetString("LoopStrategyText");

        /// <summary>
        /// 循环运行中
        /// </summary>
        public string RunInTheLoopText => GetString("RunInTheLoopText");

        /// <summary>
        /// 器件发送进度
        /// </summary>
        public string IcSendProgressText => GetString("IcSendProgressText");

        /// <summary>
        /// 实时温度
        /// </summary>
        public string RealTemperatureText => GetString("RealTemperatureText");

        /// <summary>
        /// 实时温度(℃)
        /// </summary>
        public string RealTemperatureWithUnitText => GetString("RealTemperatureWithUnitText");

        /// <summary>
        /// 目标温度
        /// </summary>
        public string TargetTemperatureText => GetString("TargetTemperatureText");

        /// <summary>
        /// 目标温度(℃)
        /// </summary>
        public string TargetTemperatureWithUnitText => GetString("TargetTemperatureWithUnitText");

        /// <summary>
        /// 温度
        /// </summary>
        public string TemperatureText => GetString("TemperatureText");

        /// <summary>
        /// 温度(℃)
        /// </summary>
        public string TemperatureWithUnitText => GetString("TemperatureWithUnitText");

        /// <summary>
        /// 报警信息
        /// </summary>
        public string AlarmMessageText => GetString("AlarmMessageText");

        /// <summary>
        /// 报警窗口
        /// </summary>
        public string AlarmWindowText => GetString("AlarmWindowText");

        /// <summary>
        /// 关闭烘箱报警
        /// </summary>
        public string CloseOvenAlarmText => GetString("CloseOvenAlarmText");

        /// <summary>
        /// 一键降温
        /// </summary>
        public string OneClickCoolText => GetString("OneClickCoolText");

        /// <summary>
        /// 温控索引
        /// </summary>
        public string ThermostatIndexText => GetString("ThermostatIndexText");

        /// <summary>
        /// 独立温控监视
        /// </summary>
        public string ThermostatMonitorText => GetString("ThermostatMonitorText");

        /// <summary>
        /// 温控使能
        /// </summary>
        public string ThermostatEnableText => GetString("ThermostatEnableText");

        /// <summary>
        /// 独立温控使能关闭
        /// </summary>
        public string ThermostatEnableClosedText => GetString("ThermostatEnableClosedText");

        /// <summary>
        /// 比例系数(Kp)
        /// </summary>
        public string ProportionalCoefficientText => GetString("ProportionalCoefficientText");

        /// <summary>
        /// 积分系数(Ki)
        /// </summary>
        public string IntegralCoefficientText => GetString("IntegralCoefficientText");

        /// <summary>
        /// 微分系数(Kd)
        /// </summary>
        public string DerivativeCoefficientText => GetString("DerivativeCoefficientText");

        /// <summary>
        /// Kp
        /// </summary>
        public string KpText => GetString("KpText");

        /// <summary>
        /// Ki
        /// </summary>
        public string KiText => GetString("KiText");

        /// <summary>
        /// Kd
        /// </summary>
        public string KdText => GetString("KdText");

        /// <summary>
        /// 设置温控系数
        /// </summary>
        public string SetThermostatCoefficientText => GetString("SetThermostatCoefficientText");

        /// <summary>
        /// 重置视图
        /// </summary>
        public string RestViewText => GetString("RestViewText");

        /// <summary>
        /// 电源
        /// </summary>
        public string DpsText => GetString("DpsText");

        /// <summary>
        /// 电源状态
        /// </summary>
        public string DpsStateText => GetString("DpsStateText");

        /// <summary>
        /// 设置电压
        /// </summary>
        public string SetVoltageText => GetString("SetVoltageText");

        /// <summary>
        /// 设置电压 (V)
        /// </summary>
        public string SetVoltageWithUnitText => GetString("SetVoltageWithUnitText");

        /// <summary>
        /// 实时电压 (V)
        /// </summary>
        public string RealVoltageWithUnitText => GetString("RealVoltageWithUnitText");

        /// <summary>
        /// 实时电流 (A)
        /// </summary>
        public string RealCurrentWithUnitText => GetString("RealCurrentWithUnitText");

        /// <summary>
        /// 实时功率 (W)
        /// </summary>
        public string RealPowerWithUnitText => GetString("RealPowerWithUnitText");

        /// <summary>
        /// 电压下限
        /// </summary>
        public string VoltageFloorText => GetString("VoltageFloorText");

        /// <summary>
        /// 电压下限 (V)
        /// </summary>
        public string VoltageFloorWithUnitText => GetString("VoltageFloorWithUnitText");

        /// <summary>
        /// 电压上限
        /// </summary>
        public string VoltageCeilingText => GetString("VoltageCeilingText");

        /// <summary>
        /// 电压上限 (V)
        /// </summary>
        public string VoltageCeilingWithUnitText => GetString("VoltageCeilingWithUnitText");

        /// <summary>
        /// 电流上限
        /// </summary>
        public string CurrentCeilingText => GetString("CurrentCeilingText");

        /// <summary>
        /// 电流上限 (A)
        /// </summary>
        public string CurrentCeilingWithUnitText => GetString("CurrentCeilingWithUnitText");

        /// <summary>
        /// 上升时间
        /// </summary>
        public string RaiseTimeText => GetString("RaiseTimeText");

        /// <summary>
        /// 上升时间 (ms)
        /// </summary>
        public string RaiseTimeWithUnitText => GetString("RaiseTimeWithUnitText");

        /// <summary>
        /// 延时时间
        /// </summary>
        public string DelayText => GetString("DelayText");

        /// <summary>
        /// 延时时间 (ms)
        /// </summary>
        public string DelayWithUnitText => GetString("DelayWithUnitText");

        /// <summary>
        /// 电源设置
        /// </summary>
        public string DpsSettingText => GetString("DpsSettingText");

        /// <summary>
        /// 电源方案
        /// </summary>
        public string DpsPlanText => GetString("DpsPlanText");

        /// <summary>
        /// 电源编辑
        /// </summary>
        public string DpsEditText => GetString("DpsEditText");

        /// <summary>
        /// Excel文件
        /// </summary>
        public string ExcelFileText => GetString("ExcelFileText");

        /// <summary>
        /// 导入方案...
        /// </summary>
        public string ImportDpsPlanText => GetString("ImportDpsPlanText");

        /// <summary>
        /// 导出方案...
        /// </summary>
        public string ExportDpsPlanText => GetString("ExportDpsPlanText");

        /// <summary>
        /// 上电
        /// </summary>
        public string PowerOnStepText => GetString("PowerOnStepText");

        /// <summary>
        /// 下电
        /// </summary>
        public string PowerOffStepText => GetString("PowerOffStepText");

        /// <summary>
        /// 基础信息
        /// </summary>
        public string BaseInfoText => GetString("BaseInfoText");

        /// <summary>
        /// 基础设置
        /// </summary>
        public string BaseSettingText => GetString("BaseSettingText");

        /// <summary>
        /// 流程设置
        /// </summary>
        public string ProcessSettingText => GetString("ProcessSettingText");

        /// <summary>
        /// 步次
        /// </summary>
        public string StepText => GetString("StepText");

        /// <summary>
        /// 步次[{0}]
        /// </summary>
        public string StepFormatText => GetString("StepFormatText");

        /// <summary>
        /// 运行时间
        /// </summary>
        public string RunTimeText => GetString("RunTimeText");

        /// <summary>
        /// 运行次数
        /// </summary>
        public string RunTimesText => GetString("RunTimesText");

        /// <summary>
        /// 将选中步骤设置为循环
        /// </summary>
        public string SetStepsAsLoopText => GetString("SetStepsAsLoopText");

        /// <summary>
        /// 循环模式
        /// </summary>
        public string LoopModeText => GetString("LoopModeText");

        /// <summary>
        /// 循环时间
        /// </summary>
        public string LoopTimeText => GetString("LoopTimeText");

        /// <summary>
        /// 循环次数
        /// </summary>
        public string LoopTimesText => GetString("LoopTimesText");

        /// <summary>
        /// 向量设置
        /// </summary>
        public string VectorSettingText => GetString("VectorSettingText");

        /// <summary>
        /// 向量文件
        /// </summary>
        public string PatternFileText => GetString("PatternFileText");

        /// <summary>
        /// 寄存器文件
        /// </summary>
        public string RegisterFileText => GetString("RegisterFileText");

        /// <summary>
        /// 器件文件
        /// </summary>
        public string IcFileText => GetString("IcFileText");

        /// <summary>
        /// 向量超时
        /// </summary>
        public string PatternTimeoutText => GetString("PatternTimeoutText");

        /// <summary>
        /// 当前向量
        /// </summary>
        public string CurrentPatternText => GetString("CurrentPatternText");

        /// <summary>
        /// 当前向量剩余时间
        /// </summary>
        public string CurrentPatternLeftTimeText => GetString("CurrentPatternLeftTimeText");

        /// <summary>
        /// 当前向量运行时间
        /// </summary>
        public string CurrentPatternCostTimeText => GetString("CurrentPatternCostTimeText");

        /// <summary>
        /// 当前向量设定时间
        /// </summary>
        public string CurrentPatternSetTimeText => GetString("CurrentPatternSetTimeText");

        /// <summary>
        /// 当前向量剩余次数
        /// </summary>
        public string CurrentPatternLeftTimesText => GetString("CurrentPatternLeftTimesText");

        /// <summary>
        /// 当前向量运行次数
        /// </summary>
        public string CurrentPatternCostTimesText => GetString("CurrentPatternCostTimesText");

        /// <summary>
        /// 当前向量设定次数
        /// </summary>
        public string CurrentPatternSetTimesText => GetString("CurrentPatternSetTimesText");

        /// <summary>
        /// 当前步次
        /// </summary>
        public string CurrentStepText => GetString("CurrentStepText");

        /// <summary>
        /// 当前寄存器
        /// </summary>
        public string CurrentRegistersText => GetString("CurrentRegistersText");

        /// <summary>
        /// 当前电源方案
        /// </summary>
        public string CurrentDpsPlanText => GetString("CurrentDpsPlanText");

        /// <summary>
        /// 上电后总运行时间
        /// </summary>
        public string TotalTimeBeforeDpsUpText => GetString("TotalTimeBeforeDpsUpText");

        /// <summary>
        /// 开始时间
        /// </summary>
        public string StartTimeText => GetString("StartTimeText");

        /// <summary>
        /// 数量
        /// </summary>
        public string QuantityText => GetString("QuantityText");

        /// <summary>
        /// 时间
        /// </summary>
        public string TimeText => GetString("TimeText");

        /// <summary>
        /// 修改时间
        /// </summary>
        public string UpdateTimeText => GetString("UpdateTimeText");

        /// <summary>
        /// 次
        /// </summary>
        public string TimesText => GetString("TimesText");

        /// <summary>
        /// 批次号
        /// </summary>
        public string LotText => GetString("LotText");

        /// <summary>
        /// 操作员
        /// </summary>
        public string OperatorText => GetString("OperatorText");

        /// <summary>
        /// 载入模式
        /// </summary>
        public string LoadModeText => GetString("LoadModeText");

        /// <summary>
        /// 强制单步载入
        /// </summary>
        public string ForceStepLoadText => GetString("ForceStepLoadText");

        /// <summary>
        /// 单位
        /// </summary>
        public string UnitText => GetString("UnitText");

        /// <summary>
        /// 工位配置文件
        /// </summary>
        public string DutConfigFileText => GetString("DutConfigFileText");

        /// <summary>
        /// 日志
        /// </summary>
        public string LogText => GetString("LogText");

        /// <summary>
        /// 数据日志
        /// </summary>
        public string DataLogText => GetString("DataLogText");

        /// <summary>
        /// 数据记录间隔
        /// </summary>
        public string LogIntervalText => GetString("LogIntervalText");

        /// <summary>
        /// 报错记录间隔
        /// </summary>
        public string ErrorLogIntervalText => GetString("ErrorLogIntervalText");

        /// <summary>
        /// 清空记录
        /// </summary>
        public string ClearLogsText => GetString("ClearLogsText");

        /// <summary>
        /// 帧过滤器
        /// </summary>
        public string FrameFilterText => GetString("FrameFilterText");

        /// <summary>
        /// 查看列表
        /// </summary>
        public string ViewListText => GetString("ViewListText");

        /// <summary>
        /// CSV文件
        /// </summary>
        public string CsvFileText => GetString("CsvFileText");

        /// <summary>
        /// 数据文件
        /// </summary>
        public string DataFileText => GetString("DataFileText");

        /// <summary>
        /// 日期筛选
        /// </summary>
        public string DateFilterText => GetString("DateFilterText");

        /// <summary>
        /// 筛选
        /// </summary>
        public string FilterText => GetString("FilterText");

        /// <summary>
        /// 首页
        /// </summary>
        public string FirstPageText => GetString("FirstPageText");

        /// <summary>
        /// 上一页
        /// </summary>
        public string PreviousPageText => GetString("PreviousPageText");

        /// <summary>
        /// 下一页
        /// </summary>
        public string NextPageText => GetString("NextPageText");

        /// <summary>
        /// 尾页
        /// </summary>
        public string LastPageText => GetString("LastPageText");

        /// <summary>
        /// 导出为CSV文件
        /// </summary>
        public string ExportAsCsvFileText => GetString("ExportAsCsvFileText");

        /// <summary>
        /// 批量导出
        /// </summary>
        public string BatchExportText => GetString("BatchExportText");

        /// <summary>
        /// 错误行
        /// </summary>
        public string ErrorLineText => GetString("ErrorLineText");

        /// <summary>
        /// 板卡索引
        /// </summary>
        public string BoardIndexText => GetString("BoardIndexText");

        /// <summary>
        /// 固件版本
        /// </summary>
        public string FirmwareVersionText => GetString("FirmwareVersionText");

        /// <summary>
        /// 硬件版本
        /// </summary>
        public string HardwareVersionText => GetString("HardwareVersionText");

        /// <summary>
        /// 设备信息
        /// </summary>
        public string DeviceInfoText => GetString("DeviceInfoText");

        /// <summary>
        /// 查询版本信息
        /// </summary>
        public string GetVersionInfoText => GetString("GetVersionInfoText");

        /// <summary>
        /// 导出版本信息 (所有区)
        /// </summary>
        public string ExportVersionInfoText => GetString("ExportVersionInfoText");

        /// <summary>
        /// 板卡类型
        /// </summary>
        public string BoardTypeText => GetString("BoardTypeText");

        /// <summary>
        /// 固件
        /// </summary>
        public string FirmwareText => GetString("FirmwareText");

        /// <summary>
        /// 固件升级
        /// </summary>
        public string FirmwareUpgradeText => GetString("FirmwareUpgradeText");

        /// <summary>
        /// 升级
        /// </summary>
        public string UpgradeText => GetString("UpgradeText");

        /// <summary>
        /// 注意：升级过程中请勿关闭上位机或设备电源！
        /// </summary>
        public string FirmwareUpgradePromptText => GetString("FirmwareUpgradePromptText");

        /// <summary>
        /// 结果
        /// </summary>
        public string ResultText => GetString("ResultText");

        /// <summary>
        /// 进度
        /// </summary>
        public string ProgressText => GetString("ProgressText");

        /// <summary>
        /// 设备自检
        /// </summary>
        public string DeviceCheckText => GetString("DeviceCheckText");

        /// <summary>
        /// 开始自检
        /// </summary>
        public string StartDeviceCheckText => GetString("StartDeviceCheckText");

        /// <summary>
        /// 自检结果
        /// </summary>
        public string DeviceCheckResultText => GetString("DeviceCheckResultText");

        /// <summary>
        /// 电源自检
        /// </summary>
        public string DpsCheckText => GetString("DpsCheckText");

        /// <summary>
        /// 电源自检脚本
        /// </summary>
        public string DpsCheckScriptText => GetString("DpsCheckScriptText");

        /// <summary>
        /// 运行脚本
        /// </summary>
        public string RunScriptText => GetString("RunScriptText");

        /// <summary>
        /// 选择文件
        /// </summary>
        public string SelectFileText => GetString("SelectFileText");

        /// <summary>
        /// 辅助控制板
        /// </summary>
        public string ControllerText => GetString("ControllerText");

        /// <summary>
        /// 水冷机
        /// </summary>
        public string WaterChillerText => GetString("WaterChillerText");

        /// <summary>
        /// 水冷机状态
        /// </summary>
        public string WaterChillerStatusText => GetString("WaterChillerStatusText");

        /// <summary>
        /// 水冷机报警自动停止老化流程
        /// </summary>
        public string WaterChillerAlarmAutoStopBurnInText => GetString("WaterChillerAlarmAutoStopBurnInText");

        /// <summary>
        /// 阀位 (%)
        /// </summary>
        public string ValveFeedbackWithUnitText => GetString("ValveFeedbackWithUnitText");

        /// <summary>
        /// 阀位控制 (%)
        /// </summary>
        public string ValveControlWithUnitText => GetString("ValveControlWithUnitText");

        /// <summary>
        /// 流量 (L/min)
        /// </summary>
        public string FlowRateWithUnitText => GetString("FlowRateWithUnitText");

        /// <summary>
        /// 老化门
        /// </summary>
        public string DoorText => GetString("DoorText");

        /// <summary>
        /// 已打开
        /// </summary>
        public string DoorOpenedText => GetString("DoorOpenedText");

        /// <summary>
        /// 已关闭
        /// </summary>
        public string DoorClosedText => GetString("DoorClosedText");

        /// <summary>
        /// 三色灯
        /// </summary>
        public string AlarmLightText => GetString("AlarmLightText");

        /// <summary>
        /// 三色灯状态
        /// </summary>
        public string AlarmLightStatusText => GetString("AlarmLightStatusText");

        /// <summary>
        /// 打开
        /// </summary>
        public string OpenText => GetString("OpenText");

        /// <summary>
        /// 关闭
        /// </summary>
        public string CloseText => GetString("CloseText");

        /// <summary>
        /// 应用
        /// </summary>
        public string ApplyText => GetString("ApplyText");

        /// <summary>
        /// 连接成功
        /// </summary>
        public string ConnectedText => GetString("ConnectedText");

        /// <summary>
        /// 断开连接
        /// </summary>
        public string DisconnectedText => GetString("DisconnectedText");


        protected override void OnLanguageChanged()
        {
            OnPropertyChanged(nameof(CurrentLanguage));

            OnPropertyChanged(nameof(MainBoard));

            OnPropertyChanged(nameof(FULL10V10A));

            OnPropertyChanged(nameof(FULL6V25A));

            OnPropertyChanged(nameof(FULL6V50A));

            OnPropertyChanged(nameof(FULL36V05A));

            OnPropertyChanged(nameof(BaseBoard));

            OnPropertyChanged(nameof(DigitalBoard));

            OnPropertyChanged(nameof(AnalogBoard));

            OnPropertyChanged(nameof(PowerBoard));

            OnPropertyChanged(nameof(TempControlBoard));

            OnPropertyChanged(nameof(BurnInBoard));

            OnPropertyChanged(nameof(DeviceCheckItem_Type_00));

            OnPropertyChanged(nameof(DeviceCheckItem_Type_10));

            OnPropertyChanged(nameof(DeviceCheckItem_Type_20));

            OnPropertyChanged(nameof(DeviceCheckItem_Type_30));

            OnPropertyChanged(nameof(DeviceCheckItem_Type_E0));

            OnPropertyChanged(nameof(DeviceCheckItem_Type_EA));

            OnPropertyChanged(nameof(DeviceCheckItem_Item_01));

            OnPropertyChanged(nameof(DeviceCheckItem_Item_02));

            OnPropertyChanged(nameof(DeviceCheckItem_Item_03));

            OnPropertyChanged(nameof(DeviceCheckItem_Item_04));

            OnPropertyChanged(nameof(DeviceCheckItem_Item_05));

            OnPropertyChanged(nameof(DeviceCheckItem_Item_06));

            OnPropertyChanged(nameof(DeviceCheckItem_Item_07));

            OnPropertyChanged(nameof(DeviceCheckItem_Item_08));

            OnPropertyChanged(nameof(DeviceCheckItem_Item_09));

            OnPropertyChanged(nameof(DeviceCheckItem_Item_0A));

            OnPropertyChanged(nameof(DeviceCheckItem_Item_0B));

            OnPropertyChanged(nameof(DeviceCheckItem_Item_0C));

            OnPropertyChanged(nameof(DeviceCheckItem_Item_0D));

            OnPropertyChanged(nameof(DeviceCheckItem_Result_00));

            OnPropertyChanged(nameof(DeviceCheckItem_Result_01));

            OnPropertyChanged(nameof(DeviceCheckItem_Result_02));

            OnPropertyChanged(nameof(DeviceCheckItem_Result_03));

            OnPropertyChanged(nameof(DeviceCheckItem_Result_04));

            OnPropertyChanged(nameof(DeviceCheckItem_Result_05));

            OnPropertyChanged(nameof(DeviceCheckItem_Result_06));

            OnPropertyChanged(nameof(DeviceCheckItem_Result_07));

            OnPropertyChanged(nameof(DeviceCheckItem_Result_08));

            OnPropertyChanged(nameof(DeviceCheckItem_Result_09));

            OnPropertyChanged(nameof(DeviceCheckItem_Result_0A));

            OnPropertyChanged(nameof(DeviceCheckItem_Result_0B));

            OnPropertyChanged(nameof(DeviceCheckItem_Result_0C));

            OnPropertyChanged(nameof(DeviceCheckItem_Result_0D));

            OnPropertyChanged(nameof(DeviceCheckItem_Result_0E));

            OnPropertyChanged(nameof(DeviceCheckItem_Result_0F));

            OnPropertyChanged(nameof(DeviceCheckItem_Result_10));

            OnPropertyChanged(nameof(DeviceCheckItem_Result_11));

            OnPropertyChanged(nameof(DeviceCheckItem_Result_12));

            OnPropertyChanged(nameof(DeviceCheckItem_Result_13));

            OnPropertyChanged(nameof(DeviceCheckItem_Result_14));

            OnPropertyChanged(nameof(Enum_DeviceMode_Production));

            OnPropertyChanged(nameof(Enum_DeviceMode_Engineering));

            OnPropertyChanged(nameof(Enum_DeviceMode_Administrator));

            OnPropertyChanged(nameof(Enum_TimeUnit_Second));

            OnPropertyChanged(nameof(Enum_TimeUnit_Minute));

            OnPropertyChanged(nameof(Enum_TimeUnit_Hour));

            OnPropertyChanged(nameof(Enum_TimeUnit_Day));

            OnPropertyChanged(nameof(Enum_ExecuteMode_Time));

            OnPropertyChanged(nameof(Enum_ExecuteMode_Times));

            OnPropertyChanged(nameof(Enum_ZoneState_Init));

            OnPropertyChanged(nameof(Enum_ZoneState_Idle));

            OnPropertyChanged(nameof(Enum_ZoneState_Ready));

            OnPropertyChanged(nameof(Enum_ZoneState_PowerUp));

            OnPropertyChanged(nameof(Enum_ZoneState_Burning));

            OnPropertyChanged(nameof(Enum_ZoneState_PowerDown));

            OnPropertyChanged(nameof(Enum_ZoneState_Stop));

            OnPropertyChanged(nameof(Enum_ZoneState_Transition));

            OnPropertyChanged(nameof(Enum_ZoneState_DeviceChecking));

            OnPropertyChanged(nameof(Enum_ZoneState_DpsChecking));

            OnPropertyChanged(nameof(Enum_ZoneState_Upgrading));

            OnPropertyChanged(nameof(Enum_ZoneState_Offline));

            OnPropertyChanged(nameof(Enum_ZoneState_Sending));

            OnPropertyChanged(nameof(Enum_ZoneState_DeviceCheckFail));

            OnPropertyChanged(nameof(Enum_ZoneState_IcError));

            OnPropertyChanged(nameof(Enum_ZoneState_Error));

            OnPropertyChanged(nameof(Enum_LoadMode_Default));

            OnPropertyChanged(nameof(Enum_LoadMode_Step));

            OnPropertyChanged(nameof(Enum_DutState_Idle));

            OnPropertyChanged(nameof(Enum_DutState_Test));

            OnPropertyChanged(nameof(Enum_DutState_Pass));

            OnPropertyChanged(nameof(Enum_DutState_Fail));

            OnPropertyChanged(nameof(Enum_DutState_Ignore));

            OnPropertyChanged(nameof(Enum_BoardType_BurnInBoard));

            OnPropertyChanged(nameof(Enum_DpsState_Off));

            OnPropertyChanged(nameof(Enum_DpsState_OutputOv));

            OnPropertyChanged(nameof(Enum_DpsState_OutputOc));

            OnPropertyChanged(nameof(Enum_DpsState_InputOvUv));

            OnPropertyChanged(nameof(Enum_DpsState_ChipOt));

            OnPropertyChanged(nameof(Enum_DpsState_CommLogicFault));

            OnPropertyChanged(nameof(Enum_DpsState_VendorCustomFault));

            OnPropertyChanged(nameof(Enum_DpsState_PgAbnormal));

            OnPropertyChanged(nameof(Enum_DpsState_FaultSummary));

            OnPropertyChanged(nameof(Enum_DpsState_OutputUv));

            OnPropertyChanged(nameof(Enum_DpsState_OutputCurrentWarning));

            OnPropertyChanged(nameof(Enum_DpsState_TemperatureWarning));

            OnPropertyChanged(nameof(Enum_DpsState_MosPowerLoopFault));

            OnPropertyChanged(nameof(Enum_DpsState_OtherFault));

            OnPropertyChanged(nameof(Enum_DpsState_Runing));

            OnPropertyChanged(nameof(Enum_PatternErrorType_Load));

            OnPropertyChanged(nameof(Enum_PatternErrorType_Decode));

            OnPropertyChanged(nameof(Enum_PatternErrorType_Timeout));

            OnPropertyChanged(nameof(Enum_TriggerOutputType_Close));

            OnPropertyChanged(nameof(Enum_TriggerOutputType_Signal));

            OnPropertyChanged(nameof(Enum_TriggerOutputType_Sync));

            OnPropertyChanged(nameof(Enum_UpgradeState_Updating));

            OnPropertyChanged(nameof(Enum_UpgradeState_Finish));

            OnPropertyChanged(nameof(Enum_UpgradeState_Erase));

            OnPropertyChanged(nameof(Enum_UpgradeState_SwitchBoardFail));

            OnPropertyChanged(nameof(Enum_UpgradeState_WriteTimeFail));

            OnPropertyChanged(nameof(Enum_UpgradeState_ReadFlashIdFail));

            OnPropertyChanged(nameof(Enum_UpgradeState_TimeOut));

            OnPropertyChanged(nameof(Enum_UpgradeState_Other));

            OnPropertyChanged(nameof(Enum_UpgradeState_CommunicateFail));

            OnPropertyChanged(nameof(Enum_UpgradeState_DataVerifyFail));

            OnPropertyChanged(nameof(Enum_UpgradeState_Error));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_Version));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_ControlAndState));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_BurnInBoardInsertState));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_DpsState));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_CurrentDpsPlan));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_BurnState));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_CompareError));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_Trigger));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_DpsPlanCount));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_DpsPlan));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_PatternCount));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_Pattern));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_RegisterCount));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_Register));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_UpSet));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_StepSet));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_DownSet));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_SpiSet));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_ConfigFinish));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_Upgrade));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_UpgradeFinish));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_DeviceCheck));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_DpsCheck));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_Thermostat));

            OnPropertyChanged(nameof(Enum_ZoneFunctionCode_ThermostatPID));

            OnPropertyChanged(nameof(Enum_LogLevel_Trace));

            OnPropertyChanged(nameof(Enum_LogLevel_Debug));

            OnPropertyChanged(nameof(Enum_LogLevel_Info));

            OnPropertyChanged(nameof(Enum_LogLevel_Warn));

            OnPropertyChanged(nameof(Enum_LogLevel_Error));

            OnPropertyChanged(nameof(Enum_LogLevel_Fatal));

            OnPropertyChanged(nameof(Enum_LightAlarmState_Red));

            OnPropertyChanged(nameof(Enum_LightAlarmState_Yellow));

            OnPropertyChanged(nameof(Enum_LightAlarmState_Green));

            OnPropertyChanged(nameof(Enum_LightAlarmState_Alarming));

            OnPropertyChanged(nameof(Enum_WaterCoolerState_Running));

            OnPropertyChanged(nameof(Enum_WaterCoolerState_Idle));

            OnPropertyChanged(nameof(Enum_WaterCoolerState_Fault));

            OnPropertyChanged(nameof(Enum_ControllerFunctionCode_ChillerFeedback));

            OnPropertyChanged(nameof(Enum_ControllerFunctionCode_WaterValveControlFeedback));

            OnPropertyChanged(nameof(Enum_ControllerFunctionCode_DoorControlFeedback));

            OnPropertyChanged(nameof(Enum_ControllerFunctionCode_AlarmLightControlFeedback));

            OnPropertyChanged(nameof(AppHasLaunchedMessage));

            OnPropertyChanged(nameof(AppStartMessage));

            OnPropertyChanged(nameof(AppExitMessage));

            OnPropertyChanged(nameof(InvalidPasswordMessage));

            OnPropertyChanged(nameof(UnhandledExceptionMessage));

            OnPropertyChanged(nameof(SendIcFailureMessage));

            OnPropertyChanged(nameof(BurnStartFailureMessage));

            OnPropertyChanged(nameof(BurnStopFailureMessage));

            OnPropertyChanged(nameof(ReceiveBusyDropMessage));

            OnPropertyChanged(nameof(ErrorQueueFullMessage));

            OnPropertyChanged(nameof(FileImportSuccessMessage));

            OnPropertyChanged(nameof(FileImportFailureMessage));

            OnPropertyChanged(nameof(FileExportSuccessMessage));

            OnPropertyChanged(nameof(FileExportFailureMessage));

            OnPropertyChanged(nameof(FileNotExistMessage));

            OnPropertyChanged(nameof(DeleteAskMessage));

            OnPropertyChanged(nameof(ImportIcFileExistMessage));

            OnPropertyChanged(nameof(ImportIcNameExistsMessage));

            OnPropertyChanged(nameof(NameNotNullMessage));

            OnPropertyChanged(nameof(NameNotExceedMessage));

            OnPropertyChanged(nameof(NameExistMessage));

            OnPropertyChanged(nameof(DeviceConfigParseFailureMessage));

            OnPropertyChanged(nameof(MustBeInRangeMessage));

            OnPropertyChanged(nameof(ValidStringRuleMessage));

            OnPropertyChanged(nameof(FileParseErrorMessage));

            OnPropertyChanged(nameof(FileLengthErrorMessage));

            OnPropertyChanged(nameof(AbmFileNotMatchMessage));

            OnPropertyChanged(nameof(AnalysisFrameErrorMessage));

            OnPropertyChanged(nameof(Crc32NotMatchMessage));

            OnPropertyChanged(nameof(FrameEndingNotMatchMessage));

            OnPropertyChanged(nameof(InvalidFrameLengthMessage));

            OnPropertyChanged(nameof(PluggedMessage));

            OnPropertyChanged(nameof(UnpluggedMessage));

            OnPropertyChanged(nameof(PleaseSetMessage));

            OnPropertyChanged(nameof(AtLeastOneStepMessage));

            OnPropertyChanged(nameof(AtLeastOneSubStepMessage));

            OnPropertyChanged(nameof(StateMessage));

            OnPropertyChanged(nameof(IcErrorMessage));

            OnPropertyChanged(nameof(SendIcDataMessage));

            OnPropertyChanged(nameof(UnsupportedDataFileMessage));

            OnPropertyChanged(nameof(UpgradeSelectZoneMessage));

            OnPropertyChanged(nameof(UpgradeSelectFirmwareMessage));

            OnPropertyChanged(nameof(UpgradeFilePrefixMismatchMessage));

            OnPropertyChanged(nameof(DpsCheckScriptDpsNotFoundMessage));

            OnPropertyChanged(nameof(DpsCheckScriptParameterErrorMessage));

            OnPropertyChanged(nameof(DpsCheckIsNotPermittedMessage));

            OnPropertyChanged(nameof(DpsCheckAskMessage));

            OnPropertyChanged(nameof(ZoneDpsErrorMessage));

            OnPropertyChanged(nameof(ZoneVIHErrorMessage));

            OnPropertyChanged(nameof(ZonePatternErrorMessage));

            OnPropertyChanged(nameof(ZoneDeviceErrorMessage));

            OnPropertyChanged(nameof(StepRunInfoMessage));

            OnPropertyChanged(nameof(RunDpsCheckScriptMessage));

            OnPropertyChanged(nameof(DpsCheckResultMessage));

            OnPropertyChanged(nameof(TriggerDrSetSuccessMessage));

            OnPropertyChanged(nameof(ForceExitOnTimeoutMessage));

            OnPropertyChanged(nameof(SplitCharUnsupportedMessage));

            OnPropertyChanged(nameof(SplitCharInvalidMessage));

            OnPropertyChanged(nameof(BurnInBoardNotParsedMessage));

            OnPropertyChanged(nameof(LoopStepMissingMessage));

            OnPropertyChanged(nameof(LoopRangeInvalidMessage));

            OnPropertyChanged(nameof(LoopContainsPowerMessage));

            OnPropertyChanged(nameof(LoopSelectConsecutiveMessage));

            OnPropertyChanged(nameof(LoopOverlapMessage));

            OnPropertyChanged(nameof(LoopStartNotFoundMessage));

            OnPropertyChanged(nameof(LoopEndNotFoundMessage));

            OnPropertyChanged(nameof(ZoneNotInBurnMessage));

            OnPropertyChanged(nameof(ProcessStepTypeUnknownMessage));

            OnPropertyChanged(nameof(WorkerThreadStartedMessage));

            OnPropertyChanged(nameof(WorkerThreadEndedMessage));

            OnPropertyChanged(nameof(PayloadLengthMessage));

            OnPropertyChanged(nameof(VisualChildIndexOutOfRangeMessage));

            OnPropertyChanged(nameof(JobObjectSetInformationFailedMessage));

            OnPropertyChanged(nameof(ThermostatCoefficientSetSuccessMessage));

            OnPropertyChanged(nameof(ZoneBackgroundTaskErrorMessage));

            OnPropertyChanged(nameof(IllegalDongleMessage));

            OnPropertyChanged(nameof(DongleExpireMessage));

            OnPropertyChanged(nameof(ConceptText));

            OnPropertyChanged(nameof(SloganText));

            OnPropertyChanged(nameof(SwitchThemeText));

            OnPropertyChanged(nameof(ConfirmText));

            OnPropertyChanged(nameof(CancelText));

            OnPropertyChanged(nameof(CreateNewText));

            OnPropertyChanged(nameof(RenameText));

            OnPropertyChanged(nameof(SaveText));

            OnPropertyChanged(nameof(SaveAsText));

            OnPropertyChanged(nameof(DeleteText));

            OnPropertyChanged(nameof(ImportText));

            OnPropertyChanged(nameof(ExportText));

            OnPropertyChanged(nameof(ViewText));

            OnPropertyChanged(nameof(EditText));

            OnPropertyChanged(nameof(NameText));

            OnPropertyChanged(nameof(AboutText));

            OnPropertyChanged(nameof(AllSelectText));

            OnPropertyChanged(nameof(HelpMenuText));

            OnPropertyChanged(nameof(RefreshText));

            OnPropertyChanged(nameof(SystemMenuText));

            OnPropertyChanged(nameof(ModeText));

            OnPropertyChanged(nameof(PasswordText));

            OnPropertyChanged(nameof(AdminPasswordText));

            OnPropertyChanged(nameof(SwitchLanguageText));

            OnPropertyChanged(nameof(LanguageText));

            OnPropertyChanged(nameof(ChineseText));

            OnPropertyChanged(nameof(EnglishText));

            OnPropertyChanged(nameof(LicenseCertificationText));

            OnPropertyChanged(nameof(MachineCodeText));

            OnPropertyChanged(nameof(ChoseFileText));

            OnPropertyChanged(nameof(CopyText));

            OnPropertyChanged(nameof(PasteText));

            OnPropertyChanged(nameof(InitText));

            OnPropertyChanged(nameof(ConnectionCheckingText));

            OnPropertyChanged(nameof(ConnectSuccessText));

            OnPropertyChanged(nameof(ConnectFailureText));

            OnPropertyChanged(nameof(ZoneIndexText));

            OnPropertyChanged(nameof(ZoneText));

            OnPropertyChanged(nameof(ZoneFormatText));

            OnPropertyChanged(nameof(StateText));

            OnPropertyChanged(nameof(TypeText));

            OnPropertyChanged(nameof(SpecText));

            OnPropertyChanged(nameof(DutText));

            OnPropertyChanged(nameof(DutFormatText));

            OnPropertyChanged(nameof(RowText));

            OnPropertyChanged(nameof(ColumnText));

            OnPropertyChanged(nameof(BelongChipSelectText));

            OnPropertyChanged(nameof(UsedDpsText));

            OnPropertyChanged(nameof(LinkedDrText));

            OnPropertyChanged(nameof(DrText));

            OnPropertyChanged(nameof(CSText));

            OnPropertyChanged(nameof(DutMaskText));

            OnPropertyChanged(nameof(IcNameText));

            OnPropertyChanged(nameof(IcEditText));

            OnPropertyChanged(nameof(CurrentIcText));

            OnPropertyChanged(nameof(PatternFormatConvertText));

            OnPropertyChanged(nameof(AbmFileViewerText));

            OnPropertyChanged(nameof(AbmFileText));

            OnPropertyChanged(nameof(VectorRecordText));

            OnPropertyChanged(nameof(StartRowText));

            OnPropertyChanged(nameof(VectorRecordRangeText));

            OnPropertyChanged(nameof(NoVectorRecordText));

            OnPropertyChanged(nameof(DigitalBoardText));

            OnPropertyChanged(nameof(ChartViewText));

            OnPropertyChanged(nameof(TriggerSetText));

            OnPropertyChanged(nameof(SendParameterText));

            OnPropertyChanged(nameof(StartBurnText));

            OnPropertyChanged(nameof(StopBurnText));

            OnPropertyChanged(nameof(EnterBurnViewText));

            OnPropertyChanged(nameof(ReSelectIcText));

            OnPropertyChanged(nameof(CloseAlarmText));

            OnPropertyChanged(nameof(IcLibraryText));

            OnPropertyChanged(nameof(RunStrategyText));

            OnPropertyChanged(nameof(RunModeText));

            OnPropertyChanged(nameof(LoopStrategyText));

            OnPropertyChanged(nameof(RunInTheLoopText));

            OnPropertyChanged(nameof(IcSendProgressText));

            OnPropertyChanged(nameof(RealTemperatureText));

            OnPropertyChanged(nameof(RealTemperatureWithUnitText));

            OnPropertyChanged(nameof(TargetTemperatureText));

            OnPropertyChanged(nameof(TargetTemperatureWithUnitText));

            OnPropertyChanged(nameof(TemperatureText));

            OnPropertyChanged(nameof(TemperatureWithUnitText));

            OnPropertyChanged(nameof(AlarmMessageText));

            OnPropertyChanged(nameof(AlarmWindowText));

            OnPropertyChanged(nameof(CloseOvenAlarmText));

            OnPropertyChanged(nameof(OneClickCoolText));

            OnPropertyChanged(nameof(ThermostatIndexText));

            OnPropertyChanged(nameof(ThermostatMonitorText));

            OnPropertyChanged(nameof(ThermostatEnableText));

            OnPropertyChanged(nameof(ThermostatEnableClosedText));

            OnPropertyChanged(nameof(ProportionalCoefficientText));

            OnPropertyChanged(nameof(IntegralCoefficientText));

            OnPropertyChanged(nameof(DerivativeCoefficientText));

            OnPropertyChanged(nameof(KpText));

            OnPropertyChanged(nameof(KiText));

            OnPropertyChanged(nameof(KdText));

            OnPropertyChanged(nameof(SetThermostatCoefficientText));

            OnPropertyChanged(nameof(RestViewText));

            OnPropertyChanged(nameof(DpsText));

            OnPropertyChanged(nameof(DpsStateText));

            OnPropertyChanged(nameof(SetVoltageText));

            OnPropertyChanged(nameof(SetVoltageWithUnitText));

            OnPropertyChanged(nameof(RealVoltageWithUnitText));

            OnPropertyChanged(nameof(RealCurrentWithUnitText));

            OnPropertyChanged(nameof(RealPowerWithUnitText));

            OnPropertyChanged(nameof(VoltageFloorText));

            OnPropertyChanged(nameof(VoltageFloorWithUnitText));

            OnPropertyChanged(nameof(VoltageCeilingText));

            OnPropertyChanged(nameof(VoltageCeilingWithUnitText));

            OnPropertyChanged(nameof(CurrentCeilingText));

            OnPropertyChanged(nameof(CurrentCeilingWithUnitText));

            OnPropertyChanged(nameof(RaiseTimeText));

            OnPropertyChanged(nameof(RaiseTimeWithUnitText));

            OnPropertyChanged(nameof(DelayText));

            OnPropertyChanged(nameof(DelayWithUnitText));

            OnPropertyChanged(nameof(DpsSettingText));

            OnPropertyChanged(nameof(DpsPlanText));

            OnPropertyChanged(nameof(DpsEditText));

            OnPropertyChanged(nameof(ExcelFileText));

            OnPropertyChanged(nameof(ImportDpsPlanText));

            OnPropertyChanged(nameof(ExportDpsPlanText));

            OnPropertyChanged(nameof(PowerOnStepText));

            OnPropertyChanged(nameof(PowerOffStepText));

            OnPropertyChanged(nameof(BaseInfoText));

            OnPropertyChanged(nameof(BaseSettingText));

            OnPropertyChanged(nameof(ProcessSettingText));

            OnPropertyChanged(nameof(StepText));

            OnPropertyChanged(nameof(StepFormatText));

            OnPropertyChanged(nameof(RunTimeText));

            OnPropertyChanged(nameof(RunTimesText));

            OnPropertyChanged(nameof(SetStepsAsLoopText));

            OnPropertyChanged(nameof(LoopModeText));

            OnPropertyChanged(nameof(LoopTimeText));

            OnPropertyChanged(nameof(LoopTimesText));

            OnPropertyChanged(nameof(VectorSettingText));

            OnPropertyChanged(nameof(PatternFileText));

            OnPropertyChanged(nameof(RegisterFileText));

            OnPropertyChanged(nameof(IcFileText));

            OnPropertyChanged(nameof(PatternTimeoutText));

            OnPropertyChanged(nameof(CurrentPatternText));

            OnPropertyChanged(nameof(CurrentPatternLeftTimeText));

            OnPropertyChanged(nameof(CurrentPatternCostTimeText));

            OnPropertyChanged(nameof(CurrentPatternSetTimeText));

            OnPropertyChanged(nameof(CurrentPatternLeftTimesText));

            OnPropertyChanged(nameof(CurrentPatternCostTimesText));

            OnPropertyChanged(nameof(CurrentPatternSetTimesText));

            OnPropertyChanged(nameof(CurrentStepText));

            OnPropertyChanged(nameof(CurrentRegistersText));

            OnPropertyChanged(nameof(CurrentDpsPlanText));

            OnPropertyChanged(nameof(TotalTimeBeforeDpsUpText));

            OnPropertyChanged(nameof(StartTimeText));

            OnPropertyChanged(nameof(QuantityText));

            OnPropertyChanged(nameof(TimeText));

            OnPropertyChanged(nameof(UpdateTimeText));

            OnPropertyChanged(nameof(TimesText));

            OnPropertyChanged(nameof(LotText));

            OnPropertyChanged(nameof(OperatorText));

            OnPropertyChanged(nameof(LoadModeText));

            OnPropertyChanged(nameof(ForceStepLoadText));

            OnPropertyChanged(nameof(UnitText));

            OnPropertyChanged(nameof(DutConfigFileText));

            OnPropertyChanged(nameof(LogText));

            OnPropertyChanged(nameof(DataLogText));

            OnPropertyChanged(nameof(LogIntervalText));

            OnPropertyChanged(nameof(ErrorLogIntervalText));

            OnPropertyChanged(nameof(ClearLogsText));

            OnPropertyChanged(nameof(FrameFilterText));

            OnPropertyChanged(nameof(ViewListText));

            OnPropertyChanged(nameof(CsvFileText));

            OnPropertyChanged(nameof(DataFileText));

            OnPropertyChanged(nameof(DateFilterText));

            OnPropertyChanged(nameof(FilterText));

            OnPropertyChanged(nameof(FirstPageText));

            OnPropertyChanged(nameof(PreviousPageText));

            OnPropertyChanged(nameof(NextPageText));

            OnPropertyChanged(nameof(LastPageText));

            OnPropertyChanged(nameof(ExportAsCsvFileText));

            OnPropertyChanged(nameof(BatchExportText));

            OnPropertyChanged(nameof(ErrorLineText));

            OnPropertyChanged(nameof(BoardIndexText));

            OnPropertyChanged(nameof(FirmwareVersionText));

            OnPropertyChanged(nameof(HardwareVersionText));

            OnPropertyChanged(nameof(DeviceInfoText));

            OnPropertyChanged(nameof(GetVersionInfoText));

            OnPropertyChanged(nameof(ExportVersionInfoText));

            OnPropertyChanged(nameof(BoardTypeText));

            OnPropertyChanged(nameof(FirmwareText));

            OnPropertyChanged(nameof(FirmwareUpgradeText));

            OnPropertyChanged(nameof(UpgradeText));

            OnPropertyChanged(nameof(FirmwareUpgradePromptText));

            OnPropertyChanged(nameof(ResultText));

            OnPropertyChanged(nameof(ProgressText));

            OnPropertyChanged(nameof(DeviceCheckText));

            OnPropertyChanged(nameof(StartDeviceCheckText));

            OnPropertyChanged(nameof(DeviceCheckResultText));

            OnPropertyChanged(nameof(DpsCheckText));

            OnPropertyChanged(nameof(DpsCheckScriptText));

            OnPropertyChanged(nameof(RunScriptText));

            OnPropertyChanged(nameof(SelectFileText));

            OnPropertyChanged(nameof(ControllerText));

            OnPropertyChanged(nameof(WaterChillerText));

            OnPropertyChanged(nameof(WaterChillerStatusText));

            OnPropertyChanged(nameof(WaterChillerAlarmAutoStopBurnInText));

            OnPropertyChanged(nameof(ValveFeedbackWithUnitText));

            OnPropertyChanged(nameof(ValveControlWithUnitText));

            OnPropertyChanged(nameof(FlowRateWithUnitText));

            OnPropertyChanged(nameof(DoorText));

            OnPropertyChanged(nameof(DoorOpenedText));

            OnPropertyChanged(nameof(DoorClosedText));

            OnPropertyChanged(nameof(AlarmLightText));

            OnPropertyChanged(nameof(AlarmLightStatusText));

            OnPropertyChanged(nameof(OpenText));

            OnPropertyChanged(nameof(CloseText));

            OnPropertyChanged(nameof(ApplyText));

            OnPropertyChanged(nameof(ConnectedText));

            OnPropertyChanged(nameof(DisconnectedText));

        }
    }

    public static class LangKey
    {

         /// <summary>
        /// 主控板
        /// </summary>
        public const string MainBoard = nameof(MainBoard);

         /// <summary>
        /// 全砖10V10A
        /// </summary>
        public const string FULL10V10A = nameof(FULL10V10A);

         /// <summary>
        /// 全砖6V25A
        /// </summary>
        public const string FULL6V25A = nameof(FULL6V25A);

         /// <summary>
        /// 全砖6V50A
        /// </summary>
        public const string FULL6V50A = nameof(FULL6V50A);

         /// <summary>
        /// 全砖36V5A
        /// </summary>
        public const string FULL36V05A = nameof(FULL36V05A);

         /// <summary>
        /// 底板
        /// </summary>
        public const string BaseBoard = nameof(BaseBoard);

         /// <summary>
        /// 数字板
        /// </summary>
        public const string DigitalBoard = nameof(DigitalBoard);

         /// <summary>
        /// 模拟板
        /// </summary>
        public const string AnalogBoard = nameof(AnalogBoard);

         /// <summary>
        /// 电源板
        /// </summary>
        public const string PowerBoard = nameof(PowerBoard);

         /// <summary>
        /// 温控板
        /// </summary>
        public const string TempControlBoard = nameof(TempControlBoard);

         /// <summary>
        /// 老化板
        /// </summary>
        public const string BurnInBoard = nameof(BurnInBoard);

         /// <summary>
        /// 主控板
        /// </summary>
        public const string DeviceCheckItem_Type_00 = nameof(DeviceCheckItem_Type_00);

         /// <summary>
        /// 底板
        /// </summary>
        public const string DeviceCheckItem_Type_10 = nameof(DeviceCheckItem_Type_10);

         /// <summary>
        /// 数字板
        /// </summary>
        public const string DeviceCheckItem_Type_20 = nameof(DeviceCheckItem_Type_20);

         /// <summary>
        /// 电源板
        /// </summary>
        public const string DeviceCheckItem_Type_30 = nameof(DeviceCheckItem_Type_30);

         /// <summary>
        /// 竖向板
        /// </summary>
        public const string DeviceCheckItem_Type_E0 = nameof(DeviceCheckItem_Type_E0);

         /// <summary>
        /// 老化板
        /// </summary>
        public const string DeviceCheckItem_Type_EA = nameof(DeviceCheckItem_Type_EA);

         /// <summary>
        /// 环境变量
        /// </summary>
        public const string DeviceCheckItem_Item_01 = nameof(DeviceCheckItem_Item_01);

         /// <summary>
        /// 配置文件
        /// </summary>
        public const string DeviceCheckItem_Item_02 = nameof(DeviceCheckItem_Item_02);

         /// <summary>
        /// EEPROM
        /// </summary>
        public const string DeviceCheckItem_Item_03 = nameof(DeviceCheckItem_Item_03);

         /// <summary>
        /// 扩展I/O
        /// </summary>
        public const string DeviceCheckItem_Item_04 = nameof(DeviceCheckItem_Item_04);

         /// <summary>
        /// 电源模块
        /// </summary>
        public const string DeviceCheckItem_Item_05 = nameof(DeviceCheckItem_Item_05);

         /// <summary>
        /// DAC自检
        /// </summary>
        public const string DeviceCheckItem_Item_06 = nameof(DeviceCheckItem_Item_06);

         /// <summary>
        /// FPGA自检
        /// </summary>
        public const string DeviceCheckItem_Item_07 = nameof(DeviceCheckItem_Item_07);

         /// <summary>
        /// 电源自检(XADC)
        /// </summary>
        public const string DeviceCheckItem_Item_08 = nameof(DeviceCheckItem_Item_08);

         /// <summary>
        /// FLASH自检
        /// </summary>
        public const string DeviceCheckItem_Item_09 = nameof(DeviceCheckItem_Item_09);

         /// <summary>
        /// PL机型自检
        /// </summary>
        public const string DeviceCheckItem_Item_0A = nameof(DeviceCheckItem_Item_0A);

         /// <summary>
        /// 温控自检
        /// </summary>
        public const string DeviceCheckItem_Item_0B = nameof(DeviceCheckItem_Item_0B);

         /// <summary>
        /// COMPARE VREF自检
        /// </summary>
        public const string DeviceCheckItem_Item_0C = nameof(DeviceCheckItem_Item_0C);

         /// <summary>
        /// Dps VIN自检
        /// </summary>
        public const string DeviceCheckItem_Item_0D = nameof(DeviceCheckItem_Item_0D);

         /// <summary>
        /// 通过
        /// </summary>
        public const string DeviceCheckItem_Result_00 = nameof(DeviceCheckItem_Result_00);

         /// <summary>
        /// 环境变量丢失
        /// </summary>
        public const string DeviceCheckItem_Result_01 = nameof(DeviceCheckItem_Result_01);

         /// <summary>
        /// 配置文件不存在
        /// </summary>
        public const string DeviceCheckItem_Result_02 = nameof(DeviceCheckItem_Result_02);

         /// <summary>
        /// 配置文件格式错误
        /// </summary>
        public const string DeviceCheckItem_Result_03 = nameof(DeviceCheckItem_Result_03);

         /// <summary>
        /// EEPROM通信错误
        /// </summary>
        public const string DeviceCheckItem_Result_04 = nameof(DeviceCheckItem_Result_04);

         /// <summary>
        /// I/O扩展芯片通信错误
        /// </summary>
        public const string DeviceCheckItem_Result_05 = nameof(DeviceCheckItem_Result_05);

         /// <summary>
        /// ADC通信错误
        /// </summary>
        public const string DeviceCheckItem_Result_06 = nameof(DeviceCheckItem_Result_06);

         /// <summary>
        /// 电源模块通信错误
        /// </summary>
        public const string DeviceCheckItem_Result_07 = nameof(DeviceCheckItem_Result_07);

         /// <summary>
        /// 电源模块混插
        /// </summary>
        public const string DeviceCheckItem_Result_08 = nameof(DeviceCheckItem_Result_08);

         /// <summary>
        /// 电源模块固件错误
        /// </summary>
        public const string DeviceCheckItem_Result_09 = nameof(DeviceCheckItem_Result_09);

         /// <summary>
        /// LVDS寄存器通信错误
        /// </summary>
        public const string DeviceCheckItem_Result_0A = nameof(DeviceCheckItem_Result_0A);

         /// <summary>
        /// LVDS数据流通信错误
        /// </summary>
        public const string DeviceCheckItem_Result_0B = nameof(DeviceCheckItem_Result_0B);

         /// <summary>
        /// 电源通信错误
        /// </summary>
        public const string DeviceCheckItem_Result_0C = nameof(DeviceCheckItem_Result_0C);

         /// <summary>
        /// 电源电压错误
        /// </summary>
        public const string DeviceCheckItem_Result_0D = nameof(DeviceCheckItem_Result_0D);

         /// <summary>
        /// FLASH选择错误(打开)
        /// </summary>
        public const string DeviceCheckItem_Result_0E = nameof(DeviceCheckItem_Result_0E);

         /// <summary>
        /// FLASH通信错误
        /// </summary>
        public const string DeviceCheckItem_Result_0F = nameof(DeviceCheckItem_Result_0F);

         /// <summary>
        /// FLASH选择错误(关闭)
        /// </summary>
        public const string DeviceCheckItem_Result_10 = nameof(DeviceCheckItem_Result_10);

         /// <summary>
        /// PL机型读取错误(AXIBUS)
        /// </summary>
        public const string DeviceCheckItem_Result_11 = nameof(DeviceCheckItem_Result_11);

         /// <summary>
        /// ADC通信错误(SPI)
        /// </summary>
        public const string DeviceCheckItem_Result_12 = nameof(DeviceCheckItem_Result_12);

         /// <summary>
        /// COMPARE VREF 打开错误
        /// </summary>
        public const string DeviceCheckItem_Result_13 = nameof(DeviceCheckItem_Result_13);

         /// <summary>
        /// Dps VIN 打开错误
        /// </summary>
        public const string DeviceCheckItem_Result_14 = nameof(DeviceCheckItem_Result_14);

         /// <summary>
        /// 生产模式
        /// </summary>
        public const string Enum_DeviceMode_Production = nameof(Enum_DeviceMode_Production);

         /// <summary>
        /// 工程模式
        /// </summary>
        public const string Enum_DeviceMode_Engineering = nameof(Enum_DeviceMode_Engineering);

         /// <summary>
        /// 管理员模式
        /// </summary>
        public const string Enum_DeviceMode_Administrator = nameof(Enum_DeviceMode_Administrator);

         /// <summary>
        /// 秒
        /// </summary>
        public const string Enum_TimeUnit_Second = nameof(Enum_TimeUnit_Second);

         /// <summary>
        /// 分钟
        /// </summary>
        public const string Enum_TimeUnit_Minute = nameof(Enum_TimeUnit_Minute);

         /// <summary>
        /// 小时
        /// </summary>
        public const string Enum_TimeUnit_Hour = nameof(Enum_TimeUnit_Hour);

         /// <summary>
        /// 天
        /// </summary>
        public const string Enum_TimeUnit_Day = nameof(Enum_TimeUnit_Day);

         /// <summary>
        /// 时间
        /// </summary>
        public const string Enum_ExecuteMode_Time = nameof(Enum_ExecuteMode_Time);

         /// <summary>
        /// 次数
        /// </summary>
        public const string Enum_ExecuteMode_Times = nameof(Enum_ExecuteMode_Times);

         /// <summary>
        /// 初始化中
        /// </summary>
        public const string Enum_ZoneState_Init = nameof(Enum_ZoneState_Init);

         /// <summary>
        /// 空闲
        /// </summary>
        public const string Enum_ZoneState_Idle = nameof(Enum_ZoneState_Idle);

         /// <summary>
        /// 就绪
        /// </summary>
        public const string Enum_ZoneState_Ready = nameof(Enum_ZoneState_Ready);

         /// <summary>
        /// 上电中
        /// </summary>
        public const string Enum_ZoneState_PowerUp = nameof(Enum_ZoneState_PowerUp);

         /// <summary>
        /// 老化中
        /// </summary>
        public const string Enum_ZoneState_Burning = nameof(Enum_ZoneState_Burning);

         /// <summary>
        /// 下电中
        /// </summary>
        public const string Enum_ZoneState_PowerDown = nameof(Enum_ZoneState_PowerDown);

         /// <summary>
        /// 老化停止
        /// </summary>
        public const string Enum_ZoneState_Stop = nameof(Enum_ZoneState_Stop);

         /// <summary>
        /// 传输中
        /// </summary>
        public const string Enum_ZoneState_Transition = nameof(Enum_ZoneState_Transition);

         /// <summary>
        /// 设备自检中
        /// </summary>
        public const string Enum_ZoneState_DeviceChecking = nameof(Enum_ZoneState_DeviceChecking);

         /// <summary>
        /// 电源自检中
        /// </summary>
        public const string Enum_ZoneState_DpsChecking = nameof(Enum_ZoneState_DpsChecking);

         /// <summary>
        /// 固件升级中
        /// </summary>
        public const string Enum_ZoneState_Upgrading = nameof(Enum_ZoneState_Upgrading);

         /// <summary>
        /// 离线
        /// </summary>
        public const string Enum_ZoneState_Offline = nameof(Enum_ZoneState_Offline);

         /// <summary>
        /// 器件发送中
        /// </summary>
        public const string Enum_ZoneState_Sending = nameof(Enum_ZoneState_Sending);

         /// <summary>
        /// 自检错误
        /// </summary>
        public const string Enum_ZoneState_DeviceCheckFail = nameof(Enum_ZoneState_DeviceCheckFail);

         /// <summary>
        /// 器件配置错误
        /// </summary>
        public const string Enum_ZoneState_IcError = nameof(Enum_ZoneState_IcError);

         /// <summary>
        /// 错误
        /// </summary>
        public const string Enum_ZoneState_Error = nameof(Enum_ZoneState_Error);

         /// <summary>
        /// 全部载入
        /// </summary>
        public const string Enum_LoadMode_Default = nameof(Enum_LoadMode_Default);

         /// <summary>
        /// 单步载入
        /// </summary>
        public const string Enum_LoadMode_Step = nameof(Enum_LoadMode_Step);

         /// <summary>
        /// 空闲
        /// </summary>
        public const string Enum_DutState_Idle = nameof(Enum_DutState_Idle);

         /// <summary>
        /// 测试中
        /// </summary>
        public const string Enum_DutState_Test = nameof(Enum_DutState_Test);

         /// <summary>
        /// 通过
        /// </summary>
        public const string Enum_DutState_Pass = nameof(Enum_DutState_Pass);

         /// <summary>
        /// 错误
        /// </summary>
        public const string Enum_DutState_Fail = nameof(Enum_DutState_Fail);

         /// <summary>
        /// 忽略
        /// </summary>
        public const string Enum_DutState_Ignore = nameof(Enum_DutState_Ignore);

         /// <summary>
        /// 老化板
        /// </summary>
        public const string Enum_BoardType_BurnInBoard = nameof(Enum_BoardType_BurnInBoard);

         /// <summary>
        /// 关闭
        /// </summary>
        public const string Enum_DpsState_Off = nameof(Enum_DpsState_Off);

         /// <summary>
        /// 输出过压
        /// </summary>
        public const string Enum_DpsState_OutputOv = nameof(Enum_DpsState_OutputOv);

         /// <summary>
        /// 输出过流
        /// </summary>
        public const string Enum_DpsState_OutputOc = nameof(Enum_DpsState_OutputOc);

         /// <summary>
        /// 输入电压OV/UV
        /// </summary>
        public const string Enum_DpsState_InputOvUv = nameof(Enum_DpsState_InputOvUv);

         /// <summary>
        /// 芯片过温
        /// </summary>
        public const string Enum_DpsState_ChipOt = nameof(Enum_DpsState_ChipOt);

         /// <summary>
        /// 通信/命令逻辑故障
        /// </summary>
        public const string Enum_DpsState_CommLogicFault = nameof(Enum_DpsState_CommLogicFault);

         /// <summary>
        /// 厂商自定义故障
        /// </summary>
        public const string Enum_DpsState_VendorCustomFault = nameof(Enum_DpsState_VendorCustomFault);

         /// <summary>
        /// PG电源异常
        /// </summary>
        public const string Enum_DpsState_PgAbnormal = nameof(Enum_DpsState_PgAbnormal);

         /// <summary>
        /// 电源异常
        /// </summary>
        public const string Enum_DpsState_FaultSummary = nameof(Enum_DpsState_FaultSummary);

         /// <summary>
        /// 输出欠压
        /// </summary>
        public const string Enum_DpsState_OutputUv = nameof(Enum_DpsState_OutputUv);

         /// <summary>
        /// 输出电流告警
        /// </summary>
        public const string Enum_DpsState_OutputCurrentWarning = nameof(Enum_DpsState_OutputCurrentWarning);

         /// <summary>
        /// 温度告警
        /// </summary>
        public const string Enum_DpsState_TemperatureWarning = nameof(Enum_DpsState_TemperatureWarning);

         /// <summary>
        /// MOS管功率回路故障
        /// </summary>
        public const string Enum_DpsState_MosPowerLoopFault = nameof(Enum_DpsState_MosPowerLoopFault);

         /// <summary>
        /// 其他故障
        /// </summary>
        public const string Enum_DpsState_OtherFault = nameof(Enum_DpsState_OtherFault);

         /// <summary>
        /// 运行
        /// </summary>
        public const string Enum_DpsState_Runing = nameof(Enum_DpsState_Runing);

         /// <summary>
        /// 向量加载错误
        /// </summary>
        public const string Enum_PatternErrorType_Load = nameof(Enum_PatternErrorType_Load);

         /// <summary>
        /// 向量解码错误
        /// </summary>
        public const string Enum_PatternErrorType_Decode = nameof(Enum_PatternErrorType_Decode);

         /// <summary>
        /// 向量运行超时
        /// </summary>
        public const string Enum_PatternErrorType_Timeout = nameof(Enum_PatternErrorType_Timeout);

         /// <summary>
        /// 关闭
        /// </summary>
        public const string Enum_TriggerOutputType_Close = nameof(Enum_TriggerOutputType_Close);

         /// <summary>
        /// 信号
        /// </summary>
        public const string Enum_TriggerOutputType_Signal = nameof(Enum_TriggerOutputType_Signal);

         /// <summary>
        /// Sync
        /// </summary>
        public const string Enum_TriggerOutputType_Sync = nameof(Enum_TriggerOutputType_Sync);

         /// <summary>
        /// 升级中
        /// </summary>
        public const string Enum_UpgradeState_Updating = nameof(Enum_UpgradeState_Updating);

         /// <summary>
        /// 升级完成
        /// </summary>
        public const string Enum_UpgradeState_Finish = nameof(Enum_UpgradeState_Finish);

         /// <summary>
        /// 擦除中
        /// </summary>
        public const string Enum_UpgradeState_Erase = nameof(Enum_UpgradeState_Erase);

         /// <summary>
        /// 切换板卡失败
        /// </summary>
        public const string Enum_UpgradeState_SwitchBoardFail = nameof(Enum_UpgradeState_SwitchBoardFail);

         /// <summary>
        /// 写入更新时间失败
        /// </summary>
        public const string Enum_UpgradeState_WriteTimeFail = nameof(Enum_UpgradeState_WriteTimeFail);

         /// <summary>
        /// 读取FLASH ID失败
        /// </summary>
        public const string Enum_UpgradeState_ReadFlashIdFail = nameof(Enum_UpgradeState_ReadFlashIdFail);

         /// <summary>
        /// 更新超时
        /// </summary>
        public const string Enum_UpgradeState_TimeOut = nameof(Enum_UpgradeState_TimeOut);

         /// <summary>
        /// 其他
        /// </summary>
        public const string Enum_UpgradeState_Other = nameof(Enum_UpgradeState_Other);

         /// <summary>
        /// 通信错误
        /// </summary>
        public const string Enum_UpgradeState_CommunicateFail = nameof(Enum_UpgradeState_CommunicateFail);

         /// <summary>
        /// 数据校验失败
        /// </summary>
        public const string Enum_UpgradeState_DataVerifyFail = nameof(Enum_UpgradeState_DataVerifyFail);

         /// <summary>
        /// 错误
        /// </summary>
        public const string Enum_UpgradeState_Error = nameof(Enum_UpgradeState_Error);

         /// <summary>
        /// 版本信息
        /// </summary>
        public const string Enum_ZoneFunctionCode_Version = nameof(Enum_ZoneFunctionCode_Version);

         /// <summary>
        /// 老化控制与状态
        /// </summary>
        public const string Enum_ZoneFunctionCode_ControlAndState = nameof(Enum_ZoneFunctionCode_ControlAndState);

         /// <summary>
        /// 插板状态
        /// </summary>
        public const string Enum_ZoneFunctionCode_BurnInBoardInsertState = nameof(Enum_ZoneFunctionCode_BurnInBoardInsertState);

         /// <summary>
        /// 电源状态
        /// </summary>
        public const string Enum_ZoneFunctionCode_DpsState = nameof(Enum_ZoneFunctionCode_DpsState);

         /// <summary>
        /// 当前电源方案
        /// </summary>
        public const string Enum_ZoneFunctionCode_CurrentDpsPlan = nameof(Enum_ZoneFunctionCode_CurrentDpsPlan);

         /// <summary>
        /// 老化进程
        /// </summary>
        public const string Enum_ZoneFunctionCode_BurnState = nameof(Enum_ZoneFunctionCode_BurnState);

         /// <summary>
        /// 回检报错
        /// </summary>
        public const string Enum_ZoneFunctionCode_CompareError = nameof(Enum_ZoneFunctionCode_CompareError);

         /// <summary>
        /// 触发通道
        /// </summary>
        public const string Enum_ZoneFunctionCode_Trigger = nameof(Enum_ZoneFunctionCode_Trigger);

         /// <summary>
        /// 电源方案数量
        /// </summary>
        public const string Enum_ZoneFunctionCode_DpsPlanCount = nameof(Enum_ZoneFunctionCode_DpsPlanCount);

         /// <summary>
        /// 电源方案配置
        /// </summary>
        public const string Enum_ZoneFunctionCode_DpsPlan = nameof(Enum_ZoneFunctionCode_DpsPlan);

         /// <summary>
        /// 向量数量
        /// </summary>
        public const string Enum_ZoneFunctionCode_PatternCount = nameof(Enum_ZoneFunctionCode_PatternCount);

         /// <summary>
        /// 向量配置
        /// </summary>
        public const string Enum_ZoneFunctionCode_Pattern = nameof(Enum_ZoneFunctionCode_Pattern);

         /// <summary>
        /// 寄存器数量
        /// </summary>
        public const string Enum_ZoneFunctionCode_RegisterCount = nameof(Enum_ZoneFunctionCode_RegisterCount);

         /// <summary>
        /// 寄存器配置
        /// </summary>
        public const string Enum_ZoneFunctionCode_Register = nameof(Enum_ZoneFunctionCode_Register);

         /// <summary>
        /// 上电设置
        /// </summary>
        public const string Enum_ZoneFunctionCode_UpSet = nameof(Enum_ZoneFunctionCode_UpSet);

         /// <summary>
        /// 步次设置
        /// </summary>
        public const string Enum_ZoneFunctionCode_StepSet = nameof(Enum_ZoneFunctionCode_StepSet);

         /// <summary>
        /// 下电设置
        /// </summary>
        public const string Enum_ZoneFunctionCode_DownSet = nameof(Enum_ZoneFunctionCode_DownSet);

         /// <summary>
        /// SPI设置
        /// </summary>
        public const string Enum_ZoneFunctionCode_SpiSet = nameof(Enum_ZoneFunctionCode_SpiSet);

         /// <summary>
        /// 器件发送完成
        /// </summary>
        public const string Enum_ZoneFunctionCode_ConfigFinish = nameof(Enum_ZoneFunctionCode_ConfigFinish);

         /// <summary>
        /// 在线升级
        /// </summary>
        public const string Enum_ZoneFunctionCode_Upgrade = nameof(Enum_ZoneFunctionCode_Upgrade);

         /// <summary>
        /// 升级结束
        /// </summary>
        public const string Enum_ZoneFunctionCode_UpgradeFinish = nameof(Enum_ZoneFunctionCode_UpgradeFinish);

         /// <summary>
        /// 设备自检
        /// </summary>
        public const string Enum_ZoneFunctionCode_DeviceCheck = nameof(Enum_ZoneFunctionCode_DeviceCheck);

         /// <summary>
        /// 电源自检
        /// </summary>
        public const string Enum_ZoneFunctionCode_DpsCheck = nameof(Enum_ZoneFunctionCode_DpsCheck);

         /// <summary>
        /// 温控信息
        /// </summary>
        public const string Enum_ZoneFunctionCode_Thermostat = nameof(Enum_ZoneFunctionCode_Thermostat);

         /// <summary>
        /// 温控PID
        /// </summary>
        public const string Enum_ZoneFunctionCode_ThermostatPID = nameof(Enum_ZoneFunctionCode_ThermostatPID);

         /// <summary>
        /// 跟踪
        /// </summary>
        public const string Enum_LogLevel_Trace = nameof(Enum_LogLevel_Trace);

         /// <summary>
        /// 调试
        /// </summary>
        public const string Enum_LogLevel_Debug = nameof(Enum_LogLevel_Debug);

         /// <summary>
        /// 消息
        /// </summary>
        public const string Enum_LogLevel_Info = nameof(Enum_LogLevel_Info);

         /// <summary>
        /// 警告
        /// </summary>
        public const string Enum_LogLevel_Warn = nameof(Enum_LogLevel_Warn);

         /// <summary>
        /// 错误
        /// </summary>
        public const string Enum_LogLevel_Error = nameof(Enum_LogLevel_Error);

         /// <summary>
        /// 异常
        /// </summary>
        public const string Enum_LogLevel_Fatal = nameof(Enum_LogLevel_Fatal);

         /// <summary>
        /// 红灯
        /// </summary>
        public const string Enum_LightAlarmState_Red = nameof(Enum_LightAlarmState_Red);

         /// <summary>
        /// 黄灯
        /// </summary>
        public const string Enum_LightAlarmState_Yellow = nameof(Enum_LightAlarmState_Yellow);

         /// <summary>
        /// 绿灯
        /// </summary>
        public const string Enum_LightAlarmState_Green = nameof(Enum_LightAlarmState_Green);

         /// <summary>
        /// 报警
        /// </summary>
        public const string Enum_LightAlarmState_Alarming = nameof(Enum_LightAlarmState_Alarming);

         /// <summary>
        /// 运行中
        /// </summary>
        public const string Enum_WaterCoolerState_Running = nameof(Enum_WaterCoolerState_Running);

         /// <summary>
        /// 空闲
        /// </summary>
        public const string Enum_WaterCoolerState_Idle = nameof(Enum_WaterCoolerState_Idle);

         /// <summary>
        /// 异常
        /// </summary>
        public const string Enum_WaterCoolerState_Fault = nameof(Enum_WaterCoolerState_Fault);

         /// <summary>
        /// 水冷机状态
        /// </summary>
        public const string Enum_ControllerFunctionCode_ChillerFeedback = nameof(Enum_ControllerFunctionCode_ChillerFeedback);

         /// <summary>
        /// 水阀控制
        /// </summary>
        public const string Enum_ControllerFunctionCode_WaterValveControlFeedback = nameof(Enum_ControllerFunctionCode_WaterValveControlFeedback);

         /// <summary>
        /// 老化门控制
        /// </summary>
        public const string Enum_ControllerFunctionCode_DoorControlFeedback = nameof(Enum_ControllerFunctionCode_DoorControlFeedback);

         /// <summary>
        /// 报警灯控制
        /// </summary>
        public const string Enum_ControllerFunctionCode_AlarmLightControlFeedback = nameof(Enum_ControllerFunctionCode_AlarmLightControlFeedback);

         /// <summary>
        /// 程序已运行
        /// </summary>
        public const string AppHasLaunchedMessage = nameof(AppHasLaunchedMessage);

         /// <summary>
        /// 程序启动
        /// </summary>
        public const string AppStartMessage = nameof(AppStartMessage);

         /// <summary>
        /// 程序退出
        /// </summary>
        public const string AppExitMessage = nameof(AppExitMessage);

         /// <summary>
        /// 密码错误
        /// </summary>
        public const string InvalidPasswordMessage = nameof(InvalidPasswordMessage);

         /// <summary>
        /// 未捕获到的异常，{0}
        /// </summary>
        public const string UnhandledExceptionMessage = nameof(UnhandledExceptionMessage);

         /// <summary>
        /// 下发器件失败：{0}
        /// </summary>
        public const string SendIcFailureMessage = nameof(SendIcFailureMessage);

         /// <summary>
        /// 老化启动失败：{0}
        /// </summary>
        public const string BurnStartFailureMessage = nameof(BurnStartFailureMessage);

         /// <summary>
        /// 老化停止失败：{0}
        /// </summary>
        public const string BurnStopFailureMessage = nameof(BurnStopFailureMessage);

         /// <summary>
        /// 接收解析超时，已丢弃 {0} 字节数据
        /// </summary>
        public const string ReceiveBusyDropMessage = nameof(ReceiveBusyDropMessage);

         /// <summary>
        /// 比较错误队列已满，累计丢弃 {0} 条
        /// </summary>
        public const string ErrorQueueFullMessage = nameof(ErrorQueueFullMessage);

         /// <summary>
        /// 文件导入成功
        /// </summary>
        public const string FileImportSuccessMessage = nameof(FileImportSuccessMessage);

         /// <summary>
        /// 文件导入失败
        /// </summary>
        public const string FileImportFailureMessage = nameof(FileImportFailureMessage);

         /// <summary>
        /// 文件导出成功
        /// </summary>
        public const string FileExportSuccessMessage = nameof(FileExportSuccessMessage);

         /// <summary>
        /// 文件导出失败
        /// </summary>
        public const string FileExportFailureMessage = nameof(FileExportFailureMessage);

         /// <summary>
        /// 文件不存在
        /// </summary>
        public const string FileNotExistMessage = nameof(FileNotExistMessage);

         /// <summary>
        /// 确定删除所选项目？
        /// </summary>
        public const string DeleteAskMessage = nameof(DeleteAskMessage);

         /// <summary>
        /// 已存在同名器件文件，是否覆盖？
        /// </summary>
        public const string ImportIcFileExistMessage = nameof(ImportIcFileExistMessage);

         /// <summary>
        /// 存在与导入器件同名的器件 是否对导入器件重命名？
        /// </summary>
        public const string ImportIcNameExistsMessage = nameof(ImportIcNameExistsMessage);

         /// <summary>
        /// 名称不可以为空或包含空格
        /// </summary>
        public const string NameNotNullMessage = nameof(NameNotNullMessage);

         /// <summary>
        /// 名称不可以超过 {0} 位长度
        /// </summary>
        public const string NameNotExceedMessage = nameof(NameNotExceedMessage);

         /// <summary>
        /// 名称已存在
        /// </summary>
        public const string NameExistMessage = nameof(NameExistMessage);

         /// <summary>
        /// 设备配置文件解析失败，{0}
        /// </summary>
        public const string DeviceConfigParseFailureMessage = nameof(DeviceConfigParseFailureMessage);

         /// <summary>
        /// 值必须介于 {0}
        /// </summary>
        public const string MustBeInRangeMessage = nameof(MustBeInRangeMessage);

         /// <summary>
        /// 仅支持英文字母、数字和下划线
        /// </summary>
        public const string ValidStringRuleMessage = nameof(ValidStringRuleMessage);

         /// <summary>
        /// 文件 [ {0} ] 解析失败，第 {1} 行 {2} 列
        /// </summary>
        public const string FileParseErrorMessage = nameof(FileParseErrorMessage);

         /// <summary>
        /// 文件 [ {0} ] 长度不正确，预期长度为 {1} 字节
        /// </summary>
        public const string FileLengthErrorMessage = nameof(FileLengthErrorMessage);

         /// <summary>
        /// ABM 文件 [ {0} ] 不匹配，请使用该上位机软件中的向量转换工具生成的 ABM 文件
        /// </summary>
        public const string AbmFileNotMatchMessage = nameof(AbmFileNotMatchMessage);

         /// <summary>
        /// 报文解析错误，{0}
        /// </summary>
        public const string AnalysisFrameErrorMessage = nameof(AnalysisFrameErrorMessage);

         /// <summary>
        /// CRC32不匹配，{0}
        /// </summary>
        public const string Crc32NotMatchMessage = nameof(Crc32NotMatchMessage);

         /// <summary>
        /// 帧尾不匹配
        /// </summary>
        public const string FrameEndingNotMatchMessage = nameof(FrameEndingNotMatchMessage);

         /// <summary>
        /// 数据长度非法 {0}
        /// </summary>
        public const string InvalidFrameLengthMessage = nameof(InvalidFrameLengthMessage);

         /// <summary>
        /// 老化板插入
        /// </summary>
        public const string PluggedMessage = nameof(PluggedMessage);

         /// <summary>
        /// 老化板卸下
        /// </summary>
        public const string UnpluggedMessage = nameof(UnpluggedMessage);

         /// <summary>
        /// 请设置 [ {0} ]
        /// </summary>
        public const string PleaseSetMessage = nameof(PleaseSetMessage);

         /// <summary>
        /// 至少需要配置一个步次
        /// </summary>
        public const string AtLeastOneStepMessage = nameof(AtLeastOneStepMessage);

         /// <summary>
        /// 至少需要配置一个子步次
        /// </summary>
        public const string AtLeastOneSubStepMessage = nameof(AtLeastOneSubStepMessage);

         /// <summary>
        /// 当前状态 [ {0} ]
        /// </summary>
        public const string StateMessage = nameof(StateMessage);

         /// <summary>
        /// 器件配置错误，请检查后重试！{0}
        /// </summary>
        public const string IcErrorMessage = nameof(IcErrorMessage);

         /// <summary>
        /// 发送器件数据 [ {0} ]
        /// </summary>
        public const string SendIcDataMessage = nameof(SendIcDataMessage);

         /// <summary>
        /// 不支持该数据文件
        /// </summary>
        public const string UnsupportedDataFileMessage = nameof(UnsupportedDataFileMessage);

         /// <summary>
        /// 请先勾选要升级的老化区
        /// </summary>
        public const string UpgradeSelectZoneMessage = nameof(UpgradeSelectZoneMessage);

         /// <summary>
        /// 请先为要升级的板卡类型选择固件文件
        /// </summary>
        public const string UpgradeSelectFirmwareMessage = nameof(UpgradeSelectFirmwareMessage);

         /// <summary>
        /// 固件文件名必须以 {0} 开头，请确认选择的是该类型固件
        /// </summary>
        public const string UpgradeFilePrefixMismatchMessage = nameof(UpgradeFilePrefixMismatchMessage);

         /// <summary>
        /// 电源自检脚本：找不到目标电源，编号{0}，位于{1}行
        /// </summary>
        public const string DpsCheckScriptDpsNotFoundMessage = nameof(DpsCheckScriptDpsNotFoundMessage);

         /// <summary>
        /// 电源自检脚本：参数错误或数值超出范围，位于{0}行
        /// </summary>
        public const string DpsCheckScriptParameterErrorMessage = nameof(DpsCheckScriptParameterErrorMessage);

         /// <summary>
        /// 当前状态不允许运行电源自检
        /// </summary>
        public const string DpsCheckIsNotPermittedMessage = nameof(DpsCheckIsNotPermittedMessage);

         /// <summary>
        /// 检测到当前区已插老化板，运行电源自检可能会烧毁器件 是否继续？
        /// </summary>
        public const string DpsCheckAskMessage = nameof(DpsCheckAskMessage);

         /// <summary>
        /// 电源错误：{0} ->[{1}]
        /// </summary>
        public const string ZoneDpsErrorMessage = nameof(ZoneDpsErrorMessage);

         /// <summary>
        /// 电源错误：VIH{0} ->[{1}]
        /// </summary>
        public const string ZoneVIHErrorMessage = nameof(ZoneVIHErrorMessage);

         /// <summary>
        /// 向量错误：[{0}] 请检查第{1}步 第{2}组向量配置
        /// </summary>
        public const string ZonePatternErrorMessage = nameof(ZonePatternErrorMessage);

         /// <summary>
        /// 设备异常：请联系售后人员！错误码[{0}]
        /// </summary>
        public const string ZoneDeviceErrorMessage = nameof(ZoneDeviceErrorMessage);

         /// <summary>
        /// 当前步次：[{0}]	向量：[{1}]
        /// </summary>
        public const string StepRunInfoMessage = nameof(StepRunInfoMessage);

         /// <summary>
        /// 运行电源自检脚本：{0}
        /// </summary>
        public const string RunDpsCheckScriptMessage = nameof(RunDpsCheckScriptMessage);

         /// <summary>
        /// 电源自检[{0}/{1}] ->{2}    {3}V    {4}A    ({5}/{6})
        /// </summary>
        public const string DpsCheckResultMessage = nameof(DpsCheckResultMessage);

         /// <summary>
        /// 触发通道 {0} 设置成功
        /// </summary>
        public const string TriggerDrSetSuccessMessage = nameof(TriggerDrSetSuccessMessage);

         /// <summary>
        /// 释放超时，强制退出
        /// </summary>
        public const string ForceExitOnTimeoutMessage = nameof(ForceExitOnTimeoutMessage);

         /// <summary>
        /// 不支持的分隔符
        /// </summary>
        public const string SplitCharUnsupportedMessage = nameof(SplitCharUnsupportedMessage);

         /// <summary>
        /// 分隔符无效
        /// </summary>
        public const string SplitCharInvalidMessage = nameof(SplitCharInvalidMessage);

         /// <summary>
        /// 老化板配置未解析，无法进入老化界面
        /// </summary>
        public const string BurnInBoardNotParsedMessage = nameof(BurnInBoardNotParsedMessage);

         /// <summary>
        /// 循环引用了流程中不存在的条目
        /// </summary>
        public const string LoopStepMissingMessage = nameof(LoopStepMissingMessage);

         /// <summary>
        /// 循环区间非法：首条目必须排在末条目之前，且不能越界
        /// </summary>
        public const string LoopRangeInvalidMessage = nameof(LoopRangeInvalidMessage);

         /// <summary>
        /// 循环不能包含固定的上电 / 下电块
        /// </summary>
        public const string LoopContainsPowerMessage = nameof(LoopContainsPowerMessage);

         /// <summary>
        /// 请选择连续的向量步（不能包含上电/下电步）
        /// </summary>
        public const string LoopSelectConsecutiveMessage = nameof(LoopSelectConsecutiveMessage);

         /// <summary>
        /// 循环只能并列，不能嵌套或交叉
        /// </summary>
        public const string LoopOverlapMessage = nameof(LoopOverlapMessage);

         /// <summary>
        /// 循环起始步骤 "{0}" 不存在
        /// </summary>
        public const string LoopStartNotFoundMessage = nameof(LoopStartNotFoundMessage);

         /// <summary>
        /// 循环结束步骤 "{0}" 不存在
        /// </summary>
        public const string LoopEndNotFoundMessage = nameof(LoopEndNotFoundMessage);

         /// <summary>
        /// 尚未进入老化，无法下发配置
        /// </summary>
        public const string ZoneNotInBurnMessage = nameof(ZoneNotInBurnMessage);

         /// <summary>
        /// 无法识别的流程步骤类型
        /// </summary>
        public const string ProcessStepTypeUnknownMessage = nameof(ProcessStepTypeUnknownMessage);

         /// <summary>
        /// 工作线程已启动
        /// </summary>
        public const string WorkerThreadStartedMessage = nameof(WorkerThreadStartedMessage);

         /// <summary>
        /// 工作线程已退出
        /// </summary>
        public const string WorkerThreadEndedMessage = nameof(WorkerThreadEndedMessage);

         /// <summary>
        /// 长度必须为 {0} 字节
        /// </summary>
        public const string PayloadLengthMessage = nameof(PayloadLengthMessage);

         /// <summary>
        /// 可视子元素索引 '{0}' 超出范围
        /// </summary>
        public const string VisualChildIndexOutOfRangeMessage = nameof(VisualChildIndexOutOfRangeMessage);

         /// <summary>
        /// 无法设置作业对象信息，错误码：{0}
        /// </summary>
        public const string JobObjectSetInformationFailedMessage = nameof(JobObjectSetInformationFailedMessage);

         /// <summary>
        /// 温控系数设置成功
        /// </summary>
        public const string ThermostatCoefficientSetSuccessMessage = nameof(ThermostatCoefficientSetSuccessMessage);

         /// <summary>
        /// {0} 区后台任务异常：{1}
        /// </summary>
        public const string ZoneBackgroundTaskErrorMessage = nameof(ZoneBackgroundTaskErrorMessage);

         /// <summary>
        /// 加密锁和设备不匹配, 请联系售后人员
        /// </summary>
        public const string IllegalDongleMessage = nameof(IllegalDongleMessage);

         /// <summary>
        /// 设备授权已到期 [ {0:yyyy/MM/dd HH:mm:ss} ], 请联系售后人员
        /// </summary>
        public const string DongleExpireMessage = nameof(DongleExpireMessage);

         /// <summary>
        /// 见微知著·科技赋能·创造非凡价值
        /// </summary>
        public const string ConceptText = nameof(ConceptText);

         /// <summary>
        /// 从微观到宏观，以科技赋能，为客户创造非凡价值
        /// </summary>
        public const string SloganText = nameof(SloganText);

         /// <summary>
        /// 切换主题
        /// </summary>
        public const string SwitchThemeText = nameof(SwitchThemeText);

         /// <summary>
        /// 确认
        /// </summary>
        public const string ConfirmText = nameof(ConfirmText);

         /// <summary>
        /// 取消
        /// </summary>
        public const string CancelText = nameof(CancelText);

         /// <summary>
        /// 新建
        /// </summary>
        public const string CreateNewText = nameof(CreateNewText);

         /// <summary>
        /// 重命名
        /// </summary>
        public const string RenameText = nameof(RenameText);

         /// <summary>
        /// 保存
        /// </summary>
        public const string SaveText = nameof(SaveText);

         /// <summary>
        /// 另存为
        /// </summary>
        public const string SaveAsText = nameof(SaveAsText);

         /// <summary>
        /// 删除
        /// </summary>
        public const string DeleteText = nameof(DeleteText);

         /// <summary>
        /// 导入
        /// </summary>
        public const string ImportText = nameof(ImportText);

         /// <summary>
        /// 导出
        /// </summary>
        public const string ExportText = nameof(ExportText);

         /// <summary>
        /// 查看
        /// </summary>
        public const string ViewText = nameof(ViewText);

         /// <summary>
        /// 编辑
        /// </summary>
        public const string EditText = nameof(EditText);

         /// <summary>
        /// 名称
        /// </summary>
        public const string NameText = nameof(NameText);

         /// <summary>
        /// 关于
        /// </summary>
        public const string AboutText = nameof(AboutText);

         /// <summary>
        /// 全选
        /// </summary>
        public const string AllSelectText = nameof(AllSelectText);

         /// <summary>
        /// 帮助(_H)
        /// </summary>
        public const string HelpMenuText = nameof(HelpMenuText);

         /// <summary>
        /// 刷新
        /// </summary>
        public const string RefreshText = nameof(RefreshText);

         /// <summary>
        /// 系统(_S)
        /// </summary>
        public const string SystemMenuText = nameof(SystemMenuText);

         /// <summary>
        /// 模式
        /// </summary>
        public const string ModeText = nameof(ModeText);

         /// <summary>
        /// 密码
        /// </summary>
        public const string PasswordText = nameof(PasswordText);

         /// <summary>
        /// 管理员密码
        /// </summary>
        public const string AdminPasswordText = nameof(AdminPasswordText);

         /// <summary>
        /// 切换语言
        /// </summary>
        public const string SwitchLanguageText = nameof(SwitchLanguageText);

         /// <summary>
        /// 语言
        /// </summary>
        public const string LanguageText = nameof(LanguageText);

         /// <summary>
        /// 中文
        /// </summary>
        public const string ChineseText = nameof(ChineseText);

         /// <summary>
        /// English
        /// </summary>
        public const string EnglishText = nameof(EnglishText);

         /// <summary>
        /// 许可认证
        /// </summary>
        public const string LicenseCertificationText = nameof(LicenseCertificationText);

         /// <summary>
        /// 机器码
        /// </summary>
        public const string MachineCodeText = nameof(MachineCodeText);

         /// <summary>
        /// 选择文件
        /// </summary>
        public const string ChoseFileText = nameof(ChoseFileText);

         /// <summary>
        /// 复制
        /// </summary>
        public const string CopyText = nameof(CopyText);

         /// <summary>
        /// 粘贴
        /// </summary>
        public const string PasteText = nameof(PasteText);

         /// <summary>
        /// 初始化中...
        /// </summary>
        public const string InitText = nameof(InitText);

         /// <summary>
        /// [{0}] 区通信检测中...
        /// </summary>
        public const string ConnectionCheckingText = nameof(ConnectionCheckingText);

         /// <summary>
        /// [{0}] 区通信成功
        /// </summary>
        public const string ConnectSuccessText = nameof(ConnectSuccessText);

         /// <summary>
        /// [{0}] 区通信失败
        /// </summary>
        public const string ConnectFailureText = nameof(ConnectFailureText);

         /// <summary>
        /// 老化区索引
        /// </summary>
        public const string ZoneIndexText = nameof(ZoneIndexText);

         /// <summary>
        /// 区
        /// </summary>
        public const string ZoneText = nameof(ZoneText);

         /// <summary>
        /// {0} 区
        /// </summary>
        public const string ZoneFormatText = nameof(ZoneFormatText);

         /// <summary>
        /// 状态
        /// </summary>
        public const string StateText = nameof(StateText);

         /// <summary>
        /// 类型
        /// </summary>
        public const string TypeText = nameof(TypeText);

         /// <summary>
        /// 规格
        /// </summary>
        public const string SpecText = nameof(SpecText);

         /// <summary>
        /// 工位
        /// </summary>
        public const string DutText = nameof(DutText);

         /// <summary>
        /// 工位 {0}
        /// </summary>
        public const string DutFormatText = nameof(DutFormatText);

         /// <summary>
        /// 行
        /// </summary>
        public const string RowText = nameof(RowText);

         /// <summary>
        /// 列
        /// </summary>
        public const string ColumnText = nameof(ColumnText);

         /// <summary>
        /// 所属片选
        /// </summary>
        public const string BelongChipSelectText = nameof(BelongChipSelectText);

         /// <summary>
        /// 使用的电源
        /// </summary>
        public const string UsedDpsText = nameof(UsedDpsText);

         /// <summary>
        /// 关联的管脚
        /// </summary>
        public const string LinkedDrText = nameof(LinkedDrText);

         /// <summary>
        /// 管脚
        /// </summary>
        public const string DrText = nameof(DrText);

         /// <summary>
        /// 片选
        /// </summary>
        public const string CSText = nameof(CSText);

         /// <summary>
        /// 工位屏蔽
        /// </summary>
        public const string DutMaskText = nameof(DutMaskText);

         /// <summary>
        /// 器件名称
        /// </summary>
        public const string IcNameText = nameof(IcNameText);

         /// <summary>
        /// 器件编辑
        /// </summary>
        public const string IcEditText = nameof(IcEditText);

         /// <summary>
        /// 当前器件
        /// </summary>
        public const string CurrentIcText = nameof(CurrentIcText);

         /// <summary>
        /// 向量格式转换
        /// </summary>
        public const string PatternFormatConvertText = nameof(PatternFormatConvertText);

         /// <summary>
        /// Abm 文件查看器
        /// </summary>
        public const string AbmFileViewerText = nameof(AbmFileViewerText);

         /// <summary>
        /// Abm 文件
        /// </summary>
        public const string AbmFileText = nameof(AbmFileText);

         /// <summary>
        /// 向量记录
        /// </summary>
        public const string VectorRecordText = nameof(VectorRecordText);

         /// <summary>
        /// 起始行:
        /// </summary>
        public const string StartRowText = nameof(StartRowText);

         /// <summary>
        /// 第 {0} ~ {1} 条 / 共 {2} 条
        /// </summary>
        public const string VectorRecordRangeText = nameof(VectorRecordRangeText);

         /// <summary>
        /// 无向量记录
        /// </summary>
        public const string NoVectorRecordText = nameof(NoVectorRecordText);

         /// <summary>
        /// 数字板
        /// </summary>
        public const string DigitalBoardText = nameof(DigitalBoardText);

         /// <summary>
        /// 曲线查看
        /// </summary>
        public const string ChartViewText = nameof(ChartViewText);

         /// <summary>
        /// 触发设置
        /// </summary>
        public const string TriggerSetText = nameof(TriggerSetText);

         /// <summary>
        /// 发送
        /// </summary>
        public const string SendParameterText = nameof(SendParameterText);

         /// <summary>
        /// 开始
        /// </summary>
        public const string StartBurnText = nameof(StartBurnText);

         /// <summary>
        /// 终止
        /// </summary>
        public const string StopBurnText = nameof(StopBurnText);

         /// <summary>
        /// 进入老化界面
        /// </summary>
        public const string EnterBurnViewText = nameof(EnterBurnViewText);

         /// <summary>
        /// 重选器件
        /// </summary>
        public const string ReSelectIcText = nameof(ReSelectIcText);

         /// <summary>
        /// 关闭报警
        /// </summary>
        public const string CloseAlarmText = nameof(CloseAlarmText);

         /// <summary>
        /// 器件库
        /// </summary>
        public const string IcLibraryText = nameof(IcLibraryText);

         /// <summary>
        /// 运行策略
        /// </summary>
        public const string RunStrategyText = nameof(RunStrategyText);

         /// <summary>
        /// 运行模式
        /// </summary>
        public const string RunModeText = nameof(RunModeText);

         /// <summary>
        /// 循环策略
        /// </summary>
        public const string LoopStrategyText = nameof(LoopStrategyText);

         /// <summary>
        /// 循环运行中
        /// </summary>
        public const string RunInTheLoopText = nameof(RunInTheLoopText);

         /// <summary>
        /// 器件发送进度
        /// </summary>
        public const string IcSendProgressText = nameof(IcSendProgressText);

         /// <summary>
        /// 实时温度
        /// </summary>
        public const string RealTemperatureText = nameof(RealTemperatureText);

         /// <summary>
        /// 实时温度(℃)
        /// </summary>
        public const string RealTemperatureWithUnitText = nameof(RealTemperatureWithUnitText);

         /// <summary>
        /// 目标温度
        /// </summary>
        public const string TargetTemperatureText = nameof(TargetTemperatureText);

         /// <summary>
        /// 目标温度(℃)
        /// </summary>
        public const string TargetTemperatureWithUnitText = nameof(TargetTemperatureWithUnitText);

         /// <summary>
        /// 温度
        /// </summary>
        public const string TemperatureText = nameof(TemperatureText);

         /// <summary>
        /// 温度(℃)
        /// </summary>
        public const string TemperatureWithUnitText = nameof(TemperatureWithUnitText);

         /// <summary>
        /// 报警信息
        /// </summary>
        public const string AlarmMessageText = nameof(AlarmMessageText);

         /// <summary>
        /// 报警窗口
        /// </summary>
        public const string AlarmWindowText = nameof(AlarmWindowText);

         /// <summary>
        /// 关闭烘箱报警
        /// </summary>
        public const string CloseOvenAlarmText = nameof(CloseOvenAlarmText);

         /// <summary>
        /// 一键降温
        /// </summary>
        public const string OneClickCoolText = nameof(OneClickCoolText);

         /// <summary>
        /// 温控索引
        /// </summary>
        public const string ThermostatIndexText = nameof(ThermostatIndexText);

         /// <summary>
        /// 独立温控监视
        /// </summary>
        public const string ThermostatMonitorText = nameof(ThermostatMonitorText);

         /// <summary>
        /// 温控使能
        /// </summary>
        public const string ThermostatEnableText = nameof(ThermostatEnableText);

         /// <summary>
        /// 独立温控使能关闭
        /// </summary>
        public const string ThermostatEnableClosedText = nameof(ThermostatEnableClosedText);

         /// <summary>
        /// 比例系数(Kp)
        /// </summary>
        public const string ProportionalCoefficientText = nameof(ProportionalCoefficientText);

         /// <summary>
        /// 积分系数(Ki)
        /// </summary>
        public const string IntegralCoefficientText = nameof(IntegralCoefficientText);

         /// <summary>
        /// 微分系数(Kd)
        /// </summary>
        public const string DerivativeCoefficientText = nameof(DerivativeCoefficientText);

         /// <summary>
        /// Kp
        /// </summary>
        public const string KpText = nameof(KpText);

         /// <summary>
        /// Ki
        /// </summary>
        public const string KiText = nameof(KiText);

         /// <summary>
        /// Kd
        /// </summary>
        public const string KdText = nameof(KdText);

         /// <summary>
        /// 设置温控系数
        /// </summary>
        public const string SetThermostatCoefficientText = nameof(SetThermostatCoefficientText);

         /// <summary>
        /// 重置视图
        /// </summary>
        public const string RestViewText = nameof(RestViewText);

         /// <summary>
        /// 电源
        /// </summary>
        public const string DpsText = nameof(DpsText);

         /// <summary>
        /// 电源状态
        /// </summary>
        public const string DpsStateText = nameof(DpsStateText);

         /// <summary>
        /// 设置电压
        /// </summary>
        public const string SetVoltageText = nameof(SetVoltageText);

         /// <summary>
        /// 设置电压 (V)
        /// </summary>
        public const string SetVoltageWithUnitText = nameof(SetVoltageWithUnitText);

         /// <summary>
        /// 实时电压 (V)
        /// </summary>
        public const string RealVoltageWithUnitText = nameof(RealVoltageWithUnitText);

         /// <summary>
        /// 实时电流 (A)
        /// </summary>
        public const string RealCurrentWithUnitText = nameof(RealCurrentWithUnitText);

         /// <summary>
        /// 实时功率 (W)
        /// </summary>
        public const string RealPowerWithUnitText = nameof(RealPowerWithUnitText);

         /// <summary>
        /// 电压下限
        /// </summary>
        public const string VoltageFloorText = nameof(VoltageFloorText);

         /// <summary>
        /// 电压下限 (V)
        /// </summary>
        public const string VoltageFloorWithUnitText = nameof(VoltageFloorWithUnitText);

         /// <summary>
        /// 电压上限
        /// </summary>
        public const string VoltageCeilingText = nameof(VoltageCeilingText);

         /// <summary>
        /// 电压上限 (V)
        /// </summary>
        public const string VoltageCeilingWithUnitText = nameof(VoltageCeilingWithUnitText);

         /// <summary>
        /// 电流上限
        /// </summary>
        public const string CurrentCeilingText = nameof(CurrentCeilingText);

         /// <summary>
        /// 电流上限 (A)
        /// </summary>
        public const string CurrentCeilingWithUnitText = nameof(CurrentCeilingWithUnitText);

         /// <summary>
        /// 上升时间
        /// </summary>
        public const string RaiseTimeText = nameof(RaiseTimeText);

         /// <summary>
        /// 上升时间 (ms)
        /// </summary>
        public const string RaiseTimeWithUnitText = nameof(RaiseTimeWithUnitText);

         /// <summary>
        /// 延时时间
        /// </summary>
        public const string DelayText = nameof(DelayText);

         /// <summary>
        /// 延时时间 (ms)
        /// </summary>
        public const string DelayWithUnitText = nameof(DelayWithUnitText);

         /// <summary>
        /// 电源设置
        /// </summary>
        public const string DpsSettingText = nameof(DpsSettingText);

         /// <summary>
        /// 电源方案
        /// </summary>
        public const string DpsPlanText = nameof(DpsPlanText);

         /// <summary>
        /// 电源编辑
        /// </summary>
        public const string DpsEditText = nameof(DpsEditText);

         /// <summary>
        /// Excel文件
        /// </summary>
        public const string ExcelFileText = nameof(ExcelFileText);

         /// <summary>
        /// 导入方案...
        /// </summary>
        public const string ImportDpsPlanText = nameof(ImportDpsPlanText);

         /// <summary>
        /// 导出方案...
        /// </summary>
        public const string ExportDpsPlanText = nameof(ExportDpsPlanText);

         /// <summary>
        /// 上电
        /// </summary>
        public const string PowerOnStepText = nameof(PowerOnStepText);

         /// <summary>
        /// 下电
        /// </summary>
        public const string PowerOffStepText = nameof(PowerOffStepText);

         /// <summary>
        /// 基础信息
        /// </summary>
        public const string BaseInfoText = nameof(BaseInfoText);

         /// <summary>
        /// 基础设置
        /// </summary>
        public const string BaseSettingText = nameof(BaseSettingText);

         /// <summary>
        /// 流程设置
        /// </summary>
        public const string ProcessSettingText = nameof(ProcessSettingText);

         /// <summary>
        /// 步次
        /// </summary>
        public const string StepText = nameof(StepText);

         /// <summary>
        /// 步次[{0}]
        /// </summary>
        public const string StepFormatText = nameof(StepFormatText);

         /// <summary>
        /// 运行时间
        /// </summary>
        public const string RunTimeText = nameof(RunTimeText);

         /// <summary>
        /// 运行次数
        /// </summary>
        public const string RunTimesText = nameof(RunTimesText);

         /// <summary>
        /// 将选中步骤设置为循环
        /// </summary>
        public const string SetStepsAsLoopText = nameof(SetStepsAsLoopText);

         /// <summary>
        /// 循环模式
        /// </summary>
        public const string LoopModeText = nameof(LoopModeText);

         /// <summary>
        /// 循环时间
        /// </summary>
        public const string LoopTimeText = nameof(LoopTimeText);

         /// <summary>
        /// 循环次数
        /// </summary>
        public const string LoopTimesText = nameof(LoopTimesText);

         /// <summary>
        /// 向量设置
        /// </summary>
        public const string VectorSettingText = nameof(VectorSettingText);

         /// <summary>
        /// 向量文件
        /// </summary>
        public const string PatternFileText = nameof(PatternFileText);

         /// <summary>
        /// 寄存器文件
        /// </summary>
        public const string RegisterFileText = nameof(RegisterFileText);

         /// <summary>
        /// 器件文件
        /// </summary>
        public const string IcFileText = nameof(IcFileText);

         /// <summary>
        /// 向量超时
        /// </summary>
        public const string PatternTimeoutText = nameof(PatternTimeoutText);

         /// <summary>
        /// 当前向量
        /// </summary>
        public const string CurrentPatternText = nameof(CurrentPatternText);

         /// <summary>
        /// 当前向量剩余时间
        /// </summary>
        public const string CurrentPatternLeftTimeText = nameof(CurrentPatternLeftTimeText);

         /// <summary>
        /// 当前向量运行时间
        /// </summary>
        public const string CurrentPatternCostTimeText = nameof(CurrentPatternCostTimeText);

         /// <summary>
        /// 当前向量设定时间
        /// </summary>
        public const string CurrentPatternSetTimeText = nameof(CurrentPatternSetTimeText);

         /// <summary>
        /// 当前向量剩余次数
        /// </summary>
        public const string CurrentPatternLeftTimesText = nameof(CurrentPatternLeftTimesText);

         /// <summary>
        /// 当前向量运行次数
        /// </summary>
        public const string CurrentPatternCostTimesText = nameof(CurrentPatternCostTimesText);

         /// <summary>
        /// 当前向量设定次数
        /// </summary>
        public const string CurrentPatternSetTimesText = nameof(CurrentPatternSetTimesText);

         /// <summary>
        /// 当前步次
        /// </summary>
        public const string CurrentStepText = nameof(CurrentStepText);

         /// <summary>
        /// 当前寄存器
        /// </summary>
        public const string CurrentRegistersText = nameof(CurrentRegistersText);

         /// <summary>
        /// 当前电源方案
        /// </summary>
        public const string CurrentDpsPlanText = nameof(CurrentDpsPlanText);

         /// <summary>
        /// 上电后总运行时间
        /// </summary>
        public const string TotalTimeBeforeDpsUpText = nameof(TotalTimeBeforeDpsUpText);

         /// <summary>
        /// 开始时间
        /// </summary>
        public const string StartTimeText = nameof(StartTimeText);

         /// <summary>
        /// 数量
        /// </summary>
        public const string QuantityText = nameof(QuantityText);

         /// <summary>
        /// 时间
        /// </summary>
        public const string TimeText = nameof(TimeText);

         /// <summary>
        /// 修改时间
        /// </summary>
        public const string UpdateTimeText = nameof(UpdateTimeText);

         /// <summary>
        /// 次
        /// </summary>
        public const string TimesText = nameof(TimesText);

         /// <summary>
        /// 批次号
        /// </summary>
        public const string LotText = nameof(LotText);

         /// <summary>
        /// 操作员
        /// </summary>
        public const string OperatorText = nameof(OperatorText);

         /// <summary>
        /// 载入模式
        /// </summary>
        public const string LoadModeText = nameof(LoadModeText);

         /// <summary>
        /// 强制单步载入
        /// </summary>
        public const string ForceStepLoadText = nameof(ForceStepLoadText);

         /// <summary>
        /// 单位
        /// </summary>
        public const string UnitText = nameof(UnitText);

         /// <summary>
        /// 工位配置文件
        /// </summary>
        public const string DutConfigFileText = nameof(DutConfigFileText);

         /// <summary>
        /// 日志
        /// </summary>
        public const string LogText = nameof(LogText);

         /// <summary>
        /// 数据日志
        /// </summary>
        public const string DataLogText = nameof(DataLogText);

         /// <summary>
        /// 数据记录间隔
        /// </summary>
        public const string LogIntervalText = nameof(LogIntervalText);

         /// <summary>
        /// 报错记录间隔
        /// </summary>
        public const string ErrorLogIntervalText = nameof(ErrorLogIntervalText);

         /// <summary>
        /// 清空记录
        /// </summary>
        public const string ClearLogsText = nameof(ClearLogsText);

         /// <summary>
        /// 帧过滤器
        /// </summary>
        public const string FrameFilterText = nameof(FrameFilterText);

         /// <summary>
        /// 查看列表
        /// </summary>
        public const string ViewListText = nameof(ViewListText);

         /// <summary>
        /// CSV文件
        /// </summary>
        public const string CsvFileText = nameof(CsvFileText);

         /// <summary>
        /// 数据文件
        /// </summary>
        public const string DataFileText = nameof(DataFileText);

         /// <summary>
        /// 日期筛选
        /// </summary>
        public const string DateFilterText = nameof(DateFilterText);

         /// <summary>
        /// 筛选
        /// </summary>
        public const string FilterText = nameof(FilterText);

         /// <summary>
        /// 首页
        /// </summary>
        public const string FirstPageText = nameof(FirstPageText);

         /// <summary>
        /// 上一页
        /// </summary>
        public const string PreviousPageText = nameof(PreviousPageText);

         /// <summary>
        /// 下一页
        /// </summary>
        public const string NextPageText = nameof(NextPageText);

         /// <summary>
        /// 尾页
        /// </summary>
        public const string LastPageText = nameof(LastPageText);

         /// <summary>
        /// 导出为CSV文件
        /// </summary>
        public const string ExportAsCsvFileText = nameof(ExportAsCsvFileText);

         /// <summary>
        /// 批量导出
        /// </summary>
        public const string BatchExportText = nameof(BatchExportText);

         /// <summary>
        /// 错误行
        /// </summary>
        public const string ErrorLineText = nameof(ErrorLineText);

         /// <summary>
        /// 板卡索引
        /// </summary>
        public const string BoardIndexText = nameof(BoardIndexText);

         /// <summary>
        /// 固件版本
        /// </summary>
        public const string FirmwareVersionText = nameof(FirmwareVersionText);

         /// <summary>
        /// 硬件版本
        /// </summary>
        public const string HardwareVersionText = nameof(HardwareVersionText);

         /// <summary>
        /// 设备信息
        /// </summary>
        public const string DeviceInfoText = nameof(DeviceInfoText);

         /// <summary>
        /// 查询版本信息
        /// </summary>
        public const string GetVersionInfoText = nameof(GetVersionInfoText);

         /// <summary>
        /// 导出版本信息 (所有区)
        /// </summary>
        public const string ExportVersionInfoText = nameof(ExportVersionInfoText);

         /// <summary>
        /// 板卡类型
        /// </summary>
        public const string BoardTypeText = nameof(BoardTypeText);

         /// <summary>
        /// 固件
        /// </summary>
        public const string FirmwareText = nameof(FirmwareText);

         /// <summary>
        /// 固件升级
        /// </summary>
        public const string FirmwareUpgradeText = nameof(FirmwareUpgradeText);

         /// <summary>
        /// 升级
        /// </summary>
        public const string UpgradeText = nameof(UpgradeText);

         /// <summary>
        /// 注意：升级过程中请勿关闭上位机或设备电源！
        /// </summary>
        public const string FirmwareUpgradePromptText = nameof(FirmwareUpgradePromptText);

         /// <summary>
        /// 结果
        /// </summary>
        public const string ResultText = nameof(ResultText);

         /// <summary>
        /// 进度
        /// </summary>
        public const string ProgressText = nameof(ProgressText);

         /// <summary>
        /// 设备自检
        /// </summary>
        public const string DeviceCheckText = nameof(DeviceCheckText);

         /// <summary>
        /// 开始自检
        /// </summary>
        public const string StartDeviceCheckText = nameof(StartDeviceCheckText);

         /// <summary>
        /// 自检结果
        /// </summary>
        public const string DeviceCheckResultText = nameof(DeviceCheckResultText);

         /// <summary>
        /// 电源自检
        /// </summary>
        public const string DpsCheckText = nameof(DpsCheckText);

         /// <summary>
        /// 电源自检脚本
        /// </summary>
        public const string DpsCheckScriptText = nameof(DpsCheckScriptText);

         /// <summary>
        /// 运行脚本
        /// </summary>
        public const string RunScriptText = nameof(RunScriptText);

         /// <summary>
        /// 选择文件
        /// </summary>
        public const string SelectFileText = nameof(SelectFileText);

         /// <summary>
        /// 辅助控制板
        /// </summary>
        public const string ControllerText = nameof(ControllerText);

         /// <summary>
        /// 水冷机
        /// </summary>
        public const string WaterChillerText = nameof(WaterChillerText);

         /// <summary>
        /// 水冷机状态
        /// </summary>
        public const string WaterChillerStatusText = nameof(WaterChillerStatusText);

         /// <summary>
        /// 水冷机报警自动停止老化流程
        /// </summary>
        public const string WaterChillerAlarmAutoStopBurnInText = nameof(WaterChillerAlarmAutoStopBurnInText);

         /// <summary>
        /// 阀位 (%)
        /// </summary>
        public const string ValveFeedbackWithUnitText = nameof(ValveFeedbackWithUnitText);

         /// <summary>
        /// 阀位控制 (%)
        /// </summary>
        public const string ValveControlWithUnitText = nameof(ValveControlWithUnitText);

         /// <summary>
        /// 流量 (L/min)
        /// </summary>
        public const string FlowRateWithUnitText = nameof(FlowRateWithUnitText);

         /// <summary>
        /// 老化门
        /// </summary>
        public const string DoorText = nameof(DoorText);

         /// <summary>
        /// 已打开
        /// </summary>
        public const string DoorOpenedText = nameof(DoorOpenedText);

         /// <summary>
        /// 已关闭
        /// </summary>
        public const string DoorClosedText = nameof(DoorClosedText);

         /// <summary>
        /// 三色灯
        /// </summary>
        public const string AlarmLightText = nameof(AlarmLightText);

         /// <summary>
        /// 三色灯状态
        /// </summary>
        public const string AlarmLightStatusText = nameof(AlarmLightStatusText);

         /// <summary>
        /// 打开
        /// </summary>
        public const string OpenText = nameof(OpenText);

         /// <summary>
        /// 关闭
        /// </summary>
        public const string CloseText = nameof(CloseText);

         /// <summary>
        /// 应用
        /// </summary>
        public const string ApplyText = nameof(ApplyText);

         /// <summary>
        /// 连接成功
        /// </summary>
        public const string ConnectedText = nameof(ConnectedText);

         /// <summary>
        /// 断开连接
        /// </summary>
        public const string DisconnectedText = nameof(DisconnectedText);

    }

    [MarkupExtensionReturnType(typeof(object))]
    public class LangExtension : MarkupExtension
    {
        public string PropertyName { get; }

        public LangExtension(string propertyName)
        {
            PropertyName = propertyName;
        }

        public LangExtension()
        {
            
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            var binding = new System.Windows.Data.Binding(PropertyName)
            {
                Source = LangProvider.Instance,
                Mode = System.Windows.Data.BindingMode.OneWay
            };
            return binding.ProvideValue(serviceProvider);
        }
    }
}