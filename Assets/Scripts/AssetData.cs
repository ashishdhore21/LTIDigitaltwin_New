using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentConditionParams
{
    public string assetname;
    public string assetcode;
    public string protocol;
    public string ThrustBRGActiveTemp;
    public string ThrustBRGNonActiveTemp;
    public string InboardXProbe;
    public string InboardYProbe;
    public string OutboardXProbe;
    public string OutboardYProbe;
    public string AxialDispProbe1;
    public string AxialDispProbe2;
    public string PhaseAngleTrend;
    public string FrequencyVSAmplitudeTrend;
    public string InboardXProbe_Driver;
    public string InboardYProbe_Driver;
    public string OutboardXProbe_Driver;
    public string OutboardYProbe_Driver;
    public string AxialDispProbe1_Driver;
    public string AxialDispProbe2_Driver;
    public string ODRObservations;
    public string timestamp;
    public string timestampist;
    public string mid;
}

public class OperatingParams
{
    public string assetname;
    public string assetcode;
    public string protocol;
    public string SuctionPressure;
    public string DischargePressure;
    public string DifferentialPressure;
    public string SuctionTemperature;
    public string DischargeTemperature;
    public string FlowRate;
    public string CapacityControlValveOpening;
    public string AntiSurgeValveOpeningPercentage;
    public string FullSpeed;
    public string SpeedInPercent;
    public string SpeedIndicator;
    public string LubeOilSupplyTemperature;
    public string LubeOilSupplyPressure;
    public string SealOilSupplyTemperature;
    public string SealOilSupplyPressure;
    public string InertGasPressure;
    public string PowerDrawn;
    public string OutstandingAlarms;
    public string AvailableStatus;
    public string RunningStatus;
    public string StartCount;
    public string StopCount;
    public string FlowCoefficientCorrected;
    public string HeadCoefficient;
    public string PolytropicHeadCoefficient;
    public string timestamp;
    public string timestampist;
    public string mid;
}

public class HoistoricalData
{
    public string suctionpressure;
    public string suctiontemperature;
    public string dischargepressure;
    public string dischargetemperature;
    public string inboardxprobe;
    public string inboardyprobe;
    public string outboardxprobe;
    public string outboardyprobe;
    public string powerdrawn;
    public string timestamp;
}