namespace ApiGateway.Models.Common;

public  sealed class SystemConfigModel
{
    public string Core_Processor_Url { get; init; } = default!;
    public string IDSRV_Url { get; init; } = default!;

    public SystemConfigModel() { }
}