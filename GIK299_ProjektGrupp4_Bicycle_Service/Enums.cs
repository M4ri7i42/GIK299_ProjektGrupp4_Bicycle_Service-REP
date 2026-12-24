using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_ProjektGrupp4_Bicycle_Service
{
    internal class Enums
    {
        private enum ServiceAlternatives_Options
        {
            BasService,
            StandardService,
            PremiumService,
            ElCykelUppdatering,
            ElCykelTillagg
        }

        private enum TakenBookingTimeOrNot // Ett enum som används för att sätta status på en bokningar. (Kommer användas för att se om en tid är tagen eller inte)
        {
            Taken,
            Available

        }



    }
}
