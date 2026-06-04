using Microsoft.AspNetCore.Mvc;

namespace SolaRain.Models
{
    public class SolarAnalysisInputModel
    {
        [FromForm(Name = "location")]
        public string Location { get; set; } = "41.0,28.9";

        [FromForm(Name = "panelPower")]
        public string PanelPower { get; set; } = "3.0";

        [FromForm(Name = "tiltAngle")]
        public string TiltAngle { get; set; } = "30";

        [FromForm(Name = "batteryVoltage")]
        public string BatteryVoltage { get; set; } = "24";

        [FromForm(Name = "batteryCapacity")]
        public string BatteryCapacity { get; set; } = "200";

        [FromForm(Name = "dodRate")]
        public string DodRate { get; set; } = "0.80";

        [FromForm(Name = "systemEfficiency")]
        public string SystemEfficiency { get; set; } = "0.75";

        [FromForm(Name = "inverterEfficiency")]
        public string InverterEfficiency { get; set; } = "0.90";

        [FromForm(Name = "inverterIdle")]
        public string InverterIdle { get; set; } = "0.2";

        [FromForm(Name = "electricityPrice")]
        public string ElectricityPrice { get; set; } = "4.5";

        // Cihazlar
        [FromForm(Name = "deviceFridge")]
        public bool DeviceFridge { get; set; }
        
        [FromForm(Name = "wattFridge")]
        public string WattFridge { get; set; } = "120";
        
        [FromForm(Name = "hourFridge")]
        public string HourFridge { get; set; } = "24";

        [FromForm(Name = "deviceTv")]
        public bool DeviceTv { get; set; }
        
        [FromForm(Name = "wattTv")]
        public string WattTv { get; set; } = "80";
        
        [FromForm(Name = "hourTv")]
        public string HourTv { get; set; } = "4";

        [FromForm(Name = "deviceWashing")]
        public bool DeviceWashing { get; set; }
        
        [FromForm(Name = "wattWashing")]
        public string WattWashing { get; set; } = "1500";
        
        [FromForm(Name = "hourWashing")]
        public string HourWashing { get; set; } = "1";

        [FromForm(Name = "deviceAc")]
        public bool DeviceAc { get; set; }
        
        [FromForm(Name = "wattAc")]
        public string WattAc { get; set; } = "900";
        
        [FromForm(Name = "hourAc")]
        public string HourAc { get; set; } = "5";

        [FromForm(Name = "deviceLaptop")]
        public bool DeviceLaptop { get; set; }
        
        [FromForm(Name = "wattLaptop")]
        public string WattLaptop { get; set; } = "60";
        
        [FromForm(Name = "hourLaptop")]
        public string HourLaptop { get; set; } = "4";

        [FromForm(Name = "deviceDishwasher")]
        public bool DeviceDishwasher { get; set; }
        
        [FromForm(Name = "wattDishwasher")]
        public string WattDishwasher { get; set; } = "1200";
        
        [FromForm(Name = "hourDishwasher")]
        public string HourDishwasher { get; set; } = "1";
    }
}
