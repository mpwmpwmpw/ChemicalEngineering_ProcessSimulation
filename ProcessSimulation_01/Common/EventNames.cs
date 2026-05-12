using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgressControl.BLL
{
    public static class EventNames
    {
        #region 信号相关
        public static string OnSignalTypeChange = nameof(OnSignalTypeChange);
        public static string OnChosenAlgorithmChange = nameof(OnChosenAlgorithmChange);
        public static string OnSignalInfoChange = nameof(OnSignalInfoChange);
        public static string OnSignalInfoDicLoaded = nameof(OnSignalInfoDicLoaded);
        #endregion

        public static string OnNewDay = nameof(OnNewDay);

        public static string OnControlNameChanged = nameof(OnControlNameChanged);
    }
}
