namespace DeviceMonitor.Api.Entities
{
    /// <summary>
    /// 采制化存输的状态
    /// </summary>
    public enum SampleStatus
    {
        //已登记
        Registered,
        //已采样
        Sampled,
        //制样中
        Preparing,
        //待化验
        ReadyForTesting,
        //化验中
        Testing,
        //已化验
        Tested,
        //已留样
        Stored,
        //已流转
        Transferred,
        //已销毁
        Destroyed,
        //已作废
        Cancelled
    }
}
