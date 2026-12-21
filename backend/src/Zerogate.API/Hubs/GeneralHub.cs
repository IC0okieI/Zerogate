using Microsoft.AspNetCore.SignalR;


public class GeneralHub : Hub
{
    public const string BaseUrl = "/hubs/zerogate";

    public static string BaseAssetChannelUrl = $"/assets";
    public static string AssetAddedChannelUrl = $"{BaseAssetChannelUrl}/add";
    public static string AssetBatchAddedChannelUrl = $"{BaseAssetChannelUrl}/batch-add";
    public static string AssetUpdateChannelUrl = $"{BaseAssetChannelUrl}/update";
    public static string AssetRemoveChannelUrl = $"{BaseAssetChannelUrl}/remove";
}