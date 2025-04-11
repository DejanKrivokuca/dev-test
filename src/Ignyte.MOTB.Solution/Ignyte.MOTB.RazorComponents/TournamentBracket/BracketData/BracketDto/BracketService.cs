using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto
{
    public class BracketService
    {
        public static BracketTypeEnum GetBracketType(int bracketSize)
        {
            if (bracketSize == 4)
            {
                return BracketTypeEnum.Teams4;
            }
            else if (bracketSize == 8)
            {
                return BracketTypeEnum.Teams8;
            }
            else if (bracketSize == 12)
            {
                return BracketTypeEnum.Teams12;
            }

            else if (bracketSize == 16)
            {
                return BracketTypeEnum.Teams16;
            }

            else if (bracketSize == 16844)
            {
                return BracketTypeEnum.Teams16_8plus4plus4;
            }
            else if (bracketSize == 32)
            {
                return BracketTypeEnum.Teams32;
            }
            else if (bracketSize == 64)
            {
                return BracketTypeEnum.Teams64;
            }
            else if (bracketSize == 128)
            {
                return BracketTypeEnum.Teams128;
            }
            else
            {
                throw new NotImplementedException();
            }
        }
    }
}
