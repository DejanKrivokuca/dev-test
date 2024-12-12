namespace Ignyte.MOTB.DataAccess.SharedModels
{
    public abstract class BaseDTO
    {
        public string? CreatedBy { get; set; }
        public string? LastUpdatedBy { get; set; }
    }
}
