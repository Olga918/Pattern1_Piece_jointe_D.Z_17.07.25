using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern1_Piece_jointe_D.Z_17._07._25
{
    public class GeoLocationAdapter : ICoordinatesService
    {
        private readonly GeoLocation _geoLocation;

        public GeoLocationAdapter(GeoLocation geoLocation)
        {
            _geoLocation = geoLocation;
        }

        public Coordinates GetCoordinates()
        {
            string locationString = _geoLocation.GetLocation();
            var parts = locationString.Split(',');

            if (parts.Length != 2)
                throw new FormatException("Invalid coordinates format");

            return new Coordinates
            {
                Latitude = double.Parse(parts[0].Trim(), CultureInfo.InvariantCulture),
                Longitude = double.Parse(parts[1].Trim(), CultureInfo.InvariantCulture)
            };
        }
    }
}
