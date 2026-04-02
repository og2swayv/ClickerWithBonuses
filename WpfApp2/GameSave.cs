using System.Text.Json.Serialization;

namespace WpfApp2
{
    public class GameSave
    {
        [JsonInclude]
        public string Gold;

        [JsonInclude]
        public string Damage;

        [JsonInclude]
        public string UpgradeCost;

        [JsonInclude]
        public int Level;

        [JsonInclude]
        public int EncounterNumber;
    }
}