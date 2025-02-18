using Ignyte.AddressDataTree;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket
{
    public struct ScoreInputArgs
    {
        public Address Address;
        public int Value;

        public ScoreInputArgs(Address address, int value)
        {
            Address = address;
            Value = value;
        }
    }
}
