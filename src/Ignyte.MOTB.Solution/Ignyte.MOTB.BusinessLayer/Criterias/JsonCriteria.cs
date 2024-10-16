using Csla;

namespace Ignyte.MOTB.BusinessLayer.Criterias
{
    [Serializable]
    public class JsonCriteria : CriteriaBase<JsonCriteria>
    {
        public string? JsonData { get; private set; }

        public JsonCriteria() { } // For serialization

        public JsonCriteria(string jsonData)
        {
            JsonData = jsonData ?? throw new ArgumentNullException(nameof(jsonData));
        }
    }
}
