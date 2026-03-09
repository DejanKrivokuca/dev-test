namespace Ignyte.MOTB.DataAccess.DataSync;

public interface IDataSyncDal
{
    Task<DataSyncPreviewDTO<ConferenceSyncItemDTO>> PreviewConferenceSyncAsync(string season);
    Task<SyncResultDTO> ExecuteConferenceSyncAsync(string season);

    Task<DataSyncPreviewDTO<TeamSyncItemDTO>> PreviewTeamSyncAsync(string season);
    Task<SyncResultDTO> ExecuteTeamSyncAsync(string season);

    Task<DataSyncPreviewDTO<GameSyncItemDTO>> PreviewGameSyncAsync(string season);
    Task<SyncResultDTO> ExecuteGameSyncAsync(string season);

    Task<DataSyncPreviewDTO<StandingSyncItemDTO>> PreviewStandingSyncAsync(string season);
    Task<SyncResultDTO> ExecuteStandingSyncAsync(string season);
}
